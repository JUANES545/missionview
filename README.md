# Amon View

<img src="assets/branding/amon-view.png" alt="Amon View logo" width="64" height="64">

A Mission Control-style overview for Windows. See your open windows across displays, preview them, and switch to the one you need.

## Get started

Download the `MissionView-<version>-Setup.exe` installer from [Releases](https://github.com/JUANES545/missionview/releases/latest), run it, then open **Amon View** from Start. The download keeps the old filename so existing installations can update. Requires **Windows 11 x64, version 24H2 (build 26100) or later**. Setup includes the .NET runtime.

Press `Win+W` to open the overview. Click a window to switch to it, or press `Escape` to return.

## Animated walkthroughs

### Overview and window switching

Browse previews with the keyboard, then switch to an open window.

https://github.com/user-attachments/assets/f5e6dfb9-f18e-4013-a5e5-19147b8f3fc2

<details>
<summary>Find and manage windows</summary>

#### Search and held preview

Filter the overview, then clear the search and hold `Space` to enlarge a preview.

https://github.com/user-attachments/assets/627da42d-1a03-423f-9ac1-ff43775065bd

#### App Exposé and window closure

View one app’s windows and request a normal close.

https://github.com/user-attachments/assets/7a3c89df-ee03-4988-be66-ea27a6db4b4a

</details>

<details>
<summary>Follow changes and move windows</summary>

#### Live window updates

Watch previews come and go as windows open and close.

https://github.com/user-attachments/assets/d25b3af0-6519-422d-b234-bcc726be80e6

#### Move a window between displays

Drag a preview to the other display to move the window.

https://github.com/user-attachments/assets/1295d4da-b01c-4ee6-80bc-692c0d8a4f05

</details>

<details>
<summary>Switch during a file drag or restore a window</summary>

#### File drag switching (experimental)

The clip uses a configured `Win+F12` overview shortcut to switch windows while holding a file.

https://github.com/user-attachments/assets/61afaa3a-7b5c-4150-ba7d-8c8e79cfa01c

#### Restore a minimized window

Select a window from the minimized shelf to restore it.

https://github.com/user-attachments/assets/4e6aa265-d1ed-409e-86bf-59e7bbbac960

</details>

## Working with windows

- **Search:** Type a title or app name after the overview settles. Some apps only expose a title. Matches keep their positions. Clear the search to use the held preview.
- **Live layout:** Eligible windows appear and disappear without taking focus. Updates respect the current filters and wait for drags or transitions to finish. Previews keep their positions when they fit; a lone maximized preview recenters. Layout positions stay in memory without saving window titles or screenshots.
- **App Exposé:** Point at an app and open App Exposé to see its windows. Its bottom shelf lists minimized windows by title and icon, without live previews. Select one to restore it.
- **Move or close:** With **All displays** enabled, drag a preview to another display and release, or press `Escape` to cancel. To close a window, middle-click its preview, use its **X**, or choose **Close window** from its menu.

Closing sends a normal request once per window per overview session. The app decides whether to close; Amon View does not dismiss save prompts or force quit. A recognized owned prompt can take you out of the overview. If an app keeps its prompt inside the window, press `Escape` to check the last window you asked to close.

## Keyboard controls

| Key | Action |
| --- | --- |
| Overview shortcut (default `Win+W`) | Open the overview; press again to switch to the selection |
| App Exposé shortcut (default `Win+Shift+W`) | Show windows from the application under the pointer; press again to switch to the selection |
| Arrow keys | Select a matching window in that direction |
| `Tab` / `Shift+Tab` | Select the next / previous matching window in visual order |
| `Enter` | Switch to the selected window |
| Hold `Space` | Enlarge the selected live preview when the search is empty |
| `Shift+F10` / Menu key | Open the selected window's menu, including **Close window** |
| `Alt+S` | Show or restore the desktop from the overview |
| `Escape` | Clear the search, or cancel without switching if the search is empty |

Set shortcuts in **Settings → Shortcuts**. Both support `F1` through `F24` with `Win`, `Ctrl`, or `Alt`. App Exposé adds `Shift` to the overview shortcut unless you assign it separately. Give it its own shortcut if Overview uses `Alt+Tab` or already includes `Shift`.

**Use Alt+Tab** replaces the Windows switcher while Amon View runs. Press left `Alt+Tab` to open Overview, then press it again to switch. Releasing Alt leaves Overview open. This does not assign `Alt+Shift+Tab` to App Exposé. `Win+W` opens Amon View instead of Widgets; Windows reserves shortcuts such as `Win+L` and `Ctrl+Alt+Delete`.

### Switch windows during a file drag (experimental)

While holding a left-button file drag in Explorer, press your configured overview shortcut. Once previews settle, hover a non-minimized window on the current virtual desktop and press the shortcut again without releasing. Drop the file in the destination app, not on the preview. Use **All displays** for a target on another display.

Press `Escape` to cancel. If you release too soon, press the shortcut again to exit without switching. This workflow excludes App Exposé and swapped mouse buttons. Windows must deliver the drag and shortcut events and allow the target to take focus; the destination app decides whether to accept the file.

## Make it yours

Click the **Amon View** icon in the Windows notification area or open **Amon View** from Start to open Settings. If you minimized Settings, either action restores the same window, as does clicking its taskbar button. Right-click the notification icon and select **Open overview**, or use your configured shortcut, to open Overview.

Windows sign-in and the installer restart keep Amon View in the background. If an old pin launches it in the background, unpin it and pin the updated Start shortcut. For a portable copy, launch `MissionView.exe --settings` to open Settings.

In Settings you can customize startup, shortcuts, hot corners, thumbnail size, dimming, the selection border, and display scope. Press `Enter` to apply a new hot-corner delay. **Show minimized windows in Overview** is on by default and independent of the App Exposé shelf.

Check for updates in Settings or from the tray. Installed copies can opt in to **Install updates automatically** under **Settings → Updates** to download updates in the background. Amon View checks download integrity but does not check the publisher signature. Select **Restart to update** and confirm before Setup starts.

## Contribute

Read the [contribution guide](CONTRIBUTING.md) to submit changes from a fork or [report a security issue](CONTRIBUTING.md#reporting-security-issues).

## License

[MIT](LICENSE). Based on [miguelo96/WindowScatter](https://github.com/miguelo96/WindowScatter), via [RuoChen5251/WindowScatter](https://github.com/RuoChen5251/WindowScatter). Original copyright notices remain in LICENSE.
