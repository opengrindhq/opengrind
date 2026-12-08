using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A pause (the room's flag sheet) stops the interviewer, and `resume()` goes on from what it
/// stopped. Otherwise the candidate waits on a silent room until the silence nudge, and the
/// interviewer hears only "[silent for 75 s]".
public class EnginePauseTests
{
    private const string Question = "Can the list be empty?";
    private const string Answer = "No, there's always at least one value.";

    private static Harness MakeHarness(IOMode mode = IOMode.Voice, FakeSpeechOutput.Mode outputMode = FakeSpeechOutput.Mode.AutoComplete)
    {
        var settings = new EngineSettings();
        settings.ThinkerSchedule.Enabled = false;
        return new Harness(mode: mode, outputMode: outputMode, settings: settings);
    }

    /// Their voice starts, the ears give words so far, and a second goes by.
    private static async Task<double> StartSpeaking(Harness h, string partial)
    {
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial(partial, start));
        await Fakes.Eventually("the turn began", async () => await h.Read(e => e.Turn?.Partial) == partial);
        await h.Advance(1);
        return start;
    }

    /// Their voice stops, and the ears give the score and the re-decode.
    private static void StopSpeaking(Harness h, string saying, double startedAt)
    {
        var end = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(end));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.95, end));
        h.Input!.Send(new SpeechInputEvent.Transcript(saying, startedAt, end));
    }

    private static async Task<List<TranscriptEntry>> CandidateLines(Harness h) =>
        (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Candidate).ToList();

    // MARK: - A reply on its way

    [Fact]
    public async Task ATypedQuestionWhoseAnswerWasOnItsWayIsAnsweredOnResume()
    {
        var h = MakeHarness(mode: IOMode.Text);
        await h.StartThroughIntro();
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never shown.", gate: held));
        await h.Engine.CandidateTyped(Question);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);

        await h.Engine.Pause();
        await h.Advance(30, step: 5);
        Assert.True(h.Talker.RequestCount == 2, "nothing is asked while the interview is paused");

        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually("asked again at once, with no time passing", () => h.Talker.RequestCount == 3);
        held.Open();
        Assert.True(LastUserBlocks(h.TalkerRequests[2]).SequenceEqual([Question]), "their words, once, and no silence event");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == Answer);
        Assert.Equal([Question], (await CandidateLines(h)).Select(e => e.Text));
    }

    [Fact]
    public async Task TheOpeningOnItsWayIsAskedForAgain()
    {
        var h = MakeHarness(mode: IOMode.Text);
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => h.Talker.RequestCount == 1);

        await h.Engine.Pause();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        held.Open();
        Assert.Contains("Open the interview", StateText(h.TalkerRequests[1]));
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.True((await h.Snapshot()).ProblemRevealed);
    }

    /// A nudge on its way isn't owed to anyone: the engine asks again when one is due.
    [Fact]
    public async Task ANudgeOnItsWayIsNotAskedForAgain()
    {
        var h = MakeHarness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never shown.", gate: new Gate()));
        await h.Advance(80, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        await h.Engine.Pause();
        await h.Engine.Resume();
        await Fakes.Settle();  // quiet: a pause and resume ask nothing again
        Assert.Equal(2, h.Talker.RequestCount);
    }

    // MARK: - A turn being spoken

    [Fact]
    public async Task WordsBeingSaidWhenItPausedAreAnsweredOnResumeWithTheirLastWords()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        var start = await StartSpeaking(h, partial: "can the list");

        await h.Engine.Pause();
        var frozen = (await h.Snapshot()).Elapsed;
        StopSpeaking(h, saying: Question, startedAt: start);
        await Fakes.Eventually("their last words came in", async () => await h.Read(e => e.Turn?.Decoded) == Question);
        await h.Advance(10, step: 1);
        Assert.Equal(1, h.Talker.RequestCount);

        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually("answered at once", () => h.Talker.RequestCount == 2);
        Assert.Equal([Question], LastUserBlocks(h.TalkerRequests[1]));

        var line = (await CandidateLines(h)).FirstOrDefault();
        Assert.NotNull(line);
        Assert.Equal(Question, line.Text);
        Assert.True(Math.Abs((line.End ?? 0) - frozen) < 0.01, "the interview's own clock, with the pause left out");
        Assert.True(Math.Abs(line.Start - (frozen - 1)) < 0.01);
        Assert.True(Math.Abs(await h.Read(e => e.LastCandidateSpokeAt) - frozen) < 0.01, "so no nudge comes on the heels of it");
    }

    [Fact]
    public async Task ATurnThatHadStoppedGoesOutWithWhatWasHeard()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        _ = await StartSpeaking(h, partial: "can the list be empty");
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn?.Speaking) == false);

        await h.Engine.Pause();
        await h.Advance(10, step: 1);
        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.True(LastUserBlocks(h.TalkerRequests[1]).SequenceEqual(["can the list be empty"]), "no re-decode came, so the words so far");
    }

    /// What's said after the turn's last words, with the sheet up, wasn't said to the interviewer.
    [Fact]
    public async Task WordsAfterItsLastWordsDontCount()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        var start = await StartSpeaking(h, partial: "can the list");
        await h.Engine.Pause();
        StopSpeaking(h, saying: Question, startedAt: start);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn?.Decoded) == Question);

        // Reading their note aloud as they type it.
        h.Input!.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("can the list be empty test three looks wrong", h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Transcript("Can the list be empty? Test three looks wrong.", start, h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.PausedWork.TurnSealed));
        await Fakes.Settle();
        await h.Advance(5, step: 1);

        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal([Question], LastUserBlocks(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task ATurnThatStartsAgainBeforeItsLastWordsCameKeepsWhatWasHeard()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        _ = await StartSpeaking(h, partial: "can the list be empty");
        await h.Engine.Pause();
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("can the list be empty test three looks wrong", h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.PausedWork.TurnSealed));
        await Fakes.Settle();  // quiet: nothing is asked while paused
        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal(["can the list be empty"], LastUserBlocks(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task WordsThatStartWithTheSheetUpArentATurn()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        var commits = h.Input!.CommitCount;
        await h.Engine.Pause();
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial("test three looks wrong", start));
        await h.Advance(1);
        StopSpeaking(h, saying: "Test three looks wrong.", startedAt: start);
        await Fakes.Eventually("the turn ends with their stop", async () => await h.Read(e => e.Turn) is null);
        Assert.Null(await h.Read(e => e.Turn));

        await h.Engine.Resume();
        await Fakes.Eventually("the ears are told to forget it", () => h.Input!.CommitCount == commits + 1);
        await Fakes.Settle();  // quiet: nothing is asked and no line is kept
        Assert.Equal(1, h.Talker.RequestCount);
        Assert.Empty(await CandidateLines(h));
    }

    [Fact]
    public async Task ATurnStillGoingWhenTheSheetClosesJustGoesOn()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        var start = await StartSpeaking(h, partial: "can the list");
        await h.Engine.Pause();
        var frozen = (await h.Snapshot()).Elapsed;
        await h.Advance(20, step: 1);
        await h.Engine.Resume();
        await Fakes.Settle();  // quiet: no reply while they're still talking
        Assert.True(h.Talker.RequestCount == 1, "they're still talking");
        Assert.True(await h.Read(e => e.Turn?.Speaking) == true);

        h.Talker.Enqueue(Answer);
        await h.Advance(1);
        StopSpeaking(h, saying: Question, startedAt: start);
        await h.Advance(5);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal([Question], LastUserBlocks(h.TalkerRequests[1]));
        var line = (await CandidateLines(h)).FirstOrDefault();
        Assert.NotNull(line);
        Assert.True(Math.Abs(line.Start - (frozen - 1)) < 0.01, "a turn's times leave the pause out");
    }

    [Fact]
    public async Task AReplyOwedFromAFalseEndOfTurnIsStillOwed()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never heard.", gate: new Gate()));
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);

        // A cough, which cancels the reply as a false end of turn, and then the pause.
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.ReplyOwed) is not null);
        await h.Engine.Pause();
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        await Fakes.Settle();  // quiet: nothing is asked while paused

        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal([Question], LastUserBlocks(h.TalkerRequests[2]));
    }

    // MARK: - A line being said

    [Fact]
    public async Task ALineCutPartwayIsFinishedOnResume()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue("No, there's always at least one value. So you needn't check that.");
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        h.Output!.Progress(h.Output!.Lines[1].Id, heard: "No, there's");
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.HeardSpoken) == "No, there's");

        await h.Engine.Pause();
        var cut = (await h.Snapshot()).Transcript.LastOrDefault(e => e.Speaker == Speaker.Interviewer);
        Assert.NotNull(cut);
        Assert.True(cut.Text == "No, there's" && cut.Interrupted);

        h.Talker.Enqueue("There's always at least one value, so you needn't check that.");
        await h.Engine.Resume();
        await Fakes.Eventually("the interviewer goes on at once", () => h.Talker.RequestCount == 3);
        var request = h.TalkerRequests[2];
        Assert.Equal(["[back after a pause]"], LastUserBlocks(request));
        Assert.Contains("missed the end of your last line", StateText(request));
        Assert.True(request.Messages.Any(m => m.Text == "No, there's —"), "history has what was heard");
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        Assert.Equal("There's always at least one value, so you needn't check that.", h.Output!.Lines[2].Text);
    }

    /// A cut line may be said again in full: the repetition guard would drop what they're owed.
    [Fact]
    public async Task ACutLineMayBeSaidAgain()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        var line = "The list always has at least one value, and values can repeat, so check the pairs carefully.";
        h.Talker.Enqueue(line);
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        h.Output!.Progress(h.Output!.Lines[1].Id, heard: "The list always has at least one value, and values can repeat, so check");
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.HeardSpoken) is { Length: > 0 });

        await h.Engine.Pause();
        h.Talker.Enqueue(line);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        Assert.Equal(line, h.Output!.Lines[2].Text);
    }

    [Fact]
    public async Task ALineNobodyHeardAWordOfIsAskedForAgainWithoutSayingSo()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue("No, there's always at least one value.");
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);

        await h.Engine.Pause();
        Assert.DoesNotContain((await h.Snapshot()).Transcript, e => e.Speaker == Speaker.Interviewer && e.Text.Contains("always", StringComparison.Ordinal));
        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        var request = h.TalkerRequests[2];
        Assert.False(request.Messages.Any(m => m.Text.Contains("back after a pause", StringComparison.Ordinal)), "nothing was cut that they know of");
        Assert.True(request.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.User)?.Text.Contains(Question, StringComparison.Ordinal) == true);
    }

    [Fact]
    public async Task ALineHeardToTheEndIsDone()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue(Answer);
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        h.Output!.Progress(h.Output!.Lines[1].Id, heard: h.Output!.Lines[1].Text);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.HeardSpoken) == h.Output!.Lines[1].Text);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.FeedDone) == true);

        await h.Engine.Pause();
        await h.Engine.Resume();
        await Fakes.Settle();  // quiet: a pause and resume ask nothing again
        Assert.True(h.Talker.RequestCount == 2, "nothing was missed");
    }

    [Fact]
    public async Task TheirTurnOverACutLineComesFirst()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue("No, there's always at least one value. So you needn't check that.");
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        h.Output!.Progress(h.Output!.Lines[1].Id, heard: "No, there's");
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.HeardSpoken) == "No, there's");

        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial("wait", start));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        await h.Engine.Pause();
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Transcript("Wait, what about duplicates?", start, h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn?.Decoded) is not null);

        h.Talker.Enqueue("They can repeat.");
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Contains("Wait, what about duplicates?", LastUserBlocks(h.TalkerRequests[2]));
        Assert.DoesNotContain("[back after a pause]", LastUserBlocks(h.TalkerRequests[2]));
    }

    /// A holding line cut by the pause: the stall still follows up once, when the thinker has answered.
    [Fact]
    public async Task AStallFollowsUpByItself()
    {
        var settings = new EngineSettings();
        settings.ThinkerSchedule.Enabled = true;
        var thinkerHeld = new Gate();
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, settings: settings, thinkerGate: thinkerHeld);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[NEED_THINKER]");
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(async () => await h.Read(e => e.Stall) is not null);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        var asked = h.Talker.RequestCount;

        await h.Engine.Pause();
        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await Fakes.Settle();  // quiet: the talker isn't asked while the stall answers
        Assert.True(h.Talker.RequestCount == asked, "the stall is what answers");

        thinkerHeld.Open();
        await Fakes.Eventually(async () => await h.Read(e => e.NotebooksReceived) > 0);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == asked + 1);
        await Fakes.Settle();  // quiet: the talker is asked only once
        Assert.True(h.Talker.RequestCount == asked + 1, "once");
    }

    // MARK: - Nothing to go on from

    [Fact]
    public async Task NothingStoppedNothingAsked()
    {
        var h = MakeHarness();
        await h.StartThroughIntro();
        await h.Engine.Pause();
        await h.Advance(30, step: 5);
        await h.Engine.Resume();
        await Fakes.Settle();  // quiet: nothing is asked with nothing to go on
        Assert.Equal(1, h.Talker.RequestCount);
        Assert.Equal(InterviewerState.Listening, (await h.Snapshot()).Interviewer);
    }

    /// A pause for a failed model: Retry asks what it always asked, and a part-heard line stays as it was.
    [Fact]
    public async Task AFailedModelsPauseStaysAsItWas()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        var mid = new Gate();
        var reply = ScriptedChatModel.Reply.Text("Okay. Here's a second sentence you never hear.");
        reply.PauseAfter = 2;
        reply.MidGate = mid;
        reply.Error = new ChatModelError.Transport("offline");
        h.Talker.Enqueue(reply);
        await h.Say(Question, score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].Text == "Okay.");
        h.Output!.Progress(h.Output!.Lines[1].Id, heard: "Okay.");
        mid.Open();
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);

        await h.Engine.RetryTalker();
        await Fakes.Eventually("the room runs again", async () => !(await h.Snapshot()).IsPaused);
        Assert.True(h.Talker.RequestCount == 2, "the line was part heard: nothing is asked again");
        Assert.False((await h.Snapshot()).IsPaused);
    }

    [Fact]
    public async Task PausingTwiceAndResumingTwiceIsOnePause()
    {
        var h = MakeHarness(mode: IOMode.Text);
        await h.StartThroughIntro();
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never shown.", gate: held));
        await h.Engine.CandidateTyped(Question);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        await h.Engine.Pause();
        await h.Engine.Pause();
        h.Talker.Enqueue(Answer);
        await h.Engine.Resume();
        await h.Engine.Resume();
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        held.Open();
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == Answer);
        Assert.Equal(3, h.Talker.RequestCount);
    }
}
