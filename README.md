# About This Tool

Hi everyone :wave:

This is a small console app that lets you block or unblock Spotify updates, and also check the status of the files used by this method.

**Why is this useful?**

It's especially helpful when you encounter the "blank screen" (black/empty screen) issue, which often happens if Spotify updates before [BlockTheSpot](https://github.com/mrpond/BlockTheSpot) does. In that case, follow these steps:

1. Install a compatible version of Spotify
2. Open Spotify until the login page appears
3. Close Spotify
4. Run this tool to block updates

If Spotify is already running with [BlockTheSpot](https://github.com/mrpond/BlockTheSpot), you can also use this tool, but you don't need to install a compatible version—you should already have one.

When [BlockTheSpot](https://github.com/mrpond/BlockTheSpot) has updated and you want to return to normal update behavior, use the tool to unblock updates. This allows you to update Spotify manually, either from within Spotify or by running the new version's installer.

**Important note:**

The tool runs executables as administrator because it works by changing permissions on a specific Spotify folder. This method is not originally mine; it is based on the approach shown in this video (not spam, just to show the method is safe and nothing malicious is happening):
https://youtu.be/lPUFzDes_Eg

GitHub repository:
https://github.com/ExoticGamerrrYT/SpotifyUpdateBlocker

Feedback is welcome! :thumbsup:

# Spotify Update Blocker

A Windows utility to prevent Spotify from automatically updating itself. This tool is useful when you want to keep a specific version of Spotify installed on your system.

## Features

- **Block Updates**: Prevents Spotify from downloading and installing updates
- **Unblock Updates**: Restores default behavior to allow updates again
- **Status Check**: Displays current protection status and relevant paths
- **Interactive Menu**: Simple console-based interface

## How It Works

The tool uses two protection mechanisms:

1. **Read-only Placeholder**: Creates a read-only `Spotify_new.exe` file in `%APPDATA%\Spotify` to prevent Spotify from replacing its executable
2. **ACL Protection**: Applies a "Deny Full Control" permission for Everyone on the `%LOCALAPPDATA%\Spotify\Update` folder to prevent update files from being written


## Requirements

- **Operating System**: Windows only
- **Administrator Privileges**: Required to modify file permissions
- **.NET Runtime**: Only required for the `SpotifyUpdateBlocker-RequiresDotNet.exe` version (see below)

## Installation


### Option 1: Download Pre-built Binary

Download the latest release from the [Releases](https://github.com/ExoticGamerrrYT/SpotifyUpdateBlocker/releases) page.

- **SpotifyUpdateBlocker-RequiresDotNet.exe**: Smaller size, requires .NET 10.0 runtime installed
- **SpotifyUpdateBlocker-Portable.exe**: Fully portable, no dependencies, does not require .NET to be installed

### Option 2: Build from Source

```powershell
git clone https://github.com/ExoticGamerrrYT/SpotifyUpdateBlocker.git
cd SpotifyUpdateBlocker
dotnet build -c Release
```

## Usage

1. **Close Spotify** completely before running the tool
2. Run `SpotifyUpdateBlocker.exe`
3. Select an option from the menu:

```
Spotify Update Blocker
--------------------------------

Select an option:
1) Block updates
2) Unblock (restore defaults)
3) Show status
4) Exit
Your choice:
```

### Menu Options

| Option | Description |
|--------|-------------|
| **1** | Block updates - Applies protection to prevent Spotify from updating |
| **2** | Unblock - Removes all protections and restores normal update behavior |
| **3** | Show status - Displays current protection status and file paths |
| **4** | Exit - Closes the application |

## Status Output Example

```
Status
------
Spotify folders detected: Yes
Spotify_new.exe present: Yes
Spotify_new.exe is read-only: Yes
Update folder exists: Yes
Update folder protected (deny everyone): Yes

Paths in use:
C:\Users\YourUser\AppData\Roaming\Spotify
C:\Users\YourUser\AppData\Local\Spotify
C:\Users\YourUser\AppData\Local\Spotify\Update
```

## Important Notes

- **Close Spotify First**: Make sure Spotify is not running when applying or removing protections
- **Keep Spotify Closed**: After blocking updates, keep Spotify closed until you sign in again
- **Reversible**: You can always unblock updates using option 2 to restore normal behavior

## Troubleshooting

### "Permission denied" Error
Run the tool as Administrator by right-clicking the executable and selecting "Run as administrator".

### "Spotify folders were not found" Warning
This appears if Spotify hasn't been installed yet or if you haven't signed in. Install Spotify first, then run this tool before signing in to your account.

### Protection Not Working
1. Make sure Spotify was completely closed when you applied protection
2. Check the status (option 3) to verify all protections are active
3. Try unblocking (option 2) and then blocking again (option 1)





## License

This project is licensed under the GNU General Public License v3.0 - see the [LICENSE](LICENSE) file for details.

## Disclaimer

This tool is provided as-is for educational purposes. Use at your own risk. The author is not responsible for any issues that may arise from blocking Spotify updates. Spotify is a trademark of Spotify AB.
