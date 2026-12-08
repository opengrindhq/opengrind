using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// Swift's top-level helpers of EngineTests.swift.
internal static class EngineTestHelpers
{
    /// The user content of a request's last user message, block by block.
    public static List<string> LastUserBlocks(ChatRequest r)
    {
        var m = r.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.User);
        if (m is null) return [];
        return m.Content.OfType<ContentBlock.Text>().Select(t => t.Value).ToList();
    }

    public static string StateText(ChatRequest r) => r.Messages.LastOrDefault()?.Text ?? "";

    /// Swift's `==` on `ChatMessage`: a record's list is compared by reference in C#, so compare the blocks.
    public static bool Same(ChatMessage? a, ChatMessage? b) =>
        a is not null && b is not null && a.Role == b.Role && a.TurnScoped == b.TurnScoped && a.CacheBreakpoint == b.CacheBreakpoint
        && a.Content.SequenceEqual(b.Content);

    public static List<ChatMessage.RoleType> Roles(ChatRequest r) => r.Messages.Select(m => m.Role).ToList();

    /// The conversation's messages, copied on the engine's scheduler.
    public static Task<List<ChatMessage>> History(Harness h) => h.Read(e => e.Conversation.Messages.ToList());

    public static List<TalkerReplyRecord> ReplyRecordsOf(Harness h) => h.ReplyRecords;
}

// MARK: - Intro and turn-taking

public class EngineTurnTakingTests
{
    private static readonly ChatMessage.RoleType U = ChatMessage.RoleType.User, S = ChatMessage.RoleType.System, A = ChatMessage.RoleType.Assistant;

    [Fact]
    public async Task IntroPresentsTheProblemAndMovesToClarify()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var snap = await h.Snapshot();
        Assert.True(snap.ProblemRevealed);
        Assert.Equal(Phase.Clarify, snap.Phase);
        var r = h.TalkerRequests.First();
        Assert.True(r.Model == "claude-haiku-5-5" && r.Thinking == ThinkingMode.Disabled && r.Effort == Effort.Low && r.MaxTokens == 250);
        Assert.True(r.Purpose == ChatRequest.PurposeType.Talker && r.System.Count == 1 && r.System[0].Cache);
        Assert.Equal("[the candidate joins the call]", r.Messages.First().Text);
        Assert.True(r.Messages.Last().Role == S && r.Messages.Last().TurnScoped);
        Assert.Contains("Open the interview", StateText(r));
        var output = h.Output!;
        Assert.Contains("It's on your screen now", output.Lines.First().Text);
        Assert.Equal(Speaker.Interviewer, snap.Transcript.First().Speaker);
        Assert.Equal(Harness.Intro, snap.Transcript.First().Text);
        Assert.True(output.Prepared.Contains("Okay.") && output.Prepared.Contains("I see.")
            && output.Prepared.Contains("Sorry, let me stop you there."));
        var input = h.Input!;
        Assert.True(input.Started);
        await Fakes.Eventually(() =>
            input.VocabularyCalls.FirstOrDefault()?.SequenceEqual(SpeechVocabulary.Terms([], Fixtures.Dossier.Vocabulary, [])) == true);
        await Fakes.Eventually(() => input.SpeakingCalls.Take(2).SequenceEqual([true, false]));
        Assert.Equal(1, snap.Usage.ByPurpose.GetValueOrDefault(ChatRequest.PurposeType.Talker)?.Calls);
        Assert.True(snap.EstimatedCostUSD > 0);
    }

    [Fact]
    public async Task ClarifyingQuestionIsAnsweredWithASpeculativeStart()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("No, there's always at least one value.");
        await h.Say("Can the list be empty?", score: 0.9);
        await Fakes.Eventually("speculative request", () => h.Talker.RequestCount == 2);
        await Fakes.Settle();  // quiet: nothing is spoken before the end of the turn
        Assert.True(h.Output!.Lines.Count == 1, "nothing is spoken before end of turn");

        await h.Advance(0.25);
        await Fakes.Eventually("answer spoken", () => h.Output!.Lines.Count == 2);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        Assert.True(h.Talker.RequestCount == 2, "the speculative request was reused, not repeated");
        var r = h.TalkerRequests[1];
        Assert.Equal([U, S, A, U, S], Roles(r));
        Assert.Equal(Harness.Intro, r.Messages[2].Text);
        Assert.Equal(["Can the list be empty?"], LastUserBlocks(r));
        Assert.True(r.Messages[3].CacheBreakpoint && !r.Messages[0].CacheBreakpoint);
        var snap = await h.Snapshot();
        Assert.True(snap.LatestLatency?.Speculative == true);
        Assert.NotNull(snap.LatestLatency?.FirstAudioAt);
        Assert.Equal([Speaker.Interviewer, Speaker.Candidate, Speaker.Interviewer], snap.Transcript.Select(e => e.Speaker));
        Assert.Equal("Can the list be empty?", snap.Transcript[1].Text);
        Assert.Equal(1, h.Input!.CommitCount);
    }

    [Fact]
    public async Task SpeculativeRequestIsCancelledWhenTheCandidateResumes()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var gate = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("This should never be heard.", gate: gate));
        h.Talker.Enqueue("Okay. What does sorting cost you?");
        await h.Say("So I think we sort it", score: 0.7);
        await Fakes.Eventually("speculative request", () => h.Talker.RequestCount == 2);

        h.Input!.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        await Fakes.Eventually("cancelled", () => h.Talker.CancelledCount == 1);
        gate.Open();
        await h.Advance(1);
        Assert.Single(h.Output!.Lines);

        h.Input!.Send(new SpeechInputEvent.Partial("so i think we sort it and scan from both ends", h.Clock.Now));
        var pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.9, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("So I think we sort it and scan from both ends.", 0, pause));
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        await h.Advance(0.75);   // a statement waits the mid-score silence even at 0.9
        await h.SpokenLine(2);
        Assert.Equal("Okay. What does sorting cost you?", h.Output!.Lines[1].Text);
        Assert.Equal(["So I think we sort it and scan from both ends."], LastUserBlocks(h.TalkerRequests[2]));
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        var history = await History(h);
        Assert.DoesNotContain(history, m => m.Text.Contains("This should never", StringComparison.Ordinal));
        Assert.Equal([new ContentBlock.Text("So I think we sort it and scan from both ends.")],
            history.Where(m => m.Role == U).Last().Content);
    }

    [Fact]
    public async Task MidScoreWaitsSevenHundredMilliseconds()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Say("I want to check all pairs first.", score: 0.55);
        await h.Advance(0.5);
        await Fakes.Settle();  // quiet: no speculative start this early
        Assert.True(h.Talker.RequestCount == 1, "0.55 is below the speculative threshold and 0.5 s is too early");
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Equal(5, h.TalkerRequests[1].Messages.Count);
    }

    [Fact]
    public async Task ContinuationWordExtendsTheWait()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Say("So I would sort it with", score: 0.9);
        await Fakes.Settle();  // quiet: no speculative start on a dangling clause
        Assert.True(h.Talker.RequestCount == 1, "no speculative start on a dangling clause");
        await h.Advance(0.75);
        await Fakes.Settle();  // quiet: still no request before the pause is long enough
        Assert.Equal(1, h.Talker.RequestCount);
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
    }

    /// A recorded interview: "Then we" got a new question 4 s later.
    [Fact]
    public async Task StoppingMidThoughtWaitsTwelveSecondsAndSaysSo()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("[WAIT]");
        await h.Say("If it's bigger than the top, then we", score: 0.97);
        await h.Advance(11.5, step: 0.5);
        await Fakes.Settle();  // quiet: no reply this soon
        Assert.True(h.Talker.RequestCount == 1, "a reply this soon would take the thought away");
        await h.Advance(0.75);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Contains("They stopped mid-sentence", StateText(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task ResumingWithinTheWaitIsOneTurn()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Mm-hm.");
        await h.Say("So when a bigger value comes in, then we", score: 0.9);
        await h.Advance(8, step: 0.5);
        await h.Say("So when a bigger value comes in, then we pop the top and push it.", score: 0.95);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.DoesNotContain("They stopped mid-sentence", StateText(h.TalkerRequests[1]));
    }

    /// The voices can't say "Hmm" (docs/mac/modules/audio.md): the caption and history keep it,
    /// the mouth never gets it, and a line that is only "Hmm." still ends.
    [Fact]
    public async Task HmmIsShownButNotSaid()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Hmm.");
        await h.Say("I'd sort it first and then scan from both ends.", score: 0.9);
        await h.Advance(0.75);
        await h.SpokenLine(2);
        Assert.Empty(h.Output!.Lines[1].Chunks);
        Assert.Equal("Hmm.", (await h.Snapshot()).Transcript.Last().Text);

        h.Talker.Enqueue("Okay. Hmm, what does the sort cost you?");
        await h.Say("Then the scan is linear.", score: 0.9);
        await h.Advance(0.75);
        await h.SpokenLine(3);
        Assert.Equal(["Okay.", "What does the sort cost you?"], h.Output!.Lines[2].Chunks);
        Assert.Equal("Okay. Hmm, what does the sort cost you?", (await h.Snapshot()).Transcript.Last().Text);
        Assert.Equal("Okay. Hmm, what does the sort cost you?", (await History(h)).Last().Text);
    }

    [Fact]
    public async Task ThinkingAloudWhileCodingGetsWaitAndStaysInHistory()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("[TO_CODING] Sounds good. Go ahead and code it.");
        await h.Say("I'll keep the values I've seen in a set and check both partners for each new one. That's linear.", score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Coding);
        await h.SpokenLine(2);
        Assert.Equal("Sounds good. Go ahead and code it.", h.Output!.Lines[1].Text);

        h.Talker.Enqueue("[WAIT]");
        await h.Say("okay so now I loop over each of", score: 0.3);
        await h.Advance(3);
        await Fakes.Settle();  // quiet: no request before 3.3 s
        Assert.True(h.Talker.RequestCount == 2, "coding + low score + continuation = 3.3 s");
        await h.Advance(0.5);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        await Fakes.Eventually(async () => await h.Read(e => e.Run) is null);
        await Fakes.Settle();  // quiet: [WAIT] says nothing
        Assert.True(h.Output!.Lines.Count == 2, "[WAIT] says nothing");
        Assert.Equal(InterviewerState.Listening, (await h.Snapshot()).Interviewer);
        var history = await History(h);
        Assert.Equal(U, history.Last().Role);
        Assert.Contains("loop over each of", history.Last().Text);
        Assert.Empty(ConversationTests.PlacementViolations(history));
        var record = h.ReplyRecords.LastOrDefault();
        Assert.True(record?.Tags.SequenceEqual([ControlTag.Wait]) == true && record.Spoken is null);
    }

    [Fact]
    public async Task EmptyRecognitionIsNotATurn()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.9, h.Clock.Now));
        await h.Advance(1.5);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        await Fakes.Settle();  // quiet: no request and no line for it
        Assert.Equal(1, h.Talker.RequestCount);
        Assert.Single((await h.Snapshot()).Transcript);
    }

    [Fact]
    public async Task SpeakingAgainBeforeTheReplyIsHeardKeepsBothParts()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var gate = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never heard.", gate: gate));
        await h.Say("I'd use a set.", score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(async () => (await h.Snapshot()).Interviewer == InterviewerState.Thinking);
        h.Talker.Enqueue("Okay. Why a set?");
        await h.Say("Because lookups are constant time.", score: 0.9);
        await Fakes.Eventually(() => h.Talker.CancelledCount == 1);
        await h.Advance(0.75);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        gate.Open();
        Assert.Equal("Okay. Why a set?", h.Output!.Lines[1].Text);
        var r = h.TalkerRequests.Last();
        Assert.Equal(["I'd use a set.", "Because lookups are constant time."], LastUserBlocks(r));
        Assert.Empty(ConversationTests.PlacementViolations(r.Messages));
    }

    /// The structural rules. A refused tag's reply is never spoken: the talker is asked again
    /// (the second reply in each `turn`); the guards' other rules are in EngineGuardTests.
    [Fact]
    public async Task PhaseTagsMoveForwardOnlyAndCannotSkipCoding()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        async Task Turn(string say, int lines, params string[] replies)
        {
            foreach (var reply in replies) h.Talker.Enqueue(reply);
            await h.Say(say, score: 0.9);
            await h.Advance(0.75);
            await Fakes.Eventually($"line {lines}", () => h.Output!.Lines.Count == lines);
            await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        }
        await Turn("Can we skip to the follow-ups?", 2,
            "[TO_FOLLOWUPS] Let's talk about scale.", "Let's stay with this one. Any questions?");
        Assert.Equal(Phase.Clarify, await h.Phase());
        Assert.Equal("Let's stay with this one. Any questions?", h.Output!.Lines[1].Text);
        await Turn("I think I've got it.", 3, "[END] Thanks, that's all.", "Okay. What's your first idea?");
        await Fakes.Settle();  // quiet: [END] isn't accepted in clarify
        Assert.False(await h.Read(e => e.Ended), "[END] isn't accepted in clarify");
        Assert.DoesNotContain(h.Output!.Lines, l => l.Text.Contains("that's all", StringComparison.Ordinal));
        await Turn("I'll keep a set of the values I've seen, and for each new value check whether its partner is in it.", 4,
            "[TO_CODING] Go ahead.");
        Assert.Equal(Phase.Coding, await h.Phase());
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    seen = set()\n    return False");
        await Turn("I'm done.", 5, "[TO_TESTING] Walk me through the first example.");
        Assert.Equal(Phase.Testing, await h.Phase());
        await Turn("Back to approach?", 6, "[TO_CODING] Sure.");
        Assert.True(await h.Phase() == Phase.Testing, "phases never go back");
        Assert.True(h.Output!.Lines[5].Text == "Sure.", "a tag that isn't a move is dropped and the rest is said");
        var marks = (await h.Engine.ReportInput()).PhaseTimeline.Select(m => m.Phase);
        Assert.Equal([Phase.Intro, Phase.Clarify, Phase.Coding, Phase.Testing], marks);
    }
}

