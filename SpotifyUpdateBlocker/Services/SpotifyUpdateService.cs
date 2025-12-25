using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using SpotifyUpdateBlocker.Support;

namespace SpotifyUpdateBlocker.Services;

[SupportedOSPlatform("windows")]
public class SpotifyUpdateService
{
    private readonly SpotifyPaths _paths;

    public SpotifyUpdateService()
    {
        _paths = new SpotifyPaths();
    }

    public OperationResult BlockUpdates()
    {
        var warnings = new List<string>();

        if (!IsSpotifyPresent())
        {
            warnings.Add(
                "Spotify folders were not found. Make sure Spotify is installed and not signed in yet."
            );
        }

        try
        {
            EnsureDirectories();
            EnsureReadOnlyPlaceholder();

            var cleared = TryClearUpdateFolder();
            if (!cleared)
            {
                warnings.Add(
                    "Could not fully clean the Update folder. Protection was still applied."
                );
            }

            AccessControlHelper.EnsureDenyFullControlForEveryone(_paths.UpdateFolderPath);

            return OperationResult.Succeeded(
                "Updates blocked. Keep Spotify closed until you sign in, and do not remove these protections.",
                warnings
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            return OperationResult.Failed(
                "Permission denied while applying protections. Run this tool as Administrator and try again. "
                    + ex.Message,
                warnings
            );
        }
        catch (Exception ex)
        {
            return OperationResult.Failed("Blocking failed: " + ex.Message, warnings);
        }
    }

    public OperationResult UnblockUpdates()
    {
        var warnings = new List<string>();

        try
        {
            RemoveReadOnlyPlaceholder(warnings);
            RemoveUpdateFolderDeny(warnings);

            return OperationResult.Succeeded(
                "Protections removed. Spotify can update normally.",
                warnings
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            return OperationResult.Failed(
                "Permission denied while removing protections. Run this tool as Administrator and try again. "
                    + ex.Message,
                warnings
            );
        }
        catch (Exception ex)
        {
            return OperationResult.Failed("Unblock failed: " + ex.Message, warnings);
        }
    }

    public StatusReport GetStatus()
    {
        var spotifyNewExists = File.Exists(_paths.SpotifyNewExecutablePath);
        var spotifyNewIsReadOnly =
            spotifyNewExists
            && File.GetAttributes(_paths.SpotifyNewExecutablePath).HasFlag(FileAttributes.ReadOnly);
        var updateExists = Directory.Exists(_paths.UpdateFolderPath);
        var updateProtected = updateExists && SafeCheckDeny(_paths.UpdateFolderPath);

        return new StatusReport
        {
            SpotifyInstalled = IsSpotifyPresent(),
            SpotifyNewExists = spotifyNewExists,
            SpotifyNewIsReadOnly = spotifyNewIsReadOnly,
            UpdateFolderExists = updateExists,
            UpdateFolderProtected = updateProtected,
            AppDataPath = _paths.AppDataSpotifyPath,
            LocalAppDataPath = _paths.LocalAppDataSpotifyPath,
            UpdateFolderPath = _paths.UpdateFolderPath,
        };
    }

    private bool IsSpotifyPresent()
    {
        return Directory.Exists(_paths.AppDataSpotifyPath)
            || Directory.Exists(_paths.LocalAppDataSpotifyPath);
    }

    private void EnsureDirectories()
    {
        Directory.CreateDirectory(_paths.AppDataSpotifyPath);
        Directory.CreateDirectory(_paths.UpdateFolderPath);
    }

    private void EnsureReadOnlyPlaceholder()
    {
        if (!File.Exists(_paths.SpotifyNewExecutablePath))
        {
            using (File.Create(_paths.SpotifyNewExecutablePath))
            {
                // create empty placeholder
            }
        }

        var attributes = File.GetAttributes(_paths.SpotifyNewExecutablePath);
        if (!attributes.HasFlag(FileAttributes.ReadOnly))
        {
            File.SetAttributes(
                _paths.SpotifyNewExecutablePath,
                attributes | FileAttributes.ReadOnly
            );
        }
    }

    private bool TryClearUpdateFolder()
    {
        try
        {
            foreach (var file in Directory.GetFiles(_paths.UpdateFolderPath))
            {
                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
            }

            foreach (var dir in Directory.GetDirectories(_paths.UpdateFolderPath))
            {
                Directory.Delete(dir, true);
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    private void RemoveReadOnlyPlaceholder(List<string> warnings)
    {
        if (!File.Exists(_paths.SpotifyNewExecutablePath))
        {
            return;
        }

        var attributes = File.GetAttributes(_paths.SpotifyNewExecutablePath);
        if (attributes.HasFlag(FileAttributes.ReadOnly))
        {
            File.SetAttributes(
                _paths.SpotifyNewExecutablePath,
                attributes & ~FileAttributes.ReadOnly
            );
        }

        try
        {
            File.Delete(_paths.SpotifyNewExecutablePath);
        }
        catch (IOException)
        {
            warnings.Add(
                "Could not delete Spotify_new.exe. Remove it manually in %AppData%/Spotify."
            );
        }
    }

    private void RemoveUpdateFolderDeny(List<string> warnings)
    {
        if (!Directory.Exists(_paths.UpdateFolderPath))
        {
            return;
        }

        var removed = AccessControlHelper.RemoveDenyFullControlForEveryone(_paths.UpdateFolderPath);
        if (!removed)
        {
            warnings.Add(
                "No deny rule was removed from the Update folder (it may not have been set)."
            );
        }
    }

    private bool SafeCheckDeny(string path)
    {
        try
        {
            return AccessControlHelper.HasDenyFullControlForEveryone(path);
        }
        catch
        {
            return false;
        }
    }
}
