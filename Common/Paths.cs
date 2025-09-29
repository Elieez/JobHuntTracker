namespace JobHuntTracker.Common;

public static class Paths
{
    public static string AppDataDir()
    {
        if (OperatingSystem.IsWindows())
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JobHuntTracker");
        if (OperatingSystem.IsMacOS())
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                "Library", "Application Support", "JobHuntTracker");
        var baseDir = Environment.GetEnvironmentVariable("XDG_DATA_HOME")
                      ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), ".local", "share");
        return Path.Combine(baseDir, "JobHuntTracker");
    }
}
