
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class GainAudioEffect : AudioEffect
    {
        private volatile float _gain = 0.0f;

        public float Gain
        {
            get => _gain;
            set => _gain = Math.Max(-12.0f, Math.Min(12.0f, value));
        }

        public override string Name => "Gain";

        public override List<AudioEffectControl> Controls { get; } = new List<AudioEffectControl>
        {
            new AudioEffectControl
            {
                Name = "Gain",
                DataType = "float",
                Label = "Gain",
                MinValue = -12.0f,
                MaxValue = 12.0f,
                Step = 1.0f,
                DefaultValue = 0.0f,
                ValueSuffix = " db"
            }
        };

        public override float Process(float input)
        {
            double gainMultiplier = Math.Pow(10.0, Gain / 20.0);

            float output = input * (float)gainMultiplier;

            // Prevent clipping.
            output = Math.Max(-1.0f, Math.Min(1.0f, output));

            return output;
        }

        public override void UpdateControl(string name, object value)
        {
            float floatValue = Convert.ToSingle(value);

            switch (name)
            {
                case "Gain":
                    Gain = floatValue;
                    break;
            }
        }
    }
}
