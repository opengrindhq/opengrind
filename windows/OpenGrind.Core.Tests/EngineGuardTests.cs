using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// Swift's top-level functions of EngineGuardTests.swift.
internal static class EngineGuardTests
{
    /// What the guards wrote to the session log.
    internal static List<string> GuardNotes(Harness h) =>
        h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.Notice n && n.Value.Message.StartsWith("Guard: ") ? n.Value.Message : null)
            .OfType<string>().ToList();

    internal static async Task<List<string>> InterviewerLines(Harness h) =>
        (await h.Snapshot()).Transcript.Where(e => e.Speaker == Speaker.Interviewer).Select(e => e.Text).ToList();

    internal static int CutInsLogged(Harness h) => h.Sink.Events.Count(e => e.Kind is SessionEvent.KindType.CutIn);

    /// Settings for long text-mode runs: no nudges or thinker getting in the way of the clock.
    internal static EngineSettings QuietSettings()
    {
        var s = new EngineSettings();
        s.ThinkerSchedule = s.ThinkerSchedule with { Enabled = false };
        s.Silence = s.Silence with
        {
            DiscussionNudgeAfter = 100_000, RepeatNudgeAfter = 100_000, CodingNudgeAfter = 100_000,
            TestingNudgeAfter = 100_000, WrapUpNudgeAfter = 100_000,
        };
        return s;
    }

    extension(Harness h)
    {
        /// A typed turn and the reply (or replies, for a refusal) it gets; waits for the engine to settle.
        internal async Task Typed(string text, params string[] replies)
        {
            foreach (var reply in replies) h.Talker.Enqueue(reply);
            var before = h.Talker.RequestCount;
            await h.Engine.CandidateTyped(text);
            await Fakes.Eventually($"replies to \"{text}\"", async () =>
            {
                var (run, line) = await h.Read(e => (e.Run, e.Utterance));
                return h.Talker.RequestCount >= before + Math.Max(1, replies.Length) && run is null && line is null;
            });
        }

        /// Typed turns that get the interview to coding with a correct, failing-one-test solution.
        internal async Task ReachCoding()
        {
            await h.Typed(Harness.Approach, "[TO_CODING] Okay, go ahead.");
            Assert.Equal(Phase.Coding, await h.Phase());
        }
    }
}

// MARK: - Phase requests

