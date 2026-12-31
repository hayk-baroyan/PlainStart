using System.Windows;

namespace PlainStart.UI;

/// <summary>What the user allowed PlainStart to change.</summary>
public sealed record WelcomeChoice(bool WinKey, bool StartButton, bool StartAtSignIn);

/// <summary>
/// The Store version's first question, asked before PlainStart installs any hook or looks for the
/// Start button. (The GitHub version's setup asks before it installs.)
/// </summary>
public partial class WelcomeWindow : Window
{
    public WelcomeWindow()
    {
        InitializeComponent();
        TurnOn.Click += (_, _) => Finish(new(WinKey.IsChecked == true, StartButton.IsChecked == true, SignIn.IsChecked == true));
        NotNow.Click += (_, _) => Finish(new(false, false, false));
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
