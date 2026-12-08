using OpenGrind.App;

namespace OpenGrind.App.Tests;

/// Twin of mac/Tests/OpenGrindAppTests/UpdaterTests.swift. When the updater may start: a package, and, outside the Store, an address the
/// pointer names.
public class UpdaterTests
{
    private static readonly PackageFacts Download = new(FromStore: false);
    private static readonly PackageFacts FromTheStore = new(FromStore: true);
    private const string Feed = "https://downloads.example.invalid/windows/OpenGrind.appinstaller";

    [Fact]
    public void APackageWithAFeedStarts()
    {
        Assert.Null(SparkleUpdater.Refusal(Download, Feed));
    }

    [Fact]
    public void ADevelopmentBuildNeverStarts()
    {
        Assert.NotNull(SparkleUpdater.Refusal(null, Feed));
        Assert.NotNull(SparkleUpdater.Refusal(null, null));
    }

    [Fact]
    public void TheStoreUpdatesItsOwnPackageAndNeedsNoAddress()
    {
        Assert.Null(SparkleUpdater.Refusal(FromTheStore, null));
        Assert.Null(SparkleUpdater.Refusal(FromTheStore, Feed));
    }

    [Fact]
    public void NoAddressOrNotHTTPSNoUpdater()
    {
        Assert.NotNull(SparkleUpdater.Refusal(Download, null));
        Assert.NotNull(SparkleUpdater.Refusal(Download, "http://downloads.example.invalid/windows/OpenGrind.appinstaller"));
        Assert.NotNull(SparkleUpdater.Refusal(Download, "not a url"));
        Assert.NotNull(SparkleUpdater.Refusal(Download, "file:///C:/OpenGrind.appinstaller"));
    }

    [Fact]
    public void AnUpdaterThatNeverStartedOffersNothing()
    {
        var updater = new SparkleUpdater(() => null, Download);
        updater.Start();
        Assert.False(updater.CanUpdate);
        updater.CheckNow();
    }

    [Fact]
    public void AnUpdaterThatStartedCanUpdate()
    {
        var updater = new SparkleUpdater(() => Feed, Download);
        updater.Start();
        Assert.True(updater.CanUpdate);
        Assert.False(updater.FromStore);
        var store = new SparkleUpdater(() => null, FromTheStore);
        store.Start();
        Assert.True(store.CanUpdate);
        Assert.True(store.FromStore);
    }
}
