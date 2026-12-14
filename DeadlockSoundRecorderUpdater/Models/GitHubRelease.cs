using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorderUpdater.Models
{
    public class GitHubRelease
    {
        public string tag_name { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public List<GitHubAsset> assets { get; set; } = new List<GitHubAsset>();
        public GitHubAsset zipAsset { get; set; }
    }

    public class GitHubAsset
    {
        public string name { get; set; } = string.Empty;
        public string browser_download_url { get; set; } = string.Empty;
        public string digest { get; set; }
    }

}
