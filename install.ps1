param(
  [string]$SourceFolder
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if (-not $SourceFolder) {
  $SourceFolder = Resolve-Path (Join-Path $PSScriptRoot 'bin/Release/net6.0-windows/win-x64/publish')
}

$scr = Join-Path $SourceFolder 'WebPipeSaver.scr'
if (-not (Test-Path $scr)) { throw "Screensaver not found: $scr" }

$dest = Join-Path $env:WINDIR 'System32'
if (-not ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] 'Administrator')) {
  Write-Host 'This script must run as Administrator to install into System32.' -ForegroundColor Yellow
  Write-Host "Open an elevated PowerShell and run: `n`n  & '$(Resolve-Path $PSCommandPath)' -SourceFolder '$SourceFolder'" -ForegroundColor Yellow
  exit 1
}

Copy-Item $scr $dest -Force
Write-Host "Installed to: $dest\WebPipeSaver.scr"


