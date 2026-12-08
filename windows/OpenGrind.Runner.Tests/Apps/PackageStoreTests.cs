using System.Security.Cryptography;
using System.Text;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

public class PackageStoreTests
{
    /// Two jars of made-up bytes, served by a stand-in for the registry that counts its fetches.
    internal sealed class Registry
    {
        private readonly Dictionary<string, byte[]> files;
        private readonly Lock gate = new();
        private readonly List<string> fetches = [];
        private readonly string directory = Path.Combine(Path.GetTempPath(), "opengrind-registry-" + Guid.NewGuid().ToString("N"));

        public Registry(Dictionary<string, byte[]> files)
        {
            this.files = files;
            Directory.CreateDirectory(directory);
        }

        public List<string> Fetches { get { lock (gate) return [.. fetches]; } }

        public async Task<string> Fetch(Uri url, CancellationToken cancellationToken)
        {
            var name = url.Segments[^1];
            lock (gate) fetches.Add(name);
            await Task.Delay(20, cancellationToken);
            if (!files.TryGetValue(name, out var data)) throw new HttpRequestException("not found");
            var file = Path.Combine(directory, Guid.NewGuid().ToString("N"));
            await File.WriteAllBytesAsync(file, data, cancellationToken);
            return file;
        }
    }

    internal static Stack.Package Package(string file, byte[] data) => new()
    {
        Name = file, Version = "1", File = file, Size = data.Length, Sha256 = Convert.ToHexStringLower(SHA256.HashData(data)),
        Upstream = $"https://registry.test/{file}",
    };

    private static readonly byte[] One = Encoding.UTF8.GetBytes("first jar"), Two = Encoding.UTF8.GetBytes("second jar, longer");
    private static readonly Stack TheStack = StackTests.Stack(packages: [Package("a-1.jar", One), Package("b-1.jar", Two)]);

    private static PackageStore Store(Registry registry) =>
        new(Path.Combine(Path.GetTempPath(), "opengrind-packages-" + Guid.NewGuid().ToString("N")), registry.Fetch);

    [Fact]
    public async Task FetchesChecksAndUnpacksOnce()
    {
        var registry = new Registry(new() { ["a-1.jar"] = One, ["b-1.jar"] = Two });
        var store = Store(registry);
        Assert.Equal(new PackageState.Missing(One.Length + Two.Length), store.State(TheStack));
        var heard = new List<PackageState>();
        var folder = await store.Provide(TheStack, state => { lock (heard) heard.Add(state); });
        Assert.Equal(One, File.ReadAllBytes(Path.Combine(folder, "jars", "a-1.jar")));
        Assert.Equal(Two, File.ReadAllBytes(Path.Combine(folder, "jars", "b-1.jar")));
        Assert.Equal(new PackageState.Ready(folder), store.State(TheStack));
        long total = One.Length + Two.Length;
        Assert.Contains(new PackageState.Downloading(total, total), heard);
        Assert.Equal(new PackageState.Ready(folder), heard[^1]);
        // Asked again, nothing is fetched.
        await store.Provide(TheStack);
        Assert.Equal(["a-1.jar", "b-1.jar"], registry.Fetches.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task CallersAtOnceShareOneFetch()
    {
        var registry = new Registry(new() { ["a-1.jar"] = One, ["b-1.jar"] = Two });
        var store = Store(registry);
        var both = await Task.WhenAll(store.Provide(TheStack), store.Provide(TheStack));
        Assert.Equal(both[0], both[1]);
        Assert.Equal(["a-1.jar", "b-1.jar"], registry.Fetches.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AFileThatDoesntMatchIsRefused()
    {
        var registry = new Registry(new() { ["a-1.jar"] = One, ["b-1.jar"] = Encoding.UTF8.GetBytes("not the pinned bytes") });
        var store = Store(registry);
        await Assert.ThrowsAnyAsync<Exception>(() => store.Provide(TheStack));
        Assert.Null(store.ReadyFolder(TheStack));
        var failed = Assert.IsType<PackageState.Failed>(store.State(TheStack));
        Assert.Contains("b-1.jar", failed.Reason);
        // Three tries, then it gives up.
        Assert.Equal(3, registry.Fetches.Count(f => f == "b-1.jar"));
    }

    [Fact]
    public async Task ANewListKeepsTheFilesItShares()
    {
        var third = Encoding.UTF8.GetBytes("third");
        var registry = new Registry(new() { ["a-1.jar"] = One, ["b-1.jar"] = Two, ["c-1.jar"] = third });
        var store = Store(registry);
        await store.Provide(TheStack);
        var next = StackTests.Stack(packages: [Package("a-1.jar", One), Package("c-1.jar", third)]);
        var folder = await store.Provide(next);
        Assert.NotEqual(store.FolderFor(TheStack), folder);
        Assert.Equal(["a-1.jar", "b-1.jar", "c-1.jar"], registry.Fetches.Order(StringComparer.Ordinal));
    }
}
