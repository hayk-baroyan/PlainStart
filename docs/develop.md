# Build PlainStart

[PlainStart](../README.md) · [Install](install.md) · [How to use](guide.md) · [Uninstall](install.md#uninstall) · **Build**

## Requirements

- Windows 11, x64.
- The [.NET 10 SDK](https://dotnet.microsoft.com/download):

```powershell
winget install Microsoft.DotNet.SDK.10
```

## Build, test and run

```powershell
dotnet build
```
```powershell
dotnet test
```
```powershell
dotnet run --project src\PlainStart
```

## Make the setup

This builds the one-file setup into `dist\PlainStart-Setup.exe`:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-setup.ps1
```

## Make the Store package

This builds `dist\PlainStart-Store.msix`, the unsigned package that goes to the Microsoft Store. It
also needs the Windows SDK. See [Publish to the Microsoft Store](store.md).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-store.ps1
```

It is the same program. When it runs from the package (`Shell/StorePackage.cs`), it:

- asks before it uses the Win key or the Start button, and installs no hook until then;
- starts at sign-in through Windows' startup task, not the `Run` key;
- keeps its data in the package's own folder, so it never changes a PlainStart from GitHub;
- offers to import that version's pins and settings, which it only reads
  (`PlainStart.Core/Storage/PinImport.cs`);
- has no "Pin to PlainStart" in File Explorer, and ignores `--install` and `--uninstall`.

## Install a build from source

This installs into `%LOCALAPPDATA%\Programs\PlainStart` and starts it at sign-in (add
`-NoAutostart` to skip that):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\install.ps1
```

## Redraw the pictures

The pictures in the in-app guide (`src\PlainStart\Help\*.png`) and on these pages
(`docs\images\*.png`) are drawn from PlainStart's own controls with Windows' own apps by
`tools\PlainStart.HelpPictures`. After changing how the menu looks, redraw them. A few menus flash
on screen while it runs; it never reads or changes your own layout.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\make-help-pictures.ps1
```

## Switches for PlainStart.exe

| Switch | What it does |
|---|---|
| *(none)* | Start (and open the menu), or toggle the menu if PlainStart is already running |
| `--background` | Start without opening the menu (used at sign-in) |
| `--toggle` | Open/close the running PlainStart's menu |
| `--quit` | Ask the running PlainStart to exit |
| `--pin <path>` | Pin a folder or file (what "Pin to PlainStart" in Explorer runs) |
| `--uninstall [--quiet]` | Remove PlainStart (the same as Installed apps → Uninstall) |
| `--dump-catalog <file>` | Write every app found, and how the pinned tiles resolve, to a text file |
| `--launch <key>` | Launch one app by its key (AUMID or shortcut path) |

## Project layout

```
src/PlainStart.Core/      logic that is unit-tested: layout, pages, placement, Win-key rules, search, usage, catalog
src/PlainStart/           the Windows app: hooks, shell catalog, icons, menu window, tray, settings, help page
src/PlainStart/Help/      the in-app guide's pictures (generated)
tests/PlainStart.Tests/   xUnit tests for PlainStart.Core
tools/PlainStart.HelpPictures/  draws the guide's and these pages' pictures from the real controls
packaging/                the Store package's manifest
scripts/                  build-setup, build-store, install, uninstall, make-help-pictures
docs/                     these pages; docs/images holds their pictures (generated), docs/icon the icon's 1024 px master
```
