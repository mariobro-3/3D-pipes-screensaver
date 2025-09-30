# 3D Pipes Screensaver

A modern recreation of the classic Windows 3D Pipes screensaver, built with WebView2 and Three.js.

![3D Pipes](https://img.shields.io/badge/Platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

- ✨ **Modern 3D Graphics** - Built with Three.js for smooth, hardware-accelerated rendering
- 🎨 **Rainbow Colors** - 32 vibrant colors cycling as pipes turn
- 🖥️ **Multi-Monitor Support** - Single instance spanning all displays
- ⚡ **CPU Optimized** - Shared materials, reduced mesh counts, instant color switching
- 🎮 **Interactive Controls** - Pause (P) and Reset (R) while running
- 🔒 **Proper Exit Handling** - Exits on any key, mouse movement, or click

## Technical Details

### Performance Optimizations
- **120 pipes** (reduced from 150)
- **50 segments per pipe** (reduced from 69)
- **Shared material sets** - 32 pre-created materials instead of 600+ clones
- **Reduced geometry** - 12-sided cylinders, optimized spheres
- **600 stars** (reduced from 2000)
- **~40-60% CPU reduction** vs original implementation

### Architecture
- **C# Windows Forms wrapper** - Handles screensaver lifecycle and input
- **WebView2 rendering** - Displays HTML/JavaScript 3D animation
- **Single window mode** - Spans entire virtual desktop (all monitors)
- **Polling-based exit detection** - 100ms mouse movement checks

## Requirements

- Windows 10/11
- .NET 8.0 Runtime
- WebView2 Runtime (included with Windows 11, auto-installs on Windows 10)

## Building from Source

### Prerequisites
- .NET 8.0 SDK or later
- PowerShell 5.1 or later

### Build Steps

```powershell
# Clone the repository
git clone <your-repo-url>
cd 3d-pipes-screensaver

# Build the screensaver
.\build.ps1

# Output will be in:
# bin\Release\net8.0-windows\win-x64\publish\3DPipes.scr
```

## Installation

### Option 1: Right-Click Install (Easiest)
1. Navigate to `bin\Release\net8.0-windows\win-x64\publish\`
2. Right-click `3DPipes.scr`
3. Select **"Install"**

### Option 2: Manual Install
```powershell
# Run PowerShell as Administrator
Copy-Item 'bin\Release\net8.0-windows\win-x64\publish\3DPipes.scr' C:\Windows\System32\ -Force
```

### Option 3: Use Install Script
```powershell
# Run PowerShell as Administrator
.\install.ps1
```

## Configuration

The screensaver can be customized by editing `3pipesjs.html`:

```javascript
const params = {
  pipeCount: 120,      // Number of pipes
  maxSegments: 50,     // Segments per pipe
  bounds: 60,          // World size
  speed: 9,            // Growth speed
  turnChance: 0.42,    // Turn probability
  // ... and more
};
```

## Controls (when running standalone HTML)

- **P** - Pause/Resume animation
- **R** - Reset all pipes
- **Esc** - Exit (standalone mode only)

## Project Structure

```
├── 3pipesjs.html          # Three.js visualization
├── Program.cs             # Entry point
├── SaverForm.cs           # Main form with WebView2
├── Screensaver.csproj     # Project file
├── build.ps1              # Build script
├── install.ps1            # Installation script
└── README.md              # This file
```

## How It Works

1. **Screensaver Trigger** - Windows launches `3DPipes.scr /s` after inactivity
2. **Form Creation** - C# creates a borderless, topmost form spanning all monitors
3. **WebView2 Init** - Embedded browser loads `3pipesjs.html`
4. **3D Rendering** - Three.js renders pipes with WebGL
5. **Exit Detection** - Polling timer checks mouse position every 100ms
6. **Cleanup** - Application.Exit() closes all resources

## Known Issues

- First launch may be slower while WebView2 initializes
- Multi-monitor setups render at combined resolution (higher GPU load)

## License

MIT License - Feel free to modify and distribute!

## Credits

Inspired by the classic Windows 95/98/XP 3D Pipes screensaver.

Built with:
- [Three.js](https://threejs.org/) - 3D graphics library
- [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) - Microsoft Edge rendering engine
- [.NET](https://dotnet.microsoft.com/) - Application framework
