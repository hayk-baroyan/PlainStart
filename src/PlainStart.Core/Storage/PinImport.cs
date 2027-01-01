using System.Text.Json;
using PlainStart.Core.Diagnostics;
using PlainStart.Core.Layout;
using PlainStart.Core.Settings;

namespace PlainStart.Core.Storage;

/// <summary>
/// Brings the pins, groups, pinned websites, background picture and settings of the GitHub version
/// into the Store version, which keeps its data in a folder of its own. The other version's folder is
/// only read: its files are never changed, moved or set aside.
/// </summary>
public static class PinImport
{
    /// <summary>Whether <paramref name="fromDir"/> holds a saved layout to import.</summary>
    public static bool IsAvailable(string fromDir) => File.Exists(Path.Combine(fromDir, "layout.json"));

    /// <summary>
    /// Copies the files the pins need into <paramref name="toDir"/>, updates <paramref name="settings"/>
    /// and returns the layout to use. Throws <see cref="IOException"/>, <see cref="UnauthorizedAccessException"/>
    /// or <see cref="JsonException"/> when the layout or a file can't be read or copied;
    /// <paramref name="settings"/> is unchanged then.
    /// </summary>
    public static LayoutDocument Run(string fromDir, string toDir, AppSettings settings)
    {
        var layout = Read<LayoutDocument>(Path.Combine(fromDir, "layout.json"));
        Repair(layout);
        CopyWebsites(layout, Path.Combine(fromDir, "Websites"), Path.Combine(toDir, "Websites"));

        AppSettings theirs;
        try
        {
            theirs = Read<AppSettings>(Path.Combine(fromDir, "settings.json"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Log.Write(ex, "Import: no readable settings; only the pins are imported");
            return layout;
        }
        theirs.Normalize();

        // A picture chosen here stays when the other version has none.
        if (theirs.BackgroundImage is { } name && File.Exists(Path.Combine(fromDir, name)))
            settings.BackgroundImage = BackgroundStore.Save(Path.Combine(fromDir, name), toDir);

        // Not the Win key, Start button, first-run answer or help pointer: those were answered here.
        settings.TilesPerRow = theirs.TilesPerRow;
        settings.Position = theirs.Position;
        settings.LockLayout = theirs.LockLayout;
        settings.MenuWidth = theirs.MenuWidth;
        settings.MenuHeight = theirs.MenuHeight;
        settings.StandAsideProcesses = theirs.StandAsideProcesses;
        settings.Rail = theirs.Rail;
        return layout;
    }

    /// <summary>Unlike <see cref="JsonStore.LoadOrDefault"/>, leaves a damaged file where it is.</summary>
    static T Read<T>(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return JsonSerializer.Deserialize<T>(stream, JsonStore.Options) ?? throw new JsonException($"{path} contained null.");
    }

    static void Repair(LayoutDocument layout)
    {
        layout.Groups ??= [];
        layout.TileSizes ??= [];
        layout.Groups.RemoveAll(g => g is null);
        foreach (var group in layout.Groups)
        {
            group.Tiles ??= [];
            group.Tiles.RemoveAll(string.IsNullOrEmpty);
        }
        LayoutEditor.NormalizePages(layout);
    }

    /// <summary>Website tiles point at shortcut files in the other version's folder, which goes when it is uninstalled.</summary>
    static void CopyWebsites(LayoutDocument layout, string fromDir, string toDir)
    {
        var moved = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in layout.Groups.SelectMany(g => g.Tiles).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!EnvPath.IsPathKey(key))
                continue;
            var source = EnvPath.Expand(key);
            if (!string.Equals(Path.GetDirectoryName(source), fromDir, StringComparison.OrdinalIgnoreCase) || !File.Exists(source))
                continue;
            moved[key] = EnvPath.Collapse(CopyWithoutReplacing(source, toDir));
        }
        if (moved.Count == 0)
            return;

        foreach (var group in layout.Groups)
            group.Tiles = group.Tiles.Select(k => moved.GetValueOrDefault(k, k)).ToList();
        layout.TileSizes = layout.TileSizes
            .GroupBy(s => moved.GetValueOrDefault(s.Key, s.Key))
            .ToDictionary(g => g.Key, g => g.First().Value);
    }

    /// <summary>Copies under the same name, or "name (2)" when another file has it; an identical file is reused.</summary>
    static string CopyWithoutReplacing(string source, string dir)
    {
        Directory.CreateDirectory(dir);
        var bytes = File.ReadAllBytes(source);
        var stem = Path.GetFileNameWithoutExtension(source);
        var extension = Path.GetExtension(source);
        var target = Path.Combine(dir, stem + extension);
        for (var i = 2; File.Exists(target); i++)
        {
            if (File.ReadAllBytes(target).AsSpan().SequenceEqual(bytes))
                return target;
            target = Path.Combine(dir, $"{stem} ({i}){extension}");
        }
        File.WriteAllBytes(target, bytes);
        return target;
    }
}
