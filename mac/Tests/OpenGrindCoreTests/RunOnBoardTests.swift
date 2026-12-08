import Foundation
import Testing
@testable import OpenGrindCore

/// Running a solution on the board, the app's side that needs no page: the reader's run and step, the one step a
/// reply, the typed-number rule with the run line given, the session sheet's runs line, the report's run and members, the stored
/// runs at open. The host's part, which needs an engine, is in CueTimingTests.swift. Nothing here names a question: the facts
/// come from the conformance sheets and the runs are written for the test.
@Suite struct RunOnBoardTests {
    /// This client's verbs for a session that records nothing: run and step, and no try.
    static var withRun: [String] { ClientInfo.unrecordedVerbs }

    static func lesson(said: [String] = [], counts: CueCounts = CueCounts()) -> CueNow {
        CueNow(room: .lesson, has: CueReaderTests.everything, can: withRun, said: said, counts: counts)
    }

    // MARK: - The reader

    @Test func runAndStepAreReadAsTheFormatSaysAndKeepEmptyArgs() {
        for cue in ["run s", "run s on t", "run monotonic-stack on example-1", "step", "step 3", "step back", "step end"] {
            let read = CueReader.read("BOARD \(cue)", now: Self.lesson())
            #expect(read.drops.isEmpty && read.tag?.cues.map(\.text) == [cue], "\(cue): \(read.drops)")
            #expect(read.tag?.cues.first?.args.isEmpty == true, "\(cue) has no args (board.schema.json cue)")
        }
        // The forms the format does not give.
        for cue in ["run", "run s on", "run s t", "step forward", "step 3 4", "step -1", "step back 2"] {
            let read = CueReader.read("BOARD \(cue)", now: Self.lesson())
            #expect(read.tag == nil && read.drops.map(\.code) == [.badFormat], "\(cue)")
        }
    }

    /// A client without the verbs (client 1) reads them as newer-format, so the sheet never offers them.
    @Test func aClientWithoutRunAndStepDropsThemAsNewer() {
        let now = CueNow(room: .lesson, has: CueReaderTests.everything, can: ClientInfo.current.verbs.filter { $0 != "run" && $0 != "step" })
        #expect(CueReader.read("BOARD run s; step", now: now).drops.map(\.code) == [.newerFormat, .newerFormat])
    }

    /// An interview has no right to either, whatever the client performs. A debrief, which no room opens yet, keeps the rights the
    /// format gives it, and with no tests there is nothing to run in either.
    @Test func anInterviewHasNoRunAndNoStep() {
        let now = CueNow(room: .interview, has: CueReaderTests.everything, can: Self.withRun)
        let read = CueReader.read("BOARD run s; step", now: now)
        #expect(read.tag == nil && read.drops.map(\.code) == [.noRight, .noRight])
        let debrief = CueNow(room: .debrief, has: CueReaderTests.everything, can: Self.withRun)
        #expect(CueReader.read("BOARD run s; step", now: debrief).drops.isEmpty)
        let noTests = CueNow(room: .lesson, has: BoardHas(), can: Self.withRun)
        #expect(CueReader.read("BOARD run s; step", now: noTests).drops.map(\.code) == [.noRight, .noRight])
        #expect(CueReader.rights(room: .lesson, has: CueReaderTests.everything).isSuperset(of: ["run", "step"]))
        #expect(CueReader.rights(room: .interview, has: CueReaderTests.everything).isDisjoint(with: ["run", "step"]))
    }

    /// tag.checks too-many: a second step with no number, back or end in a reply is dropped, in one tag and across tags; the first
    /// is kept, a numbered, back or end step is never counted, and a dropped step counts toward nothing.
    @Test func aSecondPlainStepInAReplyIsDroppedAndTold() {
        let one = CueReader.read("BOARD step; step", now: Self.lesson())
        #expect(one.tag?.cues.map(\.text) == ["step"])
        #expect(one.drops.map(\.code) == [.tooMany] && one.drops.map(\.cue) == ["step"])
        #expect(one.drops[0].hint.contains("one step a reply"), "\(one.drops[0].hint)")
        #expect(one.counts == CueCounts(cues: 1, points: 0, steps: 1), "the dropped step counted toward nothing")

        // Across the tags of one reply: pass the counts on, as the host does.
        let again = CueReader.read("BOARD step", now: Self.lesson(counts: one.counts))
        #expect(again.tag == nil && again.drops.map(\.code) == [.tooMany])
        #expect(again.counts == one.counts)

        // Numbered, back and end steps are not the one-a-reply step.
        let others = CueReader.read("BOARD step 4; step back; step end; step; step 2", now: Self.lesson())
        #expect(others.drops.isEmpty)
        #expect(others.tag?.cues.map(\.text) == ["step 4", "step back", "step end", "step", "step 2"])
        #expect(others.counts == CueCounts(cues: 5, points: 0, steps: 1))
        #expect(CueReader.read("BOARD step", now: Self.lesson(counts: others.counts)).drops.map(\.code) == [.tooMany])
        #expect(CueReader.read("BOARD step 1; step end", now: Self.lesson(counts: others.counts)).drops.isEmpty)
    }

