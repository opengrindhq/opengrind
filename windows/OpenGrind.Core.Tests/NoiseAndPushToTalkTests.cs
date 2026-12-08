using static OpenGrind.Core.Tests.EngineTestHelpers;
using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// Evidence as the noise bench measured it (docs/mac/modules/audio.md § Noise that became words).
internal static class Heard
{
    /// A plain "Yes." into a laptop microphone: Silero certain, the recogniser sure.
    public static SpeechEvidence PlainYes => new(speechSeconds: 0.3, voicedSeconds: 0.5, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 40, recognizerConfidence: 0.9f);
    /// A very quiet "Yes." (−45 dBFS): little speech by Silero's count, but all of it voice.
    public static SpeechEvidence QuietYes => new(speechSeconds: 0.15, voicedSeconds: 0.14, peakVoice: 1, meanVoice: 0.99f, peakAboveFloorDB: 14, recognizerConfidence: 0.75f);
    /// A soft "Hello?" the recogniser heard as "Club.", unsure of it, with Silero certain.
    public static SpeechEvidence UnsureButVoice => new(speechSeconds: 0.2, voicedSeconds: 0.14, peakVoice: 1, meanVoice: 0.97f, peakAboveFloorDB: 16, recognizerConfidence: 0.42f);
    /// A chair creak heard as "Mm.".
    public static SpeechEvidence Chair => new(speechSeconds: 0.26, voicedSeconds: 0.18, peakVoice: 0.56f, meanVoice: 0.28f, peakAboveFloorDB: 19, recognizerConfidence: 0.66f, streamingHeard: false);
    /// An alert sound heard as "Okay.": Silero half sure, the recogniser unsure.
    public static SpeechEvidence Alert => new(speechSeconds: 0.18, voicedSeconds: 0.24, peakVoice: 0.85f, meanVoice: 0.81f, peakAboveFloorDB: 31, recognizerConfidence: 0.56f, streamingHeard: false);
    /// A real "Seven." in a recorded Learn session, 4.2 s after "…which number sits in third
    /// place?": both recognisers heard it, Silero barely did.
    public static SpeechEvidence Seven => new(speechSeconds: 0.6, voicedSeconds: 0.14, peakVoice: 0.78f, meanVoice: 0.37f, peakAboveFloorDB: 79, recognizerConfidence: 0.77f);
    /// A real "Hello." (31 Oct): the recogniser sure, no partial.
    public static SpeechEvidence Hello => new(speechSeconds: 0.18, voicedSeconds: 0.08, peakVoice: 0.88f, meanVoice: 0.72f, peakAboveFloorDB: 61, recognizerConfidence: 0.81f, streamingHeard: false);
}

public class NoiseFilterTests
{
    private readonly NoiseFilter filter = new();

    [Fact]
    public void APlainShortAnswerCounts()
    {
        Assert.Null(filter.NoiseReason("Yes.", Heard.PlainYes));
        Assert.Null(filter.NoiseReason("Okay.", Heard.QuietYes)); // quiet, but Silero is certain it was a voice
        Assert.Null(filter.NoiseReason("Club.", Heard.UnsureButVoice)); // the recogniser's doubt doesn't outweigh a certain voice
    }

    [Fact]
    public void WeakShortFragmentsAreNoise()
    {
        Assert.Equal("1 word, 0.18 s voiced, voice 0.28", filter.NoiseReason("Mm.", Heard.Chair));
        Assert.Equal("1 word, 0.24 s voiced, recogniser 0.56", filter.NoiseReason("Okay.", Heard.Alert));
        Assert.NotNull(filter.NoiseReason("Be okay.", Heard.Chair));
    }

    [Fact]
    public void ThreeWordsOrEnoughSpeechAlwaysCount()
    {
        Assert.Null(filter.NoiseReason("That is it.", Heard.Chair));
        var longer = Heard.Chair with { VoicedSeconds = 0.4 };
        Assert.Null(filter.NoiseReason("Mm.", longer));
    }

    [Fact]
    public void WithoutEvidenceNothingIsNoise()
    {
        Assert.Null(filter.NoiseReason("Mm.", null));
        var off = filter with { IsEnabled = false };
        Assert.Null(off.NoiseReason("Mm.", Heard.Chair));
    }

    // MARK: Context

    private readonly FragmentContext afterQuestion = new(answersQuestion: true);

