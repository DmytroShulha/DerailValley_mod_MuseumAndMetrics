Write-Host "1. Building project in Release configuration..."
dotnet build -c Release
if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed!"
    exit $LASTEXITCODE
}

Write-Host "2. Creating distribution directories..."
$distDir = Join-Path $PSScriptRoot "dist"
$stageDir = Join-Path $distDir "UnrestoredMuseumLocoTracker"

if (Test-Path $distDir) {
    Remove-Item -Recurse -Force $distDir
}
New-Item -ItemType Directory -Path $stageDir | Out-Null

Write-Host "3. Staging release assets..."
$dllPath = "D:\steam\steamapps\common\Derail Valley\Mods\UnrestoredMuseumLocoTracker\DerailValleyMuseumMap.dll"
$infoPath = Join-Path $PSScriptRoot "info.json"

if (-not (Test-Path $dllPath)) {
    Write-Error "DLL not found at $dllPath!"
    exit 1
}

Copy-Item $dllPath $stageDir
Copy-Item $infoPath $stageDir

Write-Host "4. Packaging mod zip..."
$zipPath = Join-Path $distDir "UnrestoredMuseumLocoTracker-v1.0.0.zip"
Compress-Archive -Path $stageDir -DestinationPath $zipPath -Force

Write-Host "5. Cleaning up temporary files..."
Remove-Item -Recurse -Force $stageDir

Write-Host "========================================="
Write-Host "Packaging complete! Mod zip created at:"
Write-Host $zipPath
Write-Host "========================================="
