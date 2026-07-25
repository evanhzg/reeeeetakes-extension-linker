@echo off
echo =======================================================
echo Retakes Discord RPC Host Installer
echo =======================================================

echo.
echo Compiling Native Host...
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /nologo /out:"%~dp0retakes-host.exe" "%~dp0Program.cs"

echo.
echo Please go to edge://extensions and check your exact Extension ID.
echo (Unpacked extension IDs change automatically if you move the folder!)
set /p EXT_ID="Paste your Extension ID here and press Enter: "
set "EXT_ID=%EXT_ID: =%"

echo.
echo Creating Manifest...
set "MANIFEST=%~dp0fr.retakes.rpc.json"
set "EXE=%~dp0retakes-host.exe"
set "EXE_JSON=%EXE:\=\\%"

(
echo {
echo   "name": "fr.retakes.rpc",
echo   "description": "Retakes Discord RPC",
echo   "path": "%EXE_JSON%",
echo   "type": "stdio",
echo   "allowed_origins": [
echo     "chrome-extension://%EXT_ID%/"
echo   ]
echo }
) > "%MANIFEST%"

echo.
echo Registering in Registry...
REG ADD "HKCU\Software\Google\Chrome\NativeMessagingHosts\fr.retakes.rpc" /ve /t REG_SZ /d "%MANIFEST%" /f
REG ADD "HKCU\Software\Microsoft\Edge\NativeMessagingHosts\fr.retakes.rpc" /ve /t REG_SZ /d "%MANIFEST%" /f

echo.
echo SUCCESS! You can now close this window and try connecting in Edge.
pause
