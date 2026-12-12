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
    public async Task MutingMidSentenceEndsTheTurnOnItsOwnWords()
    {
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        inner.Send(new SpeechInputEvent.Partial("so I would", 1.5));
        await WaitFor(2);
        await gate.SetMuted(true);
        Assert.True(gate.IsMuted);
        Assert.Equal(["endSpeech"], inner.CallLog); // the ears end the speech now, as a push-to-talk release
        await WaitFor(3);
        Assert.Equal(new SpeechInputEvent.Level(0), collected.Elements[^1]); // the meter drops

        // The ended turn's pause, score, evidence and clean transcript come through; its tail
        // partial and what they say while muted don't. Problems always do.
        inner.Send(new SpeechInputEvent.Paused(1.8));
        inner.Send(new SpeechInputEvent.Partial("so I would sort", 1.9));
        inner.Send(new SpeechInputEvent.TurnScore(0.3, 1.8));
        inner.Send(new SpeechInputEvent.Evidence(new SpeechEvidence(0.8, 0.7, 1, 1, 30)));
        inner.Send(new SpeechInputEvent.Transcript("So I would sort.", 1, 1.8));
        inner.Send(new SpeechInputEvent.SpeechStarted(3));
        inner.Send(new SpeechInputEvent.Partial("sorry, the dog", 3.5));
        inner.Send(new SpeechInputEvent.Paused(4));
        inner.Send(new SpeechInputEvent.Transcript("Sorry, the dog.", 3, 4));
        inner.Send(new SpeechInputEvent.Level(0.8f));
        inner.Send(new SpeechInputEvent.Problem("The microphone was disconnected."));
        await WaitFor(8);
        await FixtureWaiting.Settle(); // quiet: no event after the eight
        Assert.Equal(
            ["SpeechStarted", "Partial", "Level", "Paused", "TurnScore", "Evidence", "Transcript", "Problem"],
            collected.Elements.Select(e => e.GetType().Name));
    }

    [Fact]
    public async Task TalkingWhileMutedIsReportedOnceASecond()
    {
        using var reports = new Collector<double>(gate.SpeechWhileMuted);
        await gate.SetMuted(true);
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        await FixtureWaiting.Eventually(() => reports.Elements.SequenceEqual([10.0]));
        inner.Send(new SpeechInputEvent.Partial("so", 1.2));
        await FixtureWaiting.Settle(); // quiet: the partial is under a second after the first report
        clock.Advance(0.5);
        inner.Send(new SpeechInputEvent.Partial("so the", 1.7));
        await FixtureWaiting.Settle(); // quiet: under a second since the last report
        Assert.Equal([10.0], reports.Elements);
        clock.Advance(0.5);
        inner.Send(new SpeechInputEvent.Partial("so the answer", 2.2));
        await FixtureWaiting.Eventually(() => reports.Elements.SequenceEqual([10.0, 11.0]));
        clock.Advance(2);
        inner.Send(new SpeechInputEvent.Level(0.9f));
        inner.Send(new SpeechInputEvent.Problem("x"));
        await FixtureWaiting.Settle(); // quiet: a level or a problem isn't talking
        Assert.Equal([10.0, 11.0], reports.Elements);
        await gate.SetMuted(false);
        inner.Send(new SpeechInputEvent.SpeechStarted(5));
        await FixtureWaiting.Eventually(() => collected.Elements.Contains(new SpeechInputEvent.SpeechStarted(5)));
        Assert.Equal([10.0, 11.0], reports.Elements); // heard, so not reported
    }

    [Fact]
    public async Task TheEndedTurnsTailIsntTalkingWhileMuted()
    {
        using var reports = new Collector<double>(gate.SpeechWhileMuted);
        inner.Send(new SpeechInputEvent.SpeechStarted(1));
        await WaitFor(1);
        await gate.SetMuted(true);
        inner.Send(new SpeechInputEvent.Paused(1.5));
        inner.Send(new SpeechInputEvent.Partial("so I", 1.6));
        await WaitFor(3);
        await FixtureWaiting.Settle(); // quiet: no report for the tail
        Assert.Empty(reports.Elements); // the recogniser catching up on words said before the mute
        inner.Send(new SpeechInputEvent.SpeechStarted(2)); // the ears saying they talk on: new speech
        await FixtureWaiting.Eventually(() => reports.Elements.SequenceEqual([10.0]));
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
    public async Task TheEngineEndsAMutedTurnOnItsCleanWords()
    {
        // Through a real engine: mute mid-sentence, and the turn ends as at any pause, on the
        // ended turn's own score and its clean transcript rather than the partial.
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
        Assert.Equal("endSpeech", ears.CallLog[^1]);
        // What the ears send once they have ended the speech.
        ears.Send(new SpeechInputEvent.Paused(engineClock.Now));
        ears.Send(new SpeechInputEvent.TurnScore(0.95, engineClock.Now));
        ears.Send(new SpeechInputEvent.Evidence(new SpeechEvidence(1, 0.9, 1, 1, 30)));
        ears.Send(new SpeechInputEvent.Transcript("Can the list be empty?", engineClock.Now - 1, engineClock.Now));
        await FixtureWaiting.Eventually("turn paused", async () => !(await engine.CurrentSnapshot()).CandidateSpeaking);
        for (var i = 0; i < 4; i++)
        {
            engineClock.Advance(0.25);
            await FixtureWaiting.Settle(5);
        }
        await FixtureWaiting.Eventually("the clean words became a turn", async () =>
            (await engine.CurrentSnapshot()).Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "Can the list be empty?"));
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