    [Fact]
    public void AWordBothRecognisersHeardAnswersAQuestion()
    {
        Assert.Equal(new FragmentVerdict.Noise("1 word, 0.14 s voiced, voice 0.37"), filter.Verdict("Seven.", Heard.Seven));
        Assert.Equal(new FragmentVerdict.Turn(), filter.Verdict("Seven.", Heard.Seven, afterQuestion));
    }

    [Fact]
    public void ABorderlineWordAfterAQuestionIsUnclear()
    {
        var unsure = Heard.Seven with { RecognizerConfidence = 0.5f };
        Assert.Equal(new FragmentVerdict.Unclear("1 word, 0.14 s voiced, voice 0.37, recogniser 0.50"), filter.Verdict("Seven.", unsure, afterQuestion));
        // no partial, but the recogniser is sure
        Assert.Equal(new FragmentVerdict.Unclear("1 word, 0.08 s voiced, voice 0.72"), filter.Verdict("Hello.", Heard.Hello, afterQuestion));
    }

    [Fact]
    public void NoiseAfterAQuestionIsStillNoise()
    {
        // No partial and a recogniser no surer than the bench's noises.
        Assert.Equal(new FragmentVerdict.Noise("1 word, 0.18 s voiced, voice 0.28"), filter.Verdict("Mm.", Heard.Chair, afterQuestion));
        Assert.Equal(new FragmentVerdict.Noise("1 word, 0.24 s voiced, recogniser 0.56"), filter.Verdict("Okay.", Heard.Alert, afterQuestion));
    }

    [Fact]
    public void TheThirtiethsPhantomsStillDropWithNoQuestion()
    {
        foreach (var text in new[] { "Be okay.", "Orfend.", "That is", "Mm.", "That's", "Some five." })
        {
            foreach (var evidence in new[] { Heard.Chair, Heard.Alert, Heard.Seven, Heard.Hello })
            {
                Assert.NotEqual(new FragmentVerdict.Turn(), filter.Verdict(text, evidence, new FragmentContext(sessionVoices: [0.95f, 0.9f, 1])));
            }
        }
    }

    [Fact]
    public void WeakVoiceIsJudgedAgainstTheSessionsOwn()
    {
        Assert.Equal(0.8f, filter.CalibratedStrongVoice([]));
        Assert.Equal(0.8f, filter.CalibratedStrongVoice([0.3f, 0.3f])); // too few turns to judge the microphone by
        Assert.Equal(0.8f, filter.CalibratedStrongVoice([1, 1, 1])); // never stricter than the fixed line
        Assert.True(Math.Abs(filter.CalibratedStrongVoice([0.6f, 0.62f, 0.3f, 0.95f]) - 0.519) < 0.001); // 85% of the median, 0.61
        Assert.Equal(0.45f, filter.CalibratedStrongVoice([0.3f, 0.32f, 0.35f])); // never below the floor

        var right = Heard.Hello with { MeanVoice = 0.55f, RecognizerConfidence = 0.9f };
        Assert.NotEqual(new FragmentVerdict.Turn(), filter.Verdict("Right.", right));
        Assert.Equal(new FragmentVerdict.Turn(), filter.Verdict("Right.", right, new FragmentContext(sessionVoices: [0.6f, 0.62f, 0.65f])));
        var noisy = new NoiseFilter { StrongVoice = 0.7f };
        Assert.Equal(0.7f, noisy.CalibratedStrongVoice([0.95f, 0.95f, 0.95f])); // a room's lower line stays the ceiling
    }
}

