import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report-look tour's practice and Codebase samples: a coding practice with its runs and a hint (and an earlier, slower solve of
/// the same question, for "vs last time"), a Build practice whose files changed, and a Codebase Interview with the assistant, its work
/// log, pastes and an invented report on 5 with a verdict. Every name, number and line is
/// made up so the pages can be looked at; none of it is anyone's session.
@MainActor
extension ReportLookTour {
    static func saveAttemptSamples(_ store: SessionStore) -> [(name: String, id: String)] {
        var out: [(String, String)] = []
        // An earlier, slower solve of the same question first, so the time to solve has a "vs last time".
        _ = codingPractice(store, started: Date().addingTimeInterval(-3 * 86_400), solvedAt: 1_800, hint: false)
        if let id = codingPractice(store) { out.append(("practice", id)) }
        if let id = buildPractice(store) { out.append(("build-practice", id)) }
        if let id = codebaseSample(store, .interview, scores: [4, 4, 2, 2, 4, 5], overall: .leanHire) { out.append(("codebase", id)) }
        // An earlier review of the same question first, so the review's radar has its dashed outline.
        _ = codebaseSample(store, .review, started: Date().addingTimeInterval(-3 * 86_400), scores: [2, 2, 1, 1, 2, 3])
        if let id = codebaseSample(store, .review) { out.append(("codebase-review", id)) }
        if let id = codebaseSample(store, .onYourOwn) { out.append(("codebase-own", id)) }
        return out
    }

    /// The sample practices' question as the catalog would list it, so their pages offer what a listed question's do: Practice again
    /// and the Next row. Only the tour lists it (`AppModel.listedForTests`); no catalog has it.
    static var sampleQuestions: [CatalogEntry] {
        [CatalogEntry(id: codingDossier.id, title: codingDossier.title, difficulty: codingDossier.difficulty, topics: []),
         CatalogEntry(id: buildDossier.id, title: buildDossier.title, difficulty: buildDossier.difficulty, topics: [], category: "build",
                      formats: [.implementation])]
    }

    /// The Build practice's question.
    private static var buildDossier: ProblemDossier {
        var dossier = codingDossier
        dossier.id = "sample-build"
        dossier.title = "Sample Build Question"
        return dossier
    }

    static func tally(_ passed: Int, _ total: Int, hidden: Int = 0, at: TimeInterval) -> PracticeRunTally {
        let cases = (0..<total).map { i in
            CaseResult(testID: "t\(i)", passed: i < passed, visible: i < total - hidden, args: [], expected: .null, actual: .null)
        }
        return PracticeRunTally(RunResult(status: passed == total ? .passed : .failed, language: .python, cases: cases, wallTimeMs: 30), at: at)
    }

    /// A coding practice solved by its fourth run at `solvedAt` seconds, with one hint unless `hint` is false.
    private static func codingPractice(_ store: SessionStore, started: Date = Date().addingTimeInterval(-7_200), solvedAt: TimeInterval = 1_380,
                                       hint: Bool = true) -> String? {
        let record = SessionRecord.practice(
            startedAt: started, problem: codingDossier, isRandom: false, language: .python, targetMinutes: 30,
            candidateName: nil, settings: OpenGrindSettings())
        let runs = [tally(1, 3, at: 410), tally(2, 3, at: 690), tally(14, 22, hidden: 19, at: 1_020), tally(22, 22, hidden: 19, at: solvedAt)]
        var outcome = PracticeOutcome(
            endedAt: started.addingTimeInterval(solvedAt + 120), timeTaken: solvedAt + 120, timerUsed: true, targetMinutes: 30, lastRun: runs.last, lastSubmit: nil,
            runs: runs.count, submits: 0, finalCode: "def sample(values):\n    # Sample code for looking at the page.\n    best = 0\n    for v in values:\n        best = max(best, v)\n    return best\n",
            hintsRevealed: hint ? [PracticeHint(level: 1, text: "Sample hint for looking at the page.", at: 840)] : [], solutionShown: false, solutionShownAt: nil,
            continuedFrom: nil)
        outcome.runLog = runs
        return try? store.savePractice(record, outcome: outcome).id
    }

