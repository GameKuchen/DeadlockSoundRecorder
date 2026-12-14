using DeadlockSoundRecorderUpdater.Models;
using DeadlockSoundRecorderUpdater.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorderUpdater
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Configure progress bar.
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;
            progressBar.Style = ProgressBarStyle.Continuous;

            GitHubRelease latestRelease =
                await UpdateService.GetLatestReleaseAsync();

            if (latestRelease?.zipAsset?.digest == null ||
                latestRelease.zipAsset.digest == AppInfoManager.Instance.AppInfo.digest)
            {
                UpdateService.RunApplication();
                Application.Exit();
                return;
            }

            // DOWNLOAD
            progressBarLabel.Text = "Downloading...";

            var downloadProgress = new Progress<int>(percentage =>
            {
                progressBar.Value = percentage;
                progressBarLabel.Text = $"Downloading... {percentage}%";
            });

            bool updateDownloaded = await UpdateService.DownloadUpdateAsync(
                latestRelease,
                downloadProgress
            );

            if (updateDownloaded)
            {
                // INSTALL
                progressBarLabel.Text = "Installing...";
                progressBar.Value = 0;

                var installProgress = new Progress<int>(percentage =>
                {
                    progressBar.Value = percentage;
                    progressBarLabel.Text = $"Installing... {percentage}%";
                });

                bool updateInstalled = await Task.Run(() =>
                    UpdateService.InstallUpdate(installProgress)
                );

                if (updateInstalled)
                {
                    AppInfoManager.Instance.AppInfo.digest =
                        latestRelease.zipAsset.digest;

                    AppInfoManager.Instance.AppInfo.Name =
                        latestRelease.name;

                    AppInfoManager.Instance.Save();
                }
                else
                {
                    progressBarLabel.Text = "Installation failed!";
                    return;
                }
            }
            else
            {
                progressBarLabel.Text = "Download failed!";
                return;
            }

            progressBar.Value = 100;
            progressBarLabel.Text = "Update complete!";

            UpdateService.RunApplication();
            Application.Exit();
        }
    }
}