public class EngineNoiseTests
{
    /// One utterance with its evidence, as the ears send it: the evidence just before the transcript.
    internal static async Task Say(Harness h, string text, SpeechEvidence evidence, double score = 0.95)
    {
        var input = h.Input!;
        var start = h.Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(0.25);
        var pause = h.Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(score, pause));
        input.Send(new SpeechInputEvent.Evidence(evidence));
        input.Send(new SpeechInputEvent.Transcript(text, start, pause));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn is null || e.Turn.Decoded == text));
    }

    [Fact]
    public async Task ANoiseFragmentIsDroppedAndLogged()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        await Say(h, "Mm.", evidence: Heard.Chair);
        await h.Advance(1);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        await Fakes.Settle();  // quiet: no reply, not even a speculative one
        Assert.Equal(1, h.Talker.RequestCount); // no reply, not even a speculative one
        var snap = await h.Snapshot();
        Assert.Equal([Speaker.Interviewer], snap.Transcript.Select(e => e.Speaker).ToList());
        Assert.Equal(["Mm."], snap.DroppedFragments.Select(f => f.Text).ToList());
        Assert.Equal(Heard.Chair, snap.DroppedFragments.FirstOrDefault()?.Evidence);
        Assert.Contains(h.Sink.Events, e => e.Kind is SessionEvent.KindType.FragmentDropped { Text: "Mm." });
        Assert.Contains(h.Sink.Events, e => e.Kind == new SessionEvent.KindType.SpeechInput(new SpeechInputEvent.Evidence(Heard.Chair)));
        Assert.Equal(1, h.Input!.CommitCount); // the ears start a fresh turn
    }

    /// A recorded Learn session: a turn's reply was cancelled when speech began just
    /// after it, and that speech ("Okay.", then an empty one) was dropped. The reply never came
    /// until they asked "Hello, are you there?".
    [Theory]
    [InlineData("Okay.")]
    [InlineData("")]
    public async Task AReplyCancelledForNoiseIsStillGiven(string noise)
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var gate = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never heard.", gate: gate));
        await h.Say("Can you show it to me on board?", score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(async () => (await h.Snapshot()).Interviewer == InterviewerState.Thinking);
        h.Talker.Enqueue("Sure, here it is.");
        await Say(h, noise, evidence: Heard.Chair);
        await Fakes.Eventually(() => h.Talker.CancelledCount == 1);
        await h.Advance(1);
        await h.SpokenLine(2);
        gate.Open();
        Assert.Equal("Sure, here it is.", h.Output!.Lines[1].Text);
        Assert.Equal(["Can you show it to me on board?"], LastUserBlocks(h.TalkerRequests[^1]));
        Assert.Equal(["Can you show it to me on board?"],
            (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Candidate).Select(e => e.Text).ToList());
    }

    [Fact]
    public async Task APlainYesIsAnswered()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Great, go ahead.");
        await Say(h, "Yes.", evidence: Heard.PlainYes);
        await h.Advance(1);
        await h.SpokenLine(2);
        var snap = await h.Snapshot();
        Assert.Contains("Yes.", snap.Transcript.Select(e => e.Text));
        Assert.Empty(snap.DroppedFragments);
    }

    // The intro ends "Any questions before you start?": a question is pending after it.

    [Fact]
    public async Task AWordAnsweringTheQuestionIsAnswered()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Right, seven.");
        await h.Advance(4);
        await Say(h, "Seven.", evidence: Heard.Seven);
        await h.Advance(1);
        await h.SpokenLine(2);
        Assert.Equal(["Seven."], LastUserBlocks(h.TalkerRequests[^1]));
        Assert.Empty((await h.Snapshot()).DroppedFragments);
    }

    [Fact]
    public async Task TheSameWordWithNoQuestionIsDropped()
    {
        var h = new Harness();
        await h.StartThroughIntro("Hi, I'm Sam. The problem is on your screen; take your time reading it.");
        await Say(h, "Seven.", evidence: Heard.Seven);
        await h.Advance(1);
        await Fakes.Eventually("the word is dropped", async () => (await h.Snapshot()).DroppedFragments.Select(f => f.Text).SequenceEqual(["Seven."]));
        Assert.Equal(1, h.Talker.RequestCount);
        Assert.Equal(["Seven."], (await h.Snapshot()).DroppedFragments.Select(f => f.Text).ToList());
    }

    [Fact]
    public async Task TheSameWordLongAfterTheQuestionIsDropped()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        await h.Advance(9);
        await Say(h, "Seven.", evidence: Heard.Seven);
        await h.Advance(1);
        await Fakes.Eventually("the word is dropped", async () => (await h.Snapshot()).DroppedFragments.Select(f => f.Text).SequenceEqual(["Seven."]));
        Assert.Equal(1, h.Talker.RequestCount);
        Assert.Equal(["Seven."], (await h.Snapshot()).DroppedFragments.Select(f => f.Text).ToList());
    }

    [Fact]
    public async Task ABorderlineWordAfterTheQuestionReachesTheTalkerAsUnclear()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Seven?");
        var unsure = Heard.Seven with { RecognizerConfidence = 0.5f };
        await Say(h, "Seven.", evidence: unsure);
        await h.Advance(1);
        await h.SpokenLine(2);
        Assert.Equal(["[possibly said: \"Seven.\" (unclear)]"], LastUserBlocks(h.TalkerRequests[^1]));
        var snap = await h.Snapshot();
        Assert.DoesNotContain(snap.Transcript, e => e.Speaker == Speaker.Candidate);
        Assert.Contains(snap.Transcript, e => e.Speaker == Speaker.Event && e.Text == "[possibly said: \"Seven.\" (unclear)]");
        Assert.True(snap.DroppedFragments.FirstOrDefault()?.Reason.EndsWith("passed on as unclear") == true);
    }

    [Fact]
    public async Task AMicrophoneThatScoresLowIsJudgedByItsOwnVoice()
    {
        var s = new EngineSettings();
        s.ThinkerSchedule = s.ThinkerSchedule with { Enabled = false };
        s.SpeculativeStart = false;
        var h = new Harness(settings: s);
        await h.StartThroughIntro("Hi, I'm Sam. The problem is on your screen; take your time reading it.");
        var low = new SpeechEvidence(speechSeconds: 2, voicedSeconds: 1.2, peakVoice: 0.9f, meanVoice: 0.5f, peakAboveFloorDB: 40, recognizerConfidence: 0.9f);
        string[] texts = ["I think we keep a heap.", "A min heap of size k.", "The top is the answer."];
        for (var i = 0; i < texts.Length; i++)
        {
            h.Talker.Enqueue("Okay.");
            await Say(h, texts[i], evidence: low);
            await h.Advance(1);
            await h.SpokenLine(i + 2);
        }
        // 0.5 × 0.85 is under the floor: the line is 0.45, and a "Right." at 0.48 counts.
        h.Talker.Enqueue("Go on.");
        var right = Heard.Hello with { MeanVoice = 0.48f };
        await Say(h, "Right.", evidence: right);
        await h.Advance(1);
        await h.SpokenLine(5);
        Assert.Equal(["Right."], LastUserBlocks(h.TalkerRequests[^1]));
    }

    [Fact]
    public async Task TheRoomMeasurementReachesTheSnapshot()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var room = new RoomMeasurement(outcome: RoomMeasurement.OutcomeType.Measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2f, marginDB: 10, thresholdDB: -54);
        h.Input!.Send(new SpeechInputEvent.RoomMeasured(room));
        await Fakes.Eventually(async () => (await h.Snapshot()).Room == room);
    }
}

