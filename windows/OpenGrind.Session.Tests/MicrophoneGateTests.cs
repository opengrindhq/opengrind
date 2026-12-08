using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// Microphone gate.
public sealed class MicrophoneGateTests : IDisposable
{
    private readonly FakeSpeechInput inner = new();
    private readonly ManualClock clock = new(now: 10);
    private readonly MicrophoneGate gate;
    private readonly Collector<SpeechInputEvent> collected;

    public MicrophoneGateTests()
    {
        gate = new MicrophoneGate(inner, clock);
        collected = new Collector<SpeechInputEvent>(gate.Events);
    }

    public void Dispose()
    {
        collected.Dispose();
        gate.Dispose();
    }

    private Task WaitFor(int count) => FixtureWaiting.Eventually($"{count} events", () => collected.Elements.Count >= count);

    [Fact]
    public async Task ForwardsEverythingWhileUnmuted()
    {
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        inner.Send(new SpeechInputEvent.Partial("so I", 1.2));
        inner.Send(new SpeechInputEvent.Paused(2));
        inner.Send(new SpeechInputEvent.TurnScore(0.9, 2));
        inner.Send(new SpeechInputEvent.Transcript("So I would sort.", 1, 2));
        await WaitFor(5);
        Assert.Equal(
        [
            new SpeechInputEvent.SpeechStarted(1), new SpeechInputEvent.Partial("so I", 1.2), new SpeechInputEvent.Paused(2),
            new SpeechInputEvent.TurnScore(0.9, 2), new SpeechInputEvent.Transcript("So I would sort.", 1, 2),
        ], collected.Elements);
    }

    [Fact]
    public async Task MutingMidSentenceEndsTheTurnNow()
    {
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        inner.Send(new SpeechInputEvent.Partial("so I would", 1.5));
        await WaitFor(2);
        await gate.SetMuted(true);
        Assert.True(gate.IsMuted);
        await WaitFor(4);
        // A pause at the mute, and the meter drops.
        Assert.Equal([new SpeechInputEvent.Paused(10), new SpeechInputEvent.Level(0)], collected.Elements.TakeLast(2));

        // What they say while muted never reaches the engine; problems still do.
        inner.Send(new SpeechInputEvent.Partial("so I would sort it, sorry, the dog", 3));
        inner.Send(new SpeechInputEvent.Paused(4));
        inner.Send(new SpeechInputEvent.Transcript("So I would sort it. Sorry, the dog.", 1, 4));
        inner.Send(new SpeechInputEvent.Level(0.8f));
        inner.Send(new SpeechInputEvent.Problem("The microphone was disconnected."));
        await WaitFor(5);
        await FixtureWaiting.Settle(); // quiet: no event after the five
        Assert.Equal(5, collected.Elements.Count);
        Assert.Equal(new SpeechInputEvent.Problem("The microphone was disconnected."), collected.Elements[^1]);
    }

    [Fact]
    public async Task MutingBetweenTurnsAddsNoPause()
    {
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        inner.Send(new SpeechInputEvent.Paused(2));
        await WaitFor(2);
        await gate.SetMuted(true);
        await gate.SetMuted(true); // no change, no events
        await WaitFor(3);
        await FixtureWaiting.Settle(); // quiet: muting twice sends nothing more
        Assert.Equal([new SpeechInputEvent.SpeechStarted(1), new SpeechInputEvent.Paused(2), new SpeechInputEvent.Level(0)], collected.Elements);
    }

    [Fact]
    public async Task UnmutingDiscardsWhatWasHeardWhileMuted()
    {
        await gate.SetMuted(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(3));
        await FixtureWaiting.Settle(); // quiet: nothing is committed while muted
        Assert.DoesNotContain("commit", inner.CallLog);
        await gate.SetMuted(false);
        Assert.False(gate.IsMuted);
        Assert.Equal(["commit"], inner.CallLog); // the ears drop the muted audio
        inner.Send(new SpeechInputEvent.SpeechStarted(12));
        await FixtureWaiting.Eventually("forwarded again", () => collected.Elements.Contains(new SpeechInputEvent.SpeechStarted(12)));
        Assert.DoesNotContain(new SpeechInputEvent.SpeechStarted(3), collected.Elements);
    }