// MARK: - Barge-in

public class EngineBargeInTests
{
    private static readonly ChatMessage.RoleType U = ChatMessage.RoleType.User, S = ChatMessage.RoleType.System, A = ChatMessage.RoleType.Assistant;

    /// Starts an interview and leaves a long interviewer line playing (manual playback).
    private static async Task<(Harness, FakeSpeechOutput.Line)> HarnessWithLinePlaying(
        string reply = "So the first thing to notice is that values can repeat. That matters for how you store them.")
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual);
        await h.StartThroughIntro();
        h.Talker.Enqueue(reply);
        await h.Say("Where should I start?", score: 0.9);
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 2 && h.Output!.Lines[1].FeedFinished);
        // The engine must have heard that the line is audible: speech over a line nobody has heard
        // yet abandons it (`abandonUnheardReply`), so a test that talked over it before the
        // playback event arrived saw the line stopped by one word (about one run in 25).
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.AudibleAt) is not null);
        return (h, h.Output!.Lines[1]);
    }

    private static List<string> BargeInOutcomes(Harness h) =>
        h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.BargeIn b ? b.Outcome : null).OfType<string>().ToList();

    [Fact]
    public async Task BackchannelAndEchoDoNotStopTheInterviewer()
    {
        var (h, _) = await HarnessWithLinePlaying();
        var commitsBefore = h.Input!.CommitCount;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("mm-hm", h.Clock.Now));
        await h.Advance(0.5);
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.Empty(h.Output!.Stops);
        await Fakes.Eventually(() => h.Input!.CommitCount == commitsBefore + 1);

        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("values can repeat", h.Clock.Now));
        await h.Advance(0.75);
        await Fakes.Settle();  // quiet: the line isn't stopped by its own echo
        Assert.True(h.Output!.Stops.Count == 0, "the interviewer's own words are echo on speakers");
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.True(await h.Read(e => e.Utterance) is not null, "still speaking");
        Assert.Equal(["backchannel", "echo"], BargeInOutcomes(h));
    }

    [Fact]
    public async Task TakeoverStopsTheLineAndHistoryKeepsOnlyWhatWasHeard()
    {
        var (h, line) = await HarnessWithLinePlaying();
        h.Output!.Progress(line.Id, heard: "So the first thing to notice");
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("wait", h.Clock.Now));
        await h.Advance(0.5);
        await Fakes.Settle();  // quiet: one word doesn't stop the line
        Assert.True(h.Output!.Stops.Count == 0, "one word isn't enough on speakers");
        h.Input!.Send(new SpeechInputEvent.Partial("wait can they be negative", h.Clock.Now));
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);

        var cut = (await h.Snapshot()).Transcript.LastOrDefault(e => e.Speaker == Speaker.Interviewer);
        Assert.NotNull(cut);
        Assert.Equal("So the first thing to notice", cut.Text);
        Assert.True(cut.Interrupted);
        Assert.True(cut.PlannedText?.StartsWith("So the first thing to notice is that values can repeat.", StringComparison.Ordinal) == true);
        // Truncated before it went into history, never rewritten after.
        var history = await History(h);
        Assert.True(Same(history.Last(), ChatMessage.Assistant("So the first thing to notice —")));

        h.Talker.Enqueue("They can, yes.");
        var pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.9, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("Wait, can they be negative?", 0, pause));
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        var r = h.TalkerRequests[2];
        Assert.Equal([U, S, A, U, S, A, U, S], Roles(r));
        Assert.True(Same(r.Messages[5], ChatMessage.Assistant("So the first thing to notice —")));
        Assert.Equal(["[cuts in]", "Wait, can they be negative?"], LastUserBlocks(r));
        Assert.Empty(ConversationTests.PlacementViolations(r.Messages));
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3);
    }

    [Fact]
    public async Task HeadphonesTakeOverOnOneWord()
    {
        var (h, line) = await HarnessWithLinePlaying();
        await h.Engine.SetOutputRoute(OutputRoute.Headphones);
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("wait", h.Clock.Now));
        await Fakes.Settle();  // quiet: the line isn't stopped before 250 ms
        Assert.True(h.Output!.Stops.Count == 0, "not before 250 ms");
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Stops.SequenceEqual([line.Id]));
    }

    // MARK: Short answers over the line
    //
    // The streaming recogniser often gives a short phrase no partial, and the pause is reported
    // before the re-decode: the turn used to be committed, and so thrown away, at that pause. The
    // recorded Learn session lost two short answers that way. These tests send the ears'
    // events in the order a real pause brings them: onset, pause, score, then evidence and re-decode.

    /// A weak voice that the recogniser was sure of: a thump heard as words.
    private static SpeechEvidence Thump => new(
        speechSeconds: 0.5, voicedSeconds: 0.1, peakVoice: 0.6f, meanVoice: 0.3f, peakAboveFloorDB: 25,
        recognizerConfidence: 0.85f, streamingHeard: false);

    /// Speech over the line that pauses with no partial; the re-decode comes only when
    /// `decode` says so. Returns the turn's onset and pause.
    private static async Task<(double Start, double Pause)> SpeechOverTheLine(Harness h, double duration = 0.6)
    {
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(duration);
        var pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.9, pause));
        await Fakes.Settle();
        return (start, pause);
    }

    private static void Decode(Harness h, string text, SpeechEvidence evidence, (double Start, double Pause) at)
    {
        h.Input!.Send(new SpeechInputEvent.Evidence(evidence));
        h.Input!.Send(new SpeechInputEvent.Transcript(text, at.Start, at.Pause));
    }

    [Fact]
    public async Task AShortAnswerWithNoPartialStopsTheLineAndIsAnswered()
    {
        var (h, line) = await HarnessWithLinePlaying();
        h.Output!.Progress(line.Id, heard: "So the first thing to notice");
        var commits = h.Input!.CommitCount;
        var at = await SpeechOverTheLine(h);
        Assert.True(await h.Read(e => e.Turn?.Overlap) == true, "no words yet: kept for its re-decode, not committed");
        Assert.Equal(commits, h.Input!.CommitCount);
        Assert.Empty(h.Output!.Stops);

        h.Talker.Enqueue("Right, a hash map.");
        Decode(h, "Use a hash map.", Heard.PlainYes, at);
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["[cuts in]", "Use a hash map."], LastUserBlocks(h.TalkerRequests.Last()));
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3);
        Assert.Contains((await h.Snapshot()).Transcript, e => e.Speaker == Speaker.Candidate && e.Text == "Use a hash map.");
    }

    // MARK: A stop that wasn't speech
    //
    // A recorded Learn session, on speakers: seven of eight stops were the line's own
    // echo, re-decoded as new words the recogniser was unsure of ("There's an excuse.", 0.60). The echo filter dropped each once the line had stopped, and the room then sat silent
    // until the learner spoke ("Why do you pause?").

    /// Echo over the line that stops it, then is dropped as echo once the line has stopped. The
    /// live recogniser heard words in it, so it isn't caught before the stop
    /// (`echoOnlyTheRedecodeHeardDoesNotStopTheLine`).
    private static async Task EchoStopsTheLine(Harness h, FakeSpeechOutput.Line line)
    {
        var at = await SpeechOverTheLine(h);
        var echo = Heard.PlainYes;
        echo.RecognizerConfidence = 0.6f;
        echo.StreamingHeard = true;
        Decode(h, "There's an excuse.", echo, at);
        await Fakes.Eventually("stopped", () => h.Output!.Stops.Contains(line.Id));
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
    }

    [Fact]
    public async Task AStopThatTurnsOutToBeEchoIsCarriedOnFrom()
    {
        var (h, line) = await HarnessWithLinePlaying();
        h.Output!.Progress(line.Id, heard: "So the first thing to notice");
        h.Talker.Enqueue("So the first thing to notice is that values can repeat.");
        await EchoStopsTheLine(h, line);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["There's an excuse."], (await h.Snapshot()).DroppedFragments.Select(f => f.Text));
        var r = h.TalkerRequests[2];
        Assert.Contains("A sound on their side stopped your last line partway through", StateText(r));
        Assert.False(LastUserBlocks(r).Contains("[cuts in]"), "they didn't cut in");
        Assert.Equal(["takeOver", "falseCut"], BargeInOutcomes(h).TakeLast(2));
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3);
    }

    [Fact]
    public async Task ASecondFalseStopSoonAfterWaitsAsBefore()
    {
        var (h, line) = await HarnessWithLinePlaying();
        h.Output!.Progress(line.Id, heard: "So the first thing to notice");
        h.Talker.Enqueue("So the first thing to notice is that values can repeat. Can they?");
        await EchoStopsTheLine(h, line);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        var again = h.Output!.Lines[2];
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.AudibleAt) is not null);
        h.Output!.Progress(again.Id, heard: "So the first thing");
        await EchoStopsTheLine(h, again);
        await h.Advance(1);
        await Fakes.Settle();  // quiet: no third request within ten seconds
        Assert.True(h.Talker.RequestCount == 3, "within ten seconds of the last: no loop");
    }

    [Fact]
    public async Task AShortAnswerDecodedAfterTheLineHasEndedIsAnswered()
    {
        var (h, line) = await HarnessWithLinePlaying();
        var at = await SpeechOverTheLine(h);
        h.Output!.Complete(line.Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        h.Talker.Enqueue("Right, a hash map.");
        Decode(h, "Use a hash map.", Heard.PlainYes, at);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.True(LastUserBlocks(h.TalkerRequests.Last()).SequenceEqual(["Use a hash map."]), "an ordinary turn: the line was not cut");
        Assert.Empty(h.Output!.Stops);
    }

    [Fact]
    public async Task OneWordTooLittleToStopTheLineIsAnsweredWhenTheLineEnds()
    {
        var (h, line) = await HarnessWithLinePlaying();
        var at = await SpeechOverTheLine(h);
        Decode(h, "Seven.", Heard.PlainYes, at);
        await Fakes.Settle();  // quiet: one word doesn't stop the line on speakers
        Assert.True(h.Output!.Stops.Count == 0, "one word isn't enough to stop the line on speakers");
        Assert.True(await h.Read(e => e.Turn?.Overlap) == true, "…but it stays a turn");
        h.Talker.Enqueue("Seven, yes.");
        h.Output!.Complete(line.Id);
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["Seven."], LastUserBlocks(h.TalkerRequests.Last()));
        Assert.Empty(h.Output!.Stops);
    }

    /// The line's own words, or ones that sound like them, are echo however sure the recogniser was.
    [Theory]
    [InlineData("Values can repeat.")]
    [InlineData("Value can repeats.")]
    public async Task TheLinesOwnEchoWithNoPartialIsStillDropped(string words)
    {
        var (h, _) = await HarnessWithLinePlaying();
        var commits = h.Input!.CommitCount;
        var at = await SpeechOverTheLine(h, 0.75);
        Decode(h, words, Heard.PlainYes, at);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.True(h.Output!.Stops.Count == 0, "the interviewer's own words are echo on speakers");
        // The ears get commands through a stream of their own, so the count can trail the engine's state for a moment.
        await Fakes.Eventually("the ears start a fresh turn", () => h.Input!.CommitCount == commits + 1);
        await Fakes.Settle();  // quiet: no second fresh turn
        Assert.True(h.Input!.CommitCount == commits + 1, "one fresh turn, not two");
        Assert.Equal(["echo"], BargeInOutcomes(h));
        Assert.True(await h.Read(e => e.Utterance) is not null, "still speaking");
        Assert.Equal(2, h.Talker.RequestCount);
    }

    /// Short answers are the ones the recogniser finds hardest: most real turns in the recorded sessions
    /// with no partial (2 Nov) scored under the 0.8 that marks a tail of the line as echo. Words
    /// the line doesn't have, over its middle, that the live recogniser heard too, are not judged
    /// on that.
    [Fact]
    public async Task AnAnswerTheRecogniserWasUnsureOfIsStillHeardOverTheLine()
    {
        var (h, line) = await HarnessWithLinePlaying();
        var at = await SpeechOverTheLine(h);
        var unsure = Heard.PlainYes;
        unsure.RecognizerConfidence = 0.62f;
        unsure.StreamingHeard = true;
        Decode(h, "Use a hash map.", unsure, at);
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
    }

    /// A recorded Learn session, on speakers: ten stops in four minutes, seven of them
    /// the line's echo that only the re-decode made words of, each dropped once the line had
    /// stopped and followed by the cut sentence said again. Now the line plays on.
    [Fact]
    public async Task EchoOnlyTheRedecodeHeardDoesNotStopTheLine()
    {
        var (h, _) = await HarnessWithLinePlaying();
        var commits = h.Input!.CommitCount;
        var at = await SpeechOverTheLine(h, 1.2);
        var echo = Heard.PlainYes;
        echo.RecognizerConfidence = 0.59f;
        echo.StreamingHeard = false;
        Decode(h, "If you open the dollar, we've got a lot of red.", echo, at);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.Empty(h.Output!.Stops);
        // The ears get commands through a stream of their own, so the count can trail the engine's state for a moment.
        await Fakes.Eventually("the ears start a fresh turn", () => h.Input!.CommitCount == commits + 1);
        await Fakes.Settle();  // quiet: no second fresh turn
        Assert.True(h.Input!.CommitCount == commits + 1, "one fresh turn, not two");
        Assert.Equal(["echo"], BargeInOutcomes(h));
        Assert.Equal(["If you open the dollar, we've got a lot of red."], (await h.Snapshot()).DroppedFragments.Select(f => f.Text));
        Assert.True(await h.Read(e => e.Utterance) is not null, "still speaking");
        await h.Advance(1);
        await Fakes.Settle();  // quiet: nothing is asked again
        Assert.True(h.Talker.RequestCount == 2, "nothing to answer, nothing to say again");
    }

    /// "My category." over the line, 12 Nov: no partial, but the re-decode was sure of it (0.82).
    [Fact]
    public async Task WordsOnlyTheRedecodeHeardStillStopTheLineWhenItIsSure()
    {
        var (h, line) = await HarnessWithLinePlaying();
        var at = await SpeechOverTheLine(h);
        var sure = Heard.PlainYes;
        sure.RecognizerConfidence = 0.82f;
        sure.StreamingHeard = false;
        h.Talker.Enqueue("Your category, right.");
        Decode(h, "My category.", sure, at);
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
    }

    [Fact]
    public async Task AThumpHeardAsWordsDoesNotStopTheLine()
    {
        var (h, _) = await HarnessWithLinePlaying();
        var at = await SpeechOverTheLine(h, 0.75);
        Decode(h, "Orfend lasted.", Thump, at);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.Empty(h.Output!.Stops);
        Assert.Equal(["Orfend lasted."], (await h.Snapshot()).DroppedFragments.Select(f => f.Text));
        Assert.Equal(2, h.Talker.RequestCount);
    }

    [Theory]
    [InlineData("Mm-hm.")]
    [InlineData("Okay.")]
    [InlineData("Yeah, got it.")]
    public async Task ABackchannelWithNoPartialDoesNotInterrupt(string words)
    {
        var (h, _) = await HarnessWithLinePlaying();
        var commits = h.Input!.CommitCount;
        var at = await SpeechOverTheLine(h);
        Decode(h, words, Heard.PlainYes, at);
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        Assert.Empty(h.Output!.Stops);
        await Fakes.Eventually("the ears start a fresh turn", () => h.Input!.CommitCount == commits + 1);
        Assert.Equal(["backchannel"], BargeInOutcomes(h));
        Assert.True(await h.Read(e => e.Utterance) is not null, "still speaking");
    }

    [Fact]
    public async Task ARedecodeWithNoWordsEndsTheTurn()
    {
        var (h, _) = await HarnessWithLinePlaying();
        var commits = h.Input!.CommitCount;
        var at = await SpeechOverTheLine(h);
        h.Input!.Send(new SpeechInputEvent.Transcript("", at.Start, at.Pause));
        await Fakes.Eventually(async () => await h.Read(e => e.Turn) is null);
        await Fakes.Eventually("the ears start a fresh turn", () => h.Input!.CommitCount == commits + 1);
        Assert.Empty(h.Output!.Stops);
        Assert.Equal(["keepListening"], BargeInOutcomes(h));
    }

    [Fact]
    public async Task HeadphonesTakeOverOnAWordWithNoPartialToo()
    {
        var (h, line) = await HarnessWithLinePlaying();
        h.Output!.Progress(line.Id, heard: "So the first thing to notice");
        await h.Engine.SetOutputRoute(OutputRoute.Headphones);
        var at = await SpeechOverTheLine(h, 0.5);
        Assert.True(h.Output!.Stops.Count == 0, "no words yet");
        h.Talker.Enqueue("Seven, yes.");
        Decode(h, "Seven.", Heard.PlainYes, at);
        await Fakes.Eventually("stopped", () => h.Output!.Stops.SequenceEqual([line.Id]));
        await h.Advance(1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal(["[cuts in]", "Seven."], LastUserBlocks(h.TalkerRequests.Last()));
    }

    // The ears raise their thresholds while the interviewer talks so that his echo isn't heard as
    // the candidate. Headphones carry no echo: the engine doesn't ask for the raise there.

    [Fact]
    public async Task TheEarsAreToldTheInterviewerIsSpeakingOnSpeakersAndUnknownRoutes()
    {
        foreach (var route in new[] { OutputRoute.Speakers, OutputRoute.Unknown })
        {
            var s = new EngineSettings();
            s.OutputRoute = route;
            var h = new Harness(settings: s);
            await h.StartThroughIntro();
            await Fakes.Eventually($"{route}", () => h.Input!.SpeakingCalls.Contains(true));
        }
    }

    [Fact]
    public async Task TheEarsKeepTheirThresholdsOnHeadphones()
    {
        var s = new EngineSettings();
        s.OutputRoute = OutputRoute.Headphones;
        var h = new Harness(settings: s);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Right, go on.");
        await h.Say("A hash map.", score: 0.9);
        await h.Advance(1);
        await h.SpokenLine(2);
        await Fakes.Settle();  // quiet: nothing raises the echo guard
        Assert.False(h.Input!.SpeakingCalls.Contains(true), "no echo to guard against: nothing raised");
    }

    [Fact]
    public async Task ARouteChangeDuringALineMovesTheEarsAtOnce()
    {
        var (h, _) = await HarnessWithLinePlaying();
        await Fakes.Eventually(() => h.Input!.SpeakingCalls.LastOrDefault() == true);
        await h.Engine.SetOutputRoute(OutputRoute.Headphones);
        await Fakes.Eventually("lowered", () => h.Input!.SpeakingCalls is [.., false]);
        await h.Engine.SetOutputRoute(OutputRoute.Speakers);
        await Fakes.Eventually("raised again", () => h.Input!.SpeakingCalls is [.., true]);
    }

    [Fact]
    public async Task NothingHeardMeansNoInterviewerTurnInHistory()
    {
        var (h, line) = await HarnessWithLinePlaying();
        await h.Engine.SetOutputRoute(OutputRoute.Headphones);
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("sorry go on", h.Clock.Now));
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Stops.SequenceEqual([line.Id]));
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        var snap = await h.Snapshot();
        Assert.DoesNotContain(snap.Transcript, e => e.Speaker == Speaker.Interviewer && e.Text.Length == 0);
        Assert.Single(snap.Transcript, e => e.Speaker == Speaker.Interviewer);
        var history = await History(h);
        Assert.True(history.Last().Role == U, "the unheard reply left no assistant turn");
        Assert.Empty(ConversationTests.PlacementViolations(history));
    }
}

