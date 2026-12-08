// The Mac's updater is Sparkle; Windows has none, so this class keeps the name and the shape and does the Windows thing: the package updates
// through the Microsoft Store when it came from there, and through its App Installer file when it didn't. The Windows calls are in `Platform/PackageUpdates.cs`.
namespace OpenGrind.App;

/// What the running program knows about the package it was installed from. Null (no facts) is an unpackaged build: one that runs from where it was built.
public sealed record PackageFacts(bool FromStore);

/// The updater. A package from the Microsoft Store is updated by the Store; the app's Update button opens the Store's page of updates.
/// Any other package (the download) takes its update from the App Installer file the signed pointer names (`apps.windows.update`), so the file can move without
/// a release: Windows checks it itself in the background (the file asks for that), and the banner's Update, the required screen's Update now and the recovery
/// screen ask at once. Nothing interrupts a session: a check on its own never closes the app.
///
/// It never starts in a build that isn't installed as a package, and, outside the Store, while the pointer names no address: an app with no address here offers
/// no update.
public sealed class SparkleUpdater : IUpdaterHook
{
    /// The update address the pointer this PC holds names, read from files only (no database).
    private readonly Func<string?> feed;
    private readonly PackageFacts? package;
    private bool running;

    public SparkleUpdater(Func<string?> feed, PackageFacts? package)
    {
        this.package = package;
        this.feed = feed;
    }

    /// Why the updater stays off, or null when it may start.
    public static string? Refusal(PackageFacts? package, string? feed)
    {
        if (package is null) return "a development build";
        // The Store brings its own updates, and needs no address from us.
        if (package.FromStore) return null;
        if (feed is null || !Uri.TryCreate(feed, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps || url.Host.Length == 0) return "the pointer names no update address";
        return null;
    }

    public void Start()
    {
        if (Refusal(package, feed()) is { } why)
        {
            Log.Notice($"updater: off ({why})");
            return;
        }
        running = true;
        Log.Notice(package!.FromStore ? "updater: the Microsoft Store updates this package" : "updater: this package updates from its App Installer file");
    }

    public bool CanUpdate => running;

    /// Whether the Store does the updating: the banner says so in its words.
    public bool FromStore => package?.FromStore == true;

    public void CheckNow()
    {
        if (!running) return;
#if !OG_PURE
        if (FromStore) _ = PackageUpdates.OpenStoreUpdates();
        else if (feed() is { } address && Uri.TryCreate(address, UriKind.Absolute, out var url)) _ = PackageUpdates.Install(url);
#endif
    }
}