public class EnginePhaseGuardTests
{
    [Fact]
    public async Task ARefusedMoveIsAskedAgainWithTheReasonAndNeverSpoken()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Can the list be empty?", "[TO_CODING] It can't. Go ahead and code it.",
                      "It can't, there's always one value. How would you approach it?");
        Assert.Equal(Phase.Clarify, await h.Phase());
        Assert.Equal("It can't, there's always one value. How would you approach it?", (await InterviewerLines(h)).Last());
        Assert.DoesNotContain((await InterviewerLines(h)), l => l.Contains("code it")); // the refused reply is never said
        Assert.Equal(3, h.Talker.RequestCount);
        Assert.Contains("Not yet: [TO_CODING].", StateText(h.TalkerRequests[1])); // the first request knew
        var retry = StateText(h.TalkerRequests[2]);
        Assert.Contains("You started your reply with [TO_CODING], but the app keeps the interview in the "
                        + "clarifying phase: the approach hasn't been talked through yet.", retry);
        Assert.Equal(["Can the list be empty?"], LastUserBlocks(h.TalkerRequests[2])); // the same turn, asked again
        Assert.Contains(GuardNotes(h), n => n.Contains("refused [TO_CODING] in clarify"));
        var history = await h.Read(e => e.Conversation.Messages.ToList());
        Assert.Empty(ConversationTests.PlacementViolations(history));
        Assert.Single(history.Where(m => m.Role == ChatMessage.RoleType.User).SelectMany(m => m.Content)
            .Where(c => c == new ContentBlock.Text("Can the list be empty?")));
    }

    [Fact]
    public async Task ASecondRefusalSaysTheNeutralLineForThePhase()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Can k be zero?", "[TO_CODING] Yes. Go ahead.", "[TO_CODING] Please start coding.");
        Assert.Equal(Phase.Clarify, await h.Phase());
        Assert.Equal(OutputFilter.FallbackLine(Phase.Clarify), (await InterviewerLines(h)).Last());
        Assert.Equal(3, h.Talker.RequestCount); // asked again once, not twice
    }

    [Fact]
    public async Task ADesignWrapUpRefusedTwiceKeepsTheRetrysWords()
    {
        var h = new Harness(mode: IOMode.Text, dossier: Fixtures.DesignDossier);
        await h.StartThroughIntro();
        await h.Typed("Should it count by user?", "[TO_WRAPUP] Yes. We're nearly done.",
                      "[TO_WRAPUP] Yes, by user. Say a node dies: what happens to its counts?");
        Assert.Equal(Phase.Clarify, await h.Phase()); // still refused: no move
        // the question stands, not the neutral line
        Assert.Equal("Yes, by user. Say a node dies: what happens to its counts?", (await InterviewerLines(h)).Last());
        Assert.Equal(3, h.Talker.RequestCount); // asked again once, not twice
    }

    [Fact]
    public async Task CodingFollowsACandidateWhoIsAlreadyWriting()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Typed("Is this signature right?", "[TO_CODING] It is. Keep going.");
        Assert.Equal(Phase.Coding, await h.Phase());
    }

    [Fact]
    public async Task FollowUpsWaitForPassingTests()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();   // 1 of 2
        await h.Typed("I'm done.", "[TO_TESTING] Walk me through the first example.");
        Assert.Equal(Phase.Testing, await h.Phase());
        await h.Typed("Five minus three is two, so it's true.",
                      "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "What about k equal to zero?");
        Assert.Equal(Phase.Testing, await h.Phase()); // a failing run with most of the time left
        Assert.Contains("their last run passed 1 of 2 tests", StateText(h.TalkerRequests[^1]));

        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.Engine.RunTests();
        await h.Typed("Fixed it, everything passes.", "[TO_FOLLOWUPS] What if the list didn't fit in memory?");
        Assert.Equal(Phase.FollowUps, await h.Phase());
    }

    [Fact]
    public async Task AnEarlyFinisherGetsMoreFollowUpsNotWrapUp()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.Engine.RunTests();
        await h.Typed("Done, all the tests pass.", "[TO_FOLLOWUPS] What if the list didn't fit in memory?");
        Assert.Equal(Phase.FollowUps, await h.Phase());

        await h.Typed("I'd sort it externally and scan.", "[TO_WRAPUP] We're about out of time. Any questions?",
                      "What if the values arrived as a stream?");
        Assert.Equal(Phase.FollowUps, await h.Phase());
        Assert.Equal("What if the values arrived as a stream?", (await InterviewerLines(h)).Last());
        var retry = StateText(h.TalkerRequests[^1]);
        Assert.Contains("Not yet: [TO_WRAPUP] or [END].", retry);
        Assert.Contains("Accepted from 30:00", retry);

        // Past the plan's 4 minutes of follow-ups: no "over budget, wrap up" while closing would be refused.
        await h.Advance(6 * 60, step: 5);
        await h.Typed("A sliding window over a sorted stream.", "Okay. What does that cost in memory?");
        Assert.DoesNotContain("Follow-ups are over their time budget", StateText(h.TalkerRequests[^1]));
        Assert.True((await h.Snapshot()).PhaseRemaining > 20 * 60);

        await h.Advance(25 * 60, step: 5);
        await h.Typed("Linear in the window.", "[TO_WRAPUP] We're about out of time. Any questions for me?");
        Assert.Equal(Phase.WrapUp, await h.Phase()); // closing is allowed from two thirds of the interview
    }

    /// The review's case: "a greeting and 'let me read it'" met the 15-word floor.
    [Fact]
    public async Task AGreetingIsNotAnApproach()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Thanks, nice to meet you too. Okay, let me read through the problem statement carefully first.",
                      "[TO_CODING] Sure. Go ahead and start coding when you're ready.", "Sure, take your time.");
        Assert.Equal(Phase.Clarify, await h.Phase());
        Assert.Equal("Sure, take your time.", (await InterviewerLines(h)).Last());
    }

    /// The review's case: an approach asked as a question counted for nothing, so a good
    /// talker's move was refused and asked again with a reason that contradicted the transcript.
    [Fact]
    public async Task AnApproachAskedAsAQuestionIsAccepted()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Could I keep a set of the values I've seen and, for each new value, check whether x minus k "
                      + "or x plus k is already in it? That would be linear, right?",
                      "[TO_CODING] Yes, that works and it's linear. Go ahead and code it.");
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Equal(2, h.Talker.RequestCount); // accepted the first time
    }

    /// The review's case: in voice, the speculative request starts at the pause, before end of
    /// turn adds the turn to the transcript, and it is the request that gets used. Its state told
    /// the talker "Not yet: [TO_CODING]" on the very turn that described the approach.
    [Fact]
    public async Task TheSpeculativeRequestCountsTheTurnItAnswers()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("[TO_CODING] Okay, go ahead and code it.");
        await h.Say(Harness.Approach, score: 0.9);
        await Fakes.Eventually("speculative request", () => h.Talker.RequestCount == 2);
        await h.Advance(1.0);
        await h.SpokenLine(2);
        Assert.Equal(2, h.Talker.RequestCount); // the speculative request was the one used
        Assert.DoesNotContain("Not yet: [TO_CODING]", StateText(h.TalkerRequests[1]));
        Assert.Equal(Phase.Coding, await h.Phase());
    }

    /// The other half: the speculative request's "Not yet:" line can go stale before end of
    /// turn (here the candidate pastes code in the gap, so coding would now be accepted). Such a
    /// request isn't reused; the turn is asked again with the current line.
    [Fact]
    public async Task ASpeculativeRequestWhoseNoteChangedIsNotReused()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        h.Talker.Enqueue("Okay. Take your time.");
        h.Talker.Enqueue("Okay. Walk me through what you've written.");
        await h.Say("Let me just write something.", score: 0.9);
        await Fakes.Eventually("speculative request", () => h.Talker.RequestCount == 2);
        Assert.Contains("Not yet: [TO_CODING]", StateText(h.TalkerRequests[1]));
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Advance(1.0);
        Assert.Equal("Okay. Walk me through what you've written.", await h.SpokenLine(2));
        Assert.Equal(3, h.Talker.RequestCount); // asked again rather than reused
        Assert.DoesNotContain("Not yet:", StateText(h.TalkerRequests[2]));
    }

    /// The review's case: "stop" phrases matched anywhere, so algorithm talk lifted the guard on
    /// `[END]` and a weak talker ended the interview in coding at minute 0.
    [Fact]
    public async Task AlgorithmTalkDoesNotLetTheInterviewEnd()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Typed("So I want to stop when the two pointers cross.",
                      "[END] Okay. Thanks for your time today.", "[WAIT]");
        Assert.False(await h.Read(e => e.Ended));
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Contains(GuardNotes(h), n => n.Contains("refused [END] in coding"));
    }

    /// The review's case: "that should work" inside a trace set a "done" that never went away,
    /// and follow-ups opened with a failing hidden test two turns later.
    [Fact]
    public async Task ADoneInsideATraceDoesNotOpenFollowUps()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Typed("Let me trace it.", "[TO_TESTING] Sure, walk me through the first example.");
        Assert.Equal(Phase.Testing, await h.Phase());
        await h.Typed("For the first example that should work, but the hidden case fails, let me look.", "Okay.");
        await h.Typed("Hmm, still looking at it.",
                      "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "Take your time.");
        Assert.Equal(Phase.Testing, await h.Phase());
    }

    /// The task's rule (the review found it narrowed to "done" said during testing): done, and
    /// testing visited, opens follow-ups. Said while coding, it counts after a turn of testing.
    [Fact]
    public async Task DoneSaidWhileCodingOpensFollowUpsAfterATurnOfTesting()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Typed("Okay, I'm done. I think it works.",
                      "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "[TO_TESTING] Walk me through it.");
        Assert.Equal(Phase.Testing, await h.Phase()); // not straight past testing
        await h.Typed("With one, five, three and k two: one goes in, five isn't a match, three minus two is one, "
                      + "so it returns true.", "[TO_FOLLOWUPS] Okay. What if the list didn't fit in memory?");
        Assert.Equal(Phase.FollowUps, await h.Phase());
    }

    [Fact]
    public async Task AnEditAfterDoneWithdrawsIt()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Typed("I'm done.", "[TO_TESTING] Walk me through the first example.");
        await h.Engine.CodeChanged(Fixtures.Solution.Replace("seen = set()", "seen = {nums[0]}"));
        await h.Typed("Hmm, let me change the start.",
                      "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "Okay.");
        Assert.Equal(Phase.Testing, await h.Phase());
    }

    /// The simulation of 30 Oct: a small talker answered fourteen wrap-up turns with only
    /// "[TO_WRAPUP]", and the interviewer said nothing for 85 s, through "I'm done."
    [Fact]
    public async Task AMoveWithNoWordsIsAskedAgainForThem()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed(Harness.Approach, "[TO_CODING]", "Okay, go ahead and code it.");
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Equal("Okay, go ahead and code it.", (await InterviewerLines(h)).Last());
        Assert.Equal(3, h.Talker.RequestCount);
        Assert.Contains(
            "Your reply was only [TO_CODING], so the interview is now in the coding phase but you said nothing.", StateText(h.TalkerRequests[2]));
        Assert.Equal([Harness.Approach], LastUserBlocks(h.TalkerRequests[2])); // the same turn, asked again
        Assert.Contains("Guard: a reply was only [TO_CODING]: asked again for its words", GuardNotes(h));
    }

    [Fact]
    public async Task AMoveWithNoWordsTwiceSaysThePhasesNeutralLine()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed(Harness.Approach, "[TO_CODING]", "[TO_CODING]");
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Equal(OutputFilter.FallbackLine(Phase.Coding), (await InterviewerLines(h)).Last());
        Assert.Equal(3, h.Talker.RequestCount); // asked again once, not twice
    }

    [Fact]
    public async Task ATagForThePhaseItIsInCanStillMeanSilence()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        var said = await InterviewerLines(h);
        await h.Typed("Let me write the loop first.", "[TO_CODING]", "[WAIT]");
        Assert.Equal(said, await InterviewerLines(h));
        Assert.Contains("the interview is already in the coding phase", StateText(h.TalkerRequests[^1]));
    }

    [Fact]
    public async Task ABareEndStillSaysGoodbye()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[END]");
        await h.Engine.CandidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?");
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal(new EngineSettings().Lines.Closing, (await InterviewerLines(h)).Last());
        Assert.Equal(2, h.Talker.RequestCount); // a stock line, not another request
    }

    [Fact]
    public async Task TheNeutralLineIsNotSaidTwiceRunning()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Can k be zero?", "[TO_CODING] Yes. Go ahead.", "[TO_CODING] Please start coding.");
        await h.Typed("Can it be negative?", "[TO_CODING] No. Go ahead.", "[TO_CODING] Start coding.");
        var lines = await InterviewerLines(h);
        Assert.Equal(OutputFilter.FallbackLines(Phase.Clarify), lines.TakeLast(2).ToArray());
    }

    [Fact]
    public async Task AskingToStopLetsTheInterviewClose()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue("[END] Of course. Thanks for your time today.");
        await h.Engine.CandidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?");
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, (await h.Snapshot()).EndReason);
        Assert.Equal("Of course. Thanks for your time today.", (await InterviewerLines(h)).Last());
    }
}

