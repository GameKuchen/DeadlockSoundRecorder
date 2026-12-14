using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorderUpdater.Helpers
{
    public static class PathHelper
    {
        public static string GetRelativePath(string basePath, string filePath)
        {
            Uri baseUri = new Uri(
                basePath.TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar
            );

            Uri fileUri = new Uri(filePath);

            return Uri.UnescapeDataString(
                baseUri.MakeRelativeUri(fileUri).ToString()
                    .Replace('/', Path.DirectorySeparatorChar)
            );
        }
    }
}
