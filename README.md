# Auto Close Programs

A simple Windows Forms application that safely closes all open application windows while preserving critical system processes.

## Features

- **Single-file C# application** targeting .NET Framework 4.8
- **Safe filtering** to avoid closing system processes
- **Graceful shutdown** using `CloseMainWindow()` to allow save prompts
- **User confirmation** before closing applications
- **Status reporting** showing how many applications were closed

## Compilation

### Prerequisites
- Windows operating system
- .NET Framework 4.8 (included with Windows 10/11)

### Steps
1. Open Command Prompt in the directory containing the files
2. Run the compilation script:
   ```
   compile.bat
   ```
3. If successful, `WorkspaceCleaner.exe` will be created

### Manual Compilation
If you prefer to compile manually:
```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:WorkspaceCleaner.exe /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll WorkspaceCleaner.cs
```

## Usage

1. Run `WorkspaceCleaner.exe`
2. Click the "Close All Programs" button
3. Confirm the action in the warning dialog
4. The application will close all open windows and display the count

## How It Distinguishes User Programs from System Processes

The application uses a **three-layer filtering approach**:

### 1. **Main Window Handle Check** (Primary Filter)
```csharp
if (process.MainWindowHandle != IntPtr.Zero)
```
- **What it does:** Only targets processes that have a visible GUI window
- **Why it works:** Background system services, drivers, and daemon processes don't have main windows
- **Examples of what's filtered out:**
  - Windows services (Windows Update, Print Spooler, etc.)
  - Background system processes (svchost.exe, lsass.exe, csrss.exe, etc.)
  - Drivers and kernel-mode processes
  - Tray icon applications without visible windows

### 2. **Self-Exclusion**
```csharp
processName != currentProcessName
```
- **What it does:** Prevents the application from closing itself
- **Why it's needed:** Ensures the user can see the results and doesn't lose the application window

### 3. **Windows Explorer Exclusion**
```csharp
processName != "explorer"
```
- **What it does:** Protects the Windows shell (taskbar, desktop, file explorer)
- **Why it's critical:** Closing explorer.exe removes the taskbar and desktop, which would be disruptive

### Additional Safety Features

#### Graceful Shutdown
```csharp
bool closed = process.CloseMainWindow();
```
- Uses `CloseMainWindow()` instead of `Kill()`
- Sends a WM_CLOSE message to the application
- Allows applications to:
  - Prompt the user to save unsaved work
  - Perform cleanup operations
  - Cancel the close if necessary

#### Exception Handling
```csharp
try { /* close process */ }
catch (Exception ex) { /* silently ignore */ }
```
- Individual process errors are caught and ignored
- Prevents access denied errors from stopping the entire operation
- Protected/system processes that can't be accessed are automatically skipped

## What Gets Closed

✅ **Will be closed:**
- Web browsers (Chrome, Firefox, Edge, etc.)
- Office applications (Word, Excel, PowerPoint)
- Text editors (Notepad, Notepad++, VS Code)
- Media players (VLC, Windows Media Player)
- Communication apps (Slack, Discord, Teams)
- Any application with a visible window

❌ **Will NOT be closed:**
- Windows Explorer (taskbar/desktop)
- System services (running in the background)
- This application itself
- Processes without visible windows
- Protected system processes

## Technical Details

- **Language:** C#
- **Framework:** .NET Framework 4.8
- **UI Framework:** Windows Forms (WinForms)
- **Architecture:** AnyCPU (works on both x86 and x64)
- **Dependencies:** Only standard System libraries (no external packages)

## Warning

⚠️ **Use with caution!**
- This application will close all open windows
- Unsaved work may be lost if applications don't implement save prompts
- Always save your work before running this utility
- The application shows a confirmation dialog before proceeding

## License

This code is provided as-is for educational and utility purposes.
