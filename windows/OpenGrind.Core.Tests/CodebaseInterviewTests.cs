namespace OpenGrind.Core.Tests;

/// A Codebase Interview: the voice holds a bug's words back until a run passes that bug's tests, never sees
/// a later phase, and asks for a walkthrough after a big paste. The report's numbers are code's.
public class CodebaseInterviewTests
{
    internal static List<CodebasePhase> Phases =>
    [
        new CodebasePhase("fix", "Fix the reported bugs", CodebasePhaseKind.Fix, "Four tests fail. Make them pass."),
        new CodebasePhase("build", "Work out only what changed", CodebasePhaseKind.Build, "Recompute only the readers."),
        new CodebasePhase("scale", "Big sheets", CodebasePhaseKind.Scale, "Make it finish on big sheets."),
    ];

    internal static CodebaseHeldBack.Bug Bug => new(
        id: "D1", reported: "A cell far along shows the wrong one.", what: "The letters lose a carry.", tests: ["ex1", "zero-k"],
        neverReveal: ["column number"], phase: "fix");

    internal static CodebaseDossier Notes => new(
        orientation: "Show them the files, the tests view and Run.",
        minutes: new() { ["inherited-project"] = new() { ["intro"] = 5, ["fix"] = 10, ["build"] = 30, ["scale"] = 10, ["wrap-up"] = 5 } },
        probes: new()
        {
            ["fix"] = [new CodebaseDossier.Probe("Which test proves the fix?", "The far one.")],
            ["build"] = [new CodebaseDossier.Probe("How many times is the bottom cell worked out?", "Once.")],
        },
        watch: [new CodebaseDossier.WatchType("big-fix", "fix", "Pastes whole files without reading.", "What changed?", signals: ["big-paste"])],
        wrapUp: "Ask what they would change next.", neverReveal: ["ordering trick"]);

    internal static ProblemDossier Dossier
    {
        get
        {
            var d = Fixtures.Dossier;
            d.Statement = "You've joined the team that owns a small engine. Users have reported wrong answers.";
            d.NeverReveal = ["column number", "ordering trick"];
            d.CodebaseRound = new CodebaseRoundNotes(
                CodebaseFormat.InheritedProject, Phases, [], Notes, [Bug], [],
                reference: "=== sheet.py ===\nREFERENCE_LINE\n", chapter: "CHAPTER_TEXT");
            d.CodebaseRound.Start = "=== sheet.py ===\nstart\n";
            d.TimePlan = d.CodebaseRound.TimePlan;
            return d;
        }
    }

    [Fact]
    public void TheDossierIsACodebaseRoundWithAnHourPlannedFromItsMinutes()
    {
        var d = Dossier;
        Assert.Equal(SessionFormat.Codebase, d.Format);
        Assert.Equal(60, d.TimePlan.Total);
        Assert.Equal(50, d.TimePlan.Coding);
    }

    [Fact]
    public void TheVoicesPromptHoldsNoBugWordNoLaterPhaseNoReferenceAndNoGoodAnswer()
    {
        var config = new InterviewConfig(Dossier, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard);
        var talker = new TalkerPrompt(config).SystemPrompt;
        foreach (var held in new[]
        {
            "column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
            "REFERENCE_LINE", "CHAPTER_TEXT", "The far one", "Once.",
        })
        {
            Assert.False(talker.Contains(held, StringComparison.Ordinal), $"the talker's prompt holds {held}");
        }
        Assert.Contains("Show them the files", talker, StringComparison.Ordinal);
        Assert.Contains("the assistant's chat beside it", talker, StringComparison.Ordinal);
        var thinker = new ThinkerSession(config).SystemPrompt;
        Assert.Contains("column number", thinker, StringComparison.Ordinal);
        Assert.Contains("Big sheets", thinker, StringComparison.Ordinal);
    }

