
using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using DeadlockSoundRecorder.Services.AudioEffects;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace DeadlockSoundRecorder.Controls
{
    public partial class AudioPlayer : UserControl
    {
        private string _audioFilePath;
        private float[] _waveformSamples = Array.Empty<float>();

        private AudioFileReader _audioReader;
        private WaveOutEvent _waveOut;

        private readonly System.Windows.Forms.Timer _playbackTimer = new System.Windows.Forms.Timer();

        private bool _isPlaying;
        private bool _isDragging;

        private float _progress;

        private float[] _waveformMin = Array.Empty<float>();
        private float[] _waveformMax = Array.Empty<float>();

        private bool _resumeAfterDrag;

        private int _loudnessAnalysisVersion;

        private AudioEffect[][] _effectChains;
        private AudioEffectSampleProvider _effectProvider;

        private enum TrimHandle
        {
            None,
            Start,
            End
        }

        private TrimHandle _activeTrimHandle = TrimHandle.None;

        private bool _trimHandlesEnabled = true;

        private float _trimStartPosition = 0f;
        private float _trimEndPosition = 1f;

        private TimeSpan _audioDuration = TimeSpan.Zero;

        private const float MinimumTrimDurationSeconds = 0.01f;

        /// <summary>
        /// Limits playback to the selected trim end.
        /// The provider dynamically checks the current reader position,
        /// allowing seeking and changing the trim selection.
        /// </summary>
        private sealed class TrimEndSampleProvider : ISampleProvider
        {
            private readonly AudioFileReader _reader;
            private readonly ISampleProvider _source;
            private readonly Func<TimeSpan> _getTrimEnd;

            public WaveFormat WaveFormat => _source.WaveFormat;

            public TrimEndSampleProvider(
                AudioFileReader reader,
                Func<TimeSpan> getTrimEnd)
            {
                _reader = reader;
                _source = reader;
                _getTrimEnd = getTrimEnd;
            }

            public int Read(float[] buffer, int offset, int count)
            {
                TimeSpan remaining = _getTrimEnd() - _reader.CurrentTime;

                if (remaining <= TimeSpan.Zero)
                    return 0;

                long remainingFrames = (long)(
                    remaining.TotalSeconds * WaveFormat.SampleRate);

                int remainingSamples = (int)Math.Min(
                    count,
                    remainingFrames * WaveFormat.Channels);

                if (remainingSamples <= 0)
                    return 0;

                return _source.Read(
                    buffer,
                    offset,
                    remainingSamples);
            }
        }

        /// <summary>
        /// Raised whenever the trim selection changes.
        /// </summary>
        public event EventHandler TrimSelectionChanged;

        /// <summary>
        /// Enables or disables the trimming handles.
        /// </summary>
        public bool TrimHandlesEnabled
        {
            get => _trimHandlesEnabled;
            set
            {
                if (_trimHandlesEnabled == value)
                    return;

                _trimHandlesEnabled = value;

                _activeTrimHandle = TrimHandle.None;

                waveFormPanel.Invalidate();
            }
        }

        /// <summary>
        /// Selected start position relative to the original audio file.
        /// </summary>
        public TimeSpan TrimStart
        {
            get => TimeSpan.FromSeconds(
                _audioDuration.TotalSeconds * _trimStartPosition);

            set
            {
                if (_audioDuration <= TimeSpan.Zero)
                    return;

                float position = (float)(
                    value.TotalSeconds / _audioDuration.TotalSeconds);

                position = Math.Max(0f, Math.Min(position, 1f));

                float minimumGap = MinimumTrimDurationSeconds /
                    (float)_audioDuration.TotalSeconds;

                _trimStartPosition = Math.Min(
                    position,
                    _trimEndPosition - minimumGap);

                _trimStartPosition = Math.Max(0f, _trimStartPosition);

                OnTrimSelectionChanged();
            }
        }

        /// <summary>
        /// Selected end position relative to the original audio file.
        /// </summary>
        public TimeSpan TrimEnd
        {
            get => TimeSpan.FromSeconds(
                _audioDuration.TotalSeconds * _trimEndPosition);

            set
            {
                if (_audioDuration <= TimeSpan.Zero)
                    return;

                float position = (float)(
                    value.TotalSeconds / _audioDuration.TotalSeconds);

                position = Math.Max(0f, Math.Min(position, 1f));

                float minimumGap = MinimumTrimDurationSeconds /
                    (float)_audioDuration.TotalSeconds;

                _trimEndPosition = Math.Max(
                    position,
                    _trimStartPosition + minimumGap);

                _trimEndPosition = Math.Min(1f, _trimEndPosition);

                OnTrimSelectionChanged();
            }
        }

        public string AudioFilePath
        {
            get => _audioFilePath;
            set
            {
                loudnessLabel.Text = string.Empty;

                if (_audioFilePath == value)
                    return;

                StopAndDisposePlayback();

                _audioFilePath = value;
                _progress = 0;
                _waveformSamples = Array.Empty<float>();

                _audioDuration = TimeSpan.Zero;

                _trimStartPosition = 0f;
                _trimEndPosition = 1f;

                _activeTrimHandle = TrimHandle.None;

                waveFormPanel.Invalidate();

                if (!string.IsNullOrEmpty(value))
                {
                    _ = LoadWaveformAsync();
                    _ = AnalyzeLoudnessAsync();
                }
                else
                {
                    _waveformMin = Array.Empty<float>();
                    _waveformMax = Array.Empty<float>();

                    playButton.Enabled = false;

                    UpdateStatusLabel();
                }
            }
        }

        public AudioPlayer()
        {
            InitializeComponent();

            UpdatePlayButton();

            BackColor = AppColors.BackgroundCard;
            waveFormPanel.BackColor = AppColors.BackgroundCard;

            statusLabel.ForeColor = AppColors.TextTertiary;
            loudnessLabel.ForeColor = AppColors.TextTertiary;
            loudnessLabel.Text = string.Empty;

            waveFormPanel.Paint += WaveFormPanel_Paint;

            waveFormPanel.Resize += (s, e) =>
            {
                if (_waveformSamples.Length > 0)
                {
                    BuildWaveformCache();
                    waveFormPanel.Invalidate();
                }
            };

            waveFormPanel.MouseDown += WaveFormPanel_MouseDown;
            waveFormPanel.MouseMove += WaveFormPanel_MouseMove;
            waveFormPanel.MouseUp += WaveFormPanel_MouseUp;

            playButton.Click += PlayButton_Click;

            _playbackTimer.Interval = 30;
            _playbackTimer.Tick += PlaybackTimer_Tick;

            AudioEffectService.Instance.EffectControlChanged +=
                AudioEffectService_EffectControlChanged;

            AudioEffectService.Instance.EffectAdded +=
                AudioEffectService_EffectAdded;

            AudioEffectService.Instance.EffectRemoved +=
                AudioEffectService_EffectRemoved;

            Disposed += (s, e) =>
            {
                StopAndDisposePlayback();

                _playbackTimer.Dispose();

                _effectChains = null;
                _effectProvider = null;

                AudioEffectService.Instance.EffectControlChanged -=
                    AudioEffectService_EffectControlChanged;

                AudioEffectService.Instance.EffectAdded -=
                    AudioEffectService_EffectAdded;

                AudioEffectService.Instance.EffectRemoved -=
                    AudioEffectService_EffectRemoved;
            };
        }

        private void OnTrimSelectionChanged()
        {
            waveFormPanel.Invalidate();

            TrimSelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private void AudioEffectService_EffectControlChanged(
            string filePath,
            string effectName,
            string controlName,
            object value)
        {
            if (filePath != AudioFilePath)
                return;

            if (_effectChains == null)
                return;

            foreach (var chain in _effectChains)
            {
                foreach (var effect in chain)
                {
                    if (effect.Name != effectName)
                        continue;

                    effect.UpdateControl(controlName, value);
                }
            }

            _ = AnalyzeLoudnessAsync();
        }

        private void AudioEffectService_EffectAdded(
            string filePath,
            AudioEffectConfig effectConfig)
        {
            if (filePath != AudioFilePath || effectConfig == null)
                return;

            if (_audioReader != null)
                RebuildEffectPipeline();

            _ = AnalyzeLoudnessAsync();
        }

        private void AudioEffectService_EffectRemoved(
            string filePath,
            AudioEffectConfig effectConfig)
        {
            if (filePath != AudioFilePath)
                return;

            if (_audioReader != null)
                RebuildEffectPipeline();

            _ = AnalyzeLoudnessAsync();
        }

        private void WaveFormPanel_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            int width = waveFormPanel.ClientSize.Width;

            if (width <= 0)
                return;

            if (TrimHandlesEnabled && _audioDuration > TimeSpan.Zero)
            {
                int startX = (int)(_trimStartPosition * width);
                int endX = (int)(_trimEndPosition * width);

                const int handleHitWidth = 10;

                if (Math.Abs(e.X - startX) <= handleHitWidth)
                {
                    _activeTrimHandle = TrimHandle.Start;
                }
                else if (Math.Abs(e.X - endX) <= handleHitWidth)
                {
                    _activeTrimHandle = TrimHandle.End;
                }

                if (_activeTrimHandle != TrimHandle.None)
                {
                    _resumeAfterDrag = _isPlaying;

                    waveFormPanel.Capture = true;

                    if (_resumeAfterDrag)
                    {
                        _waveOut.Pause();
                        _playbackTimer.Stop();
                    }

                    return;
                }
            }

            _isDragging = true;
            _resumeAfterDrag = _isPlaying;

            waveFormPanel.Capture = true;

            if (_resumeAfterDrag)
            {
                _waveOut.Pause();
                _playbackTimer.Stop();
            }

            SeekToPosition(e.X);
        }

        private void WaveFormPanel_MouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (_activeTrimHandle != TrimHandle.None)
            {
                UpdateTrimPosition(e.X);
                return;
            }

            if (!_isDragging)
                return;

            SeekToPosition(e.X);
        }

        private void WaveFormPanel_MouseUp(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _isDragging = false;
            _activeTrimHandle = TrimHandle.None;

            waveFormPanel.Capture = false;

            if (_resumeAfterDrag)
            {
                if (_audioReader != null)
                {
                    if (_audioReader.CurrentTime < TrimStart ||
                        _audioReader.CurrentTime >= TrimEnd)
                    {
                        _audioReader.CurrentTime = TrimStart;
                        _progress = _trimStartPosition;
                    }
                }

                if (_waveOut != null)
                {
                    _waveOut.Play();
                    _playbackTimer.Start();
                }
            }

            _resumeAfterDrag = false;

            waveFormPanel.Invalidate();
        }

        private void UpdateTrimPosition(int mouseX)
        {
            if (!_trimHandlesEnabled ||
                _audioDuration <= TimeSpan.Zero ||
                _activeTrimHandle == TrimHandle.None)
                return;

            int width = waveFormPanel.ClientSize.Width;

            if (width <= 0)
                return;

            float newPosition = Math.Max(
                0f,
                Math.Min(mouseX / (float)width, 1f));

            float minimumGap = (float)(
                MinimumTrimDurationSeconds /
                _audioDuration.TotalSeconds);

            minimumGap = Math.Min(minimumGap, 1f);

            float oldPosition;

            if (_activeTrimHandle == TrimHandle.Start)
            {
                oldPosition = _trimStartPosition;

                newPosition = Math.Max(
                    0f,
                    Math.Min(newPosition, _trimEndPosition - minimumGap));

                if (Math.Abs(newPosition - oldPosition) < 0.000001f)
                    return;

                _trimStartPosition = newPosition;
            }
            else
            {
                oldPosition = _trimEndPosition;

                newPosition = Math.Min(
                    1f,
                    Math.Max(newPosition, _trimStartPosition + minimumGap));

                if (Math.Abs(newPosition - oldPosition) < 0.000001f)
                    return;

                _trimEndPosition = newPosition;
            }

            InvalidateTrimHandleChange(oldPosition, newPosition);

            if (_audioReader != null)
            {
                float currentPosition = (float)(
                    _audioReader.CurrentTime.TotalSeconds /
                    _audioDuration.TotalSeconds);

                if (currentPosition < _trimStartPosition ||
                    currentPosition >= _trimEndPosition)
                {
                    float oldProgress = _progress;

                    _audioReader.CurrentTime = TimeSpan.FromSeconds(
                        _audioDuration.TotalSeconds * _trimStartPosition);

                    _progress = _trimStartPosition;

                    InvalidateProgressChange(oldProgress, _progress);
                }
            }

            TrimSelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private void SeekToPosition(int mouseX)
        {
            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            EnsurePlaybackInitialized();

            int width = waveFormPanel.ClientSize.Width;

            if (width <= 0)
                return;

            float oldProgress = _progress;

            float position = Math.Max(
                _trimStartPosition,
                Math.Min(mouseX / (float)width, _trimEndPosition));

            _audioReader.CurrentTime = TimeSpan.FromSeconds(
                _audioReader.TotalTime.TotalSeconds * position);

            _progress = position;

            InvalidateProgressChange(oldProgress, _progress);
        }

        private void InvalidateProgressChange(
            float oldProgress,
            float newProgress)
        {
            int width = waveFormPanel.ClientSize.Width;
            int height = waveFormPanel.ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            int oldX = (int)Math.Round(oldProgress * width);
            int newX = (int)Math.Round(newProgress * width);

            int left = Math.Max(0, Math.Min(oldX, newX) - 2);
            int right = Math.Min(width, Math.Max(oldX, newX) + 3);

            if (right > left)
                waveFormPanel.Invalidate(
                    new Rectangle(left, 0, right - left, height));
        }

        private void RebuildEffectPipeline()
        {
            if (_audioReader == null)
                return;

            bool wasPlaying = _isPlaying;
            TimeSpan currentPosition = _audioReader.CurrentTime;

            _playbackTimer.Stop();
            _isPlaying = false;

            if (_waveOut != null)
            {
                _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }

            _effectProvider = null;

            _audioReader.Dispose();
            _audioReader = null;

            EnsurePlaybackInitialized();

            if (currentPosition < TrimStart ||
                currentPosition >= TrimEnd)
            {
                currentPosition = TrimStart;
            }

            _audioReader.CurrentTime = currentPosition;

            if (wasPlaying)
            {
                _waveOut.Play();
                _isPlaying = true;
                _playbackTimer.Start();
            }

            UpdatePlayButton();
        }

        private void EnsurePlaybackInitialized()
        {
            if (_audioReader != null && _waveOut != null)
                return;

            _audioReader = new AudioFileReader(AudioFilePath);

            _audioDuration = _audioReader.TotalTime;

            // Recreate the effect chains.
            // This creates fresh effect instances and clears their internal
            // delay buffers, including the echo effect's history.
            _effectChains =
                AudioEffectService.Instance.CreateEffectChainsForFile(
                    AudioFilePath,
                    _audioReader.WaveFormat.Channels
                );

            // Rebuild the provider using the fresh effect instances.
            var trimmedProvider = new TrimEndSampleProvider(
                _audioReader,
                () => TrimEnd
            );

            _effectProvider = new AudioEffectSampleProvider(
                trimmedProvider,
                _effectChains
            );

            // Create a fresh output device.
            _waveOut = new WaveOutEvent();
            _waveOut.Init(_effectProvider);
            _waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
        }

        private void UpdatePlayButton()
        {
            playButton.Image = _isPlaying
                ? Properties.Resources.pauseSolidBlack
                : Properties.Resources.playSolidBlack;

            playButton.Invalidate();
        }

        private void UpdateStatusLabel()
        {
            statusLabel.Visible = _waveformSamples.Length == 0;
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (_isDragging || _audioReader == null)
                return;

            float oldProgress = _progress;

            if (_audioReader.TotalTime.TotalSeconds > 0)
            {
                _progress = (float)(
                    _audioReader.CurrentTime.TotalSeconds /
                    _audioReader.TotalTime.TotalSeconds);

                _progress = Math.Max(0f, Math.Min(_progress, 1f));
            }

            if (Math.Abs(_progress - oldProgress) > 0.000001f)
                InvalidateProgressChange(oldProgress, _progress);
        }

        private void WaveOut_PlaybackStopped(
    object sender,
    StoppedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || _audioReader == null)
                    return;

                _isPlaying = false;
                _playbackTimer.Stop();

                // Dispose the old output device and its queued buffers.
                if (_waveOut != null)
                {
                    _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;
                    _waveOut.Dispose();
                    _waveOut = null;
                }

                // Reset the reader to the selected trim start.
                _audioReader.CurrentTime = TrimStart;
                _progress = _trimStartPosition;

                // Create a fresh output device using the existing provider.
                _waveOut = new WaveOutEvent();
                _waveOut.Init(_effectProvider);
                _waveOut.PlaybackStopped += WaveOut_PlaybackStopped;

                UpdatePlayButton();
                waveFormPanel.Invalidate();
            }));
        }

        private void BuildWaveformCache()
        {
            if (_waveformSamples == null ||
                _waveformSamples.Length == 0)
            {
                _waveformMin = Array.Empty<float>();
                _waveformMax = Array.Empty<float>();
                return;
            }

            int width = waveFormPanel.ClientSize.Width;

            if (width <= 0)
                return;

            _waveformMin = new float[width];
            _waveformMax = new float[width];

            int sampleCount = _waveformSamples.Length;

            for (int x = 0; x < width; x++)
            {
                int start = (int)((long)x * sampleCount / width);
                int end = (int)((long)(x + 1) * sampleCount / width);

                if (end <= start)
                    end = start + 1;

                end = Math.Min(end, sampleCount);

                float min = 1f;
                float max = -1f;

                for (int i = start; i < end; i++)
                {
                    float sample = _waveformSamples[i];

                    min = Math.Min(min, sample);
                    max = Math.Max(max, sample);
                }

                const float minVisualRange = 0.04f;

                if (max - min < minVisualRange)
                {
                    float middle = (max + min) / 2f;

                    min = middle - minVisualRange / 2f;
                    max = middle + minVisualRange / 2f;
                }

                _waveformMin[x] = min;
                _waveformMax[x] = max;
            }
        }

        private async Task LoadWaveformAsync()
        {
            playButton.Enabled = false;

            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            string filePath = AudioFilePath;

            using (var reader = new AudioFileReader(filePath))
            {
                _audioDuration = reader.TotalTime;
            }

            try
            {
                var samples = await Task.Run(() =>
                {
                    using (var reader = new AudioFileReader(filePath))
                    {
                        int channels = reader.WaveFormat.Channels;

                        var waveformSamples = new List<float>();

                        float[] buffer = new float[4096 * channels];

                        int samplesRead;

                        while ((samplesRead = reader.Read(
                            buffer, 0, buffer.Length)) > 0)
                        {
                            int framesRead = samplesRead / channels;

                            for (int i = 0; i < framesRead; i++)
                            {
                                float strongestSample = 0f;
                                float strongestMagnitude = -1f;

                                int frameOffset = i * channels;

                                for (int c = 0; c < channels; c++)
                                {
                                    float sample = buffer[frameOffset + c];
                                    float magnitude = Math.Abs(sample);

                                    if (magnitude > strongestMagnitude)
                                    {
                                        strongestMagnitude = magnitude;
                                        strongestSample = sample;
                                    }
                                }

                                waveformSamples.Add(strongestSample);
                            }
                        }

                        return waveformSamples.ToArray();
                    }
                });

                if (AudioFilePath != filePath)
                    return;

                _waveformSamples = samples;

                UpdateStatusLabel();

                if (waveFormPanel.Width > 0)
                    BuildWaveformCache();

                playButton.Enabled = true;

                waveFormPanel.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                if (AudioFilePath == filePath)
                    playButton.Enabled = true;
            }
        }

        private async Task AnalyzeLoudnessAsync()
        {
            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            string filePath = AudioFilePath;

            int analysisVersion = Interlocked.Increment(
                ref _loudnessAnalysisVersion);

            try
            {
                double peakDbfs = await Task.Run(() =>
                {
                    using (var reader = new AudioFileReader(filePath))
                    {
                        var effectChains =
                            AudioEffectService.Instance.CreateEffectChainsForFile(
                                filePath,
                                reader.WaveFormat.Channels);

                        var effectProvider = new AudioEffectSampleProvider(
                            reader,
                            effectChains);

                        float[] buffer = new float[
                            4096 * reader.WaveFormat.Channels];

                        float maxPeak = 0f;

                        int samplesRead;

                        while ((samplesRead = effectProvider.Read(
                            buffer, 0, buffer.Length)) > 0)
                        {
                            for (int i = 0; i < samplesRead; i++)
                            {
                                float magnitude = Math.Abs(buffer[i]);

                                if (magnitude > maxPeak)
                                    maxPeak = magnitude;
                            }
                        }

                        return maxPeak > 0f
                            ? 20.0 * Math.Log10(maxPeak)
                            : double.NegativeInfinity;
                    }
                });

                // Ignore outdated analysis results.
                if (AudioFilePath != filePath ||
                    analysisVersion != Volatile.Read(
                        ref _loudnessAnalysisVersion))
                    return;

                loudnessLabel.Text =
                    double.IsNegativeInfinity(peakDbfs)
                        ? "-∞ dBFS"
                        : $"{peakDbfs:F2} dBFS";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void WaveFormPanel_Paint(
            object sender,
            PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Rectangle clip = Rectangle.Intersect(
                e.ClipRectangle,
                waveFormPanel.ClientRectangle);

            int width = Math.Min(
                waveFormPanel.ClientSize.Width,
                _waveformMin.Length);

            int height = waveFormPanel.ClientSize.Height;

            if (width <= 0 || height <= 0 ||
                clip.Width <= 0 || clip.Height <= 0)
                return;

            using (var backgroundBrush = new SolidBrush(
                waveFormPanel.BackColor))
            {
                g.FillRectangle(backgroundBrush, clip);
            }

            float centerY = height / 2f;
            float halfHeight = height * 0.45f;
            float progressX = _progress * width;

            int firstX = Math.Max(0, clip.Left);
            int lastX = Math.Min(width - 1, clip.Right - 1);

            float trimStartX = _trimStartPosition * width;
            float trimEndX = _trimEndPosition * width;

            using (Pen playedPen = new Pen(AppColors.Primary, 1f))
            using (Pen remainingPen = new Pen(
                AppColors.BackgroundTertiary, 1f))
            using (Pen markerPen = new Pen(AppColors.Primary, 2f))
            using (Pen trimPen = new Pen(AppColors.Primary, 2f))
            using (Pen dimPen = new Pen(
                Color.FromArgb(90, AppColors.BackgroundTertiary), 1f))
            using (SolidBrush handleBrush = new SolidBrush(
                AppColors.Primary))
            {
                for (int x = firstX; x <= lastX; x++)
                {
                    float top = centerY -
                        _waveformMax[x] * halfHeight;

                    float bottom = centerY -
                        _waveformMin[x] * halfHeight;

                    bool insideSelection =
                        !TrimHandlesEnabled ||
                        (x >= trimStartX && x <= trimEndX);

                    if (!insideSelection)
                    {
                        g.DrawLine(dimPen, x, top, x, bottom);
                    }
                    else
                    {
                        Pen pen = x < progressX
                            ? playedPen
                            : remainingPen;

                        g.DrawLine(pen, x, top, x, bottom);
                    }
                }

                if (progressX >= clip.Left - 1 &&
                    progressX <= clip.Right + 1)
                {
                    g.DrawLine(
                        markerPen,
                        progressX, 0,
                        progressX, height);
                }

                if (TrimHandlesEnabled)
                {
                    int startX = Math.Max(
                        0,
                        Math.Min(width - 1, (int)trimStartX));

                    int endX = Math.Max(
                        0,
                        Math.Min(width - 1, (int)trimEndX));

                    g.DrawLine(trimPen, startX, 0, startX, height);
                    g.DrawLine(trimPen, endX, 0, endX, height);

                    const int handleWidth = 8;
                    const int handleHeight = 16;

                    g.FillRectangle(
                        handleBrush,
                        startX - handleWidth / 2,
                        height / 2 - handleHeight / 2,
                        handleWidth,
                        handleHeight);

                    g.FillRectangle(
                        handleBrush,
                        endX - handleWidth / 2,
                        height / 2 - handleHeight / 2,
                        handleWidth,
                        handleHeight);
                }
            }
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            Play();
        }

        public void Play()
        {
            if (string.IsNullOrEmpty(AudioFilePath) ||
                !File.Exists(AudioFilePath))
                return;

            if (_isPlaying)
            {
                _waveOut.Pause();

                _isPlaying = false;
                _playbackTimer.Stop();
            }
            else
            {
                EnsurePlaybackInitialized();

                if (_audioReader.CurrentTime < TrimStart ||
                    _audioReader.CurrentTime >= TrimEnd)
                {
                    _audioReader.CurrentTime = TrimStart;
                }

                _effectProvider?.ResetEffects();

                _waveOut.Play();

                _isPlaying = true;
                _playbackTimer.Start();
            }

            UpdatePlayButton();
        }

        public void StopAndDisposePlayback()
        {
            _playbackTimer.Stop();

            _isPlaying = false;

            _effectProvider = null;

            if (_waveOut != null)
            {
                _waveOut.PlaybackStopped -= WaveOut_PlaybackStopped;

                _waveOut.Stop();
                _waveOut.Dispose();

                _waveOut = null;
            }

            if (_audioReader != null)
            {
                _audioReader.Dispose();
                _audioReader = null;
            }

            UpdatePlayButton();
        }

        private void InvalidateTrimHandleChange(
            float oldPosition,
            float newPosition)
        {
            int width = waveFormPanel.ClientSize.Width;
            int height = waveFormPanel.ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            int oldX = (int)Math.Round(oldPosition * width);
            int newX = (int)Math.Round(newPosition * width);

            const int handlePadding = 8;

            int left = Math.Max(
                0,
                Math.Min(oldX, newX) - handlePadding);

            int right = Math.Min(
                width,
                Math.Max(oldX, newX) + handlePadding);

            if (right > left)
            {
                waveFormPanel.Invalidate(
                    new Rectangle(left, 0, right - left, height));
            }
        }

        public void SetTrimRange(TimeSpan start, TimeSpan end)
        {
            if (_audioDuration <= TimeSpan.Zero)
                return;

            float duration = (float)_audioDuration.TotalSeconds;

            float minimumGap = MinimumTrimDurationSeconds / duration;

            float startPosition = MathHelper.Clamp(
                (float)(start.TotalSeconds / duration), 0f, 1f);

            float endPosition = MathHelper.Clamp(
                (float)(end.TotalSeconds / duration), 0f, 1f);

            if (endPosition - startPosition < minimumGap)
            {
                endPosition = Math.Min(
                    1f,
                    startPosition + minimumGap);

                if (endPosition - startPosition < minimumGap)
                {
                    startPosition = Math.Max(
                        0f,
                        endPosition - minimumGap);
                }
            }

            _trimStartPosition = startPosition;
            _trimEndPosition = endPosition;

            OnTrimSelectionChanged();
        }
    }
}
