import Foundation
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Formatting")
struct FormatTests {
    @Test func clockShowsMinutesAndSecondsAndNeverGoesNegative() {
        #expect(Format.clock(0) == "0:00")
        #expect(Format.clock(59.9) == "0:59")
        #expect(Format.clock(600) == "10:00")
        #expect(Format.clock(45 * 60) == "45:00")
        #expect(Format.clock(3725) == "1:02:05")
        #expect(Format.clock(-3) == "0:00")
    }

    @Test func durationsReadAsWords() {
        #expect(Format.duration(40) == "40 s")
        #expect(Format.duration(12 * 60 + 20) == "12 min")
        #expect(Format.duration(3600) == "1 h")
        #expect(Format.duration(3900) == "1 h 5 min")
    }

    @Test func latencyCostAndTitles() {
        #expect(Format.latency(0.64) == "640 ms")
        #expect(Format.latency(1.244) == "1.24 s")
        #expect(Format.cost(0.0421) == "$0.042")
        #expect(Format.cost(1.372) == "$1.37")
    }
}

@Suite("Launch options")
struct LaunchOptionsTests {
    @Test func parsesTheHiddenArguments() {
        let options = LaunchOptions.parse(["/x/OpenGrind", "--demo", "--data-root=/tmp/opengrind-demo", "--demo-problem=coin-change"])
        #expect(options.demo)
        #expect(options.dataRoot?.path == "/tmp/opengrind-demo")
        #expect(options.demoProblemID == "coin-change")
        #expect(options.resolvedDataRoot?.path == "/tmp/opengrind-demo")
        #expect(options.problems.isEmpty)
    }

    /// AppKit takes a bare argument as a file to open, and the app then starts without a window,
    /// so a value must be attached with "=".
    @Test func aSeparateValueIsRefusedWithAReason() {
        let options = LaunchOptions.parse(["/x/OpenGrind", "--demo", "--data-root", "/tmp/x", "--demo-problem"])
        #expect(options.dataRoot == nil)
        #expect(options.demoProblemID == nil)
        #expect(options.problems.count == 2)
        #expect(options.problems.first?.contains("--data-root=") == true)
    }

    @Test func ignoresAppKitsOwnArguments() {
        let options = LaunchOptions.parse(["/x/OpenGrind", "-NSDocumentRevisionsDebugMode", "YES", "--onboarding", "--unknown=1"])
        #expect(!options.demo)
        #expect(options.forceOnboarding)
        #expect(options.problems.isEmpty)
        #expect(options.resolvedDataRoot == nil, "no demo, no root: the standard location")
    }

    @Test func appearanceIsLightOrDark() {
        #expect(LaunchOptions.parse(["/x/OpenGrind", "--appearance=light"]).appearance == .light)
        let wrong = LaunchOptions.parse(["/x/OpenGrind", "--appearance=blue"])
        #expect(wrong.appearance == nil)
        #expect(wrong.problems.count == 1)
    }

    @Test func theDemoGetsItsOwnDataRoot() {
        let options = LaunchOptions.parse(["/x/OpenGrind", "--demo"])
        #expect(options.resolvedDataRoot?.lastPathComponent == "OpenGrindDemo")
    }
}

@Suite("Library filters")
struct LibraryFiltersTests {
    static func utc(_ year: Int, _ month: Int, _ day: Int) -> Date {
        DateComponents(calendar: Calendar(identifier: .gregorian), timeZone: TimeZone(identifier: "UTC"), year: year, month: month, day: day).date!
    }

    static let now = utc(2026, 11, 15)

    /// Asked 3 times: twice at Google (October and last March), once at Acme (August).
    static let evidence = QuestionEvidence(total: 3, last: utc(2026, 10, 20), months: ["2026-10": 1, "2026-08": 1, "2026-03": 1], companies: [
        "google": .init(n: 2, last: utc(2026, 10, 20), months: ["2026-10": 1, "2026-03": 1]),
        "acme": .init(n: 1, last: utc(2026, 8, 3), months: ["2026-08": 1]),
    ])

