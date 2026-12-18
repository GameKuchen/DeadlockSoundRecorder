using DeadlockSoundRecorder.Helpers;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DeadlockSoundRecorder.Models
{
    public class Soundpack
    {
        public string Name { get; set; }
        public List<SoundpackFile> Files { get; set; }
        public string FolderPath { get; set; }
        public Kv3Object Encoding { get; set; }
        public string EncodingFilePath { get; set; }

        public Soundpack(string name, List<SoundpackFile> files, string folderPath)
        {
            Name = name;
            Files = files;
            FolderPath = folderPath;
            EncodingFilePath = Path.Combine(folderPath, "sounds", "encoding.txt");
        }

        public void GenerateEncodingFile()
        {
            Kv3Object document = new Kv3Object();

            Kv3Object compress = new Kv3Object();

            compress["format"] = new Kv3Value(Kv3Type.String, "mp3");
            compress["minbitrate"] = new Kv3Value(Kv3Type.Integer, 128);
            compress["maxbitrate"] = new Kv3Value(Kv3Type.Integer, 320);
            compress["vbr"] = new Kv3Value(Kv3Type.Integer, 1);

            document["compress"] = new Kv3Value(Kv3Type.Object, compress);

            string soundsDirectoryPath = Path.GetDirectoryName(EncodingFilePath);

            if(!Directory.Exists(soundsDirectoryPath))
            {
                Directory.CreateDirectory(soundsDirectoryPath);
            }

            KV3Parser.Save(EncodingFilePath, document);
        }

        public void LoadSoundpackFiles()
        {
            if (Directory.Exists(FolderPath))
            {
                List<Kv3Object> encodingFiles = new List<Kv3Object>();

                if (Encoding.ContainsKey("files"))
                {
                    encodingFiles = Encoding["files"].ArrayValue
                        .Select(file => file.ObjectValue)
                        .ToList();
                }

                Files = Directory
                    .EnumerateFiles(FolderPath, "*", SearchOption.AllDirectories)
                    .Where(file => string.Equals(Path.GetExtension(file), ".wav", System.StringComparison.OrdinalIgnoreCase))
                    .Select(file => file.Substring(FolderPath.Length)
                        .TrimStart(Path.DirectorySeparatorChar))
                    .Select(file => Path.ChangeExtension(file, null))
                    .Select(file => file.Replace(Path.DirectorySeparatorChar, '\\'))
                    .Select(file => new SoundpackFile(file, encodingFiles.Any(encodingFile => encodingFile["fileName"].StringValue == Path.GetFileName(file) + ".wav" && encodingFile.ContainsKey("loop"))))
                    .ToList();
            }
            else
            {
                Files = new List<SoundpackFile>();
            }
        }

        public void LoadEncoding()
        {
            if(!File.Exists(EncodingFilePath))
            {
                GenerateEncodingFile();
            }

            Kv3Object encoding = KV3Parser.Load(EncodingFilePath);

            Encoding = encoding;
        }
    }
}