// MARK: - Silence, cut-ins, backchannels

public class EngineTimingTests
{
    [Fact]
    public async Task SilenceGetsOneNudgeThenWaitsLonger()
    {
        var h = new Harness(talkerFallback: _ => ScriptedChatModel.Reply.Text("Take your time. What are you thinking?"));
        await h.StartThroughIntro();
        await h.Advance(74, step: 1);
        Assert.Equal(1, h.Talker.RequestCount);
        await h.Advance(1.5, step: 0.5);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        var r = h.TalkerRequests[1];
        Assert.Equal(["[silent for 75 s]"], LastUserBlocks(r));
        Assert.Contains("Nudge gently", StateText(r));
        await h.SpokenLine(2);
        await h.Advance(80, step: 1);
        Assert.True(h.Talker.RequestCount == 2, "after a nudge the next one waits 90 s");
        await h.Advance(11, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
    }

    [Fact]
    public async Task NudgeAnsweredWithWaitIsNotRetriedEveryTick()
    {
        var h = new Harness();   // talker falls back to [WAIT]
        await h.StartThroughIntro();
        await h.Advance(76, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        await h.Advance(60, step: 1);
        Assert.Equal(2, h.Talker.RequestCount);
        await h.Advance(31, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
    }

    [Fact]
    public async Task LetMeThinkPausesTheSilenceTimers()
    {
        var h = new Harness(talkerFallback: _ => ScriptedChatModel.Reply.Text("Sure, take your time."));
        await h.StartThroughIntro();
        await h.Say("Hmm, let me think about this for a moment.", score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        Assert.Contains("They asked for time to think", StateText(h.TalkerRequests[1]));
        await h.SpokenLine(2);
        Assert.True(h.Talker.RequestCount == 2, "the speculative request already carried the directive");
        await h.Advance(100, step: 1);
        Assert.True(h.Talker.RequestCount == 2, "no nudge inside the 90 s pause");
        await h.Advance(55, step: 1);
        Assert.True(h.Talker.RequestCount == 2, "the nudge's own 75 s start when the pause ends");
        await h.Advance(12, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.DoesNotContain("They asked for time to think", StateText(h.TalkerRequests[2]));
    }

    [Fact]
    public async Task CodingSilenceCountsTypingAsActivity()
    {
        var h = new Harness(talkerFallback: _ => ScriptedChatModel.Reply.Text("Talk me through where you are."));
        await h.StartThroughIntro();
        h.Talker.Enqueue("[TO_CODING] Go ahead.");
        await h.Say(Harness.Approach, score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Coding);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        await h.Advance(100, step: 5);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    seen = set()");
        await h.Advance(140, step: 5);
        Assert.True(h.Talker.RequestCount == 2, "typing reset the 150 s timer");
        await h.Advance(15, step: 5);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.Equal("[no typing or talking for 2:30]", LastUserBlocks(h.TalkerRequests[2]).LastOrDefault());
        Assert.Contains("Talk me through where you are.", StateText(h.TalkerRequests[2]));
    }

    [Fact]
    public async Task MisunderstandingCutsInAtABreathPause()
    {
        var advice = new Notebook.CutInAdvice(should: true, reason: CutInReason.Misunderstanding, confidence: 0.9, line: "What does the function need to return?");
        var h = new Harness(notebook: Fixtures.Notebook(cutIn: advice), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Say("So I need to return the two positions.", score: 0.9);
        await h.Advance(0.75);
        await h.SpokenLine(2);
        await h.Advance(1.25);
        await Fakes.Eventually("notebook", async () => await h.Read(e => e.PendingCutIn) is not null);

        h.Talker.Enqueue("What does the function need to return?");
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial("so i'll collect the indices of every pair that", start));
        await h.Advance(5);
        var pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.2, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("So I'll collect the indices of every pair that", start, pause));
        await h.Advance(0.25);
        await Fakes.Settle();  // quiet: no line before the breath pause
        Assert.True(h.Output!.Lines.Count == 2, "not before a 300 ms breath pause");
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        Assert.Equal(["Sorry, let me stop you there.", "What does the function need to return?"], h.Output!.Lines[2].Chunks);
        var r = h.TalkerRequests.Last();
        Assert.Contains("You have just interrupted them", StateText(r));
        Assert.Contains("solving a different problem", StateText(r));
        Assert.Equal("So I'll collect the indices of every pair that", LastUserBlocks(r).LastOrDefault());
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        Assert.Null(await h.Read(e => e.PendingCutIn));
        var history = await History(h);
        Assert.True(Same(history.Last(), ChatMessage.Assistant("Sorry, let me stop you there. What does the function need to return?")));
    }

    [Fact]
    public async Task NeverCutsInWhileCodingForAWrongApproach()
    {
        var advice = new Notebook.CutInAdvice(should: true, reason: CutInReason.WrongApproach, confidence: 0.95, line: "What about duplicates?");
        var h = new Harness(notebook: Fixtures.Notebook(cutIn: advice), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[TO_CODING] Go ahead.");
        await h.Say("I'll sort the values first, then compare each one with its neighbour and check the gap is k.", score: 0.9);
        await h.Advance(0.75);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Coding);
        await h.Advance(1.5);
        await Fakes.Eventually(async () => await h.Read(e => e.PendingCutIn) is not null);
        var lines = h.Output!.Lines.Count;
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial("so now i compare each neighbour with the next one", start));
        await h.Advance(6);
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.1, h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Transcript("So now I compare each neighbour with the next one", start, h.Clock.Now));
        await h.Advance(1);
        await Fakes.Settle();  // quiet: no cut-in and no new line
        Assert.Equal(lines, h.Output!.Lines.Count);
        Assert.DoesNotContain(h.Sink.Events, e => e.Kind is SessionEvent.KindType.CutIn);
    }

    [Fact]
    public async Task LongExplanationGetsASparseBackchannel()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var start = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(start));
        h.Input!.Send(new SpeechInputEvent.Partial("so the way i'd think about it is", start));
        await h.Advance(10);
        var pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.3, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("So the way I'd think about it is", start, pause));
        await h.Advance(0.25);
        await Fakes.Settle();  // quiet: no backchannel on top of the pause
        Assert.True(h.Output!.Lines.Count == 1, "a beat after the pause, not on top of it");
        await h.Advance(0.25);
        await h.SpokenLine(2);
        Assert.Equal("Okay.", h.Output!.Lines[1].Text);
        Assert.DoesNotContain((await h.Snapshot()).Transcript, e => e.Text == "Okay.");