    private static func buildPractice(_ store: SessionStore) -> String? {
        var record = SessionRecord.practice(
            startedAt: Date().addingTimeInterval(-10_800), problem: buildDossier, isRandom: false, language: .python, targetMinutes: 45,
            candidateName: nil, settings: OpenGrindSettings())
        record.buildFormat = .implementation
        let start = BuildProject(language: .python, files: ["solution.py": "class Sample:\n    def add(self, item):\n        pass\n\n    def count(self):\n        pass\n"], entry: "solution.py")
        let end = BuildProject(language: .python, files: [
            "solution.py": "from store import Store\n\n\nclass Sample:\n    def __init__(self):\n        self.store = Store()\n\n    def add(self, item):\n        self.store.put(item)\n\n    def count(self):\n        return self.store.size()\n",
            "store.py": "class Store:\n    \"\"\"Sample file for looking at the page.\"\"\"\n\n    def __init__(self):\n        self.items = []\n\n    def put(self, item):\n        self.items.append(item)\n\n    def size(self):\n        return len(self.items)\n",
        ], entry: "solution.py")
        let runs = [tally(2, 6, at: 900), tally(6, 6, at: 1_700)]
        var outcome = PracticeOutcome(
            endedAt: Date().addingTimeInterval(-8_000), timeTaken: 2_100, timerUsed: false, targetMinutes: 45, lastRun: runs.last, lastSubmit: nil,
            runs: runs.count, submits: 0, finalCode: end.files["solution.py"] ?? "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil,
            continuedFrom: nil)
        outcome.runLog = runs
        outcome.buildFormat = .implementation
        return try? store.savePractice(record, outcome: outcome, project: end, start: start).id
    }

    // MARK: A Codebase Interview with the assistant

    private static let codebaseStart: [String: String] = [
        "Main.java": "/** Sample project for looking at the page. */\npublic class Main {\n    public static void main(String[] args) {\n        new Registry().find(3, 4);\n    }\n}\n",
        "Zone.java": "final class Zone {\n    final int[][] corners;\n\n    Zone(int[][] corners) {\n        this.corners = corners;\n    }\n\n    boolean contains(int x, int y) {\n        int crossings = 0;\n        for (int i = 0; i + 1 < corners.length; i++) {\n            if (crosses(corners[i], corners[i + 1], x, y)) crossings++;\n        }\n        return crossings % 2 == 1;\n    }\n\n    static boolean crosses(int[] a, int[] b, int x, int y) {\n        return (a[1] > y) != (b[1] > y) && x < a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1]);\n    }\n}\n",
        "Registry.java": "import java.util.ArrayList;\nimport java.util.List;\n\nfinal class Registry {\n    private final List<Zone> zones = new ArrayList<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : zones) {\n            if (zone.contains(x, y)) return zone;\n        }\n        return null;\n    }\n}\n",
        "Box.java": "final class Box {\n    final int minX, minY, maxX, maxY;\n\n    Box(int minX, int minY, int maxX, int maxY) {\n        this.minX = minX; this.minY = minY; this.maxX = maxX; this.maxY = maxY;\n    }\n\n    boolean contains(int x, int y) {\n        return minX < x && x < maxX && minY < y && y < maxY;\n    }\n}\n",
        "Geometry.java": "final class Geometry {\n    static long cross(int[] a, int[] b, int[] c) {\n        return (long) (b[0] - a[0]) * (c[1] - a[1]) - (long) (b[1] - a[1]) * (c[0] - a[0]);\n    }\n}\n",
    ]

