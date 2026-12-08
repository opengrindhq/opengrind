import Foundation
import Testing
@testable import OpenGrindCore

/// What a report shows first: the changed files and their diffs, the assistant's pasted lines among them, and a
/// Codebase attempt's timeline, all from what the session saved. The fixtures are made up here, never a real session.
@Suite("Report pictures")
struct ReportPicturesTests {
    // MARK: Diff

    @Test func aDiffKeepsTheCommonLinesAndReplacesTheRest() {
        let lines = LineDiff.lines("a\nb\nc\nd\n", "a\nB\nc\nd\ne")
        #expect(lines.map(\.kind) == [.same, .removed, .added, .same, .same, .added])
        #expect(lines[1].text == "b" && lines[1].old == 2 && lines[1].new == nil)
        #expect(lines[2].text == "B" && lines[2].new == 2)
        #expect(lines.last?.new == 5)
    }

    @Test func aLastNewlineOrCarriageReturnsChangeNothing() {
        #expect(LineDiff.lines("x\r\ny", "x\ny\n\n").allSatisfy { $0.kind == .same })
    }

    @Test func aFileAddedOrRemovedIsAllOneKind() {
        #expect(LineDiff.lines("", "one\ntwo").map(\.kind) == [.added, .added])
        #expect(LineDiff.lines("one\ntwo", "").map(\.kind) == [.removed, .removed])
    }

    // MARK: Changed files

    @Test func onlyChangedFilesAreListedAndTheRestCounted() {
        let start = ["Main.java": "class Main {}\n", "Zone.java": "a\nb\nc\n", "Box.java": "x\ny\n", "Geo.java": "g\n"]
        let end = ["Main.java": "class Main {}", "Zone.java": "a\nB\nc\nd\n", "Box.java": "x\n", "New.java": "n1\nn2\n", "Geo.java": "g\n"]
        let changes = ProjectChanges(start: start, end: end, entry: "Main.java")
        #expect(changes.files.map(\.path) == ["Box.java", "New.java", "Zone.java"], "unchanged ones aren't listed; by path")
        #expect(changes.unchanged == 2, "Main.java (only its last newline differs) and Geo.java")
        let zone = changes.files.first { $0.path == "Zone.java" }!
        #expect(zone.status == .changed && zone.added == 2 && zone.removed == 1)
        #expect(changes.files.first { $0.path == "New.java" }?.status == .added)
        #expect(changes.added == 4 && changes.removed == 2)
    }

    @Test func theEntryFileComesFirstWhenItChanged() {
        let changes = ProjectChanges(start: ["b.py": "1", "main.py": "1"], end: ["b.py": "2", "main.py": "2"], entry: "main.py")
        #expect(changes.files.map(\.path) == ["main.py", "b.py"])
    }

    @Test func theTreeMarksEachFileByHowItDiffersAndEveryFolderAboveOne() {
        let start = ["app/api/routes.py": "a\n", "app/models.py": "m\n", "app/gone.py": "g\n", "main.py": "1\n", "docs/notes.md": "n\n"]
        let now = ["app/api/routes.py": "a\nb\n", "app/models.py": "m\n", "app/new.py": "x\n", "main.py": "1\n", "docs/notes.md": "n"]
        let changes = ProjectChanges(start: start, end: now)
        #expect(changes.status(of: "app/api/routes.py") == .changed)
        #expect(changes.status(of: "app/new.py") == .added)
        #expect(changes.status(of: "app/gone.py") == .removed)
        #expect(changes.status(of: "app/models.py") == nil)
        #expect(changes.status(of: "docs/notes.md") == nil, "a last newline changes nothing")
        #expect(changes.touches(folder: "app") && changes.touches(folder: "app/api"))
        #expect(!changes.touches(folder: "docs") && !changes.touches(folder: "ap"))
    }

    @Test func linesFromTheAssistantsPastesAreMarkedOncePerPastedLine() {
        let start = ["Zone.java": "int size;\n}\n"]
        let end = ["Zone.java": "int size;\nint area = w * h;\nint area = w * h;\nreturn area;\n}\n}\n", "Other.java": "return area;\n"]
        let pastes = [ProjectChanges.Paste(file: "Zone.java", text: "int area = w * h;\n}\nreturn area;"),
                      ProjectChanges.Paste(file: "Other.java", text: "something else")]
        let changes = ProjectChanges(start: start, end: end, pastes: pastes)
        let zone = changes.files.first { $0.path == "Zone.java" }!
        let marked = zone.lines.filter(\.fromAssistant).map(\.text)
        #expect(marked == ["int area = w * h;", "return area;"], "one pasted line marks one line; a lone bracket marks nothing")
        #expect(zone.fromAssistant == 2)
        #expect(changes.files.first { $0.path == "Other.java" }?.fromAssistant == 0, "a paste counts only in its own file")
    }

