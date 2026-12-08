// The report-look tour's online assessment: one run with its two parts, for the assessment's own page. Part 1 is a coding practice that passed
// every test; part 2 an app task submitted with some tests failing. Every name and number here is made up so the page can be looked at.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ReportLookTour
{
    /// The pages to photograph, by name and `HistoryPath` token ("run-<uuid>").
    public static List<(string Name, string Id)> SaveRunSamples(SessionStore store)
    {
        var run = Guid.NewGuid();
        var started = DateTimeOffset.Now.AddSeconds(-26 * 3_600);
        if (RunCoding(store, run, started) is null || RunApp(store, run, started.AddSeconds(AssessmentRunPick.CodingMinutes * 60)) is null) return [];
        return [("assessment-run", HistoryPage.RunPage(run).Token)];
    }

    private static string? RunCoding(SessionStore store, Guid run, DateTimeOffset started)
    {
        var dossier = CodingDossier with { Id = "sample-assessment-coding", Title = "Sample Assessment Question" };
        var record = SessionRecord.Practice(started, dossier, true, CodeLanguage.Python, AssessmentRunPick.CodingMinutes, null, new OpenGrindSettings());
        record.Run = new AssessmentRunMark(run, 1, AssessmentRunPick.CodingMinutes);
        List<PracticeRunTally> runs = [Tally(1, 3, 840), Tally(3, 3, 1_260), Tally(16, 16, 1_980, hidden: 13)];
        var outcome = new PracticeOutcome(
            started.AddSeconds(2_000), 1_990, true, AssessmentRunPick.CodingMinutes, runs[^1], null, runs.Count, 0,
            "def sample(values):\n    # Sample code for looking at the page.\n    return sorted(values)[:3]\n", [], false, null, null)
        {
            RunLog = runs,
        };
        try { return store.SavePractice(record, outcome).Id; } catch { return null; }
    }

    private static string? RunApp(SessionStore store, Guid run, DateTimeOffset started)
    {
        var dossier = CodingDossier with { Id = "sample-assessment-app", Title = "Sample App Task" };
        var record = SessionRecord.Practice(started, dossier, true, CodeLanguage.Java, AssessmentRunPick.AppMinutes, null, new OpenGrindSettings());
        record.CodebaseFormat = CodebaseFormat.Assessment;
        record.Run = new AssessmentRunMark(run, 2, AssessmentRunPick.AppMinutes);
        var submitted = Tally(6, 14, 3_120, hidden: 10);
        const string judged = """
            {"at":3120.0,"status":"failed",
             "phases":[{"stage":"build","passed":6,"total":14}],
             "result":{"cases":[],"language":"java","status":"failed","wallTimeMs":1400.0},
             "outcomes":[
               {"phase":"build","title":"Add the waiting list","examples":{"passed":4,"total":4},"hidden":{"passed":2,"total":10},"large":{"passed":0,"total":0}}]}
            """;
        CodebaseAttempt.Run? submission;
        try { submission = System.Text.Json.JsonSerializer.Deserialize(judged, CoreJson.Default.CodebaseAttemptRun); } catch { return null; }
        if (submission is null) return null;
        List<(int At, int Passed, int Of)> runs = [(600, 1, 4), (1_500, 2, 4), (2_400, 2, 4)];
        var log = runs.Select((r, index) => new CodebaseWorkLogLine(index + 1, r.At * 1_000, new CodebaseAction.Run("build", r.Passed, r.Of))).ToList();
        var files = new Dictionary<string, string>
        {
            ["Main.java"] = "/** Sample project for looking at the page. */\npublic class Main {\n    public static void main(String[] args) {}\n}\n",
        };
        var project = new BuildProject(CodeLanguage.Java, files, "Main.java");
        var attempt = new CodebaseAttempt(
            dossier.Id, CodebaseFormat.Assessment, CodeLanguage.Java, project, ["build"], [], [], [], log, lastRun: null, submission: submission, seconds: 3_130);
        var outcome = new PracticeOutcome(
            started.AddSeconds(3_130), 3_130, false, AssessmentRunPick.AppMinutes, null, submitted, log.Count, 1, files["Main.java"], [], false, null, null)
        {
            CodebaseFormat = CodebaseFormat.Assessment,
            PhasesPassed = [],
        };
        try
        {
            var directory = store.SavePractice(record, outcome, project: project, start: project);
            directory.WriteCodebase(attempt);
            return directory.Id;
        }
        catch
        {
            return null;
        }
    }
}
