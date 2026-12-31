using System.Security.Principal;
using PlainStart.Interop;

namespace PlainStart;

/// <summary>
/// One PlainStart per user session. A second launch asks the running one to toggle the menu
/// (or quit, for <c>--quit</c>) by posting a registered message to the menu window.
/// </summary>
internal static class SingleInstance
{
    public const string MenuWindowTitle = "PlainStart Menu";
    static Mutex? _mutex;

    public static uint ToggleMessage { get; } = Native.RegisterWindowMessageW("PlainStart.Toggle");
    public static uint QuitMessage { get; } = Native.RegisterWindowMessageW("PlainStart.Quit");

    public static bool TryAcquire()
    {
        var sid = WindowsIdentity.GetCurrent().User?.Value ?? Environment.UserName;
        _mutex = new Mutex(initiallyOwned: true, $@"Local\PlainStart-{sid}", out var createdNew);
        if (createdNew)
            return true;
        _mutex.Dispose();
        _mutex = null;
        return false;
    }

    /// <summary>WM_COPYDATA tag for "pin this path" ("PN").</summary>
    public const int PinCopyDataTag = 0x504E;

    /// <summary>
    /// Hands a path to the running PlainStart. Retries for 5 s, so several items pinned at once
    /// while PlainStart is still starting are not lost.
    /// </summary>
    public static bool SendPin(string path)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (true)
        {
            var hwnd = Native.FindWindowW(null, MenuWindowTitle);
            if (hwnd != IntPtr.Zero && Native.SendCopyData(hwnd, PinCopyDataTag, path))
                return true;
            if (DateTime.UtcNow > deadline)
                return false;
            Thread.Sleep(100);
        }
    }

    /// <summary>The program file of the running PlainStart, or null if it can't be told.</summary>
    public static string? RunningExe()
    {
        var hwnd = Native.FindWindowW(null, MenuWindowTitle);
        if (hwnd == IntPtr.Zero || GetWindowThreadProcessId(hwnd, out var pid) == 0)
            return null;
        try
        {
            using var process = System.Diagnostics.Process.GetProcessById((int)pid);
            return process.MainModule?.FileName;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    /// <summary>Signals the running instance; returns false if none was found.</summary>
    public static bool Signal(string command)
    {
        var hwnd = Native.FindWindowW(null, MenuWindowTitle);
        if (hwnd == IntPtr.Zero)
            return false;
        var msg = command == "quit" ? QuitMessage : ToggleMessage;
        return Native.PostMessageW(hwnd, msg, IntPtr.Zero, IntPtr.Zero);
    }
}
