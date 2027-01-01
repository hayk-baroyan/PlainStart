# PlainStart privacy policy

[PlainStart](../README.md) · [Install](install.md) · [How to use](guide.md) · **Privacy**

Last updated: January 1, 2027

**PlainStart does not send any information to its developer or to anyone else.** To work as a Start
menu, it accesses the information listed below on your PC and stores some of it there, in your own
Windows user account.

PlainStart has no accounts, ads, analytics or crash reporting, and no online service.

## What PlainStart accesses, why, and what it stores

| Information | Why PlainStart uses it | What it stores on your PC |
|---|---|---|
| **Key presses and mouse clicks.** While "Open with the Win key" is on, Windows passes key presses and clicks through PlainStart, whichever app you are using. With only "Open with the taskbar Start button" on, it passes just the clicks. | To recognise the Win key, Ctrl+Esc and a click on the Start button. Other key presses and clicks go on to the app you are using. | Nothing. Key presses and clicks are never saved. |
| **What you type in PlainStart's search box** | To search the app list. | Nothing. |
| **The taskbar** | To find the Start button. | The Start button's position on screen, in the log. |
| **Your installed apps:** their names, icons, locations and install dates | To show the app list, search and Recently installed. | An identifier or file path for each app, and when it was installed or first seen. This stays after you remove the app. |
| **What you open from PlainStart:** apps, and the files, folders and websites you pinned | To show Suggested and to order search results. | For each one, a score based on how often and how recently you opened it, and when you last did. |
| **Files, folders and websites you pin,** and the names you give to groups and websites | To show and open them. | Their paths, addresses and names. Pins are also written to the log. |
| **Your Windows account picture** | To show it in the menu. PlainStart reads the picture Windows already has. | Nothing. It makes no copy. |
| **Your Windows account's identifier (SID)** | To find your account picture and to run only one PlainStart per account. | Nothing. |
| **A background picture,** if you choose one | To show it behind the menu. | A full copy of the picture file, until you choose another or remove it. |
| **Which app is in front** | To leave the Win key to Remote Desktop, a virtual machine or a similar app while you use it. | Only when that happens: the app's file name, in the log. |
| **Windows' environment variables,** when they change | To pass the current ones to the apps you open. | Nothing. |
| **Pins and settings of a PlainStart you installed from GitHub.** The Microsoft Store version looks for them, and reads them only when you choose to import them. | To bring your pins, groups, pinned websites, background picture and settings along. | A copy of them, and how many pins were imported, in the log. The other PlainStart's files are not changed. |
| **Your PlainStart settings** | To keep your choices. | The settings. |

The **log** is a text file that helps find problems. It records when PlainStart starts and stops,
pins, and errors, with dates and times. It can include names and paths of apps and files, and
addresses of websites you pinned. When it reaches about 1 MB, PlainStart empties it and starts again.

## Who it is shared with

No one. PlainStart does not send, sell or share this information, and its developer has no access to
it. If you choose to send someone your log or settings, for example when you report a problem, they
will see what is in those files.

When you open an app, file or website from PlainStart, Windows opens it in the app or browser it
belongs to. If you pin something on a network drive, Windows contacts that drive so PlainStart can
show and open it. Other apps and websites have their own privacy policies.

If you install PlainStart from the Microsoft Store or download it from GitHub, Microsoft or GitHub
handles that download under its own privacy policy.

## Where it is stored, and how it is protected

Everything is in one folder in your Windows user account:

- **Microsoft Store version:**
  `%LOCALAPPDATA%\Packages\haykb.PlainStart_jyqwsbxpfyab2\LocalState`
- **GitHub version:** `%LOCALAPPDATA%\PlainStart`

Windows' folder permissions protect it: by default, only your account, Windows itself and this PC's
administrators can open it. Programs you run under your account can usually read it too.

PlainStart does not encrypt these files itself. If BitLocker or device encryption is on, Windows
encrypts them with the rest of the drive.

## Your choices

**Limit what PlainStart uses.** In PlainStart settings you can turn off the Win key, the Start button
and starting at sign-in, and remove the background picture. With both the Win key and the Start
button off, PlainStart no longer receives key presses and clicks from other apps. Remembering what
you open can't be turned off, but you can delete it as described below.

**See your information.** Paste the folder's address from above into File Explorer. The files are
plain text you can open in Notepad, apart from the background picture:

| File | What is in it |
|---|---|
| `settings.json` | Your settings |
| `layout.json` | Your groups and what you pinned |
| `usage.json` | Your installed apps, and what you opened |
| `plainstart.log` | The log |
| `Websites` | A shortcut for each website you pinned |
| `background` and a picture ending | Your background picture |

A file ending in `.bad` is a damaged copy PlainStart set aside.

**Delete some of it.** Exit PlainStart (right-click its tray icon → **Exit PlainStart**), delete the
files you don't want, and start it again. It makes new, empty ones. Unpinning a website removes its
tile but leaves its shortcut in `Websites`; delete it there if you want it gone.

**Delete all of it.** Exit PlainStart and delete everything in the folder, or uninstall PlainStart in
**Settings → Apps → Installed apps**. Uninstalling deletes the folder. If uninstalling the GitHub
version runs into a problem, it leaves a short log, `plainstart-uninstall.log`, in your temporary
files folder (`%TEMP%`).

## Changes and questions

This policy is updated when PlainStart changes what it accesses or stores, and the date at the top
changes with it. For questions,
[open an issue on GitHub](https://github.com/hayk-baroyan/PlainStart/issues). Issues are public, so
leave out anything private.
