namespace DeadlockSoundRecorder.Controls
{
    partial class AudioPlayer
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.waveFormPanel = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.playButton = new DeadlockSoundRecorder.Controls.RoundedButton();
            this.loudnessLabel = new System.Windows.Forms.Label();
            this.waveFormPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // waveFormPanel
            // 
            this.waveFormPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.waveFormPanel.Controls.Add(this.loudnessLabel);
            this.waveFormPanel.Controls.Add(this.statusLabel);
            this.waveFormPanel.Location = new System.Drawing.Point(54, 7);
            this.waveFormPanel.Name = "waveFormPanel";
            this.waveFormPanel.Size = new System.Drawing.Size(391, 54);
            this.waveFormPanel.TabIndex = 0;
            // 
            // statusLabel
            // 
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Location = new System.Drawing.Point(0, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(391, 54);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.Text = "No data";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // playButton
            // 
            this.playButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.playButton.BorderRadius = 24;
            this.playButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playButton.Enabled = false;
            this.playButton.FlatAppearance.BorderSize = 0;
            this.playButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playButton.ForeColor = System.Drawing.Color.Black;
            this.playButton.ImageIndex = 0;
            this.playButton.ImageSize = new System.Drawing.Size(16, 16);
            this.playButton.Location = new System.Drawing.Point(10, 18);
            this.playButton.Name = "playButton";
            this.playButton.Padding = new System.Windows.Forms.Padding(4);
            this.playButton.Size = new System.Drawing.Size(32, 32);
            this.playButton.TabIndex = 1;
            this.playButton.UseVisualStyleBackColor = false;
            this.playButton.Variant = DeadlockSoundRecorder.Controls.ButtonVariant.Primary;
            // 
            // loudnessLabel
            // 
            this.loudnessLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.loudnessLabel.BackColor = System.Drawing.Color.Transparent;
            this.loudnessLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loudnessLabel.Location = new System.Drawing.Point(291, 0);
            this.loudnessLabel.Name = "loudnessLabel";
            this.loudnessLabel.Size = new System.Drawing.Size(100, 14);
            this.loudnessLabel.TabIndex = 1;
            this.loudnessLabel.Text = "0.0 db";
            this.loudnessLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // AudioPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.playButton);
            this.Controls.Add(this.waveFormPanel);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "AudioPlayer";
            this.Padding = new System.Windows.Forms.Padding(4);
            this.Size = new System.Drawing.Size(452, 68);
            this.waveFormPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel waveFormPanel;
        private RoundedButton playButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label loudnessLabel;
    }
}
