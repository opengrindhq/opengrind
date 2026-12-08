using System.Text.Json;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// Learn mode: the teacher's prompts, the engine's policies
/// without a clock, the summary, and older files still reading as interviews.
public class LearnTests
{
    /// Today's Socratic lesson: a question with no lesson outline (a lesson on one goes by its steps, `StepsTests`). Swift's
    /// `static let`, a value a test may change: a new one each time.
    internal static InterviewConfig Config => new(
        Fixtures.SocraticDossier, language: CodeLanguage.Python, durationMinutes: 45, interviewerName: "Sam", candidateName: "Ada",
        mode: IOMode.Voice, strictness: Strictness.Demanding, purpose: SessionPurpose.Learn,
        priorProblems: [new PriorProblem("Best Time to Buy and Sell Stock", ["arrays"], ["learned", "interviewed"])]);

    private static InterviewConfig Decode(Dictionary<string, JSONValue> json) =>
        JsonSerializer.Deserialize(new JSONValue.Object(json).CompactText, CoreJson.Default.InterviewConfig)!;

    private static ProblemDossier DecodeDossier(Dictionary<string, JSONValue> json) =>
        JsonSerializer.Deserialize(new JSONValue.Object(json).CompactText, CoreJson.Default.ProblemDossier)!;

    // MARK: Older files

