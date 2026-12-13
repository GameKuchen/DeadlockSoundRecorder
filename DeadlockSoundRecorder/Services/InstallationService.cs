using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services.AudioEffects;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace DeadlockSoundRecorder.Services
{
    public class InstallationService
    {
        public async Task<bool> InstallVPK(string packName, ProcessOutputDialog dialog)
        {
            try
            {
                await ProcessFiles(packName);
                await Compiler.Compile(packName, dialog);
                await Packer.Pack(packName, dialog);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> Decompile(ProcessOutputDialog dialog)
        {
            try
            {
                await Decompiler.Decompile(dialog);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }



        private async Task<bool> ProcessFiles(string packName)
        {
            string packPath = Path.GetFullPath(
                Path.Combine(
                    ConfigManager.Instance.Config.CSDKFolderPath,
                    "content",
                    "citadel_addons",
                    packName
                )
            );

            string processedPath = Path.GetFullPath(
                Path.Combine(
                    ConfigManager.Instance.Config.CSDKFolderPath,
                    "content",
                    "citadel_addons"
                )
            );

            string targetPath = Path.Combine(processedPath, $"{packName}_processed");

            if (!Directory.Exists(packPath))
                return false;

            if(Directory.Exists(targetPath))
            {
                Directory.Delete(targetPath, true);
            }

            Directory.CreateDirectory(targetPath);

            try
            {
                var soundpack = new Soundpack(packName, new List<SoundpackFile>(), packPath)
                {
                    FolderPath = packPath
                };

                AudioEffectService.Instance.LoadSoundpack(soundpack);

                // Retrieve files recursively.
                string[] filePaths = Directory.GetFiles(
                    packPath,
                    "*",
                    SearchOption.AllDirectories
                );

                foreach (string filePath in filePaths)
                {
                    // Preserve the relative directory structure.
                    string relativePath = PathHelper.GetRelativePath(
                        packPath,
                        filePath
                    );

                    string outputFilePath = Path.Combine(
                        targetPath,
                        relativePath
                    );

                    // Ensure the destination directory exists.
                    Directory.CreateDirectory(
                        Path.GetDirectoryName(outputFilePath)
                    );

                    // Skip effects.json.
                    if (Path.GetFileName(filePath).Equals(
                        "effects.json",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string extension = Path.GetExtension(filePath);

                    // Copy unsupported files unchanged.
                    if (!new[] { ".wav", ".mp3", ".aiff", ".aif" }
                        .Contains(extension, StringComparer.OrdinalIgnoreCase))
                    {
                        File.Copy(filePath, outputFilePath, true);
                        continue;
                    }


                    await Task.Run(() =>
                    {
                        using (var reader = new AudioFileReader(filePath))
                        {
                            var effectChains =
                                AudioEffectService.Instance.CreateEffectChainsForFile(
                                    filePath,
                                    reader.WaveFormat.Channels
                                );

                            AudioEffectsFileConfig fileConfig =
                                AudioEffectService.Instance.GetFileConfig(
                                    PathHelper.GetRelativePath(packPath, filePath)
                                );

                            // Apply trimming if configured.
                            ISampleProvider sampleProvider = reader;

                            if (fileConfig != null &&
                                (fileConfig.TrimStart != TimeSpan.Zero ||
                                 fileConfig.TrimEnd != TimeSpan.Zero))
                            {
                                var offsetProvider = new OffsetSampleProvider(sampleProvider);

                                if (fileConfig.TrimStart != TimeSpan.Zero)
                                    offsetProvider.SkipOver = fileConfig.TrimStart;

                                TimeSpan endTime = fileConfig.TrimEnd != TimeSpan.Zero
                                    ? fileConfig.TrimEnd
                                    : reader.TotalTime;

                                TimeSpan startTime = fileConfig.TrimStart;

                                offsetProvider.Take = endTime - startTime;

                                sampleProvider = offsetProvider;
                            }

                            // Apply audio effects to the trimmed audio.
                            var effectProvider = new AudioEffectSampleProvider(
                                sampleProvider,
                                effectChains
                            );

                            string wavOutputPath = Path.ChangeExtension(
                                outputFilePath,
                                ".wav"
                            );

                            WaveFileWriter.CreateWaveFile16(
                                wavOutputPath,
                                effectProvider
                            );
                        }
                    });

                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return false;
            }
        }
    }
}
