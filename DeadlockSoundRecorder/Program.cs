using DeadlockSoundRecorder.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show(e.Exception.ToString(), "Unexpected Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;

                MessageBox.Show(ex?.ToString() ?? "Unknown error", "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                MessageBox.Show(e.Exception.ToString(), "Background Task Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                e.SetObserved();
            };

            LegacyService.Run();

            Application.Run(new MainForm());
        }
    }
}
