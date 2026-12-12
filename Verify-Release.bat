@echo off
setlocal
title Let's Fish Portable v1.0 - Verify
cd /d "%~dp0"
set "RELEASE=Release\LetsFishPortable"
set "FAIL=0"

echo Checking staged release...
if not exist "%RELEASE%\LetsFish.exe" (
  echo [FAIL] LetsFish.exe missing
  set "FAIL=1"
) else (
  echo [PASS] LetsFish.exe exists
)
if not exist "%RELEASE%\Microsoft.Web.WebView2.Core.dll" (
  echo [WARN] WebView2 managed DLL not found by expected filename.
  echo        Inspect the staged folder and confirm NuGet runtime files.
) else (
  echo [PASS] WebView2 Core DLL exists
)
if not exist "%RELEASE%\UserData" (
  echo [WARN] UserData folder missing; creating it.
  mkdir "%RELEASE%\UserData"
) else (
  echo [PASS] UserData folder exists
)
if not exist "%RELEASE%\README.txt" (
  echo [WARN] README.txt missing
) else (
  echo [PASS] README.txt exists
)
if exist "%RELEASE%\FixedRuntime\msedgewebview2.exe" (
  echo [INFO] Fixed Version WebView2 runtime detected.
) else (
  echo [INFO] No FixedRuntime bundled; Evergreen runtime is required.
)

if "%FAIL%"=="1" (
  echo.
  echo VERIFICATION FAILED.
  exit /b 1
)
echo.
echo BASIC FILE CHECKS PASSED.
echo This does NOT prove the app launches or the game works.
exit /b 0
