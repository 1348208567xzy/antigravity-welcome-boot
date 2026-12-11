param(
  [string]$WelcomeText = '',
  [string]$ShortcutName = ''
)

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$configPath = Join-Path $scriptDir 'config.ini'
$exePath = Join-Path $scriptDir 'AntigravityBoot.exe'

# 1. Customize welcome text
if (-not $WelcomeText) {
  $WelcomeText = Read-Host 'Enter your custom welcome text (press Enter for "welcome Antigravity")'
  if ([string]::IsNullOrWhiteSpace($WelcomeText)) {
    $WelcomeText = 'welcome Antigravity'
  }
}

if (Test-Path -LiteralPath $configPath) {
  $lines = Get-Content -LiteralPath $configPath -Encoding UTF8
  $updated = $false
  $newLines = foreach ($line in $lines) {
    if ($line -match '^\s*text\s*=') {
      $updated = $true
      "text=$WelcomeText"
    } else {
      $line
    }
  }
  if (-not $updated) { $newLines += "text=$WelcomeText" }
  [System.IO.File]::WriteAllLines($configPath, $newLines, (New-Object System.Text.UTF8Encoding($false)))
}

# 2. Build native WPF AntigravityBoot.exe via built-in .NET Framework 4.x csc.exe
$csc = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\WPF'
$sys = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319'
$csPath = Join-Path $scriptDir 'AntigravityBoot.cs'

& $csc /nologo /optimize+ /platform:anycpu /target:winexe /out:$exePath `
  /r:"$wpf\PresentationFramework.dll" `
  /r:"$wpf\PresentationCore.dll" `
  /r:"$wpf\WindowsBase.dll" `
  /r:"$sys\System.Xaml.dll" `
  $csPath

if ($LASTEXITCODE -ne 0) {
  throw "Failed to compile AntigravityBoot.exe"
}

# 3. Bind to existing Desktop Antigravity shortcut (with backup)
$desktop = [Environment]::GetFolderPath('Desktop')
$targetShortcut = $null
if ($ShortcutName) {
  $candidate = Join-Path $desktop $ShortcutName
  if (Test-Path -LiteralPath $candidate) { $targetShortcut = $candidate }
} else {
  $targetShortcut = Get-ChildItem -LiteralPath $desktop -Filter 'Antigravity*.lnk' -ErrorAction SilentlyContinue |
    Select-Object -First 1 -ExpandProperty FullName
}

if (-not $targetShortcut) {
  $targetShortcut = Join-Path $desktop 'Antigravity.lnk'
}

$bakPath = Join-Path $scriptDir 'Antigravity_original.lnk.bak'
if ((Test-Path -LiteralPath $targetShortcut) -and (-not (Test-Path -LiteralPath $bakPath))) {
  Copy-Item -LiteralPath $targetShortcut -Destination $bakPath -Force
}

$antigravityExe = Join-Path $env:LOCALAPPDATA 'Programs\Antigravity\Antigravity.exe'
$wsh = New-Object -ComObject WScript.Shell
$sc = $wsh.CreateShortcut($targetShortcut)
$sc.TargetPath = $exePath
$sc.Arguments = ''
$sc.WorkingDirectory = $scriptDir
if (Test-Path -LiteralPath $antigravityExe) {
  $sc.IconLocation = "$antigravityExe,0"
}
$sc.Save()

Write-Output "Configured text: $WelcomeText"
Write-Output "Bound shortcut: $targetShortcut -> $exePath"
Write-Output "Backup saved (if existing): $bakPath"