    @Test func theModeFilterKeepsQuestionsThatHaveTheRoom() {
        func entry(_ modes: [String]) -> CatalogEntry {
            CatalogEntry(id: "q", title: "Q", difficulty: .easy, topics: ["arrays/scanning"],
                         modes: CatalogEntry.modes(from: modes))
        }
        let core = entry(["practice"]), learnOnly = entry(["practice", "learn"]), full = entry(["practice", "learn", "interview"])
        #expect([core, learnOnly, full].map(LibraryFilters.ModeFilter.any.matches) == [true, true, true])
        #expect([core, learnOnly, full].map(LibraryFilters.ModeFilter.learn.matches) == [false, true, true])
        #expect([core, learnOnly, full].map(LibraryFilters.ModeFilter.interview.matches) == [false, false, true])
        #expect([core, learnOnly, full].map(LibraryFilters.ModeFilter.both.matches) == [false, false, true])
        var filters = LibraryFilters()
        #expect(!filters.isFiltering)
        filters.modes = .learn
        #expect(filters.isFiltering)
    }

    @Test func mapsOntoTheCatalogFilter() {
        var filters = LibraryFilters()
        #expect(!filters.isFiltering)
        #expect(filters.problemFilter == ProblemFilter())
        filters.difficulties = [.medium, .hard]
        filters.search = "rain"
        #expect(filters.isFiltering)
        #expect(filters.problemFilter == ProblemFilter(difficulties: [.medium, .hard], search: "rain"))
        // The rest needs evidence and progress, so it isn't the catalog's to apply.
        filters.company = "google"
        filters.askedWithin = .days90
        filters.topic = "graphs"
        filters.status = .solved
        filters.list = "blind-75"
        #expect(filters.problemFilter == ProblemFilter(difficulties: [.medium, .hard], search: "rain"))
        for change in [
            { (f: inout LibraryFilters) in f.company = "google" }, { $0.askedWithin = .ever }, { $0.topic = "graphs" },
            { $0.status = .attempted }, { $0.list = "mine" },
        ] as [(inout LibraryFilters) -> Void] {
            var one = LibraryFilters()
            change(&one)
            #expect(one.isFiltering)
        }
        var counting = LibraryFilters()
        counting.countWindow = .days30
        counting.sort = .title
        #expect(!counting.isFiltering, "what the Times column counts and the order aren't filters")
    }

    @Test func noCompanyOrWindowLetsEverythingThrough() {
        let filters = LibraryFilters()
        #expect(filters.matchesEvidence(Self.evidence, now: Self.now))
        #expect(filters.matchesEvidence(nil, now: Self.now), "a question with no evidence yet still lists")
    }

    @Test func aWindowAloneNeedsTheQuestionAskedWithinIt() {
        var filters = LibraryFilters()
        filters.askedWithin = .days30
        #expect(filters.matchesEvidence(Self.evidence, now: Self.now))
        #expect(!filters.matchesEvidence(Self.evidence, now: Self.utc(2027, 1, 10)))
        filters.askedWithin = .ever
        #expect(filters.matchesEvidence(Self.evidence, now: Self.utc(2030, 1, 1)))
        #expect(!filters.matchesEvidence(nil, now: Self.now), "never asked, so not within any window")
        #expect(!filters.matchesEvidence(QuestionEvidence(total: 0, last: nil, months: [:], companies: [:]), now: Self.now))
    }

    @Test func aCompanyNeedsThatCompanyToHaveAskedIt() {
        var filters = LibraryFilters()
        filters.company = "google"
        #expect(filters.matchesEvidence(Self.evidence, now: Self.now))
        filters.company = "netflix"
        #expect(!filters.matchesEvidence(Self.evidence, now: Self.now))
        #expect(!filters.matchesEvidence(nil, now: Self.now))
    }

