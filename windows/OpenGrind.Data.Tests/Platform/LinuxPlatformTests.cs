using OpenGrind.Data;

namespace OpenGrind.Data.Tests;

public class LinuxPlatformTests
{
    [Fact]
    public void ClientVersionUsesLinuxPlatformOnLinux()
    {
        var expected = OperatingSystem.IsLinux() ? "linux" : "windows";
        Assert.Equal(expected, ClientVersion.Platform);
        Assert.StartsWith($"{expected}/", ClientVersion.Header);
    }

    [Fact]
    public void PointerPayloadSelectsCurrentAppByOperatingSystem()
    {
        var winApp = new PointerPayload.App("1.0.0", "1.1.0");
        var linuxApp = new PointerPayload.App("1.2.0", "1.3.0", "https://downloads.example.invalid/linux-update.json");
        var payload = new PointerPayload
        {
            Schema = 1,
            Seq = 1,
            Data = "d",
            Expires = "2030-01-01T00:00:00Z",
            ApiBase = "https://api.example.invalid",
            ShardBase = "https://shards.example.invalid",
            Apps = new() { ["windows"] = winApp, ["linux"] = linuxApp },
        };
        Assert.Equal(linuxApp, payload.Linux);
        Assert.Equal(OperatingSystem.IsLinux() ? linuxApp : winApp, payload.CurrentApp);
    }

    [Fact]
    public void SyncClientUpdateStatusReadsLinuxEntryOnLinux()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "verifies Linux apps.linux selection");
        using var w = new World();
        var release = new World.Release(1, new() { ["core"] = w.Shard("core") })
        {
            Apps = new Dictionary<string, object?>
            {
                ["mac"] = new Dictionary<string, object?> { ["min"] = "1.0.0", ["latest"] = "1.0.0" },
                ["windows"] = new Dictionary<string, object?> { ["min"] = "1.0.0", ["latest"] = "1.0.0" },
                ["linux"] = new Dictionary<string, object?> { ["min"] = "2.0.0", ["latest"] = "2.1.0", ["notes"] = "Linux update" },
            },
        };
        w.Bundle(release);
        var file = new CatalogFile(w.Config());
        file.EnsureUsable();
        var client = new SyncClient(file, w.Fetcher, "1.5.0");
        Assert.Equal<SyncClient.UpdateStatus>(new SyncClient.UpdateStatus.Required("2.0.0", "Linux update"), client.GetUpdateStatus());
    }
}
