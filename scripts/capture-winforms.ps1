$ErrorActionPreference = "Stop"
$project = Join-Path $PWD "Kremetart Ridge WinForm Project"
$exe = Join-Path $project "bin\Release\Kremetart Ridge WinForm Project.exe"
if (-not (Test-Path $exe)) { throw "Expected built WinForms executable not found: $exe" }

New-Item -ItemType Directory -Force -Path "assets/screenshots" | Out-Null
$env:LOCALAPPDATA = Join-Path $env:RUNNER_TEMP "wildlife-evidence-localappdata"
New-Item -ItemType Directory -Force -Path $env:LOCALAPPDATA | Out-Null

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class NativeWindow {
  [StructLayout(LayoutKind.Sequential)]
  public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
}
"@

$process = Start-Process -FilePath $exe -PassThru
try {
  $deadline = (Get-Date).AddSeconds(25)
  do {
    Start-Sleep -Milliseconds 500
    $process.Refresh()
    if ($process.HasExited) { throw "WinForms process exited before a window was available (exit code $($process.ExitCode))." }
    if ($process.MainWindowHandle -ne [IntPtr]::Zero) { break }
  } while ((Get-Date) -lt $deadline)
  if ($process.MainWindowHandle -eq [IntPtr]::Zero) { throw "WinForms main window did not appear." }

  Start-Sleep -Seconds 3
  $rect = New-Object NativeWindow+RECT
  [void][NativeWindow]::GetWindowRect($process.MainWindowHandle, [ref]$rect)
  $width = $rect.Right - $rect.Left
  $height = $rect.Bottom - $rect.Top
  if ($width -lt 300 -or $height -lt 200) { throw "Unexpected WinForms window bounds: ${width}x${height}" }

  $bitmap = New-Object System.Drawing.Bitmap($width, $height)
  $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
  $graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, $bitmap.Size)
  $bitmap.Save((Join-Path $PWD "assets/screenshots/wildlife-records-desktop.png"), [System.Drawing.Imaging.ImageFormat]::Png)
  $graphics.Dispose()
  $bitmap.Dispose()
  Write-Host "Captured the actual running Wildlife Records Windows Forms window."
}
finally {
  if ($process -and -not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
