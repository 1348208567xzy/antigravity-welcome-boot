$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$desktop = [Environment]::GetFolderPath('Desktop')

$backups = @(
  @{ Bak = 'Antigravity_CN_original.lnk.bak'; Lnk = 'Antigravity 中文.lnk' },
  @{ Bak = 'Antigravity_original.lnk.bak'; Lnk = 'Antigravity.lnk' }
)

$restored = $false
foreach ($item in $backups) {
  $bakPath = Join-Path $scriptDir $item.Bak
  $lnkPath = Join-Path $desktop $item.Lnk
  if (Test-Path -LiteralPath $bakPath) {
    Copy-Item -LiteralPath $bakPath -Destination $lnkPath -Force
    Write-Output "Restored: $lnkPath"
    $restored = $true
  }
}

if (-not $restored) {
  Write-Output 'No backup .lnk.bak file found.'
}
