namespace PlainStart.Core.Storage;

/// <summary>Per-user locations PlainStart writes to. Nothing else is created on disk.</summary>
public static class AppPaths
{
    /// <summary>Where the GitHub version keeps its data. The Store version only reads it, to import pins.</summary>
    public static string GitHubDataDir { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PlainStart");

    public static string DataDir { get; private set; } = GitHubDataDir;

    public static string SettingsFile => Path.Combine(DataDir, "settings.json");
    public static string LayoutFile => Path.Combine(DataDir, "layout.json");
    public static string UsageFile => Path.Combine(DataDir, "usage.json");
    public static string LogFile => Path.Combine(DataDir, "plainstart.log");
    /// <summary>Internet Shortcuts made by "Pin website…".</summary>
    public static string WebsitesDir => Path.Combine(DataDir, "Websites");

    /// <summary>
    /// The Store package keeps its data in its own folder, which Windows removes on uninstall. Call it
    /// before anything reads or writes: a packaged app that opens %LOCALAPPDATA%\PlainStart would
    /// change the files of a PlainStart installed from GitHub.
    /// </summary>
    public static void UseDataDir(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        DataDir = folder;
    }
}
