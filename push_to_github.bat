@echo off
REM Push LaserEyes to GitHub
REM Run this when you're ready to set up the GitHub repo

echo === LaserEyes - GitHub Setup ===
echo.
echo This script will:
echo  1. Log you into GitHub (opens browser)
echo  2. Create a repo called "LaserEyes"
echo  3. Push the code
echo  4. The GitHub Action will auto-build the .dll
echo.
echo Press any key to start (Ctrl+C to cancel)...
pause >nul

REM Add gh to PATH
set "PATH=%PATH%;C:\Program Files\GitHub CLI"

REM Log in
echo.
echo Logging into GitHub...
echo A browser window will open. Follow the prompts to authenticate.
gh auth login --web -h github.com
if %ERRORLEVEL% neq 0 (
    echo Login failed or cancelled.
    pause
    exit /b 1
)

REM Create repo
echo.
echo Creating GitHub repository...
gh repo create LaserEyes --public --description "BONELAB mod - shoot lasers from your eyes! PC + Quest" --source "C:\Users\natha\OneDrive\Desktop\LaserEyes" --remote origin --push
if %ERRORLEVEL% neq 0 (
    echo Failed to create repo. It might already exist, or there was an error.
    pause
    exit /b 1
)

echo.
echo ============================================
echo  SUCCESS! Your code is on GitHub.
echo ============================================
echo.
echo Next steps:
echo  1. Go to https://github.com/YourName/LaserEyes/actions
echo  2. Wait for the build to finish (green checkmark)
echo  3. Click the workflow run, scroll to "Artifacts"
echo  4. Download LaserEyes.zip - inside is LaserEyes.dll
echo  5. Drop it in your Quest's Mods folder!
echo.
pause
