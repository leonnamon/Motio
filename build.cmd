@echo off
setlocal
pushd "%~dp0"
set "FX=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%FX%\csc.exe" set "FX=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
if not exist bin mkdir bin
set "mode=/t:winexe /out:bin\Motio.exe /main:Motio.Program"
set "tests="
if /i "%1"=="smoke" set "mode=/define:DIAGNOSTIC /t:exe /out:bin\Smoke.exe /main:Motio.Program"
if /i "%1"=="test" (
  set "mode=/define:TEST /t:exe /out:bin\Tests.exe /main:Motio.Tests"
  set "tests=Tests\*.cs"
)
"%FX%\csc.exe" /nologo /codepage:65001 /optimize+ /lib:"%FX%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll,System.Xml.dll,System.Core.dll /win32icon:Assets\Motio.ico /resource:Assets\Mia.png,Mia %mode% UI\*.cs Core\*.cs Windows\*.cs %tests%
if errorlevel 1 exit /b 1
if /i "%1"=="test" bin\Tests.exe
if /i "%1"=="smoke" bin\Smoke.exe
if errorlevel 1 exit /b 1
popd
