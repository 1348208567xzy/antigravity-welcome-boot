@echo off
setlocal
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\WPF"
set "SYS=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"

if not exist "%CSC%" (
  echo [ERROR] .NET Framework 4.0 csc.exe not found at %CSC%
  exit /b 1
)

"%CSC%" /nologo /optimize+ /platform:anycpu /target:winexe /out:"%~dp0AntigravityBoot.exe" ^
  /r:"%WPF%\PresentationFramework.dll" ^
  /r:"%WPF%\PresentationCore.dll" ^
  /r:"%WPF%\WindowsBase.dll" ^
  /r:"%SYS%\System.Xaml.dll" ^
  "%~dp0AntigravityBoot.cs"

if errorlevel 1 (
  echo [ERROR] Build failed.
  exit /b 1
)

echo [OK] Built %~dp0AntigravityBoot.exe
