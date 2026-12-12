using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Push-to-talk through the microphone gate: shut until held, the held turn's own ending let
/// through after the release, mute over both (`MicrophoneGate`).
public sealed class PushToTalkGateTests : IDisposable
{
    private readonly FakeSpeechInput inner = new();
    private readonly ManualClock clock = new(now: 10);
    private readonly MicrophoneGate gate;
    private readonly Collector<SpeechInputEvent> collected;

    public PushToTalkGateTests()
    {
        gate = new MicrophoneGate(inner, clock);
        collected = new Collector<SpeechInputEvent>(gate.Events);
    }

    public void Dispose()
    {
        collected.Dispose();
        gate.Dispose();
    }

    /// What reached the engine, the level meter's readings left out.
    private List<SpeechInputEvent> Heard => collected.Elements.Where(e => e is not SpeechInputEvent.Level).ToList();

    [Fact]
    public async Task NothingCountsUntilTheKeyIsHeld()
    {
        await gate.SetPushToTalk(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        inner.Send(new SpeechInputEvent.Paused(2));
        inner.Send(new SpeechInputEvent.Transcript("Some five.", 1, 2));
        inner.Send(new SpeechInputEvent.RoomMeasured(new RoomMeasurement(RoomMeasurement.OutcomeType.Measured, 2, -60, -55, 0, 10, -50)));
        await FixtureWaiting.Eventually(() => Heard.Count == 1);
        await FixtureWaiting.Settle(); // quiet: nothing but the room measurement passes
        Assert.Equal([true], Heard.Select(e => e is SpeechInputEvent.RoomMeasured)); // only the room measurement passes

        await gate.SetTalkHeld(true);
        Assert.Equal(["commit"], inner.CallLog); // pressing discards what was heard before
        inner.Send(new SpeechInputEvent.SpeechStarted(11));
        await FixtureWaiting.Eventually(() => collected.Elements.Contains(new SpeechInputEvent.SpeechStarted(11)));
    }

    /// The engine holds the first line for the room measurement only if the ears behind the gate make one.
    [Fact]
    public void TheGateSaysWhetherTheEarsMeasureTheRoom()
    {
        Assert.False(gate.MeasuresRoom);
        using var measuring = new MicrophoneGate(new FakeSpeechInput(measuresRoom: true), clock);
        Assert.True(measuring.MeasuresRoom);
    }

    [Fact]
    public async Task ReleaseEndsTheSpeechAndLetsItsTurnFinish()
    {
        await gate.SetPushToTalk(true);
        await gate.SetTalkHeld(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(11));
        inner.Send(new SpeechInputEvent.Partial("so the", 11.2));
        await FixtureWaiting.Eventually(() => Heard.Count == 2);
        await gate.SetTalkHeld(false);
        Assert.Equal(["commit", "endSpeech"], inner.CallLog);
        // The ears' forced pause and the turn's analysis come through; new speech doesn't.
        inner.Send(new SpeechInputEvent.Paused(11.5));
        inner.Send(new SpeechInputEvent.TurnScore(0.4, 11.5));
        inner.Send(new SpeechInputEvent.Evidence(new SpeechEvidence(0.5, 0.4, 1, 1, 30)));
        inner.Send(new SpeechInputEvent.Partial("so the answer", 11.6));
        inner.Send(new SpeechInputEvent.Transcript("So the answer.", 11, 11.5));
        inner.Send(new SpeechInputEvent.SpeechStarted(12));
        inner.Send(new SpeechInputEvent.Paused(13));
        await FixtureWaiting.Eventually(() => collected.Elements.Contains(new SpeechInputEvent.Transcript("So the answer.", 11, 11.5)));
        await FixtureWaiting.Settle(); // quiet: no event after the transcript
        var kinds = Heard.Select(e => e.GetType().Name).ToList();
        Assert.Equal(["SpeechStarted", "Partial", "Paused", "TurnScore", "Evidence", "Transcript"], kinds);
    }

    [Fact]
    public async Task MuteWinsOverAHeldKey()
    {
        await gate.SetPushToTalk(true);
        await gate.SetTalkHeld(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(11));
        await FixtureWaiting.Eventually(() => Heard.Count == 1);
        await gate.SetMuted(true);
        Assert.Equal(["commit", "endSpeech"], inner.CallLog); // the held turn ends on its own words, as at a release
        await FixtureWaiting.Eventually(() => collected.Elements.Count > 0 && collected.Elements[^1] == new SpeechInputEvent.Level(0));
        await gate.SetTalkHeld(false);
        Assert.Equal(["commit", "endSpeech"], inner.CallLog); // already shut: the release changes nothing
        await gate.SetTalkHeld(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(14));
        await FixtureWaiting.Settle(); // quiet: nothing heard while muted passes
        Assert.DoesNotContain(new SpeechInputEvent.SpeechStarted(14), collected.Elements);
        await gate.SetMuted(false);
        Assert.Equal("commit", inner.CallLog[^1]); // unmuted with the key still down: open again
    }

    [Fact]
    public async Task TurningItOffOpensTheGate()
    {
        await gate.SetPushToTalk(true);
        await gate.SetPushToTalk(false);
        inner.Send(new SpeechInputEvent.SpeechStarted(11));
        await FixtureWaiting.Eventually(() => collected.Elements.Contains(new SpeechInputEvent.SpeechStarted(11)));
    }
}
