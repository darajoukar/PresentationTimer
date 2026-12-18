# Presentation Timer

Silent countdown overlay on top of PowerPoint slide shows, controlled from a second computer through a shared folder. UI is Persian (RTL) and English.

## Stack

- C# 5 on .NET Framework 4.x WinForms, compiled by Windows' built-in `csc.exe` (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`). No `.sln`/`.csproj` and no .NET SDK: do not add them.
- One exe, three modes: `SlideTimer.exe [timer [minutes] | control | test]`; no argument shows a chooser. `timer 0.1` gives a 6-second run for testing.

## Commands

- Build: `powershell -NoProfile -ExecutionPolicy Bypass -File source\build.ps1` (writes `SlideTimer.exe` to the repo root; it is gitignored).
- Self-test: `(Start-Process .\SlideTimer.exe -ArgumentList test -Wait -PassThru).ExitCode` must be `0`. It covers time formats, warning stages, box placement, pulse, settings parsing and fallbacks, hotkey parsing, dimming, the progress bar's geometry, the pre-event check rows, HTTP request parsing, the access key and QR codes (`Program.SelfTest`); not the UI.
- `settings.ini` next to the exe holds the language and every advanced setting (`Settings.cs`; keys and defaults in `DefaultValues`, which reproduce version 1). Bad or missing values fall back to defaults. The control window's settings dialog writes it (temp file + `File.Replace`) only on Apply; the timer polls its timestamp once a second and reloads, including hotkeys. Drawing is shared by the timer and the dialog preview in `TimerView.cs`. The progress bar is a second window (`TimerBar.cs`) that `SlideTimer.RefreshTimer` places just under the box; in bar-only mode the box stays `Visible` with opacity 0, because `Visible` is the show/hide state.
- All user-visible text is in `source/Strings.cs` with Persian and English. Language: `language=fa|en` in `settings.ini` next to the exe, else Persian if Windows UI is Persian or a Persian keyboard is installed (the developer machine is en-US UI with a Persian keyboard). Switching saves the file and calls `Application.Restart`.
- A new `.cs` file or embedded resource must be added to the `csc` line in `build.ps1`.
- `build.ps1` sets the PE flag `IMAGE_FILE_NET_RUN_FROM_SWAP` so the control window survives network loss when run from the share. Keep it.

## Remote protocol (both sides must change together; old and new versions do not mix)

