// Ported in part: the sample sessions of `--report-look` (`ReportLookTour.swift` and its three extensions), saved under a data root so the report
// screens can be looked at. Missing: the tour's own run loop and scroll, which photograph them (the shared tour's stops open them instead), and
// the sample questions that loop lists for the practice pages (`SampleQuestions`).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Sample sessions with invented reports, saved under a session store's data root. Each scored sample has earlier reports on the same question,
/// so its rows show a change and a line and its verdict scale the last one dashed; the design and Build samples have a board and a made-up
/// reference figure. Every number and quote here is invented so the screens can be looked at; none of it reaches real data.
public static partial class ReportLookTour
{
    /// Every sample, by name: "coding", "design", then the attempts, the other kinds and the Learn summaries (the names are those of the
    /// Mac tour's own pages). The shared tour opens a stop on one of them.
    public static Dictionary<string, string> SaveAllSamples(SessionStore store)
    {
        var ids = SaveSamples(store);
        var all = new Dictionary<string, string> { ["coding"] = ids.Coding, ["design"] = ids.Design };
        foreach (var (name, id) in SaveAttemptSamples(store).Concat(SaveMoreSamples(store)).Concat(SaveLearnSamples(store))
            .Concat(SaveProgressSamples(store)).Concat(SaveRunSamples(store))) all[name] = id;
        return all;
    }

    /// Sample sessions with invented reports, saved under `store`'s data root: the demo's here, the click tour's own scratch folder in
    /// `ClickTour.prepare`.
    public static (string Coding, string Design) SaveSamples(SessionStore store)
    {
        var now = DateTimeOffset.Now;
        // Earlier reports, for the trend lines.
        List<List<int>> history = [[2, 3, 1, 2, 3], [3, 3, 2, 2, 3], [3, 4, 2, 3, 3]];
        for (var index = 0; index < history.Count; index++)
        {
            Save(store, CodingDossier, now.AddSeconds((index - 5) * 86_400.0), CodingReport(history[index], Report.HireSignal.LeanNoHire), [], []);
        }
        var coding = Save(store, CodingDossier, now.AddSeconds(-3_600), CodingReport([4, 5, 2, 3, 4], Report.HireSignal.LeanHire),
            SampleTranscript(), SampleRuns());
        List<List<int>> designHistory = [[2, 2, 3, 2, 2, 3], [3, 2, 3, 3, 2, 3], [3, 3, 3, 3, 3, 4]];
        for (var index = 0; index < designHistory.Count; index++)
        {
            Save(store, DesignDossier, now.AddSeconds((index - 9) * 86_400.0), DesignReport(designHistory[index], Report.HireSignal.LeanNoHire), [], []);
        }
        // The last board, a small design, with the sample reference (`SampleReferenceFigure`) behind the report's "Yours | Reference".
        var design = Save(store, DesignDossier, now, DesignReport([5, 3, 4, 2, 3, 4], Report.HireSignal.Hire), SampleTranscript(), [],
            board: SampleDesignPicture(build: false));
        return (coding, design);
    }

    /// `board`: the final board's picture, for a design or Build sample.
    public static string Save(SessionStore store, ProblemDossier dossier, DateTimeOffset started, Report report, List<TranscriptEntry> transcript,
        List<TestRunRecord> runs, string? code = null, byte[]? board = null)
    {
        var record = new SessionRecord(
            Guid.NewGuid(), started, new SessionProblem(dossier), false, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Voice, "Sam", null,
            new OpenGrindSettings(), null);
        SessionDirectory directory;
        try { directory = store.Create(record); } catch { return ""; }
        var config = new InterviewConfig(dossier, durationMinutes: 45);
        double[] at = [0, 60, 300, 780, 1_680, 2_220, 2_520];
        var marks = Phase.Plannable.Zip(at, (phase, seconds) => new PhaseMark(phase, seconds)).ToList();
        var codeTimeline = dossier.IsDesign ? [] : Enumerable.Range(0, 14).Select(i => new CodeSnapshot(800 + i * 62.0, code ?? $"line {i}")).ToList();
        var input = new ReportInput(config, transcript, codeTimeline, runs, [], null, marks, hintLevelGiven: 1, EndReason.Completed, elapsed: 2_610);
        try
        {
            directory.WriteTranscript(transcript);
            directory.WriteReportInput(input);
            directory.WriteReport(report);
            if (board is not null) File.WriteAllBytes(directory.BoardImageURL, board);
            directory.WriteOutcome(new SessionOutcome(
                started.AddSeconds(2_610), EndReason.Completed, 2_610, Phase.WrapUp, report.Overall, null, null, CostSummary.Empty, LatencySummary.Empty));
        }
        catch { }
        return directory.Id;
    }

