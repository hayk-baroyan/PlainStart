using System.Windows;

namespace PlainStart.UI;

/// <summary>What the user allowed PlainStart to change.</summary>
public sealed record WelcomeChoice(bool WinKey, bool StartButton, bool StartAtSignIn, bool ImportPins);

/// <summary>
/// The Store version's first question, asked before PlainStart installs any hook or looks for the
/// Start button. (The GitHub version's setup asks before it installs.)
/// </summary>
public partial class WelcomeWindow : Window
{
    /// <param name="canImport">A PlainStart from GitHub left pins on this PC.</param>
    public WelcomeWindow(bool canImport)
    {
        InitializeComponent();
        if (canImport)
        {
            Import.Visibility = Visibility.Visible;
            Import.IsChecked = true;
        }
        TurnOn.Click += (_, _) => Finish(new(WinKey.IsChecked == true, StartButton.IsChecked == true, SignIn.IsChecked == true, Import.IsChecked == true));
        NotNow.Click += (_, _) => Finish(new(false, false, false, false));
    }

    /// <summary>
    /// The answer, raised while this window is still open and in front. Not raised when the window is
    /// closed without one (PlainStart asks again next time).
    /// </summary>
    /// <remarks>
    /// Opening the menu must not wait for <see cref="Window.Closed"/>: by then Windows has put another
    /// app in front, and the menu hides itself when that app gets the focus.
    /// </remarks>
    public event Action<WelcomeChoice>? Answered;

    void Finish(WelcomeChoice choice)
    {
        try { Answered?.Invoke(choice); }
        finally { Close(); }
    }
}
