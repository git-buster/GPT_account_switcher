# Local history sharing

GPT Switcher 0.6.26 · Author: git-buster

Requires Windows 10/11, .NET Framework 4.8 and one complete supported official desktop client, including its official Codex helper. Local history sharing needs a suitable local disk, normally NTFS. An unsupported client is rejected during verification.

1. Quit the old switcher using **Exit GPT Switcher**, then run this folder's **ChatGPTAccountSwitcher.exe**. Keep the accompanying configuration file beside it.
2. Open the compact panel from either tray mouse button. Choose **Organize local history**.
3. Leave **Use one shared local history** checked. Read the confirmation, then choose **Close apps and organize** only when important tasks have finished. All supported official ChatGPT/Codex clients in this Windows session close. Do not reopen them during organization.
4. Wait for the completion message. Select the accounts to open them again. Their local original histories and indexes now use one common source. New empty accounts attach automatically; accounts with pre-existing independent history need another offline organization.
5. A and B may run simultaneously on different chats. Before continuing the same chat in B, use **File → Quit** in A, then reopen that chat in B. Stopping a turn or closing with × can leave A's writer lock held. Running organization again also closes both clients first. An unfinished model operation is not transferred.

![Fictional panel](images/panel-en.png)

![Organization confirmation](images/history-en.png)

Local records are consolidated rather than duplicated per account. The latest operation keeps a database snapshot and superseded duplicate records for recovery. A later successful organization removes older marked backup folders. Normal account sign-ins remain separate. Local project entries are refreshed during organization; shared history does not synchronize every window's live view.

Conflicting versions or missing source records stop organization. Originals and recovery information are retained. If recovery is required, keep clients closed and run **Organize local history** again. Clearing the shared-history checkbox starts independent history for extra accounts; existing common history remains in the default account. After changing this layout, use the current switcher version; old switchers cannot load the updated settings.

## Install, accounts and settings

Choose the portable ZIP or the MSI installer. The portable EXE needs its accompanying configuration file; the MSI creates desktop and Start menu shortcuts. It installs for the current user. Optional **Start GPT Switcher with Windows** is initially off and can also be changed in settings. Startup opens only the switcher tray icon. Quit any old running switcher before updating.

Only one complete supported official client installation is needed. Use **Add account**, enter a local display name, select the account and sign in through its official window. Choose **Keep apps open** to open an additional account alongside others. Selecting an already-running account restores its window. Either tray mouse button opens the same panel.

When important tasks have finished, choose **Close all GPT apps** beside **Open ChatGPT**. The button immediately closes the verified official ChatGPT/Codex clients and their verified helper processes in this Windows session. Active tasks are interrupted and the switcher stays open.

The first detected client path is saved. You may also choose the official executable or a supported desktop shortcut and save settings. **If opening fails after an official update or move, use Accounts and settings → Auto detect → Save settings.**

![Client path settings](images/app-en.png)

## Usage snapshots and languages

**Refresh all usage** queries the official helper for the available plan, remaining Work/Codex quota and reset times. It does not promise allowances for every ChatGPT feature. EXE launches refresh, including a second launch while running; tray opens do not. Choose **5 minutes, 10 minutes, 30 minutes, 1 hour, 2 hours or Never** in settings. Never disables the periodic timer. The lower-right time is the latest successful query; failed or cached results leave it unchanged.

![Refresh preferences](images/quota-en.png)

English is the default. Simplified Chinese, Traditional Chinese, French and Japanese are available in **Accounts and settings → Language**. The author credit is plain text. Project and Feedback buttons open the repository and issue page directly.

[English](USAGE.md) · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md) · [Français](README.fr.md) · [日本語](README.ja.md)

When a supported registered official package is replaced by an update, the switcher verifies the current installation from the same application family and remembers its new path. You can save language and refresh preferences without rechecking an unchanged client path. Newly selected paths are still verified. If recovery fails, use **Accounts and settings → Auto detect → Save settings**.

The MSI retains a matching local source package for repair. If Windows requests an older installer, select that version’s original `.msi` file, not a folder or a newer package. Upgrade by running the new installer and keep Windows Installer’s own cache intact. During organization the panel stays visible and remains usable afterward, including after a failure. If independent startup is unavailable, the panel remains open and explains why client shutdown cannot proceed; parallel opening remains available.

MSI repair and uninstall use an embedded maintenance helper, including when the installed EXE is missing. The retained source package is removed after successful uninstall.

## Startup recovery and uninstall

If the original account settings cannot be opened, the panel still opens in recovery mode. Click its recovery notice for the reason. When possible, a separate private recovery workspace lets you add accounts and sign in again, with independent history. Organization is disabled there. Restart the current version after fixing access to retry the original workspace. Unsupported settings formats and encryption problems are shown separately from permissions. An older version may reject newer settings even when running as administrator.