    @Test func hunksShowTheChangesWithContextAndCountWhatTheyLeaveOut() {
        let old = (1...20).map { "line \($0)" }
        var new = old
        new[1] = "changed 2"
        new[15] = "changed 16"
        let file = ProjectChanges(start: ["f": old.joined(separator: "\n")], end: ["f": new.joined(separator: "\n")]).files[0]
        let hunks = file.hunks(context: 2)
        #expect(hunks.count == 2)
        #expect(hunks[0].skippedBefore == 0)
        #expect(hunks[1].skippedBefore == 9, "lines 5 to 13 are left out between them")
        #expect(hunks[1].skippedAfter == 2)
        #expect(hunks.flatMap(\.lines).filter { $0.kind != .same }.count == 4)
    }

    // MARK: Codebase timeline

    static let phases: [(id: String, title: String)] = [("explain", "Explain the code"), ("fix", "Fix the answers"), ("speed-up", "Speed it up")]

    static let log: [CodebaseWorkLogLine] = [
        CodebaseWorkLogLine(id: 1, at: 5_000, action: .open(file: "Zone.java")),
        CodebaseWorkLogLine(id: 2, at: 9_000, action: .prompt(model: .fast, words: 12)),
        CodebaseWorkLogLine(id: 3, at: 11_000, action: .reply(prompt: 2, lines: 20, codeLines: 8)),
        CodebaseWorkLogLine(id: 4, at: 60_000, action: .phaseOpened(phase: "fix")),
        CodebaseWorkLogLine(id: 5, at: 70_000, action: .paste(file: "Zone.java", lines: 8, reply: 3)),
        CodebaseWorkLogLine(id: 6, at: 75_000, action: .run(phase: "fix", passed: 1, of: 3), failed: CodebaseFailures(counts: [.wrong: 2])),
        CodebaseWorkLogLine(id: 7, at: 90_000, action: .edit(file: "Zone.java", added: 1, removed: 1)),
        CodebaseWorkLogLine(id: 8, at: 95_000, action: .run(phase: "fix", passed: 3, of: 3)),
        CodebaseWorkLogLine(id: 9, at: 100_000, action: .say(who: .candidate, text: "I think the last side is missing")),
    ]

    @Test func aCodebaseTimelineHasItsPhasesLanesAndCounts() {
        let t = SessionTimeline.codebase(log: Self.log, seconds: 120, phases: Self.phases, report: nil, withAI: true, interview: false)
        #expect(t.bands.map(\.title) == ["Explain the code", "Fix the answers"], "a phase never opened has no band")
        #expect(t.bands[0].start == 0 && t.bands[0].end == 60 && t.bands[1].end == 120)
        #expect(t.lanes.map(\.id) == ["prompts", "pastes", "edits", "opened", "runs"], "empty lanes and an interview's talk are left out")
        let runs = t.lanes.first { $0.id == "runs" }!.marks
        #expect(runs.map(\.tone) == [.fail, .pass])
        #expect(runs.map(\.passed) == [1, 3] && runs.map(\.total) == [3, 3])
        #expect(runs[0].help.hasSuffix("1 of 3 passed (2 wrong answers)"), "why a run failed, when it kept it: \(runs[0].help)")
        #expect(t.lanes.first { $0.id == "pastes" }!.marks.first?.tone == .assistant)
        #expect(t.summary == "2:00 · 2 of 3 phases opened · 1 prompt · 2 runs · 1 paste of its code")
        #expect(t.pins.isEmpty)
    }

    @Test func anInterviewShowsTheTalkAndOnYourOwnHasNoPrompts() {
        let t = SessionTimeline.codebase(log: Self.log, seconds: 120, phases: Self.phases, report: nil, withAI: false, interview: true)
        #expect(t.lanes.map(\.id).prefix(1) == ["talk"], "you and the interviewer share one strip")
        #expect(!t.lanes.contains { $0.id == "prompts" })
        let said = t.lanes.first { $0.id == "talk" }!.marks[0]
        #expect(said.tone == .you && said.end == 100 && said.start < 100, "a typed line ends when it was sent")
        #expect(t.summary == "2:00 · 2 of 3 phases opened · 2 runs · you said 100% of the words", "the share comes from the say lines")
    }

