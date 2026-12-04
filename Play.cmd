@echo off
setlocal
set "GAME=%LOCALAPPDATA%\NochnoiRaion\client"
if not exist "%GAME%\.git" (
 git clone --single-branch --branch windows https://github.com/tu0may2/bomjsimulator.git "%GAME%"
 if errorlevel 1 goto failed
) else (
 git -C "%GAME%" pull --ff-only origin windows
 if errorlevel 1 echo Update unavailable. Starting installed build.
)
if not exist "%GAME%\District.exe" goto failed
start "" "%GAME%\District.exe"
exit /b
:failed
echo Windows build unavailable. Check Git, network access and GitHub Actions.
pause
exit /b 1