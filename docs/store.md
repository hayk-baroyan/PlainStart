# Publish PlainStart to the Microsoft Store

[PlainStart](../README.md) · [Build](develop.md) · **Store**

## Steps

1. Raise `<Version>` in `src\PlainStart\PlainStart.csproj` for an update, then build the package:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-store.ps1
   ```

2. In [Partner Center](https://partner.microsoft.com/dashboard), open **PlainStart** and start a
   submission.
3. Upload `dist\PlainStart-Store.msix` under **Packages**. It is unsigned on purpose; Microsoft
   signs it.
4. Fill in the rest from the sections below, and submit.

## Properties

- **Category:** Utilities & tools
- **Does it access, collect or transmit personal information?** **Yes.** It accesses some on the PC
  (installed apps, what is opened from it, pinned files and websites, the account picture), although
  it transmits none. Store policy 10.5.1 asks every desktop app for a privacy policy anyway.
- **Privacy policy URL:** `https://haykbaroyan.com/projects/plainstart/privacy`. It must be live
  before you submit, and say the same as [privacy.md](privacy.md).
- **Website:** `https://github.com/hayk-baroyan/PlainStart`
- **Support contact:** `https://github.com/hayk-baroyan/PlainStart/issues`
- **Price:** Free
- **Age rating questionnaire:** a utility with no user content, purchases, ads, communication or
  data sharing. Nothing leaves the PC, so answer No to sharing information or location.

## Description

> PlainStart is a plain, fast Start menu for Windows 11, with a rail of shortcuts, your apps from A
> to Z, and pinned tiles in named groups.
>
> With your permission, it opens with the Win key and the taskbar's Start button in place of the
> Windows Start menu. It asks the first time you run it, and you can turn either off at any time.
> The Windows Start menu stays installed and comes back when you exit or uninstall PlainStart.
>
> • Start typing to search your apps.
> • Pin apps, files, folders and websites, and arrange them in groups and pages.
> • Opens next to the taskbar, on every monitor.
> • Win shortcuts such as Win+E and Win+R keep working.
> • Lock the menu against accidental changes, or put your own picture behind it.
> • Works offline: no account, no ads, no analytics. What it remembers, such as your pins and the
> apps you open, stays on your PC.
>
> Good to know: to open with the Win key and the Start button, PlainStart has to keep running, and
> while it does it watches for that key and for clicks on that button. It never records what you
> type. It needs a keyboard or mouse, and Windows 11 on an x64 PC.
>
> PlainStart is free and open source. It is not made by or connected with Microsoft.

**Short description:** A plain, fast Start menu for Windows 11: your apps from A to Z and pinned
tiles in named groups. Free, offline and open source.

**Search terms:** start menu, app launcher, pinned tiles, app list, taskbar, launcher, start

**What's new in this version (1.1.0):** Moving from the version on GitHub? PlainStart can now import
your pins, groups, pinned websites, background picture and settings. It asks on first run, or use
PlainStart settings > Import pins.

**Screenshots:** the pictures in [`docs/store`](store).

## Why it needs runFullTrust

> PlainStart is a WPF desktop app that lists and opens the user's installed desktop and Store apps.
> That needs the Windows shell APIs, which are only available to full-trust desktop apps.

It is the only capability the package declares. It declares no internet, location, camera,
microphone, contacts or library capability, because PlainStart uses none of them. When a change to
PlainStart adds a capability, or accesses or stores something new, update [privacy.md](privacy.md),
the page on haykbaroyan.com and the answers above together.

## Notes for certification

> PlainStart is a Start menu that opens in place of the Windows one, only with the user's consent
> (policy 10.2.8).
>
> CONSENT: On first run a window asks whether PlainStart may open with the Win key, open with the
> taskbar Start button, and start at sign-in. Until the user presses "Turn on", no hook is installed
> and the taskbar is not inspected. "Not now" leaves everything with Windows. Each choice can be
> changed in PlainStart settings (the brush icon in the menu, or right-click the tray icon >
> Settings).
>
> METHODS: Only documented, user-mode Windows APIs are used:
> - SetWindowsHookEx with WH_KEYBOARD_LL and WH_MOUSE_LL, in PlainStart's own process, to recognise
>   the Win key, Ctrl+Esc and a click on the Start button. Other input is passed on and never
>   recorded.
> - SendInput, so that a handled Win key press does not also open the Windows Start menu.
> - Microsoft UI Automation, read-only, to get the position of the Start button on the taskbar. It
>   does not click, change or automate anything.
> Nothing is injected into Explorer or any other process, no system file or Windows setting is
> changed, and there is no driver or service.
>
> UNDO: Exiting PlainStart (right-click the tray icon > Exit PlainStart) or uninstalling it returns
> the Win key and the Start button to Windows immediately. Windows removes the app's data on
> uninstall.
>
> PRIVACY: PlainStart sends nothing off the PC. It stores the user's layout, settings, app usage and a
> log in the package's LocalState folder, as the privacy policy describes.
>
> IMPORT: If the user also installed PlainStart from GitHub, this version offers to copy that one's
> pins and settings from %LOCALAPPDATA%\PlainStart. It only reads that folder, and only copies when
> the user chooses to. Without that version installed, the option is not shown.
>
> TO TEST: Open PlainStart, press "Turn on", then press the Win key or click Start. No account or
> network is needed.
