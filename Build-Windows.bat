@echo off
setlocal
title Let's Fish Portable v1.0 - Build
cd /d "%~dp0"
echo ==========================================
echo       LET'S FISH PORTABLE v1.0
echo ==========================================

where msbuild >nul 2>nul
if not errorlevel 1 (
  msbuild LetsFishPortable.csproj /restore /p:Configuration=Release /p:Platform=x64
  if errorlevel 1 goto failed
  goto stage
)

where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: Install Visual Studio Build Tools with .NET desktop build tools,
  echo or install the .NET SDK and .NET Framework 4.8 Developer Pack.
  goto failed
)
dotnet restore LetsFishPortable.csproj
if errorlevel 1 goto failed
dotnet build LetsFishPortable.csproj -c Release -p:Platform=x64
if errorlevel 1 goto failed

:stage
set "SOURCE=bin\Release\net48"
set "DEST=Release\LetsFishPortable"
if not exist "%SOURCE%\LetsFish.exe" (
  echo ERROR: LetsFish.exe was not found at %SOURCE%.
  goto failed
)
if exist "%DEST%" rmdir /s /q "%DEST%"
mkdir "%DEST%"
if errorlevel 1 goto failed
xcopy "%SOURCE%\*" "%DEST%\" /e /i /h /y >nul
if errorlevel 1 goto failed
copy /y README.txt "%DEST%\README.txt" >nul
if errorlevel 1 goto failed
if not exist "%DEST%\UserData" mkdir "%DEST%\UserData"
if not exist "%DEST%\LetsFish.exe" goto failed

echo.
echo BUILD AND STAGING COMPLETED.
echo Run Verify-Release.bat next, then Package-Release.bat.
echo Keep the entire folder together. Do not distribute only the EXE.
pause
exit /b 0

:failed
echo.
echo BUILD OR STAGING FAILED. Do not distribute this package.
pause
exit /b 1
