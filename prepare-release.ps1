# --------------------------------------------------
# Prepare release binaries for GitHub
# - Collects Framework-Dependent and Self-Contained builds
# - Renames executables to user-friendly names
# Run this script from the solution root
# --------------------------------------------------

$ErrorActionPreference = "Stop"

# Project name
$projectName = "SpotifyUpdateBlocker"

# Base publish path (relative)
$publishBase = ".\SpotifyUpdateBlocker\bin\Release\net10.0\publish\win-x64"

# Source paths
$fdSource = Join-Path $publishBase "FD\$projectName.exe"
$scSource = Join-Path $publishBase "SC\$projectName.exe"

# Output directory for GitHub
$releaseDir = ".\ReleaseBins"

# Output file names (user-friendly)
$fdTargetName = "$projectName-RequiresDotNet.exe"
$scTargetName = "$projectName-Portable.exe"

# Clean output directory
if (Test-Path $releaseDir) {
    Remove-Item $releaseDir -Recurse -Force
}
New-Item -ItemType Directory -Path $releaseDir | Out-Null

Write-Host "Preparing GitHub release binaries..." -ForegroundColor Cyan

# Copy Framework-Dependent build
if (-not (Test-Path $fdSource)) {
    Write-Host "ERROR: Framework-Dependent build not found." -ForegroundColor Red
    exit 1
}
Copy-Item $fdSource (Join-Path $releaseDir $fdTargetName)

Write-Host "Added: $fdTargetName"

# Copy Self-Contained build
if (-not (Test-Path $scSource)) {
    Write-Host "ERROR: Self-Contained build not found." -ForegroundColor Red
    exit 1
}
Copy-Item $scSource (Join-Path $releaseDir $scTargetName)

Write-Host "Added: $scTargetName"

Write-Host ""
Write-Host "ReleaseBins folder is ready for GitHub upload." -ForegroundColor Green