    @Test func aCompanyAndAWindowCountOnlyThatCompanysAsks() {
        var filters = LibraryFilters()
        filters.company = "acme"
        filters.askedWithin = .days30
        #expect(!filters.matchesEvidence(Self.evidence, now: Self.now), "Acme asked it in August; Google's October ask doesn't count")
        filters.askedWithin = .days90
        #expect(!filters.matchesEvidence(Self.evidence, now: Self.now), "August is outside September to November")
        filters.askedWithin = .months6
        #expect(filters.matchesEvidence(Self.evidence, now: Self.now))
        filters.company = "google"
        filters.askedWithin = .days30
        #expect(filters.matchesEvidence(Self.evidence, now: Self.now))
        filters.askedWithin = .months6
        #expect(filters.matchesEvidence(Self.evidence, now: Self.utc(2027, 3, 1)), "October is within six months of March")
        #expect(!filters.matchesEvidence(Self.evidence, now: Self.utc(2027, 5, 1)))
        filters.askedWithin = .ever
        #expect(filters.matchesEvidence(Self.evidence, now: Self.utc(2030, 1, 1)))
    }

    @Test func describesWhatRandomPicksFrom() {
        var filters = LibraryFilters()
        let name: (String) -> String = { $0 == "google" ? "Google" : $0 }
        #expect(filters.randomScope(companyName: name) == "Any question")
        filters.difficulties = [.hard, .medium]
        filters.company = "google"
        #expect(filters.randomScope(companyName: name) == "Medium or Hard, asked at Google")
        filters.difficulties = [.easy, .medium, .hard]
        #expect(filters.randomScope(companyName: name) == "asked at Google", "all three difficulties is no filter")
        filters.difficulties = [.easy]
        filters.askedWithin = .days90
        #expect(filters.randomScope(companyName: name) == "Easy, asked at Google in the last 90 days")
        filters.askedWithin = .ever
        #expect(filters.randomScope(companyName: name) == "Easy, asked at Google")
        filters.company = nil
        #expect(filters.randomScope(companyName: name) == "Easy", "asked ever, anywhere, is no filter")
        filters.askedWithin = .months6
        filters.status = .notStarted
        #expect(filters.randomScope(companyName: name) == "Easy, asked in the last 6 months, not started")
        filters.difficulties = []
        filters.askedWithin = nil
        filters.status = .solved
        #expect(filters.randomScope(companyName: name) == "done before")
        filters.status = .attempted
        filters.search = "rain"
        #expect(filters.randomScope(companyName: name) == "tried", "the search is in the field already")
    }

    @Test func statusFilters() {
        #expect(LibraryFilters.StatusFilter.allCases.allSatisfy { $0.matches(.none) == ($0 == .any || $0 == .notStarted) })
        #expect(LibraryFilters.StatusFilter.solved.matches(.solved) && LibraryFilters.StatusFilter.solved.matches(.solvedWithHelp))
        #expect(!LibraryFilters.StatusFilter.solved.matches(.attempted))
        #expect(LibraryFilters.StatusFilter.attempted.title == "Tried" && QuestionStatus.attempted.title == "Tried", "the agreed word")
        #expect(LibraryFilters.StatusFilter.attempted.matches(.attempted) && !LibraryFilters.StatusFilter.attempted.matches(.solved))
        #expect(LibraryFilters.StatusFilter.any.matches(.solvedWithHelp))
    }
}

@Suite("Interview room presentation")
struct RoomPresentationTests {
    @Test func theClockTurnsAmberAtTenMinutesAndRedAtFive() {
        #expect(ClockTone(remaining: 45 * 60) == .normal)
        #expect(ClockTone(remaining: 600.5) == .normal)
        #expect(ClockTone(remaining: 600) == .warning)
        #expect(ClockTone(remaining: 300.5) == .warning)
        #expect(ClockTone(remaining: 300) == .critical)
        #expect(ClockTone(remaining: 0) == .critical)
    }