    [Fact]
    public void OnYourOwnHasNoAssistantInTheVoicesPrompt()
    {
        var d = Dossier;
        d.CodebaseRound!.Format = CodebaseFormat.OnYourOwn;
        var talker = new TalkerPrompt(new InterviewConfig(d, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard)).SystemPrompt;
        Assert.DoesNotContain("the assistant's chat beside it", talker, StringComparison.Ordinal);
        Assert.Contains("no assistant", talker, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABugsWordsStayHeldBackUntilARunPassesItsTests()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: Dossier);
        await h.StartThroughIntro();
        var line = "So what does the column number come to there?";
        var before = await h.Read(e => e.FilterContext([]));
        Assert.True(await h.Read(e => e.OutputFilter.Leaks(line, before)));
        // A run that fails one of the bug's tests finds nothing.
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        Assert.True(await h.Read(e => e.OutputFilter.Leaks(line, e.FilterContext([]))));
        await h.Engine.CodebaseRan(Fixtures.AllPassRun, Dossier, ["fix"]);
        Assert.Equal(["D1"], await h.Read(e => e.CodebaseFound.ToList()));
        Assert.False(await h.Read(e => e.OutputFilter.Leaks(line, e.FilterContext([]))));
        // The dossier's own words stay held, through wrap-up too.
        var wrap = (await h.Read(e => e.FilterContext([]))) with { Phase = Phase.WrapUp };
        Assert.True(await h.Read(e => e.OutputFilter.Leaks("Did you try the ordering trick?", wrap)));
    }

