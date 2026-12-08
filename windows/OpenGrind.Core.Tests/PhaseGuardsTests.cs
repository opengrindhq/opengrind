namespace OpenGrind.Core.Tests;

/// The phase guards as a pure value. A 45-minute
/// interview on the standard plan: intro 2, clarify 4, approach 9, coding 18, testing 6,
/// follow-ups 4, wrap-up 2 minutes.
public class PhaseGuardsTests
{
    private readonly PhaseGuards guards = new(new PhaseGuardSettings());

    /// By default the run, if any, is of the code in the editor, and a phase from testing on has
    /// had one candidate turn in testing.
    private static PhaseFacts Facts(
        Phase phase, double at, double? phaseStartedAt = null, double minutes = 45,
        int words = 0, int lines = 0, RunResult? run = null, bool runIsOfCurrentCode = true, bool saidDone = false,
        int? testingTurns = null, bool askedToStop = false) =>
        new(phase: phase, elapsed: at * 60, total: minutes * 60, phaseStartedAt: (phaseStartedAt ?? at) * 60,
            plan: TimePlan.Standard45.Scaled(minutes), timeLimits: new TimeLimitSettings().Scaled(minutes),
            approachWords: words, codeLinesWritten: lines, lastRun: run,
            lastRunIsOfCurrentCode: run is not null && runIsOfCurrentCode, saidDone: saidDone,
            testingTurns: testingTurns ?? (phase >= Phase.Testing ? 1 : 0), askedToStop: askedToStop);

    private static bool Refused(PhaseVerdict v) => v is PhaseVerdict.Refuse;

    private static PhaseVerdict Accept => new PhaseVerdict.Accept();
    private static PhaseVerdict Ignore => new PhaseVerdict.Ignore();
    private static PhaseVerdict Refuse(string reason) => new PhaseVerdict.Refuse(reason);

    // MARK: [TO_CODING]