    private func line(_ speaker: Speaker, _ text: String, start: TimeInterval, end: TimeInterval?) -> TranscriptEntry {
        TranscriptEntry(speaker: speaker, text: text, start: start, end: end)
    }

    @Test func aLineOnTheCaptionIsNotAlsoInTheTranscript() {
        let question = TranscriptEntry(speaker: .interviewer, text: "Walk me through it.", start: 10, end: 13)
        let answer = TranscriptEntry(speaker: .candidate, text: "Sure.", start: 14, end: 15)
        let up = Captions.current(transcript: [question], interviewer: .listening, elapsed: 14)
        #expect(Captions.transcript([question], caption: up).isEmpty, "a finished line, inside its linger")
        let gone = Captions.current(transcript: [question], interviewer: .listening, elapsed: 13 + Captions.linger + 1)
        #expect(Captions.transcript([question], caption: gone) == [question], "once the caption has gone it reads in the transcript")
        #expect(Captions.transcript([question], caption: nil) == [question], "captions off")
        #expect(Captions.transcript([question, answer], caption: nil) == [question, answer], "an answer clears the caption")
        let run = TranscriptEntry(speaker: .event, text: "[ran the tests: 2/2 passed]", start: 14, end: 14)
        let during = Captions.current(transcript: [question, run], interviewer: .listening, elapsed: 14)
        #expect(during == question, "a test run doesn't take the caption down")
        #expect(Captions.transcript([question, run], caption: during) == [run], "the line isn't said twice when a run lands after it")
        #expect(Captions.transcript([question, run], caption: nil) == [question, run], "and it reads in its place once the caption has gone")
    }

    @Test func captionsFollowTheInterviewersCurrentLine() {
        let question = line(.interviewer, "What's the first approach?", start: 10, end: 13)
        #expect(Captions.current(transcript: [], interviewer: .listening, elapsed: 0) == nil)
        // Speaking: shown even before it has an end.
        let speaking = line(.interviewer, "Okay. So", start: 20, end: nil)
        #expect(Captions.current(transcript: [question, speaking], interviewer: .speaking, elapsed: 21) == speaking)
        // Finished: lingers, then goes.
        #expect(Captions.current(transcript: [question], interviewer: .listening, elapsed: 13 + Captions.linger) == question)
        #expect(Captions.current(transcript: [question], interviewer: .listening, elapsed: 13 + Captions.linger + 0.1) == nil)
        // Cleared as soon as the candidate answers.
        let answer = line(.candidate, "Two pointers.", start: 14, end: 16)
        #expect(Captions.current(transcript: [question, answer], interviewer: .thinking, elapsed: 16) == nil)
        // Test-run events don't clear it.
        let event = line(.event, "[candidate ran the tests]", start: 13.5, end: 13.5)
        #expect(Captions.current(transcript: [question, event], interviewer: .listening, elapsed: 14) == question)
        // An empty line is no caption.
        let empty = line(.interviewer, "  ", start: 30, end: nil)
        #expect(Captions.current(transcript: [question, empty], interviewer: .speaking, elapsed: 30) == nil)
    }

