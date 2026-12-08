// The report-look tour's remaining kinds: an ML system design report, a Build interview report, and a practice attempt with hints, the solution, a
// language switch and a joined help session. Every name, number and line is made up so the pages can be looked at; none of it is anyone's session.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ReportLookTour
{
    public static List<(string Name, string Id)> SaveMoreSamples(SessionStore store)
    {
        var output = new List<(string, string)>();
        if (MlDesign(store) is { } ml && ml.Length > 0) output.Add(("design-ml", ml));
        if (BuildInterview(store) is { } build && build.Length > 0) output.Add(("build-interview", build));
        if (HelpedPractice(store) is { } helped) output.Add(("practice-help", helped));
        return output;
    }

    private static string MlDesign(SessionStore store)
    {
        var dossier = DesignDossier with
        {
            Id = "sample-ml",
            Title = "Sample ML System Design Question",
            Design = new DesignNotes("medium", "ML system design", trackID: "ml"),
            TimePlan = DesignRound.Ml.TimePlan,
        };
        List<List<int>> earlier = [[2, 3, 2, 2, 3, 3], [3, 3, 3, 2, 3, 3]];
        for (var index = 0; index < earlier.Count; index++)
        {
            Save(store, dossier, DateTimeOffset.Now.AddSeconds((index - 6) * 86_400.0), DesignReport(earlier[index], Report.HireSignal.LeanNoHire, DesignRound.Ml), [], []);
        }
        // No board of its own: the report shows the sample reference alone, labelled Reference.
        return Save(store, dossier, DateTimeOffset.Now.AddSeconds(-600), DesignReport([4, 3, 4, 2, 3, 4], Report.HireSignal.LeanHire, DesignRound.Ml),
            SampleTranscriptShort(), []);
    }

    private static string BuildInterview(SessionStore store)
    {
        var dossier = CodingDossier with { Id = "sample-build", Title = "Sample Build Question", BuildRound = new BuildRoundNotes(BuildFormat.Implementation) };
        var project = new BuildProject(CodeLanguage.Python, new Dictionary<string, string>
        {
            ["solution.py"] = "from store import Store\n\n\nclass Sample:\n    def __init__(self):\n        self.store = Store()\n\n    def add(self, item):\n        self.store.put(item)\n\n    def count(self):\n        return self.store.size()\n",
            ["store.py"] = "class Store:\n    \"\"\"Sample file for looking at the page.\"\"\"\n\n    def __init__(self):\n        self.items = []\n\n    def put(self, item):\n        self.items.append(item)\n\n    def size(self):\n        return len(self.items)\n",
            ["rules.py"] = "def allowed(item):\n    return item is not None\n",
        }, "solution.py");
        List<List<int>> earlier = [[2, 2, 3, 2, 2, 3], [3, 3, 3, 3, 3, 3]];
        for (var index = 0; index < earlier.Count; index++)
        {
            Save(store, dossier, DateTimeOffset.Now.AddSeconds((index - 8) * 86_400.0), CodingReport(earlier[index], Report.HireSignal.LeanNoHire, SessionFormat.Build), [], []);
        }
        // The class design on the board, beside the sample reference behind "Yours | Reference".
        return Save(store, dossier, DateTimeOffset.Now.AddSeconds(-1_200), CodingReport([4, 3, 4, 3, 2, 4], Report.HireSignal.LeanHire, SessionFormat.Build),
            SampleTranscriptShort(), SampleRuns(), BuildProjectText.Text(project), board: SampleDesignPicture(build: true));
    }

    private static string? HelpedPractice(SessionStore store)
    {
        var started = DateTimeOffset.Now.AddSeconds(-9_000);
        // The help session: the teacher joined for a few minutes, 10 minutes into the attempt.
        var helpRecord = new SessionRecord(
            Guid.NewGuid(), started.AddSeconds(600), new SessionProblem(CodingDossier), false, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, "Sam",
            null, new OpenGrindSettings(), null)
        {
            Kind = SessionKind.Help,
        };
        List<TranscriptEntry> lines =
        [
            new(Speaker.Interviewer, "Sample line: what have you tried so far?", 2, end: 6),
            new(Speaker.Candidate, "Sample line: a loop over every pair, and it is too slow.", 9, end: 16),
            new(Speaker.Interviewer, "Sample line: what would you need to remember to skip the second loop?", 20, end: 27),
            new(Speaker.Candidate, "Sample line: the values I have already seen.", 33, end: 38),
        ];
        SessionDirectory help;
        try
        {
            help = store.Create(helpRecord);
            help.WriteTranscript(lines);
            help.WriteOutcome(new SessionOutcome(
                helpRecord.StartedAt.AddSeconds(300), EndReason.Completed, 300, Phase.WrapUp, null, null, null, CostSummary.Empty, LatencySummary.Empty));
        }
        catch
        {
            return null;
        }

        var record = SessionRecord.Practice(started, CodingDossier, false, CodeLanguage.Python, 30, null, new OpenGrindSettings());
        List<PracticeRunTally> runs = [Tally(0, 3, 300), Tally(1, 3, 520), Tally(1, 3, 1_030), Tally(14, 22, 1_350, hidden: 19), Tally(22, 22, 1_700, hidden: 19)];
        var outcome = new PracticeOutcome(
            started.AddSeconds(1_900), 1_900, true, 30, runs[^1], null, runs.Count, 0,
            "def sample(values):\n    seen = set()\n    for v in values:\n        if v in seen:\n            return v\n        seen.add(v)\n    return None\n",
            [
                new PracticeHint(1, "Sample hint: what would let you check a value without a second loop?", 420),
                new PracticeHint(2, "Sample hint: a set answers membership in constant time.", 1_100),
            ],
            true, 1_250, null)
        {
            RunLog = runs,
            HelpSessions = [help.Id],
            LanguageSwitches = [new LanguageSwitch(700, CodeLanguage.Python, CodeLanguage.Cpp), new LanguageSwitch(880, CodeLanguage.Cpp, CodeLanguage.Python)],
        };
        try { return store.SavePractice(record, outcome).Id; } catch { return null; }
    }

    private static List<TranscriptEntry> SampleTranscriptShort()
    {
        var lines = new List<TranscriptEntry>();
        var at = 8.0;
        for (var index = 0; index < 32; index++)
        {
            lines.Add(new TranscriptEntry(Speaker.Interviewer, $"Sample question {index}.", at, end: at + 5));
            at += 7;
            lines.Add(new TranscriptEntry(Speaker.Candidate, $"Sample answer {index}.", at, end: at + 28));
            at += 52;
        }
        return lines;
    }
}