    @Test func theTalkStripDrawsTheOtherSideFirstAndYouOverIt() {
        let lane = SessionTimeline.talk(you: [(10, 20)], them: [(0, 12), (30, 40)], other: "Sam", name: "Sam")
        #expect(lane.id == "talk" && lane.title == "You · Sam" && lane.style == .spans, "the title is the strip's key")
        #expect(lane.marks.map(\.tone) == [.other, .other, .you])
        #expect(lane.marks[0].help == "Sam, 0:00–0:12")
        #expect(SessionTimeline.share(yours: 1, theirs: 3) == 0.25 && SessionTimeline.share(yours: 0, theirs: 0) == nil)
        #expect(SessionTimeline.said(0.426) == "you said 43% of the words")
    }

    static func report(moments: [(CodebaseDimension, Int)], bugs: [CodebaseMeasures.Bug] = [], passed: Set<String> = []) -> CodebaseReport {
        let attempt = CodebaseAttempt(
            question: "q", format: .codeReading, language: .java, project: BuildProject(language: .java, files: [:], entry: "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [:], chat: [], log: log, lastRun: nil, submission: nil, seconds: 120)
        var measures = CodebaseMeasures(attempt: attempt, phases: [], bugs: [], watch: [], wrongTests: [:], testPhase: [:])
        measures.bugs = bugs
        let dims = Dictionary(grouping: moments, by: \.0).map { d, ms in
            CodebaseReport.Dimension(dimension: d, score: 2, summary: "", moments: ms.map { .init(line: $0.1, comment: "line \($0.1)") })
        }
        return CodebaseReport(
            kind: .review, format: .codeReading,
            outcome: phases.map { CodebaseReportPhase(id: $0.id, title: $0.title, opened: true, passed: passed.contains($0.id)) },
            measures: measures, strip: CodebaseStrip(log: log, seconds: 120), headline: "", dimensions: dims, explain: [], nextTime: [], droppedMoments: 0)
    }

    @Test func pinsAreTheReportsMomentsNumberedInTimeOrder() {
        let report = Self.report(moments: [(.readingTheCode, 8), (.readingTheCode, 1), (.problemSolving, 6), (.problemSolving, 99)])
        let t = SessionTimeline.codebase(log: Self.log, seconds: 120, phases: Self.phases, report: report, withAI: true, interview: false)
        #expect(t.pins.map(\.text) == ["line 1", "line 6", "line 8"], "a line not in the log has no pin")
        #expect(t.pins.map(\.number) == [1, 2, 3])
        #expect(t.pins[0].id == SessionTimeline.pinID(.readingTheCode, 1) && t.pins[0].topic == "Reading the code")
    }

    @Test func bugChipsSayOnlyWhatSomethingJudged() {
        func bug(_ id: String, fixedAt: Int?, withAssistant: Bool?, reported: String? = nil, phase: String = "fix", atFinish: Bool? = nil) -> CodebaseMeasures.Bug {
            var b = CodebaseMeasures.Bug(id: id, phase: phase, fixedAt: fixedAt, withAssistant: withAssistant)
            b.reported = reported
            b.atFinish = atFinish
            return b
        }
        let report = Self.report(moments: [], bugs: [
            bug("R1", fixedAt: 8, withAssistant: true, reported: "Orders on the edge go nowhere"),
            bug("R2", fixedAt: 8, withAssistant: false),
            bug("B3", fixedAt: nil, withAssistant: nil, atFinish: true),
            bug("B4", fixedAt: nil, withAssistant: nil, atFinish: false),
            bug("B5", fixedAt: nil, withAssistant: nil, phase: "speed-up"),
            bug("B6", fixedAt: nil, withAssistant: nil, phase: "fix"),
        ], passed: ["fix"])
        let chips = CodebaseBugChip.chips(report)
        #expect(chips.map(\.state) == [.withAssistant, .byYou, .byFinish, .notFixed, .notChecked, .byFinish],
                "a bug nothing judged is not checked; an older report's bug in a phase that passed at Finish was fixed by it")
        #expect(chips.map(\.label) == ["Orders on the edge go nowhere", "Bug 1", "Bug 2", "Bug 3", "Bug 4", "Bug 5"])
    }

    /// A Finish run of hidden tests, as `codebase.json` keeps it.
    static func finishRun(passed: [String], failed: [String], status: String = "failed") throws -> CodebaseAttempt.Run {
        let cases = (passed.map { ($0, true) } + failed.map { ($0, false) }).map { id, ok in
            ["testID": id, "passed": ok, "visible": false, "args": [], "expected": NSNull(), "actual": NSNull(), "outcome": ok ? "passed" : "wrong", "stdout": "", "timeMs": 1.0] as [String: Any]
        }
        let run: [String: Any] = ["at": 100.0, "status": status, "phases": [["stage": "fix", "passed": passed.count, "total": passed.count + failed.count]],
                                  "result": ["cases": cases, "language": "java", "status": status, "wallTimeMs": 10.0]]
        return try JSONDecoder().decode(CodebaseAttempt.Run.self, from: JSONSerialization.data(withJSONObject: run))
    }

    @Test func eachBugsFinishResultComesFromItsOwnTests() throws {
        var attempt = CodebaseAttempt(
            question: "q", format: .codeReading, language: .java, project: BuildProject(language: .java, files: [:], entry: "Main.java"),
            phasesOpened: ["fix"], phasesPassed: [], answers: [:], chat: [], log: Self.log, runs: [], lastRun: nil, submission: nil, seconds: 120)
        let bugs = ["h1", "h2", "h3"].map { CodebaseHeldBack.Bug(id: $0, reported: nil, what: "", tests: [$0], neverReveal: [], phase: "fix") }
        func atFinish() -> [Bool?] {
            CodebaseMeasures(attempt: attempt, phases: [], bugs: bugs, watch: [], wrongTests: [:], testPhase: [:]).bugs.map(\.atFinish)
        }
        #expect(atFinish() == [nil, nil, nil], "no Finish: nothing judged them")
        attempt.verdict = try Self.finishRun(passed: ["h1"], failed: ["h2"])
        #expect(atFinish() == [true, false, nil], "each by its own tests, in a phase that failed; h3's tests weren't there")
        attempt.verdict = try Self.finishRun(passed: [], failed: [], status: "compileError")
        #expect(atFinish() == [false, false, false], "a project that didn't run at Finish fixed nothing")
    }

    // MARK: Older attempts and big files

    @Test func anOlderCodebaseAttemptTakesItsStartFromTheQuestionAndOnlyTheAssistantsPastesAreTinted() {
        var log = Self.log
        log.append(CodebaseWorkLogLine(id: 10, at: 110_000, action: .paste(file: "Zone.java", lines: 1, reply: nil)))
        let attempt = CodebaseAttempt(
            question: "q", format: .codeReading, language: .java,
            project: BuildProject(language: .java, files: ["Zone.java": "a\nmine();\ntheirs();\n"], entry: "Zone.java"),
            phasesOpened: [], phasesPassed: [], answers: [:], chat: [], log: log, pasted: [5: "theirs();", 10: "mine();"],
            lastRun: nil, submission: nil, seconds: 120)
        let older = ProjectChanges.attempt(start: nil, project: nil, codebase: attempt, questionStart: ["Zone.java": "a\n"])
        let zone = older?.files.first
        #expect(zone?.added == 2)
        #expect(zone?.lines.filter(\.fromAssistant).map(\.text) == ["theirs();"], "a paste of their own (no reply) isn't the assistant's")
        #expect(ProjectChanges.attempt(start: nil, project: ["a": "1"], codebase: nil, questionStart: ["a": "0"]) == nil,
                "a Build attempt without its start shows no changes")
        #expect(ProjectChanges.attempt(start: ["a": "0"], project: ["a": "1"], codebase: nil, questionStart: nil)?.files.count == 1)
    }

