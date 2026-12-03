#Requires -Version 5.1
<#
.SYNOPSIS
    Builds "Playnite Personal" (Desktop-only) into a portable folder, optionally zipped.

.DESCRIPTION
    Builds Playnite.DesktopApp + Playnite.SDK. Playnite.FullscreenApp, Playnite.BrowserProcess
    (CefSharp's stock CefSharp.BrowserSubprocess.exe is used instead), the installer and the Toolbox are not built. The result is a portable build (no unins000.exe),
    so all user data is stored inside the output folder and never touches an official installation.

.PARAMETER Configuration
    Release (default) or Debug.

.PARAMETER OutputDir
    Target folder for the portable build. Default: build\PlaynitePersonal

.PARAMETER MSBuildPath
    Path to MSBuild.exe. Found automatically via vswhere when omitted.

.PARAMETER IconPath
    Optional .ico file. Replaces applogo.ico / applogo_black.ico / applogo_white.ico in the default
    Desktop theme before building (exe icon, window icon and all tray icon variants).

.PARAMETER LogoPngPath
    Optional .png file. Replaces applogo.png (logo in the main menu button, sidebar and About window).

.PARAMETER OfficialPlaynitePath
    Optional path to an official Playnite program folder (installed or portable, same version).
    Its "Extensions" folder (built-in library integrations: Steam, Epic, GOG...) and Common.config
    (production service URLs, enables add-on browser) are copied into the output. Nothing in that
    folder is modified.

.PARAMETER Package
    Also create build\PlaynitePersonal.zip from the output folder.

.PARAMETER AllowWarnings
    Don't fail Release builds on compiler warnings (Directory.Build.props enables TreatWarningsAsErrors for Release).

.EXAMPLE
    .\build-personal.ps1
.EXAMPLE
    .\build-personal.ps1 -IconPath D:\branding\myapp.ico -OfficialPlaynitePath "$env:LOCALAPPDATA\Playnite" -Package
#>
param(
    [ValidateSet("Release", "Debug")]
    [string]$Configuration = "Release",
    [string]$OutputDir = (Join-Path $PSScriptRoot "PlaynitePersonal"),
    [string]$MSBuildPath,
    [string]$IconPath,
    [string]$LogoPngPath,
    [string]$OfficialPlaynitePath,
    [switch]$Package,
    [switch]$AllowWarnings
)

$ErrorActionPreference = "Stop"
$sourceDir = (Resolve-Path (Join-Path $PSScriptRoot "..\source")).Path
$themeImagesDir = Join-Path $sourceDir "Playnite.DesktopApp\Themes\Desktop\Default\Images"
$OutputDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir).TrimEnd('\')

function Write-Step([string]$Message)
{
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Find-MSBuild
{
    if ($MSBuildPath)
    {
        if (!(Test-Path $MSBuildPath)) { throw "MSBuild not found at '$MSBuildPath'." }
        return $MSBuildPath
    }

    $vswhere = Join-Path ${env:ProgramFiles(x86)} "Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere)
    {
        $found = & $vswhere -latest -prerelease -products * -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" |
            Select-Object -First 1
        if ($found) { return $found }
    }

    throw "MSBuild.exe not found. Install Visual Studio 2022 (17.8+) or 2026 with the '.NET desktop development' workload and the .NET Framework 4.6.2 targeting pack, or pass -MSBuildPath."
}

function Invoke-MSBuild([string[]]$Arguments)
{
    & $script:msbuild @Arguments
    if ($LASTEXITCODE -ne 0) { throw "MSBuild failed (exit code $LASTEXITCODE)." }
}

$script:msbuild = Find-MSBuild
Write-Step "Using MSBuild: $msbuild"

# -------------------------------------------
#   Branding (optional)
# -------------------------------------------
if ($IconPath)
{
    if ([IO.Path]::GetExtension($IconPath) -ne ".ico") { throw "-IconPath must point to an .ico file." }
    Write-Step "Applying icon $IconPath"
    foreach ($name in "applogo.ico", "applogo_black.ico", "applogo_white.ico")
    {
        Copy-Item -LiteralPath $IconPath -Destination (Join-Path $themeImagesDir $name) -Force
    }
}

if ($LogoPngPath)
{
    if ([IO.Path]::GetExtension($LogoPngPath) -ne ".png") { throw "-LogoPngPath must point to a .png file." }
    Write-Step "Applying logo $LogoPngPath"
    Copy-Item -LiteralPath $LogoPngPath -Destination (Join-Path $themeImagesDir "applogo.png") -Force
}

# -------------------------------------------
#   Restore + build
# -------------------------------------------
if (Test-Path $OutputDir)
{
    Write-Step "Cleaning $OutputDir"
    Remove-Item (Join-Path $OutputDir "*") -Recurse -Force
}
else
{
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
}

Write-Step "Restoring NuGet packages"
foreach ($proj in @("Playnite.DesktopApp\Playnite.DesktopApp.csproj"))
{
    # NuGetAudit=false: upstream pins old AngleSharp/LiteDB/Newtonsoft.Json versions with known advisories;
    # in Release (TreatWarningsAsErrors) those audit warnings would fail the restore.
    Invoke-MSBuild @((Join-Path $sourceDir $proj), "-t:Restore", "-p:Platform=x86", "-p:Configuration=$Configuration", "-p:NuGetAudit=false", "-nologo", "-v:m")
}

Write-Step "Building ($Configuration, x86)"
$buildArgs = @(
    (Join-Path $PSScriptRoot "build-personal.xml"),
    "-t:Build",
    "-m",
    "-nologo",
    "-v:m",
    "-p:Configuration=$Configuration",
    "-p:Platform=x86",
    "-p:SolutionDir=$sourceDir",
    "-p:OutputPath=$OutputDir",
    "-p:NuGetAudit=false")
if ($AllowWarnings)
{
    $buildArgs += "-p:TreatWarningsAsErrors=false"
}

Invoke-MSBuild $buildArgs

# -------------------------------------------
#   Post-processing (same clean-up as the official build.ps1)
# -------------------------------------------
Write-Step "Post-processing output"

# Loaded from system / debug symbols not needed. CefSharp.BrowserSubprocess.exe is KEPT: it is the web view sub-process.
foreach ($file in "System.Management.Automation.dll", "Windows.winmd",
                  "CefSharp.BrowserSubprocess.pdb", "CefSharp.BrowserSubprocess.Core.pdb", "CefSharp.Core.Runtime.pdb",
                  "Playnite.BrowserProcess.exe", "Playnite.BrowserProcess.exe.config")
{
    Remove-Item (Join-Path $OutputDir $file) -Force -ErrorAction SilentlyContinue
}

# .NET compiler generates a wrong redirect for System.Runtime.InteropServices.RuntimeInformation (see build.ps1).
$appConfig = Join-Path $OutputDir "Playnite.DesktopApp.exe.config"
if (Test-Path $appConfig)
{
    $confXml = [xml](Get-Content -LiteralPath $appConfig -Raw)
    $riNode = $confXml.configuration.runtime.assemblyBinding |
        Where-Object { $_.dependentAssembly.assemblyIdentity.name -eq "System.Runtime.InteropServices.RuntimeInformation" }
    if ($riNode)
    {
        $confXml.configuration.runtime.RemoveChild($riNode) | Out-Null
        $confXml.Save($appConfig)
    }
}

if (!(Test-Path (Join-Path $OutputDir "CefSharp.BrowserSubprocess.exe")))
{
    throw "CefSharp.BrowserSubprocess.exe is missing from the output, web views would not work."
}

# Safety net: nothing from Fullscreen mode should ever end up in the output.
Get-ChildItem -LiteralPath $OutputDir -Filter "Playnite.FullscreenApp*" -ErrorAction SilentlyContinue | Remove-Item -Force
Remove-Item (Join-Path $OutputDir "Themes\Fullscreen") -Recurse -Force -ErrorAction SilentlyContinue

# -------------------------------------------
#   Optional: reuse built-in extensions + production config from an official build
# -------------------------------------------
if ($OfficialPlaynitePath)
{
    $official = (Resolve-Path $OfficialPlaynitePath).Path
    Write-Step "Copying built-in extensions and Common.config from $official (read-only)"

    $officialExt = Join-Path $official "Extensions"
    if (Test-Path $officialExt)
    {
        Copy-Item -Path $officialExt -Destination $OutputDir -Recurse -Force
    }
    else
    {
        Write-Warning "No 'Extensions' folder found in $official"
    }

    $officialConfig = Join-Path $official "Common.config"
    if (Test-Path $officialConfig)
    {
        Copy-Item -LiteralPath $officialConfig -Destination (Join-Path $OutputDir "Common.config") -Force
    }
}

# -------------------------------------------
#   Package
# -------------------------------------------
if ($Package)
{
    $zip = Join-Path $PSScriptRoot "PlaynitePersonal.zip"
    Write-Step "Creating $zip"
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($OutputDir, $zip, [IO.Compression.CompressionLevel]::Optimal, $false)
}

Write-Host ""
Write-Host "Done. Run: $(Join-Path $OutputDir 'Playnite.DesktopApp.exe')" -ForegroundColor Green