    private static var codebaseEnd: [String: String] {
        var end = codebaseStart
        end["Zone.java"] = "final class Zone {\n    final int[][] corners;\n\n    Zone(int[][] corners) {\n        this.corners = corners;\n    }\n\n    boolean contains(int x, int y) {\n        int crossings = 0;\n        for (int i = 0; i < corners.length; i++) {\n            int[] a = corners[i];\n            int[] b = corners[(i + 1) % corners.length];\n            if (crosses(a, b, x, y)) crossings++;\n        }\n        return crossings % 2 == 1;\n    }\n\n    static boolean crosses(int[] a, int[] b, int x, int y) {\n        return (a[1] > y) != (b[1] > y) && x < a[0] + (y - a[1]) * (b[0] - a[0]) / (b[1] - a[1]);\n    }\n}\n"
        end["Box.java"] = "final class Box {\n    final int minX, minY, maxX, maxY;\n\n    Box(int minX, int minY, int maxX, int maxY) {\n        this.minX = minX; this.minY = minY; this.maxX = maxX; this.maxY = maxY;\n    }\n\n    boolean contains(int x, int y) {\n        return minX <= x && x <= maxX && minY <= y && y <= maxY;\n    }\n}\n"
        end["Registry.java"] = "import java.util.ArrayList;\nimport java.util.HashMap;\nimport java.util.List;\nimport java.util.Map;\n\nfinal class Registry {\n    private final List<Zone> zones = new ArrayList<>();\n    private final Map<Long, List<Zone>> grid = new HashMap<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n        for (long cell : cells(zone)) grid.computeIfAbsent(cell, k -> new ArrayList<>()).add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : grid.getOrDefault(key(x / 100, y / 100), List.of())) {\n            if (zone.contains(x, y)) return zone;\n        }\n        return null;\n    }\n\n    private static long key(int cx, int cy) {\n        return ((long) cx << 32) | (cy & 0xffffffffL);\n    }\n\n    private static List<Long> cells(Zone zone) {\n        return List.of(key(zone.corners[0][0] / 100, zone.corners[0][1] / 100));\n    }\n}\n"
        return end
    }

    private static let codebaseLog: [CodebaseWorkLogLine] = {
        let lines: [(Int, CodebaseAction)] = [
            (20, .open(file: "Zone.java")),
            (45, .open(file: "Registry.java")),
            (70, .prompt(model: .fast, words: 14)),
            (80, .reply(prompt: 3, lines: 30, codeLines: 12)),
            (95, .say(who: .candidate, text: "Sample line: I think the edge case is in the loop over the corners.")),
            (110, .say(who: .interviewer, text: "Sample line: walk me through what you would check first.")),
            (150, .phaseOpened(phase: "fix")),
            (160, .run(phase: "fix", passed: 1, of: 3)),
            (170, .copy(reply: 4, block: 0, lines: 8)),
            (180, .paste(file: "Zone.java", lines: 8, reply: 4)),
            (200, .run(phase: "fix", passed: 2, of: 3)),
            (260, .edit(file: "Box.java", added: 1, removed: 1)),
            (275, .run(phase: "fix", passed: 3, of: 3)),
            (300, .phaseOpened(phase: "scale")),
            (320, .prompt(model: .fast, words: 40)),
            (330, .reply(prompt: 15, lines: 44, codeLines: 30)),
            (360, .paste(file: "Registry.java", lines: 30, reply: 16)),
            (370, .say(who: .interviewer, text: "Sample line: before you run it, what does this change do?")),
            (390, .say(who: .candidate, text: "Sample line: it looks zones up by grid cell instead of trying every zone for every order.")),
            (420, .run(phase: "scale", passed: 4, of: 6)),
            (480, .edit(file: "Registry.java", added: 3, removed: 1)),
            (520, .run(phase: "scale", passed: 6, of: 6)),
            (540, .phaseOpened(phase: "extend")),
            (560, .prompt(model: .strong, words: 22)),
            (575, .run(phase: "extend", passed: 2, of: 4)),
        ]
        return lines.enumerated().map { CodebaseWorkLogLine(id: $0.offset + 1, at: $0.element.0 * 1000, action: $0.element.1) }
    }()

    /// The three ways a Codebase attempt is kept: an Interview (report), With AI on its own (a review), On your own (no assistant,
    /// no report). The same session in each, so the pages differ only in what each kind records.
    enum CodebaseSample { case interview, review, onYourOwn }

