namespace DeadlockSoundRecorder.Tabs
{
    partial class EditorTab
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
            this.customMediaPlayerLabel = new System.Windows.Forms.Label();
            this.originalMediaPlayerLabel = new System.Windows.Forms.Label();
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8 = new System.Windows.Forms.UserControl();
            this.gainLabel = new System.Windows.Forms.Label();
            this.filesTreeViewInfoLabel = new System.Windows.Forms.Label();
            this.effectsLabel = new System.Windows.Forms.Label();
            this.effectControlsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.effectsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.chooseFileButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.effectComboBox = new DeadlockSoundRecorder.Controls.EffectComboBox();
            this.gainSlider = new DeadlockSoundRecorder.Controls.CustomSlider();
            this.deleteSelectedButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.isLoopedSwitch = new DeadlockSoundRecorder.Controls.CustomSwitch();
            this.installButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.createPackButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.importPackButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.packSelect = new DeadlockSoundRecorder.Controls.CustomComboBox();
            this.recordButton = new DeadlockSoundRecorder.Controls.CustomButton();
            this.customAudioPlayer = new DeadlockSoundRecorder.Controls.AudioPlayer();
            this.originalAudioPlayer = new DeadlockSoundRecorder.Controls.AudioPlayer();
            this.filesTreeView = new DeadlockSoundRecorder.CustomTreeView();
            this.SuspendLayout();
            // 
            // customMediaPlayerLabel
            // 
            this.customMediaPlayerLabel.AutoSize = true;
            this.customMediaPlayerLabel.Location = new System.Drawing.Point(298, 107);
            this.customMediaPlayerLabel.Name = "customMediaPlayerLabel";
            this.customMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.customMediaPlayerLabel.TabIndex = 22;
            this.customMediaPlayerLabel.Text = "Custom:";
            // 
            // originalMediaPlayerLabel
            // 
            this.originalMediaPlayerLabel.AutoSize = true;
            this.originalMediaPlayerLabel.Location = new System.Drawing.Point(298, 11);
            this.originalMediaPlayerLabel.Name = "originalMediaPlayerLabel";
            this.originalMediaPlayerLabel.Size = new System.Drawing.Size(45, 13);
            this.originalMediaPlayerLabel.TabIndex = 20;
            this.originalMediaPlayerLabel.Text = "Original:";
            // 
            // object_a47f5b7b_0687_4ec4_afdc_ee35129006a8
            // 
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.BackColor = System.Drawing.SystemColors.Control;
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Location = new System.Drawing.Point(15, 15);
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Name = "object_a47f5b7b_0687_4ec4_afdc_ee35129006a8";
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Size = new System.Drawing.Size(299, 665);
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.TabIndex = 0;
            this.object_a47f5b7b_0687_4ec4_afdc_ee35129006a8.Visible = false;
            // 
            // gainLabel
            // 
            this.gainLabel.AutoSize = true;
            this.gainLabel.Location = new System.Drawing.Point(302, 202);
            this.gainLabel.Name = "gainLabel";
            this.gainLabel.Size = new System.Drawing.Size(82, 13);
            this.gainLabel.TabIndex = 28;
            this.gainLabel.Text = "Recording gain:";
            // 
            // filesTreeViewInfoLabel
            // 
            this.filesTreeViewInfoLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeViewInfoLabel.Location = new System.Drawing.Point(8, 81);
            this.filesTreeViewInfoLabel.Name = "filesTreeViewInfoLabel";
            this.filesTreeViewInfoLabel.Padding = new System.Windows.Forms.Padding(16);
            this.filesTreeViewInfoLabel.Size = new System.Drawing.Size(283, 60);
            this.filesTreeViewInfoLabel.TabIndex = 39;
            this.filesTreeViewInfoLabel.Text = "Set the game folder and decompile sources in the settings to load audio files";
            this.filesTreeViewInfoLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // effectsLabel
            // 
            this.effectsLabel.AutoSize = true;
            this.effectsLabel.Location = new System.Drawing.Point(298, 293);
            this.effectsLabel.Name = "effectsLabel";
            this.effectsLabel.Size = new System.Drawing.Size(43, 13);
            this.effectsLabel.TabIndex = 41;
            this.effectsLabel.Text = "Effects:";
            // 
            // effectControlsPanel
            // 
            this.effectControlsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectControlsPanel.ColumnCount = 3;
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.effectControlsPanel.Location = new System.Drawing.Point(301, 388);
            this.effectControlsPanel.Name = "effectControlsPanel";
            this.effectControlsPanel.RowCount = 1;
            this.effectControlsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.effectControlsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.effectControlsPanel.Size = new System.Drawing.Size(628, 100);
            this.effectControlsPanel.TabIndex = 46;
            // 
            // effectsPanel
            // 
            this.effectsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectsPanel.Location = new System.Drawing.Point(301, 344);
            this.effectsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.effectsPanel.Name = "effectsPanel";
            this.effectsPanel.Size = new System.Drawing.Size(628, 38);
            this.effectsPanel.TabIndex = 47;
            // 
            // chooseFileButton
            // 
            this.chooseFileButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chooseFileButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.chooseFileButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chooseFileButton.Enabled = false;
            this.chooseFileButton.FlatAppearance.BorderSize = 0;
            this.chooseFileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chooseFileButton.ForeColor = System.Drawing.Color.White;
            this.chooseFileButton.Location = new System.Drawing.Point(519, 217);
            this.chooseFileButton.Name = "chooseFileButton";
            this.chooseFileButton.Padding = new System.Windows.Forms.Padding(4);
            this.chooseFileButton.Size = new System.Drawing.Size(123, 30);
            this.chooseFileButton.TabIndex = 48;
            this.chooseFileButton.Text = "Choose File";
            this.chooseFileButton.UseVisualStyleBackColor = false;
            this.chooseFileButton.Click += new System.EventHandler(this.chooseFileButton_Click);
            // 
            // effectComboBox
            // 
            this.effectComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.effectComboBox.DataSource = null;
            this.effectComboBox.DisplayMember = "";
            this.effectComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.effectComboBox.Enabled = false;
            this.effectComboBox.Location = new System.Drawing.Point(301, 310);
            this.effectComboBox.Margin = new System.Windows.Forms.Padding(0);
            this.effectComboBox.Name = "effectComboBox";
            this.effectComboBox.PlaceholderText = "";
            this.effectComboBox.SelectedIndex = -1;
            this.effectComboBox.SelectedItem = null;
            this.effectComboBox.SelectedValue = null;
            this.effectComboBox.Size = new System.Drawing.Size(628, 30);
            this.effectComboBox.TabIndex = 45;
            this.effectComboBox.ValueMember = "";
            // 
            // gainSlider
            // 
            this.gainSlider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gainSlider.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gainSlider.ForeColor = System.Drawing.Color.White;
            this.gainSlider.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.gainSlider.Location = new System.Drawing.Point(301, 215);
            this.gainSlider.Maximum = 12F;
            this.gainSlider.Minimum = -12F;
            this.gainSlider.Name = "gainSlider";
            this.gainSlider.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.gainSlider.Size = new System.Drawing.Size(212, 32);
            this.gainSlider.TabIndex = 38;
            this.gainSlider.Text = "customSlider1";
            this.gainSlider.ThumbColor = System.Drawing.Color.White;
            this.gainSlider.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.gainSlider.TrackEndSubtract = 7;
            this.gainSlider.Value = 12F;
            // 
            // deleteSelectedButton
            // 
            this.deleteSelectedButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteSelectedButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(61)))), ((int)(((byte)(38)))));
            this.deleteSelectedButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteSelectedButton.Enabled = false;
            this.deleteSelectedButton.FlatAppearance.BorderSize = 0;
            this.deleteSelectedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteSelectedButton.ForeColor = System.Drawing.Color.White;
            this.deleteSelectedButton.Location = new System.Drawing.Point(793, 217);
            this.deleteSelectedButton.Name = "deleteSelectedButton";
            this.deleteSelectedButton.Padding = new System.Windows.Forms.Padding(4);
            this.deleteSelectedButton.Size = new System.Drawing.Size(136, 30);
            this.deleteSelectedButton.TabIndex = 37;
            this.deleteSelectedButton.Text = "Delete [DEL]";
            this.deleteSelectedButton.UseVisualStyleBackColor = false;
            this.deleteSelectedButton.Variant = DeadlockSoundRecorder.Controls.ButtonVariant.Destructive;
            this.deleteSelectedButton.Click += new System.EventHandler(this.deleteSelectedButton_Click);
            // 
            // isLoopedSwitch
            // 
            this.isLoopedSwitch.BackColor = System.Drawing.Color.Transparent;
            this.isLoopedSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.isLoopedSwitch.Enabled = false;
            this.isLoopedSwitch.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.isLoopedSwitch.KnobColor = System.Drawing.Color.White;
            this.isLoopedSwitch.Location = new System.Drawing.Point(305, 253);
            this.isLoopedSwitch.Name = "isLoopedSwitch";
            this.isLoopedSwitch.OffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.isLoopedSwitch.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.isLoopedSwitch.Size = new System.Drawing.Size(86, 26);
            this.isLoopedSwitch.TabIndex = 36;
            this.isLoopedSwitch.Text = "Loop";
            // 
            // installButton
            // 
            this.installButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.installButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.installButton.FlatAppearance.BorderSize = 0;
            this.installButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.installButton.ForeColor = System.Drawing.Color.White;
            this.installButton.Location = new System.Drawing.Point(8, 45);
            this.installButton.Name = "installButton";
            this.installButton.Padding = new System.Windows.Forms.Padding(4);
            this.installButton.Size = new System.Drawing.Size(138, 30);
            this.installButton.TabIndex = 35;
            this.installButton.Text = "Install VPK";
            this.installButton.UseVisualStyleBackColor = false;
            this.installButton.Click += new System.EventHandler(this.installButton_Click);
            // 
            // importPackButton
            //
            this.importPackButton.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.importPackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.importPackButton.FlatAppearance.BorderSize = 0;
            this.importPackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.importPackButton.ForeColor = System.Drawing.Color.White;
            this.importPackButton.Location = new System.Drawing.Point(152, 45);
            this.importPackButton.Name = "importPackButton";
            this.importPackButton.Padding = new System.Windows.Forms.Padding(4);
            this.importPackButton.Size = new System.Drawing.Size(138, 30);
            this.importPackButton.TabIndex = 41;
            this.importPackButton.Text = "Import Pack";
            this.importPackButton.UseVisualStyleBackColor = false;
            this.importPackButton.Click += new System.EventHandler(this.importPackButton_Click);
            //
            // createPackButton
            // 
            this.createPackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.createPackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createPackButton.FlatAppearance.BorderSize = 0;
            this.createPackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createPackButton.ForeColor = System.Drawing.Color.White;
            this.createPackButton.Location = new System.Drawing.Point(170, 11);
            this.createPackButton.Name = "createPackButton";
            this.createPackButton.Padding = new System.Windows.Forms.Padding(4);
            this.createPackButton.Size = new System.Drawing.Size(120, 30);
            this.createPackButton.TabIndex = 34;
            this.createPackButton.Text = "Create Pack";
            this.createPackButton.UseVisualStyleBackColor = false;
            this.createPackButton.Click += new System.EventHandler(this.createPackButton_Click);
            // 
            // packSelect
            // 
            this.packSelect.DataSource = null;
            this.packSelect.DisplayMember = "";
            this.packSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.packSelect.Location = new System.Drawing.Point(8, 11);
            this.packSelect.Margin = new System.Windows.Forms.Padding(0);
            this.packSelect.Name = "packSelect";
            this.packSelect.PlaceholderText = "";
            this.packSelect.SelectedIndex = -1;
            this.packSelect.SelectedItem = null;
            this.packSelect.SelectedValue = null;
            this.packSelect.Size = new System.Drawing.Size(159, 30);
            this.packSelect.TabIndex = 33;
            this.packSelect.ValueMember = "";
            // 
            // recordButton
            // 
            this.recordButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.recordButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.recordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.recordButton.Enabled = false;
            this.recordButton.FlatAppearance.BorderSize = 0;
            this.recordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.recordButton.ForeColor = System.Drawing.Color.White;
            this.recordButton.Location = new System.Drawing.Point(648, 217);
            this.recordButton.Name = "recordButton";
            this.recordButton.Padding = new System.Windows.Forms.Padding(4);
            this.recordButton.Size = new System.Drawing.Size(139, 30);
            this.recordButton.TabIndex = 32;
            this.recordButton.Text = "Record [F5]";
            this.recordButton.UseVisualStyleBackColor = false;
            this.recordButton.Click += new System.EventHandler(this.recordButton_Click);
            // 
            // customAudioPlayer
            // 
            this.customAudioPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.customAudioPlayer.AudioFilePath = null;
            this.customAudioPlayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.customAudioPlayer.Location = new System.Drawing.Point(301, 123);
            this.customAudioPlayer.Margin = new System.Windows.Forms.Padding(0);
            this.customAudioPlayer.Name = "customAudioPlayer";
            this.customAudioPlayer.Padding = new System.Windows.Forms.Padding(4);
            this.customAudioPlayer.Size = new System.Drawing.Size(628, 69);
            this.customAudioPlayer.TabIndex = 31;
            this.customAudioPlayer.TrimEnd = System.TimeSpan.Parse("00:00:00");
            this.customAudioPlayer.TrimHandlesEnabled = true;
            this.customAudioPlayer.TrimStart = System.TimeSpan.Parse("00:00:00");
            // 
            // originalAudioPlayer
            // 
            this.originalAudioPlayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.originalAudioPlayer.AudioFilePath = null;
            this.originalAudioPlayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.originalAudioPlayer.Location = new System.Drawing.Point(301, 27);
            this.originalAudioPlayer.Margin = new System.Windows.Forms.Padding(0);
            this.originalAudioPlayer.Name = "originalAudioPlayer";
            this.originalAudioPlayer.Padding = new System.Windows.Forms.Padding(4);
            this.originalAudioPlayer.Size = new System.Drawing.Size(628, 69);
            this.originalAudioPlayer.TabIndex = 30;
            this.originalAudioPlayer.TrimEnd = System.TimeSpan.Parse("00:00:00");
            this.originalAudioPlayer.TrimHandlesEnabled = false;
            this.originalAudioPlayer.TrimStart = System.TimeSpan.Parse("00:00:00");
            // 
            // filesTreeView
            // 
            this.filesTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.filesTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.ForeColor = System.Drawing.Color.White;
            this.filesTreeView.Location = new System.Drawing.Point(8, 81);
            this.filesTreeView.Name = "filesTreeView";
            this.filesTreeView.Padding = new System.Windows.Forms.Padding(4);
            this.filesTreeView.ScrollBarDragColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(235)))), ((int)(((byte)(139)))));
            this.filesTreeView.ScrollBarHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.filesTreeView.ScrollBarThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.filesTreeView.ScrollBarTrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.ScrollBarWidth = 12;
            this.filesTreeView.SelectedNode = null;
            this.filesTreeView.Size = new System.Drawing.Size(283, 407);
            this.filesTreeView.TabIndex = 29;
            this.filesTreeView.TreeBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.filesTreeView.TreeForeColor = System.Drawing.Color.White;
            // 
            // EditorTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chooseFileButton);
            this.Controls.Add(this.effectsPanel);
            this.Controls.Add(this.effectControlsPanel);
            this.Controls.Add(this.effectComboBox);
            this.Controls.Add(this.effectsLabel);
            this.Controls.Add(this.filesTreeViewInfoLabel);
            this.Controls.Add(this.gainSlider);
            this.Controls.Add(this.deleteSelectedButton);
            this.Controls.Add(this.isLoopedSwitch);
            this.Controls.Add(this.installButton);
            this.Controls.Add(this.createPackButton);
            this.Controls.Add(this.importPackButton);
            this.Controls.Add(this.packSelect);
            this.Controls.Add(this.recordButton);
            this.Controls.Add(this.customAudioPlayer);
            this.Controls.Add(this.originalAudioPlayer);
            this.Controls.Add(this.filesTreeView);
            this.Controls.Add(this.gainLabel);
            this.Controls.Add(this.customMediaPlayerLabel);
            this.Controls.Add(this.originalMediaPlayerLabel);
            this.Name = "EditorTab";
            this.Padding = new System.Windows.Forms.Padding(4);
            this.Size = new System.Drawing.Size(939, 498);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label customMediaPlayerLabel;
        private System.Windows.Forms.Label originalMediaPlayerLabel;
        private System.Windows.Forms.UserControl object_a47f5b7b_0687_4ec4_afdc_ee35129006a8;
        private System.Windows.Forms.Label gainLabel;
        private CustomTreeView filesTreeView;
        private Controls.AudioPlayer originalAudioPlayer;
        private Controls.AudioPlayer customAudioPlayer;
        private Controls.CustomButton recordButton;
        private Controls.CustomComboBox packSelect;
        private Controls.CustomButton createPackButton;
        private Controls.CustomButton importPackButton;
        private Controls.CustomButton installButton;
        private Controls.CustomSwitch isLoopedSwitch;
        private Controls.CustomButton deleteSelectedButton;
        private Controls.CustomSlider gainSlider;
        private System.Windows.Forms.Label filesTreeViewInfoLabel;
        private System.Windows.Forms.Label effectsLabel;
        private Controls.EffectComboBox effectComboBox;
        private System.Windows.Forms.TableLayoutPanel effectControlsPanel;
        private System.Windows.Forms.FlowLayoutPanel effectsPanel;
        private Controls.CustomButton chooseFileButton;
    }
}
