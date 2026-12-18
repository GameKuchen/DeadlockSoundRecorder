using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder
{
    internal class Decompiler
    {
        private static Decompiler instance = null;

        private Decompiler() { }

        public static Decompiler Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Decompiler();
                }

                return instance;
            }
        }

        public static async Task Decompile(ProcessOutputDialog dialog)
        {
            string source2ViewerPath = Path.GetFullPath(
                ConfigManager.Instance.Config.Source2ViewerPath);

            string gameFolderPath = Path.GetFullPath(
                ConfigManager.Instance.Config.GameFolderPath);

            string outputPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sources"));

            Directory.CreateDirectory(outputPath);

            string vpkPath = Path.Combine(
                gameFolderPath, "game", "citadel", "pak01_dir.vpk");

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = source2ViewerPath,
                Arguments = $"-i \"{vpkPath}\" -o \"{outputPath}\" -d -e \"vsnd_c\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;

                var stdoutFinished = new TaskCompletionSource<bool>();
                var stderrFinished = new TaskCompletionSource<bool>();

                process.OutputDataReceived += (s, e) =>
                {
                    if (e.Data == null)
                        stdoutFinished.TrySetResult(true);
                    else
                        dialog.AppendOutput(e.Data);
                };

                process.ErrorDataReceived += (s, e) =>
                {
                    if (e.Data == null)
                        stderrFinished.TrySetResult(true);
                    else
                        dialog.AppendOutput("[ERROR] " + e.Data);
                };

                EventHandler cancelHandler = (s, e) =>
                {
                    try
                    {
                        if (!process.HasExited)
                            process.Kill();
                    }
                    catch (InvalidOperationException)
                    {
                    }
                };

                dialog.CancelRequested += cancelHandler;

                try
                {
                    process.Start();

                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    await Task.Run(() => process.WaitForExit());

                    await Task.WhenAll(
                        stdoutFinished.Task,
                        stderrFinished.Task
                    );

                    if (process.ExitCode != 0)
                        throw new InvalidOperationException("Source extraction stopped with exit code: " + process.ExitCode);

                    dialog.AppendOutput("Process completed successfully.");
                }
                catch (Exception ex)
                {
                    dialog.AppendOutput("ERROR: " + ex.Message);
                    throw;
                } finally {
                    dialog.CancelRequested -= cancelHandler; 
                }
            }
        }
    }
}
