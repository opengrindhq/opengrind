namespace OpenGrind.Core.Tests;

/// Talk and read: the person speaks, the replies are text. The engine has ears and no mouth, which the
/// session of any other mode never has, so each rule that assumed "ears mean a mouth" is checked here.
public class TalkAndReadEngineTests
{
    private const string Reply = "Notice that values can repeat. That matters for how you store them, so think about it first.";

    [Fact]
    public void TheModeHasEarsAndNoMouth()
    {
        Assert.True(IOMode.VoiceInTextOut.HearsSpeech && !IOMode.VoiceInTextOut.SpeaksAloud);
        Assert.True(IOMode.Voice.HearsSpeech && IOMode.Voice.SpeaksAloud);
        Assert.True(!IOMode.TextInVoiceOut.HearsSpeech && IOMode.TextInVoiceOut.SpeaksAloud);
        Assert.True(!IOMode.Text.HearsSpeech && !IOMode.Text.SpeaksAloud);
        Assert.DoesNotContain(IOMode.VoiceInTextOut, IOMode.Offered);  // Learn's and Interview's pickers don't offer it
        Assert.Contains(IOMode.VoiceInTextOut, RawEnum.AllCases<IOMode>());
        Assert.Equal(IOMode.Voice, IOMode.VoiceInTextOut.OfferedOrNearest);
        Assert.True(IOMode.Offered.All(m => m.OfferedOrNearest == m));
    }

    /// The talker is told its words are read, not spoken, and still that the ears mishear; the thinker reads a transcript from speech.
    [Fact]
    public void ThePromptsSayTheRepliesAreReadAndTheEarsMishear()
    {
        var note = TalkerPrompt.ModeNote(IOMode.VoiceInTextOut, Fixtures.Dossier, ["memoise"], person: "learner");
        Assert.True(note.Contains("Nothing you write is spoken", StringComparison.Ordinal) && !note.Contains("spoken aloud", StringComparison.Ordinal));
        Assert.True(note.Contains("mishears technical words", StringComparison.Ordinal) && note.Contains("\"memoise\"", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(note));
        var thinker = new ThinkerSession(new InterviewConfig(Fixtures.Dossier, mode: IOMode.VoiceInTextOut)).SystemPrompt;
        Assert.Contains("speech recognition", thinker, StringComparison.Ordinal);
        Assert.DoesNotContain("speech recognition", new ThinkerSession(new InterviewConfig(Fixtures.Dossier, mode: IOMode.Text)).SystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASpokenTurnGetsATextReplyAndNothingIsSpoken()
    {
        var h = new Harness(mode: IOMode.VoiceInTextOut);
        Assert.Null(h.Output);
        await h.StartThroughIntro();
        var input = h.Input!;
        Assert.True(input.Started);
        h.Talker.Enqueue(Reply);
        await h.Say("Where should I start?", score: 0.9);
        await h.Advance(0.25);
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.Count == 3);
        await Fakes.Eventually("the reply is whole", async () => await h.Read(e => e.Utterance) is null);
        var snap = await h.Snapshot();
        Assert.Equal([Speaker.Interviewer, Speaker.Candidate, Speaker.Interviewer], snap.Transcript.Select(e => e.Speaker));
        Assert.Equal("Where should I start?", snap.Transcript[1].Text);
        Assert.True(snap.Transcript[2].Text == Reply && !snap.Transcript[2].Interrupted);
        Assert.True(await h.Read(e => e.Settings.OutputRoute) == OutputRoute.Headphones, "no sound out, no echo to guard against");
        // The ears are never told the interviewer is speaking: there is no voice to turn their thresholds up for.
        Assert.DoesNotContain(true, input.SpeakingCalls);
    }

    [Fact]
    public async Task TheRouteIsIgnoredWithoutAMouth()
    {
        var h = new Harness(mode: IOMode.VoiceInTextOut);
        await h.Engine.SetOutputRoute(OutputRoute.Speakers);
        Assert.Equal(OutputRoute.Headphones, await h.Read(e => e.Settings.OutputRoute));
        var spoken = new Harness(mode: IOMode.Voice);
        await spoken.Engine.SetOutputRoute(OutputRoute.Speakers);
        Assert.True(await spoken.Read(e => e.Settings.OutputRoute) == OutputRoute.Speakers, "with a mouth, the route still counts");
    }

    /// Spoken over a reply that is still streaming in, the reply isn't cut: nobody is interrupted, and half a reply is worth nothing.
    /// What they said is their turn once the reply is done.
    [Fact]
    public async Task SpeechOverAStreamingReplyDoesNotCutIt()
    {
        var h = new Harness(mode: IOMode.VoiceInTextOut);
        await h.StartThroughIntro();
        var gate = new Gate();
        var streaming = ScriptedChatModel.Reply.Text(Reply);
        streaming.PauseAfter = 6;
        streaming.MidGate = gate;
        h.Talker.Enqueue(streaming);
        h.Talker.Enqueue("Yes, they can be negative.");
        await h.Say("Where should I start?", score: 0.9);
        await h.Advance(0.25);
        await Fakes.Eventually("the reply is on its way", async () => await h.Read(e => e.Utterance) is not null);

        var input = h.Input!;
        input.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        input.Send(new SpeechInputEvent.Partial("wait", h.Clock.Now));
        await h.Advance(0.75);
        input.Send(new SpeechInputEvent.Partial("wait can the values be negative", h.Clock.Now));
        await h.Advance(0.5);
        await Fakes.Settle();  // quiet: the typed reply isn't stopped
        Assert.True(await h.Read(e => e.Utterance?.StopRequested) == false, "a spoken reply would have been stopped by now");
        Assert.True(await h.Read(e => e.Turn?.Overlap) == true);

        gate.Open();
        await Fakes.Eventually("the reply finished", async () => await h.Read(e => e.Utterance) is null);
        var reply = (await h.Snapshot()).Transcript.LastOrDefault(e => e.Speaker == Speaker.Interviewer);
        Assert.NotNull(reply);
        Assert.True(reply.Text == Reply && !reply.Interrupted);

        // Their words are now simply their turn.
        var pause = h.Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(0.9, pause));
        input.Send(new SpeechInputEvent.Transcript("Wait, can the values be negative?", pause - 1, pause));
        await h.Advance(1);
        await Fakes.Eventually("their words became a turn", async () =>
            (await h.Snapshot()).Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "Wait, can the values be negative?"));
    }

