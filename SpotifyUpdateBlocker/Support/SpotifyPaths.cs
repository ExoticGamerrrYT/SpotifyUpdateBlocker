using System;
using System.IO;

namespace SpotifyUpdateBlocker.Support;

public class SpotifyPaths
{
    public string AppDataSpotifyPath { get; }
    public string LocalAppDataSpotifyPath { get; }
    public string UpdateFolderPath { get; }
    public string SpotifyNewExecutablePath { get; }

    public SpotifyPaths()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );

        AppDataSpotifyPath = Path.Combine(appData, "Spotify");
        LocalAppDataSpotifyPath = Path.Combine(localAppData, "Spotify");
        UpdateFolderPath = Path.Combine(LocalAppDataSpotifyPath, "Update");
        SpotifyNewExecutablePath = Path.Combine(AppDataSpotifyPath, "Spotify_new.exe");
    }
}