/// The room is measured before the interviewer's first line. On 31 Oct the intro
/// played 0.9–1.8 s into every interview, before the microphone had given the ears 0.25 s of
/// audio, and every measurement ended "too short" with nothing measured.
public class EngineRoomWaitTests
{
    private static RoomMeasurement Room => new(outcome: RoomMeasurement.OutcomeType.Measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2f, marginDB: 10, thresholdDB: -54);

    [Fact]
    public async Task TheIntroWaitsForTheRoomMeasurement()
    {
        var h = new Harness(measuresRoom: true);
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually("intro written", async () => await h.Read(e => e.Utterance?.FeedDone) == true);
        await h.Advance(2.5);
        Assert.Empty(h.Output!.Lines); // the intro waits while the room is measured
        Assert.DoesNotContain(true, h.Input!.SpeakingCalls); // and the ears aren't told the interviewer is speaking
        Assert.Equal(Phase.Intro, await h.Phase());

        h.Input!.Send(new SpeechInputEvent.RoomMeasured(Room));
        await Fakes.Eventually("intro spoken", () => h.Output!.Lines.Count == 1);
        await Fakes.Eventually(() => h.Input!.SpeakingCalls.SequenceEqual([true, false]));
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.Equal(Harness.Intro, (await h.Snapshot()).Transcript.FirstOrDefault()?.Text);
    }

    [Fact]
    public async Task NoMeasurementWaitsAtMostTheLimit()
    {
        var h = new Harness(measuresRoom: true);
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually("intro written", async () => await h.Read(e => e.Utterance?.FeedDone) == true);
        await h.Advance(2.75);
        Assert.Empty(h.Output!.Lines);
        await h.Advance(0.25);
        await Fakes.Eventually("intro spoken at the limit", () => h.Output!.Lines.Count == 1);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
    }

    [Fact]
    public async Task EarsThatDontMeasureDontHoldTheIntro()
    {
        var h = new Harness();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually("intro spoken at once", () => h.Output!.Lines.Count == 1);
    }