// MARK: - Control tags in the middle of a reply

public class EngineStrayTagTests
{
    [Fact]
    public async Task StrayTagsAreNeitherSpokenNorObeyedButLogged()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed(Harness.Approach, "Okay. What does that cost? [TO_CODING] [WAIT] Go ahead. [WAIT]");
        Assert.Equal(Phase.Clarify, await h.Phase()); // only a tag that opens the reply is a request
        Assert.Equal("Okay. What does that cost? Go ahead.", (await InterviewerLines(h)).Last());
        Assert.Contains("Guard: removed 3 tags not at the start of the reply: [WAIT]×2, [TO_CODING]", GuardNotes(h));
        var record = h.ReplyRecords.LastOrDefault();
        Assert.Equal([], record?.Tags); // the record lists only the tag the reply opened with
    }
}

// MARK: - An [END] after the reply's first words

public class EngineLateEndTests
{
    private static List<TalkerReplyRecord> Records(Harness h) => h.ReplyRecords;

    /// 18 Nov: the talker wrote `[END]` after its goodbye every time, it was removed, and the
    /// interview ran 11 minutes past wrap-up.
    [Fact]
    public async Task AnEndAfterTheGoodbyeEndsTheInterviewAfterTheGoodbye()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Of course. Thanks for your time today. Good luck. [END]");
        await h.Engine.CandidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?");
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, (await h.Snapshot()).EndReason);
        Assert.Equal("Of course. Thanks for your time today. Good luck.", (await InterviewerLines(h)).Last());
        Assert.Empty(GuardNotes(h)); // nothing was removed or refused
        Assert.Equal([ControlTag.End], Records(h).LastOrDefault()?.Tags);
        Assert.Equal(2, h.Talker.RequestCount); // no other request
    }

    [Fact]
    public async Task AnEndBetweenSentencesSaysTheWordsOnEitherSide()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Of course, thanks for your time. [END] Good luck with the rest.");
        await h.Engine.CandidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?");
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal("Of course, thanks for your time. Good luck with the rest.", (await InterviewerLines(h)).Last());
        Assert.Equal(EndReason.Completed, (await h.Snapshot()).EndReason);
    }

    /// The same guards as an opening `[END]`: in coding at minute 0 it is refused. Words were said,
    /// so they stand, nothing is asked again, and the interview goes on.
    [Fact]
    public async Task AnEndTheGuardsRefuseAfterWordsWereSaidLeavesTheReplyAndTheInterview()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        await h.ReachCoding();
        var before = h.Talker.RequestCount;
        await h.Typed("So I want to stop when the two pointers cross.",
                      "That works. Thanks for your time. [END]");
        Assert.Equal(before + 1, h.Talker.RequestCount); // not asked again
        Assert.False(await h.Read(e => e.Ended));
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Equal("That works. Thanks for your time.", (await InterviewerLines(h)).Last());
        Assert.Contains(GuardNotes(h), n => n.Contains("refused [END] in coding after words were said"));
        Assert.Equal([], Records(h).LastOrDefault()?.Tags);
    }

    /// A reply that moves to wrap-up ends on a question for the candidate, so an `[END]` in it
    /// doesn't close the session on that question.
    [Fact]
    public async Task AnEndInTheReplyThatMovedToWrapUpWaitsForTheAnswer()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("I'm sorry, I have to wrap up soon. Can we end the interview?",
                      "[TO_WRAPUP] Of course. Any questions for me? [END]");
        Assert.Equal(Phase.WrapUp, await h.Phase());
        Assert.False(await h.Read(e => e.Ended));
        Assert.Equal("Of course. Any questions for me?", (await InterviewerLines(h)).Last());
        Assert.Contains("Guard: removed 1 tag not at the start of the reply: [END]", GuardNotes(h));
    }
}

