using System.Diagnostics;

namespace LiveCaptions.Helpers;

/// <summary>
/// Simple debug logging. Output appears in the IDE debug console or DebugView.
/// </summary>
public static class AppLogger
{
    public static void Info(string message) => Write("INFO", message);

    public static void Warn(string message) => Write("WARN", message);

    public static void Error(string message, Exception? ex = null)
    {
        var detail = ex is null ? message : $"{message} | {ex.Message}";
        Write("ERROR", detail);
    }

    private static void Write(string level, string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] [{level}] {message}";
        Debug.WriteLine(line);
        Trace.WriteLine(line);
    }
}
