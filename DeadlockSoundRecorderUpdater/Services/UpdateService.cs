using DeadlockSoundRecorderUpdater.Helpers;
using DeadlockSoundRecorderUpdater.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorderUpdater.Services
{
    public static class UpdateService
    {
        private static readonly HttpClient Client = new HttpClient()
        {
            DefaultRequestHeaders =
            {
                UserAgent =
                {
                    new System.Net.Http.Headers.ProductInfoHeaderValue("DeadlockSoundRecorderUpdater", "1.0")
                }
            }
        };

        private const string Owner = "vincentfodor";
        private const string Repository = "DeadlockSoundRecorder";

        private static string UpdateDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DeadlockSoundRecorder",
            "Updates"
        );

        private static string DownloadDirectory = Path.Combine(UpdateDirectory, "Download");

        private static string StagingDirectory = Path.Combine(UpdateDirectory, "Staging");

        private static string InstallDirectory = AppDomain.CurrentDomain.BaseDirectory;

        public static void RunApplication()
        {
            string applicationExe = Path.Combine(InstallDirectory, "DeadlockSoundRecorder.exe");

            Process.Start(new ProcessStartInfo
            {
                FileName = applicationExe,
                WorkingDirectory = InstallDirectory,
                UseShellExecute = true,
                Arguments = "--no-update=true"
            });
        }

        public static async Task<GitHubRelease> GetLatestReleaseAsync()
        {
            string apiUrl = $"https://api.github.com/repos/{Owner}/{Repository}/releases/latest";

            HttpResponseMessage response = await Client.GetAsync(apiUrl);

            if(response.StatusCode != HttpStatusCode.OK)
            {
                return null;
            }

            GitHubRelease release = JsonConvert.DeserializeObject<GitHubRelease>(await response.Content.ReadAsStringAsync());

            GitHubAsset zipAsset = release.assets.FirstOrDefault(
                x => x.name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
            );

            if(zipAsset != null)
            {
                release.zipAsset = zipAsset;
            }

            return release;
        }

        public static async Task<bool> DownloadUpdateAsync(
    GitHubRelease release,
    IProgress<int> progress = null)
        {
            if (release?.zipAsset == null)
                return false;

            Directory.CreateDirectory(DownloadDirectory);

            if (Directory.Exists(StagingDirectory))
                Directory.Delete(StagingDirectory, true);

            Directory.CreateDirectory(StagingDirectory);

            string zipPath = Path.Combine(DownloadDirectory, release.zipAsset.name);

            using (var response = await Client.GetAsync(
                release.zipAsset.browser_download_url,
                HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();

                long totalBytes = response.Content.Headers.ContentLength ?? -1;
                long totalRead = 0;

                using (var input = await response.Content.ReadAsStreamAsync())
                using (var output = File.Create(zipPath))
                {
                    byte[] buffer = new byte[81920];
                    int bytesRead;

                    while ((bytesRead = await input.ReadAsync(
                        buffer, 0, buffer.Length)) > 0)
                    {
                        await output.WriteAsync(buffer, 0, bytesRead);

                        totalRead += bytesRead;

                        if (totalBytes > 0)
                        {
                            int percentage = (int)(
                                totalRead * 100L / totalBytes
                            );

                            progress?.Report(Math.Min(percentage, 100));
                        }
                    }
                }
            }

            await Task.Run(() =>
            {
                ZipFile.ExtractToDirectory(zipPath, StagingDirectory);
            });

            progress?.Report(100);

            return true;
        }

        public static bool InstallUpdate(IProgress<int> progress = null)
        {
            string backupDirectory = Path.Combine(
                Path.GetDirectoryName(StagingDirectory),
                "Backup"
            );

            var processedFiles = new List<string>();

            try
            {
                if (!Directory.Exists(StagingDirectory))
                    throw new DirectoryNotFoundException("Staging directory not found.");

                Directory.CreateDirectory(backupDirectory);

                var updatedFiles = Directory.GetFiles(
                    StagingDirectory,
                    "*",
                    SearchOption.AllDirectories
                );

                int totalFiles = updatedFiles.Length;
                int processedCount = 0;

                foreach (string sourceFile in updatedFiles)
                {
                    string relativePath = PathHelper.GetRelativePath(
                        StagingDirectory,
                        sourceFile
                    );

                    string destinationFile = Path.Combine(
                        InstallDirectory,
                        relativePath
                    );

                    string backupFile = Path.Combine(
                        backupDirectory,
                        relativePath
                    );

                    Directory.CreateDirectory(
                        Path.GetDirectoryName(destinationFile)
                    );

                    if (File.Exists(destinationFile))
                    {
                        Directory.CreateDirectory(
                            Path.GetDirectoryName(backupFile)
                        );

                        File.Copy(
                            destinationFile,
                            backupFile,
                            overwrite: true
                        );
                    }

                    processedFiles.Add(relativePath);

                    try
                    {
                        File.Copy(
                            sourceFile,
                            destinationFile,
                            overwrite: true
                        );
                    }
                    catch
                    {
                        // Ignore files currently locked by running processes.
                    }

                    processedCount++;

                    int percentage = totalFiles > 0
                        ? (int)(processedCount * 100L / totalFiles)
                        : 100;

                    progress?.Report(percentage);
                }

                return true;
            }
            catch (Exception ex)
            {
                try
                {
                    foreach (string relativePath in processedFiles)
                    {
                        string destinationFile = Path.Combine(
                            InstallDirectory,
                            relativePath
                        );

                        string backupFile = Path.Combine(
                            backupDirectory,
                            relativePath
                        );

                        if (File.Exists(backupFile))
                        {
                            File.Copy(
                                backupFile,
                                destinationFile,
                                overwrite: true
                            );
                        }
                        else if (File.Exists(destinationFile))
                        {
                            File.Delete(destinationFile);
                        }
                    }

                    File.WriteAllText(
                        Path.Combine(
                            Path.GetDirectoryName(StagingDirectory),
                            "update-error.log"
                        ),
                        ex.ToString()
                    );
                }
                catch
                {
                    // Preserve the original installation failure.
                }

                return false;
            }
        }
    }
}
