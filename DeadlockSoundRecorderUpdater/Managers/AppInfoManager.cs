using DeadlockSoundRecorderUpdater.Models;
using Newtonsoft.Json;
using System;
using System.IO;

public sealed class AppInfoManager
{
    private static AppInfoManager _instance = new AppInfoManager();

    public static AppInfoManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new AppInfoManager();
            }

            return _instance;
        }
    }

    private readonly string appInfoPath;

    public AppInfo AppInfo { get; private set; }

    private AppInfoManager()
    {
        appInfoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
            "appInfo.json"
        );

        Load();
    }

    public void Load()
    {
        if (File.Exists(appInfoPath))
        {
            string json = File.ReadAllText(appInfoPath);

            AppInfo = JsonConvert.DeserializeObject<AppInfo>(json) ?? new AppInfo();
        }
        else
        {
            AppInfo = new AppInfo();

            Save();
        }
    }

    public void Save()
    {
        string json = JsonConvert.SerializeObject(AppInfo, Formatting.Indented);

        File.WriteAllText(appInfoPath, json);
    }
}