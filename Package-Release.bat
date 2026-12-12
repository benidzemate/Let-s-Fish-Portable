@echo off
setlocal
title Let's Fish Portable v1.0 - Package
cd /d "%~dp0"
set "RELEASE=Release\LetsFishPortable"
set "ZIP=Release\LetsFishPortable-v1.0-win-x64.zip"

if not exist "%RELEASE%\LetsFish.exe" (
  echo ERROR: Release folder or LetsFish.exe is missing.
  echo Run Build-Windows.bat first.
  pause
  exit /b 1
)

call Verify-Release.bat
if errorlevel 1 (
  echo ERROR: Verification failed. Package not created.
  pause
  exit /b 1
)

where powershell >nul 2>nul
if errorlevel 1 (
  echo ERROR: PowerShell is required for ZIP packaging.
  echo You can distribute the complete folder instead:
  echo %RELEASE%
  pause
  exit /b 1
)

if exist "%ZIP%" del /q "%ZIP%"
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "Compress-Archive -Path '%RELEASE%\*' -DestinationPath '%ZIP%' -Force"
if errorlevel 1 goto failed
if not exist "%ZIP%" goto failed

echo.
echo PACKAGE CREATED:
echo %ZIP%
echo Keep a separate backup of UserData before replacing an existing install.
pause
exit /b 0

:failed
echo ERROR: ZIP packaging failed.
pause
exit /b 1