    [Fact]
    public async Task PassesEngineCommandsThrough()
    {
        await gate.Start();
        await gate.CommitTurn();
        await gate.SetInterviewerSpeaking(true);
        await gate.SetVocabulary(["nums", "k"]);
        await gate.SetMuted(true);
        await gate.CommitTurn(); // the engine ending a turn while muted still reaches the ears
        await gate.Stop();
        Assert.Equal(["start", "commit", "speaking:true", "vocabulary:2", "commit", "stop"], inner.CallLog);
    }

    [Fact]
    public async Task TheEngineEndsAMutedTurnAndStaysQuiet()
    {
        // Through a real engine: mute mid-sentence, and the turn ends on the low-score silence
        // threshold with the partial text, rather than hanging open.
        var talker = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response("Hi, the problem is on your screen."), new ScriptedChatModel.Response("Okay, keep going.")],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var settings = new EngineSettings();
        settings.ThinkerSchedule.Enabled = false;
        var engineClock = new ManualClock();
        var ears = new FakeSpeechInput();
        using var gate = new MicrophoneGate(ears, engineClock);
        var engine = new InterviewEngine(
            new InterviewConfig(Fixtures.Dossier(), mode: IOMode.Voice),
            new EngineDependencies(talker, talker, speechInput: gate, speechOutput: new RecordingSpeechOutput(), clock: engineClock),
            starterCode: "", settings: settings);
        await engine.Start();
        await FixtureWaiting.Eventually("intro said", async () => (await engine.CurrentSnapshot()).Phase == Phase.Clarify);

        ears.Send(new SpeechInputEvent.SpeechStarted(engineClock.Now));
        ears.Send(new SpeechInputEvent.Partial("can the list be", engineClock.Now + 0.5));
        await FixtureWaiting.Eventually("turn open", async () => (await engine.CurrentSnapshot()).CandidateSpeaking);
        await gate.SetMuted(true);
        await FixtureWaiting.Eventually("turn paused", async () => !(await engine.CurrentSnapshot()).CandidateSpeaking);
        for (var i = 0; i < 12; i++)
        {
            engineClock.Advance(0.25);
            await FixtureWaiting.Settle(5);
        }
        await FixtureWaiting.Eventually("the partial became a turn", async () =>
            (await engine.CurrentSnapshot()).Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "can the list be"));
        await engine.End();
    }
}

/// Interview phrases.
public class InterviewPhrasesTests
{
    [Fact]
    public async Task MatchesWhatTheEngineAsksTheMouthToPrepare()
    {
        var mouth = new RecordingSpeechOutput();
        var talker = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response("Hello.")],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var config = new InterviewSetup(Fixtures.Dossier(), mode: IOMode.TextInVoiceOut).EngineConfig;
        var settings = new OpenGrindSettings { TurnTaking = TurnTakingSensitivity.Snappy };
        var engineSettings = settings.EngineSettings();
        var engine = new InterviewEngine(
            config, new EngineDependencies(talker, talker, speechOutput: mouth), starterCode: "", settings: engineSettings);
        await engine.Start();
        await FixtureWaiting.Eventually("prepare called", () => mouth.Prepared is not null);
        Assert.Equal(InterviewPhrases.Phrases(config, engineSettings), mouth.Prepared);
        var phrases = InterviewPhrases.Phrases(config, engineSettings);
        Assert.True(phrases.Contains("Okay.") && phrases.Contains("I see."));
        Assert.Contains("No, it has at least one element.", phrases);
        Assert.Equal(phrases.Count, phrases.ToHashSet().Count);
        await engine.End();
    }
}
