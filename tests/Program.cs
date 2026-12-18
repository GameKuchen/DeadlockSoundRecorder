using System;
using System.IO;
using System.Linq;
using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

internal static class Program
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    static void ExpectFailure(Action action, string message)
    {
        try { action(); }
        catch (IOException) { Check(true, message); return; }
        catch (ArgumentException) { Check(true, message); return; }
        catch (InvalidOperationException) { Check(true, message); return; }
        throw new Exception("Expected error: " + message);
    }

    public static void Main()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Run these tests on Windows, matching the desktop application.");

        string root = Path.Combine(Path.GetTempPath(), "dsr-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var browser = new FileBrowserService();
            string extracted = Path.Combine(root, "sources");
            Directory.CreateDirectory(extracted);
            foreach (string file in new[] { "ping.mp3", "conversation.WAV", "duplicate.wav", "duplicate.mp3", "caption.txt" })
                File.WriteAllBytes(Path.Combine(extracted, file), new byte[] { 1, 2, 3 });
            var audio = browser.GetAudioFiles(extracted).Select(Path.GetFileName).ToArray();
            Check(audio.Length == 3 && audio.Contains("conversation.WAV") && audio.Contains("ping.mp3"), "Both audio formats are visible, with no duplicate replacement keys");
            Check(audio.Contains("duplicate.wav") && !audio.Contains("duplicate.mp3"), "WAV is preferred for duplicate keys");
            Check(browser.GetAudioFiles(Path.Combine(root, "missing")).Count == 0, "Missing source directory is handled");

            var service = new SoundpackService();
            var old = service.CreateSoundpack(root, "Billy test");
            string relative = @"sounds\vo\bookworm\bookworm_match_start_convo_01.wav";
            string oldAudio = Path.Combine(old.FolderPath, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(oldAudio));
            byte[] data = { 82, 73, 70, 70, 42, 0, 0, 0 };
            File.WriteAllBytes(oldAudio, data);
            string metadata = Path.Combine(old.FolderPath, "effects.json");
            var effects = new AudioEffectsConfig();
            effects.files.Add(new AudioEffectsFileConfig {
                FilePath = @"C:\old-install\Billy test\" + relative,
                TrimStart = TimeSpan.FromSeconds(1),
                TrimEnd = TimeSpan.FromSeconds(2),
                Effects = { new AudioEffectConfig { Name = "Gain", Order = 0 } }
            });
            File.WriteAllText(metadata, JsonConvert.SerializeObject(effects));
            File.WriteAllText(Path.Combine(old.FolderPath, "do-not-copy.txt"), "not a recording");
            string oldMetadata = File.ReadAllText(metadata);
            string oldEncoding = File.ReadAllText(old.EncodingFilePath);

            var imported = service.ImportSoundpack(root, old.FolderPath, "Thusels");
            Check(imported.Files.Count == 1, "Original recording is discovered in the new profile");
            Check(File.ReadAllBytes(Path.Combine(imported.FolderPath, relative)).SequenceEqual(data), "Recording bytes and relative paths are preserved");
            Check(File.ReadAllText(imported.EncodingFilePath) == oldEncoding, "Encoding/loop metadata is copied unchanged");
            var result = JsonConvert.DeserializeObject<AudioEffectsConfig>(File.ReadAllText(Path.Combine(imported.FolderPath, "effects.json")));
            Check(result.files[0].FilePath == relative, "Legacy absolute effect paths are converted to profile-relative paths");
            Check(result.files[0].TrimStart == TimeSpan.FromSeconds(1) && result.files[0].TrimEnd == TimeSpan.FromSeconds(2) && result.files[0].Effects[0].Name == "Gain", "Trims and effects survive import");
            Check(File.ReadAllText(metadata) == oldMetadata && File.ReadAllBytes(oldAudio).SequenceEqual(data), "Source profile remains unchanged");
            Check(!File.Exists(Path.Combine(imported.FolderPath, "do-not-copy.txt")), "Unrelated files are not included");
            ExpectFailure(() => service.ImportSoundpack(root, old.FolderPath, "Thusels"), "Existing profile cannot be overwritten");
            ExpectFailure(() => service.ImportSoundpack(root, old.FolderPath, @"..\escape"), "Invalid profile names are rejected");
            var empty = service.CreateSoundpack(root, "Empty");
            ExpectFailure(() => service.ImportSoundpack(root, empty.FolderPath, "Empty copy"), "Empty profiles are rejected");
            Check(!Directory.Exists(Path.Combine(root, "Empty copy")), "Failed import does not leave a new profile");
            Console.WriteLine("All voice line and profile import smoke tests passed.");
        }
        finally { Directory.Delete(root, true); }
    }
}
