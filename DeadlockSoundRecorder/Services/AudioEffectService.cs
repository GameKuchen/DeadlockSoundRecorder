using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services.AudioEffects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Services
{
    public class AudioEffectService
    {
        public static AudioEffectService Instance { get; } = new AudioEffectService();

        public static Soundpack CurrentPack { get; set; }

        public string CurrentFilePath { get; set; }

        public string RelativeCurrentFilePath => PathHelper.GetRelativePath(CurrentPack.FolderPath, CurrentFilePath);

        public AudioEffectsConfig CurrentConfig { get; private set; }

        private string _effectsConfigPath;

        public event Action<string, string, string, object> EffectControlChanged;

        public event Action<string, AudioEffectConfig> EffectAdded;

        public event Action<string, AudioEffectConfig> EffectRemoved;

        public void LoadSoundpack(Soundpack soundpack)
        {
            CurrentPack = soundpack;

            _effectsConfigPath = Path.Combine(CurrentPack.FolderPath, "effects.json");

            if (!File.Exists(_effectsConfigPath))
            {
                File.Create(_effectsConfigPath).Dispose();
            }

            Load();
        }


        public void UpdateEffectControlValue(
            AudioEffect effect,
            AudioEffectControl control,
            object value)
        {
            var fileConfig = CurrentConfig.files
                .FirstOrDefault(v => v.FilePath == RelativeCurrentFilePath);

            if (fileConfig == null)
            {
                fileConfig = new AudioEffectsFileConfig()
                {
                    FilePath = RelativeCurrentFilePath,
                    Effects = new List<AudioEffectConfig>()
                };

                CurrentConfig.files.Add(fileConfig);
            }

            var effectConfig = fileConfig.Effects
                .FirstOrDefault(v => v.Name == effect.Name);

            if (effectConfig == null)
            {
                effectConfig = new AudioEffectConfig()
                {
                    Name = effect.Name,
                    ControlConfigs = new List<AudioEffectControlConfig>()
                };

                fileConfig.Effects.Add(effectConfig);
            }

            var controlConfig = effectConfig.ControlConfigs
                .FirstOrDefault(v => v.Name == control.Name);

            if (controlConfig == null)
            {
                controlConfig = new AudioEffectControlConfig()
                {
                    Name = control.Name
                };

                effectConfig.ControlConfigs.Add(controlConfig);
            }

            controlConfig.Value = value;

            EffectControlChanged?.Invoke(
                CurrentFilePath,
                effect.Name,
                control.Name,
                value
            );

            Save();
        }

        public AudioEffectsFileConfig CreateFileConfig(AudioEffectsFileConfig audioEffectsFileConfig)
        {
            if(audioEffectsFileConfig.FilePath == null)
            {
                throw new ArgumentNullException("audioEffectsFileConfig.FilePath", "FilePath can not be null");
            }

            AudioEffectsFileConfig existingAudioEffectsFileConfig = CurrentConfig.files
               .FirstOrDefault(v => v.FilePath == RelativeCurrentFilePath);

            if(existingAudioEffectsFileConfig != null)
            {
                return existingAudioEffectsFileConfig;
            }

            CurrentConfig.files.Add(audioEffectsFileConfig);

            Save();

            return audioEffectsFileConfig;
        }

        public void AppendEffect(AudioEffect effect)
        {
            var fileConfig = CurrentConfig.files
               .FirstOrDefault(v => v.FilePath == RelativeCurrentFilePath);

            if (fileConfig == null)
            {
                fileConfig = new AudioEffectsFileConfig()
                {
                    FilePath = RelativeCurrentFilePath,
                    Effects = new List<AudioEffectConfig>()
                };

                CurrentConfig.files.Add(fileConfig);
            }

            var effectConfig = fileConfig.Effects
                .FirstOrDefault(v => v.Name == effect.Name);

            if (effectConfig != null)
            {
                return;
            }

            int nextOrder = 0;

            if(fileConfig.Effects.Count > 0)
            {
                nextOrder = fileConfig.Effects.Max(v => v.Order) + 1;
            }

            effectConfig = new AudioEffectConfig()
            {
                Name = effect.Name,
                ControlConfigs = new List<AudioEffectControlConfig>(),
                Order = nextOrder
            };

            fileConfig.Effects.Add(effectConfig);

            EffectAdded?.Invoke(
                CurrentFilePath,
                effectConfig
            );

            Save();
        }

        public void RemoveEffect(AudioEffectConfig effectConfig)
        {
            if(CurrentConfig == null || effectConfig == null)
            {
                return;
            }

            AudioEffectsFileConfig fileConfig = CurrentConfig.files.FirstOrDefault(v => v.FilePath == RelativeCurrentFilePath);

            if (fileConfig == null)
            {
                return;
            }

            fileConfig.Effects.Remove(effectConfig);

            EffectRemoved?.Invoke(
                CurrentFilePath,
                effectConfig
            );

            Save();
        }

        public AudioEffect[][] CreateEffectChainsForFile(
            string filePath,
            int channels)
        {
            string relativeFilePath = PathHelper.GetRelativePath(CurrentPack.FolderPath, filePath);

            var fileConfig = CurrentConfig?.files?
                .FirstOrDefault(v => v.FilePath == relativeFilePath);

            var effectConfigs = fileConfig?.Effects
                ?? new List<AudioEffectConfig>();

            var chains = new AudioEffect[channels][];

            for (int channel = 0; channel < channels; channel++)
            {
                var effects = new List<AudioEffect>();

                foreach (var config in effectConfigs.OrderBy(v => v.Order))
                {
                    AudioEffect effect = CreateEffect(config);

                    if (effect != null)
                        effects.Add(effect);
                }

                chains[channel] = effects.ToArray();
            }

            return chains;
        }

        public Type GetEffectTypeByName(string name)
        {
            switch(name)
            {
                case "Reverb":
                    return typeof(ReverbAudioEffect);
                case "Echo":
                    return typeof(EchoAudioEffect);
                case "Gain":
                    return typeof(GainAudioEffect);
                case "Pitch Shift":
                    return typeof(PitchShiftAudioEffect);
                default:
                    return null;
            }
        }

        public AudioEffect CreateEffect(AudioEffectConfig config)
        {
            AudioEffect effect = null;

            Type effectType = GetEffectTypeByName(config.Name);

            if (effectType != null)
            {
                effect = (AudioEffect)Activator.CreateInstance(effectType);
            }

            if (effect == null)
                return null;

            effect.LoadConfig(config);

            return effect;
        }

        public AudioEffectsFileConfig GetFileConfig(string relativeFilePath)
        {
            if (String.IsNullOrEmpty(relativeFilePath))
            {
                return null;
            }

            return CurrentConfig?.files?
                .FirstOrDefault(v => v.FilePath == relativeFilePath);
        }

        public AudioEffectsFileConfig GetCurrentFileConfig()
        {
            if(String.IsNullOrEmpty(CurrentFilePath))
            {
                return null;
            }

            return CurrentConfig?.files?
                .FirstOrDefault(v => v.FilePath == RelativeCurrentFilePath);
        }

        public void ResetCurrentTrimSpan()
        {
            AudioEffectsFileConfig fileConfig = GetCurrentFileConfig();

            if(fileConfig == null)
            {
                return;
            }

            fileConfig.TrimStart = new TimeSpan();
            fileConfig.TrimEnd = new TimeSpan();

            Save();
        }

        public void UpdateEffectOrder(IList<AudioEffectConfig> orderedEffects)
        {
            if (CurrentConfig == null ||
                orderedEffects == null ||
                string.IsNullOrEmpty(CurrentFilePath))
                return;

            var fileConfig = GetCurrentFileConfig();

            if (fileConfig == null)
                return;

            for (int i = 0; i < orderedEffects.Count; i++)
            {
                orderedEffects[i].Order = i;
            }

            Save();
        }


        public void Load()
        {
            if (File.Exists(_effectsConfigPath))
            {
                string json = File.ReadAllText(_effectsConfigPath);

                CurrentConfig = JsonConvert.DeserializeObject<AudioEffectsConfig>(json) ?? new AudioEffectsConfig();
            }
            else
            {
                CurrentConfig = new AudioEffectsConfig();

                Save();
            }
        }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(
                CurrentConfig,
                Formatting.Indented
            );

            File.WriteAllText(_effectsConfigPath, json);
        }
    }
}
