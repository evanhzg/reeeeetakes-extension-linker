@echo off 
REG ADD "HKCU\Software\Google\Chrome\NativeMessagingHosts\fr.retakes.rpc" /ve /t REG_SZ /d "\\wsl.localhost\Ubuntu\home\evan\projects\Reeeeetakes-chrome\host\fr.retakes.rpc.json" /f 
REG ADD "HKCU\Software\Microsoft\Edge\NativeMessagingHosts\fr.retakes.rpc" /ve /t REG_SZ /d "\\wsl.localhost\Ubuntu\home\evan\projects\Reeeeetakes-chrome\host\fr.retakes.rpc.json" /f 
echo Registered! 
pause 