    [Fact]
    public async Task ALineDroppedWhileWaitingIsNeverSpoken()
    {
        var h = new Harness(measuresRoom: true);
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually("intro written", async () => await h.Read(e => e.Utterance?.FeedDone) == true);
        await h.Engine.Pause();
        h.Input!.Send(new SpeechInputEvent.RoomMeasured(Room));
        await Fakes.Eventually(async () => (await h.Snapshot()).Room == Room);
        Assert.Empty(h.Output!.Lines);
    }
}

public class EnginePushToTalkTests
{
    private static Harness MakeHarness()
    {
        var s = new EngineSettings();
        s.ThinkerSchedule = s.ThinkerSchedule with { Enabled = false };
        s.PushToTalk = true;
        return new Harness(settings: s);
    }

    [Fact]
    public async Task APauseWhileHeldIsNotTheEndAndReleaseEndsAtOnce()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay, go on.");
        await h.Engine.SetTalkHeld(true);
        await h.Say("I think we sort it first.", score: 0.99);
        await h.Advance(3);
        await Fakes.Settle();  // quiet: no reply while the key is held
        Assert.Equal(1, h.Talker.RequestCount); // held: a confident pause, three seconds of silence, still their turn

        await h.Engine.SetTalkHeld(false);
        await Fakes.Eventually("reply on release", () => h.Talker.RequestCount == 2);
        Assert.Equal(["I think we sort it first."], LastUserBlocks(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task ReleasingMidWordEndsTheTurnWhenItsTextArrives()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.SetTalkHeld(true);
        var input = h.Input!;
        var start = h.Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        input.Send(new SpeechInputEvent.Partial("so the answer is", start));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(1);
        await h.Engine.SetTalkHeld(false);
        var released = h.Clock.Now;
        // The ears end the speech on the release and decode it: well within the transcript wait.
        await h.Advance(0.1, step: 0.05);
        input.Send(new SpeechInputEvent.Paused(released));
        input.Send(new SpeechInputEvent.TurnScore(0.2, released));
        input.Send(new SpeechInputEvent.Transcript("So the answer is six.", start, released));
        await Fakes.Eventually("reply", () => h.Talker.RequestCount == 2);
        Assert.Equal(["So the answer is six."], LastUserBlocks(h.TalkerRequests[1])); // a low score and no silence don't hold a released turn
    }

    [Fact]
    public async Task PressingAgainBeforeTheTextArrivesCarriesTheTurnOn()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        await h.Engine.SetTalkHeld(true);
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(0.5);
        await h.Engine.SetTalkHeld(false);
        await h.Engine.SetTalkHeld(true);
        await h.Advance(2);
        await Fakes.Settle();  // quiet: no reply while the key is held again
        Assert.Equal(1, h.Talker.RequestCount); // held again: the pause is theirs, however long
        Assert.False(await h.Read(e => e.Turn?.Released));
    }

    [Fact]
    public async Task HeldTurnsAreNeverNoise()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.SetTalkHeld(true);
        await EngineNoiseTests.Say(h, "Mm.", evidence: Heard.Chair);
        await h.Engine.SetTalkHeld(false);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Empty((await h.Snapshot()).DroppedFragments);
    }

    [Fact]
    public async Task HoldingOverTheInterviewerTakesTheFloor()
    {
        var s = new EngineSettings();
        s.ThinkerSchedule = s.ThinkerSchedule with { Enabled = false };
        s.PushToTalk = true;
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, settings: s);
        await h.StartThroughIntro();
        h.Talker.Enqueue("So the first thing to notice is that values can repeat. That matters for how you store them.");
        await h.Engine.SetTalkHeld(true);
        await h.Say("Where should I start?", score: 0.9);
        await h.Engine.SetTalkHeld(false);
        var output = h.Output!;
        await Fakes.Eventually(() => output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.AudibleAt) is not null);
        await h.Engine.SetTalkHeld(true);
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("wait", h.Clock.Now));
        // The stop and the end of the line come one after the other, so a poll can miss the moment `StopRequested` is true: the
        // line is then gone, and the engine's own log says it was taken over.
        await Fakes.Eventually("taken over on the onset", async () =>
            await h.Read(e => e.Utterance?.StopRequested) == true || h.Sink.Events.Any(e => e.Kind is SessionEvent.KindType.BargeIn));
    }
}
