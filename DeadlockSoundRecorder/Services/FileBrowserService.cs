using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class FileBrowserService
    {
        public List<string> GetDirectories(string path)
        {
            if (!Directory.Exists(path)) {
                return new List<string>();
            }

           return Directory.GetDirectories(path).ToList();
        }

        // Source 2 Viewer exports the native audio format (WAV or MP3).
        // Keep one node per extensionless game asset, preferring WAV if both exist.
        public List<string> GetAudioFiles(string path)
        {
            if (!Directory.Exists(path))
                return new List<string>();

            return Directory.EnumerateFiles(path)
                .Where(file => new[] { ".wav", ".mp3" }.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .GroupBy(file => Path.GetFileNameWithoutExtension(file), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.OrderBy(file => string.Equals(Path.GetExtension(file), ".wav", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                    .ThenBy(file => file, StringComparer.OrdinalIgnoreCase).First())
                .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public List<string> GetFiles(string path, string searchPattern)
        {
            if (!Directory.Exists(path))
            {
                return new List<string>();
            }

            return Directory.GetFiles(path, searchPattern).ToList();
        }
    }
}
