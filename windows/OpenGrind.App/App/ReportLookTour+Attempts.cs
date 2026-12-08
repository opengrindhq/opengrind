// The report-look tour's practice and Codebase samples: a coding practice with its runs and a hint (and an earlier, slower solve of the same
// question, for "vs last time"), a Build practice whose files changed, and a Codebase Interview with the assistant, its work log, pastes and an
// invented report on 5 with a verdict. Every name, number and line is made up so the pages can be looked at; none of it is anyone's session.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ReportLookTour
{
    /// The sample practices' question as the catalog would list it, so their pages offer what a listed question's do: Practice again and the
    /// Next row. Only the Mac's tour lists it (its `listedForTests`); no catalog has it.
    public static List<CatalogEntry> SampleQuestions =>
    [
        new(CodingDossier.Id, CodingDossier.Title, CodingDossier.Difficulty, []),
        new(BuildDossier.Id, BuildDossier.Title, BuildDossier.Difficulty, [], category: "build", formats: [BuildFormat.Implementation]),
    ];

    /// The Build practice's question.
    private static ProblemDossier BuildDossier => CodingDossier with { Id = "sample-build", Title = "Sample Build Question" };

    public static List<(string Name, string Id)> SaveAttemptSamples(SessionStore store)
    {
        var output = new List<(string, string)>();
        // An earlier, slower solve of the same question first, so the time to solve has a "vs last time".
        CodingPractice(store, DateTimeOffset.Now.AddSeconds(-3 * 86_400), solvedAt: 1_800, hint: false);
        if (CodingPractice(store) is { } practice) output.Add(("practice", practice));
        if (BuildPractice(store) is { } build) output.Add(("build-practice", build));
        if (CodebaseSample(store, CodebaseSampleMode.Interview, scoreList: [4, 4, 2, 2, 4, 5], overall: Report.HireSignal.LeanHire) is { } codebase)
            output.Add(("codebase", codebase));
        // An earlier review of the same question first, so the review's radar has its dashed outline.
        CodebaseSample(store, CodebaseSampleMode.Review, DateTimeOffset.Now.AddSeconds(-3 * 86_400), [2, 2, 1, 1, 2, 3]);
        if (CodebaseSample(store, CodebaseSampleMode.Review) is { } review) output.Add(("codebase-review", review));
        if (CodebaseSample(store, CodebaseSampleMode.OnYourOwn) is { } own) output.Add(("codebase-own", own));
        return output;
    }

    public static PracticeRunTally Tally(int passed, int total, double at, int hidden = 0)
    {
        var cases = Enumerable.Range(0, total)
            .Select(i => new CaseResult($"t{i}", i < passed, i < total - hidden, [], JSONValue.NullValue, JSONValue.NullValue)).ToList();
        return new PracticeRunTally(
            new RunResult(passed == total ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, 30), at);
    }

    /// A coding practice solved by its fourth run at `solvedAt` seconds, with one hint unless `hint` is false.
    private static string? CodingPractice(SessionStore store, DateTimeOffset? startedAt = null, double solvedAt = 1_380, bool hint = true)
    {
        var started = startedAt ?? DateTimeOffset.Now.AddSeconds(-7_200);
        var record = SessionRecord.Practice(started, CodingDossier, false, CodeLanguage.Python, 30, null, new OpenGrindSettings());
        List<PracticeRunTally> runs = [Tally(1, 3, 410), Tally(2, 3, 690), Tally(14, 22, 1_020, hidden: 19), Tally(22, 22, solvedAt, hidden: 19)];
        var outcome = new PracticeOutcome(
            started.AddSeconds(solvedAt + 120), solvedAt + 120, true, 30, runs[^1], null, runs.Count, 0,
            "def sample(values):\n    # Sample code for looking at the page.\n    best = 0\n    for v in values:\n        best = max(best, v)\n    return best\n",
            hint ? [new PracticeHint(1, "Sample hint for looking at the page.", 840)] : [], false, null, null)
        {
            RunLog = runs,
        };
        try { return store.SavePractice(record, outcome).Id; } catch { return null; }
    }

    private static string? BuildPractice(SessionStore store)
    {
        var record = SessionRecord.Practice(DateTimeOffset.Now.AddSeconds(-10_800), BuildDossier, false, CodeLanguage.Python, 45, null, new OpenGrindSettings());
        record.BuildFormat = BuildFormat.Implementation;
        var start = new BuildProject(CodeLanguage.Python, new Dictionary<string, string>
        {
            ["solution.py"] = "class Sample:\n    def add(self, item):\n        pass\n\n    def count(self):\n        pass\n",
        }, "solution.py");
        var end = new BuildProject(CodeLanguage.Python, new Dictionary<string, string>
        {
            ["solution.py"] = "from store import Store\n\n\nclass Sample:\n    def __init__(self):\n        self.store = Store()\n\n    def add(self, item):\n        self.store.put(item)\n\n    def count(self):\n        return self.store.size()\n",
            ["store.py"] = "class Store:\n    \"\"\"Sample file for looking at the page.\"\"\"\n\n    def __init__(self):\n        self.items = []\n\n    def put(self, item):\n        self.items.append(item)\n\n    def size(self):\n        return len(self.items)\n",
        }, "solution.py");
        List<PracticeRunTally> runs = [Tally(2, 6, 900), Tally(6, 6, 1_700)];
        var outcome = new PracticeOutcome(
            DateTimeOffset.Now.AddSeconds(-8_000), 2_100, false, 45, runs[^1], null, runs.Count, 0, end.Files["solution.py"], [], false, null, null)
        {
            RunLog = runs,
            BuildFormat = BuildFormat.Implementation,
        };
        try { return store.SavePractice(record, outcome, project: end, start: start).Id; } catch { return null; }
    }

    // A Codebase Interview with the assistant

    private static readonly Dictionary<string, string> codebaseStart = new()
    {
        ["Main.java"] = "/** Sample project for looking at the page. */\npublic class Main {\n    public static void main(String[] args) {\n        new Registry().find(3, 4);\n    }\n}\n",
        ["Zone.java"] = "final class Zone {\n    final int[][] corners;\n\n    Zone(int[][] corners) {\n        this.corners = corners;\n    }\n\n    boolean contains(int x, int y) {\n        int crossings = 0;\n        for (int i = 0; i + 1 < corners.length; i++) {\n            if (crosses(corners[i], corners[i + 1], x, y)) crossings++;\n        }\n        return crossings % 2 == 1;\n    }\n\n    static boolean crosses(int[] a, int[] b, int x, int y) {\n        return (a[1] > y) != (b[1] > y) && x < a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1]);\n    }\n}\n",
        ["Registry.java"] = "import java.util.ArrayList;\nimport java.util.List;\n\nfinal class Registry {\n    private final List<Zone> zones = new ArrayList<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : zones) {\n            if (zone.contains(x, y)) return zone;\n        }\n        return null;\n    }\n}\n",
        ["Box.java"] = "final class Box {\n    final int minX, minY, maxX, maxY;\n\n    Box(int minX, int minY, int maxX, int maxY) {\n        this.minX = minX; this.minY = minY; this.maxX = maxX; this.maxY = maxY;\n    }\n\n    boolean contains(int x, int y) {\n        return minX < x && x < maxX && minY < y && y < maxY;\n    }\n}\n",
        ["Geometry.java"] = "final class Geometry {\n    static long cross(int[] a, int[] b, int[] c) {\n        return (long) (b[0] - a[0]) * (c[1] - a[1]) - (long) (b[1] - a[1]) * (c[0] - a[0]);\n    }\n}\n",
    };

    private static Dictionary<string, string> CodebaseEnd
    {
        get
        {
            var end = new Dictionary<string, string>(codebaseStart)
            {
                ["Zone.java"] = "final class Zone {\n    final int[][] corners;\n\n    Zone(int[][] corners) {\n        this.corners = corners;\n    }\n\n    boolean contains(int x, int y) {\n        int crossings = 0;\n        for (int i = 0; i < corners.length; i++) {\n            int[] a = corners[i];\n            int[] b = corners[(i + 1) % corners.length];\n            if (crosses(a, b, x, y)) crossings++;\n        }\n        return crossings % 2 == 1;\n    }\n\n    static boolean crosses(int[] a, int[] b, int x, int y) {\n        return (a[1] > y) != (b[1] > y) && x < a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1]);\n    }\n}\n",
                ["Box.java"] = "final class Box {\n    final int minX, minY, maxX, maxY;\n\n    Box(int minX, int minY, int maxX, int maxY) {\n        this.minX = minX; this.minY = minY; this.maxX = maxX; this.maxY = maxY;\n    }\n\n    boolean contains(int x, int y) {\n        return minX <= x && x <= maxX && minY <= y && y <= maxY;\n    }\n}\n",
                ["Registry.java"] = "import java.util.ArrayList;\nimport java.util.HashMap;\nimport java.util.List;\nimport java.util.Map;\n\nfinal class Registry {\n    private final List<Zone> zones = new ArrayList<>();\n    private final Map<Long, List<Zone>> grid = new HashMap<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n        for (long cell : cells(zone)) grid.computeIfAbsent(cell, k -> new ArrayList<>()).add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : grid.getOrDefault(key(x / 100, y / 100), List.of())) {\n            if (zone.contains(x, y)) return zone;\n        }\n        return null;\n    }\n\n    private static long key(int cx, int cy) {\n        return ((long) cx << 32) | (cy & 0xffffffffL);\n    }\n\n    private static List<Long> cells(Zone zone) {\n        return List.of(key(zone.corners[0][0] / 100, zone.corners[0][1] / 100));\n    }\n}\n",
            };
            return end;
        }
    }

    private static List<CodebaseWorkLogLine> CodebaseLog()
    {
        List<(int, CodebaseAction)> lines =
        [
            (20, new CodebaseAction.Open("Zone.java")),
            (45, new CodebaseAction.Open("Registry.java")),
            (70, new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 14)),
            (80, new CodebaseAction.Reply(3, 30, 12)),
            (95, new CodebaseAction.Say(CodebaseAction.Speaker.Candidate, "Sample line: I think the edge case is in the loop over the corners.")),
            (110, new CodebaseAction.Say(CodebaseAction.Speaker.Interviewer, "Sample line: walk me through what you would check first.")),
            (150, new CodebaseAction.PhaseOpened("fix")),
            (160, new CodebaseAction.Run("fix", 1, 3)),
            (170, new CodebaseAction.Copy(4, 0, 8)),
            (180, new CodebaseAction.Paste("Zone.java", 8, 4)),
            (200, new CodebaseAction.Run("fix", 2, 3)),
            (260, new CodebaseAction.Edit("Box.java", 1, 1)),
            (275, new CodebaseAction.Run("fix", 3, 3)),
            (300, new CodebaseAction.PhaseOpened("scale")),
            (320, new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, 40)),
            (330, new CodebaseAction.Reply(15, 44, 30)),
            (360, new CodebaseAction.Paste("Registry.java", 30, 16)),
            (370, new CodebaseAction.Say(CodebaseAction.Speaker.Interviewer, "Sample line: before you run it, what does this change do?")),
            (390, new CodebaseAction.Say(CodebaseAction.Speaker.Candidate, "Sample line: it looks zones up by grid cell instead of trying every zone for every order.")),
            (420, new CodebaseAction.Run("scale", 4, 6)),
            (480, new CodebaseAction.Edit("Registry.java", 3, 1)),
            (520, new CodebaseAction.Run("scale", 6, 6)),
            (540, new CodebaseAction.PhaseOpened("extend")),
            (560, new CodebaseAction.Prompt(CodebaseAssistantModel.Strong, 22)),
            (575, new CodebaseAction.Run("extend", 2, 4)),
        ];
        return lines.Select((line, index) => new CodebaseWorkLogLine(index + 1, line.Item1 * 1000, line.Item2)).ToList();
    }

    /// The three ways a Codebase attempt is kept: an Interview (report), With AI on its own (a review), On your own (no assistant, no report). The same
    /// session in each, so the pages differ only in what each kind records.
    public enum CodebaseSampleMode { Interview, Review, OnYourOwn }

    /// `scoreList` is out of 4 for a review, 5 for an Interview; an Interview has its `overall`.
    private static string? CodebaseSample(SessionStore store, CodebaseSampleMode mode, DateTimeOffset? startedAt = null, List<int>? scoreList = null,
        Report.HireSignal? overall = null)
    {
        var started = startedAt ?? DateTimeOffset.Now.AddSeconds(-1_800);
        var scores = scoreList ?? [3, 3, 2, 2, 3, 4];
        var format = mode == CodebaseSampleMode.OnYourOwn ? CodebaseFormat.OnYourOwn : CodebaseFormat.InheritedProject;
        var dossier = CodingDossier with
        {
            Id = $"sample-codebase-{mode switch { CodebaseSampleMode.Interview => "interview", CodebaseSampleMode.Review => "review", _ => "onYourOwn" }}",
            Title = mode == CodebaseSampleMode.Interview ? "Sample Codebase Question"
                : mode == CodebaseSampleMode.Review ? "Sample Codebase Question With AI" : "Sample Codebase Question On Your Own",
        };
        var record = SessionRecord.Practice(started, dossier, false, CodeLanguage.Java, 60, null, new OpenGrindSettings());
        record.CodebaseFormat = format;
        // On your own has no assistant and no interviewer: only files opened, edits and runs.
        var all = CodebaseLog();
        var log = mode == CodebaseSampleMode.OnYourOwn
            ? all.Where(l => l.Action is not (CodebaseAction.Prompt or CodebaseAction.Reply or CodebaseAction.Copy or CodebaseAction.Paste or CodebaseAction.Say)).ToList()
            : all;
        List<CodebaseRunMark> marks =
        [
            new(8, ["fix"], ["e1"], ["b1", "b2"]),
            new(11, ["fix"], ["e1", "b1"], ["b2"]),
            new(13, ["fix"], ["e1", "b1", "b2"], []),
            new(20, ["fix", "scale"], ["e1", "b1", "b2", "s1"], ["s2", "s3"]),
            new(22, ["fix", "scale"], ["e1", "b1", "b2", "s1", "s2", "s3"], []),
            new(25, ["fix", "scale", "extend"], ["x1", "x2"], ["x3", "x4"]),
        ];
        // The bugs' own tests as Finish judged them, so each chip can say what happened to its bug.
        const string verdict = """
            {"at":598.0,"status":"failed",
             "phases":[{"stage":"fix","passed":13,"total":13},{"stage":"scale","passed":8,"total":8},{"stage":"extend","passed":3,"total":10}],
             "result":{"cases":[
               {"testID":"h1","passed":true,"visible":false,"args":[],"expected":null,"actual":null,"outcome":"passed","stdout":"","timeMs":4.0},
               {"testID":"x3","passed":false,"visible":false,"args":[],"expected":null,"actual":null,"outcome":"wrong","stdout":"","timeMs":4.0}],
               "language":"java","status":"failed","wallTimeMs":900.0},
             "outcomes":[
               {"phase":"fix","title":"Fix the reported bugs","examples":{"passed":3,"total":3},"hidden":{"passed":10,"total":10},"large":{"passed":0,"total":0}},
               {"phase":"scale","title":"Make it fast","examples":{"passed":1,"total":1},"hidden":{"passed":5,"total":5},"large":{"passed":2,"total":2}},
               {"phase":"extend","title":"Add opening hours","examples":{"passed":2,"total":4},"hidden":{"passed":1,"total":6},"large":{"passed":0,"total":0}}]}
            """;
        CodebaseAttempt.Run? judged;
        try { judged = System.Text.Json.JsonSerializer.Deserialize(verdict, CoreJson.Default.CodebaseAttemptRun); } catch { return null; }
        if (judged is null) return null;
        var attempt = new CodebaseAttempt(
            dossier.Id, format, CodeLanguage.Java, new BuildProject(CodeLanguage.Java, CodebaseEnd, "Main.java"), ["fix", "scale", "extend"], ["fix", "scale"],
            [], [], log,
            pasted: mode == CodebaseSampleMode.OnYourOwn ? [] : new Dictionary<int, string>
            {
                [10] = "        for (int i = 0; i < corners.length; i++) {\n            int[] a = corners[i];\n            int[] b = corners[(i + 1) % corners.length];\n            if (crosses(a, b, x, y)) crossings++;\n        }",
                [17] = "    private final Map<Long, List<Zone>> grid = new HashMap<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n        for (long cell : cells(zone)) grid.computeIfAbsent(cell, k -> new ArrayList<>()).add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : grid.getOrDefault(key(x / 100, y / 100), List.of())) {",
            },
            runs: marks, lastRun: judged, submission: null, seconds: 600);
        attempt.Verdict = judged;
        List<CodebasePhase> phases =
        [
            new("fix", "Fix the reported bugs", CodebasePhaseKind.Fix, "Sample brief."),
            new("scale", "Make it fast", CodebasePhaseKind.Scale, "Sample brief."),
            new("extend", "Add opening hours", CodebasePhaseKind.Build, "Sample brief."),
        ];
        List<CodebaseHeldBack.Bug> bugs =
        [
            new("R1", "Orders on a corner go nowhere", "", ["b1"], [], "fix"),
            new("R2", "Edge addresses are missed", "", ["b2"], [], "fix"),
            new("B3", null, "", ["h1"], [], "scale"),
            new("B4", null, "", ["x3"], [], "extend"),
        ];
        var measures = new CodebaseMeasures(attempt, phases, bugs, [], [], []);
        const string text = "Sample text for looking at the page. It runs to about two lines so the row shows its real height.";
        List<CodebaseReport.DimensionType> dimensions =
        [
            new(CodebaseDimension.ReadingTheCode, scores[0], text, [new(1, "Sample: opened the zone code before asking anything."), new(2, "Sample: read the registry next.")]),
            new(CodebaseDimension.ProblemSolving, scores[1], text, [new(8, "Sample: ran the tests to see what failed first.")]),
            new(CodebaseDimension.DirectingTheAssistant, scores[2], text, [new(15, "Sample: a long prompt with no plan in it.")]),
            new(CodebaseDimension.CheckingItsWork, scores[3], text, [new(17, "Sample: pasted thirty lines before reading them.")]),
            new(CodebaseDimension.OwningTheCode, scores[4], text, [new(21, "Sample: fixed the paste's mistake by hand.")]),
            new(CodebaseDimension.Communication, scores[5], text, [new(19, "Sample: explained the change before running it.")]),
        ];
        var report = new CodebaseReport(
            mode == CodebaseSampleMode.Interview ? CodebaseReportKind.Interview : CodebaseReportKind.Review, format,
            [
                new CodebaseReportPhase("fix", "Fix the reported bugs", true, true, new BuildStageTally("fix", 13, 13)),
                new CodebaseReportPhase("scale", "Make it fast", true, true, new BuildStageTally("scale", 8, 8)),
                new CodebaseReportPhase("extend", "Add opening hours", true, false, new BuildStageTally("extend", 3, 10)),
            ],
            measures, new CodebaseStrip(log, 600),
            mode == CodebaseSampleMode.Interview
                ? "Sample report for looking at the page. Fixed both reported bugs and made it fast, but ran out of time on the last phase."
                : "Sample review for looking at the page. You read the code before prompting and fixed both bugs, but pasted a long reply before reading it.",
            dimensions, [],
            ["Sample point: read the file a paste goes into before pasting.", "Sample point: run the tests after every paste.", "Sample point: say your plan before you prompt."],
            0, mode == CodebaseSampleMode.Interview ? overall : null, mode == CodebaseSampleMode.Interview ? 5 : null);
        var outcome = new PracticeOutcome(
            started.AddSeconds(600), 600, false, 60, null, null, 6, 0, CodebaseEnd["Main.java"], [], false, null, null)
        {
            CodebaseFormat = format,
            PhasesPassed = ["fix", "scale"],
        };
        if (mode == CodebaseSampleMode.Interview) outcome.CodebaseInterview = true;
        SessionDirectory directory;
        try
        {
            directory = store.SavePractice(record, outcome, project: attempt.Project, start: new BuildProject(CodeLanguage.Java, codebaseStart, "Main.java"));
            directory.WriteCodebase(attempt);
            if (mode != CodebaseSampleMode.OnYourOwn) directory.WriteCodebaseReport(report);
        }
        catch
        {
            return null;
        }
        return directory.Id;
    }
}
