using System.Windows;
using PlainStart.Core.Diagnostics;
using PlainStart.Core.Settings;
using PlainStart.Core.Storage;
using PlainStart.Shell;

namespace PlainStart.UI;

/// <summary>The few options PlainStart has. Every change applies and saves immediately.</summary>
public partial class SettingsWindow : Window
{
    readonly AppServices _services;
    readonly Action _rerender;
    readonly Action _applyBackground;
    readonly Action _reloadMenu;
    bool _loading = true;

    public SettingsWindow(AppServices services, Action rerender, Action applyBackground, Action reloadMenu)
    {
        _services = services;
        _rerender = rerender;
        _applyBackground = applyBackground;
        _reloadMenu = reloadMenu;
        InitializeComponent();

        var settings = services.Settings;
        if (StorePackage.IsActive)
        {
            // Windows owns this switch for a Store app; "Pin to PlainStart" needs the real registry.
            PinInExplorer.Visibility = Visibility.Collapsed;
            StartWithWindows.IsEnabled = false;
            Loaded += (_, _) => UpdateStoreStartup(StorePackage.StartupState);
        }
        else
        {
            StartWithWindows.IsChecked = Autostart.IsEnabled();
        }
        WinKey.IsChecked = settings.OpenWithWinKey;
        StartButton.IsChecked = settings.OpenWithStartButton;
        PinInExplorer.IsChecked = settings.ShowPinInExplorer;
        ShowMenuOptions();
        if (AppServices.CanImportPins)
            ImportPanel.Visibility = Visibility.Visible;

        StartWithWindows.Click += (_, _) =>
        {
            if (StorePackage.IsActive)
            {
                var on = StartWithWindows.IsChecked == true;
                UpdateStoreStartup(() => StorePackage.SetStartAtSignIn(on));
            }
            else if (StartWithWindows.IsChecked == true && Environment.ProcessPath is { } exe)
                Autostart.Enable(exe);
            else
                Autostart.Disable();
        };
        PositionLeft.Checked += (_, _) => SetPosition(MenuPosition.Left);
        PositionCenter.Checked += (_, _) => SetPosition(MenuPosition.Center);
        PositionRight.Checked += (_, _) => SetPosition(MenuPosition.Right);
        PinInExplorer.Click += (_, _) =>
        {
            settings.ShowPinInExplorer = PinInExplorer.IsChecked == true;
            services.SaveSettings();
            if (settings.ShowPinInExplorer && Environment.ProcessPath is { } exe)
                ExplorerVerb.Register(exe);
            else
                ExplorerVerb.Unregister();
        };
        WinKey.Click += (_, _) => ApplyInput();
        StartButton.Click += (_, _) => ApplyInput();
        TilesPerRow.ValueChanged += (_, _) =>
        {
            if (_loading)
                return;
            settings.TilesPerRow = (int)TilesPerRow.Value;
            TilesValue.Text = settings.TilesPerRow.ToString();
            services.SaveSettings();
            _rerender();
        };
        ChooseBackground.Click += (_, _) => ChooseBackgroundImage();
        RemoveBackground.Click += (_, _) => SetBackground(null);
        ImportPins.Click += (_, _) => ImportFromGitHubVersion();
        Exit.Click += (_, _) => App.Quit();
    }

    /// <summary>Shows the options an import can change.</summary>
    void ShowMenuOptions()
    {
        var settings = _services.Settings;
        _loading = true;
        TilesPerRow.Value = settings.TilesPerRow;
        PositionLeft.IsChecked = settings.Position == MenuPosition.Left;
        PositionCenter.IsChecked = settings.Position == MenuPosition.Center;
        PositionRight.IsChecked = settings.Position == MenuPosition.Right;
        TilesValue.Text = settings.TilesPerRow.ToString();
        RemoveBackground.IsEnabled = settings.BackgroundImage is not null;
        _loading = false;
    }

    void ImportFromGitHubVersion()
    {
        if (MessageBox.Show(this, "Import the pins, groups, background picture and settings of the PlainStart you installed from GitHub?\n\n" +
                "They replace the pins and groups you have here now.",
                "PlainStart", MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.OK)
            return;
        if (_services.ImportPins() is { } problem)
        {
            MessageBox.Show(this, $"Couldn't import your pins: {problem}", "PlainStart", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        ShowMenuOptions();
        _reloadMenu();
        MessageBox.Show(this, "Your pins are here now.\n\nOnce you have checked them, you can uninstall the other PlainStart. " +
                "That also closes this one, so open it again afterwards.",
            "PlainStart", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>Shows Windows' startup switch, and where to change it when only Windows may.</summary>
    async void UpdateStoreStartup(Func<Task<Windows.ApplicationModel.StartupTaskState>> action)
    {
        StartWithWindows.IsEnabled = false;
        try
        {
            var state = await action();
            StartWithWindows.IsChecked = StorePackage.IsOn(state);
            StartWithWindows.IsEnabled = !StorePackage.IsLocked(state);
            StartWithWindows.Content = "Start PlainStart when I sign in"
                + (StorePackage.IsLocked(state) ? " (change it in Windows Settings → Apps → Startup)" : "");
        }
        catch (Exception ex)
        {
            Log.Write(ex, "Start at sign-in");
        }
    }

    void ChooseBackgroundImage()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Title = "Choose a background image", Filter = BackgroundStore.DialogFilter };
        if (dialog.ShowDialog(this) != true)
            return;
        if (MenuBackground.Load(dialog.FileName) is null)
        {
            MessageBox.Show(this, "PlainStart can't read this picture. Choose a different file.",
                "PlainStart", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        string name;
        try
        {
            name = BackgroundStore.Save(dialog.FileName, AppPaths.DataDir);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Log.Write(ex, "Saving background image");
            MessageBox.Show(this, $"Couldn't save the picture: {ex.Message}", "PlainStart", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        SetBackground(name);
    }

    /// <summary>Stores the choice (null = none, which also deletes the copy) and updates the menu at once.</summary>
    void SetBackground(string? name)
    {
        if (name is null)
        {
            try { BackgroundStore.Clear(AppPaths.DataDir); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log.Write(ex, "Removing background image"); }
        }
        _services.Settings.BackgroundImage = name;
        _services.SaveSettings();
        _applyBackground();
        RemoveBackground.IsEnabled = name is not null;
    }

    void SetPosition(MenuPosition position)
    {
        if (_loading)
            return;
        _services.Settings.Position = position;
        _services.SaveSettings();
    }

    void ApplyInput()
    {
        _services.Settings.OpenWithWinKey = WinKey.IsChecked == true;
        _services.Settings.OpenWithStartButton = StartButton.IsChecked == true;
        _services.SaveSettings();
        _services.ApplyInputSettings();
    }
}