    [Fact]
    public void CodingNeedsAnApproachOrCode()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToCoding, Facts(Phase.Clarify, at: 3, words: 9))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Clarify, at: 3, words: 15)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 7, lines: 2))); // they're already coding
        Assert.True(Refused(guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 7, lines: 1))));
        // The engine's own directives ask for the move: approach over budget, or the time warning.
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 16, phaseStartedAt: 6)));
        Assert.True(Refused(guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 14, phaseStartedAt: 6))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, at: 35))); // 10 minutes left
    }

    [Fact]
    public void ApproachWordsAreStatementsNotQuestionsOrAcknowledgements()
    {
        Assert.Equal(0, PhaseGuards.StatementWords("Can the list be empty? Can k be zero?"));
        Assert.Equal(0, PhaseGuards.StatementWords("Okay, got it, thanks."));
        Assert.Equal(7, PhaseGuards.StatementWords("Okay. I'd keep a set of seen values."));
        Assert.Equal(6, PhaseGuards.StatementWords("so i would sort it first")); // a partial without punctuation counts
        Assert.Equal(9, PhaseGuards.StatementWords("Could I sort it? Then scan from both ends.")); // a proposal, then a statement
    }

    /// The review's case: a greeting and "let me read it" came to 16 words, and `[TO_CODING]`
    /// was accepted at 0:00 on them.
    [Fact]
    public void SmallTalkIsNotAnApproach()
    {
        Assert.Equal(0, PhaseGuards.StatementWords(
            "Thanks, nice to meet you too. Okay, let me read through the problem statement carefully first."));
        var withNames = new PhaseGuards(new PhaseGuardSettings(), names: ["Sam", "Alex Kim"]);
        Assert.Equal(0, withNames.StatementWordsWithNames("Hi Sam, I'm Alex, good to meet you. Give me a second to read it."));
        Assert.Equal(2, PhaseGuards.StatementWords("Hi Sam.")); // names are small talk only when the engine supplies them
        Assert.Equal(0, PhaseGuards.StatementWords("Sounds good, I'm ready to get started. Let me think about it for a minute."));
        Assert.Equal(5, PhaseGuards.StatementWords("Okay, let me think. I'd start from the left.")); // the approach still counts
        // Saying there is an idea, or no more questions, isn't one either.
        Assert.Equal(0, PhaseGuards.StatementWords("No, I don't have any more questions. I think I have an idea."));
        Assert.Equal(0, PhaseGuards.StatementWords("Alright, I think I have a plan."));
    }

    /// The review's other case: an approach asked as a question counted nothing, so a good
    /// talker's "[TO_CODING] Yes, that works" was refused with a reason the transcript contradicted.
    [Fact]
    public void AProposalAskedAsAQuestionCounts()
    {
        var proposal = "Could I keep a set of the values I've seen and, for each new value, check whether x minus k "
            + "or x plus k is already in it? That would be linear, right?";
        Assert.True(PhaseGuards.StatementWords(proposal) >= new PhaseGuardSettings().MinApproachWords);
        Assert.Equal(4, PhaseGuards.StatementWords("That would be linear, right?")); // the statement in a tag question
        Assert.Equal(9, PhaseGuards.StatementWords("What if I sort it and use two pointers?"));
        // Clarifying questions in the same form, and asking to start, are not an approach.
        Assert.Equal(0, PhaseGuards.StatementWords("Can I assume the input fits in memory?"));
        Assert.Equal(0, PhaseGuards.StatementWords("Can we have duplicates in the list?"));
        Assert.Equal(0, PhaseGuards.StatementWords("Should I return false for an empty list?"));
        Assert.Equal(0, PhaseGuards.StatementWords("Can I start coding?"));
        Assert.Equal(0, PhaseGuards.StatementWords("Can I modify the input array?"));
        Assert.Equal(7, PhaseGuards.StatementWords("Could I use a hash set here?")); // a proposal
        Assert.Equal(0, PhaseGuards.StatementWords("Is that right?")); // a question, not a tag
    }

    [Fact]
    public void ARefusedCodingMoveIsWordedSoItCantContradictTheTranscript()
    {
        Assert.Equal(Refuse("the approach hasn't been talked through yet"), guards.Verdict(ControlTag.ToCoding, Facts(Phase.Clarify, at: 3)));
        Assert.Equal("Not yet: [TO_CODING]. The approach hasn't been talked through "
                + "yet: ask how they'd solve it, or probe the idea they have. It's accepted once they've described it "
                + "or started writing code.", guards.Note(Facts(Phase.Clarify, at: 3)));
    }

    // MARK: [TO_TESTING]

    [Fact]
    public void TestingNeedsCode()
    {
        Assert.True(Refused(guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 20, phaseStartedAt: 15))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 20, phaseStartedAt: 15, lines: 1)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Coding, at: 34, phaseStartedAt: 15))); // coding over budget
    }

    // MARK: [TO_FOLLOWUPS]

    [Fact]
    public void FollowUpsWaitForWorkingCodeOrTheClock()
    {
        var failing = Fixtures.PassingRun; // 1 of 2
        // Follow-ups open by the clock at 45 − (4 + 2) − ½ (18 + 6) = 27 minutes.
        Assert.Equal(27 * 60, guards.FollowUpsOpenAt(Facts(Phase.Testing, at: 0)));
        var early = guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, run: failing));
        Assert.Equal(Refuse("30:00 are left and their last run passed 1 of 2 tests"), early);
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 27, lines: 6, run: failing)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, run: Fixtures.AllPassRun)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Coding, at: 12, lines: 6, run: Fixtures.AllPassRun))); // every test passing skips testing
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6))));
    }

    /// The task's exception: they said they're done and testing has been visited. "Done" stands
    /// in for a run, so it can't overrule a run of the same code that failed.
    [Fact]
    public void DoneOpensFollowUpsOnceTestingHasHadATurn()
    {
        var failing = Fixtures.PassingRun; // 1 of 2
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, saidDone: true))); // traced by hand, never run
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, run: failing, runIsOfCurrentCode: false,
                                                         saidDone: true))); // fixed since the failing run
        var broken = new RunResult(RunResult.StatusType.Unavailable, CodeLanguage.Python, [], 1, message: "no runner");
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, run: broken, saidDone: true))); // a runner failure says nothing about the code
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, run: failing, saidDone: true))),
                "their current code fails a test");
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Coding, at: 15, lines: 6, saidDone: true))),
                "said in coding: it starts testing, it doesn't skip it");
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, at: 15, lines: 6, saidDone: true, testingTurns: 0))),
                "testing hasn't had a turn yet");
        Assert.True(guards.Note(Facts(Phase.Testing, at: 15, lines: 6, run: failing, saidDone: true))?
            .Contains("once they say they're done (unless a run of their current code fails)") == true);
    }

    [Fact]
    public void ARunWithNoCasesProvesNothing()
    {
        var empty = new RunResult(RunResult.StatusType.Passed, CodeLanguage.Python, [], 1);
        Assert.False(empty.PassedEveryTest);
        Assert.True(Fixtures.AllPassRun.PassedEveryTest && !Fixtures.PassingRun.PassedEveryTest);
    }

    // MARK: [TO_WRAPUP] and [END]

    [Fact]
    public void AnEarlyFinisherGetsFollowUpsUntilTwoThirdsOfTheInterview()
    {
        // Follow-ups from minute 12: closing opens at max(12 + 4, ⅔ × 45 = 30) = 30.
        Assert.Equal(30 * 60, guards.CloseOpensAt(Facts(Phase.FollowUps, at: 12)));
        Assert.True(Refused(guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.FollowUps, at: 20, phaseStartedAt: 12))));
        Assert.True(Refused(guards.Verdict(ControlTag.End, Facts(Phase.FollowUps, at: 20, phaseStartedAt: 12))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.FollowUps, at: 30, phaseStartedAt: 12)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.FollowUps, at: 30, phaseStartedAt: 12)));
        // A late start still gets the follow-up budget, but never past the planned window.
        Assert.Equal(38 * 60, guards.CloseOpensAt(Facts(Phase.FollowUps, at: 34)));
        Assert.Equal(39 * 60, guards.CloseOpensAt(Facts(Phase.FollowUps, at: 37)));
    }

    [Fact]
    public void ClosingIsAllowedOnTheScheduleOrWhenTheyAskToStop()
    {
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Testing, at: 39, lines: 6))); // 6 minutes left
        Assert.True(Refused(guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Testing, at: 38, lines: 6))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Testing, at: 20, lines: 6, askedToStop: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.Coding, at: 20, askedToStop: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Clarify, at: 5, askedToStop: true))); // asking to stop overrides 'coding can't be skipped'
        Assert.True(Refused(guards.Verdict(ControlTag.End, Facts(Phase.Testing, at: 39, lines: 6))), "[END] waits for follow-ups");
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.WrapUp, at: 20)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.Coding, at: 43.5))); // inside the wrap-up budget
    }

    [Fact]
    public void TheRulesScaleWithTheInterview()
    {
        // 30 minutes: coding 12, testing 4, follow-ups 2:40, wrap-up 1:20.
        var f = Facts(Phase.Testing, at: 0, minutes: 30);
        Assert.True(Math.Abs(guards.FollowUpsOpenAt(f) - (30 - 4 - 8) * 60) < 1e-6);
        Assert.True(Math.Abs(guards.CloseOpensAt(Facts(Phase.FollowUps, at: 8, minutes: 30)) - 20 * 60) < 1e-6);
    }

    // MARK: Structure

    [Fact]
    public void MovesThatAreNotMovesAreIgnored()
    {
        Assert.Equal(Ignore, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Testing, at: 30))); // backwards
        Assert.Equal(Ignore, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Testing, at: 30))); // already there
        Assert.Equal(Ignore, guards.Verdict(ControlTag.Wait, Facts(Phase.Intro, at: 0)));
        Assert.Equal(Ignore, guards.Verdict(ControlTag.Wait, Facts(Phase.Coding, at: 20)));
    }

    /// The 18 Nov trial: the greeting opened with [TO_CODING], then "No. Intro phase: stay in intro.", and the
    /// correction was spoken. A move or [END] during the intro is refused, so the reply is dropped and asked again.
    [Fact]
    public void AMoveOpeningTheGreetingIsRefused()
    {
        Assert.Equal(Refuse(PhaseGuards.StillOpening), guards.Verdict(ControlTag.ToCoding, Facts(Phase.Intro, at: 0, words: 50)));
        Assert.Equal(Refuse(PhaseGuards.StillOpening), guards.Verdict(ControlTag.End, Facts(Phase.Intro, at: 0)));
    }

    /// The simulation of 30 Oct: the candidate wrote and ran a passing solution at 3:11 while
    /// still talking it through, and "[TO_TESTING]" was refused four times with "they haven't
    /// written the code yet".
    [Fact]
    public void CodeWrittenDuringTheApproachCanBeTestedWithoutACodingPhase()
    {
        var passing = Fixtures.AllPassRun;
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToTesting, Facts(Phase.Approach, at: 4, lines: 6, run: passing)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Approach, at: 4, lines: 6, run: passing)));
        Assert.True(Refused(guards.Verdict(ControlTag.ToTesting, Facts(Phase.Approach, at: 4, lines: 1))));
    }

    [Fact]
    public void TurnedOffOnlyTheStructuralRulesRemain()
    {
        var settings = new PhaseGuardSettings { Enabled = false };
        var off = new PhaseGuards(settings);
        Assert.Equal(Accept, off.Verdict(ControlTag.ToCoding, Facts(Phase.Clarify, at: 1)));
        Assert.Equal(Accept, off.Verdict(ControlTag.ToFollowUps, Facts(Phase.Coding, at: 3)));
        Assert.True(Refused(off.Verdict(ControlTag.ToFollowUps, Facts(Phase.Clarify, at: 3))), "coding still can't be skipped");
        Assert.True(Refused(off.Verdict(ControlTag.ToTesting, Facts(Phase.Approach, at: 3, lines: 1))));
        Assert.Equal(Accept, off.Verdict(ControlTag.ToTesting, Facts(Phase.Approach, at: 3, lines: 6))); // code written while talking it through is coding done early
        Assert.True(Refused(off.Verdict(ControlTag.End, Facts(Phase.Clarify, at: 3, askedToStop: true))));
        Assert.Equal(Accept, off.Verdict(ControlTag.End, Facts(Phase.FollowUps, at: 5)));
        Assert.Equal(4 * 60, off.EffectiveBudget(Facts(Phase.FollowUps, at: 12)));
        Assert.Null(off.Note(Facts(Phase.FollowUps, at: 12)));
    }

    // MARK: Budgets and notes

    [Fact]
    public void BudgetsStretchWhileTheMoveOnWouldBeRefused()
    {
        // Follow-ups from minute 12 run to minute 30, not 16: no "over budget" before closing is allowed.
        Assert.Equal(18 * 60, guards.EffectiveBudget(Facts(Phase.FollowUps, at: 13, phaseStartedAt: 12)));
        // Testing from minute 10 with a failing run: until follow-ups open at 27.
        var failing = Facts(Phase.Testing, at: 11, phaseStartedAt: 10, lines: 6, run: Fixtures.PassingRun);
        Assert.Equal(17 * 60, guards.EffectiveBudget(failing));
        // Once every test passes, testing is back to its own 6 minutes.
        var passing = Facts(Phase.Testing, at: 11, phaseStartedAt: 10, lines: 6, run: Fixtures.AllPassRun);
        Assert.Equal(6 * 60, guards.EffectiveBudget(passing));
        Assert.Equal(18 * 60, guards.EffectiveBudget(Facts(Phase.Coding, at: 11, phaseStartedAt: 10)));
    }

    [Fact]
    public void NotesSayWhichMoveIsntAvailableYet()
    {
        Assert.True(guards.Note(Facts(Phase.Approach, at: 7))?.StartsWith("Not yet: [TO_CODING].", StringComparison.Ordinal) == true);
        Assert.Null(guards.Note(Facts(Phase.Approach, at: 7, words: 20)));
        Assert.Equal("Not yet: [TO_TESTING]. There's no code in the editor yet.", guards.Note(Facts(Phase.Coding, at: 12)));
        var testing = guards.Note(Facts(Phase.Testing, at: 15, lines: 6, run: Fixtures.PassingRun));
        Assert.True(testing?.Contains("Their last run passed 1 of 2 tests") == true);
        Assert.True(testing?.Contains("from 27:00") == true);
        Assert.True(guards.Note(Facts(Phase.FollowUps, at: 13, phaseStartedAt: 12))?.Contains("Accepted from 30:00") == true);
        Assert.Null(guards.Note(Facts(Phase.WrapUp, at: 43)));
    }

    // MARK: The candidate's words

    [Fact]
    public void DoneAndStopPhrasesAreSpecific()
    {
        Assert.True(guards.SaysDone("Okay, I think I'm done."));
        Assert.True(guards.SaysDone("I think that works now"));
        Assert.True(guards.SaysDone("I'm done, I think it works."));
        Assert.True(guards.SaysDone("Okay, I'm done coding, does that look okay to you?"), "the question is the last clause");
        Assert.False(guards.SaysDone("I'm not sure this is right"));
        Assert.True(guards.AsksToStop("Sorry, can we stop for today? I have to leave."));
        Assert.True(guards.AsksToStop("I’d like to stop the interview, please"));
        Assert.True(guards.AsksToStop("I'm sorry, something came up and I have to leave. Can we end the interview?"));
        Assert.True(guards.AsksToStop("Can we end the interview here, if that's okay?"));
        Assert.True(guards.AsksToStop("I have to leave now if that's alright with you."));
        Assert.True(guards.AsksToStop("Okay, can we wrap up the interview?"));
        Assert.True(guards.AsksToStop("Sorry, I have to go right now."));
        Assert.True(guards.SaysDone("Okay, I'm done here."));
        Assert.False(guards.AsksToStop("Okay, let's wrap up."), "it can close a trace as easily as the interview");
        Assert.False(guards.AsksToStop("I need to go over the array twice"));
        Assert.False(guards.AsksToStop("the loop should stop when they meet"));
    }

    /// The review's cases: substring matching took ordinary algorithm talk for a request to
    /// stop, which lets a weak talker's `[END]` through in coding at minute 0.
    [Theory]
    [InlineData("I want to stop when the two pointers cross.")]
    [InlineData("I've got to go through every coin once.")]
    [InlineData("Then I have to drop the leftmost element from the window.")]
    [InlineData("I'd like to stop the loop early when the sum goes over.")]
    [InlineData("Once we find a pair, can we stop here?")]
    [InlineData("Can we stop here? The rest of the trace is the same.")]
    [InlineData("When the window is empty I have to leave the loop.")]
    [InlineData("At that point I have to go back to the left pointer.")]
    // "Right" and "here" aren't trailing fillers: these move a pointer and point at the code.
    [InlineData("Now I have to go right.")]
    [InlineData("So I have to go here.")]
    public void AlgorithmTalkIsNotAStopRequest(string text) => Assert.False(guards.AsksToStop(text));

    /// The review's case: "that should work" inside a trace set a sticky "done".
    [Theory]
    [InlineData("For the first example that should work, but the hidden case fails, let me look.")]
    [InlineData("I think it works, but let me check the empty case.")]
    [InlineData("I'm done. Actually, wait, k can be zero.")]
    [InlineData("It works if k is positive.")]
    [InlineData("I'm not sure that should work.")]
    [InlineData("I think it works?")]
    [InlineData("That works.")]
    [InlineData("Once the set has it, it works.")]
    public void DoneMustBeSaidAsAClaim(string text) => Assert.False(guards.SaysDone(text));
}
