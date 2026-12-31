namespace PlainStart.Core.Settings;

public static class PackageRoot
{
    /// <summary>
    /// Whether <paramref name="exePath"/> is one of the files of the package installed in
    /// <paramref name="packagePath"/>. Having a package identity is not enough to be the Store
    /// version: a plain PlainStart.exe started by some other packaged app can inherit that app's.
    /// </summary>
    public static bool Contains(string? packagePath, string? exePath)
    {
        if (string.IsNullOrWhiteSpace(packagePath) || string.IsNullOrWhiteSpace(exePath))
            return false;
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(packagePath)) + Path.DirectorySeparatorChar;
        return Path.GetFullPath(exePath).StartsWith(root, StringComparison.OrdinalIgnoreCase);
    }
}
