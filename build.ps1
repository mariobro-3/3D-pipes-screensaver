param(
  [switch]$SelfContained = $false,
  [string]$Runtime = 'win-x64'
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Ensure-Dotnet {
  if (Get-Command dotnet -ErrorAction SilentlyContinue) { return }
  Write-Host 'dotnet SDK not found. Attempting to install .NET SDK (winget)...'
  if (Get-Command winget -ErrorAction SilentlyContinue) {
    winget install --id Microsoft.DotNet.SDK.8 --silent --accept-source-agreements --accept-package-agreements | Out-Null
  } else {
    $url = 'https://download.visualstudio.microsoft.com/download/pr/2a5a6f41-fake-8-quiet-installer-dotnet-8.exe'
    $tmp = Join-Path $env:TEMP 'dotnet-sdk-installer.exe'
    try { Invoke-WebRequest -Uri $url -OutFile $tmp -UseBasicParsing } catch { }
    if (Test-Path $tmp) { & $tmp /quiet /norestart | Out-Null }
  }
  if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK is required. Please install .NET 6/7/8 SDK and re-run.'
  }
}

function Build-Saver {
  Push-Location $PSScriptRoot
  try {
    Ensure-Dotnet
    $props = '/p:PublishSingleFile=true'
    if ($SelfContained) { $props += ' /p:SelfContained=true' } else { $props += ' /p:SelfContained=false' }
    dotnet publish Screensaver.csproj -c Release -r $Runtime $props | Write-Host

    $pub = Resolve-Path "bin/Release/net8.0-windows/$Runtime/publish"
    $root = Join-Path $PSScriptRoot '..'
    $html = Join-Path $root '3pipesjs.html'
    if (Test-Path $html) { Copy-Item $html $pub -Force } else { Write-Warning "3pipesjs.html not found at $html" }

    $exe = Join-Path $pub 'Screensaver.exe'
    $scr = Join-Path $pub '3DPipes.scr'
    if (Test-Path $exe) {
      if (Test-Path $scr) { Remove-Item $scr -Force }
      Rename-Item -Path $exe -NewName '3DPipes.scr'
    }
    Write-Host "`nScreensaver built successfully!" -ForegroundColor Green
    Write-Host "Location: $scr" -ForegroundColor Cyan
    Start-Process explorer.exe $pub
  }
  finally { Pop-Location }
}

Build-Saver


