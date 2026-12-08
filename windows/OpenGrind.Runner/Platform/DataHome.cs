using System.Runtime.InteropServices;

namespace OpenGrind.Runner;

/// Where this PC's OpenGrind keeps what it makes: progress, settings, the log, the downloaded runtimes and speech models. No twin: the Mac has
/// one place, `~/Library/Application Support/OpenGrind`.
///
/// A program run from a folder, or installed by a zip, uses `%LocalAppData%\OpenGrind`. An installed MSIX package can't: Windows redirects what a packaged
/// program writes under `%LocalAppData%` into the package's own `LocalCache`, which the program sees as the real folder and every other program, the code
/// runner's sandboxed children included, never sees. So a package keeps everything in its `LocalState` folder, a real folder that is the package's own. It goes
/// when the package is uninstalled, as the redirected one would have.
public static unsafe partial class DataHome
{
    private static readonly Lazy<string> root = new(() =>
        Resolve(PackageFamilyName(), Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)));

    /// The folder for this launch's files: `%LocalAppData%\OpenGrind`, or the package's `LocalState` when there is a package.
    public static string Root => root.Value;

    internal static string Resolve(string? packageFamilyName, string localAppData) =>
        string.IsNullOrEmpty(packageFamilyName)
            ? Path.Combine(localAppData, "OpenGrind")
            : Path.Combine(localAppData, "Packages", packageFamilyName, "LocalState");

    /// This process's package family name, or null when it has no package identity (or isn't on Windows).
    private static string? PackageFamilyName()
    {
        if (!OperatingSystem.IsWindows()) return null;
        try
        {
            uint length = 0;
            // 122 (insufficient buffer) is the answer that says how long the name is; 15700 says there is no package.
            if (GetCurrentPackageFamilyName(ref length, null) != 122 || length == 0) return null;
            var buffer = new char[length];
            fixed (char* name = buffer) return GetCurrentPackageFamilyName(ref length, name) == 0 ? new string(buffer, 0, (int)length - 1) : null;
        }
        catch (Exception e) when (e is EntryPointNotFoundException or DllNotFoundException) { return null; }
    }

    [LibraryImport("kernel32.dll", EntryPoint = "GetCurrentPackageFamilyName")]
    private static partial int GetCurrentPackageFamilyName(ref uint packageFamilyNameLength, char* packageFamilyName);
}