    /// With a mouth the same speech does cut the line, so the rule above is the mode's and not the engine's.
    [Fact]
    public async Task ASpokenReplyIsStillCutByRealSpeech()
    {
        var h = new Harness(mode: IOMode.Voice, outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue(Reply);
        await h.Say("Where should I start?", score: 0.9);
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.AudibleAt) is not null);
        var line = h.Output!.Lines[1];
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("wait", h.Clock.Now));
        await h.Advance(0.75);
        h.Input!.Send(new SpeechInputEvent.Partial("wait can the values be negative", h.Clock.Now));
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
    }

    /// A reply that is read is still being read when its last word is on screen: the silence timers start after that.
    [Fact]
    public async Task TheSilenceTimersWaitForTheReading()
    {
        var words = Reply.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        var reading = new Harness(mode: IOMode.VoiceInTextOut);
        var expected = words / new EngineSettings().Silence.ReadingWordsPerSecond;
        Assert.Equal(expected, await reading.Read(e => e.ReadingTime(Reply)));
        Assert.True(expected > 3 && expected <= new EngineSettings().Silence.ReadingCap);
        var @long = string.Concat(Enumerable.Repeat("word ", 200));
        Assert.True(await reading.Read(e => e.ReadingTime(@long)) == new EngineSettings().Silence.ReadingCap, "capped");
        Assert.Equal(0, await reading.Read(e => e.ReadingTime("")));

        // Heard replies, and typed ones, need none: the line ends when it is heard, and typing says when they are ready.
        foreach (var mode in new[] { IOMode.Voice, IOMode.TextInVoiceOut, IOMode.Text })
        {
            var h = new Harness(mode: mode);
            Assert.True(await h.Read(e => e.ReadingTime(Reply)) == 0, $"{mode}");
        }
    }

    [Fact]
    public async Task TheLineEndMovesOnByTheReadingTime()
    {
        var h = new Harness(mode: IOMode.VoiceInTextOut);
        await h.StartThroughIntro();
        var end = await h.Read(e => e.LastInterviewerLineEnd);
        var elapsed = await h.Read(e => e.Elapsed);
        var words = (double)Harness.Intro.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        Assert.True(end > elapsed, "the intro is still being read");
        Assert.True(Math.Abs(end - elapsed - Math.Min(new EngineSettings().Silence.ReadingCap, words / new EngineSettings().Silence.ReadingWordsPerSecond)) < 1);
    }
}
