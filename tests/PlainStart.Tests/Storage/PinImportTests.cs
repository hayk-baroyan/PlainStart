using System.Text.Json;
using PlainStart.Core.Catalog;
using PlainStart.Core.Layout;
using PlainStart.Core.Settings;
using PlainStart.Core.Storage;

namespace PlainStart.Tests.Storage;

public class PinImportTests
{
    readonly string _from = Path.Combine(Path.GetTempPath(), "plainstart-tests", Guid.NewGuid().ToString("N"), "github");
    readonly string _to = Path.Combine(Path.GetTempPath(), "plainstart-tests", Guid.NewGuid().ToString("N"), "store");

    public PinImportTests()
    {
        Directory.CreateDirectory(_from);
        Directory.CreateDirectory(_to);
    }

    void SaveLayout(params GroupModel[] groups) =>
        JsonStore.Save(Path.Combine(_from, "layout.json"), new LayoutDocument { Groups = [.. groups] });

    static GroupModel Group(string id, int page, params string[] tiles) =>
        new() { Id = id, Name = id, Page = page, Tiles = [.. tiles] };

    static Dictionary<string, string> Contents(string dir) =>
        Directory.GetFiles(dir, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(dir, f), f => Convert.ToHexString(File.ReadAllBytes(f)));

    [Fact]
    public void Available_only_with_a_saved_layout()
    {
        Assert.False(PinImport.IsAvailable(_from));
        Assert.False(PinImport.IsAvailable(Path.Combine(_from, "missing")));
        SaveLayout();
        Assert.True(PinImport.IsAvailable(_from));
    }

    [Fact]
    public void Brings_groups_pages_and_tiles()
    {
        SaveLayout(Group("a", 0, "App!One", @"C:\Windows"), Group("b", 1, @"D:\Music"));

        var layout = PinImport.Run(_from, _to, new AppSettings());

        Assert.Equal(["a", "b"], layout.Groups.Select(g => g.Id));
        Assert.Equal([0, 1], layout.Groups.Select(g => g.Page));
        Assert.Equal(["App!One", @"C:\Windows"], layout.Groups[0].Tiles);
    }

    [Fact]
    public void Pinned_websites_still_open_after_the_other_folder_is_deleted()
    {
        var site = WebsiteShortcut.Create(Path.Combine(_from, "Websites"), "News", "https://example.com/");
        var key = EnvPath.Collapse(site);
        JsonStore.Save(Path.Combine(_from, "layout.json"), new LayoutDocument
        {
            Groups = [Group("a", 0, "App!One", key)],
            TileSizes = new() { [key] = TileSize.Wide },
        });

        var layout = PinImport.Run(_from, _to, new AppSettings());
        Directory.Delete(_from, recursive: true);

        var tile = layout.Groups[0].Tiles[1];
        Assert.Equal(Path.Combine(_to, "Websites", "News.url"), EnvPath.Expand(tile), ignoreCase: true);
        Assert.Equal("https://example.com/", WebsiteShortcut.ReadUrl(EnvPath.Expand(tile)));
        Assert.Equal(TileSize.Wide, layout.TileSizes[tile]);
        Assert.Single(layout.TileSizes);
    }

    [Fact]
    public void A_website_with_the_same_name_is_not_replaced()
    {
        var mine = WebsiteShortcut.Create(Path.Combine(_to, "Websites"), "News", "https://mine.example/");
        var theirs = WebsiteShortcut.Create(Path.Combine(_from, "Websites"), "News", "https://theirs.example/");
        SaveLayout(Group("a", 0, EnvPath.Collapse(theirs)));

        var tile = PinImport.Run(_from, _to, new AppSettings()).Groups[0].Tiles[0];

        Assert.Equal("https://mine.example/", WebsiteShortcut.ReadUrl(mine));
        Assert.Equal("https://theirs.example/", WebsiteShortcut.ReadUrl(EnvPath.Expand(tile)));
    }

    [Fact]
    public void Importing_twice_makes_no_second_copy()
    {
        var site = WebsiteShortcut.Create(Path.Combine(_from, "Websites"), "News", "https://example.com/");
        SaveLayout(Group("a", 0, EnvPath.Collapse(site)));

        var first = PinImport.Run(_from, _to, new AppSettings()).Groups[0].Tiles[0];
        var second = PinImport.Run(_from, _to, new AppSettings()).Groups[0].Tiles[0];

        Assert.Equal(first, second);
        Assert.Single(Directory.GetFiles(Path.Combine(_to, "Websites")));
    }

