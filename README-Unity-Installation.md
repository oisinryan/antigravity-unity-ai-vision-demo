# Unity Command Line Installation Guide

This guide explains how to install Unity Editor on Windows using command-line tools.

## Quick Start

### Option 1: Using the PowerShell Script

If you have the Unity installer downloaded:

```powershell
.\install-unity.ps1 -InstallerPath "C:\path\to\UnitySetup64.exe" -InstallPath "C:\Program Files\Unity"
```

### Option 2: Direct Command Line Installation

If you have the Unity installer executable:

```cmd
UnitySetup64.exe /S /D=C:\Program Files\Unity
```

**Important Notes:**
- `/S` = Silent installation (no user prompts)
- `/D=PATH` = Installation directory (must be the LAST argument)
- Do NOT put quotes around the path in `/D`, even if it contains spaces

## Getting the Unity Installer

### Method 1: Download from Unity Website
1. Visit https://unity.com/download/confirmation
2. Download the Unity installer for your desired version
3. Save it to a location you can access

### Method 2: Direct Download URL (for CI/CD)
If you know the Unity version and changeset ID, you can download directly:

```
http://download.unity3d.com/download_unity/{Changeset}/Windows64EditorInstaller/UnitySetup64.exe
```

To find the changeset ID:
- Visit the Unity download page
- Check the download URL or installer properties
- Or use Unity Hub to see version details

## Installing Additional Components

After installing the Unity Editor, you can install additional components:

### Android Build Support
```cmd
UnitySetup-Android-Support-for-Editor-{Version}.exe /S /D=C:\Program Files\Unity
```

### iOS Build Support
```cmd
UnitySetup-iOS-Support-for-Editor-{Version}.exe /S /D=C:\Program Files\Unity
```

### WebGL Build Support
```cmd
UnitySetup-WebGL-Support-for-Editor-{Version}.exe /S /D=C:\Program Files\Unity
```

**Note:** The path in `/D` should point to the Unity root folder (containing the "Editor" folder), not the Editor folder itself.

## Using Unity Download Assistant

For automated installation of multiple components:

1. Run Unity Download Assistant
2. Select the components you want
3. Choose "Download to" option to save installers
4. After download, run the generated `install.bat` script

## PowerShell Script Usage

The `install-unity.ps1` script provides a convenient way to install Unity:

```powershell
# Basic usage with existing installer
.\install-unity.ps1 -InstallerPath "UnitySetup64.exe" -InstallPath "C:\Unity"

# With custom installation path
.\install-unity.ps1 -InstallerPath "UnitySetup64.exe" -InstallPath "D:\Development\Unity"

# Download and install (requires changeset ID)
.\install-unity.ps1 -Changeset "xxxxx" -InstallPath "C:\Program Files\Unity"
```

### Script Parameters

- `-InstallerPath`: Path to the Unity installer executable
- `-InstallPath`: Where to install Unity (default: `C:\Program Files\Unity`)
- `-UnityVersion`: Unity version (optional, for reference)
- `-Changeset`: Changeset ID for automated download

## Verification

After installation, verify Unity is installed correctly:

```powershell
Test-Path "C:\Program Files\Unity\Editor\Unity.exe"
```

Or run Unity directly:

```cmd
"C:\Program Files\Unity\Editor\Unity.exe"
```

## Troubleshooting

### Installation Fails
- Ensure you have administrator privileges
- Check that the installation path has enough disk space
- Verify the installer is not corrupted

### Path Issues
- Remember: `/D=PATH` must be the last argument
- Do NOT use quotes around the path in `/D`
- Use forward slashes or escaped backslashes if needed

### Silent Installation Not Working
- Some Unity versions may require different flags
- Try running the installer manually first to see if there are any prerequisites
- Check Unity documentation for your specific version

## References

- [Unity Manual: Install Unity from the command line](https://docs.unity3d.com/Manual/InstallingUnity.html)
- [Unity Download Page](https://unity.com/download/confirmation)
- [Automated Build Process Guide](https://support.unity.com/hc/en-us/articles/211013503)
