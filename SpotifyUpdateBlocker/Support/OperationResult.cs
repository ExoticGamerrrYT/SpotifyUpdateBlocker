using System.Collections.Generic;

namespace SpotifyUpdateBlocker.Support;

public class OperationResult
{
    public bool Success { get; }
    public string Message { get; }
    public List<string> Warnings { get; }

    private OperationResult(bool success, string message, List<string> warnings)
    {
        Success = success;
        Message = message;
        Warnings = warnings;
    }

    public static OperationResult Succeeded(string message, List<string>? warnings = null)
    {
        return new OperationResult(true, message, warnings ?? new List<string>());
    }

    public static OperationResult Failed(string message, List<string>? warnings = null)
    {
        return new OperationResult(false, message, warnings ?? new List<string>());
    }
}