    [Fact]
    public void Brings_settings_and_picture_but_not_what_was_answered_here()
    {
        SaveLayout();
        File.WriteAllBytes(Path.Combine(_from, "background.png"), [1, 2, 3]);
        JsonStore.Save(Path.Combine(_from, "settings.json"), new AppSettings
        {
            TilesPerRow = 7, Position = MenuPosition.Right, LockLayout = true, MenuWidth = 1200, MenuHeight = 800,
            BackgroundImage = "background.png", StandAsideProcesses = ["game.exe"],
            OpenWithWinKey = true, OpenWithStartButton = true,
        });
        var settings = new AppSettings { OpenWithWinKey = false, OpenWithStartButton = false, WelcomeAnswered = true, HelpSeen = true };

        PinImport.Run(_from, _to, settings);

        Assert.Equal((7, MenuPosition.Right, true), (settings.TilesPerRow, settings.Position, settings.LockLayout));
        Assert.Equal((1200, 800), (settings.MenuWidth, settings.MenuHeight));
        Assert.Equal(["game.exe"], settings.StandAsideProcesses);
        Assert.Equal("background.png", settings.BackgroundImage);
        Assert.Equal(new byte[] { 1, 2, 3 }, File.ReadAllBytes(Path.Combine(_to, "background.png")));
        Assert.False(settings.OpenWithWinKey);
        Assert.False(settings.OpenWithStartButton);
        Assert.True(settings.WelcomeAnswered);
        Assert.True(settings.HelpSeen);
    }

    [Fact]
    public void Keeps_the_picture_chosen_here_when_the_other_version_has_none()
    {
        SaveLayout();
        JsonStore.Save(Path.Combine(_from, "settings.json"), new AppSettings());
        File.WriteAllBytes(Path.Combine(_to, "background.jpg"), [9]);
        var settings = new AppSettings { BackgroundImage = "background.jpg" };

        PinImport.Run(_from, _to, settings);

        Assert.Equal("background.jpg", settings.BackgroundImage);
        Assert.True(File.Exists(Path.Combine(_to, "background.jpg")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{ not json")]
    public void Missing_or_damaged_settings_still_bring_the_pins(string? settingsJson)
    {
        SaveLayout(Group("a", 0, "App!One"));
        if (settingsJson is not null)
            File.WriteAllText(Path.Combine(_from, "settings.json"), settingsJson);
        var settings = new AppSettings { TilesPerRow = 8 };

        Assert.Single(PinImport.Run(_from, _to, settings).Groups);
        Assert.Equal(8, settings.TilesPerRow);
    }

    [Fact]
    public void Damaged_layout_is_reported_and_changes_nothing()
    {
        File.WriteAllText(Path.Combine(_from, "layout.json"), "{ not json");
        JsonStore.Save(Path.Combine(_from, "settings.json"), new AppSettings { TilesPerRow = 7 });
        var before = Contents(_from);
        var settings = new AppSettings();

        Assert.Throws<JsonException>(() => PinImport.Run(_from, _to, settings));

        Assert.Equal(5, settings.TilesPerRow);
        Assert.Empty(Contents(_to));
        Assert.Equal(before, Contents(_from));
    }

    [Fact]
    public void Layout_with_nulls_loads()
    {
        File.WriteAllText(Path.Combine(_from, "layout.json"), """{ "groups": [ null, { "id": "a", "tiles": null } ], "tileSizes": null }""");

        Assert.Empty(Assert.Single(PinImport.Run(_from, _to, new AppSettings()).Groups).Tiles);
    }

    [Fact]
    public void The_other_versions_folder_is_never_changed()
    {
        var site = WebsiteShortcut.Create(Path.Combine(_from, "Websites"), "News", "https://example.com/");
        File.WriteAllBytes(Path.Combine(_from, "background.jpg"), [1]);
        JsonStore.Save(Path.Combine(_from, "settings.json"), new AppSettings { BackgroundImage = "background.jpg" });
        SaveLayout(Group("a", 3, EnvPath.Collapse(site)));
        var before = Contents(_from);

        PinImport.Run(_from, _to, new AppSettings());

        Assert.Equal(before, Contents(_from));
    }
}
