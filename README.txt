LET'S FISH PORTABLE - VERSION 1.0 RELEASE CANDIDATE
====================================================

PROJECT
-------
A Windows desktop wrapper for the genuine online game:
https://f1.lets-fish.com/

This is not an offline copy and does not contain the game or game servers.
An internet connection is required. Sign in only on the genuine HTTPS site.

RELEASE STATUS
--------------
Version 1.0 is a SOURCE RELEASE CANDIDATE, not a verified final binary.
The source package and scripts have been assembled, but a Windows build,
application launch, login, and live gameplay test are still required.
Do not describe or distribute this as a tested executable until those
tests have passed.

BUILD
-----
Requirements:
- Windows 10/11 recommended.
- Visual Studio 2019/2022 with .NET desktop development, or compatible
  MSBuild/.NET SDK tooling.
- .NET Framework 4.8 Developer Pack / targeting pack.
- Internet access to restore the WebView2 NuGet package.

1. Extract this ZIP to a writable folder.
2. Run Build-Windows.bat.
3. Run Verify-Release.bat.
4. Run Package-Release.bat.

Expected output:
  Release\LetsFishPortable\LetsFish.exe
  Release\LetsFishPortable-v1.0-win-x64.zip

The GitHub Actions workflow at .github/workflows/windows-build.yml can
also build on a Windows 2022 runner. Push the project to a GitHub repository
and inspect the Actions run. Download its artifact only after the run passes.

PORTABLE PROFILE AND PRIVACY
----------------------------
The WebView2 profile is stored in UserData beside LetsFish.exe. It can hold
cookies, saved site data, and login sessions. Keep the whole application
folder together. Back up UserData before replacing the app. Never share
UserData or diagnostic logs without reviewing them for private information.
Use a writable folder; a protected location may prevent profile writes.

RUNTIME AND WINDOWS SUPPORT
---------------------------
Windows 10/11:
- Recommended.
- Requires Microsoft Edge WebView2 Evergreen Runtime.
- The runtime is a separate prerequisite and is not bundled automatically.

Windows 7 SP1 / 8 / 8.1:
- Experimental and unsupported for normal use.
- WebView2 Runtime 109 is the last generation for these systems.
- A matching x64 Fixed Version runtime may be placed in FixedRuntime,
  with msedgewebview2.exe directly inside that folder.
- Runtime 109 is obsolete and insecure. The current game site may not render
  correctly. Do not use it for sensitive browsing.

Windows Vista:
- Not supported by WebView2.

Windows 9:
- Joke target; Windows 9 was never released.

FINAL ACCEPTANCE CHECKLIST
--------------------------
Build and packaging:
[ ] GitHub Actions Windows build succeeds, or local Windows build succeeds.
[ ] Release folder contains LetsFish.exe and all required WebView2 files.
[ ] Verify-Release.bat passes.
[ ] Package-Release.bat creates the v1.0 ZIP.
[ ] ZIP extracts successfully to a fresh writable folder.

Runtime and game:
[ ] App starts without an unhandled exception.
[ ] WebView2 initializes successfully.
[ ] Genuine HTTPS Let's Fish page loads.
[ ] Sign-in works; keep the profile private.
[ ] Reload works (Ctrl+R).
[ ] Fullscreen works (F11; Escape exits).
[ ] Closing and reopening preserves the profile.
[ ] startup.log records expected startup/navigation events.
[ ] Test at least one supported Windows 10/11 machine.

Compatibility:
[ ] Record exact Windows edition/build and WebView2 runtime version.
[ ] Test older Windows separately only if an appropriate legacy runtime exists.
[ ] Record failures honestly; do not claim compatibility from source inspection.

DIAGNOSTICS
-----------
The app writes best-effort diagnostics to UserData\startup.log. The log may
contain local paths. Review it before sharing. The file verification script
only checks basic files; it does not prove successful startup or gameplay.

RELEASE RULE
------------
A successful source ZIP or CI artifact upload is not proof that the app works.
Version 1.0 is considered ready for public release only after the acceptance
checklist is completed on a real Windows machine.