    [Fact]
    public void AnOlderConfigOrAnUnknownPurposeReadsAsAnInterview()
    {
        var json = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new InterviewConfig(Fixtures.Dossier), CoreJson.Default.InterviewConfig)).ObjectValue!;
        json.Remove("purpose");
        json.Remove("priorProblems");
        var old = Decode(json);
        Assert.True(old.Purpose == SessionPurpose.Interview && old.PriorProblems.Count == 0 && !old.IsLearning);
        json["purpose"] = "mentoring";
        var unknown = Decode(json);
        Assert.Equal(SessionPurpose.Interview, unknown.Purpose);
        var learn = JsonSerializer.Deserialize(JsonSerializer.Serialize(Config, CoreJson.Default.InterviewConfig), CoreJson.Default.InterviewConfig)!;
        Assert.True(learn.Purpose == SessionPurpose.Learn && learn.PriorProblems.Count == 1);

        // The teaching style: absent in an older file, Socratic when a later build's value is unknown, kept when known.
        Assert.True(old.TeachingStyle is null && !old.TeachesAlone);
        json["purpose"] = "learn";
        json["teachingStyle"] = "lecture";
        var later = Decode(json);
        Assert.True(later.TeachingStyle == TeachingStyle.Socratic && !later.TeachesAlone);
        json["teachingStyle"] = "walkthrough";
        var walk = Decode(json);
        Assert.True(walk.TeachingStyle == TeachingStyle.Walkthrough && walk.TeachesAlone);
    }

    [Fact]
    public void ADossierWithoutTeachingNotesStillDecodesAndPartialNotesFillIn()
    {
        var json = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(Fixtures.Dossier, CoreJson.Default.ProblemDossier)).ObjectValue!;
        Assert.False(json.ContainsKey("teaching"));
        var plain = DecodeDossier(json);
        Assert.Null(plain.Teaching);
        json["teaching"] = new JSONValue.Object(new() { ["intuition"] = "Check every pair, then remember what you've seen." });
        var partial = DecodeDossier(json);
        Assert.Equal("Check every pair, then remember what you've seen.", partial.Teaching?.Intuition);
        Assert.True(partial.Teaching?.Lesson.Count == 0 && partial.Teaching?.IsEmpty == false);
        // The older teaching fields of a published dossier are not read.
        json["teaching"] = new JSONValue.Object(new()
        {
            ["intuition"] = "i", ["analogies"] = new List<JSONValue> { "a" }, ["visualScripts"] = new List<JSONValue>(), ["practiceVariants"] = new List<JSONValue>(),
        });
        var older = DecodeDossier(json);
        Assert.Equivalent(new TeachingNotes("i"), older.Teaching, strict: true);
    }

    // MARK: Prompts

    [Fact]
    public void TheTeachersPromptIsLearnsAndHasNoClockOrStrictness()
    {
        var p = new TalkerPrompt(Config).SystemPrompt;
        foreach (var part in new[]
        {
            "You are Sam, a teacher working through one coding problem", "The learner's name is Ada.",
            "This is a learning session, not an interview. There is no clock", "Socratic first", "encourage one more try",
            "Intuition first", "counterexample", "- Best Time to Buy and Sell Stock (arrays): learned, interviewed",
            "lead them up it one step at a time", "Words that give the insight away",
        })
        {
            Assert.Contains(part, p, StringComparison.Ordinal);
        }
        Assert.True(!p.Contains("Demanding", StringComparison.Ordinal) && !p.Contains("Never give the solution", StringComparison.Ordinal));
        // The teaching drawing policy; with no board data the teacher is told it draws nothing.
        Assert.Equal(BoardDrawingPolicy.Teaching, Config.DrawingPolicy);
        Assert.Contains(PromptLibrary.Part("board-off"), p, StringComparison.Ordinal);
        Assert.DoesNotContain("def has_pair_with_gap", p, StringComparison.Ordinal);  // no reference code for a voice
        Assert.Empty(PromptLibrary.Placeholders(p));
    }

    [Fact]
    public void TheSecondMentorsPromptIsLearnsWithTheWholeDossier()
    {
        var p = new ThinkerSession(Config).SystemPrompt;
        Assert.Contains("You are the second mentor in a live, one-to-one learning session", p, StringComparison.Ordinal);
        Assert.Contains("cutIn: should is true only when you're confident (0.8 or more) they're solving a different problem", p, StringComparison.Ordinal);
        Assert.Contains("- Best Time to Buy and Sell Stock (arrays): learned, interviewed", p, StringComparison.Ordinal);
        Assert.Contains("def has_pair_with_gap", p, StringComparison.Ordinal);  // the thinker sees the references
        Assert.Empty(PromptLibrary.Placeholders(p));
    }

    [Fact]
    public void TeachingNotesReachLearnsPromptsOnly()
    {
        var config = Config;
        config.Dossier.Teaching = new TeachingNotes(
            intuition: "Checking every pair repeats work.", prerequisites: ["hash sets"],
            lesson: [new TeachingNotes.LessonStep("What do you check for each number?", "Says what to look up for each number.", ["pairs:seen"])]);
        var teacher = new TalkerPrompt(config).SystemPrompt;
        Assert.True(teacher.Contains("### Teaching notes", StringComparison.Ordinal) && teacher.Contains("Checking every pair repeats work.", StringComparison.Ordinal));
        Assert.Contains("1. Ask: What do you check for each number?\n   Goal: Says what to look up for each number.\n   Figures: pairs:seen", teacher, StringComparison.Ordinal);
        Assert.Contains("a step's goal is its exit test", teacher, StringComparison.Ordinal);
        Assert.DoesNotContain("Step-by-step pictures", teacher, StringComparison.Ordinal);
        config.Purpose = SessionPurpose.Interview;
        Assert.DoesNotContain("Teaching notes", new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);  // an interviewer never gets them
    }

    // MARK: Live state

    [Fact]
    public void TheLiveStateHasNoClockOrBudget()
    {
        var state = new TalkerTurnState(
            elapsed: 1_800, totalDuration: 2_700, phase: Phase.Approach, phaseElapsed: 700, phaseBudget: 540, language: CodeLanguage.Python);
        state.Untimed = true;
        var text = state.Render();
        Assert.Contains("Clock: 30:00 into the session. There is no time limit.", text, StringComparison.Ordinal);
        Assert.Contains("Stage: approach, 11:40 in.", text, StringComparison.Ordinal);
        Assert.True(!text.Contains("left", StringComparison.Ordinal) && !text.Contains("budget", StringComparison.Ordinal));
    }

    // The Swift suite's `theLearnerAndSummaryPromptsRender` is TheLearnerAndSummaryPromptsRender in ReportAndSimulationTests.

    // MARK: Phase guards

    private static PhaseFacts Facts(Phase phase, double minute = 200, int words = 0, int lines = 0, RunResult? run = null, bool askedToStop = false) =>
        new(phase: phase, elapsed: minute * 60, total: 45 * 60, phaseStartedAt: 0, plan: TimePlan.Standard45,
            timeLimits: new TimeLimitSettings(), approachWords: words, codeLinesWritten: lines, lastRun: run,
            lastRunIsOfCurrentCode: run is not null, testingTurns: phase >= Phase.Testing ? 1 : 0, askedToStop: askedToStop, untimed: true);

    private static bool Refused(PhaseVerdict v) => v is PhaseVerdict.Refuse;

    private static PhaseVerdict Accept => new PhaseVerdict.Accept();

    [Fact]
    public void MovesFollowTheWorkNotTheClock()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        // Hours in, nothing opens by the clock alone.
        Assert.True(Refused(guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, minute: 300))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToCoding, Facts(Phase.Approach, words: 15)));
        Assert.True(Refused(guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, lines: 6))));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToFollowUps, Facts(Phase.Testing, lines: 6, run: Fixtures.AllPassRun)));
        Assert.True(Refused(guards.Verdict(ControlTag.End, Facts(Phase.Coding, lines: 6))));
        Assert.True(Refused(guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Approach, words: 40))), "coding isn't skipped by the clock");
        // Asking to stop ends it anywhere; from follow-ups on, closing is open.
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Approach, askedToStop: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.Approach, askedToStop: true)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.End, Facts(Phase.FollowUps, lines: 6)));
        Assert.Equal(Accept, guards.Verdict(ControlTag.ToWrapUp, Facts(Phase.Testing, lines: 6, run: Fixtures.AllPassRun)));
        // The "Not yet:" lines name no time.
        var note = guards.Note(Facts(Phase.Testing, lines: 6, run: Fixtures.PassingRun));
        Assert.True(note?.Contains("Not yet: [TO_FOLLOWUPS]", StringComparison.Ordinal) == true && note?.Contains(':') == true);
        Assert.True(note is not null && !note.Contains("from ", StringComparison.Ordinal));
    }

    [Fact]
    public void EndingTheSessionCountsAsAskingToStop()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        Assert.True(guards.AsksToStop("Can we end the session here?"));
        Assert.True(guards.AsksToStop("I'd like to stop the session"));
    }

    // MARK: Engine

    [Fact]
    public async Task NoTimeLimitsNoForcedPhasesAndNoWordsHeldBack()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 10, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Learn,
                            dossier: Fixtures.SocraticDossier);
        await h.StartThroughIntro("Hi, I'm Sam. We'll learn this one together. Tell me what it's asking.");
        Assert.Contains("This is a learning session", h.TalkerRequests[0].System[0].Text, StringComparison.Ordinal);
        // Twice the nominal length, and nothing happens by the clock.
        await h.Advance(1_200, step: 5);
        Assert.False(await h.Read(e => e.Ended));
        Assert.Equal(Phase.Clarify, await h.Phase());
        var states = h.TalkerRequests.Select(r => r.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text).OfType<string>().ToList();
        Assert.NotEmpty(states);
        Assert.All(states, s => Assert.True(
            !s.Contains("are left", StringComparison.Ordinal) && !s.Contains("over its", StringComparison.Ordinal) && !s.Contains("time budget", StringComparison.Ordinal)));
        Assert.Contains("There is no time limit", states.Last(), StringComparison.Ordinal);

        // The technique, said by the teacher, is spoken: nothing is locked in Learn.
        h.Talker.Enqueue("That's it: keep the values you've seen in a hash set, and look up each partner value.");
        await h.Engine.CandidateTyped("I'm stuck. Can you just tell me?");
        await Fakes.Eventually("the answer", async () =>
            (await h.Snapshot()).Transcript.Any(e => e.Speaker == Speaker.Interviewer && e.Text.Contains("hash set", StringComparison.Ordinal)));
    }

    /// A lesson reads the reply the way an interview does: an `[END]` after the closing words
    /// ends it once the learner has asked to stop, and is refused, words said, before that.
    [Fact]
    public async Task ALessonsEndAfterTheClosingWordsEndsIt()
    {
        var h = new Harness(mode: IOMode.Text, purpose: SessionPurpose.Learn);
        await h.StartThroughIntro();
        h.Talker.Enqueue("That's a good place to stop. Your summary is on its way. [END]");
        await h.Engine.CandidateTyped("I'd like to stop the session.");
        await Fakes.Eventually(async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, (await h.Snapshot()).EndReason);
        Assert.Equal("That's a good place to stop. Your summary is on its way.",
            (await h.Snapshot()).Transcript.Last(e => e.Speaker == Speaker.Interviewer).Text);
    }

    [Fact]
    public async Task ALessonsEndBeforeTheWorkIsDoneIsRefusedAndTheLessonGoesOn()
    {
        var h = new Harness(mode: IOMode.Text, purpose: SessionPurpose.Learn);
        await h.StartThroughIntro();
        h.Talker.Enqueue("Nice, that's the idea. What would you try first? [END]");
        await h.Engine.CandidateTyped("I think a hash set would hold what I've seen.");
        await Fakes.Eventually("the reply", async () =>
            (await h.Snapshot()).Transcript.Any(e => e.Speaker == Speaker.Interviewer && e.Text.Contains("What would you try first?", StringComparison.Ordinal)));
        Assert.False(await h.Read(e => e.Ended));
        Assert.Contains(h.Sink.Events, e =>
            e.Kind is SessionEvent.KindType.Notice n && n.Value.Message.Contains("refused [END] in clarify after words were said", StringComparison.Ordinal));
    }

    [Fact]
    public async Task OnlyAMisreadProblemIsWorthACutIn()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Learn);
        await h.StartThroughIntro();
        Assert.True(await h.Read(e => e.CutInAllowed(new CutInCandidate(CutInReason.Misunderstanding, null, 0.9), 10)));
        Assert.False(await h.Read(e => e.CutInAllowed(new CutInCandidate(CutInReason.WrongApproach, null, 0.95), 10)));
        Assert.False(await h.Read(e => e.CutInAllowed(new CutInCandidate(CutInReason.Rambling, null, 0.95), 200)));
        Assert.False(await h.Read(e => e.CutInAllowed(new CutInCandidate(CutInReason.TimeLimit, null, 1), 30)));
    }

    [Fact]
    public async Task TheFirstStageEndsWhenTheLearnerHasTalkedItThrough()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("Mm-hm. Go on."), purpose: SessionPurpose.Learn,
                            dossier: Fixtures.SocraticDossier);
        await h.StartThroughIntro();
        await h.Engine.CandidateTyped("It wants to know whether any two numbers at different positions differ by exactly k.");
        await h.Advance(1);
        Assert.True(await h.Phase() == Phase.Clarify, "a restatement alone is still the problem");
        await h.Engine.CandidateTyped("I'd check every pair of numbers, which is slow, but maybe I could remember what I've seen.");
        await Fakes.Eventually("the idea stage", async () => await h.Phase() == Phase.Approach);
    }

    /// The 31 Oct session: the teacher drew once, only when asked twice. Asked, it is told to draw this turn; after two
    /// explanations that left the board alone, it is told again. A question with no board data is never nudged.
    [Fact]
    public async Task TheTeacherIsAskedToDraw()
    {
        var (facts, lines) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        string State() => h.TalkerRequests.LastOrDefault() is { } r ? StateText(r) : "";
        await h.Typed("Can you show it to me on the board?", replies: $"Sure. {lines[0]} Here it is for this one.");
        Assert.Contains("They asked to see it on the board", State(), StringComparison.Ordinal);
        await h.Typed("I'd check every pair of them.", replies: "Think about what the slow version keeps doing again on every single pass.");
        Assert.True(!State().Contains("without the board", StringComparison.Ordinal), "one drawing just now");
        await h.Typed("It compares the same numbers.", replies: "Right, and for a thousand numbers that is half a million comparisons to make.");
        await h.Typed("So that's too slow.", replies: "Yes.");
        Assert.Contains("Your last replies explained without the board", State(), StringComparison.Ordinal);

        var none = new CueHarness(null, SessionPurpose.Learn, mode: IOMode.Text);
        await none.StartThroughIntro();
        await none.Typed("Can you show it to me on the board?", replies: "Sure. Here are the numbers for this one.");
        Assert.DoesNotContain("They asked to see it on the board", none.TalkerRequests.LastOrDefault() is { } last ? StateText(last) : "", StringComparison.Ordinal);
    }

    /// The 2 Nov session: the learner spoke of "the diagram" and both the teacher and the second reader
    /// took the teacher's own drawing for theirs. The live state now says whether the learner drew anything.
    [Fact]
    public async Task TheLiveStateSaysWhetherTheLearnerHasDrawnAnything()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), talkerSeesImages: true, purpose: SessionPurpose.Learn);
        await h.StartThroughIntro();
        async Task<string> State(string typed)
        {
            var before = h.Talker.RequestCount;
            await h.Engine.CandidateTyped(typed);
            // A [WAIT] to a question is asked again for an answer, so one message can make two requests.
            // Wait for the run to finish, or the second one lands in the next message's count.
            await Fakes.Eventually($"a request for {typed}", () => h.Talker.RequestCount > before);
            await Fakes.Eventually($"the run for {typed} to end", async () => await h.Read(e => e.Run) is null);
            return StateText(h.TalkerRequests.Last());
        }
        static BoardSnapshot Picture(byte seed, bool byCandidate, int? candidateElements)
        {
            var p = Fixtures.BoardPicture(seed);
            p.ByCandidate = byCandidate;
            p.CandidateElements = candidateElements;
            return p;
        }
        const string marks = "own marks on the board";

        Assert.True(!(await State("Hello.")).Contains(marks, StringComparison.Ordinal), "no picture yet: nothing to say");

        await h.Engine.BoardChanged(Picture(1, byCandidate: false, candidateElements: 0));
        var none = await State("What diagram?");
        Assert.Contains("Their own marks on the board: none, so everything on it is yours.", none, StringComparison.Ordinal);
        Assert.EndsWith("The learner's own marks on the board: none, so everything on it is the mentor's.",
            await h.Read(e => e.TeachingBoardLine(forThinker: true)), StringComparison.Ordinal);

        await h.Engine.BoardChanged(Picture(2, byCandidate: true, candidateElements: 2));
        Assert.Contains("Their own marks on the board: some (the picture shows them in indigo; yours are in the plain pen, apart from your highlights and pointers).",
            await State("I added a box."), StringComparison.Ordinal);

        await h.Engine.BoardChanged(Picture(3, byCandidate: true, candidateElements: null));
        Assert.True(!(await State("And again.")).Contains(marks, StringComparison.Ordinal), "a page that doesn't count says nothing, not none");

        await h.Engine.BoardChanged(Picture(4, byCandidate: false, candidateElements: 0));
        await h.Advance(1, step: 1);   // a stroke after the picture, as a real one is
        await h.Engine.BoardActivity();
        await h.Advance(2, step: 1);
        var drawing = await State("Drawing now.");
        Assert.True(drawing.Contains("they're drawing right now", StringComparison.Ordinal) && !drawing.Contains(marks, StringComparison.Ordinal),
            "the picture is out of date mid-stroke");
    }

    [Fact]
    public void LearningSettingsLengthenTurnsAndSilences()
    {
        var s = new EngineSettings();
        s.AdaptForLearning();
        Assert.True(s.OutputFilter.MaxSentences == 8 && s.OutputFilter.MaxWords == 160);
        var lesson = new EngineSettings();
        lesson.AdaptForLearning(sql: true);
        Assert.True(lesson.OutputFilter.MaxSentences == 7 && lesson.OutputFilter.MaxWords == 110);
        Assert.True(s.Silence.DiscussionNudgeAfter == 120 && s.Silence.CodingNudgeAfter == 240);
        Assert.True(s.TalkerMaxTokens >= 450);
        Assert.Contains("summary", s.Lines.Closing, StringComparison.Ordinal);
    }

    // MARK: The summary

    internal const string SummaryJSON = """
        {"headline":"You found the set idea yourself.","pattern":{"name":"Seen set","explanation":"Remember what you passed."},
         "keyInsight":"Look up the partner instead of scanning for it.","howItWorks":"One pass with a set. O(n).",
         "mistakes":[{"mistake":"Compared neighbours only","lesson":"One, five, three breaks it.","minute":4.5},{"lesson":"no mistake text"}],
         "connections":["Two Sum: the same lookup."],
         "nextSteps":[{"kind":"Practice again","text":"Solve it again tomorrow.","inDays":1},{"kind":"mock interview","text":"Interview on it.","inDays":4},{"kind":"dance","text":"?"}],
         "solutionCode":"def has_pair_with_gap(nums, k):\n    return False"}
        """;

    [Fact]
    public void TheSummaryDecodesLeniently()
    {
        var s = StructuredReply.Decode(CoreJson.Default.LearnSummary, SummaryJSON);
        Assert.True(s.PatternName == "Seen set" && s.KeyInsight.StartsWith("Look up", StringComparison.Ordinal));
        Assert.True(s.Mistakes.Count == 1 && s.Mistakes[0].Minute == 4.5);
        Assert.True(s.NextSteps.Select(n => n.Kind).SequenceEqual([LearnSummary.NextStep.KindType.Practise, LearnSummary.NextStep.KindType.Interview]),
            "near misses mapped, an unknown kind dropped");
        Assert.NotEmpty(s.DecodingRepairs);
        // Saved and read back unchanged.
        var again = JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(s, CoreJson.Default.LearnSummary), CoreJson.Default.LearnSummary)!;
        Assert.Equivalent(s, again, strict: true);
        Assert.ThrowsAny<StructuredReplyError>(() => StructuredReply.Decode(CoreJson.Default.LearnSummary, """{"headline":"Nice."}"""));
    }

    [Fact]
    public void TheSummaryRequestUsesItsOwnPromptAndSchema()
    {
        var input = new ReportInput(
            config: Config, transcript: [new TranscriptEntry(Speaker.Candidate, "I'd use a set.", start: 60)],
            codeTimeline: [], testRuns: [], evidence: [], finalNotebook: null, phaseTimeline: [], hintLevelGiven: 1,
            endReason: EndReason.Completed, elapsed: 900);
        var request = new LearnSummaryGenerator().Request(input);
        Assert.Contains("You write the summary a learner reads", request.System[0].Text);
        Assert.Equal(LearnSummary.Schema, request.JsonSchema);
        var text = request.Messages[0].Text;
        Assert.StartsWith("Learn session with a mentor: Pair With Gap, in Python 3. No time limit; ran 15 min", text);
        Assert.Contains("## Problems they've done before\n- Best Time to Buy and Sell Stock (arrays): learned, interviewed", text);
        Assert.True(text.EndsWith("Write the summary.", StringComparison.Ordinal) && !text.Contains("Write the report."));
        // The report's own request is unchanged.
        var interview = input with { Config = input.Config with { Purpose = SessionPurpose.Interview } };
        Assert.EndsWith("Write the report.",
            ReportGenerator.Of("{{LANGUAGE}} {{STRICTNESS}} {{DOSSIER}}").Request(interview).Messages[0].Text);
    }

    [Fact]
    public void ANextStepIsNamedInAmericanEnglishAndTheSavedWordStays()
    {
        Assert.Equal(["Practice", "Interview", "Variant", "Related"], RawEnum.AllCases<LearnSummary.NextStep.KindType>().Select(k => k.Label));
        Assert.True(RawEnum.Of(LearnSummary.NextStep.KindType.Practise) == "practise",
            "summaries already saved and the model's schema use this word");
    }

    [Fact]
    public void TheSummaryAsMarkdown()
    {
        var s = StructuredReply.Decode(CoreJson.Default.LearnSummary, SummaryJSON);
        var md = s.Markdown(fence: "python");
        Assert.StartsWith("## The pattern: Seen set", md);
        Assert.Contains("- [4:30] **Compared neighbours only** One, five, three breaks it.", md);
        Assert.Contains("- Practice (tomorrow): Solve it again tomorrow.", md);
        Assert.Contains("```python\ndef has_pair_with_gap", md);
    }
}
