using System.Diagnostics;

namespace OpenGrind.Runner;

/// A folder that stands for another: how an Express run's project reaches the stack's node_modules. No twin: the Mac makes a
/// symbolic link. Windows lets only an administrator or Developer Mode make one, so here it is a directory junction, which anyone may
/// make and the AppContainer follows into the granted package folder.
internal static class Links
{
    public static void Directory(string link, string target)
    {
        if (!OperatingSystem.IsWindows())
        {
            System.IO.Directory.CreateSymbolicLink(link, target);
            return;
        }
        var cmd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");
        var start = new ProcessStartInfo(cmd) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in new[] { "/d", "/c", "mklink", "/J", link, target }) start.ArgumentList.Add(argument);
        using var process = Process.Start(start) ?? throw new IOException("couldn't start cmd.exe for mklink");
        var error = process.StandardError.ReadToEnd();
        process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0 || !System.IO.Directory.Exists(link)) throw new IOException($"couldn't link node_modules: {error.Trim()}");
    }
}
