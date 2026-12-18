# Presentation Timer

Silent countdown overlay on top of PowerPoint slide shows, controlled from a second computer through a shared folder. UI is Persian (RTL).

## Stack

- C# 5 on .NET Framework 4.x WinForms, compiled by Windows' built-in `csc.exe` (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`). No `.sln`/`.csproj` and no .NET SDK: do not add them.
- One exe, three modes: `SlideTimer.exe [timer [minutes] | control | test]`; no argument shows a chooser. `timer 0.1` gives a 6-second run for testing.

## Commands

- Build: `powershell -NoProfile -ExecutionPolicy Bypass -File source\build.ps1` (writes `SlideTimer.exe` to the repo root; it is gitignored).
- Self-test: `(Start-Process .\SlideTimer.exe -ArgumentList test -Wait -PassThru).ExitCode` must be `0`. It covers only time formatting and state logic in `Program.SelfTest`.
- A new `.cs` file or embedded resource must be added to the `csc` line in `build.ps1`.
- `build.ps1` sets the PE flag `IMAGE_FILE_NET_RUN_FROM_SWAP` so the control window survives network loss when run from the share. Keep it.

## Remote protocol (both sides must change together; old and new versions do not mix)

- Folder `remote\` next to the exe. The control window writes `<ticks>-<guid>.tmp`, then renames it to `.req`. One command per file: minutes `1`–`180`, `start`, `pause`, `reset`, `corner0`–`corner3`, `show`, `hide`, `quit`. The timer deletes each file after reading it and ignores files left from an earlier run.
- The timer writes `status.txt` as `beat|state|time|level|minutes|corner|visible` (level 0 normal, 1 last minute, 2 overtime), at least once a second. The control window treats 3 s without a new beat as disconnected.
- The control window does all file I/O on a background thread (SMB calls can hang) and drops commands older than 3 s.

## Conventions

- UI wording: «سیستم ارائه‌دهنده» (presentation computer), «سیستم کنترل‌کننده» (control computer). The minutes box must accept Persian digits.
- No sound, ever. Length and Reset are locked while the timer runs: intentional.
- Do not use Ctrl+Alt+Space as a hotkey: the Claude desktop app owns it on the developer machine.
- The dedication lives only in README, not in the app.

## Gotchas

- Before any test that launches the app, check that no `SlideTimer` or `POWERPNT` process is running. It is the user's real instance (single-instance mutex, global hotkeys); an earlier test closed it by mistake.
- PowerPoint COM automation fails on the developer machine (`TYPE_E_CANTLOADLIBRARY`). Start a show with `POWERPNT.EXE /S file.pptx` instead.
- `\\localhost\D$\PresentationTimer` stands in for the network share when testing the control window.
- `Icon.ToBitmap` breaks on the PNG-compressed entries in `timer.ico`; use the embedded `timer.png`.
- `PrintWindow` captures RTL dialogs mirrored; check them with a screen capture.
- A 30–60 s delay on first start on offline machines is Windows Defender/SmartScreen waiting for a cloud lookup, not the app.

## Privacy and releases

- The author's email must not appear in the app, the repo or the exe metadata. Commits use the GitHub noreply address set in this clone's git config.
- Release: bump `AssemblyVersion` in `Program.cs`, push tag `vX.Y.Z`. The workflow builds and attaches the exe to a draft release; the user writes the notes and publishes it.
- A SignPath Foundation application was submitted on 2026-12-18. If approved, signing goes into `.github/workflows/build.yml`, and README needs a "Code signing policy" section with SignPath's exact attribution line.

## Definition of done

- Build succeeds and the self-test returns 0.
- Every changed button or hotkey was exercised with a real timer and the control window run from the UNC path.
- User-visible changes are reflected in both the Persian and English parts of README.
