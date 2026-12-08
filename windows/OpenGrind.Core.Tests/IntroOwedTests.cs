using static OpenGrind.Core.Tests.EngineTestHelpers;
using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// The opening is owed until some of it is heard (26 Nov). A person who speaks in the first seconds, while the opening is
/// still being written or is written and not yet audible, must never leave the statement hidden or the problem unpresented.
public class EngineIntroOwedTests
{
    private static RoomMeasurement Room => new(outcome: RoomMeasurement.OutcomeType.Measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2f, marginDB: 10, thresholdDB: -54);
    private const string SpokeFirst = "They spoke before you opened";

    private static string Opens(SessionPurpose purpose) => purpose == SessionPurpose.Learn ? "Open the session" : "Open the interview";

    private static List<ChatRequest> TalkerRequests(Harness h) => h.Talker.Requests.Where(r => r.Purpose == ChatRequest.PurposeType.Talker).ToList();

    /// A sound that comes to nothing: an onset, a pause, and a re-decode that is empty or judged noise.
    private static async Task Sound(Harness h, bool noise)
    {
        var input = h.Input!;
        var start = h.Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        await Fakes.Eventually("onset", async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(0.25);
        var pause = h.Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(0.95, pause));
        if (noise) input.Send(new SpeechInputEvent.Evidence(Heard.Chair));
        input.Send(new SpeechInputEvent.Transcript(noise ? "Chair." : "", start, pause));
        await h.Advance(2);
        await Fakes.Eventually("the sound is over", async () => await h.Read(e => e.Turn) is null);
    }

    /// Root cause 1: the sound cancelled the opening request and came to nothing, and nothing asked for the opening again.
    [Theory]
    [InlineData(SessionPurpose.Interview, false)]
    [InlineData(SessionPurpose.Interview, true)]
    [InlineData(SessionPurpose.Learn, false)]
    [InlineData(SessionPurpose.Learn, true)]
    public async Task ASoundWhileTheOpeningIsWrittenAsksForItAgain(SessionPurpose purpose, bool noise)
    {
        var h = new Harness(purpose: purpose);
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        h.Talker.Enqueue(Harness.Intro);
        await Sound(h, noise: noise);
        await Fakes.Eventually("the opening asked again", () => TalkerRequests(h).Count == 2);
        await Fakes.Eventually("heard", async () => await h.Phase() == Phase.Clarify);
        held.Open();
        var snap = await h.Snapshot();
        Assert.True(snap.ProblemRevealed);
        Assert.Equal([Harness.Intro], snap.Transcript.Where(e => e.Speaker == Speaker.Interviewer).Select(e => e.Text).ToList());
        Assert.DoesNotContain(snap.Transcript, e => e.Speaker == Speaker.Candidate);
        if (noise) Assert.Equal(["Chair."], snap.DroppedFragments.Select(f => f.Text).ToList());
        var again = StateText(TalkerRequests(h)[1]);
        Assert.Contains(Opens(purpose), again);
        Assert.DoesNotContain(SpokeFirst, again); // nothing of theirs to answer
        Assert.Equal(2, TalkerRequests(h).Count);
    }

