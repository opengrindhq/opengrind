namespace OpenGrind.Data.Tests;

/// The updater's feed is the address the held pointer names, read from files only, before any database opens.
public class UpdateAddressTests
{
    private static World.Release Release(World w, int seq, string? update) =>
        new(seq, new Dictionary<string, byte[]>
        {
            ["core"] = w.Core(SyncTests.Questions),
            ["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache" }),
            ["content-06"] = w.Content(6, new() { [70] = "lis" }),
            ["evidence"] = w.EvidenceFull([(5, 10)]),
            ["lists"] = w.Shard("lists"), ["loops"] = w.Shard("loops"), ["feed"] = w.Shard("feed"),
        }) { Update = update };

    [Fact]
    public void TestTheBundledPointerNamesTheFeedWithNoDatabase()
    {
        using var w = new World();
        w.Bundle(Release(w, 1, "https://downloads.example.invalid/appcast.xml"));
        var config = w.Config();
        Assert.False(File.Exists(config.File), "no catalog.db was made");
        Assert.Equal("https://downloads.example.invalid/appcast.xml", config.HeldPointer()?.Payload.Windows?.Update);
        Assert.False(File.Exists(config.File));
    }

    [Fact]
    public void TestAPointerWithNoAddressOffersNoFeed()
    {
        using var w = new World();
        w.Bundle(Release(w, 1, null));
        Assert.NotNull(w.Config().HeldPointer());
        Assert.Null(w.Config().HeldPointer()?.Payload.Windows?.Update);
        Assert.True(w.Config(bundled: false).HeldPointer() is null, "no bundle and no sync: no pointer at all");
    }

    [Fact]
    public async Task TestASyncedPointerMovesTheFeedWithoutARelease()
    {
        using var w = new World();
        w.Bundle(Release(w, 1, "https://old.example.invalid/appcast.xml"));
        w.Publish(Release(w, 2, "https://new.example.invalid/appcast.xml"));
        var (client, file) = w.Client();
        file.EnsureUsable();
        await client.Sync();
        Assert.Equal(2, w.Config().HeldPointer()?.Payload.Seq);
        Assert.Equal("https://new.example.invalid/appcast.xml", w.Config().HeldPointer()?.Payload.Windows?.Update);
        Assert.Equal(w.Config().HeldPointer(), client.CurrentPointer());
    }
}
