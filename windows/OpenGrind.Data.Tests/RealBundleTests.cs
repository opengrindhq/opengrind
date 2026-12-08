using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Data.Tests;

/// The Publisher's real output (`scripts/bundle-shards.sh`) through the app's first-launch path: signature against the keys in
/// formats/server.json, every shard, search. Read from the Mac's bundle folder, the one copy; skipped when there is none.
public class RealBundleTests
{
    private static string Here([CallerFilePath] string path = "") => path;
    public static readonly string Root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", ".."));
    public static readonly string Shards = Path.Combine(Root, "mac", "Sources", "OpenGrindData", "Resources", "Shards");

    [Fact]
    public void TestTheBundledShardsBuildACatalogThatSearchesAndReadsPages()
    {
        if (!File.Exists(Path.Combine(Shards, "latest.json")))
        {
            // Under OPENGRIND_NO_SKIPS=1 (jobs/local/local.sh check, which makes the bundle first) a missing bundle fails.
            if (Environment.GetEnvironmentVariable("OPENGRIND_NO_SKIPS") == "1") Assert.Fail("no bundle: run mac/scripts/bundle-shards.sh");
            Console.Error.WriteLine("SKIPPED: the tests that need the bundled shards, for want of them. Run mac/scripts/bundle-shards.sh to make them.");
            Assert.Skip("no bundle: run mac/scripts/bundle-shards.sh");
        }
        var server = Expect.Unwrap(ServerConfig.Decode(File.ReadAllBytes(Path.Combine(Root, "formats", "server.json"))));
        using var scratch = new Scratch();
        var config = new CatalogConfig(scratch.Url, server, CatalogSchema.Bundled(), ShardRules.Bundled(), new BundledShards(Shards));
        var file = new CatalogFile(config);
        var started = Stopwatch.StartNew();
        var seq = file.EnsureUsable();
        var elapsed = started.Elapsed;
        Assert.True(seq is not null, "the bundled pointer verifies against the pinned keys");
        Console.WriteLine($"first-launch rebuild from the real bundle: {elapsed}");
        var r = file.OpenReader(null);
        var questions = r.Database.ScalarInt("SELECT count(*) FROM question");
        Assert.True(questions > 4_000);
        Assert.Equal(questions, r.Database.ScalarInt("SELECT count(*) FROM question_page"));  // every question has its page
        Assert.True(r.Database.ScalarInt("SELECT count(*) FROM company") > 1_000);
        // Every shard the bundle's own pointer names that the app keeps: the count changes with the catalog, so it is read, not written here.
        var pointer = Expect.Unwrap(config.Bundled?.Pointer(config.Verifier));
        Assert.Equal(pointer.Payload.Shards.Keys.Count(k => config.Rules.RuleFor(k) is not null), r.Database.ScalarInt("SELECT count(*) FROM shard_state"));
        var hits = r.Database.Query("SELECT q.id FROM question q WHERE q.rid IN (SELECT rowid FROM question_fts WHERE question_fts MATCH 'longest* sub*')");
        Assert.True(hits.Any(h => h[0].TextValue?.Contains("subsequence") == true), string.Join(", ", hits.Select(h => h[0].TextValue)));
        // A page is JSON that names its question, with no hidden tests in it.
        var page = Expect.Unwrap(r.Database.Scalar("SELECT p.page FROM question_page p JOIN question q ON q.rid = p.rid WHERE q.id = 'two-sum'").BlobValue);
        using var document = JsonDocument.Parse(page);
        var root = document.RootElement;
        Assert.Equal(JsonValueKind.Object, root.ValueKind);
        Assert.Equal("two-sum", root.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String ? id.GetString() : null);
        Assert.False(root.TryGetProperty("tests", out var tests) && tests.ValueKind == JsonValueKind.Object && tests.TryGetProperty("hidden", out _));
        Assert.True(page.Length < 200_000);
        var size = new FileInfo(config.File).Length;
        Console.WriteLine($"catalog.db: {size / 1_048_576} MB, {questions} questions");
        Assert.Null(r.Database.QuickCheck());
    }
}