    /// Root cause 2: words over an opening that was written but not yet audible dropped it and still marked it done, so the
    /// reply to "Hello, can you hear me?" never presented the problem. Held for the room (released by the measurement the real
    /// ears send just before the onset), or with the voice still being made.
    [Theory]
    [InlineData(SessionPurpose.Interview, false)]
    [InlineData(SessionPurpose.Interview, true)]
    [InlineData(SessionPurpose.Learn, false)]
    [InlineData(SessionPurpose.Learn, true)]
    public async Task WordsBeforeTheOpeningIsHeardGetAnAnswerThatOpens(SessionPurpose purpose, bool measuresRoom)
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, measuresRoom: measuresRoom, purpose: purpose);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually("opening written", async () => await h.Read(e => e.Utterance?.FeedDone) == true);
        if (measuresRoom)
        {
            Assert.Empty(output.Lines); // held for the room
            h.Input!.Send(new SpeechInputEvent.RoomMeasured(Room));
        }
        await Fakes.Eventually("opening with the mouth", () => output.Lines.Count == 1 && output.Lines[0].FeedFinished);

        var answer = "Yes, I can hear you fine. " + Harness.Intro;
        h.Talker.Enqueue(answer);
        await h.Say("Hello, can you hear me?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually("the reply", () => TalkerRequests(h).Count == 2);
        await Fakes.Eventually("the reply with the mouth", () => output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        var snap = await h.Snapshot();
        Assert.True(output.Lines[0].Stopped, "the unheard opening was dropped");
        Assert.False(snap.ProblemRevealed, "nothing of the opening has been heard yet");
        Assert.Equal(Phase.Intro, snap.Phase);
        var reply = StateText(TalkerRequests(h)[1]);
        Assert.Contains(Opens(purpose), reply); // the reply carries the opening
        Assert.Contains(SpokeFirst, reply); // and answers them first

        output.Start(output.Lines[1].Id);
        await Fakes.Eventually("shown as it's heard", async () => (await h.Snapshot()).ProblemRevealed);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        snap = await h.Snapshot();
        Assert.Equal(["Hello, can you hear me?", answer], snap.Transcript.Where(e => e.Speaker != Speaker.Event).Select(e => e.Text).ToList());
    }

    /// A talker that answers the owed opening with [WAIT] gets the stock opening said for it, once: no request loop.
    [Theory]
    [InlineData(SessionPurpose.Interview)]
    [InlineData(SessionPurpose.Learn)]
    public async Task AWaitForTheOwedOpeningSaysTheStockOne(SessionPurpose purpose)
    {
        var h = new Harness(purpose: purpose);
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        // The queue is empty: the re-ask gets the fallback, [WAIT].
        await Sound(h, noise: false);
        await Fakes.Eventually("heard", async () => await h.Phase() == Phase.Clarify);
        held.Open();
        await h.Advance(30);
        var stock = await h.Read(e => e.Settings.Lines.IntroFallback);
        var snap = await h.Snapshot();
        Assert.True(snap.ProblemRevealed);
        Assert.Equal(stock, snap.Transcript.FirstOrDefault(e => e.Speaker == Speaker.Interviewer)?.Text);
        Assert.Equal(2, TalkerRequests(h).Count);
    }

    /// They talk over three tries in a row, each before a word of it was audible; the one they let play presents it.
    [Theory]
    [InlineData(SessionPurpose.Interview)]
    [InlineData(SessionPurpose.Learn)]
    public async Task TalkingOverEveryTryStillPresentsItWhenTheyStop(SessionPurpose purpose)
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, purpose: purpose);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        string[] words = ["Hello?", "Can you hear me?", "Is this working?"];
        for (var i = 0; i < words.Length; i++)
        {
            h.Talker.Enqueue("Yes, I can hear you. " + Harness.Intro);
            await h.Say(words[i], score: 0.95);
            await h.Advance(2);
            var n = i;
            await Fakes.Eventually($"try {i + 2}", () => output.Lines.Count == n + 2 && output.Lines[n + 1].FeedFinished);
            Assert.False((await h.Snapshot()).ProblemRevealed);
            Assert.Equal(Phase.Intro, await h.Phase());
        }
        var last = output.LastLine!;
        output.Start(last.Id);
        output.Complete(last.Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.True((await h.Snapshot()).ProblemRevealed);
        Assert.All(output.Lines.SkipLast(1), l => Assert.True(l.Stopped));
        var requests = TalkerRequests(h);
        Assert.Equal(4, requests.Count);
        Assert.All(requests, r => Assert.Contains(Opens(purpose), StateText(r))); // every try carried the opening
        Assert.Single((await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Interviewer));
    }

    /// Cut partway through an audible opening: the statement is up, and the next reply finishes the opening, once.
    [Fact]
    public async Task AnOpeningCutMidwayIsFinishedByTheNextReply()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        output.Progress(output.Lines[0].Id, heard: "Hi, I'm Sam, thanks for joining.");
        await Fakes.Eventually(async () => (await h.Snapshot()).ProblemRevealed);
        h.Talker.Enqueue("Sure. It's on your screen: find two values that differ by k.");
        await h.Say("Sorry, could you say that again? I didn't catch the problem.", score: 0.95, speakingFor: 2);
        await Fakes.Eventually("cut", async () => await h.Phase() == Phase.Clarify);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 2 && output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        var reply = StateText(TalkerRequests(h)[1]);
        Assert.Contains("finish the opening", reply);
        Assert.DoesNotContain("Open the interview", reply); // the opening was heard: not asked for again
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);

        h.Talker.Enqueue("Good question.");
        await h.Say("Can the list be empty?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 3);
        Assert.DoesNotContain("finish the opening", StateText(TalkerRequests(h)[2])); // said once
    }

    /// Cut by "Sorry, one second": that reply is only the okay, and the opening is finished when they're back (seen on the
    /// real speech stack, 26 Nov: both notes rode one reply, and an okay alone would have cleared the finish note).
    [Fact]
    public async Task AnOpeningCutByAskingForAMomentIsFinishedWhenTheyAreBack()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        output.Progress(output.Lines[0].Id, heard: "Hi, I'm Sam, thanks for joining.");
        await Fakes.Eventually(async () => (await h.Snapshot()).ProblemRevealed);
        h.Talker.Enqueue("Sure, take your time.");
        await h.Say("Sorry, one second.", score: 0.95, speakingFor: 1);
        await Fakes.Eventually("cut", async () => await h.Phase() == Phase.Clarify);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 2 && output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        var okay = StateText(TalkerRequests(h)[1]);
        Assert.Contains("take your time", okay);
        Assert.DoesNotContain("finish the opening", okay); // the okay is all that reply says
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);

        h.Talker.Enqueue("Okay. As I was saying: find two values that differ by k.");
        await h.Say("Okay, I'm back.", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 3);
        Assert.Contains("finish the opening", StateText(TalkerRequests(h)[2])); // finished when they're back
    }

    /// Every way an unheard opening ends leaves it owed. Here a pause: the line written but not yet audible is stopped, and
    /// Resume asks for the opening again (it used to count as done, and the statement came up unpresented).
    [Theory]
    [InlineData(SessionPurpose.Interview)]
    [InlineData(SessionPurpose.Learn)]
    public async Task APauseOverAnUnheardOpeningAsksForItOnResume(SessionPurpose purpose)
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, purpose: purpose);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        await h.Engine.Pause();
        Assert.False((await h.Snapshot()).ProblemRevealed);
        Assert.Equal(Phase.Intro, await h.Phase());
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Resume();
        await Fakes.Eventually("asked again", () => TalkerRequests(h).Count == 2 && output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        Assert.Contains(Opens(purpose), StateText(TalkerRequests(h)[1]));
        output.Start(output.Lines[1].Id);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.True((await h.Snapshot()).ProblemRevealed);
    }

    /// A lone filler before the opening held the floor 12 s as a thought in progress, so the opening came that late. Before
    /// the opening there is nothing to think about: the wait is the ordinary one.
    [Fact]
    public void AFillerBeforeTheOpeningDoesntHoldTheFloor()
    {
        var policy = new TurnPolicy();
        Assert.True(policy.RequiredSilence(score: 0.1, text: "Hmm.", phase: Phase.Intro) < 3);
        Assert.Equal(policy.MidThoughtSilence, policy.RequiredSilence(score: 0.1, text: "Hmm.", phase: Phase.Approach)); // later it still waits
    }

    [Theory]
    [InlineData(SessionPurpose.Interview)]
    [InlineData(SessionPurpose.Learn)]
    public async Task AFillerWhileTheOpeningIsWrittenGetsTheOpeningSoon(SessionPurpose purpose)
    {
        var h = new Harness(purpose: purpose);
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        h.Talker.Enqueue(Harness.Intro);
        await h.Say("Hmm.", score: 0.1, speakingFor: 0.5);
        await h.Advance(3);
        await Fakes.Eventually("the opening within 3 s of the filler", () => TalkerRequests(h).Count == 2);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        held.Open();
        var again = StateText(TalkerRequests(h)[1]);
        Assert.Contains(Opens(purpose), again);
        Assert.DoesNotContain("stopped mid-sentence", again);
        Assert.True((await h.Snapshot()).ProblemRevealed);
    }

    // MARK: Review findings

    /// A failed opening, then Retry: the retry's line isn't heard yet, so nothing is revealed early, and a talk-over of it
    /// still gets a reply that opens.
    [Fact]
    public async Task RetryAfterAFailedOpeningKeepsItOwed()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Transport("offline")));
        await h.Engine.Start();
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.RetryTalker();
        await Fakes.Eventually("retry line", () => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        Assert.Equal(2, TalkerRequests(h).Count);
        Assert.False((await h.Snapshot()).ProblemRevealed);
        Assert.Equal(Phase.Intro, await h.Phase());
        h.Talker.Enqueue("Yes. " + Harness.Intro);
        await h.Say("Hello, can you hear me?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 3);
        Assert.Contains("Open the interview", StateText(TalkerRequests(h)[2]));
    }

    /// A model switch drops the opening request: the new model is asked for it, and it is spoken.
    [Fact]
    public async Task AModelSwitchDuringTheOpeningAsksTheNewModel()
    {
        var h = new Harness();
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        var other = new ScriptedChatModel();
        other.Enqueue(Harness.Intro);
        await h.Engine.ReplaceTalker(other, modelID: "other", effort: null, thinking: ThinkingMode.Disabled, maxTokens: 250);
        await h.Advance(1);
        await Fakes.Eventually("heard", async () => await h.Phase() == Phase.Clarify);
        held.Open();
        Assert.Single(other.Requests);
        Assert.Contains("Open the interview", StateText(other.Requests[0]));
        Assert.Equal(Harness.Intro, (await h.Snapshot()).Transcript.FirstOrDefault(e => e.Speaker == Speaker.Interviewer)?.Text);
    }

    /// The voice ends the opening's line with nothing heard, nobody talking and the engine not stopping it: the voice isn't
    /// playing, so the problem is shown without it, and nothing is asked again.
    [Fact]
    public async Task AnOpeningTheVoiceNeverPlayedShowsTheProblem()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        await output.Stop(output.Lines[0].Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.True((await h.Snapshot()).ProblemRevealed);
        await h.Advance(5);
        Assert.Single(TalkerRequests(h));
    }

    /// An echo stopped the partly heard opening, and the line was said on from where it was cut: the "finish the opening"
    /// note is done with, and no later reply carries it.
    [Fact]
    public async Task AFalseCutOfTheOpeningLeavesNoFinishNote()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        var input = h.Input!;
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        output.Progress(output.Lines[0].Id, heard: "Hi, I'm Sam, thanks for joining.");
        // A long sound over the line: it takes the floor, and its re-decode is noise.
        var start = h.Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        input.Send(new SpeechInputEvent.Partial("so what i was going to say is", start));
        await h.Advance(1.5);
        await Fakes.Eventually("taken over", () => output.Lines[0].Stopped);
        h.Talker.Enqueue("We have about 45 minutes. It's on your screen now: find two values that differ by k.");
        var pause = h.Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(0.95, pause));
        input.Send(new SpeechInputEvent.Evidence(Heard.Chair));
        input.Send(new SpeechInputEvent.Transcript("Chair.", start, pause));
        await h.Advance(2);
        await Fakes.Eventually("said on", () => output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        Assert.Contains("A sound on their side stopped your last line", StateText(TalkerRequests(h)[1]));
        output.Start(output.Lines[1].Id);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        h.Talker.Enqueue("Good question.");
        await h.Say("Can the list be empty?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 3);
        Assert.DoesNotContain("finish the opening", StateText(TalkerRequests(h)[2]));
    }

    /// Cut after the voice started but before a word of it was heard: the statement stays on screen, the opening is still
    /// owed, and the reply opens rather than "finishing" an opening that isn't in its history.
    [Fact]
    public async Task AnOpeningCutBeforeItsFirstWordIsStillOwed()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        output.HoldStarts();
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.Start();
        await Fakes.Eventually(() => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
        output.Start(output.Lines[0].Id);
        await Fakes.Eventually(async () => (await h.Snapshot()).ProblemRevealed);
        h.Talker.Enqueue("Yes, I can hear you. " + Harness.Intro);
        await h.Say("Hello, can you hear me? Is this thing on?", score: 0.95, speakingFor: 2);
        await h.Advance(2);
        await Fakes.Eventually(() => TalkerRequests(h).Count == 2 && output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        Assert.True(output.Lines[0].Stopped);
        Assert.True((await h.Snapshot()).ProblemRevealed, "the statement isn't hidden again");
        Assert.Equal(Phase.Intro, await h.Phase());
        var reply = StateText(TalkerRequests(h)[1]);
        Assert.Contains("Open the interview", reply);
        Assert.DoesNotContain("finish the opening", reply);
        output.Start(output.Lines[1].Id);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
    }

    /// [NEED_THINKER] on the reply that owes the opening: no holding line passes for it; the stock opening is said.
    [Fact]
    public async Task AStallOnTheOwedOpeningSaysTheStockOne()
    {
        var h = new Harness(thinkerEnabled: true);
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        h.Talker.Enqueue("[NEED_THINKER]");
        await h.Say("Hello?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually("heard", async () => await h.Phase() == Phase.Clarify);
        held.Open();
        var stock = await h.Read(e => e.Settings.Lines.IntroFallback);
        Assert.Equal(stock, (await h.Snapshot()).Transcript.FirstOrDefault(e => e.Speaker == Speaker.Interviewer)?.Text);
        Assert.Null(await h.Read(e => e.Stall));
    }

    /// A model switch while the opening's line was being written: the line ends on what was written, plays out and is heard,
    /// instead of waiting for words that never come.
    [Fact]
    public async Task AModelSwitchMidLineFinishesTheLine()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        var output = h.Output!;
        var mid = new Gate();
        var intro = ScriptedChatModel.Reply.Text(Harness.Intro);
        intro.PauseAfter = 8;
        intro.MidGate = mid;
        h.Talker.Enqueue(intro);
        await h.Engine.Start();
        await Fakes.Eventually("first sentence with the mouth", () => output.Lines.FirstOrDefault()?.Chunks.Count > 0);
        var other = new ScriptedChatModel();
        await h.Engine.ReplaceTalker(other, modelID: "other", effort: null, thinking: ThinkingMode.Disabled, maxTokens: 250);
        await Fakes.Eventually("the line's feed is done", () => output.Lines[0].FeedFinished);
        Assert.True(await h.Read(e => e.Utterance?.FeedDone) == true);
        output.Complete(output.Lines[0].Id);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        mid.Open();
        Assert.Equal("Hi, I'm Sam, thanks for joining.", (await h.Snapshot()).Transcript.FirstOrDefault()?.Text);
        Assert.Empty(other.Requests); // what was said is the opening
    }

    /// "The voice isn't playing" describes the latest line of the opening only: a new request for the opening clears it, so a
    /// sound that cancels that request gets the model asked again, not the problem shown without the opening.
    [Fact]
    public async Task ANewOpeningRequestClearsAnOldUnplayedLine()
    {
        var h = new Harness();
        await h.Engine.MarkOpeningUnplayed();
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        h.Talker.Enqueue(Harness.Intro);
        await Sound(h, noise: false);
        await Fakes.Eventually("asked again", () => TalkerRequests(h).Count == 2);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        held.Open();
        Assert.Equal(Harness.Intro, (await h.Snapshot()).Transcript.FirstOrDefault(e => e.Speaker == Speaker.Interviewer)?.Text);
    }

    /// Help opens on their work with the problem already shown: a sound over its first request asks nothing again, and a
    /// [WAIT] there says no stock opening.
    [Fact]
    public async Task HelpIsUnchanged()
    {
        var h = new Harness(talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, help: HelpTests.Seed());
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("I see your code.", gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => TalkerRequests(h).Count == 1);
        Assert.True((await h.Snapshot()).ProblemRevealed);
        await Sound(h, noise: false);
        await h.Advance(5);
        held.Open();
        Assert.Single(TalkerRequests(h));
        Assert.DoesNotContain((await h.Snapshot()).Transcript, e => e.Speaker == Speaker.Interviewer);
    }
}

internal static class IntroOwedEngineExtensions
{
    extension(InterviewEngine engine)
    {
        /// Test only: as if an earlier line of the opening had ended unplayed.
        public Task MarkOpeningUnplayed() => engine.Actor.Run(() => { engine.OpeningUnplayed = true; });
    }
}