// MARK: - Repetition

public class EngineRepetitionTests
{
    [Fact]
    public async Task AnExactRepeatIsTreatedAsWaitAndTheNextTurnIsTold()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Hmm.", "Take your time. What are you thinking?");
        await h.Typed("I'm still thinking.", "Take your time. What are you thinking?");
        Assert.Equal(2, (await InterviewerLines(h)).Count); // the repeat said nothing
        Assert.Contains(GuardNotes(h), n => n.Contains("repeated one of the last 3 lines"));
        var history = await h.Read(e => e.Conversation.Messages.ToList());
        Assert.Equal(ChatMessage.RoleType.User, history.LastOrDefault()?.Role); // like [WAIT], the turn joins history without a reply
        Assert.Empty(ConversationTests.PlacementViolations(history));

        await h.Typed("Maybe a set?", "What would you put in it?");
        Assert.Contains("Your previous reply repeated something you had already said", StateText(h.TalkerRequests[^1]));
        Assert.Equal("What would you put in it?", (await InterviewerLines(h)).Last());
        await h.Typed("The values.", "Okay. And then?");
        Assert.DoesNotContain("Your previous reply repeated", StateText(h.TalkerRequests[^1])); // said once
    }

    /// The review's case: asked to repeat the question, a good talker repeated it and the guard
    /// dropped it, leaving just "Sure.".
    [Fact]
    public async Task AskedToRepeatTheInterviewerRepeats()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("I think the set handles it.", "What would your loop do with a single element?");
        await h.Typed("Sorry, could you repeat the question?", "Sure. What would your loop do with a single element?");
        Assert.Equal("Sure. What would your loop do with a single element?", (await InterviewerLines(h)).Last());
        await h.Typed("Sorry?", "What would your loop do with a single element?");
        Assert.Equal("What would your loop do with a single element?", (await InterviewerLines(h)).Last());
        Assert.Empty(GuardNotes(h));
        Assert.True(new RepetitionSettings().AsksForRepeat("I didn't catch that, sorry"));
        Assert.True(new RepetitionSettings().AsksForRepeat("Sorry, I didn't get that."));
        Assert.False(new RepetitionSettings().AsksForRepeat("I'd keep a set of what I've seen."));
    }

    [Fact]
    public async Task ANearRepeatKeepsOnlyItsAcknowledgement()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Hmm.", "Take your time. What are you thinking?");
        await h.Typed("Still thinking.", "Okay. Take your time — what are you thinking about?");
        Assert.Equal("Okay.", (await InterviewerLines(h)).Last());
    }

    [Fact]
    public async Task DifferentQuestionsShortAnswersAndNewEndingsAreSaid()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Is it sorted?", "No, it isn't.");
        await h.Typed("Is it unique?", "No, it isn't.");
        await h.Typed("Linear time.", "What's the time complexity of your solution?");
        await h.Typed("Linear.", "What's the space complexity of your solution?");
        await h.Typed("Hmm.", "Take your time. What are you thinking?");
        await h.Typed("Not sure.", "Take your time. Want to try the first example?");
        Assert.Equal([
            "No, it isn't.", "No, it isn't.", "What's the time complexity of your solution?",
            "What's the space complexity of your solution?", "Take your time. What are you thinking?",
            "Take your time. Want to try the first example?",
        ], (await InterviewerLines(h)).TakeLast(6).ToList());
        Assert.Empty(GuardNotes(h));
    }

    /// A sentence is held back only while the reply is still the start of a recent line.
    [Fact]
    public void OnlyAReplyThatStartsLikeARecentLineWaits()
    {
        var check = new RepetitionGuard(recentLines: ["Take your time. What are you thinking?", "Yes."], minWords: 4);
        Assert.Equal([["take", "your", "time", "what", "are", "you", "thinking"]], check.Recent); // short lines don't count
        Assert.True(check.MightRepeat(RepetitionGuard.KeyWords("Take your time.")));
        Assert.False(check.MightRepeat(RepetitionGuard.KeyWords("What about duplicates?")));
        Assert.True(check.Repeats(RepetitionGuard.KeyWords("Okay, so take your time. What are you thinking about?")));
        Assert.False(check.Repeats(RepetitionGuard.KeyWords("Take your time.")));
        Assert.Empty(RepetitionGuard.KeyWords("Okay. Got it."));
    }
}

