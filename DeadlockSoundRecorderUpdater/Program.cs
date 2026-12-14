using DeadlockSoundRecorderUpdater.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorderUpdater
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            bool isDebug = false;

            #if DEBUG
                isDebug = true;
            #endif

            if (!isDebug)
            {
                Dictionary<string, string> arguments = ArgumentsHelper.ParseArguments(args);

                arguments.TryGetValue("--process-id", out string processId);

                if (processId == null)
                {
                    throw new Exception("Process id is missing");
                }

                int parsedProcessId;

                try
                {
                    parsedProcessId = int.Parse(processId);
                }
                catch
                {
                    throw new Exception("Couldn't parse process id");
                }

                try
                {
                    Process process = Process.GetProcessById(parsedProcessId);

                    process.WaitForExit();
                }
                catch (ArgumentException)
                {
                    // Process has already exited
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
