using System;
using SpotifyUpdateBlocker.Services;
using SpotifyUpdateBlocker.Support;

if (!OperatingSystem.IsWindows())
{
    Console.WriteLine("This tool only supports Windows.");
    return;
}

var service = new SpotifyUpdateService();

Console.WriteLine("Spotify Update Blocker");
Console.WriteLine("--------------------------------");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Select an option:");
    Console.WriteLine("1) Block updates");
    Console.WriteLine("2) Unblock (restore defaults)");
    Console.WriteLine("3) Show status");
    Console.WriteLine("4) Exit");
    Console.Write("Your choice: ");

    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    Console.WriteLine();

    try
    {
        switch (input.Trim())
        {
            case "1":
                HandleResult(service.BlockUpdates());
                break;
            case "2":
                HandleResult(service.UnblockUpdates());
                break;
            case "3":
                var status = service.GetStatus();
                Console.WriteLine(status.ToDisplayString());
                break;
            case "4":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid option. Please choose 1-4.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    }
}

static void HandleResult(OperationResult result)
{
    if (result.Success)
    {
        Console.WriteLine(result.Message);
        if (result.Warnings.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Warnings:");
            foreach (var warning in result.Warnings)
            {
                Console.WriteLine("- " + warning);
            }
        }
    }
    else
    {
        Console.WriteLine("Operation failed:");
        Console.WriteLine(result.Message);
        if (result.Warnings.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Additional notes:");
            foreach (var warning in result.Warnings)
            {
                Console.WriteLine("- " + warning);
            }
        }
    }
}