// MARK: - Stale thinker advice

public class EngineStaleAdviceTests
{
    internal static Notebook CutIn(double confidence) =>
        Fixtures.Notebook(cutIn: new Notebook.CutInAdvice(
            should: true, reason: CutInReason.Misunderstanding, confidence: confidence, line: "What does it need to return?"));

    /// A slow thinker flagged a misunderstanding after the code had changed
    /// and run, and the engine cut in on it.
    [Fact]
    public async Task NotesWrittenBeforeTheLatestEditAndRunCannotCutIn()
    {
        var gate = new Gate();
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Text(Fixtures.NotebookJSON(CutIn(0.95)), gate: gate));
        await h.ReachCoding();
        await h.Advance(1.25);
        await Fakes.Eventually("thinker running", () => h.Thinker.RequestCount == 1);
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();   // 1 of 2: not proof either way
        await h.Advance(3);
        gate.Open();
        await Fakes.Eventually("stale notebook", async () => await h.Read(e => e.NotebooksReceived) >= 1);
        await h.Advance(5);
        Assert.Equal(0, CutInsLogged(h));
        Assert.Contains(GuardNotes(h), n => n.Contains("dropped a misunderstanding cut-in: the notes were written before"));
    }

    [Fact]
    public async Task APendingCutInIsDroppedWhenTheCodeChanges()
    {
        var h = new Harness(mode: IOMode.Text, notebook: CutIn(0.9), thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.Typed("So I return the two positions.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.PendingCutIn) is not null);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return [0, 1]");
        Assert.Null(await h.Read(e => e.PendingCutIn));
        Assert.Contains(GuardNotes(h), n => n.Contains("dropped a misunderstanding cut-in: the code changed"));
    }

    [Fact]
    public async Task CodeThatPassesEveryTestIsNeverAMisunderstanding()
    {
        var h = new Harness(mode: IOMode.Text, notebook: CutIn(0.95), thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.Engine.RunTests();
        await Fakes.Eventually("fresh notes after the run", async () =>
            await h.Read(e => e.NotebookIsCurrent && e.PendingCutIn is not null));
        await h.Advance(5);
        Assert.Equal(0, CutInsLogged(h));
    }

    [Theory]
    [InlineData(0.8, 0)]
    [InlineData(0.9, 1)]
    public async Task WhileCodingAMisunderstandingNeedsMoreConfidence(double confidence, int cutIns)
    {
        var h = new Harness(mode: IOMode.Text, notebook: CutIn(confidence), thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return [0, 1]");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.NotebookIsCurrent));
        await h.Advance(3);
        await Fakes.Settle();  // quiet: no further cut-in is logged
        Assert.Equal(cutIns, CutInsLogged(h));
    }

    internal static Notebook.HintAdvice Level2 => new(
        levelGiven: 1, due: true, nextLevel: 2, wording: "Where could you keep the values you've seen?");

    /// The review's case: hints were held back by staleness like cut-ins, so one edit while the
    /// thinker ran withheld a due hint, while the notes still said it was due. The talker gave
    /// it anyway, the leak filter (not unlocked without the directive) dropped it, and the
    /// candidate heard the clarify fallback.
    [Fact]
    public async Task ADueHintIsGivenThoughTheyTypedWhileTheThinkerRan()
    {
        var gate = new Gate();
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(hint: Level2), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Text(Fixtures.NotebookJSON(Fixtures.Notebook(hint: Level2)), gate: gate));
        await h.Typed("I only have the nested loop.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually("thinker running", () => h.Thinker.RequestCount == 1);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    for i in range(len(nums)):");
        gate.Open();
        await Fakes.Eventually("notebook", async () => await h.Read(e => e.Notebook) is not null);
        await h.Typed("Still stuck.", "Could you keep the values you've seen in a hash set?");
        Assert.Contains("give hint level 2", StateText(h.TalkerRequests[^1]));
        Assert.Equal("Could you keep the values you've seen in a hash set?", (await InterviewerLines(h)).Last());
        Assert.Equal(2, (await h.Snapshot()).HintLevelGiven);
    }

    /// A run can show they're no longer stuck, so a hint waits for notes that have seen it.
    [Fact]
    public async Task AHintWaitsForNotesThatHaveSeenTheLatestRun()
    {
        Gate first = new(), second = new();
        var json = Fixtures.NotebookJSON(Fixtures.Notebook(hint: Level2));
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(hint: Level2), thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Text(json, gate: first));
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Text(json, gate: second));
        await h.Typed("I only have the nested loop.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually("thinker running", () => h.Thinker.RequestCount == 1);
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();
        first.Open();
        await Fakes.Eventually("the run's thinker call", () => h.Thinker.RequestCount == 2);
        await h.Typed("Let me look at it.", "Okay.");
        var state = StateText(h.TalkerRequests[^1]);
        Assert.DoesNotContain("give hint level 2", state);
        Assert.DoesNotContain("A hint is due", state); // the notes don't invite a hint the engine holds back
        second.Open();
        await Fakes.Eventually("notes that saw the run", async () => await h.Read(e => e.NotebookCoversLatestRun));
        await h.Typed("Still stuck.", "Where could you keep the values you've seen?");
        state = StateText(h.TalkerRequests[^1]);
        Assert.Contains("give hint level 2", state);
    }

    /// The notes' "A hint is due" line is shown only with the directive: a demanding interviewer
    /// holds level 3 back before the time warning, and the filter would block it.
    [Fact]
    public async Task TheNotesDontOfferAHintTheEngineHoldsBack()
    {
        var hint = new Notebook.HintAdvice(levelGiven: 2, due: true, nextLevel: 3, wording: "Look up each value's partner.");
        var h = new Harness(mode: IOMode.Text, notebook: Fixtures.Notebook(hint: hint), strictness: Strictness.Demanding, thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.Typed("Stuck.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.Notebook) is not null);
        await h.Typed("Still stuck.", "What have you tried so far?");
        var state = StateText(h.TalkerRequests[^1]);
        Assert.DoesNotContain("give hint level 3", state);
        Assert.DoesNotContain("A hint is due", state);
        Assert.Contains("Summary: Working through it.", state); // the rest of the notes are there
    }

    [Fact]
    public async Task StaleNotesLoseTheirReadyLines()
    {
        var n = Fixtures.Notebook();
        n.Playbook = [new Notebook.PlaybookLine(condition: "they're stuck", say: "Go ahead and write the code.")];
        var h = new Harness(mode: IOMode.Text, notebook: n, thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.Typed("Can k be zero?", "Yes.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => await h.Read(e => e.NotebookIsCurrent));
        await h.Typed("Okay.", "Mm-hm.");
        Assert.Contains("Go ahead and write the code.", StateText(h.TalkerRequests[^1]));
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Typed("Is this okay?", "Walk me through it.");
        var state = StateText(h.TalkerRequests[^1]);
        Assert.DoesNotContain("Go ahead and write the code.", state);
        Assert.Contains("from before their latest edit or test run", state);
    }
}

// MARK: - Time limits, snapshot, live state, phrases

public class EngineScalingAndStateTests
{
    [Fact]
    public async Task TimeLimitsScaleWithTheInterviewLength()
    {
        var settings = QuietSettings();
        settings.ThinkerSchedule = settings.ThinkerSchedule with { Enabled = false };
        var h = new Harness(mode: IOMode.Text, settings: settings, durationMinutes: 15,
                            talkerFallback: _ => ScriptedChatModel.Reply.Text("Okay, noted."));
        await h.StartThroughIntro();
        // 10 and 5 minutes left at 45 minutes are 3:20 and 1:40 left at 15.
        await h.Advance(11 * 60 + 30, step: 5);
        Assert.DoesNotContain(h.TalkerRequests, r => StateText(r).Contains("are left and they haven't started coding"));
        Assert.Equal(Phase.Approach, await h.Phase());
        await h.Advance(20, step: 5);
        await Fakes.Eventually(() => h.TalkerRequests.Any(r => StateText(r).Contains("About 3 minutes are left and they haven't started coding")));
        Assert.Contains(h.TalkerRequests, r => LastUserBlocks(r).LastOrDefault() == "[clock: 3:20 left]");
        await h.Advance(100, step: 5);
        Assert.Equal(Phase.FollowUps, await h.Phase());
        await Fakes.Eventually(() => h.TalkerRequests.Any(r => StateText(r).Contains("About 2 minutes are left, so the interview has moved to follow-ups")));
    }

    [Fact]
    public void TimeLimitSettingsKeepTheirValuesAtFortyFiveMinutes()
    {
        var @base = new TimeLimitSettings();
        Assert.Equal(@base, @base.Scaled(toMinutes: 45));
        var @short = @base.Scaled(toMinutes: 15);
        Assert.True(Math.Abs(@short.WarnAt - 200) < 1e-9 && Math.Abs(@short.ForceFollowUpsAt - 100) < 1e-9);
        Assert.Equal(30, @short.TimeUpGrace); // one closing exchange takes the same time
        Assert.Equal("10 minutes", Directive.MinutesLeft(600));
        Assert.Equal("a minute", Directive.MinutesLeft(70));
        Assert.Equal("under a minute", Directive.MinutesLeft(20));
    }

    [Fact]
    public async Task TheSnapshotHasTheLastTalkerRequestAndTheMicLevel()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        Assert.Equal(0, (await h.Snapshot()).LastTalkerRequestAt); // the intro request
        await h.Advance(2);
        h.Talker.Enqueue("It's never empty.");
        await h.Say("Can it be empty?", score: 0.9);
        await Fakes.Eventually(() => h.Talker.RequestCount == 2);
        var at = (await h.Snapshot()).LastTalkerRequestAt;
        Assert.NotNull(at);
        Assert.True(Math.Abs(at.Value - 3) < 0.01, "sent at the pause, interview time");
        h.Input!.Send(new SpeechInputEvent.Level(0.42f));
        await Fakes.Eventually(async () => (await h.Snapshot()).InputLevel == 0.42f);
        h.Input!.Send(new SpeechInputEvent.Level(7));
        await Fakes.Eventually(async () => (await h.Snapshot()).InputLevel == 1);
        Assert.DoesNotContain(h.Sink.Events, e => e.Kind is SessionEvent.KindType.SpeechInput { Event: SpeechInputEvent.Level });
    }

    [Fact]
    public async Task TheTalkerIsToldWhatIsInTheEditorAndHowTheLastRunWent()
    {
        var h = new Harness(mode: IOMode.Text, starterCode: Fixtures.PythonStarter);
        await h.StartThroughIntro();
        await h.Typed("Can it be empty?", "No.");
        Assert.Contains("Work so far: the editor is empty; no test run yet.", StateText(h.TalkerRequests[^1]));
        await h.Advance(60, step: 5);
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();
        await h.Advance(30, step: 5);
        await h.Typed("Should I go ahead and write the code?", "You have. Walk me through it.");
        Assert.Contains(
            "Work so far: they have written 6 lines of code (last edit 0:30 ago); the last run, at 1:00, passed 1 of 2 tests.",
            StateText(h.TalkerRequests[^1]));
        await h.Engine.CodeChanged(Fixtures.Solution + "\n# k = 0?");
        await h.Typed("Hmm.", "Okay.");
        Assert.Contains("passed 1 of 2 tests, and they have edited the code since.", StateText(h.TalkerRequests[^1]));
    }

    [Fact]
    public async Task TheStockPhrasesAreWhatTheEngineAsksTheMouthToPrepare()
    {
        var h = new Harness();
        await h.StartThroughIntro();
        var config = new InterviewConfig(dossier: Fixtures.Dossier, mode: IOMode.Voice);
        var phrases = InterviewEngine.StockPhrases(config: config, settings: new EngineSettings());
        await Fakes.Eventually(() => h.Output!.Prepared.SequenceEqual(phrases));
        Assert.Contains("Thanks for your time today, it was good talking with you.", phrases);
        Assert.Contains(OutputFilter.FallbackLine(Phase.Testing), phrases);
        Assert.Equal(phrases.Count, phrases.ToHashSet().Count);
    }
}

// MARK: - The live state's work line

public class TalkerWorkSoFarTests
{
    private static string State(string code = "", int? lines = null, RunResult? run = null, double? runAt = null,
                                double? editedAgo = null, double? runAgo = null)
    {
        var s = new TalkerTurnState(
            elapsed: 600, totalDuration: 2700, phase: Phase.Coding, phaseElapsed: 60, phaseBudget: 1080, language: CodeLanguage.Python,
            code: code, codeEditedAgo: editedAgo, lastRun: run, lastRunAgo: runAgo);
        s.LinesWritten = lines;
        s.LastRunAt = runAt;
        return s.WorkSoFar;
    }

    [Fact]
    public void EachEditorAndRunStateReadsPlainly()
    {
        Assert.Equal("Work so far: the editor is empty; no test run yet.", State());
        Assert.Equal("Work so far: nothing written yet beyond the starter code; no test run yet.", State(code: "def f():\n    pass\n", lines: 0));
        Assert.Equal(
            "Work so far: they have written 6 lines of code (last edit 1:10 ago); the last run, at 9:05, passed 2 of 2 tests (all of them).",
            State(code: Fixtures.Solution, lines: 6, run: Fixtures.AllPassRun, runAt: 545, editedAgo: 70, runAgo: 55));
        var compile = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Java, [], wallTimeMs: 1, message: "error: ';' expected");
        Assert.EndsWith("the last run, at 8:20, did not compile.", State(code: "x = (", lines: 1, run: compile, runAt: 500));
        var script = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], wallTimeMs: 1, message: "SyntaxError");
        Assert.EndsWith("did not start: an error before any test ran.", State(code: "x = (", lines: 1, run: script, runAt: 500));
        Assert.Contains("they have written 1 line of code", State(code: "x = 1", lines: null));
    }

    [Fact]
    public void AWalkthroughRedrawsARefusedDrawingWithoutSayingSo()
    {
        var s = new TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: Phase.Approach, phaseElapsed: 60, phaseBudget: 0,
                                    language: CodeLanguage.Python, code: "");
        s.DrawingProblems = ["point at \"cache\": no such part"];
        Assert.Contains("say in a few words that it didn't come", s.Render()); // an interview or a Socratic lesson owns up
        s.LessonLine = "Lesson: step 1 of 4.";
        var walk = s.Render();
        Assert.True(walk.Contains("did NOT reach the board:") && walk.Contains("- point at \"cache\": no such part"));
        Assert.True(walk.Contains("Never say a drawing failed") && walk.Contains("never repeat what they already heard"));
        Assert.DoesNotContain("say in a few words that it didn't come", walk);
    }

    [Fact]
    public void ACleanRunIsNotRepeatedBelowTheCode()
    {
        var s = new TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: Phase.Testing, phaseElapsed: 60, phaseBudget: 360,
                                    language: CodeLanguage.Python, code: Fixtures.Solution, lastRun: Fixtures.AllPassRun, lastRunAgo: 5);
        s.MoveNote = "Not yet: [TO_FOLLOWUPS].";
        var text = s.Render();
        Assert.DoesNotContain("Last test run", text);
        var lines = text.Split("\n");
        Assert.StartsWith("Work so far:", lines[3]); // right under the clock and the phase
        Assert.Equal("Not yet: [TO_FOLLOWUPS].", lines[4]);
    }
}