If **Repair permissions** appears, choose it to remove the extra Codex sandbox read permission and reload the original accounts in the current panel. This repair works offline.

To uninstall the MSI edition, use **Start → Uninstall GPT Switcher**, or **Windows Settings → Apps → GPT Switcher → Uninstall**. Uninstall closes the switcher, removes the installed program, documentation, shortcuts and its own startup entry. If history organization is running, finish it before uninstalling. Official client installations, account sign-ins and working history are retained. For the portable edition, exit the switcher and remove its program folder.

## Updates and compatibility

The MSI closes the running switcher before replacing program files and gives each maintenance stage its own progress description. It keeps official account windows open. If the switcher is organizing history, finish that operation and retry setup. A new EXE also checks the running switcher version before forwarding an open request. Existing ordinary desktop and Start menu links to verified older copies are redirected to the installed version. Files in an old download folder remain that older version; use the installed GPT Switcher shortcut.

Silent maintenance preserves an existing switcher startup choice. The setting can be changed in the panel. Uninstall removes this installation’s program, guides, MSI registration, application registry values, shortcuts targeting it and its own startup entry. Other copies’ custom commands, official clients, sign-ins and working histories are retained.

Use Windows 10/11, .NET Framework 4.8, and one complete supported official desktop client with its bundled helper. Configure each PC and sign in separately. Accounts and settings → Check app verifies the client, helper startup and local directory-link support. Organization performs these checks before closing clients; a failed check leaves account selection available. If detection fails after an official update, use Auto detect → Save settings. Quota results depend on the signed-in account, available official interfaces and network access. Shared local history still respects the official per-chat writer lock. Other client builds and architectures need verification; future official updates can change compatibility. This release has not been fully tested with real sign-ins on a second physical PC.

## Folder changes and removal

Each PC detects its own official client installation. A different drive or user folder is supported when the selected complete official bundle passes verification; a supported shortcut can also be selected. After moving or updating the official client, use **Accounts and settings → Auto detect → Save settings**, or choose its new executable. This does not move working files.

Keep existing shared-history directories in place. If one is moved or becomes unavailable, shared opening and organization stop with guidance instead of creating empty replacement history. Restore the original location before retrying. A moved project folder needs its local project entry updated. An old client still running from another installation blocks offline changes; quit it first. The panel and parallel account opening remain available.

Uninstall removes only GPT Switcher program files and its installation, shortcut and startup registrations. It does not close or remove the official client, sign-ins, projects, local histories, backups or the existing shared-history folder links. Basic and reduced-UI maintenance preserve the existing switcher startup choice, as silent maintenance does.

Setup uses its own scoped switcher shutdown instead of Windows Restart Manager. It does not request automatic closure or relaunch of other applications. If another process holds the installed program file, release that file and retry setup.

## Repair or uninstall an installed copy

For an older copy whose setup only offers Install / repair, install the current version first. Refresh the program list in Geek or Windows Installed apps, select **GPT Switcher → Uninstall**, then confirm **Uninstall** in the setup window. Its registered removal command now opens removal directly.

You can also reopen the **same version’s MSI**: an installed copy shows **Reinstall**, **Repair**, **Uninstall** and **Cancel**. Repair restores missing program files; Uninstall opens a confirmation, removal progress and a removal-completed page. Cancelling leaves the installed copy unchanged. **Start menu → Uninstall GPT Switcher** remains available. These MSI options apply to the installed edition; the portable edition is removed by exiting it and deleting its program folder.

Every removal route affects only the switcher’s installed program, guides, shortcuts and its own installation/startup registration. The official client, sign-ins, projects, histories, backups and existing shared-history directory links remain in place. Wait for a switcher history operation to finish before uninstalling.

## Interrupted setup and missing icons

A Windows setup record can remain even if installation was interrupted. Reopen this version’s MSI and choose **Reinstall** to restore all program files and the desktop / Start menu shortcuts. **Repair** also refreshes the package cache and shortcuts. The installed record alone is not proof that files are complete.

The installer filename now includes its version. If Windows asks for an older original package, use that exact version and package, not a newer MSI with a similar name. Browse to the actual `.msi` file; a folder is not itself an installation package. Matching original installers are retained locally and registered as preferred repair sources.

## Closing clients and runtime helpers

The official desktop may run its Codex helper from a separate runtime-cache directory. Version 0.6.24 includes it in both **Close all, then open** and **Close apps and organize** when its contents exactly match the verified bundled helper. A different directory alone no longer blocks closing. Unverified binaries and clients Windows will not allow the switcher to inspect still stop offline changes with guidance. The switcher checks that clients have exited before organizing records or opening the next account.

Shutdown progress and access warnings follow the selected language. Hover over a shortened panel message to read the full wrapped explanation.