    public static List<TranscriptEntry> SampleTranscript()
    {
        var lines = new List<TranscriptEntry>();
        var at = 8.0;
        for (var index = 0; index < 46; index++)
        {
            var @long = index % 5 == 2;
            lines.Add(new TranscriptEntry(Speaker.Interviewer, $"Sample question {index}.", at, end: at + 5));
            at += 7;
            lines.Add(new TranscriptEntry(Speaker.Candidate, $"Sample answer {index}.", at, end: at + (@long ? 62 : 24)));
            at += @long ? 72 : 44;
        }
        return lines;
    }

    public static List<TestRunRecord> SampleRuns()
    {
        double[] times = [1_390, 1_610, 1_790, 2_010];
        (int, int)[] counts = [(2, 7), (5, 7), (6, 7), (7, 7)];
        return times.Zip(counts, (at, count) =>
        {
            var cases = Enumerable.Range(0, count.Item2)
                .Select(i => new CaseResult($"t{i}", i < count.Item1, i < 2, [], JSONValue.NullValue, JSONValue.NullValue)).ToList();
            return new TestRunRecord(at, "", new RunResult(
                count.Item1 == count.Item2 ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, 40));
        }).ToList();
    }

    public static Report CodingReport(List<int> scores, Report.HireSignal overall, SessionFormat format = SessionFormat.Coding)
    {
        var rows = RubricDimension.Dimensions(format, DesignRound.Hld).Zip(scores, (dimension, score) =>
            new Report.DimensionAssessment(
                dimension, Signal(score), "Sample text for looking at the screen. It runs to about two lines so the row shows its real height and rhythm.",
                [new Report.EvidenceQuote(12.5, "A sample quote, for the look of it.", "Why a quote like this would matter.")], score)).ToList();
        return new Report(
            overall, "Sample report for looking at the screen. Reached the optimal idea with one nudge, wrote it cleanly, but tested only after being asked.",
            rows,
            [
                new Report.Insight("Clean code on the first pass", "Sample detail: the loop and its names read clearly, and the first run nearly passed.", RubricDimension.Coding, 23),
                new Report.Insight("Stated complexity unprompted", "Sample detail: gave time and space before starting, and both were right.", RubricDimension.Complexity, 11),
            ],
            [
                new Report.Insight("Test before saying done", "Sample detail: the empty case failed on the first run, and a trace would have shown it.", RubricDimension.Testing, 29,
                    nextTime: "Trace one normal and one edge case aloud before you run anything."),
                new Report.Insight("Ask about input size early", "Sample detail: the limits only came up after the approach was chosen.", RubricDimension.Communication,
                    nextTime: "Ask for the input limits in your first minute."),
            ],
            [
                new Report.TimelineEntry(1, Phase.Clarify, "Asked about duplicates and the empty case."),
                new Report.TimelineEntry(9, Phase.Approach, "Moved from the brute force to one pass, after one nudge."),
                new Report.TimelineEntry(23, Phase.Coding, "First run: 2 of 7."),
                new Report.TimelineEntry(33, Phase.Testing, "All 7 pass."),
            ],
            new Report.OptimalSolutionType("One pass", "Sample idea.", "O(n)", "O(1)", "Sample explanation.", "def sample():\n    pass", "The same idea."));
    }

