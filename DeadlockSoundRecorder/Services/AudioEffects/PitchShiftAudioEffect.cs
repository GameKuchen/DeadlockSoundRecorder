
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class PitchShiftAudioEffect : AudioEffect
    {
        private readonly float[] buffer;
        private int writePosition;

        private double phase;

        private readonly int sampleRate = 44100;
        private readonly int minDelaySamples;
        private readonly int maxDelaySamples;
        private readonly int delayRangeSamples;

        private volatile float _pitch = 0.0f;
        private volatile float _pitchRatio = 1.0f;
        private volatile float _wet = 1.0f;
        private volatile float _dry = 0.0f;

        public float Pitch
        {
            get => _pitch;
            set
            {
                float clamped = Math.Max(-12.0f, Math.Min(12.0f, value));

                _pitch = clamped;

                // Convert semitones to a pitch ratio.
                _pitchRatio = (float)Math.Pow(2.0, clamped / 12.0);
            }
        }

        public float Wet
        {
            get => _wet;
            set => _wet = Math.Max(0.0f, Math.Min(1.0f, value));
        }

        public float Dry
        {
            get => _dry;
            set => _dry = Math.Max(0.0f, Math.Min(1.0f, value));
        }

        public override string Name => "Pitch Shift";

        public override List<AudioEffectControl> Controls { get; } = new List<AudioEffectControl>
        {
            new AudioEffectControl
            {
                Name = "Pitch",
                DataType = "float",
                Label = "Pitch",
                MinValue = -12.0f,
                MaxValue = 12.0f,
                Step = 1.0f,
                DefaultValue = 0.0f,
                ValueSuffix = " semitones"
            },
            new AudioEffectControl
            {
                Name = "Wet",
                DataType = "float",
                Label = "Wet",
                MinValue = 0.0f,
                MaxValue = 1.0f,
                Step = 0.1f,
                DefaultValue = 1.0f
            },
            new AudioEffectControl
            {
                Name = "Dry",
                DataType = "float",
                Label = "Dry",
                MinValue = 0.0f,
                MaxValue = 1.0f,
                Step = 0.1f,
                DefaultValue = 0.0f
            }
        };

        public PitchShiftAudioEffect()
        {
            // Delay buffer between 20ms and 100ms.
            minDelaySamples = (int)(sampleRate * 0.02f);
            maxDelaySamples = (int)(sampleRate * 0.10f);

            delayRangeSamples = maxDelaySamples - minDelaySamples;

            buffer = new float[maxDelaySamples + 2];
        }

        public override float Process(float input)
        {
            float pitchRatio = _pitchRatio;

            // Store the incoming sample.
            buffer[writePosition] = input;

            float shifted = input;

            if (Math.Abs(pitchRatio - 1.0f) > 0.0001f)
            {
                // Two delay heads, offset by half a cycle.
                double phaseA = phase;
                double phaseB = phaseA + 0.5;

                if (phaseB >= 1.0)
                    phaseB -= 1.0;

                // Calculate delay for each head.
                float delayA = GetDelay(phaseA, pitchRatio);
                float delayB = GetDelay(phaseB, pitchRatio);

                // Read interpolated samples.
                float sampleA = ReadDelayed(delayA);
                float sampleB = ReadDelayed(delayB);

                // Smooth crossfade between delay heads.
                float weightA = (float)Math.Sin(Math.PI * phaseA);
                float weightB = (float)Math.Sin(Math.PI * phaseB);

                float weightSum = weightA + weightB;

                if (weightSum > 0.0001f)
                {
                    shifted =
                        (sampleA * weightA + sampleB * weightB)
                        / weightSum;
                }

                // Advance pitch-shifting phase.
                double phaseIncrement =
                    Math.Abs(1.0 - pitchRatio) / delayRangeSamples;

                phase += phaseIncrement;

                if (phase >= 1.0)
                    phase -= 1.0;
            }

            // Advance circular buffer.
            writePosition++;

            if (writePosition >= buffer.Length)
                writePosition = 0;

            // Mix original and pitch-shifted audio.
            return input * Dry + shifted * Wet;
        }

        private float GetDelay(double phase, float pitchRatio)
        {
            if (pitchRatio > 1.0f)
            {
                // Higher pitch: decrease delay.
                return maxDelaySamples -
                    (float)(phase * delayRangeSamples);
            }
            else
            {
                // Lower pitch: increase delay.
                return minDelaySamples +
                    (float)(phase * delayRangeSamples);
            }
        }

        private float ReadDelayed(float delaySamples)
        {
            double readPosition = writePosition - delaySamples;

            // Wrap around circular buffer.
            while (readPosition < 0)
                readPosition += buffer.Length;

            while (readPosition >= buffer.Length)
                readPosition -= buffer.Length;

            int index1 = (int)readPosition;
            int index2 = (index1 + 1) % buffer.Length;

            float fraction = (float)(readPosition - index1);

            // Linear interpolation.
            return buffer[index1] * (1.0f - fraction)
                 + buffer[index2] * fraction;
        }

        public override void UpdateControl(string name, object value)
        {
            float floatValue = Convert.ToSingle(value);

            switch (name)
            {
                case "Pitch":
                    Pitch = floatValue;
                    break;

                case "Wet":
                    Wet = floatValue;
                    break;

                case "Dry":
                    Dry = floatValue;
                    break;
            }
        }

        public override void Reset()
        {
            Array.Clear(buffer, 0, buffer.Length);

            writePosition = 0;
            phase = 0.0;
        }
    }
}
