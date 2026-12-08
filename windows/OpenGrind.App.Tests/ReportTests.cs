// Ported in part: the report's phase timings, its transcript jump, its Markdown and the demo's interview and report. The radar, trend, lane and
// chart suites of the same Mac file are in `ReportPicturesTests`. Missing: Mac's ReportChoiceTests, which run a room (`InterviewModel`).
using OpenGrind.App;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class ReportTests
{
    [Fact]
    public void ADesignsReferenceIsFramedToTheFiguresShapeNeverTallerThanTheCap()
    {
        Assert.True(Math.Abs((DesignBoardPair.Aspect("<svg viewBox=\"0 0 580 280\"></svg>") ?? 0) - 280.0 / 580.0) < 0.0001);
        Assert.Equal(0.5, DesignBoardPair.Aspect("<svg viewBox='0,0,400,200'/>"));
        Assert.Null(DesignBoardPair.Aspect("<svg width=\"10\"/>"));
        Assert.Equal(224, DesignBoardPair.ReferenceHeight(424, 0.5));
        Assert.Equal(DesignBoardPair.MaxHeight, DesignBoardPair.ReferenceHeight(1200, 0.5));
        Assert.Equal(DesignBoardPair.MaxHeight, DesignBoardPair.ReferenceHeight(600, null));
    }

    [Fact]
    public void ASampleDesignReportHasItsBoardTheLastReportOnTheQuestionAndEachSkillsChangeAndLine()
    {
        var root = Path.Combine(Path.GetTempPath(), "og-report-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new SessionStore(root);
            var ids = ReportLookTour.SaveSamples(store);
            var history = store.History();
            var entry = history.First(e => e.Id == ids.Design);
            var document = new ReportDocument(store.Load(ids.Design));
            var report = document.Report!;
            Assert.NotNull(document.BoardImage);
            var earlier = EarlierScores.Interview(ids.Design, entry.Date, entry.Problem.Id, history, store);
            Assert.NotNull(earlier);
            // The scale lights one step and dashes another.
            Assert.True(earlier.Overall == Report.HireSignal.LeanNoHire && report.Overall == Report.HireSignal.Hire);
            var points = history.Where(e => e.Problem.Id == entry.Problem.Id && e.Id != ids.Design)
                .Select(e => (e.Date, Report: store.Load(e.Id).Report)).Where(p => p.Report is not null)
                .Select(p => new SkillTrendPoint(p.Date, p.Report!.Dimensions.GroupBy(d => d.Dimension).ToDictionary(g => g.Key, g => g.First().Score)))
                .OrderBy(p => p.Date).ToList();
            var rows = SkillScoreRow.Rows(report, document.Format, document.DesignRound, document.StartedAt, earlier, points);
            Assert.True(rows.Count == 6 && rows.All(r => r.Change is not null && r.Trend.Count == 4));
            Assert.True(rows.Any(r => r.Change > 0) && rows.Any(r => r.Change == 0));
            Assert.Null(ReportLookTour.SampleReferenceFigure(SessionFormat.Coding));
            Assert.StartsWith("<svg class=\"sd\"", ReportLookTour.SampleReferenceFigure(SessionFormat.Build));
        }
        finally
        {
            try { Directory.Delete(root, true); } catch { }
        }
    }

    [Fact]
    public void PhaseTimingsCompareTheRunWithTheTimePlan()
    {
        var plan = TimePlan.Standard45;
        var marks = new List<PhaseMark>
        {
            new(Phase.Intro, 0), new(Phase.Clarify, 90), new(Phase.Coding, 400), new(Phase.Testing, 1900), new(Phase.Ended, 2000),
        };
        var rows = PhaseTiming.Rows(marks, plan, elapsed: 2000);
        Assert.Equal(new[] { Phase.Intro, Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing, Phase.FollowUps, Phase.WrapUp }, rows.Select(r => r.Phase));
        Assert.True(rows[0].Planned == 120 && rows[0].Actual == 90);
        Assert.Equal(310, rows[1].Actual);
        Assert.True(rows[2].Actual is null && rows[2].Start is null, "skipped straight to coding");
        Assert.True(rows[3].Actual == 1500 && rows[3].Overrun == 1500 - 18 * 60);
        Assert.Equal(100, rows[4].Actual);
        Assert.True(rows[5].Actual is null && rows[6].Actual is null);
    }

    [Fact]
    public void TheLastPhaseRunsToTheEndOfTheInterview()
    {
        var rows = PhaseTiming.Rows([new PhaseMark(Phase.Intro, 0), new PhaseMark(Phase.Clarify, 60)], TimePlan.Standard45, elapsed: 200);
        Assert.Equal(140, rows[1].Actual);
    }

    [Fact]
    public void EvidenceJumpsToTheLineSpokenAtThatMinute()
    {
        var lines = new List<TranscriptEntry>
        {
            new(Speaker.Interviewer, "Hi", start: 0),
            new(Speaker.Candidate, "Can it be empty?", start: 50),
            new(Speaker.Interviewer, "No.", start: 70),
        };
        Assert.Equal(lines[1].Id, ReportDocument.EntryID(0.9, lines));
        Assert.Equal(lines[2].Id, ReportDocument.EntryID(1.2, lines));
        Assert.Equal(lines[0].Id, ReportDocument.EntryID(0, lines));
        Assert.Null(ReportDocument.EntryID(1, []));
    }

    /// The `--demo` interview through a real `InterviewSession`, start to report, and the report screen's document and Markdown built from what was
    /// saved.
    [Fact]
    public async Task TheDemoInterviewRunsToAReportAndExports()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"opengrind-app-tests-{Guid.NewGuid()}");
        Directory.CreateDirectory(temp);
        try
        {
            var dossier = DemoDossier();
            var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text);
            var store = new SessionStore(temp);
            var session = new InterviewSession(
                setup, new OpenGrindSettings(),
                new SessionServices(new SessionServices.ModelsSource.Provided(DemoInterview.Models(dossier, CodeLanguage.Python)), store: store,
                    baseEngineSettings: DemoInterview.EngineSettings));

            await session.Prepare();
            Assert.True(session.State.Status is SessionStatus.Ready, $"not ready: {session.State.Status}");
            await session.Start();
            int InterviewerLines() =>
                session.LatestSnapshot?.Transcript.Count(e => e.Speaker == Speaker.Interviewer && e.End is not null) ?? 0;
            await Eventually(() => InterviewerLines() >= 1);
            // One typed turn per scripted line until the interviewer says [END].
            for (var turn = 1; turn < DemoInterview.TalkerLines.Count; turn++)
            {
                if (session.State.Status is not SessionStatus.Running) break;
                await session.Send($"Candidate turn {turn}.");
                var wanted = turn;
                await Eventually(() => session.State.Status is SessionStatus.Running ? InterviewerLines() >= wanted + 1 : true);
            }
            await Eventually(() => session.State.Status is SessionStatus.Finished);
            var result = ((SessionStatus.Finished)session.State.Status).Result;
            Assert.True(result.Outcome.EndReason == EndReason.Completed, "the scripted interviewer closed it");
            Assert.Equal(Report.HireSignal.LeanHire, result.Report?.Overall);
            Assert.True(result.Report?.Headline.Contains("Demo") == true, "the demo report says what it is");

            var saved = store.Load(result.Directory!.Id);
            var document = new ReportDocument(saved);
            Assert.Equal("Pair With Gap", document.Title);
            Assert.Equivalent(result.Report, document.Report, strict: true);
            Assert.Contains(document.Transcript, e => e.Text == "Candidate turn 1.");
            Assert.True(document.PhaseTimings.Any(t => t.Phase == Phase.FollowUps && t.Actual is not null), "the script reached follow-ups");
            Assert.True(document.CanWriteReport);

            var markdown = ReportMarkdown.Render(document);
            Assert.StartsWith("# Pair With Gap\n", markdown);
            foreach (var heading in new[]
            {
                "## Overall: Lean hire", "## By dimension", "### Problem solving: ", "/5, Lean hire", "## Strengths",
                "## Where to focus", "## Time plan", "## Optimal solution: Seen set", "## Transcript",
            })
            {
                Assert.True(markdown.Contains(heading), heading);
            }
            Assert.DoesNotContain("Cost and latency", markdown); // the debug drawer has those, not the report
            // Sam speaks first; the demo runs in real time, so under load the line can start a few seconds in.
            Assert.Matches(@"\*\*0:0\d Sam:\*\* Hi, I'm Sam", markdown);
            Assert.Contains("You:** Candidate turn 1.", markdown);
            Assert.Contains("```python\ndef has_pair_with_gap", markdown);
            Assert.EndsWith(" Pair With Gap.md", ReportMarkdown.SuggestedFileName(document));
        }
        finally
        {
            try { Directory.Delete(temp, recursive: true); } catch { }
        }
    }

    /// Polls `condition` until it holds, failing as hung after the limit (a healthy run never comes near it).
    private static async Task Eventually(Func<bool> condition)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromMinutes(4))
        {
            if (condition()) return;
            await Task.Delay(1);
        }
        throw new TimeoutException("Timed out waiting for the condition");
    }

    [Fact]
    public void TheDemoReportComesFromTheDossier()
    {
        var dossier = DemoDossier();
        var report = DemoInterview.Report(dossier, CodeLanguage.Java);
        Assert.Equal(new[] { RubricDimension.ProblemSolving }, report.Dimensions.Select(d => d.Dimension));
        Assert.Equal("Seen set", report.OptimalSolution.Name);
        Assert.True(report.OptimalSolution.Code.Length == 0, "the reference is Python only; nothing is invented for Java");
        Assert.StartsWith("[END]", DemoInterview.TalkerLines.Last());
    }

    /// Swift's `AppFixtures.dossier()`: a small dossier in our own words, with the solution the demo's report names.
    private static ProblemDossier DemoDossier() => Dossier() with
    {
        Topics = ["arrays", "hashing"],
        Statement = "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
        SolutionLadder =
        [
            new SolutionStep("set", "Seen set", "Remember values; look up x - k and x + k.", "O(n)", "O(n)", optimal: true,
                keyInsight: "Look up the partner instead of scanning for it.",
                referencePython: "def has_pair_with_gap(nums, k):\n    return True\n"),
        ],
        Hints = [new Hint(1, "What do you know about the values you've passed?", "stuck")],
        FollowUps = [new FollowUp("What if it doesn't fit in memory?", "Sort externally.")],
        Rubric = [new RubricItem(RubricDimension.ProblemSolving, "Finds the set idea", "Needs hints")],
        NeverReveal = ["hash set"],
        Vocabulary = ["nums"],
    };

    private static ProblemDossier Dossier() => new(
        id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Easy, topics: [], statement: "S", examples: [], constraints: [],
        signature: new Signature.Function(new FunctionSignature("has_pair_with_gap", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [], solutionLadder: [],
        wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "test fixture");

    /// Quotes are looked up in the session; a score left with none says so.
    [Fact]
    public void ADimensionWithNoQuoteSaysSoInMarkdown()
    {
        var dossier = Dossier();
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text);
        var input = new ReportInput(
            new InterviewConfig(dossier), [new TranscriptEntry(Speaker.Candidate, "Can k be zero?", start: 30)], [], [], [], null, [], 0,
            EndReason.UserEnded, 600);
        var written = new Report(
            Report.HireSignal.LeanHire, "h",
            [
                new Report.DimensionAssessment(RubricDimension.Communication, Report.HireSignal.Hire, "Asked first.",
                    [new Report.EvidenceQuote(0.5, "Can k be zero?", "c", "T1")]),
                new Report.DimensionAssessment(RubricDimension.Testing, Report.HireSignal.LeanHire, "Tested little.",
                    [new Report.EvidenceQuote(9, "I tested it all", "c", "T9")]),
            ],
            [], [], [], new Report.OptimalSolutionType("n", "i", "t", "s", "e", "c", "x"));

        string Markdown(Report report)
        {
            var outcome = new SessionOutcome(DateTimeOffset.Now, EndReason.UserEnded, input.Elapsed, Phase.Intro, null, null, null, CostSummary.Empty, LatencySummary.Empty);
            var result = new SessionResult(new SessionProblem(dossier), null, outcome, report, input.Transcript, null, null);
            return ReportMarkdown.Render(new ReportDocument(result, setup, []));
        }

        var checkedReport = Markdown(written.Citing(input));
        Assert.Contains($"Tested little.\n\n_{Report.NoQuoteLine}_", checkedReport);
        Assert.DoesNotContain("I tested it all", checkedReport);
        Assert.Equal(2, checkedReport.Split(Report.NoQuoteLine).Length);
        Assert.DoesNotContain(Report.NoQuoteLine, Markdown(written));
    }

    /// The model's complexity sentences keep one stop each, not their own and the join's.
    [Fact]
    public void TheComplexityKeepsOneStop()
    {
        Assert.Equal("Time O(n), one pass with O(1) per element, space O(n) for every value except the last.",
            ReportMarkdown.Complexity("O(n), one pass with O(1) per element.", "O(n) for every value except the last."));
        Assert.Equal("Time O(n), space O(1).", ReportMarkdown.Complexity("O(n)", "O(1)"));
    }

    [Fact]
    public void ALearnLessonsStepsFollowItsPhasesAndKeepTheLastBoardOfEachStage()
    {
        var steps = LearnStep.Stages(StagedDocument());
        Assert.Equal(new[] { "Problem", "Idea", "Code" }, steps.Select(s => s.Title));
        Assert.Equal(new[] { Phase.Intro, Phase.Clarify }, steps[0].Phases);
        Assert.Equal(0, steps[0].Start);
        Assert.Equal(190, steps[0].End);
        Assert.Equal(1, LearnStep.StageIndex(200, steps));
        Assert.Equal(2, LearnStep.StageIndex(10_000, steps));
        Assert.Null(LearnStep.StageIndex(-5, steps));
        Assert.Equal("mistake-3", LearnStep.PinID(3));
    }

    [Fact]
    public void AStepThatDrewNothingShowsTheBoardAsTheStepBeforeLeftIt()
    {
        var document = StagedDocument();
        document.StageBoards = new Dictionary<Phase, byte[]> { [Phase.Clarify] = [1, 2, 3], [Phase.Coding] = [] };
        var steps = LearnStep.Steps(document, [new SessionTimeline.Pin(LearnStep.PinID(0), 1, 250, "A wrong turn")]);
        Assert.Equal(3, steps.Count);
        Assert.Equal(new byte[] { 1, 2, 3 }, Assert.IsType<LearnStep.BoardType.Picture>(steps[0].Board).Png);
        Assert.False(((LearnStep.BoardType.Picture)steps[0].Board).Unchanged);
        Assert.True(((LearnStep.BoardType.Picture)steps[1].Board).Unchanged, "nothing drawn in Idea");
        Assert.IsType<LearnStep.BoardType.Cleared>(steps[2].Board);
        Assert.Equal(new[] { LearnStep.PinID(0) }, steps[1].Pins.Select(p => p.Id));
        // No pictures kept at all: no row.
        document.StageBoards = [];
        Assert.Empty(LearnStep.Steps(document, []));
    }

    /// A walkthrough's strip is its lesson steps from the log, each with the board it ended with, kept by step number beside the
    /// phases' pictures; a step gone back to shows again where it came. (Mac's test reads the report-look tour's saved lesson; this one
    /// builds the document, since the tour's samples come later on Windows.)
    [Fact]
    public void AWalkthroughsStepsComeFromItsLessonStepEvents()
    {
        var document = StagedDocument();
        byte[] png = [1, 2, 3];
        document.StageBoards = new Dictionary<Phase, byte[]> { [Phase.Clarify] = png };
        document.StepBoards = new Dictionary<int, byte[]> { [1] = png, [2] = [] };
        document.LessonSteps =
        [
            new(1, "What must it keep?", 60), new(2, "What breaks at peak?", 300), new(2, "What breaks at peak?", 310),
            new(1, "What must it keep?", 700), new(3, "Recap", 900),
        ];
        Assert.Equal("step-3-900", new LearnStep("Recap", 900, 900, [], number: 3).Id);
        var steps = LearnStep.Steps(document, []);
        Assert.Equal(new int?[] { 1, 2, 1, 3 }, steps.Select(s => s.Number));   // a repeated move to the open step is one step
        Assert.Equal(new double[] { 60, 300, 700, 900 }, steps.Select(s => s.Start));
        Assert.Equal(700, steps[1].End);
        Assert.Equal(png, Assert.IsType<LearnStep.BoardType.Picture>(steps[0].Board).Png);
        Assert.False(((LearnStep.BoardType.Picture)steps[0].Board).Unchanged);
        Assert.IsType<LearnStep.BoardType.Cleared>(steps[1].Board);
        Assert.False(Assert.IsType<LearnStep.BoardType.Picture>(steps[2].Board).Unchanged);
        Assert.True(Assert.IsType<LearnStep.BoardType.Picture>(steps[3].Board).Unchanged);
        Assert.Equal(4, steps.Select(s => s.Id).Distinct().Count());
        var timeline = SessionTimeline.Learn(document);
        Assert.True(timeline.BandsTitle == "Steps" && timeline.Bands[0].Title == "What must it keep?");
        Assert.Contains("3 steps", timeline.Summary);
        // The phases' pictures alone make no strip for a walkthrough: its own are by step.
        document.StepBoards = [];
        Assert.Empty(LearnStep.Steps(document, []));
        Assert.Equal("step-7.png", ReportDocument.StepBoardName(7));
    }

    private static ReportDocument StagedDocument()
    {
        var dossier = Dossier();
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text, kind: SessionKind.Learn);
        var outcome = new SessionOutcome(DateTimeOffset.Now, EndReason.Completed, 600, Phase.Coding, null, null, null, CostSummary.Empty, LatencySummary.Empty);
        var result = new SessionResult(new SessionProblem(dossier), null, outcome, null, [], null, null);
        return new ReportDocument(result, setup,
            [new PhaseMark(Phase.Intro, 0), new PhaseMark(Phase.Clarify, 60), new PhaseMark(Phase.Approach, 190), new PhaseMark(Phase.Coding, 400), new PhaseMark(Phase.Ended, 600)]);
    }
}
