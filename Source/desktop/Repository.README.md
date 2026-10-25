# GPT Switcher for Windows

Author: **git-buster** · Version: **0.6.24** · MIT License

[English](Source/docs/USAGE.md) · [简体中文](Source/docs/README.zh-Hans.md) · [繁體中文](Source/docs/README.zh-Hant.md) · [Français](Source/docs/README.fr.md) · [日本語](Source/docs/README.ja.md)

A compact Windows tray panel for multiple official ChatGPT accounts, Work/Codex usage snapshots and shared local history. **English is the default language.** Left-click or right-click the tray icon to open the same small panel.

<img src="Source/docs/images/panel-en.png" width="350" alt="GPT Switcher panel with fictional accounts">

## Download

| Edition | Download | Getting started |
| --- | --- | --- |
| Portable | [Portable ZIP](https://github.com/git-buster/GPT_account_switcher/releases/download/v0.6.24/ChatGPTDesktopSwitcher-0.6.24.zip) | Extract the entire ZIP and double-click `ChatGPTAccountSwitcher.exe`. Keep the accompanying configuration file beside it. |
| Installer | [Windows MSI](https://github.com/git-buster/GPT_account_switcher/releases/download/v0.6.24/ChatGPTDesktopSwitcher-0.6.24-Setup.msi) | Double-click to install for your Windows user. Desktop and Start menu shortcuts are created. |
| Source | [Source ZIP](https://github.com/git-buster/GPT_account_switcher/releases/download/v0.6.24/ChatGPTDesktopSwitcher-0.6.24-source.zip) | Build instructions are in [Source/README.md](Source/README.md). |

[Release notes and checksums](https://github.com/git-buster/GPT_account_switcher/releases/tag/v0.6.24) · [Portable folder](Portable) · [Installer folder](Installer) · [Source folder](Source)

Requires Windows 10/11, .NET Framework 4.8 and one complete supported official ChatGPT/Codex desktop client with its bundled helper. Local history sharing needs a suitable local disk, normally NTFS. You do not need multiple official client installations.

## First use

1. Install the MSI or extract the portable ZIP. Use one edition at a time.
2. Open **Accounts and settings**. Use **Auto detect**, check the displayed official client path and **Save settings**. You can also choose a verified official executable or a supported desktop shortcut.
3. Select an account and sign in through its official client window. Use **Add account** for another account and sign in separately.
4. Choose **Keep apps open** when opening additional accounts alongside existing windows. Selecting an already-running account restores its window.
5. Choose a language and an optional refresh interval in settings. Starting the switcher with Windows is optional and initially off; it opens only the switcher tray icon.

**If opening fails after the official client is updated or moved, use Accounts and settings → Auto detect → Save settings.**

## Features

- Add, rename and open multiple accounts from one compact panel.
- Restore an existing account window, keep other clients open, or explicitly close supported clients before opening an account.
- View the returned plan, remaining Work/Codex usage and reset times, with the last successful refresh time at the lower right.
- Refresh on EXE launch, including re-launching it while running. Opening the tray panel does not refresh. Automatic intervals: 5, 10 or 30 minutes; 1 or 2 hours; Never.
- Select common or independent local history, and organize local project entries with recovery backups.
- Use English, Simplified Chinese, Traditional Chinese, French or Japanese.

## Share local Work/Codex history

Wait for important tasks to finish. Select **Organize local history → Use one shared local history → Close apps and organize**. This closes supported official clients in the current Windows session and interrupts any remaining tasks. Keep them closed until the completion message, then reopen accounts from the panel. The switcher stays available during organization.

<img src="Source/docs/images/history-en.png" width="350" alt="Local history organization confirmation with fictional data">

**Different chats can run in accounts A and B simultaneously. Before continuing the same chat in B, use File → Quit in A, then reopen the chat in B.** Closing a window with × or stopping a turn can leave its writer lock held. An unfinished model operation is not transferred.

New empty accounts attach automatically when sharing is enabled. Accounts with existing independent history need another offline organization. Missing source records or conflicting versions stop the operation and retain recovery information. This feature concerns local history and project entries; it does not merge cloud projects or every window's live view. See the [illustrated guides](Source/docs/USAGE.md) before changing history modes.

## Update, repair and uninstall

- **Update:** quit an older running switcher, then run the new version's MSI. Use the installed GPT Switcher shortcut afterward; an EXE in an old download folder remains that older version.
- **Missing files or desktop icon:** reopen the same version's MSI and choose **Reinstall** or **Repair**. Both restore missing program files and desktop / Start menu shortcuts, including after an interrupted setup.
- **Windows asks for an older MSI:** select that version's original `.msi` file. A folder or a newer installer is not a replacement. The installer retains a matching local source for maintenance; keep Windows Installer's cache intact.
- **Uninstall:** use **Start → Uninstall GPT Switcher**, **Windows Settings → Apps**, or **Uninstall** in the same version's MSI. It removes the switcher's installed program, guides, shortcuts and its own startup entry. Official clients, sign-ins, projects and history are retained. Finish history organization before uninstalling.
- **Portable removal:** exit the switcher, then delete its extracted program folder.

If original settings cannot be opened, the panel remains accessible in recovery mode and explains the problem. History organization is disabled until access is restored. When available, a separate recovery workspace supports new sign-ins. Restart the current version after fixing access.

[Report an issue](https://github.com/git-buster/GPT_account_switcher/issues/new) · [Security](SECURITY.md) · [License](LICENSE)

This project is independent of OpenAI. Use accounts you are authorized to access and follow the applicable service terms.