    /// A step comes after a run in the same reply, and a plain step first then a run is fine: only plain steps are counted.
    @Test func aRunAndOneStepShareAReply() {
        let read = CueReader.read("BOARD run s on t; step; step back", now: Self.lesson())
        #expect(read.drops.isEmpty && read.tag?.cues.count == 3)
        #expect(read.counts.steps == 1)
    }

    /// The count of steps is left out of the JSON when 0 (board.schema.json counts) and read as 0 when missing.
    @Test func stepsAreLeftOutOfTheCountsWhenZero() throws {
        let zero = try JSONEncoder().encode(CueCounts(cues: 2, points: 1))
        #expect(try JSONSerialization.jsonObject(with: zero) as? [String: Int] == ["cues": 2, "points": 1])
        let some = try JSONEncoder().encode(CueCounts(cues: 2, points: 1, steps: 1))
        #expect(try JSONSerialization.jsonObject(with: some) as? [String: Int] == ["cues": 2, "points": 1, "steps": 1])
        #expect(try JSONDecoder().decode(CueCounts.self, from: Data(#"{"cues": 1, "points": 0}"#.utf8)).steps == 0)
        #expect(try JSONDecoder().decode(CueCounts.self, from: Data(#"{"cues": 1, "points": 0, "steps": 1}"#.utf8)).steps == 1)
    }

    /// tag.checks typed-number: a number in a callout's words that only the run line holds is given when the host passes the line
    /// in `said`, now and next alike; a number it does not hold is still refused.
    @Test func theRunLineGivesNumbersToTheWords() {
        let line = "Run s on t: step 2 of 5, a pass of a loop each. Now: stack [1], i 1. This step: i 1, t 52. Next: i 2, t 49."
        let cue = #"BOARD callout f:a "waits 49 now""#
        #expect(CueReader.read(cue, now: Self.lesson()).drops.map(\.code) == [.typedNumber])
        #expect(CueReader.read(cue, now: Self.lesson(said: [line])).drops.isEmpty, "the next step's value")
        #expect(CueReader.read(#"BOARD callout f:a "waits 52 now""#, now: Self.lesson(said: [line])).drops.isEmpty, "this step's value")
        #expect(CueReader.read(#"BOARD callout f:a "waits 50 now""#, now: Self.lesson(said: [line])).drops.map(\.code) == [.typedNumber])
    }

    /// reading.notRun: the code exists, reads from and writes to its string, and counts as a cue read to its address.
    @Test func notRunIsADropCode() throws {
        let drop = Drop(cue: "try a = 3 3", code: .notRun, hint: "no Python here")
        #expect(Drop.Code(rawValue: "not-run") == .notRun)
        #expect(drop.aimedAfterReading)
        let back = try JSONDecoder().decode(Drop.self, from: JSONEncoder().encode(drop))
        #expect(back == drop)
        #expect(String(decoding: try JSONEncoder().encode(drop), as: UTF8.self).contains("\"not-run\""))
    }

    // MARK: - The report

