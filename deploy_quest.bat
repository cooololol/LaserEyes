@echo off
REM Deploy LaserEyes mod to Quest standalone via ADB
REM Requires: ADB installed, Quest connected, developer mode enabled

echo Deploying LaserEyes to Quest...

adb shell "mkdir -p /sdcard/Android/data/com.StressLevelZero.BONELAB/files/Mods/" 2>nul

adb push LaserEyes.dll /sdcard/Android/data/com.StressLevelZero.BONELAB/files/Mods/LaserEyes.dll

if %ERRORLEVEL% equ 0 (
    echo Success! LaserEyes deployed to Quest.
    echo Launch BONELAB and check BoneMenu (F5).
) else (
    echo Failed. Make sure your Quest is connected and ADB is installed.
    echo Enable Developer Mode and accept the USB debugging prompt on your headset.
)

pause
