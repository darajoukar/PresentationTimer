# Builds ..\SlideTimer.exe with the C# compiler that ships with Windows.
$ErrorActionPreference = 'Stop'
$exe = Join-Path (Split-Path $PSScriptRoot) 'SlideTimer.exe'
Push-Location $PSScriptRoot
try {
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize /codepage:65001 `
        /win32icon:timer.ico /win32manifest:app.manifest /resource:timer.ico,timer.ico /resource:github.png,github.png /resource:timer.png,timer.png /resource:web.html,web.html `
        /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/out:$exe" Program.cs Strings.cs Settings.cs TimerView.cs TimerBar.cs SlideTimer.cs SlideControl.cs SettingsForm.cs SettingsSchema.cs PaddedBox.cs WebServer.cs WebControl.cs QrCode.cs Firewall.cs CheckForm.cs AboutForm.cs
    if ($LASTEXITCODE) { throw 'Build failed' }
} finally { Pop-Location }

# IMAGE_FILE_NET_RUN_FROM_SWAP: Windows loads the whole file up front when it is started from a share,
# so losing the network does not crash the control window.
$bytes = [IO.File]::ReadAllBytes($exe)
$flags = [BitConverter]::ToInt32($bytes, 0x3C) + 22
$value = [BitConverter]::ToUInt16($bytes, $flags) -bor 0x0800
[BitConverter]::GetBytes([uint16]$value).CopyTo($bytes, $flags)
[IO.File]::WriteAllBytes($exe, $bytes)
