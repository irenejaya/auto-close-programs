@echo off
REM Workspace Cleaner Compilation Script
REM Compiles WorkspaceCleaner.cs using .NET Framework 4.8

echo ========================================
echo Workspace Cleaner - Compilation Script
echo ========================================
echo.

REM Define the path to the C# compiler
set CSC_PATH=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

REM Check if compiler exists
if not exist "%CSC_PATH%" (
    echo ERROR: C# compiler not found at:
    echo %CSC_PATH%
    echo.
    echo Please ensure .NET Framework 4.8 is installed.
    pause
    exit /b 1
)

echo Compiling WorkspaceCleaner.cs...
echo.

REM Compile the application
REM /target:winexe - Creates a Windows application (not console)
REM /out:WorkspaceCleaner.exe - Output executable name
REM /platform:anycpu - Works on both x86 and x64
REM /optimize+ - Enable optimizations
REM /reference: - Reference required assemblies

"%CSC_PATH%" /target:winexe ^
             /out:WorkspaceCleaner.exe ^
             /platform:anycpu ^
             /optimize+ ^
             /reference:System.dll ^
             /reference:System.Windows.Forms.dll ^
             /reference:System.Drawing.dll ^
             WorkspaceCleaner.cs

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo SUCCESS! Application compiled successfully.
    echo ========================================
    echo.
    echo Executable: WorkspaceCleaner.exe
    echo.
    echo You can now run the application.
    echo.
) else (
    echo.
    echo ========================================
    echo ERROR: Compilation failed.
    echo ========================================
    echo.
    echo Please check the error messages above.
    echo.
)

pause
