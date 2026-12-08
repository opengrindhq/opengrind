using System.Diagnostics;

namespace OpenGrind.Session.Tests;

/// Things the tests need from the machine that Windows does differently from macOS and Linux.
internal static class TestEnvironment
{
    // The app only ever uses TimeZoneInfo.Local. Windows has no ICU here (InvariantGlobalization), so it can't resolve IANA ids.
    static readonly Dictionary<string, string> WindowsIds = new()
    {
        ["America/Los_Angeles"] = "Pacific Standard Time",
        ["America/New_York"] = "Eastern Standard Time",
        ["Asia/Kolkata"] = "India Standard Time",
        ["Pacific/Auckland"] = "New Zealand Standard Time",
        ["Pacific/Kiritimati"] = "Line Islands Standard Time",
    };

    /// The zone for an IANA id: the IANA id itself where the machine knows it, the Windows id otherwise.
    public static TimeZoneInfo Zone(string ianaId)
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById(ianaId); }
        catch (TimeZoneNotFoundException) when (WindowsIds.TryGetValue(ianaId, out var windowsId))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
        }
    }

    /// Makes `link` a folder link to `target`: a symbolic link where that's allowed, otherwise (Windows without Developer Mode)
    /// a directory junction, which needs no privilege and which the app's link check catches too.
    public static void CreateFolderLink(string link, string target)
    {
        try { Directory.CreateSymbolicLink(link, target); return; }
        catch (Exception e) when (OperatingSystem.IsWindows() && (e is UnauthorizedAccessException or IOException)) { }
        var info = new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{target}\"") { RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        using var process = Process.Start(info)!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new IOException($"Could not make a junction: {output}");
    }

    /// Makes `link` a symbolic link to the file `target`, or skips the test where this machine won't allow it.
    /// Windows has no unprivileged file link (a junction is folders only).
    public static void CreateFileLinkOrSkip(string link, string target)
    {
        try { File.CreateSymbolicLink(link, target); return; }
        catch (Exception e) when (OperatingSystem.IsWindows() && (e is UnauthorizedAccessException or IOException)) { }
        Assert.Skip("Making a file symbolic link on Windows needs Developer Mode or an administrator, and a file has no unprivileged equivalent");
    }
}