    /// The cost fixes of 20 Nov: history keeps each live state short, and the thinker runs on the Codebase floor.
    [Fact]
    public async Task HistoryKeepsShortLiveStatesAndTheThinkerHasItsFloor()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: Dossier);
        await h.StartThroughIntro();
        var kept = await h.Read(e => e.Conversation.Messages.Where(m => m.Role == ChatMessage.RoleType.System).Select(m => m.Text).ToList());
        Assert.NotEmpty(kept);
        Assert.True(kept.All(k => k.StartsWith("Live state of that turn, kept short", StringComparison.Ordinal)
            && !k.Contains("Probes for this phase", StringComparison.Ordinal)));
        Assert.Equal(90, await h.Read(e => e.Settings.ThinkerSchedule.MinRunInterval));
    }

    /// Only a Codebase interview keeps short states and has the floor: help, Build, an ordinary and a system design interview don't.
    [Fact]
    public async Task EveryOtherSessionKeepsWholeStatesAndNoFloor()
    {
        foreach (var dossier in new[] { Fixtures.Dossier, Fixtures.BuildDossier(), Fixtures.DesignDossier })
        {
            var h = new Harness(mode: IOMode.Text, dossier: dossier);
            await h.StartThroughIntro();
            var kept = await h.Read(e => e.Conversation.Messages.Where(m => m.Role == ChatMessage.RoleType.System).Select(m => m.Text).ToList());
            Assert.True(kept.Count > 0 && kept.All(k => k.StartsWith("Live state for this turn only", StringComparison.Ordinal)), $"{dossier.Format}");
            Assert.Equal(0, await h.Read(e => e.Settings.ThinkerSchedule.MinRunInterval));
        }
        var helped = CodebaseHelpTests.HarnessFor();
        await helped.Engine.Start();
        await Fakes.Eventually("a committed line", () => helped.Read(e => e.Conversation.Messages.Any(m => m.Role == ChatMessage.RoleType.System)));
        var helpKept = await helped.Read(e => e.Conversation.Messages.Where(m => m.Role == ChatMessage.RoleType.System).Select(m => m.Text).ToList());
        Assert.True(helpKept.All(k => k.StartsWith("Live state for this turn only", StringComparison.Ordinal)));
        Assert.Equal(0, await helped.Read(e => e.Settings.ThinkerSchedule.MinRunInterval));
    }

    /// The short form keeps the open phases' titles and never a bug's words, a later phase, a probe or a brief.
    [Fact]
    public async Task TheShortFormHoldsNoBugWordsAndNoLaterPhase()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: Dossier);
        await h.StartThroughIntro();
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 1, at: 1_000, action: new CodebaseAction.Open("sheet.py")));
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        var shortForm = await h.Read(e => e.TurnState([]).RenderForHistory());
        Assert.Contains("Open on their screen: Fix the reported bugs (fix)", shortForm, StringComparison.Ordinal);
        foreach (var held in new[]
        {
            "column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
            "Which test proves the fix?", "Four tests fail", "Pastes whole files", "D1",
        })
        {
            Assert.False(shortForm.Contains(held, StringComparison.Ordinal), held);
        }
    }

    /// A big paste while the floor holds the thinker back still sets the walkthrough at once, before any thinker run.
    [Fact]
    public async Task ABigPasteDuringTheFloorAsksForTheWalkthroughBeforeTheThinkerRuns()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, thinkerEnabled: true, dossier: Dossier);
        await h.StartThroughIntro();
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        await Fakes.Eventually("the run's thinker call", () => h.Thinker.RequestCount >= 1);
        await h.Advance(5);
        var before = h.Thinker.RequestCount;
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 2, at: 6_000, action: new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 4)), prompt: "Fix it all");
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 3, at: 7_000, action: new CodebaseAction.Reply(2, 40, 30)));
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 4, at: 8_000, action: new CodebaseAction.Paste("sheet.py", 30, 3)));
        Assert.True(await h.Read(e => e.PendingDirectives.Contains(new Directive.WalkThroughPaste(30, "sheet.py"))));
        Assert.Equal(before, h.Thinker.RequestCount);
        await h.Advance(10, step: 1);
        Assert.True(h.Thinker.RequestCount == before, "the floor holds the thinker");
    }

    /// Wrap-up comes on the clock while the floor holds a thinker request back.
    [Fact]
    public async Task WrapUpFiresWhileTheFloorWaits()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, thinkerEnabled: true, dossier: Dossier);
        await h.StartThroughIntro();
        var wrapAt = await h.Read(e => e.TotalSeconds - e.Budget(Phase.WrapUp));
        var now = await h.Read(e => e.Elapsed);
        await h.Advance(wrapAt - 20 - now, step: 10);
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        await h.Advance(2, step: 1);
        var before = h.Thinker.RequestCount;
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 9, at: 3_000_000, action: new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 4)), prompt: "Speed it up");
        await h.Advance(30, step: 1);
        Assert.Equal(Phase.WrapUp, await h.Phase());
        Assert.True(h.Thinker.RequestCount == before, "the floor still holds the prompt's run");
    }

    /// The app's own move to the work was worded by the voice as "Time's moving, so let's get into the code": an order.
    [Fact]
    public void TheTimeWarningBeforeAnyWorkInvitesAndNeverOrders()
    {
        var text = new Directive.TimeWarning("20 minutes").TextFor(SessionFormat.Codebase);
        Assert.True(text.Contains("invitation", StringComparison.Ordinal) && text.Contains("not as an order", StringComparison.Ordinal));
        Assert.Contains("Say nothing of what to open, run or build", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Mention the time in one short sentence.", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABigPasteOfTheAssistantsCodeAsksForAWalkthroughAndOpensNoLaterPhaseInTheLiveState()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: Dossier);
        await h.StartThroughIntro();
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 1, at: 1_000, action: new CodebaseAction.Open("sheet.py")));
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 2, at: 2_000, action: new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 9)), prompt: "Fix the tokenizer please");
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 3, at: 3_000, action: new CodebaseAction.Reply(2, 40, 30)));
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 4, at: 4_000, action: new CodebaseAction.Paste("sheet.py", 30, 3)));
        Assert.True(await h.Read(e => e.PendingDirectives.Contains(new Directive.WalkThroughPaste(30, "sheet.py"))));
        Assert.Equal(Phase.Coding, await h.Read(e => e.Phase));
        var live = string.Join("\n", await h.Read(e => e.CodebaseLines(forThinker: false)));
        Assert.Contains("Which test proves the fix?", live, StringComparison.Ordinal);
        Assert.DoesNotContain("Work out only what changed", live, StringComparison.Ordinal);
        Assert.DoesNotContain("How many times", live, StringComparison.Ordinal);
        Assert.DoesNotContain("The far one", live, StringComparison.Ordinal);
        Assert.Contains("not run yet", live, StringComparison.Ordinal);
        // The next phase opens with its line and its brief.
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 5, at: 5_000, action: new CodebaseAction.PhaseOpened("build")));
        var after = string.Join("\n", await h.Read(e => e.CodebaseLines(forThinker: false)));
        Assert.Contains("How many times", after, StringComparison.Ordinal);
        Assert.True(await h.Read(e => e.PendingDirectives.Any(d => d is Directive.StageOpened)));
    }

    [Fact]
    public async Task TheVoiceSeesOnlyTheExamplesOfARun()
    {
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: Dossier);
        await h.StartThroughIntro();
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        var shown = await h.Read(e => e.CodebaseShownRun(e.LatestRun));
        Assert.Equal(["ex1"], shown?.Cases.Select(c => c.TestID).ToList());
    }

    // MARK: - Measures and the report

    internal static CodebaseAttempt Attempt(
        List<CodebaseAction> log, string final, Dictionary<int, string>? pasted = null, List<CodebaseRunMark>? runs = null)
    {
        var lines = log.Select((action, i) => new CodebaseWorkLogLine(id: i + 1, at: (i + 1) * 1_000, action: action)).ToList();
        return new CodebaseAttempt(
            question: "q", format: CodebaseFormat.InheritedProject, language: CodeLanguage.Python,
            project: new BuildProject(CodeLanguage.Python, new() { ["sheet.py"] = final }, "sheet.py"), phasesOpened: ["fix"],
            phasesPassed: [], answers: [], chat: [], log: lines, pasted: pasted ?? [], runs: runs ?? [], lastRun: null, submission: null, seconds: 60);
    }

    private static CodebaseQuestion Question(List<CodebaseFormat> formats) => new(
        id: "q", title: "Q", summary: "", difficulty: Difficulty.Medium, track: "projects", topic: "engines", statement: "Brief.",
        formats: formats, phases: Phases,
        start: new() { [CodeLanguage.Python] = new BuildProject(CodeLanguage.Python, new() { ["sheet.py"] = "" }, "sheet.py") },
        explain: [], methodPhases: [], dossier: Fixtures.Dossier, testsMissing: false);

    private static CodebaseHeldBack HeldBack => new(bugs: [Bug], explain: [], reference: new CodebaseHeldBack.ReferenceType([], []));

    [Fact]
    public void CodeCountsReadingPastesRunsAndBugsFixedWithOrWithoutAsking()
    {
        var block = string.Join("\n", Enumerable.Range(1, 16).Select(i => $"value_{i} = compute({i})"));
        var a = Attempt(
            [
                new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 12),        // 1: before any file was opened
                new CodebaseAction.Reply(1, 20, 16),                               // 2
                new CodebaseAction.Paste("sheet.py", 16, 2),                       // 3: big, never run before the next prompt
                new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 4),         // 4
                new CodebaseAction.Run("fix", 1, 2),                               // 5
                new CodebaseAction.Open("sheet.py"),                               // 6
                new CodebaseAction.Edit("sheet.py", 1, 1),                         // 7
                new CodebaseAction.Run("fix", 2, 2),                               // 8: fixes D1, no prompt since the run before
            ], final: block, pasted: new() { [3] = block }, runs:
            [
                new CodebaseRunMark(line: 5, phases: ["fix"], passed: ["ex1"], failed: ["zero-k"]),
                new CodebaseRunMark(line: 8, phases: ["fix"], passed: ["ex1", "zero-k"], failed: []),
            ]);
        var m = new CodebaseMeasures(a, Phases, [Bug], Notes.Watch, wrongTests: [], testPhase: new() { ["ex1"] = "fix", ["zero-k"] = "fix" });
        Assert.Equal(0, m.FilesOpenedFirst);
        Assert.Equal([1], m.Signals["no-reading"]);
        Assert.Equal([3], m.Signals["big-paste"]);
        Assert.Equal([3], m.Signals["paste-not-run"]);
        Assert.Equal([3], m.Signals["pasted-unchanged"]);
        Assert.Equal(16, m.Pastes.FirstOrDefault()?.Kept);
        Assert.Equal(8, m.Bugs.FirstOrDefault()?.FixedAt);
        Assert.Equal(false, m.Bugs.FirstOrDefault()?.WithAssistant);
        Assert.Equal([3], m.Traps.FirstOrDefault()?.Signals);
    }

    [Fact]
    public void TheCodebaseReportHasRoomForThinkingWhateverTheEffort()
    {
        Assert.Equal(32_000, new CodebaseReportWriter("m", effort: Effort.Medium).MaxTokens);
        Assert.True(new CodebaseReportWriter("m", effort: Effort.Xhigh).MaxTokens == 64_000, "the API guide's minimum at xhigh and max");
        Assert.Equal(64_000, new CodebaseReportWriter("m", effort: Effort.Max).MaxTokens);
        Assert.Equal(9_000, new CodebaseReportWriter("m", maxTokens: 9_000, effort: Effort.Max).MaxTokens);
    }

    [Fact]
    public void TheReviewReadsEachFailureAsItsCauseNotAsSpeed()
    {
        var a = Attempt([new CodebaseAction.Open("sheet.py"), new CodebaseAction.Run("fix", 1, 4)], final: "x = 1\n");
        a.Log[1].Failed = new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Wrong] = 2, [CodebaseTestFailure.Slow] = 1 });
        var input = new CodebaseReportInput(CodebaseReportKind.Review, Question([CodebaseFormat.InheritedProject]), CodebaseFormat.InheritedProject, HeldBack, a);
        var text = CodebaseReportWriter.Render(input);
        Assert.Contains("run (newest phase fix): 1/4 passed; failed: 2 wrong answers, 1 too slow", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheReportKeepsOnlyCitedLinesThatExistAndTheSessionsOwnDimensions()
    {
        var a = Attempt([new CodebaseAction.Open("sheet.py"), new CodebaseAction.Run("fix", 1, 2)], final: "x = 1\n");
        var question = Question([CodebaseFormat.InheritedProject, CodebaseFormat.OnYourOwn]);
        var held = new CodebaseHeldBack(bugs: [Bug], explain: [], reference: new CodebaseHeldBack.ReferenceType([], []), chapter: null, dossier: null, wrong: null);
        var mine = a with { Format = CodebaseFormat.OnYourOwn };
        var input = new CodebaseReportInput(CodebaseReportKind.Interview, question, CodebaseFormat.OnYourOwn, held, mine);
        Assert.Equal([CodebaseDimension.ReadingTheCode, CodebaseDimension.ProblemSolving, CodebaseDimension.OwningTheCode, CodebaseDimension.Communication],
            input.Dimensions);
        var reply = new CodebaseReportReply("H",
        [
            new CodebaseReportReply.DimensionType("readingTheCode", 7, "S",
                [new CodebaseReportReply.Moment(1, "opened"), new CodebaseReportReply.Moment(99, "made up")]),
            new CodebaseReportReply.DimensionType("directingTheAssistant", 3, "S", []),
        ], explain: null, nextTime: ["Run after each paste."]);
        var report = CodebaseReportWriter.Report(reply, input);
        // The one judged first; the ones it left out are there, not scored. An Interview's scores are out of 5.
        Assert.Equal([CodebaseDimension.ReadingTheCode, CodebaseDimension.ProblemSolving, CodebaseDimension.OwningTheCode, CodebaseDimension.Communication],
            report.Dimensions.Select(d => d.Dimension).ToList());
        Assert.Equal(5, report.Dimensions.FirstOrDefault()?.Score);
        Assert.Equal(5, report.MaxScore);
        Assert.True(report.Dimensions.Skip(1).All(d => d.Score is null));
        Assert.Equal([1], report.Dimensions.FirstOrDefault()?.Moments.Select(m => m.Line).ToList());
        Assert.Equal(1, report.DroppedMoments);
        Assert.Equal(["fix", "build", "scale"], report.Outcome.Select(o => o.Id).ToList());
        Assert.Equal(false, report.Outcome.FirstOrDefault()?.Passed);
        Assert.Equal([CodebaseStrip.Mark.KindType.Run], report.Strip.Marks.Select(m => m.Kind).ToList());
        // Its prompt holds the dimensions and the request holds the key as data.
        var request = new CodebaseReportWriter("m").Request(input);
        Assert.True(request.System.FirstOrDefault()?.Text.Contains("Owning the code", StringComparison.Ordinal) == true);
        Assert.True(request.System.FirstOrDefault()?.Text.Contains("Directing the assistant (", StringComparison.Ordinal) == false);
    }

    [Fact]
    public void ADimensionWhoseEveryMomentWasDroppedIsNotScoredAndAHugeScoreIsClamped()
    {
        var a = Attempt([new CodebaseAction.Open("sheet.py")], final: "");
        a.Runs = null;
        var input = new CodebaseReportInput(CodebaseReportKind.Review, Question([CodebaseFormat.InheritedProject]), CodebaseFormat.InheritedProject, HeldBack, a);
        var reply = new CodebaseReportReply("You passed all three phases. Nicely read.",
        [
            new CodebaseReportReply.DimensionType("readingTheCode", 1e300, "S", [new CodebaseReportReply.Moment(1, "c")]),
            new CodebaseReportReply.DimensionType("problemSolving", 3, "S", [new CodebaseReportReply.Moment(42, "made up")]),
        ], explain: null, nextTime: null);
        var report = CodebaseReportWriter.Report(reply, input);
        // A review stays on 4, with no verdict.
        Assert.Equal(4, report.Dimensions.FirstOrDefault()?.Score);
        Assert.True(report.MaxScore == 4 && report.ScoreScale is null && report.Overall is null);
        Assert.Null(report.Dimensions[1].Score);
        Assert.StartsWith("The tests passed 0 of 3 phases.", report.Headline, StringComparison.Ordinal);
        // An attempt saved before runs were kept says nothing about its bugs.
        Assert.Empty(report.Measures.Bugs);
    }

    [Fact]
    public async Task AProbeTiedToABugWaitsForItAndATrapForItsSignal()
    {
        var d = Dossier;
        d.CodebaseRound!.Dossier.Probes["fix"] =
            [new CodebaseDossier.Probe("Where do AZ and AAA land?", "x", after: "D1"), new CodebaseDossier.Probe("Plain probe?", "y")];
        var h = new Harness(mode: IOMode.Text, durationMinutes: 60, dossier: d);
        await h.StartThroughIntro();
        var live = string.Join("\n", await h.Read(e => e.CodebaseLines(forThinker: false)));
        Assert.DoesNotContain("AZ", live, StringComparison.Ordinal);
        Assert.Contains("Plain probe?", live, StringComparison.Ordinal);
        Assert.DoesNotContain("Pastes whole files", live, StringComparison.Ordinal);
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 1, at: 1_000, action: new CodebaseAction.Paste("sheet.py", 30, 9)));
        await h.Engine.CodebaseRan(Fixtures.AllPassRun, d, ["fix"]);
        live = string.Join("\n", await h.Read(e => e.CodebaseLines(forThinker: false)));
        Assert.Contains("AZ", live, StringComparison.Ordinal);
        Assert.Contains("Pastes whole files", live, StringComparison.Ordinal);
    }

    [Fact]
    public void OnlyACodebaseInterviewHoldsItsHands()
    {
        var codebase = Dossier;
        Assert.True(InterviewEngine.HoldsHands(new InterviewConfig(codebase, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard)));
        Assert.False(InterviewEngine.HoldsHands(new InterviewConfig(Fixtures.Dossier, durationMinutes: 45, mode: IOMode.Text, strictness: Strictness.Standard)),
            "another interview's interviewer may say run it");
        var learn = new InterviewConfig(codebase, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard);
        learn.Purpose = SessionPurpose.Learn;
        Assert.False(InterviewEngine.HoldsHands(learn));
        learn.Purpose = SessionPurpose.Help;
        Assert.False(InterviewEngine.HoldsHands(learn), "Codebase help is not a Codebase interview");
    }

    private static CodebaseReportInput ReportInput(CodebaseReportKind kind)
    {
        var a = Attempt([new CodebaseAction.Open("sheet.py"), new CodebaseAction.Run("fix", 1, 2)], final: "x = 1\n");
        return new CodebaseReportInput(kind, Question([CodebaseFormat.InheritedProject]), CodebaseFormat.InheritedProject, HeldBack, a);
    }

    private static CodebaseReportReply Scored(double[] scores, string? overall)
    {
        string[] names = ["readingTheCode", "problemSolving", "directingTheAssistant", "checkingItsWork", "owningTheCode", "communication"];
        return new CodebaseReportReply("H",
            names.Zip(scores).Select(p => new CodebaseReportReply.DimensionType(p.First, p.Second, "S", [new CodebaseReportReply.Moment(1, "c")])).ToList(),
            explain: null, nextTime: null, overall: overall);
    }

    private static IEnumerable<string> Strings(JSONValue v) => v switch
    {
        JSONValue.String s => [s.Value],
        JSONValue.Array a => a.Value.SelectMany(Strings),
        JSONValue.Object o => o.Value.Values.SelectMany(Strings),
        _ => [],
    };

    [Fact]
    public void AnInterviewScoresOnFiveAndKeepsTheVerdictItWasGiven()
    {
        var report = CodebaseReportWriter.Report(Scored([9, 0, 5, 2, 4, 3], "leanHire"), ReportInput(CodebaseReportKind.Interview));
        Assert.True(report.ScoreScale == 5 && report.MaxScore == 5);
        Assert.Equal([5, 1, 5, 2, 4, 3], report.Dimensions.Where(d => d.Score is not null).Select(d => d.Score!.Value).ToList());
        Assert.Equal(Report.HireSignal.LeanHire, report.Overall);
    }

    [Fact]
    public void AnInterviewWithNoVerdictOrABadOneGetsTheMedianOfItsScores()
    {
        var input = ReportInput(CodebaseReportKind.Interview);
        // Scores 2, 3, 3, 4, 4, 5: signals leanNoHire, leanHire, leanHire, hire, hire, strongHire; the lower middle is leanHire.
        Assert.Equal(Report.HireSignal.LeanHire, CodebaseReportWriter.Report(Scored([2, 3, 3, 4, 4, 5], null), input).Overall);
        Assert.Equal(Report.HireSignal.Hire, CodebaseReportWriter.Report(Scored([4, 4, 5, 5, 4, 4], "maybe"), input).Overall);
        Assert.Null(CodebaseReportWriter.Report(Scored([], null), input).Overall);
    }

    [Fact]
    public void TheInterviewsSchemaAsksForAVerdictAndTheReviewsDoesNot()
    {
        List<string> Keys(CodebaseReportKind kind) =>
            CodebaseReportWriter.Schema(ReportInput(kind)) is JSONValue.Object o && o.Value.TryGetValue("required", out var r) ? Strings(r).ToList() : [];
        Assert.Contains("overall", Keys(CodebaseReportKind.Interview));
        Assert.DoesNotContain("overall", Keys(CodebaseReportKind.Review));
        Assert.Contains(Strings(CodebaseReportWriter.Schema(ReportInput(CodebaseReportKind.Interview))), t => t.Contains("1 to 5", StringComparison.Ordinal));
        Assert.Contains(Strings(CodebaseReportWriter.Schema(ReportInput(CodebaseReportKind.Review))), t => t.Contains("1 to 4", StringComparison.Ordinal));
        var review = CodebaseReportWriter.Report(Scored([5, 5, 5, 5], "strongHire"), ReportInput(CodebaseReportKind.Review));
        Assert.True(review.Dimensions.Where(d => d.Score is not null).All(d => d.Score == 4) && review.Overall is null && review.MaxScore == 4);
    }
}