    /// `scores` are out of 4 for a review, 5 for an Interview; an Interview has its `overall`.
    private static func codebaseSample(_ store: SessionStore, _ mode: CodebaseSample, started: Date = Date().addingTimeInterval(-1_800),
                                       scores: [Int] = [3, 3, 2, 2, 3, 4], overall: Report.HireSignal? = nil) -> String? {
        let format: CodebaseFormat = mode == .onYourOwn ? .onYourOwn : .inheritedProject
        var dossier = codingDossier
        dossier.id = "sample-codebase-\(mode)"
        dossier.title = mode == .interview ? "Sample Codebase Question" : mode == .review ? "Sample Codebase Question With AI" : "Sample Codebase Question On Your Own"
        var record = SessionRecord.practice(
            startedAt: started, problem: dossier, isRandom: false, language: .java, targetMinutes: 60,
            candidateName: nil, settings: OpenGrindSettings())
        record.codebaseFormat = format
        // On your own has no assistant and no interviewer: only files opened, edits and runs.
        let log = mode == .onYourOwn ? codebaseLog.filter {
            switch $0.action {
            case .prompt, .reply, .copy, .paste, .say: false
            default: true
            }
        } : codebaseLog
        let marks = [
            CodebaseRunMark(line: 8, phases: ["fix"], passed: ["e1"], failed: ["b1", "b2"]),
            CodebaseRunMark(line: 11, phases: ["fix"], passed: ["e1", "b1"], failed: ["b2"]),
            CodebaseRunMark(line: 13, phases: ["fix"], passed: ["e1", "b1", "b2"], failed: []),
            CodebaseRunMark(line: 20, phases: ["fix", "scale"], passed: ["e1", "b1", "b2", "s1"], failed: ["s2", "s3"]),
            CodebaseRunMark(line: 22, phases: ["fix", "scale"], passed: ["e1", "b1", "b2", "s1", "s2", "s3"], failed: []),
            CodebaseRunMark(line: 25, phases: ["fix", "scale", "extend"], passed: ["x1", "x2"], failed: ["x3", "x4"]),
        ]
        let verdict: [String: Any] = [
            "at": 598.0, "status": "failed",
            "phases": [["stage": "fix", "passed": 13, "total": 13], ["stage": "scale", "passed": 8, "total": 8], ["stage": "extend", "passed": 3, "total": 10]],
            // The bugs' own tests as Finish judged them, so each chip can say what happened to its bug.
            "result": ["cases": [("h1", true), ("x3", false)].map { id, ok in
                ["testID": id, "passed": ok, "visible": false, "args": [], "expected": NSNull(), "actual": NSNull(),
                 "outcome": ok ? "passed" : "wrong", "stdout": "", "timeMs": 4.0] as [String: Any]
            }, "language": "java", "status": "failed", "wallTimeMs": 900.0],
            "outcomes": [
                ["phase": "fix", "title": "Fix the reported bugs", "examples": ["passed": 3, "total": 3], "hidden": ["passed": 10, "total": 10], "large": ["passed": 0, "total": 0]],
                ["phase": "scale", "title": "Make it fast", "examples": ["passed": 1, "total": 1], "hidden": ["passed": 5, "total": 5], "large": ["passed": 2, "total": 2]],
                ["phase": "extend", "title": "Add opening hours", "examples": ["passed": 2, "total": 4], "hidden": ["passed": 1, "total": 6], "large": ["passed": 0, "total": 0]],
            ],
        ]
        guard let data = try? JSONSerialization.data(withJSONObject: verdict),
              let judged = try? JSONDecoder().decode(CodebaseAttempt.Run.self, from: data) else { return nil }
        var attempt = CodebaseAttempt(
            question: dossier.id, format: format, language: .java, project: BuildProject(language: .java, files: codebaseEnd, entry: "Main.java"),
            phasesOpened: ["fix", "scale", "extend"], phasesPassed: ["fix", "scale"], answers: [:], chat: [], log: log,
            pasted: mode == .onYourOwn ? [:] : [
                10: "        for (int i = 0; i < corners.length; i++) {\n            int[] a = corners[i];\n            int[] b = corners[(i + 1) % corners.length];\n            if (crosses(a, b, x, y)) crossings++;\n        }",
                17: "    private final Map<Long, List<Zone>> grid = new HashMap<>();\n\n    void add(Zone zone) {\n        zones.add(zone);\n        for (long cell : cells(zone)) grid.computeIfAbsent(cell, k -> new ArrayList<>()).add(zone);\n    }\n\n    Zone find(int x, int y) {\n        for (Zone zone : grid.getOrDefault(key(x / 100, y / 100), List.of())) {",
            ],
            runs: marks, lastRun: judged, submission: nil, seconds: 600)
        attempt.verdict = judged
        let phases = [
            CodebasePhase(id: "fix", title: "Fix the reported bugs", kind: .fix, brief: "Sample brief."),
            CodebasePhase(id: "scale", title: "Make it fast", kind: .scale, brief: "Sample brief."),
            CodebasePhase(id: "extend", title: "Add opening hours", kind: .build, brief: "Sample brief."),
        ]
        let bugs = [
            CodebaseHeldBack.Bug(id: "R1", reported: "Orders on a corner go nowhere", what: "", tests: ["b1"], neverReveal: [], phase: "fix"),
            CodebaseHeldBack.Bug(id: "R2", reported: "Edge addresses are missed", what: "", tests: ["b2"], neverReveal: [], phase: "fix"),
            CodebaseHeldBack.Bug(id: "B3", reported: nil, what: "", tests: ["h1"], neverReveal: [], phase: "scale"),
            CodebaseHeldBack.Bug(id: "B4", reported: nil, what: "", tests: ["x3"], neverReveal: [], phase: "extend"),
        ]
        let measures = CodebaseMeasures(attempt: attempt, phases: phases, bugs: bugs, watch: [], wrongTests: [:], testPhase: [:])
        let text = "Sample text for looking at the page. It runs to about two lines so the row shows its real height."
        let dimensions: [CodebaseReport.Dimension] = [
            .init(dimension: .readingTheCode, score: scores[0], summary: text, moments: [.init(line: 1, comment: "Sample: opened the zone code before asking anything."), .init(line: 2, comment: "Sample: read the registry next.")]),
            .init(dimension: .problemSolving, score: scores[1], summary: text, moments: [.init(line: 8, comment: "Sample: ran the tests to see what failed first.")]),
            .init(dimension: .directingTheAssistant, score: scores[2], summary: text, moments: [.init(line: 15, comment: "Sample: a long prompt with no plan in it.")]),
            .init(dimension: .checkingItsWork, score: scores[3], summary: text, moments: [.init(line: 17, comment: "Sample: pasted thirty lines before reading them.")]),
            .init(dimension: .owningTheCode, score: scores[4], summary: text, moments: [.init(line: 21, comment: "Sample: fixed the paste's mistake by hand.")]),
            .init(dimension: .communication, score: scores[5], summary: text, moments: [.init(line: 19, comment: "Sample: explained the change before running it.")]),
        ]
        let report = CodebaseReport(
            kind: mode == .interview ? .interview : .review, format: format,
            outcome: [
                CodebaseReportPhase(id: "fix", title: "Fix the reported bugs", opened: true, passed: true, tests: BuildStageTally(stage: "fix", passed: 13, total: 13)),
                CodebaseReportPhase(id: "scale", title: "Make it fast", opened: true, passed: true, tests: BuildStageTally(stage: "scale", passed: 8, total: 8)),
                CodebaseReportPhase(id: "extend", title: "Add opening hours", opened: true, passed: false, tests: BuildStageTally(stage: "extend", passed: 3, total: 10)),
            ],
            measures: measures, strip: CodebaseStrip(log: log, seconds: 600),
            headline: mode == .interview
                ? "Sample report for looking at the page. Fixed both reported bugs and made it fast, but ran out of time on the last phase."
                : "Sample review for looking at the page. You read the code before prompting and fixed both bugs, but pasted a long reply before reading it.",
            dimensions: dimensions, explain: [],
            nextTime: ["Sample point: read the file a paste goes into before pasting.", "Sample point: run the tests after every paste.", "Sample point: say your plan before you prompt."],
            droppedMoments: 0, overall: mode == .interview ? overall : nil, scoreScale: mode == .interview ? 5 : nil)
        var outcome = PracticeOutcome(
            endedAt: started.addingTimeInterval(600), timeTaken: 600, timerUsed: false, targetMinutes: 60, lastRun: nil, lastSubmit: nil,
            runs: 6, submits: 0, finalCode: codebaseEnd["Main.java"] ?? "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.codebaseFormat = format
        outcome.phasesPassed = ["fix", "scale"]
        if mode == .interview { outcome.codebaseInterview = true }
        guard let directory = try? store.savePractice(
            record, outcome: outcome, project: attempt.project, start: BuildProject(language: .java, files: codebaseStart, entry: "Main.java")) else { return nil }
        try? directory.writeCodebase(attempt)
        if mode != .onYourOwn { try? directory.writeCodebaseReport(report) }
        return directory.id
    }
}
