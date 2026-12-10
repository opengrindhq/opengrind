using System.Diagnostics;

namespace OpenGrind.App;

/// The Linux half of the updater: identifies packaged AppImage/bundle installs versus unpackaged dev builds,
/// and opens update links via `xdg-open` (Milestone 5 upgrades `Install` to in-place Ed25519-verified AppImage/tarball updates).
public static class PackageUpdates
{
    /// What this program was installed from, or null when running unpackaged from a build tree.
    public static PackageFacts? Facts() =>
        FactsFromEnvironment(
            Environment.GetEnvironmentVariable("APPIMAGE"),
            Environment.GetEnvironmentVariable("OPENGRIND_PACKAGED"));

    internal static PackageFacts? FactsFromEnvironment(string? appImage, string? packagedFlag) =>
        !string.IsNullOrWhiteSpace(appImage) || string.Equals(packagedFlag, "1", StringComparison.Ordinal)
            ? new PackageFacts(FromStore: false)
            : null;

    /// Linux has no Microsoft Store; opens the download page when invoked.
    public static Task OpenStoreUpdates() => OpenUrl(new Uri("https://opengrind.dev"));

    /// Opens the update address in the default desktop browser until the signed Linux self-updater lands in Milestone 5.
    public static Task Install(Uri address) => OpenUrl(address);

    /// Opens an http/https URI in the user's browser via `xdg-open` without invoking a shell.
    public static Task OpenUrl(Uri address)
    {
        TryOpenUrl(address);
        return Task.CompletedTask;
    }

    /// Launches an http/https URI via `xdg-open` and returns true if the process started.
    public static bool TryOpenUrl(Uri address)
    {
        if (address.Scheme is not ("https" or "http")) return false;
        try
        {
            var psi = new ProcessStartInfo("xdg-open")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add(address.AbsoluteUri);
            return Process.Start(psi) is not null;
        }
        catch (Exception e)
        {
            Log.Error($"updater: couldn't open URL: {e.Message}");
            return false;
        }
    }
}
