namespace OpenGrind.Session.Tests;

/// Speech idle release.
public sealed class SpeechIdleReleaseTests
{
    private int releases;

    private SpeechIdleRelease Idle(TimeSpan? after = null)
    {
        var idle = new SpeechIdleRelease(after ?? TimeSpan.FromMilliseconds(20));
        idle.SetRelease(() => Interlocked.Increment(ref releases));
        return idle;
    }

    private int Releases => Volatile.Read(ref releases);

    [Fact]
    public async Task ReleasesOnceTheLastHoldGoes()
    {
        var idle = Idle();
        var first = idle.Hold();
        var second = idle.Hold();
        first.Release();
        await FixtureWaiting.Settle(80);
        Assert.Equal(0, Releases);
        Assert.False(idle.IsIdle);
        second.Release();
        await FixtureWaiting.Eventually("the release", () => Releases == 1);
        Assert.True(idle.IsIdle);
    }

    [Fact]
    public async Task ANewHoldStopsAPendingRelease()
    {
        var idle = Idle();
        idle.Hold().Release();
        var again = idle.Hold();
        await FixtureWaiting.Settle(80);
        Assert.Equal(0, Releases);
        again.Release();
    }

    [Fact]
    public async Task AHoldReleasedTwiceCountsOnce()
    {
        var idle = Idle();
        var first = idle.Hold();
        var second = idle.Hold();
        first.Release();
        first.Release();
        await FixtureWaiting.Settle(80);
        Assert.Equal(0, Releases);
        second.Release();
        await FixtureWaiting.Eventually("the release", () => Releases == 1);
        Assert.True(idle.IsIdle);
    }

    [Fact]
    public async Task ATouchWithoutAHoldStartsTheClock()
    {
        var idle = Idle();
        idle.Touch();
        await FixtureWaiting.Eventually("the release", () => Releases == 1);
        Assert.True(idle.IsIdle);
    }

    [Fact]
    public async Task ATouchWhileHeldChangesNothing()
    {
        var idle = Idle();
        var hold = idle.Hold();
        idle.Touch();
        await FixtureWaiting.Settle(80);
        Assert.Equal(0, Releases);
        hold.Release();
    }

    [Fact]
    public async Task NothingIsReleasedBeforeTheDelay()
    {
        var idle = Idle(TimeSpan.FromSeconds(60));
        idle.Touch();
        await FixtureWaiting.Settle(80);
        Assert.Equal(0, Releases);
    }
}