    @Test func aFileTooBigToMatchSaysSoAndStaysOutOfTheTotals() {
        let n = 2_100
        let old = ["top"] + (0..<n).map { "old \($0)" } + ["bottom"]
        let new = ["TOP"] + (0..<n).map { "new \($0)" } + ["BOTTOM"]
        #expect(old.count * new.count > LineDiff.largest)
        let (_, matched) = LineDiff.diff(old, new)
        #expect(!matched)
        let changes = ProjectChanges(start: ["big": old.joined(separator: "\n"), "s": "1"], end: ["big": new.joined(separator: "\n"), "s": "2"])
        #expect(changes.files.first { $0.path == "big" }?.compared == false)
        #expect(changes.added == 1 && changes.removed == 1, "only the file that was compared counts")
        #expect(LineDiff.diff(["a", "b"], ["a", "c"]).matched)
    }

    @Test func filesReadFirstAreTheOpensBeforeTheFirstPrompt() {
        #expect(CodebaseWorkLogLine.readFirst(Self.log) == ["Zone.java"])
        #expect(CodebaseWorkLogLine.readFirst(Array(Self.log.dropFirst())) == [])
        #expect(CodebaseWorkLogLine.readFirst([Self.log[0]]) == nil, "no prompt, nothing to be before")
    }
}