        h.Input!.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        await h.Advance(5);
        pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.3, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("So the way I'd think about it is that we", start, pause));
        await h.Advance(1);
        await Fakes.Settle();  // quiet: no second backchannel within 20 s
        Assert.True(h.Output!.Lines.Count == 2, "at most one per 20 s");
        Assert.Equal(1, h.Talker.RequestCount);

        h.Input!.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        await h.Advance(16);
        pause = h.Clock.Now;
        h.Input!.Send(new SpeechInputEvent.Paused(pause));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.3, pause));
        h.Input!.Send(new SpeechInputEvent.Transcript("So the way I'd think about it is that we keep a window", start, pause));
        await h.Advance(0.5);
        Assert.True(await h.SpokenLine(3) == "I see.", "the next one is the other word");
        Assert.Equal(1, h.Talker.RequestCount);
    }
}

// MARK: - Clock limits

public class EngineClockTests
{
    [Fact]
    public async Task HardTimeLimitsWarnForceAndEnd()
    {
        var settings = new EngineSettings();
        settings.ThinkerSchedule.Enabled = false;
        settings.Silence.DiscussionNudgeAfter = 100_000;
        settings.Silence.RepeatNudgeAfter = 100_000;
        settings.Silence.WrapUpNudgeAfter = 100_000;
        var h = new Harness(settings: settings, talkerFallback: r =>
            StateText(r).Contains("Time is up", StringComparison.Ordinal)
                ? ScriptedChatModel.Reply.Text("[END] Thanks for your time today.") : ScriptedChatModel.Reply.Text("Okay, noted."));
        // Each reply takes no clock time but some real time. Moving the clock on while one is still
        // streaming made the line end at the next limit's tick, which was then no opening (the
        // interviewer had just spoken) and the last tick of the step: about one run in 40.
        async Task LineDone() => await Fakes.Eventually("the line ended", async () =>
        {
            var (run, line) = await h.Read(e => (e.Run, e.Utterance));
            return run is null && line is null;
        });
        await h.StartThroughIntro();
        await h.Advance(35 * 60 - 3, step: 5);
        Assert.True(await h.Phase() == Phase.Approach, "clarify moves on by itself when its budget is spent");
        var before = h.Talker.RequestCount;
        await h.Advance(5, step: 1);
        await Fakes.Eventually(() => h.Talker.RequestCount == before + 1);
        Assert.Contains("About 10 minutes are left", StateText(h.TalkerRequests.Last()));
        Assert.Equal("[clock: 10:00 left]", LastUserBlocks(h.TalkerRequests.Last()).LastOrDefault());

        await LineDone();
        await h.Advance(5 * 60, step: 5);
        Assert.Equal(Phase.FollowUps, await h.Phase());
        await Fakes.Eventually(() => h.TalkerRequests.Any(r => StateText(r).Contains("About 5 minutes are left", StringComparison.Ordinal)));

        await LineDone();
        await h.Advance(3 * 60, step: 5);
        Assert.Equal(Phase.WrapUp, await h.Phase());
        await Fakes.Eventually(() => h.TalkerRequests.Any(r => StateText(r).Contains("moved to wrap-up", StringComparison.Ordinal)));

        await LineDone();
        await h.Advance(2 * 60, step: 5);
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        var snap = await h.Snapshot();
        Assert.Equal(EndReason.TimeUp, snap.EndReason);
        Assert.Equal(Phase.Ended, snap.Phase);
        Assert.Equal("Thanks for your time today.", snap.Transcript.LastOrDefault(e => e.Speaker == Speaker.Interviewer)?.Text);
        Assert.True(h.Input!.Stopped);
    }

