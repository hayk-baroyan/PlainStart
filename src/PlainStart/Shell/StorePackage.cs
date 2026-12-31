using System.Runtime.InteropServices;
using PlainStart.Core.Diagnostics;
using PlainStart.Core.Settings;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;

namespace PlainStart.Shell;

/// <summary>
/// The Microsoft Store version: the same program inside an MSIX package. There Windows does the
/// installing, updating and removing, and gives the app a private registry and data folder.
/// </summary>
internal static class StorePackage
{
    /// <summary>The startup task's id in packaging\AppxManifest.xml.</summary>
    const string StartupTaskId = "PlainStartAtSignIn";

    /// <summary>True only for the PlainStart.exe that belongs to the package.</summary>
    public static bool IsActive { get; } = PackageRoot.Contains(PackagePath(), Environment.ProcessPath);

    public static string DataDir => Windows.Storage.ApplicationData.Current.LocalFolder.Path;

    /// <summary>Whether Windows started PlainStart at sign-in (a startup task can't pass --background).</summary>
    public static bool StartedAtSignIn()
    {
        try { return AppInstance.GetActivatedEventArgs()?.Kind == ActivationKind.StartupTask; }
        catch (Exception ex)
        {
            Log.Write(ex, "Reading how PlainStart was started");
            return false;
        }
    }

    public static async Task<StartupTaskState> StartupState()
    {
        var task = await StartupTask.GetAsync(StartupTaskId);
        return task.State;
    }

    /// <summary>
    /// Turns starting at sign-in on or off and returns the resulting state. Windows refuses to turn it
    /// on again after the user turned it off in Settings or Task Manager.
    /// </summary>
    public static async Task<StartupTaskState> SetStartAtSignIn(bool on)
    {
        var task = await StartupTask.GetAsync(StartupTaskId);
        if (on)
            await task.RequestEnableAsync();
        else
            task.Disable();
        var state = (await StartupTask.GetAsync(StartupTaskId)).State;
        Log.Write($"Start at sign-in: asked for {(on ? "on" : "off")}, now {state}");
        return state;
    }

    public static bool IsOn(StartupTaskState state) => state is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy;

    /// <summary>Only Windows' own Settings (or an administrator) can change it now.</summary>
    public static bool IsLocked(StartupTaskState state) =>
        state is StartupTaskState.DisabledByUser or StartupTaskState.DisabledByPolicy or StartupTaskState.EnabledByPolicy;

    static string? PackagePath()
    {
        uint length = 0;
        if (GetCurrentPackagePath(ref length, null) != ERROR_INSUFFICIENT_BUFFER)
            return null; // APPMODEL_ERROR_NO_PACKAGE: an ordinary program
        var buffer = new char[length];
        return GetCurrentPackagePath(ref length, buffer) == 0 ? new string(buffer, 0, (int)length - 1) : null;
    }

    const int ERROR_INSUFFICIENT_BUFFER = 122;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern int GetCurrentPackagePath(ref uint pathLength, [Out] char[]? path);
}