- Folder `remote\` next to the exe. The control window writes `<ticks>-<guid>.tmp`, then renames it to `.req`. One command per file: minutes `1`–`180` (count down), `up` (stopwatch), `start`, `pause`, `reset`, `plus`, `minus` (one minute, during a talk only), `corner0`–`corner3`, `show`, `hide`, `quit`, `demo` (every look for 2 s; refused while running), `firewall`, `ping<number>`. Any command except `ping` ends a running demo. The timer deletes each file after reading it and ignores files left from an earlier run.
- The timer writes `status.txt` as `beat|state|time|level|minutes|corner|visible|protocol|mode|added|can|version|screens|slideshow|power|ping` (state `ready`, `running`, `paused` or `demo`; level 0 normal, 1–3 warning stage, 4 overtime; minutes is the chosen length, added the minutes added or taken; can holds `+` and `-` when allowed; ping echoes the last `ping` number, which is how the pre-event check times the round trip: `File.Exists` over SMB is cached), at least once a second. Protocol is `3` since 2.2: bump `ProtocolVersion` on any change, and `SlideControl.StatusFields` with the field count. 1.x timers send 7 fields, 2.0–2.1 send 9: the control window shows "different version". An older control window shows disconnected. The control window treats 3 s without a new beat as disconnected.
- The control window does all file I/O on a background thread (SMB calls can hang) and drops commands older than 3 s.

## Browser control

- Off by default (`web`, `web_port`, `web_key` in `settings.ini`). The server runs inside the timer: `WebServer.cs` (HTTP on `TcpListener`, because `HttpListener` needs admin rights), `WebControl.cs` (routes), `web.html` (the page, an embedded resource), `QrCode.cs` (own encoder). Every request needs `?k=<web_key>`.
- Requests run on pool threads: timer commands go through a queue to the UI thread, and settings go through `settings.ini`. An exception escaping a pool thread would close the timer during a talk; keep `WebServer.Answer` catching everything.
- The timer reports to the settings dialog in `remote\web.txt`: `off`, `on|port|key|address=adapter name,...|firewall` (`allowed`, `blocked`, `asking`, `unknown`) or `error|port|message`.
- The page cannot change `language` or `web*`. Settings fields live in `SettingsSchema.cs`, shared by the dialog and the page: add a setting there and in `Settings.DefaultValues`.
- An empty hotkey means the default, so a removed one is stored as `none`.
- `Firewall.cs` reads Windows Firewall rules from the registry (no admin) and adds an allow rule through an elevated `netsh`. The dialog sends the `firewall` command; the timer shows a message and the UAC prompt on the presentation computer. The web page cannot send it.
- The firewall is off on the developer machine, so it always reports `allowed` there. To test the warning, build a copy with `Firewall.Allows` and `Allow` stubbed and another mutex name; do not trigger the real UAC prompt in tests.

## Conventions

- UI wording: «سیستم ارائه‌دهنده» (presentation computer), «سیستم کنترل‌کننده» (control computer). The minutes box must accept Persian digits.
- No sound, ever. Length and Reset are locked while the timer runs: intentional.
- Do not use Ctrl+Alt+Space as a hotkey: the Claude desktop app owns it on the developer machine.
- The dedication lives only in README, not in the app.

## Gotchas

- Before any test that launches the app, check that no `SlideTimer` or `POWERPNT` process is running. It is the user's real instance (single-instance mutex, global hotkeys); an earlier test closed it by mistake.
- PowerPoint COM automation fails on the developer machine (`TYPE_E_CANTLOADLIBRARY`). Start a show with `POWERPNT.EXE /S file.pptx` instead.
- `\\localhost\D$\PresentationTimer` stands in for the network share when testing the control window.
- Never set a layered window's `Opacity` to exactly 1: WinForms then stops passing it on and the window is invisible (a bug in 2.0–2.2 at 100% opacity). Use `SlideTimer.SetOpacity`.
- `Icon.ToBitmap` breaks on the PNG-compressed entries in `timer.ico`; use the embedded `timer.png`.
- The logo's sources are `source/timer.svg` and `source/timer-small.svg` (32 px and less: thicker ring, plainer slide). `timer.ico` (16-256) and `timer.png` (128) are rendered from them by hand, not by the build; `docs/header*.png` and `docs/social-preview.png` show the logo too.
- `PrintWindow` captures RTL dialogs mirrored; check them with a screen capture.
- UI tests: click buttons with `BM_CLICK` posted to the control's handle (UI Automation gives it). Menu-strip items are invisible to UI Automation; press them through MSAA (`AccessibleObjectFromWindow` on the menu strip, `accDoDefaultAction`), from a separate process for items that open a modal dialog. The About dialog is a child of the main window in the UIA tree. Do not use real mouse clicks: the window may not come to the front and the click lands in another app.
- More UI test notes: switch WinForms tabs with `TCM_SETCURFOCUS` (0x1330) sent to the `SysTabControl32` handle (tab items are not in UI Automation); press NumericUpDown arrows with mouse messages sent to the arrow control's handle; send `WM_CHAR` with `SendMessageW` (the ANSI version mangles Persian digits). A timer's look can be tested by writing `settings.ini` directly: the timer reloads it within a second.
- Test browser control from a copy of the exe in another folder with its own `settings.ini`, so the user's settings stay untouched. `127.0.0.1` works without the firewall permission. OpenCV's `QRCodeDetector` (installed) decodes QR codes from screenshots.
- Keep test windows off screen (`SetWindowPos` to a negative x) unless taking a screenshot: the user may be at the machine and close a dialog that pops up.
- PowerShell 5.1 reads a `.ps1` without BOM as ANSI, which breaks Persian strings in test scripts.
- A 30–60 s delay on first start on offline machines is Windows Defender/SmartScreen waiting for a cloud lookup, not the app.

## Privacy and releases

- The author's email must not appear in the app, the repo or the exe metadata. Commits use the GitHub noreply address set in this clone's git config.
- Release: bump `AssemblyVersion` in `Program.cs`, push tag `vX.Y.Z`. The workflow builds and attaches the exe to a draft release; the user writes the notes and publishes it. Update the "Latest release" section at the end of both README parts.
- A SignPath Foundation application was submitted on 2026-12-18. If approved, signing goes into `.github/workflows/build.yml`, and README needs a "Code signing policy" section with SignPath's exact attribution line.

## Definition of done

- Build succeeds and the self-test returns 0.
- Every changed button or hotkey was exercised with a real timer and the control window run from the UNC path.
- User-visible changes are reflected in both the Persian and English parts of README.