    [Fact]
    public async Task TimeUpEndsEvenIfTheTalkerStaysSilent()
    {
        var h = new Harness(durationMinutes: 10);
        await h.StartThroughIntro();
        await h.Advance(10 * 60 + 10, step: 5);
        Assert.False(await h.Read(e => e.Ended));
        await h.Advance(25, step: 5);
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.TimeUp, (await h.Snapshot()).EndReason);
    }

    [Fact]
    public async Task PauseFreezesTheClock()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Advance(10, step: 1);
        await h.Engine.Pause();
        await h.Advance(100, step: 5);
        var snap = await h.Snapshot();
        Assert.True(Math.Abs(snap.Elapsed - 10) < 0.01);
        Assert.True(snap.IsPaused && snap.Interviewer == InterviewerState.Idle);
        await h.Engine.Resume();
        await h.Advance(5, step: 1);
        snap = await h.Snapshot();
        Assert.True(Math.Abs(snap.Elapsed - 15) < 0.01);
        Assert.True(h.Talker.RequestCount == 1, "no nudge: the pause didn't count as silence");
    }
}

// MARK: - Text mode, failures, thinker

public class EngineTextModeTests
{
    [Fact]
    public async Task TypedMessagesAreAnsweredAtOnce()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        Assert.True((await h.Snapshot()).ProblemRevealed);
        h.Talker.Enqueue("No, there's always at least one value.");
        await h.Engine.CandidateTyped("Can the list be empty?");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.Count == 3);
        var snap = await h.Snapshot();
        Assert.Equal("No, there's always at least one value.", snap.Transcript[2].Text);
        Assert.False(snap.Transcript[2].Interrupted);
        Assert.Equal(InterviewerState.Listening, snap.Interviewer);
        Assert.Equal(["Can the list be empty?"], LastUserBlocks(h.TalkerRequests[1]));
    }

    [Fact]
    public async Task TypingWhileTheTalkerThinksKeepsTheEarlierMessage()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        var gate = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("Never shown.", gate: gate));
        await h.Engine.CandidateTyped("Can k be zero?");
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        h.Talker.Enqueue("Yes to both.");
        await h.Engine.CandidateTyped("And can values repeat?");
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        gate.Open();
        Assert.Equal(["Can k be zero?", "And can values repeat?"], LastUserBlocks(h.TalkerRequests[2]));
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Yes to both.");
        Assert.DoesNotContain((await h.Snapshot()).Transcript, e => e.Text.Contains("Never shown", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TypingMidReplyCutsTheLineWhereItWas()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        var mid = new Gate();
        var reply = ScriptedChatModel.Reply.Text("Okay. Here's a second sentence you never see.");
        reply.PauseAfter = 2;
        reply.MidGate = mid;
        h.Talker.Enqueue(reply);
        await h.Engine.CandidateTyped("Is it sorted?");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Okay.");
        h.Talker.Enqueue("No, it isn't.");
        await h.Engine.CandidateTyped("Actually, never mind.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "No, it isn't.");
        mid.Open();
        var r = h.TalkerRequests[2];
        Assert.True(Same(r.Messages[5], ChatMessage.Assistant("Okay. —")));
        Assert.Equal(["[cuts in]", "Actually, never mind."], LastUserBlocks(r));
        var cut = (await h.Snapshot()).Transcript.FirstOrDefault(e => e.Text == "Okay.");
        Assert.True(cut?.Interrupted == true);
    }

    /// A slow model was still writing the intro when the candidate typed; the cut intro must
    /// still end the intro phase.
    [Fact]
    public async Task TypingOverTheIntroStillEndsTheIntro()
    {
        var h = new Harness(mode: IOMode.Text);
        var mid = new Gate();
        var intro = ScriptedChatModel.Reply.Text("Hi, I'm Sam. Here is the problem, and here is more about it.");
        intro.PauseAfter = 4;
        intro.MidGate = mid;
        h.Talker.Enqueue(intro);
        await h.Engine.Start();
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.FirstOrDefault()?.Text.StartsWith("Hi, I'm Sam.", StringComparison.Ordinal) == true);
        h.Talker.Enqueue("Yes, it can.");
        await h.Engine.CandidateTyped("Can the list be empty?");
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Yes, it can.");
        mid.Open();
        Assert.True((await h.Snapshot()).Transcript.FirstOrDefault()?.Interrupted == true);
    }

    [Fact]
    public async Task RefusalFallsBackToANeutralLine()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(new ScriptedChatModel.Reply([], stopReason: ChatCompletion.StopReasonType.Refusal));
        await h.Engine.CandidateTyped("Say something you shouldn't.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == new EngineSettings().Lines.Refusal);
    }

    /// A talker failure pauses the interview and its clock; Retry asks the same turn again and
    /// the interview carries on with the transcript as it was.
    [Fact]
    public async Task ModelErrorPausesAndRetryAsksTheSameTurnAgain()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Http(529, "overloaded_error", "Overloaded")));
        await h.Engine.CandidateTyped("Can k be zero?");
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        var snap = await h.Snapshot();
        Assert.True(snap.IsPaused);
        Assert.Equal(ModelFailureKind.Temporary, snap.TalkerFailure?.Kind);
        var elapsed = snap.Elapsed;
        await h.Advance(30);
        Assert.True((await h.Snapshot()).Elapsed == elapsed, "the clock stops while paused");
        await h.Engine.Resume();
        Assert.True((await h.Snapshot()).IsPaused, "only Retry ends a pause for a failure");

        h.Talker.Enqueue("Yes, k can be zero.");
        await h.Engine.RetryTalker();
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Yes, k can be zero.");
        snap = await h.Snapshot();
        Assert.False(snap.IsPaused);
        Assert.Null(snap.TalkerFailure);
        Assert.Equal(["Can k be zero?", "Yes, k can be zero."], snap.Transcript.Select(e => e.Text).TakeLast(2));
        // The retried request carried the candidate's words, once.
        var retried = h.Talker.Requests.Last();
        Assert.Equal(2, string.Concat(retried.Messages.Select(m => m.Text)).Split("Can k be zero?").Length);
    }

    /// A failed intro pauses before anything is said; Retry has the interviewer open as usual.
    [Fact]
    public async Task IntroFailurePausesAndRetryPresentsTheProblem()
    {
        var h = new Harness(mode: IOMode.Text);
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Transport("offline")));
        await h.Engine.Start();
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        Assert.Equal(ModelFailureKind.Temporary, (await h.Snapshot()).TalkerFailure?.Kind);
        Assert.Empty((await h.Snapshot()).Transcript);
        h.Talker.Enqueue(Harness.Intro);
        await h.Engine.RetryTalker();
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.True((await h.Snapshot()).ProblemRevealed);
    }

    /// Seen in a recorded interview: the candidate spoke a second in, before the intro
    /// came back. Their turn cancelled the intro request, the reply that replaced it greeted
    /// them but wasn't the intro, and the statement stayed hidden all interview.
    [Fact]
    public async Task ATurnBeforeTheIntroStillPresentsTheProblem()
    {
        var h = new Harness();
        var held = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(Harness.Intro, gate: held));
        await h.Engine.Start();
        await Fakes.Eventually(() => h.Talker.Requests.Count == 1);
        h.Talker.Enqueue("Hi, I'm Sam. The problem is on your screen now; ask me anything.");
        await h.Say("What's the question?", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        held.Open();
        var snap = await h.Snapshot();
        Assert.True(snap.ProblemRevealed);
        var replaced = h.Talker.Requests.Last();
        Assert.Equal(2, h.Talker.Requests.Count);
        Assert.True(StateText(replaced).Contains("Open the interview", StringComparison.Ordinal), "the reply that replaced the intro presents the problem");
        Assert.Contains("What's the question?", snap.Transcript.Select(e => e.Text));
    }

    /// "O of n" heard as "often" reaches the talker and the transcript as notation; the log
    /// keeps what the recogniser heard.
    [Fact]
    public async Task ComplexityHeardAsOftenReachesTheTalkerAsNotation()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Right, linear time.");
        await h.Say("Time complexity is often and space is of one.", score: 0.95);
        await h.Advance(2);
        await Fakes.Eventually(() => h.Talker.Requests.Count == 2);
        var sent = string.Concat(h.Talker.Requests.Last().Messages.Select(m => m.Text));
        Assert.Contains("Time complexity is O(n) and space is O(1).", sent);
        Assert.DoesNotContain("often", sent);
        Assert.Contains((await h.Snapshot()).Transcript, e => e.Text == "Time complexity is O(n) and space is O(1).");
    }

    [Fact]
    public async Task LeakIsFilteredUnlessTheHintIsDue()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Could you keep the values you've seen in a hash set?");
        await h.Engine.CandidateTyped("I'm stuck.");
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.Count == 3);
        Assert.Equal("Any other questions before you start?", (await h.Snapshot()).Transcript.Last().Text);
        var record = h.ReplyRecords.LastOrDefault();
        Assert.Equal([OutputFilter.DropReason.Leak], record?.Dropped);
    }

    /// The first recorded interview spoke the talker's planning aloud, label and all.
    ///
    /// It waits for the whole reply. The line's transcript entry appears with its first kept
    /// sentence ("Okay.") while the rest still streams, and the reply's record is logged only when
    /// the stream ends, so waiting for a third transcript entry failed about one run in four.
    [Fact]
    public async Task PlannedReplyIsSpokenFromItsLabelOn()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("So 1 to 5 is 4, and then 3 to 6 is", OutputFilterTests.PlannedReply);
        Assert.Equal(OutputFilterTests.PlannedLine, (await h.Snapshot()).Transcript.Last().Text);
        Assert.Equal(2, h.ReplyRecords.Count);
        Assert.Equal([OutputFilter.DropReason.Narration, OutputFilter.DropReason.Narration], h.ReplyRecords.Last().Dropped);
    }

    /// The editor counts as something the candidate said, but the starter's lines don't
    /// (agent note 2a): this starter's comment names the locked phrase.
    [Fact]
    public async Task StarterLinesDontUnlockAPhrase()
    {
        var starter = "# Starter note: a hash set of values.\ndef has_pair_with_gap(nums, k):\n    pass\n";
        var typed = starter.Replace("    pass\n", "    seen = []\n", StringComparison.Ordinal);
        foreach (var known in new[] { starter, "" })
        {
            var h = new Harness(mode: IOMode.Text, starterCode: known);
            await h.StartThroughIntro();
            await h.Engine.CodeChanged(typed);
            var context = await h.Read(e => e.FilterContext([]));
            var filter = await h.Read(e => e.OutputFilter);
            // With an empty starter every line is theirs, its note too: every session passes its real one.
            Assert.True(filter.Leaks("Use a hash set.", context) == (known.Length != 0), $"starter known: {known.Length != 0}");
            // A line of their own counts, a comment as much as code.
            await h.Engine.CodeChanged(typed + "    # or a hash set\n");
            var own = await h.Read(e => e.FilterContext([]));
            Assert.False(filter.Leaks("Use a hash set.", own));
            await h.Engine.End();
        }
    }

    /// Code with Windows line endings (a paste, an imported file) reaches the models and the report with `\n` only.
    [Fact]
    public async Task CodeWithCRLFIsReadWithLineFeeds()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("def f(x):\r\n    return x\r\n");
        Assert.Equal("def f(x):\n    return x\n", await h.Read(e => e.Code));
        Assert.DoesNotContain("\r", TalkerTurnState.NumberedExcerpt(await h.Read(e => e.Code), maxLines: 30, maxChars: 1_000));
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: "class A {\r}", starterCode: "", leaving: "def f(x):\r\n    return 1\r\n");
        Assert.Equal("class A {\n}", await h.Read(e => e.Code));
        var timeline = (await h.Engine.ReportInput()).CodeTimeline.Select(s => s.Code).ToList();
        Assert.All(timeline, c => Assert.DoesNotContain("\r", c));
        Assert.Contains("def f(x):\n    return 1\n", timeline);
        await h.Engine.End();
    }
}

