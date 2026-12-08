namespace OpenGrind.Session.Tests;

/// A folder that goes away with the test (`TemporaryDirectory` on the Mac).
public sealed class Scratch : IDisposable
{
    public string Url { get; }

    public Scratch()
    {
        Url = Path.Combine(Path.GetTempPath(), $"opengrind-session-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        Directory.CreateDirectory(Url);
    }

    ~Scratch() { Remove(); }

    public void Dispose()
    {
        Remove();
        GC.SuppressFinalize(this);
    }

    private void Remove()
    {
        try { Directory.Delete(Url, recursive: true); } catch { }
    }

    public string File(string name) => Path.Combine(Url, name);
}

/// What Swift's `==` gives progress for free: marks and lists compared by what they hold.
public static class ProgressSame
{
    public static bool Marks(Dictionary<string, LocalProgress.Mark> a, Dictionary<string, LocalProgress.Mark> b) =>
        a.Count == b.Count && a.All(pair => b.TryGetValue(pair.Key, out var other) && pair.Value == other);

    public static bool Lists(List<OpenGrind.Dossier.CatalogLists.List> a, List<OpenGrind.Dossier.CatalogLists.List> b) =>
        a.Count == b.Count && a.Zip(b).All(pair => CatalogListsCopy.Same(pair.First, pair.Second));
}
