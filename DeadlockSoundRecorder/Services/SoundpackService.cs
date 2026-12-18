using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class SoundpackService
    {
        private string SOUNDPACK_FOLDER_PATH = Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        public List<Soundpack> GetSoundpacks(string basePath)
        {
            if (Directory.Exists(basePath))
            {
                List<Soundpack> soundpacks = Directory
                    .EnumerateDirectories(basePath)
                    .Where(dir => !Path.GetFileName(dir).EndsWith("_processed", StringComparison.OrdinalIgnoreCase))
                    .Select(dir => new Soundpack(Path.GetFileName(dir), new List<SoundpackFile>(), dir))
                    .ToList();

                return soundpacks;
            }
            else
            {
                return new List<Soundpack>();
            }
        }

        public Soundpack CreateSoundpack(string basePath, string packName)
        {
            string packPath = Path.Combine(basePath, packName);

            Soundpack newSoundpack = new Soundpack(packName, new List<SoundpackFile>(), packPath);

            if(Directory.Exists(packPath))
            {
                throw new InvalidOperationException($"Soundpack '{packName}' already exists.");
            }

            Directory.CreateDirectory(packPath);

            newSoundpack.GenerateEncodingFile();

            return newSoundpack;
        }

        // Import a former soundpack without changing the source or overwriting another pack.
        public Soundpack ImportSoundpack(string basePath, string sourcePath, string packName)
        {
            packName = (packName ?? "").Trim();
            if (string.IsNullOrEmpty(packName) || packName == "." || packName == ".." ||
                packName.EndsWith(".") || packName.EndsWith("_processed", StringComparison.OrdinalIgnoreCase) ||
                packName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Enter a valid, unused profile name.");

            string source = Path.GetFullPath(sourcePath).TrimEnd(Path.DirectorySeparatorChar);
            string baseFolder = Path.GetFullPath(basePath).TrimEnd(Path.DirectorySeparatorChar);
            string target = Path.Combine(baseFolder, packName);
            string sourcePrefix = source + Path.DirectorySeparatorChar;
            if (Directory.Exists(target) || File.Exists(target))
                throw new IOException("A profile with this name already exists.");
            if (target.StartsWith(sourcePrefix, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(target, source, StringComparison.OrdinalIgnoreCase))
                throw new IOException("The new profile must not be inside the source profile.");

            if (!Directory.Exists(Path.Combine(source, "sounds")))
                throw new DirectoryNotFoundException("Choose the add-on folder containing the sounds folder, not the sounds folder itself.");
            RejectReparsePoint(source);

            string[] audioFiles = EnumerateImportFiles(Path.Combine(source, "sounds"))
                .Where(file => string.Equals(Path.GetExtension(file), ".wav", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (audioFiles.Length == 0)
                throw new InvalidOperationException("No recorded WAV files were found in this profile.");

            Directory.CreateDirectory(baseFolder);
            string stage = Path.Combine(baseFolder, ".import-" + Guid.NewGuid().ToString("N") + "_processed");
            Directory.CreateDirectory(stage);
            try
            {
                var relativeFiles = new List<string>();
                foreach (string file in audioFiles)
                {
                    string relative = file.Substring(sourcePrefix.Length);
                    string destination = Path.Combine(stage, relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.Copy(file, destination, false);
                    relativeFiles.Add(relative);
                }

                string encoding = Path.Combine(source, "sounds", "encoding.txt");
                var staged = new Soundpack(packName, new List<SoundpackFile>(), stage);
                if (File.Exists(encoding))
                {
                    RejectReparsePoint(encoding);
                    File.Copy(encoding, staged.EncodingFilePath, false);
                }
                else
                    staged.GenerateEncodingFile();

                string effects = Path.Combine(source, "effects.json");
                if (File.Exists(effects))
                {
                    RejectReparsePoint(effects);
                    string json = File.ReadAllText(effects);
                    var config = string.IsNullOrWhiteSpace(json) ? new JObject() : JObject.Parse(json);
                    JToken entries = config.GetValue("files", StringComparison.OrdinalIgnoreCase);
                    if (entries != null && entries.Type == JTokenType.Null)
                    {
                        entries.Replace(new JArray());
                        entries = config.GetValue("files", StringComparison.OrdinalIgnoreCase);
                    }
                    if (entries != null && !(entries is JArray))
                        throw new InvalidDataException("Invalid legacy effects.json file.");

                    if (entries is JArray array)
                    {
                        foreach (JObject entry in array.OfType<JObject>())
                        {
                            JProperty property = entry.Properties().FirstOrDefault(p =>
                                p.Name.Equals("FilePath", StringComparison.OrdinalIgnoreCase));
                            if (property == null || property.Value.Type != JTokenType.String)
                                continue;
                            string oldPath = ((string)property.Value).Replace('/', '\\');
                            // Older versions saved absolute paths, possibly from another PC.
                            // Match the exact relative path or the unique complete relative suffix.
                            var matches = relativeFiles.Where(relative =>
                                oldPath.Equals(relative, StringComparison.OrdinalIgnoreCase) ||
                                oldPath.EndsWith("\\" + relative, StringComparison.OrdinalIgnoreCase)).ToList();
                            if (matches.Count == 1)
                                property.Value = matches[0];
                        }
                    }
                    File.WriteAllText(Path.Combine(stage, "effects.json"), config.ToString(Formatting.Indented));
                }

                staged.LoadEncoding();
                staged.LoadSoundpackFiles();
                // Validate effects using the same model the editor uses before publishing.
                string stagedEffects = Path.Combine(stage, "effects.json");
                if (File.Exists(stagedEffects))
                    JsonConvert.DeserializeObject<AudioEffectsConfig>(File.ReadAllText(stagedEffects));

                Directory.Move(stage, target); // Rename in the same parent; refuses collisions.
                var imported = new Soundpack(packName, staged.Files, target);
                imported.Encoding = staged.Encoding;
                return imported;
            }
            finally
            {
                if (Directory.Exists(stage))
                    Directory.Delete(stage, true);
            }
        }

        private static void RejectReparsePoint(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Symbolic links and junctions are not supported in imported profiles: " + path);
        }

        private static IEnumerable<string> EnumerateImportFiles(string directory)
        {
            RejectReparsePoint(directory);
            foreach (string file in Directory.EnumerateFiles(directory))
            {
                RejectReparsePoint(file);
                yield return file;
            }
            foreach (string child in Directory.EnumerateDirectories(directory))
                foreach (string file in EnumerateImportFiles(child))
                    yield return file;
        }

        public SoundpackFile UpdateLoopedState(Soundpack soundpack, SoundpackFile soundpackFile, string packName, bool isLooped, float duration)
        {
            string fullPath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packName, $"{soundpackFile.FilePath}.wav"));

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"File not found: {fullPath}");
            }

            soundpackFile.IsLooped = isLooped;

            string packPath = Path.Combine(SOUNDPACK_FOLDER_PATH, packName);

            Kv3Value files = soundpack.Encoding["files"];

            if (files == null)
            {
                files = new Kv3Value(Kv3Type.Array, new Kv3Array());
            }

            Kv3Object file = files.ArrayValue.FirstOrDefault(item => item.ObjectValue["fileName"].StringValue == Path.GetFileName(soundpackFile.FilePath + ".wav"))?.ObjectValue;

            if (file != null)
            {
                if(isLooped)
                {
                    Kv3Object fileLoop = file["loop"].ObjectValue;

                    fileLoop["loop_start_time"] = new Kv3Value(Kv3Type.Integer, 0);
                    fileLoop["loop_end_time"] = new Kv3Value(Kv3Type.Float, duration);
                } else
                {
                    files.ArrayValue.RemoveAll(x =>
                        x.Type == Kv3Type.Object &&
                        x.ObjectValue["fileName"].AsString() == file["fileName"].AsString()
                    );
                }
            } else
            {
                Kv3Object newFile = new Kv3Object();
                Kv3Object newLoopObject = new Kv3Object();

                newLoopObject["loop_start_time"] = new Kv3Value(Kv3Type.Integer, 0);
                newLoopObject["loop_end_time"] = new Kv3Value(Kv3Type.Float, duration);

                newFile["fileName"] = new Kv3Value(Kv3Type.String, Path.GetFileName(soundpackFile.FilePath + ".wav"));
                newFile["loop"] = new Kv3Value(Kv3Type.Object, newLoopObject);

                files.ArrayValue.Add(new Kv3Value(Kv3Type.Object, newFile));
            }

            if(files.ArrayValue.Count > 0)
            {
                soundpack.Encoding["files"] = files;
            }
            else
            {
                soundpack.Encoding.Remove("files");
            }

            KV3Parser.Save(soundpack.EncodingFilePath, soundpack.Encoding);

            return soundpackFile;
        }

        public bool DeleteSoundpack(string basePath, string packName)
        {
            string packPath = Path.Combine(basePath, packName);
            if (!Directory.Exists(packPath))
            {
                return false;
            }
            Directory.Delete(packPath, true);
            return true;
        }

        public bool DeleteSoundpackFile(string packName, string filePath)
        {
            string fullPath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packName, filePath));

            if (!File.Exists(fullPath))
            {
                return false;
            }

            File.Delete(fullPath);

            return true;
        }
    }
}
