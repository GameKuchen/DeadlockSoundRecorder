using DeadlockSoundRecorder.Controls;
using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Services.AudioEffects;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Tabs
{
    public partial class EditorTab : UserControl
    {
        private bool allowClose = false;
        private bool closingInProgress = false;
        private bool isUpdatingIsLoopedSwitch = false;
        private bool isLoadingTrimRange;
        private bool importingPack;

        private String SOURCES_PATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sources");
        private String SOUNDPACK_FOLDER_PATH => Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        private string currentFilePath = null;
        private Soundpack currentSoundpack = null;
        private AudioEffect currentEffect = null;

        public BindingList<string> files = new BindingList<string>();
        public BindingList<Soundpack> soundpacks = new BindingList<Soundpack>();
        public BindingList<string> soundpackNames = new BindingList<string>();

        private readonly AudioRecordingService audioRecordingService = new AudioRecordingService();
        private readonly SoundpackService soundpackService = new SoundpackService();
        private readonly FileBrowserService fileBrowserService = new FileBrowserService();
        private readonly InstallationService installationService = new InstallationService();

        private string[] excludedDirectories = new string[] { "models" };

        public EditorTab()
        {
            InitializeComponent();

            InitializeEffectDragAndDrop();

            filesTreeViewInfoLabel.ForeColor = AppColors.TextTertiary;

            filesTreeView.BackColor = AppColors.BackgroundCard;
            filesTreeView.ScrollBarTrackColor = AppColors.BackgroundCard;
            filesTreeView.TreeBackColor = AppColors.BackgroundCard;
            filesTreeViewInfoLabel.BackColor = AppColors.BackgroundCard;

            filesTreeView.AfterSelect += filesTreeView_AfterSelect;
            packSelect.SelectedValueChanged += PackSelect_SelectedValueChanged;
            filesTreeView.Tree.BeforeExpand += filesTreeView_BeforeExpand;
            gainSlider.ValueChanged += gainSlider_ValueChanged;
            isLoopedSwitch.CheckedChanged += isLoopedSwitch_CheckedChanged;
            effectComboBox.EffectChanged += EffectComboBox_EffectChanged;
            customAudioPlayer.TrimSelectionChanged += CustomAudioPlayer_TrimSelectionChanged;

            gainSlider.Value = ConfigManager.Instance.Config.Gain;

            PopulateSoundpacks();
            PopulateFiles();

            UpdateNodeColors();
        }

        private void CustomAudioPlayer_TrimSelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingTrimRange || importingPack || currentSoundpack == null || string.IsNullOrEmpty(currentFilePath) || string.IsNullOrEmpty(AudioEffectService.Instance.CurrentFilePath))
                return;
            string currentFilePathWithExt = currentFilePath + ".wav";

            AudioEffectsFileConfig existingAudioEffectsFileConfig = AudioEffectService.Instance.GetFileConfig(currentFilePathWithExt);

            if(existingAudioEffectsFileConfig == null)
            {
                existingAudioEffectsFileConfig = AudioEffectService.Instance.CreateFileConfig(
                    new AudioEffectsFileConfig()
                    {
                        FilePath = currentFilePathWithExt
                    }
                );
            }

            existingAudioEffectsFileConfig.TrimStart = customAudioPlayer.TrimStart;
            existingAudioEffectsFileConfig.TrimEnd = customAudioPlayer.TrimEnd;

            SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

            if(soundpackFile != null && soundpackFile.IsLooped)
            {
                float duration = audioRecordingService.GetAudioDuration(
                        Path.Combine(currentSoundpack.FolderPath, soundpackFile.FilePath + ".wav"));

                if (existingAudioEffectsFileConfig != null)
                {
                    TimeSpan trimStart = existingAudioEffectsFileConfig.TrimStart != null ? existingAudioEffectsFileConfig.TrimStart : TimeSpan.Zero;
                    TimeSpan trimEnd = existingAudioEffectsFileConfig.TrimEnd != null ? existingAudioEffectsFileConfig.TrimEnd : TimeSpan.Zero;

                    if (trimEnd == TimeSpan.Zero)
                        trimEnd = TimeSpan.FromSeconds(duration);

                    duration = (float)Math.Max(0, (trimEnd - trimStart).TotalSeconds);
                }

                soundpackService.UpdateLoopedState(
                    currentSoundpack,
                    soundpackFile,
                    packSelect.SelectedValue.ToString(),
                    soundpackFile.IsLooped,
                    duration);
            }

            AudioEffectService.Instance.Save();
        }

        private void InitializeEffectDragAndDrop()
        {
            effectsPanel.AllowDrop = true;

            effectsPanel.DragEnter += Effects_DragEnter;
            effectsPanel.DragOver += Effects_DragOver;
            effectsPanel.DragDrop += Effects_DragDrop;
        }

        private void RegisterEffectButtonDragDrop(AudioEffectButton button)
        {
            button.AllowDrop = true;

            button.DragEnter += Effects_DragEnter;
            button.DragOver += Effects_DragOver;
            button.DragDrop += Effects_DragDrop;
        }


        private void Effects_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(AudioEffectButton))
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void Effects_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(AudioEffectButton))
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void Effects_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(AudioEffectButton)))
                return;

            AudioEffectButton draggedButton =
                e.Data.GetData(typeof(AudioEffectButton)) as AudioEffectButton;

            if (draggedButton == null ||
                !effectsPanel.Controls.Contains(draggedButton))
                return;

            // Convert mouse position to effectsPanel coordinates.
            Point dropPoint = effectsPanel.PointToClient(
                new Point(e.X, e.Y)
            );

            // Get all buttons except the dragged one.
            var buttons = effectsPanel.Controls
                .Cast<Control>()
                .OfType<AudioEffectButton>()
                .Where(button => button != draggedButton)
                .ToList();

            // Find the insertion index.
            int insertIndex = buttons.Count;

            for (int i = 0; i < buttons.Count; i++)
            {
                Rectangle bounds = effectsPanel.RectangleToClient(
                    buttons[i].Parent.RectangleToScreen(buttons[i].Bounds)
                );

                int center = bounds.Left + bounds.Width / 2;

                if (dropPoint.X < center)
                {
                    insertIndex = i;
                    break;
                }
            }

            // Reorder the controls.
            effectsPanel.Controls.SetChildIndex(
                draggedButton,
                insertIndex
            );

            // Update and persist the effect order.
            var orderedEffects = effectsPanel.Controls
                .Cast<Control>()
                .OfType<AudioEffectButton>()
                .Select(button => button.EffectConfig)
                .ToList();

            AudioEffectService.Instance.UpdateEffectOrder(orderedEffects);

            effectsPanel.PerformLayout();
        }

        private void EffectComboBox_EffectChanged(object sender, EventArgs e)
        {
            effectComboBox.SelectedIndex = -1;

            this.ActiveControl = null;

            Type effectType = ((EffectChangedEventArgs)e).effectType;

            if(effectType == null)
            {
                return;
            }

            AudioEffect effect = (AudioEffect)Activator.CreateInstance(effectType);

            AudioEffectService.Instance.AppendEffect(effect);

            LoadEffects();

            SelectEffect(effect.Name);
        }

        private void AppendEffectControls(Type effectType, AudioEffectConfig effectConfig = null)
        {
            effectControlsPanel.Controls.Clear();

            if(effectType == null) {

                currentEffect = null;

                return;
            }

            var effect = (AudioEffect)
                Activator.CreateInstance(effectType);

            currentEffect = effect;

            if (effect.Controls.Count > 0)
            {
                foreach (var control in effect.Controls)
                {
                    AudioEffectControlConfig controlConfig = null;

                    if(effectConfig != null)
                    {
                        controlConfig = effectConfig.ControlConfigs
                            .FirstOrDefault(v => v.Name == control.Name);
                    }

                    AppendEffectControl(control, controlConfig);
                }
            }
        }

        private void AppendEffectControl(AudioEffectControl control, AudioEffectControlConfig controlConfig = null)
        {
            if(control == null)
            {
                throw new Exception("Control can't be null");
            }

            Control controlInput = null;

            switch (control.DataType)
            {
                case "float":
                    controlInput = new CustomSlider
                    {
                        // Order matters here because setter depend on each other, kinda ugly
                        Step = control.Step,
                        Maximum = Convert.ToSingle(control.MaxValue),
                        Minimum = Convert.ToSingle(control.MinValue),
                        // Ooof that conversion
                        Value =  controlConfig != null ? (float)Convert.ToDouble(controlConfig.Value) : Convert.ToSingle(control.DefaultValue ?? control.MinValue),
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0, 0, 4, 0),
                        ValueSuffix = control.ValueSuffix,
                        TrackEndSubtract = 23
                    };

                    ((CustomSlider)controlInput).ValueChanged += (v, e) => OnEffectControlValueChanged(v, e, control);
                    break;
                default:
                    throw new Exception($"Unsupported control data type: {control.DataType}");
            }

            var controlLabel = new Label
            {
                Text = control.Label,
                AutoSize = true,
                ForeColor = AppColors.TextPrimary
            };

            var controlPanel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Top,
                Margin = new Padding(4),
            };

            controlPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize)
            );

            controlPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            controlInput.Dock = DockStyle.Top;

            controlPanel.Controls.Add(controlLabel, 0, 0);
            controlPanel.Controls.Add(controlInput, 0, 1);

            effectControlsPanel.Controls.Add(controlPanel);
        }

        private void OnEffectControlValueChanged(object sender, EventArgs e, AudioEffectControl control)
        {
            object value = null;

            if (sender is CustomSlider slider)
            {
                value = slider.Value;
            }

            AudioEffectService.Instance.UpdateEffectControlValue(currentEffect, control, value);

            return;
        }

        private void recordButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(
                SOUNDPACK_FOLDER_PATH,
                packSelect.SelectedValue.ToString(),
                $"{currentFilePath}.wav"
            );

            customAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.AudioFilePath = null;

            originalAudioPlayer.StopAndDisposePlayback();

            audioRecordingService.StartRecording(
                filePath,
                ConfigManager.Instance.Config.MicrophoneDeviceIndex,
                gainSlider.Value
            );

            packSelect.Enabled = false;
            importPackButton.Enabled = false;
            createPackButton.Enabled = false;
            filesTreeView.Enabled = false;
            chooseFileButton.Enabled = false;
            deleteSelectedButton.Enabled = false;
            installButton.Enabled = false;
            recordButton.Text = "Stop [F5]";

            recordButton.Click -= recordButton_Click;
            recordButton.Click += recordButton_ClickStop;
        }

        private async void recordButton_ClickStop(object sender, EventArgs e)
        {
            recordButton.Click -= recordButton_ClickStop;
            recordButton.Text = "Stopping...";
            recordButton.Enabled = false;

            try
            {
                string customFilePath = Path.Combine(
                    SOUNDPACK_FOLDER_PATH,
                    packSelect.SelectedValue.ToString(),
                    $"{currentFilePath}.wav"
                );

                await audioRecordingService.StopRecordingAsync();

                AudioEffectService.Instance.ResetCurrentTrimSpan();

                currentSoundpack.LoadSoundpackFiles();

                UpdateNodeColors();

                SetCurrentFile(customFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recording error");
            }
            finally
            {
                packSelect.Enabled = true;
                importPackButton.Enabled = true;
                createPackButton.Enabled = true;
                filesTreeView.Enabled = currentSoundpack != null;
                chooseFileButton.Enabled = true;
                deleteSelectedButton.Enabled = File.Exists(Path.Combine(currentSoundpack.FolderPath, currentFilePath + ".wav"));
                installButton.Enabled = true;
                recordButton.Text = "Record [F5]";
                recordButton.Enabled = true;
                recordButton.Click += recordButton_Click;
            }
        }

        private void PackSelect_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedName = packSelect.SelectedValue as string;
            currentSoundpack = soundpacks.FirstOrDefault(sp => sp.Name == selectedName);
            filesTreeView.Enabled = currentSoundpack != null && !importingPack;
            if (currentSoundpack == null)
            {
                recordButton.Enabled = false;
                chooseFileButton.Enabled = false;
                return;
            }

            currentSoundpack.LoadEncoding();
            currentSoundpack.LoadSoundpackFiles();

            AudioEffectService.Instance.LoadSoundpack(currentSoundpack);

            UpdateNodeColors();
            if (filesTreeView.SelectedNode != null && !importingPack)
                filesTreeView_AfterSelect(this, new TreeViewEventArgs(filesTreeView.SelectedNode));
        }

        private void createPackButton_Click(object sender, EventArgs e)
        {
            string input = PromptDialog.Show(
                "Create new pack",
                "Enter pack name:",
                "New Pack"
            );

            if (soundpacks.Any(sp => sp.Name == input))
            {
                MessageBox.Show("A pack with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            if (input != null)
            {
                soundpackService.CreateSoundpack(SOUNDPACK_FOLDER_PATH, input);

                soundpacks.Add(new Soundpack(input, new List<SoundpackFile>(), Path.Combine(SOUNDPACK_FOLDER_PATH, input)));
                soundpackNames.Add(input);

                packSelect.SelectedItem = input;
            }
        }

        private async void importPackButton_Click(object sender, EventArgs e)
        {
            if (audioRecordingService.IsRecording || importingPack)
            {
                MessageBox.Show("Finish recording before importing a profile.");
                return;
            }

            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the old soundpack folder (e.g. Billy test), containing the sounds folder.";
                dialog.ShowNewFolderButton = false;
                string baseFolder = SOUNDPACK_FOLDER_PATH;
                if (Directory.Exists(baseFolder))
                    dialog.SelectedPath = baseFolder;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string source = dialog.SelectedPath;
                string name = PromptDialog.Show("Import soundpack", "Name of the new profile:", Path.GetFileName(source) + " imported");
                if (name == null)
                    return;

                importingPack = true;
                importPackButton.Enabled = false;
                createPackButton.Enabled = false;
                recordButton.Enabled = false;
                chooseFileButton.Enabled = false;
                deleteSelectedButton.Enabled = false;
                installButton.Enabled = false;
                filesTreeView.Enabled = false;
                packSelect.Enabled = false;
                try
                {
                    Soundpack imported = await Task.Run(() => soundpackService.ImportSoundpack(baseFolder, source, name));
                    soundpacks.Add(imported);
                    soundpackNames.Add(imported.Name);
                    packSelect.SelectedItem = imported.Name;
                    MessageBox.Show($"Imported {imported.Files.Count} WAV recordings into {imported.Name}. The original profile has not been changed.", "Import complete");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Import failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    importingPack = false;
                    importPackButton.Enabled = true;
                    createPackButton.Enabled = true;
                    installButton.Enabled = currentSoundpack != null;
                    packSelect.Enabled = true;
                    filesTreeView.Enabled = currentSoundpack != null;
                    if (filesTreeView.SelectedNode != null)
                        filesTreeView_AfterSelect(this, new TreeViewEventArgs(filesTreeView.SelectedNode));
                }
            }
        }

        private void UpdateNodeColors()
        {
            foreach (TreeNode node in filesTreeView.Nodes)
            {
                UpdateNodeColor(node);
            }
        }


        private void UpdateNodeColor(TreeNode node)
        {
            if (node.Text == "Loading...")
            {
                return;
            }

            if (!(node.Tag is string path))
            {
                return;
            }

            if (currentSoundpack == null)
            {
                return;
            }

            string relativePath = path
                .Substring(SOURCES_PATH.Length)
                .TrimStart(Path.DirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '\\');

            if (File.Exists(path))
            {
                relativePath = Path.ChangeExtension(relativePath, null);

                node.ForeColor = currentSoundpack.Files.Any(soundpackFile =>
                    string.Equals(soundpackFile.FilePath, relativePath, StringComparison.OrdinalIgnoreCase))
                        ? AppColors.Primary
                        : filesTreeView.ForeColor;

                return;
            }

            if (Directory.Exists(path))
            {
                bool containsSound = currentSoundpack.Files.Any(soundpackFile =>
                    soundpackFile.FilePath.StartsWith(relativePath + "\\", StringComparison.OrdinalIgnoreCase));

                node.ForeColor = containsSound
                    ? AppColors.Primary
                    : filesTreeView.ForeColor;

                foreach (TreeNode child in node.Nodes)
                {
                    UpdateNodeColor(child);
                }
            }
        }

        private void UpdateParentColors(TreeNode node)
        {
            TreeNode parent = node.Parent;

            while (parent != null)
            {
                if (parent.Tag is string path && Directory.Exists(path))
                {
                    string relativePath = path
                        .Substring(SOURCES_PATH.Length)
                        .TrimStart(Path.DirectorySeparatorChar)
                        .Replace(Path.DirectorySeparatorChar, '\\');

                    bool containsSound = currentSoundpack.Files.Any(soundpackFile =>
                        soundpackFile.FilePath.StartsWith(relativePath + "\\",
                            StringComparison.OrdinalIgnoreCase));

                    parent.ForeColor = containsSound
                        ? AppColors.Primary
                        : filesTreeView.ForeColor;
                }

                parent = parent.Parent;
            }
        }


        public void PopulateSoundpacks()
        {
            soundpacks = new BindingList<Soundpack>(soundpackService.GetSoundpacks(SOUNDPACK_FOLDER_PATH));
            soundpackNames = new BindingList<string>(soundpacks.Select(sp => sp.Name).ToList());

            packSelect.DataSource = soundpackNames;
        }

        private void AddDirectoryNode(TreeNodeCollection nodes, string directory)
        {
            TreeNode node = nodes.Add(Path.GetFileName(directory));

            // Store the actual directory path.
            node.Tag = directory;

            // Dummy child makes the folder expandable.
            node.Nodes.Add(new TreeNode("Loading..."));
        }

        private void AddFileNode(TreeNodeCollection nodes, string file)
        {
            string name = Path.GetFileNameWithoutExtension(file);

            TreeNode node = nodes.Add(name);

            // Store the actual file path.
            node.Tag = file;
        }

        private void filesTreeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;

            if (!(node.Tag is string path) || !Directory.Exists(path))
                return;

            if (node.Nodes.Count != 1 ||
                node.Nodes[0].Text != "Loading...")
                return;

            filesTreeView.Tree.BeginUpdate();

            try
            {
                node.Nodes.Clear();

                foreach (string directory in fileBrowserService.GetDirectories(path))
                {
                    AddDirectoryNode(node.Nodes, directory);
                }

                foreach (string file in fileBrowserService.GetAudioFiles(path))
                {
                    AddFileNode(node.Nodes, file);
                }

                // Highlight parent and all newly loaded children.
                UpdateNodeColor(node);
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }
        }

        public void PopulateFiles()
        {
            filesTreeView.Tree.BeginUpdate();

            List <string> directories = fileBrowserService.GetDirectories(SOURCES_PATH);

            filesTreeViewInfoLabel.Visible = directories.Count == 0;

            try
            {
                filesTreeView.Nodes.Clear();

                // Add only top-level directories.
                foreach (string directory in directories)
                {
                    if (!excludedDirectories.Contains(Path.GetFileName(directory)))
                    {
                        AddDirectoryNode(filesTreeView.Nodes, directory);
                    }
                }

                // Add supported audio files directly inside the root directory.
                foreach (string file in fileBrowserService.GetAudioFiles(SOURCES_PATH))
                {
                    AddFileNode(filesTreeView.Nodes, file);
                }

                if(filesTreeView.Nodes.Count == 1 && filesTreeView.Nodes[0].Nodes.Count > 0)
                {
                    filesTreeView.Nodes[0].Expand();
                }
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }
        }

        private void filesTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode selectedNode = e.Node;

            currentFilePath = null;
            originalAudioPlayer.AudioFilePath = null;
            customAudioPlayer.AudioFilePath = null;
            originalAudioPlayer.AudioFilePath = null;
            currentEffect = null;

            isUpdatingIsLoopedSwitch = true;
            isLoopedSwitch.Checked = false;
            isUpdatingIsLoopedSwitch = false;

            recordButton.Enabled = false;
            deleteSelectedButton.Enabled = false;
            isLoopedSwitch.Enabled = false;
            effectComboBox.Enabled = false;
            chooseFileButton.Enabled = false;

            effectsPanel.Controls.Clear();
            effectControlsPanel.Controls.Clear();

            AudioEffectService.Instance.CurrentFilePath = null;

            if (currentSoundpack != null && selectedNode != null && selectedNode.Tag is string sourceFile && File.Exists(sourceFile))
            {
                currentFilePath = selectedNode.FullPath;
                string filePath = Path.GetFullPath(sourceFile);

                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"File not found: {filePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                recordButton.Enabled = true;
                chooseFileButton.Enabled = true;

                originalAudioPlayer.AudioFilePath = filePath;

                SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, selectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

                if (soundpackFile != null)
                {
                    string customFilePath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packSelect.SelectedValue.ToString(), $"{selectedNode.FullPath}.wav"));

                    if (!File.Exists(customFilePath))
                    {
                        MessageBox.Show($"Custom file not found: {customFilePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    SetCurrentFile(customFilePath);

                    LoadEffects();

                    AudioEffectsFileConfig fileConfig = AudioEffectService.Instance.GetCurrentFileConfig();

                    if(fileConfig != null && (fileConfig.TrimStart > TimeSpan.Zero || fileConfig.TrimEnd > TimeSpan.Zero))
                    {
                        isLoadingTrimRange = true;
                        try
                        {
                            TimeSpan end = fileConfig.TrimEnd == TimeSpan.Zero
                                ? TimeSpan.FromSeconds(audioRecordingService.GetAudioDuration(customFilePath))
                                : fileConfig.TrimEnd;
                            customAudioPlayer.SetTrimRange(fileConfig.TrimStart, end);
                        }
                        finally { isLoadingTrimRange = false; }
                    }

                    isUpdatingIsLoopedSwitch = true;
                    isLoopedSwitch.Checked = soundpackFile.IsLooped;
                    isUpdatingIsLoopedSwitch = false;

                    customAudioPlayer.AudioFilePath = customFilePath;
                    
                    if(ConfigManager.Instance.Config.AutoPlayAudio)
                    {
                        customAudioPlayer.Play();
                    }
                }
                else
                {
                    if (ConfigManager.Instance.Config.AutoPlayAudio)
                    {
                        originalAudioPlayer.Play();
                    }
                }
            }
        }

        private void LoadEffects()
        {
            effectsPanel.Controls.Clear();

            AudioEffectsFileConfig fileConfig = AudioEffectService.Instance.GetCurrentFileConfig();

            if (fileConfig == null)
            {
                return;
            }

            fileConfig.Effects.Sort(SortHelper.SortAudioEffects);

            foreach (AudioEffectConfig effect in fileConfig.Effects) {
                AudioEffectButton effectButton = new AudioEffectButton(effect)
                {
                    Text = effect.Name,
                    Margin = new Padding(0, 0, 4, 0),
                    Variant = currentEffect?.Name == effect.Name ? ButtonVariant.Primary : ButtonVariant.Secondary
                };

                effectButton.OnClick += (s, e) => OnEffectButtonClick(s, e, effect);
                effectButton.OnDelete += (s, e) => OnEffectButtonDelete(s, e, effect);

                RegisterEffectButtonDragDrop(effectButton);

                effectsPanel.Controls.Add(effectButton);
            }
        }

        private void OnEffectButtonClick(object sender, EventArgs e, AudioEffectConfig effectConfig)
        {
            SelectEffect(effectConfig.Name, effectConfig);
        }

        private void OnEffectButtonDelete(object sender, EventArgs e, AudioEffectConfig effectConfig)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this audio effect? This action cannot be undone.",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            if(currentEffect?.Name == effectConfig.Name)
            {
                effectControlsPanel.Controls.Clear();

                currentEffect = null;
            }

            AudioEffectService.Instance.RemoveEffect(effectConfig);

            LoadEffects();
        }

        private void SelectEffect(string Name, AudioEffectConfig effectConfig = null)
        {
            Type effectType = AudioEffectService.Instance.GetEffectTypeByName(Name);

            AppendEffectControls(effectType, effectConfig);

            foreach (AudioEffectButton button in effectsPanel.Controls)
            {
                if(button.EffectConfig.Name == Name)
                {
                    button.Variant = ButtonVariant.Primary;
                } else
                {
                    button.Variant = ButtonVariant.Secondary;
                }
            }
        }

        private async void installButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ConfigManager.Instance.Config.GameFolderPath))
            {
                MessageBox.Show("Set game folder first");

                return;
            }

            using (ProcessOutputDialog dialog = new ProcessOutputDialog())
            {
                var closed = new TaskCompletionSource<bool>();

                dialog.FormClosed += (s, args) => closed.TrySetResult(true);

                dialog.Show(this);

                if (await installationService.InstallVPK(packSelect.SelectedValue.ToString(), dialog))
                {
                    dialog.AppendOutput("Installation finished successfully.");
                }
                else
                {
                    dialog.AppendOutput("Installation failed.");
                }

                await closed.Task;
            }
        }
        
        private void gainSlider_ValueChanged(object sender, EventArgs e)
        {
            ConfigManager.Instance.Config.Gain = gainSlider.Value;

            ConfigManager.Instance.Save();
        }

        public void ToggleRecording()
        {
            recordButton.PerformClick();
        }

        public async Task<bool> PrepareForClosingAsync()
        {
            if (!allowClose && audioRecordingService.IsRecording)
            {
                if (!closingInProgress)
                {
                    closingInProgress = true;
                    await CloseAfterRecordingStopsAsync();
                }

                return false;
            }

            filesTreeView.Tree.BeginUpdate();

            try
            {
                filesTreeView.Nodes.Clear();
            }
            finally
            {
                filesTreeView.Tree.EndUpdate();
            }

            originalAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.StopAndDisposePlayback();

            originalAudioPlayer.AudioFilePath = null;
            customAudioPlayer.AudioFilePath = null;

            return true;
        }

        private async Task CloseAfterRecordingStopsAsync()
        {
            try
            {
                await audioRecordingService.WaitForRecordingToStopAsync();

                allowClose = true;
            }
            finally
            {
                closingInProgress = false;
            }
        }

        private void deleteSelectedButton_Click(object sender, EventArgs e)
        {
            DeleteSelected();
        }

        public void DeleteSelected()
        {
            // Kinda ass but works
            if (!deleteSelectedButton.Enabled)
            {
                return;
            }

            customAudioPlayer.StopAndDisposePlayback();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this audio file? This action cannot be undone.",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            customAudioPlayer.AudioFilePath = null;

            soundpackService.DeleteSoundpackFile(packSelect.SelectedValue.ToString(), $"{filesTreeView.SelectedNode.FullPath}.wav");

            currentSoundpack.Files.Remove(currentSoundpack.Files.FirstOrDefault(f => string.Equals(f.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase)));
            UpdateNodeColors();
            UpdateParentColors(filesTreeView.SelectedNode.Parent);
        }

        private void isLoopedSwitch_CheckedChanged(object sender, EventArgs e)
        {
            if(isUpdatingIsLoopedSwitch)
            {
                return;
            }

            if (filesTreeView.SelectedNode != null)
            {
                SoundpackFile soundpackFile = currentSoundpack.Files.FirstOrDefault(spf =>
                    string.Equals(spf.FilePath, filesTreeView.SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase));

                if (soundpackFile != null)
                {
                    soundpackFile.IsLooped = isLoopedSwitch.Checked;

                    float duration = audioRecordingService.GetAudioDuration(
                        Path.Combine(currentSoundpack.FolderPath, soundpackFile.FilePath + ".wav"));

                    AudioEffectsFileConfig fileConfig = AudioEffectService.Instance.GetCurrentFileConfig();

                    if (fileConfig != null)
                    {
                        TimeSpan trimStart = fileConfig.TrimStart != null ? fileConfig.TrimStart : TimeSpan.Zero;
                        TimeSpan trimEnd = fileConfig.TrimEnd != null ? fileConfig.TrimEnd : TimeSpan.Zero;

                        if (trimEnd == TimeSpan.Zero)
                            trimEnd = TimeSpan.FromSeconds(duration);

                        duration = (float)Math.Max(0, (trimEnd - trimStart).TotalSeconds);
                    }

                    soundpackService.UpdateLoopedState(
                        currentSoundpack,
                        soundpackFile,
                        packSelect.SelectedValue.ToString(),
                        isLoopedSwitch.Checked,
                        duration);
                }
            }
        }

        private void SetCurrentFile(string filePath)
        {
            deleteSelectedButton.Enabled = true;

            isUpdatingIsLoopedSwitch = true;
            isLoopedSwitch.Enabled = true;
            isUpdatingIsLoopedSwitch = false;

            effectComboBox.Enabled = true;

            customAudioPlayer.AudioFilePath = filePath;

            AudioEffectService.Instance.CurrentFilePath = filePath;
        }

        private void chooseFileButton_Click(object sender, EventArgs e)
        {
            string filePath = PromptHelper.BrowseForFile(
                null,
                "Audio files (*.mp3;*.wav)|*.mp3;*.wav",
                "Select Audio File"
            );

            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }

            string targetFilePath = Path.Combine(
                currentSoundpack.FolderPath,
                currentFilePath + ".wav"
            );

            customAudioPlayer.StopAndDisposePlayback();
            customAudioPlayer.AudioFilePath = null;

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(targetFilePath)
                );

                string extension = Path.GetExtension(filePath).ToLowerInvariant();

                switch (extension)
                {
                    case ".wav":
                        File.Copy(filePath, targetFilePath, true);
                        break;

                    case ".mp3":
                        using (var reader = new MediaFoundationReader(filePath))
                        {
                            WaveFileWriter.CreateWaveFile(
                                targetFilePath,
                                reader
                            );
                        }
                        break;

                    default:
                        MessageBox.Show("Unsupported audio format.");
                        return;
                }

                AudioEffectService.Instance.ResetCurrentTrimSpan();

                currentSoundpack.LoadSoundpackFiles();

                UpdateNodeColors();

                SetCurrentFile(targetFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to import audio file:\n{ex.Message}",
                    "Import Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