public class EngineThinkerTests
{
    private static readonly ChatMessage.RoleType U = ChatMessage.RoleType.User, S = ChatMessage.RoleType.System;

    [Fact]
    public async Task DueHintIsDirectedUnlockedAndCounted()
    {
        var hint = new Notebook.HintAdvice(levelGiven: 1, due: true, nextLevel: 2, wording: "Where could you keep the values you've seen?");
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(hint: hint), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.CandidateTyped("I only have the nested loop.");
        await h.Advance(1.25);
        await Fakes.Eventually(() => h.Thinker.RequestCount == 1);
        await Fakes.Eventually(async () => await h.Read(e => e.Notebook) is not null);
        Assert.Equal(1, (await h.Snapshot()).HintLevelGiven);

        // The whole reply: the line shows at its "?", and the level given counts once it is heard.
        await h.Typed("Still stuck.", "Could you keep the values you've seen in a hash set?");
        Assert.Equal("Could you keep the values you've seen in a hash set?", (await h.Snapshot()).Transcript.Last().Text);
        Assert.Contains("give hint level 2", StateText(h.TalkerRequests.Last()));
        Assert.Equal(2, (await h.Snapshot()).HintLevelGiven);
    }

    [Fact]
    public async Task DemandingHoldsBackHighHintsUntilTheLastTenMinutes()
    {
        var hint = new Notebook.HintAdvice(levelGiven: 2, due: true, nextLevel: 3, wording: "Look it up.");
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(hint: hint), strictness: Strictness.Demanding, thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.CandidateTyped("Stuck.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.Notebook) is not null);
        h.Talker.Enqueue("Okay.");
        await h.Engine.CandidateTyped("Still stuck.");
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        Assert.DoesNotContain("give hint level 3", StateText(h.TalkerRequests[2]));
    }

    /// The thinker's second request resends the first one's log unchanged (so the cache holds),
    /// adds what happened since, and shows the current code and the first notebook. The reply
    /// itself is never replayed.
    [Fact]
    public async Task ThinkerSeesTheLogTheCodeAndItsLatestNotebook()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        // The whole reply first: a slow "Okay." could otherwise land after the test run's event.
        await h.Typed("I'll use a set.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually(() => h.Thinker.RequestCount == 1);
        var first = h.Thinker.Requests[0];
        Assert.True(first.Purpose == ChatRequest.PurposeType.Thinker && first.Model == "claude-sonnet-5-5"
            && first.Thinking == ThinkingMode.Adaptive && first.Effort == Effort.Medium);
        Assert.Equal(Notebook.Schema(), first.JsonSchema);
        Assert.True(Roles(first).SequenceEqual([U, S]) && first.Messages[0].CacheBreakpoint);
        var firstLog = first.Messages[0].Content;
        Assert.Contains("Interviewer: " + Harness.Intro, first.Messages[0].Text);
        Assert.Contains("Candidate: I'll use a set.", first.Messages[0].Text);
        Assert.True(first.Messages[1].Text.Contains("Code: the editor is empty", StringComparison.Ordinal)
            || first.Messages[1].Text.Contains("Current code", StringComparison.Ordinal));

        await Fakes.Eventually(async () => await h.Read(e => e.Notebook) is not null);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return True");
        await h.Engine.RunTests();
        await Fakes.Eventually(() => h.Thinker.RequestCount == 2);
        var second = h.Thinker.Requests[1];
        Assert.True(Roles(second).SequenceEqual([U, S]), "no reply is replayed");
        Assert.True(second.Messages[0].Content.Take(firstLog.Count).SequenceEqual(firstLog), "the log so far, unchanged");
        var added = string.Concat(second.Messages[0].Content.Skip(firstLog.Count).Select(c => c is ContentBlock.Text t ? t.Value : ""));
        Assert.False(added.Contains("I'll use a set.", StringComparison.Ordinal), "only what's new is added");
        Assert.True(added.Contains("zero-k (hidden)", StringComparison.Ordinal) && added.Contains("Event: [ran the tests", StringComparison.Ordinal));
        var state = second.Messages[1].Text;
        Assert.Contains("2|     return True", state);
        Assert.Contains("testRun", state);
        Assert.True(state.Contains("\"summary\":\"Working through it.\"", StringComparison.Ordinal), "the first notebook");
        Assert.Equal("[ran the tests: 1/2 passed]", (await h.Snapshot()).Transcript.Last().Text);
    }

    [Fact]
    public async Task CodingRunsThePeriodicThinker()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[TO_CODING] Go ahead.");
        await h.Engine.CandidateTyped(Harness.Approach);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Coding);
        await h.Advance(2, step: 0.5);
        await Fakes.Eventually(() => h.Thinker.RequestCount >= 1);
        await Fakes.Eventually(async () => await h.Read(e => e.ThinkerTask) is null);
        var after = h.Thinker.RequestCount;
        await h.Advance(61, step: 1);
        await Fakes.Eventually(() => h.Thinker.RequestCount == after + 1);
        Assert.Contains("periodic", h.Thinker.Requests.Last().Messages.Last().Text);
    }

    [Fact]
    public async Task NeedThinkerSaysAHoldingLineAndAsksAgainWithFreshNotes()
    {
        var h = new Harness(thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[NEED_THINKER]");
        h.Talker.Enqueue("Interesting. What happens with duplicates there?");
        await h.Say("What if I bucket the values by k?", score: 0.9);
        await h.Advance(0.25);
        await h.SpokenLine(2);
        Assert.True(h.Output!.Lines[1].Text == "Let me look at that for a second.", "\"Hm\" is shown, not said");
        await Fakes.Eventually("forced thinker run", () => h.Thinker.RequestCount >= 1);
        await Fakes.Eventually("follow-up", () => h.Talker.RequestCount == 3);
        Assert.Contains("your background notes are now fresh", StateText(h.TalkerRequests[2]));
        Assert.Equal(["[waits for your answer]"], LastUserBlocks(h.TalkerRequests[2]));
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        Assert.Equal("Interesting. What happens with duplicates there?", h.Output!.Lines[2].Text);
        Assert.Empty(ConversationTests.PlacementViolations(h.TalkerRequests[2].Messages));
    }

    /// A help session said "Hm, let me look at that for a second." four times in eight minutes.
    [Fact]
    public void TheHoldingLineVariesFromOneStallToTheNext()
    {
        var lines = new StockLines();
        var said = Enumerable.Range(0, 6).Select(lines.StallLine).ToList();
        Assert.Equal(lines.Stall, said[0]);
        foreach (var (a, b) in said.Zip(said.Skip(1))) Assert.True(a != b, "two in a row say the same words");
        Assert.Equal(3, said.Take(3).Distinct().Count());
        Assert.True(new HashSet<string>(lines.All).IsSupersetOf(said), "every wording is in the phrase cache's list");
    }

    [Fact]
    public async Task TheEngineCountsItsHoldingLines()
    {
        var h = new Harness(thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[NEED_THINKER]");
        h.Talker.Enqueue("Interesting. What happens with duplicates there?");
        await h.Say("What if I bucket the values by k?", score: 0.9);
        await h.Advance(0.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("follow-up", () => h.Talker.RequestCount == 3);
        Assert.True(await h.Read(e => e.StallsSaid) == 1, "the engine counts its holding lines, so the next is worded differently");
    }

    [Fact]
    public async Task ThinkerMovesClarifyToApproach()
    {
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(phaseAdvice: Phase.Approach), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.CandidateTyped("I think I'd keep a set of seen values.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Phase() == Phase.Approach);
    }

    [Fact]
    public async Task ReportInputCollectsTheSession()
    {
        List<Notebook.EvidenceNote> evidence = [new(minute: 0.1, dimension: RubricDimension.Communication, polarity: Notebook.EvidenceNote.PolarityType.Positive, observation: "Asked a question")];
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(evidence: evidence), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay.");
        await h.Engine.CandidateTyped("Can k be zero?");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.Notebook) is not null);
        await h.Engine.CodeChanged("def f(): pass");
        // The run asks the thinker again, and the scripted model answers at once. In Swift its reply always crosses an executor and
        // `end()` is in first; here the two are one job, so the end is made inside it, before the thinker's job starts.
        await h.Engine.Actor.Run(async () =>
        {
            await h.Engine.RunTests();
            await h.Engine.End(reason: EndReason.UserEnded);
        });
        var input = await h.Engine.ReportInput();
        Assert.Equal(EndReason.UserEnded, input.EndReason);
        Assert.Equal(evidence, input.Evidence);
        Assert.Single(input.TestRuns);
        Assert.Equal("def f(): pass", input.CodeTimeline.LastOrDefault()?.Code);
        Assert.Contains(input.Transcript, e => e.Text == "Can k be zero?");
        Assert.Equal(Phase.Ended, input.PhaseTimeline.LastOrDefault()?.Phase);
        var request = new ReportGenerator().Request(input);
        Assert.Contains("Asked a question", request.Messages[0].Text);
    }
}

// MARK: - Request invariants over a whole scripted interview

public class EngineRequestInvariantTests
{
    [Fact]
    public async Task EveryTalkerRequestHasTheRightShape()
    {
        var h = new Harness(outputMode: FakeSpeechOutput.Mode.Manual, thinkerEnabled: true);
        await h.StartThroughIntro();
        async Task Spoken(int n)
        {
            await Fakes.Eventually($"line {n}", () => h.Output!.Lines.Count == n && h.Output!.Lines[n - 1].FeedFinished);
            h.Output!.Complete(h.Output!.Lines[n - 1].Id);
            await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        }
        // A question, a [WAIT], a barge-in, a nudge, a phase change and a test run.
        h.Talker.Enqueue("It's never empty.");
        await h.Say("Can it be empty?", score: 0.9);
        await h.Advance(0.25);
        await Spoken(2);

        h.Talker.Enqueue("[WAIT]");
        await h.Say("hmm so I could", score: 0.2);
        await h.Advance(3);
        await Fakes.Eventually(() => h.Talker.RequestCount == 3);
        await Fakes.Eventually(async () => await h.Read(e => e.Run) is null);

        h.Talker.Enqueue("Okay, so think about what you already know about the values to the left of you.");
        await h.Say("try every pair maybe?", score: 0.9);
        await h.Advance(0.25);
        await Fakes.Eventually(() => h.Output!.Lines.Count == 3 && h.Output!.Lines[2].FeedFinished);
        await h.Engine.SetOutputRoute(OutputRoute.Headphones);
        h.Output!.Progress(h.Output!.Lines[2].Id, heard: "Okay, so think");
        h.Input!.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Partial("oh a set", h.Clock.Now));
        await h.Advance(0.25);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        h.Talker.Enqueue("[TO_CODING] Go ahead.");
        h.Input!.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.TurnScore(0.9, h.Clock.Now));
        h.Input!.Send(new SpeechInputEvent.Transcript("Oh, a set of seen values, and for each value I look up its partner in the set.",
            0, h.Clock.Now));
        // The statement wait (0.7 s) runs on ticks; a transcript the engine sees after the last
        // tick of the advance never ends the turn (it failed this way under a loaded full run).
        await Fakes.Eventually(async () => await h.Read(e => e.Turn?.Decoded) is not null || h.Talker.RequestCount > 4);
        await h.Advance(0.75);
        await Spoken(4);
        Assert.Equal(Phase.Coding, await h.Phase());

        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    seen = set()");
        await h.Engine.RunTests();
        h.Talker.Enqueue("Talk me through where you are.");
        await h.Advance(155, step: 5);
        await Spoken(5);

        var requests = h.TalkerRequests;
        Assert.True(requests.Count >= 6);
        var system = requests[0].System;
        for (var i = 0; i < requests.Count; i++)
        {
            var r = requests[i];
            var violations = ConversationTests.PlacementViolations(r.Messages);
            Assert.True(violations.Count == 0, $"request {i}: {string.Join(", ", violations)}");
            Assert.True(r.System.SequenceEqual(system), "the frozen system prompt never changes");
            Assert.True(r.System.All(b => b.Cache));
            Assert.True(r.Messages.Last().Role == ChatMessage.RoleType.System && r.Messages.Last().TurnScoped);
            var breakpoints = Enumerable.Range(0, r.Messages.Count).Where(k => r.Messages[k].CacheBreakpoint).ToList();
            var lastUser = r.Messages.FindLastIndex(m => m.Role == ChatMessage.RoleType.User);
            Assert.True(breakpoints.SequenceEqual([lastUser]), $"request {i}: one cache breakpoint, on the last user message");
            var systems = Enumerable.Range(0, r.Messages.Count).Where(k => r.Messages[k].Role == ChatMessage.RoleType.System).ToList();
            foreach (var s in systems.SkipLast(1))
            {
                Assert.True(r.Messages[s].TurnScoped);
                Assert.Equal(ChatMessage.RoleType.Assistant, r.Messages[s + 1].Role);
            }
        }
        // Append-only: everything before a request's last user message is unchanged in every later request.
        static ChatMessage Plain(ChatMessage m) => m with { CacheBreakpoint = false };
        for (var i = 0; i < requests.Count; i++)
        {
            var baseMessages = requests[i].Messages.Take(requests[i].Messages.FindLastIndex(m => m.Role == ChatMessage.RoleType.User)).Select(Plain).ToList();
            for (var j = i + 1; j < requests.Count; j++)
            {
                var later = requests[j].Messages.Take(baseMessages.Count).Select(Plain).ToList();
                Assert.True(later.Count == baseMessages.Count && later.Zip(baseMessages).All(p => Same(p.First, p.Second)),
                    $"request {j} rewrote history seen by {i}");
            }
        }
        // And every request is a valid continuation of the final history.
        var history = await History(h);
        Assert.Empty(ConversationTests.PlacementViolations(history));
    }

    [Fact]
    public async Task SessionLogRecordsTheInterview()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("It's never empty.");
        await h.Say("Can it be empty?", score: 0.9);
        await h.Advance(0.25);
        await h.SpokenLine(2);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        await h.Engine.End();
        // Swift's `String(describing: e.kind)` up to "(": the case name.
        var kinds = h.Sink.Events.Select(e => { var n = e.Kind.GetType().Name; return char.ToLowerInvariant(n[0]) + n[1..]; }).ToList();
        foreach (var expected in new[] { "started", "phaseChanged", "speechInput", "transcript", "talkerReply", "latency", "modelCall", "ended" })
            Assert.True(kinds.Contains(expected), $"missing {expected}");
        foreach (var e in h.Sink.Events) _ = e.JsonLine();
        var latency = h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.Latency l ? l.Turn : null).OfType<TurnLatency>().LastOrDefault();
        Assert.True(latency?.SpeechEndedAt is not null && latency.EndOfTurnAt is not null && latency.FirstTokenAt is not null);
        Assert.True(latency.FirstSentenceAt is not null && latency.SpeechRequestedAt is not null && latency.FirstAudioAt is not null);
    }
}