    /// The report as the page's schema gives it: the run, and a scene's members.
    @Test func theReportReadsTheRunAndTheMembers() throws {
        let json = """
        {"through": 3, "focus": "monotonic-stack", "text": "On the board, oldest first:",
         "figures": [{"id": "monotonic-stack", "form": "scene", "title": "monotonic-stack", "made": "code",
                      "members": ["temperatures", "stack", "answer", "variables"], "groups": [], "marks": []},
                     {"id": "f", "form": "row", "title": "f", "made": "menu", "groups": [], "marks": []}],
         "run": {"solution": "monotonic-stack", "test": "example-1", "step": 2, "last": 5, "text": "Run monotonic-stack on example-1: step 2 of 5."}}
        """
        let report = try JSONDecoder().decode(BoardReport.self, from: Data(json.utf8))
        #expect(report.figures[0].members == ["temperatures", "stack", "answer", "variables"] && report.figures[1].members == nil)
        #expect(report.run == BoardReport.Run(solution: "monotonic-stack", test: "example-1", step: 2, last: 5,
                                              text: "Run monotonic-stack on example-1: step 2 of 5."))
        // A page that reports no run or members still reads.
        let plain = try JSONDecoder().decode(BoardReport.self, from: Data(#"{"through": 0, "text": "", "figures": []}"#.utf8))
        #expect(plain.run == nil)
    }

    /// A step changes the report only in the run line, and the model must hear it: `told` follows it.
    @Test func aStepChangesWhatTheModelWasTold() {
        let a = BoardReport(through: 4, text: "board", run: .init(solution: "s", test: "t", step: 1, last: 3, text: "step 1"))
        var b = a
        b.run?.text = "step 2"
        #expect(a.told != b.told)
        #expect(BoardReport(through: 4, text: "board").told == "4\nboard")
    }

    // MARK: - The stored runs at open

    @Test func theRunsGoToAPageInALessonAndNotInAnInterview() throws {
        let run: JSONValue = ["solution": "s", "test": "t", "args": ["a": 1], "expected": 2, "walk": ["steps": "loop", "loop": 0],
                              "trace": ["format": 1, "solution": "s", "test": "t", "frames": []]]
        let board = BoardData(facts: ["has": ["tests": true]], runs: [run])
        func body(_ room: BoardRoom) throws -> [String: Any] {
            try #require(try JSONSerialization.jsonObject(with: JSONEncoder().encode(BoardRequest.open(id: "o", room: room, board: board))) as? [String: Any])
        }
        #expect((try body(.lesson)["runs"] as? [[String: Any]])?.count == 1)
        #expect(try body(.debrief)["runs"] != nil)
        #expect(try body(.interview)["runs"] == nil, "an interview holds no run")
        let none = try JSONSerialization.jsonObject(with: JSONEncoder().encode(BoardRequest.open(id: "o", room: .lesson, board: BoardData(facts: [:])))) as? [String: Any]
        #expect(none?["runs"] == nil, "left out when the page has none")
    }

    /// The page's `board.runs` is read whole and written back whole, so a session saved with it plays the same; a board with
    /// none saves the bytes it did.
    @Test func boardDataKeepsItsRuns() throws {
        let json = #"{"format": 1, "facts": {}, "runs": [{"solution": "s", "test": "t", "extra": [1, 2]}]}"#
        let data = try JSONDecoder().decode(BoardData.self, from: Data(json.utf8))
        #expect(data.runs.count == 1)
        #expect(try JSONDecoder().decode(BoardData.self, from: JSONEncoder().encode(data)) == data)
        let plain = try JSONEncoder().encode(BoardData(facts: [:]))
        #expect(String(decoding: plain, as: UTF8.self).contains("runs") == false)
        #expect(try JSONDecoder().decode(BoardData.self, from: Data(#"{"format": 1, "facts": {}}"#.utf8)).runs.isEmpty)
    }

    // MARK: - The session sheet

    /// A question's facts from the conformance sheets that has tests, and what it names, as the base of the sheet tests.
    static func baseFacts() throws -> JSONValue {
        for file in try CueConformanceTests.files(in: "sheets") {
            let facts = try CueConformanceTests.value(try #require(try CueConformanceTests.json(file)["facts"]))
            if CueRights.has(facts: facts).tests, (facts["tests"]?.arrayValue ?? []).count >= 2,
               (facts["params"]?.arrayValue ?? []).contains(where: { $0["passed"]?.boolValue == true }) {
                return with(facts, runs: nil)   // the sheets' facts hold their recorded runs; each test gives its own
            }
        }
        Issue.record("no conformance sheet has tests")
        throw CancellationError()
    }

    static func with(_ facts: JSONValue, runs: [JSONValue]?) -> JSONValue {
        guard case .object(var object) = facts else { return facts }
        object["runs"] = runs.map { .array($0) }
        return .object(object)
    }

    static let runs: [JSONValue] = [
        ["solution": "monotonic-stack", "test": "example-1", "steps": 5, "by": "loop", "shows": ["temperatures", "stack", "answer", "variables"]],
        ["solution": "scan-ahead", "test": "example-1", "steps": 7, "by": "call", "fn": "depth", "shows": ["a", "b"]],
        ["solution": "next-day-only", "test": "next-day-trap", "steps": 3, "by": "loop", "shows": ["x"], "wrong": true],
    ]

    static func text(_ facts: JSONValue, room: BoardRoom = .lesson, verbs: [String]? = nil) -> String {
        SessionSheet(facts: SheetFacts(json: facts), room: room, verbs: verbs ?? withRun).text
    }

    /// sheet.json session.runs, run, runWrong, byLoop and byCall, build.names and build.facts: the runs line names every run the
    /// facts list, a wrong idea says so, and run's worked line names the first run.
    @Test func theRunsLineAndTheWorkedLinesComeFromTheFacts() throws {
        let text = Self.text(Self.with(try Self.baseFacts(), runs: Self.runs))
        let line = "- Runs, for run and step, each with its steps, what one step is and the figures it shows: "
            + "monotonic-stack on example-1, 5 steps, a pass of a loop each (temperatures, stack, answer, variables); "
            + "scan-ahead on example-1, 7 steps, a call of depth each (a, b); "
            + "next-day-only on next-day-trap, 3 steps, a pass of a loop each (x), a wrong idea.\n"
        #expect(text.contains(line), "\(text)")
        #expect(text.contains("\n[BOARD run monotonic-stack on example-1]\n[BOARD step]\n"), "\(text)")
        #expect(!text.contains("Solutions, for run") && !text.contains("Wrong ideas, each a solution"))
        let verbs = try #require(text.split(separator: "\n").first { $0.hasPrefix("Verbs that work here") })
        #expect(verbs.contains("see, put, run, step, "), "\(verbs)")
        #expect(text.contains("\n- Tests the statement shows, for run: example-1"), "the tests line follows the runs line, naming only run: a session that records nothing has no try")
    }

    /// build.runs: every run is named while the line holds them (runsBudget), each solution's first run first.
    @Test func everyRunIsNamedWithinTheBudget() throws {
        let many = (0..<6).map { i -> JSONValue in ["solution": .string("s\(i)"), "test": "t", "steps": 3, "by": "loop", "shows": ["a"]] }
        let text = Self.text(Self.with(try Self.baseFacts(), runs: many))
        #expect(text.contains("s3 on t, 3 steps") && text.contains("s5 on t, 3 steps"))
        #expect(text.contains("[BOARD run s0 on t]"))
    }

    /// build.verbs: with no run in the facts (none, or an empty list) run and step are left out of the verbs, the names and the
    /// worked lines, though the caller passes them and the question has tests; nothing else changes, and the solutions and
    /// wrong-ideas lines are gone with the verb they went with.
    @Test func factsWithNoRunsLeaveOutRunAndStep() throws {
        let base = try Self.baseFacts()
        let plain = Self.text(base, verbs: Self.withRun.filter { $0 != "run" && $0 != "step" })
        for facts in [base, Self.with(base, runs: nil), Self.with(base, runs: [])] {
            let text = Self.text(facts)
            let verbs = try #require(text.split(separator: "\n").first { $0.hasPrefix("Verbs that work here") })
            #expect(!verbs.contains("run") && !verbs.contains("step"), "\(verbs)")
            #expect(!text.contains("[BOARD run ") && !text.contains("[BOARD step]") && !text.contains("Runs, for run"))
            #expect(!text.contains("Solutions, for run") && !text.contains("Wrong ideas, each"))
            #expect(text == plain, "the same sheet as a client with neither verb")
        }
    }

    /// An interview has no right to run and step, so its sheet names none though the facts list runs.
    @Test func anInterviewSheetNeverNamesARun() throws {
        let text = Self.text(Self.with(try Self.baseFacts(), runs: Self.runs), room: .interview)
        #expect(!text.contains("Runs, for run") && !text.contains("[BOARD run ") && !text.contains("[BOARD step]"), "\(text)")
    }

    /// Every worked line of a sheet that lists runs is kept whole by the reader of a client that performs them.
    @Test func theWorkedRunAndStepAreReadWhole() throws {
        let facts = Self.with(try Self.baseFacts(), runs: Self.runs)
        let sheet = SessionSheet(facts: SheetFacts(json: facts), room: .lesson, verbs: Self.withRun)
        #expect(sheet.workedLines["run"] == "run monotonic-stack on example-1" && sheet.workedLines["step"] == "step")
        for verb in ["run", "step"] {
            let read = CueReader.read("BOARD \(try #require(sheet.workedLines[verb]))", now: Self.lesson())
            #expect(read.drops.isEmpty && read.tag?.cues.count == 1, "\(verb)")
        }
    }
}