    public static Report DesignReport(List<int> scores, Report.HireSignal overall, DesignRound round = DesignRound.Hld)
    {
        var rows = RubricDimension.Dimensions(SessionFormat.SystemDesign, round).Zip(scores, (dimension, score) =>
            new Report.DimensionAssessment(
                dimension, Signal(score), "Sample text for looking at the screen. It runs to about two lines so the row shows its real height and rhythm.",
                [new Report.EvidenceQuote(18, "A sample quote, for the look of it.", "Why a quote like this would matter.")], score)).ToList();
        return new Report(
            overall, "Sample report for looking at the screen. Scoped the problem well and drew a sound design, but stayed on the surface when pushed on one part.",
            rows,
            [new Report.Insight("Split reads from writes early", "Sample detail: named the read to write ratio and let it shape the design.", RubricDimension.Requirements, 4)],
            [new Report.Insight("Go one level deeper when pushed", "Sample detail: named a cache without saying what happens when it misses or goes stale.", RubricDimension.DeepDive, 27,
                nextTime: "For each part you add, say how it fails and what you do then.")],
            [new Report.TimelineEntry(4, Phase.Clarify, "Fixed the scale."), new Report.TimelineEntry(19, Phase.Coding, "The first full diagram.")],
            new Report.OptimalSolutionType("A reference design", "Sample idea.", "", "", "Sample explanation.", "", "Much the same at the top level."));
    }

    /// Every sample question's id starts with this; no catalog question's does.
    public const string SamplePrefix = "sample-";

    /// The reference figure a sample design or Build question shows beside its board: a made-up drawing in the chapter figures' own classes,
    /// so the toggle can be looked at. Null for a format with no design.
    public static string? SampleReferenceFigure(SessionFormat format)
    {
        static string Box(int x, int y, int w, string label, bool added = false)
        {
            var stroke = added ? "var(--good)" : "var(--ink)";
            return $"<rect x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"40\" rx=\"8\" style=\"fill:var(--node);stroke:{stroke};stroke-width:1.6\"/>"
                + $"<text x=\"{x + w / 2}\" y=\"{y + 25}\" text-anchor=\"middle\" style=\"fill:{stroke};font:600 13px -apple-system,sans-serif\">{label}</text>";
        }
        static string Line(int x1, int y1, int x2, int y2) =>
            $"<line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\" style=\"stroke:var(--ink2);stroke-width:1.5\"/>";
        List<string> parts;
        switch (format)
        {
            case SessionFormat.SystemDesign:
                parts = [Box(10, 130, 90, "Client"), Box(140, 130, 100, "Load bal."), Box(280, 50, 110, "Cache"), Box(280, 130, 110, "Database"),
                    Box(280, 210, 110, "Queue"), Box(430, 130, 120, "Read replica", added: true),
                    Line(100, 150, 140, 150), Line(240, 145, 280, 75), Line(240, 150, 280, 150), Line(240, 155, 280, 230), Line(390, 150, 430, 150)];
                break;
            case SessionFormat.Build:
                parts = [Box(20, 40, 140, "Sample"), Box(220, 40, 140, "Store"), Box(420, 40, 140, "Item"),
                    Box(20, 190, 140, "Rules"), Box(220, 190, 140, "Validator", added: true),
                    Line(160, 60, 220, 60), Line(360, 60, 420, 60), Line(90, 80, 90, 190), Line(290, 80, 290, 190)];
                break;
            default:
                return null;
        }
        return "<svg class=\"sd\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 580 280\" role=\"img\" aria-label=\"Sample reference\">"
            + string.Concat(parts) + "</svg>";
    }

    public static Report.HireSignal Signal(int score) => score switch
    {
        1 => Report.HireSignal.NoHire,
        2 => Report.HireSignal.LeanNoHire,
        3 => Report.HireSignal.LeanHire,
        4 => Report.HireSignal.Hire,
        _ => Report.HireSignal.StrongHire,
    };

    /// Also the click tour's question of your own, saved under its data root.
    public static ProblemDossier CodingDossier => new(
        "sample-coding", "Sample Coding Question", Difficulty.Medium, [], "", [], [],
        new Signature.Function(new FunctionSignature("sample", [], new OpenGrind.Core.ValueType.Void())), [], [], [], [], [], [], TimePlan.Standard45,
        [], [], [], "", "sample");

    public static ProblemDossier DesignDossier => CodingDossier with
    {
        Id = "sample-design",
        Title = "Sample System Design Question",
        TimePlan = new TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2),
        Design = new DesignNotes("medium", "High-level design"),
    };
}
