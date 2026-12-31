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

    /// <summary>The answer, or null when the window was closed without one (PlainStart asks again next time).</summary>
    public WelcomeChoice? Choice { get; private set; }

    void Finish(WelcomeChoice choice)
    {
        Choice = choice;
        Close();
    }
}
