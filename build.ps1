# Build script for LaserEyes BONELAB mod (PC & Quest standalone)
# Set your BONELAB directory path below or as env var BONELAB_DIR

$BONELAB_DIR = $env:BONELAB_DIR
if (-not $BONELAB_DIR) {
    $BONELAB_DIR = "C:\Program Files (x86)\Steam\steamapps\common\BONELAB"
    Write-Warning "BONELAB_DIR not set, using default: $BONELAB_DIR"
}

Write-Host "Building LaserEyes..." -ForegroundColor Cyan
dotnet build -p:BONELAB_DIR="$BONELAB_DIR" -c Release

if ($?) {
    Write-Host "Build successful!" -ForegroundColor Green
    Write-Host "PC:    $BONELAB_DIR\Mods\LaserEyes.dll" -ForegroundColor Green
    Write-Host "Quest: Run .\deploy_quest.bat after connecting headset" -ForegroundColor Cyan
} else {
    Write-Host "Build failed!" -ForegroundColor Red
}
