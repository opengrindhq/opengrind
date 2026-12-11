using OpenGrind.Core;
using OpenGrind.Session;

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

    [Fact]
    public void SpeechShowsItsPartsAndClockOnlyOnceItHasRunAWhile()
    {
        var running = new ConnectingRow(ConnectingRow.KindType.Speech, new ConnectingRow.StateType.Running());
        Assert.False(ConnectingRow.ShowsParts(running, 1.9));
        Assert.True(ConnectingRow.ShowsParts(running, ConnectingRow.PartsAfter));
        Assert.False(ConnectingRow.ShowsParts(new ConnectingRow(ConnectingRow.KindType.Speech, new ConnectingRow.StateType.Done()), 30));
        Assert.False(ConnectingRow.ShowsParts(new ConnectingRow(ConnectingRow.KindType.Claude, new ConnectingRow.StateType.Running()), 30));
        Assert.Equal("0:00", ConnectingRow.ElapsedText(0));
        Assert.Equal("0:07", ConnectingRow.ElapsedText(7.9));
        Assert.Equal("1:15", ConnectingRow.ElapsedText(75));
    }

    [Fact]
    public void SpeechPartsFollowTheirStepsAndLeaveOutSkippedOnes()
    {
        var progress = new PreparationProgress(IOMode.Voice);
        progress[PreparationProgress.StepKind.SpeechModels] = new PreparationProgress.StepState.Done("Parakeet");
        progress[PreparationProgress.StepKind.Voice] = new PreparationProgress.StepState.Running(null);
        progress[PreparationProgress.StepKind.Phrases] = new PreparationProgress.StepState.Running(0.425);
        var parts = ConnectingRow.SpeechParts(progress);
        Assert.Equal(
            [PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases, PreparationProgress.StepKind.Microphone],
            parts.Select(p => p.Step));
        Assert.Equal(
            [new ConnectingRow.StateType.Done(), new ConnectingRow.StateType.Running(), new ConnectingRow.StateType.Running(), new ConnectingRow.StateType.Pending()],
            parts.Select(p => p.State));
        Assert.Equal([null, null, 42, null], parts.Select(p => p.Percent));
        Assert.Equal("Loading the speech models", parts[0].Title);
        progress[PreparationProgress.StepKind.Voice] = new PreparationProgress.StepState.Skipped("Supplied");
        Assert.Equal(
            [PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Phrases, PreparationProgress.StepKind.Microphone],
            ConnectingRow.SpeechParts(progress).Select(p => p.Step));
        Assert.Empty(ConnectingRow.SpeechParts(new PreparationProgress(IOMode.Text)));
    }
}
