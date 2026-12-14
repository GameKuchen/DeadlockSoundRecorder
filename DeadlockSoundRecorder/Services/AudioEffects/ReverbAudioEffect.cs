
using DeadlockSoundRecorder.Models;
using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class ReverbAudioEffect : AudioEffect
    {
        private class CombFilter
        {
            private readonly float[] buffer;
            private int position;

            private readonly float feedback;

            public CombFilter(int delaySamples, float feedback)
            {
                buffer = new float[delaySamples];
                this.feedback = feedback;
            }

            public float Process(float input)
            {
                float output = buffer[position];

                buffer[position] = input + output * feedback;

                position++;

                if (position >= buffer.Length)
                    position = 0;

                return output;
            }
        }

        private class AllPassFilter
        {
            private readonly float[] buffer;
            private int position;

            private readonly float feedback;

            public AllPassFilter(int delaySamples, float feedback)
            {
                buffer = new float[delaySamples];
                this.feedback = feedback;
            }

            public float Process(float input)
            {
                float delayed = buffer[position];

                float output = delayed - input;

                buffer[position] = input + delayed * feedback;

                position++;

                if (position >= buffer.Length)
                    position = 0;

                return output;
            }
        }

        private readonly CombFilter[] combFilters;
        private readonly AllPassFilter[] allPassFilters;

        private volatile float _wet = 0.3f;
        private volatile float _dry = 1.0f;

        public float Wet
        {
            get => _wet;
            set => _wet = value;
        }

        public float Dry
        {
            get => _dry;
            set => _dry = value;
        }

        private readonly int SampleRate = 44100;

        public override string Name => "Reverb";

        public override List<AudioEffectControl> Controls { get; } = new List<AudioEffectControl>
        {
            new AudioEffectControl
            {
                Name = "Wet",
                DataType = "float",
                Label = "Wet",
                MinValue = 0.0f,
                MaxValue = 1.0f,
                Step = 0.1f,
                DefaultValue = 0.3f
            },
            new AudioEffectControl
            {
                Name = "Dry",
                DataType = "float",
                Label = "Dry",
                MinValue = 0.0f,
                MaxValue = 1.0f,
                Step = 0.1f,
                DefaultValue = 1.0f
            }
        };
        
        public ReverbAudioEffect()
        {
            // Four parallel comb filters.
            int[] combDelays =
            {
                1557, 1617, 1491, 1422
            };

            combFilters = new CombFilter[combDelays.Length];

            for (int i = 0; i < combDelays.Length; i++)
            {
                int delay = (int)(
                    combDelays[i] * SampleRate / 44100.0
                );

                combFilters[i] = new CombFilter(
                    delay,
                    0.75f
                );
            }

            // Two serial all-pass filters.
            int[] allPassDelays = { 225, 556 };

            allPassFilters = new AllPassFilter[allPassDelays.Length];

            for (int i = 0; i < allPassDelays.Length; i++)
            {
                int delay = (int)(
                    allPassDelays[i] * SampleRate / 44100.0
                );

                allPassFilters[i] = new AllPassFilter(
                    delay,
                    0.5f
                );
            }
        }

        public override float Process(float input)
        {
            float reverb = 0f;

            // Parallel comb filters.
            foreach (var comb in combFilters)
            {
                reverb += comb.Process(input);
            }

            reverb /= combFilters.Length;

            // Serial all-pass filters.
            foreach (var filter in allPassFilters)
            {
                reverb = filter.Process(reverb);
            }

            return input * Dry + reverb * Wet;
        }

        public override void UpdateControl(string name, object value)
        {
            float floatValue = Convert.ToSingle(value);

            switch (name)
            {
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
            // Recreate the effect to clear its internal buffers.
            // Alternatively, add Clear() methods to the individual filters.
        }
    }
}
