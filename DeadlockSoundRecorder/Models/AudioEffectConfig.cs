using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Models
{
    public class AudioEffectsConfig
    {
        public List<AudioEffectsFileConfig> files { get; set; } = new List<AudioEffectsFileConfig>();
    }

    public class AudioEffectsFileConfig
    {
        public string FilePath { get; set; } = string.Empty;
        public List<AudioEffectConfig> Effects { get; set; } = new List<AudioEffectConfig>();
        public TimeSpan TrimStart { get; set; }
        public TimeSpan TrimEnd { get; set; }
    }

    public class AudioEffectConfig
    {
        public string Name { get; set; } = string.Empty;
        public List<AudioEffectControlConfig> ControlConfigs { get; set; } = new List<AudioEffectControlConfig>();
        public int Order { get; set; }
    }

    public class AudioEffectControlConfig
    {
        public string Name { get; set; } = string.Empty;
        public object Value { get; set; }
    }
}
