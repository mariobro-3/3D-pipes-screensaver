Windows screensaver packaging for 3pipesjs.html

Requirements:
1) .NET 6 SDK or newer
2) WebView2 Runtime installed (most Windows 10/11 machines have it). If not, install from Microsoft.

Build steps (PowerShell):
1. cd screensaver
2. dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true /p:SelfContained=false

This will create: bin/Release/net6.0-windows/win-x64/publish/
Copy your 3pipesjs.html into that publish folder (same folder as WebPipeSaver.exe).

Create the .scr file:
3. Rename WebPipeSaver.exe to WebPipeSaver.scr

Install/uninstall:
4. Right-click WebPipeSaver.scr -> Install (or copy it to C:\Windows\System32)
   The screensaver picker will list "WebPipeSaver". It runs the .scr with /s.

Command-line switches (standard):
  /s  Run full screensaver (all monitors)
  /p <HWND> Preview mode in Control Panel (handled)
  /c  Configuration (shows a simple message for now)

Notes:
- The app looks for 3pipesjs.html next to the .scr first; place the file there.
- Press any key or click to exit the saver.

