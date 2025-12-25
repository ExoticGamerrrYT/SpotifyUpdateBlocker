using System.Text;

namespace SpotifyUpdateBlocker.Support;

public class StatusReport
{
    public bool SpotifyInstalled { get; init; }
    public bool SpotifyNewExists { get; init; }
    public bool SpotifyNewIsReadOnly { get; init; }
    public bool UpdateFolderExists { get; init; }
    public bool UpdateFolderProtected { get; init; }
    public string AppDataPath { get; init; } = string.Empty;
    public string LocalAppDataPath { get; init; } = string.Empty;
    public string UpdateFolderPath { get; init; } = string.Empty;

    public string ToDisplayString()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Status");
        sb.AppendLine("------");
        sb.AppendLine($"Spotify folders detected: {(SpotifyInstalled ? "Yes" : "No")}");
        sb.AppendLine($"Spotify_new.exe present: {(SpotifyNewExists ? "Yes" : "No")}");
        sb.AppendLine($"Spotify_new.exe is read-only: {(SpotifyNewIsReadOnly ? "Yes" : "No")}");
        sb.AppendLine($"Update folder exists: {(UpdateFolderExists ? "Yes" : "No")}");
        sb.AppendLine(
            $"Update folder protected (deny everyone): {(UpdateFolderProtected ? "Yes" : "No")}"
        );
        sb.AppendLine();
        sb.AppendLine("Paths in use:");
        sb.AppendLine(AppDataPath);
        sb.AppendLine(LocalAppDataPath);
        sb.AppendLine(UpdateFolderPath);
        return sb.ToString();
    }
}
