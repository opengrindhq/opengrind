namespace OpenGrind.App.Tests;

/// The loading states: the skeleton's sweep and the orb's breath keep their timing, and a session connecting says how far it has got from the
/// rows it really has.
public class LoadingStateTests
{
    [Fact]
    public void TheSweepCrossesOncePerPeriodEasedAtBothEnds()
    {
        Assert.Equal(-1, LoadingTiming.SweepPhase(0));
        Assert.True(Math.Abs(LoadingTiming.SweepPhase(LoadingTiming.Sweep / 2)) < 1e-9);
        Assert.True(LoadingTiming.SweepPhase(LoadingTiming.Sweep * 0.999) > 0.99);
        Assert.True(Math.Abs(LoadingTiming.SweepPhase(LoadingTiming.Sweep * 3.25) - LoadingTiming.SweepPhase(LoadingTiming.Sweep * 0.25)) < 1e-9);
        // Eased: slower near the ends than through the middle.
        var start = LoadingTiming.SweepPhase(0.05) - LoadingTiming.SweepPhase(0);
        var middle = LoadingTiming.SweepPhase(0.75) - LoadingTiming.SweepPhase(0.7);
        Assert.True(start < middle);
    }

    [Fact]
    public void TheOrbBreathesInAndOutOncePerBreath()
    {
        Assert.True(LoadingTiming.BreathLevel(0) < 1e-9);
        Assert.True(Math.Abs(LoadingTiming.BreathLevel(LoadingTiming.Breath / 2) - 1) < 1e-9);
        Assert.True(LoadingTiming.BreathLevel(LoadingTiming.Breath) < 1e-9);
    }

    [Fact]
    public void ConnectingCountsTheRowsThatApplyAtTheOneRunning()
    {
        List<ConnectingRow> rows =
        [
            new(ConnectingRow.KindType.Speech, new ConnectingRow.StateType.Skipped("Not needed in text mode")),
            new(ConnectingRow.KindType.Claude, new ConnectingRow.StateType.Running(), "OpenGrind plan"),
            new(ConnectingRow.KindType.Runner, new ConnectingRow.StateType.Pending()),
        ];
        Assert.Equal("Step 1 of 2 · OpenGrind plan", ConnectingRow.StepLine(rows));
        List<ConnectingRow> later =
        [
            new(ConnectingRow.KindType.Speech, new ConnectingRow.StateType.Done()),
            new(ConnectingRow.KindType.Claude, new ConnectingRow.StateType.Done()),
            new(ConnectingRow.KindType.Runner, new ConnectingRow.StateType.Running()),
        ];
        Assert.Equal("Step 3 of 3 · Code runner", ConnectingRow.StepLine(later));
        Assert.Null(ConnectingRow.StepLine([.. later.Select(r => new ConnectingRow(r.Kind, new ConnectingRow.StateType.Done()))]));
    }
}
