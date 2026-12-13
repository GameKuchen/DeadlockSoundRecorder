using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public static class LegacyService
    {
        public static void Run()
        {
            ConvertAbsoluteAudioEffectPaths();
        }

        public static void ConvertAbsoluteAudioEffectPaths()
        {
            SoundpackService soundpackService = new SoundpackService();

            string soundpacksPath = Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

            List<Soundpack> soundpacks = soundpackService.GetSoundpacks(soundpacksPath);

            foreach (Soundpack soundpack in soundpacks)
            {
                AudioEffectService.Instance.LoadSoundpack(soundpack);

                foreach (AudioEffectsFileConfig fileConfig in AudioEffectService.Instance.CurrentConfig.files)
                {
                    if(fileConfig.FilePath == null || !fileConfig.FilePath.Contains(soundpack.FolderPath))
                    {
                        continue;
                    }

                    fileConfig.FilePath = PathHelper.GetRelativePath(soundpack.FolderPath, fileConfig.FilePath);
                }

                AudioEffectService.Instance.Save();
            }
        }
    }
}
