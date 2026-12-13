
using DeadlockSoundRecorder.Helpers;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class EchoAudioEffect : AudioEffect
    {
        private readonly float[] buffer;
        private int position;

        private volatile float _wet = 0.2f;
        private volatile float _dry = 1.0f;
        private volatile float _feedback = 0.1f;
        private volatile float _delay = 500f;

        private const int SampleRate = 44100;
        private const int MaxDelayMs = 2000;

        public float Wet
        {
            get => _wet;
            set => _wet = MathHelper.Clamp(value, 0f, 1f);
        }

        public float Dry
        {
            get => _dry;
            set => _dry = MathHelper.Clamp(value, 0f, 1f);
        }

        public float Feedback
        {
            get => _feedback;
            set => _feedback = MathHelper.Clamp(value, 0f, 0.95f);
        }

        public float Delay
        {
            get => _delay;
            set => _delay = MathHelper.Clamp(value, 1f, MaxDelayMs);
        }

        public override string Name => "Echo";

        public override List<AudioEffectControl> Controls { get; } =
            new List<AudioEffectControl>
            {
                new AudioEffectControl
                {
                    Name = "Wet",
                    DataType = "float",
                    Label = "Wet",
                    MaxValue = 1.0f,
                    MinValue = 0.0f,
                    Step = 0.1f,
                    DefaultValue = 0.2f
                },
                new AudioEffectControl
                {
                    Name = "Dry",
                    DataType = "float",
                    Label = "Dry",
                    MaxValue = 1.0f,
                    MinValue = 0.0f,
                    Step = 0.1f,
                    DefaultValue = 1.0f
                },
                new AudioEffectControl
                {
                    Name = "Feedback",
                    DataType = "float",
                    Label = "Feedback",
                    MaxValue = 0.9f,
                    MinValue = 0.0f,
                    Step = 0.05f,
                    DefaultValue = 0.1f
                },
                new AudioEffectControl
                {
                    Name = "Delay",
                    DataType = "float",
                    Label = "Delay",
                    MaxValue = 2000.0f,
                    MinValue = 200.0f,
                    Step = 50.0f,
                    DefaultValue = 500.0f,
                    ValueSuffix = " ms"
                }
            };

        public EchoAudioEffect()
        {
            buffer = new float[
                SampleRate * MaxDelayMs / 1000
            ];
        }

        public override float Process(float input)
        {
            int delaySamples = (int)(
                Delay * SampleRate / 1000f
            );

            int readPosition = position - delaySamples;

            if (readPosition < 0)
                readPosition += buffer.Length;

            float delayed = buffer[readPosition];

            // Feed the delayed signal back into the buffer.
            buffer[position] = input + delayed * Feedback;

            // Advance circular buffer.
            position++;

            if (position >= buffer.Length)
                position = 0;

            // Mix original signal with delayed signal.
            return input * Dry + delayed * Wet;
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

                case "Feedback":
                    Feedback = floatValue;
                    break;

                case "Delay":
                    Delay = floatValue;
                    break;
            }
        }

        public override void Reset()
        {
            Array.Clear(buffer, 0, buffer.Length);
            position = 0;
        }
    }
}