    @Test("The results panel is there when there are cases to show or a run to report")
    func resultsStripHasNews() {
        #expect(!ResultsStrip(summary: nil, isRunning: false).hasNews, "with no cases, before the first run, Run says all there is to say")
        #expect(ResultsStrip(summary: nil, isRunning: false, cases: [TestCaseInput(fields: [CaseField(name: "n", value: "1")])]).hasNews,
                "the Tests tab shows the examples before any run")
        #expect(ResultsStrip(summary: nil, isRunning: true).hasNews)
        let passed = RunSummary(AppFixtures.run([("ex1", true, true)], status: .passed))
        #expect(ResultsStrip(summary: passed, isRunning: false).hasNews)
        #expect(ResultsStrip(summary: nil, isRunning: false, ranIn: .java, current: .python).hasNews, "the last run was in another language")
        #expect(!ResultsStrip(summary: nil, isRunning: false, ranIn: .python, current: .python).hasNews)
        // A Build room's notice, and classic's line that its tests don't count, show before any run.
        #expect(ResultsStrip(summary: nil, isRunning: false, notice: "Nothing more to open.").hasNews)
        #expect(ResultsStrip(summary: nil, isRunning: false, idleLine: "Try your code if you like.").hasNews)
    }

    @Test func runSummarySplitsVisibleAndHiddenTests() {
        let failed = RunSummary(AppFixtures.run(
            [("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false), ("h3", true, false)],
            status: .failed))
        #expect(failed.headline == "3 of 5 tests passed")
        #expect(failed.tone == .failure)
        #expect(failed.visible.map(\.testID) == ["ex1", "ex2"])
        #expect(failed.hiddenPassed == 2 && failed.hiddenTotal == 3)
        #expect(failed.hiddenSummary == "Hidden tests: 2 of 3 passed")

        let passed = RunSummary(AppFixtures.run([("ex1", true, true), ("h1", true, false)], status: .passed))
        #expect(passed.headline == "All 2 tests passed")
        #expect(passed.tone == .success)

        let compile = RunSummary(AppFixtures.run([], status: .compileError, message: "line 3: expected ':'\n"))
        #expect(compile.headline == "Error before running", "a script is not compiled")
        #expect(compile.message == "line 3: expected ':'\n")
        #expect(compile.hiddenSummary == nil)

        let blank = RunSummary(AppFixtures.run([], status: .runtimeError, message: "  \n"))
        #expect(blank.message == nil, "an empty message isn't shown")
        #expect(RunSummary(AppFixtures.run([], status: .timeout)).headline == "Timed out after 1.50 s")
        #expect(RunSummary(AppFixtures.run([], status: .unavailable)).tone == .neutral)
    }

    @Test func latencyStagesLayEndToEnd() {
        var turn = TurnLatency(trigger: "candidateTurn")
        turn.speechEndedAt = 10.0
        turn.pauseDetectedAt = 10.2
        turn.endOfTurnAt = 10.5
        turn.requestSentAt = 10.5
        turn.firstTokenAt = 10.9
        turn.firstAudioAt = 11.1
        let bars = LatencyBar.bars(for: turn)
        #expect(bars.map(\.name) == ["pause detected", "end of turn", "request sent", "first token", "first audio"])
        #expect(abs(bars[0].start) < 1e-9)
        #expect(abs(bars[1].start - 0.2) < 1e-9)
        #expect(abs(bars[3].start - 0.5) < 1e-9 && abs(bars[3].duration - 0.4) < 1e-9)
        let end = bars.last.map { $0.start + $0.duration } ?? 0
        #expect(abs(end - (turn.total ?? 0)) < 1e-9, "the waterfall spans the turn's total")
    }

    @Test func setupKeepsTheLanguageOnlyIfItCanRun() {
        #expect(SetupModel.resolvedLanguage(preferred: .java, installed: nil) == .java, "unknown yet: keep it")
        #expect(SetupModel.resolvedLanguage(preferred: .java, installed: [.python, .cpp]) == .python)
        #expect(SetupModel.resolvedLanguage(preferred: .cpp, installed: [.python, .cpp]) == .cpp)
        #expect(SetupModel.resolvedLanguage(preferred: .java, installed: []) == .java, "nothing installed: nothing better")
    }

    @Test func toolchainReportListsEveryLanguage() {
        let report = ToolchainReport(toolchains: [Toolchain(language: .python, version: "Python 3.14.7", executable: "/usr/bin/python3")])
        #expect(report.rows.map(\.language) == CodeLanguage.programming)
        #expect(report.installed == [.python])
        #expect(report.missing == [.cpp, .java, .javascript])
        #expect(report.rows[0].detail == "Python 3.14.7")
        #expect(report.rows[0].installCommand == nil)
        #expect(report.rows[2].installCommand == "brew install openjdk")
    }

    @Test func microphoneLevelIsOnADecibelScaleWithSlowRelease() {
        #expect(MicrophoneLevelMeter.normalizedLevel(rms: 0) == 0)
        #expect(MicrophoneLevelMeter.normalizedLevel(rms: 0.001) < 1e-6, "−60 dBFS is silence")
        #expect(MicrophoneLevelMeter.normalizedLevel(rms: 1) == 1)
        let speech = MicrophoneLevelMeter.normalizedLevel(rms: 0.03)  // about −30 dBFS
        #expect(speech > 0.5 && speech < 0.75)
        #expect(MicrophoneLevelMeter.smoothed(previous: 0.2, new: 0.9) == 0.9, "attack is immediate")
        #expect(abs(MicrophoneLevelMeter.smoothed(previous: 0.9, new: 0) - 0.72) < 1e-9, "release decays")
    }
}

@Suite("Printed output")
struct PrintedOutputTests {
    private func test(_ id: String, passed: Bool = true, visible: Bool = true, stdout: String = "") -> CaseResult {
        CaseResult(testID: id, passed: passed, visible: visible, args: [], expected: .int(1), actual: .int(1), stdout: stdout)
    }

    @Test func examplesAreNumberedByPositionAndAHiddenFailureIsNamedPlainly() {
        let result = RunResult(status: .failed, language: .python, cases: [
            test("a"), test("b", stdout: "two\n"), test("h1", visible: false, stdout: "private"),
            test("h2", passed: false, visible: false, stdout: "why"),
        ], wallTimeMs: 1)
        #expect(RunSummary(result).printed == [.init(label: "Example 2", text: "two"), .init(label: "Hidden test", text: "why")])
    }

    @Test func aRunThatPrintedNothingHasNoSection() {
        #expect(RunSummary(RunResult(status: .passed, language: .python, cases: [test("a")], wallTimeMs: 1)).printed.isEmpty)
    }
}

/// A run that never reached the tests has every test not run, and the room shows it exactly as it
/// showed a run with no cases: no rows, no ticks, and a headline in the language's own words.
@Suite("A run that never reached the tests")
struct NotRunPresentationTests {
    static let tests = (1...4).map { TestCase(id: $0 == 1 ? "ex1" : "h\($0)", args: [1], expected: 1, visible: $0 == 1) }

    @Test("Every test not run shows no rows and no ticks", arguments: [RunResult.Status.compileError, .unavailable, .internalError])
    func nothingShown(status: RunResult.Status) {
        let run = RunResult(status: status, language: .java, cases: [], message: "x", wallTimeMs: 1).covering(Self.tests)
        #expect(run.cases.count == 4)
        let summary = RunSummary(run)
        #expect(summary.visible.isEmpty && summary.hiddenTicks.isEmpty && summary.hiddenTotal == 0 && summary.firstFailure == nil)
        #expect(summary.hiddenSummary == nil && summary.examplesCount == nil)
    }

    @Test("The headline follows the language and why it stopped")
    func headlineByLanguage() {
        func headline(_ language: CodeLanguage, _ rejected: RunResult.Rejection? = nil) -> String {
            RunSummary(RunResult(status: .compileError, language: language, cases: [], wallTimeMs: 1, rejected: rejected).covering(Self.tests)).headline
        }
        #expect(headline(.java) == "Compile error" && headline(.cpp) == "Compile error")
        #expect(headline(.python) == "Error before running" && headline(.javascript) == "Error before running")
        #expect(headline(.sql) == "Query error")
        #expect(headline(.java, .project) == "Project not accepted" && headline(.sql, .empty) == "Nothing to run")
    }
}
