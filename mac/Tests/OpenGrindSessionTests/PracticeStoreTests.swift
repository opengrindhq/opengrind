import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

@Suite("Practice attempts on disk")
struct PracticeStoreTests {
    static func outcome(submit: Bool = true, hints: Int = 1, solution: Bool = false) -> PracticeOutcome {
        let run = RunResult(status: .failed, language: .python, cases: [
            CaseResult(testID: "ex1", passed: true, visible: true, args: [1], expected: 1, actual: 1),
            CaseResult(testID: "h1", passed: false, visible: false, args: [2], expected: 2, actual: 3),
            CaseResult(testID: "h2", passed: true, visible: false, args: [3], expected: 3, actual: 3),
        ], wallTimeMs: 12)
        return PracticeOutcome(
            endedAt: Date(timeIntervalSince1970: 1_800_001_000), timeTaken: 1_234, timerUsed: true, targetMinutes: 28,
            lastRun: PracticeRunTally(run, at: 300), lastSubmit: submit ? PracticeRunTally(run, at: 900) : nil,
            runs: 2, submits: submit ? 1 : 0, finalCode: "def f():\n    return 1\n",
            hintsRevealed: (0..<hints).map { PracticeHint(level: $0 + 1, text: "Hint \($0 + 1)", at: Double(60 * ($0 + 1))) },
            solutionShown: solution, solutionShownAt: solution ? 1_000 : nil, continuedFrom: nil)
    }

    static func record(startedAt: Date = Date(timeIntervalSince1970: 1_800_000_000)) -> SessionRecord {
        SessionRecord.practice(
            sessionID: UUID(uuidString: "3FA2C1D4-0000-4000-8000-0000000000AA")!, startedAt: startedAt,
            problem: Fixtures.dossier(), isRandom: false, language: .python, targetMinutes: 28,
            candidateName: nil, settings: OpenGrindSettings())
    }

    @Test func aSavedAttemptIsInHistoryAsPractice() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let directory = try store.savePractice(Self.record(), outcome: Self.outcome(solution: true))
        #expect(FileManager.default.fileExists(atPath: directory.practiceURL.path))
        #expect(!FileManager.default.fileExists(atPath: directory.outcomeURL.path), "no interview outcome for practice")

        let history = store.history()
        #expect(history.count == 1)
        let entry = try #require(history.first)
        #expect(entry.isPractice)
        #expect(entry.isComplete, "a saved attempt is finished, not interrupted")
        #expect(entry.duration == 1_234)
        #expect(entry.overall == nil)
        #expect(entry.practice == Self.outcome(solution: true))
        #expect(entry.record.durationMinutes == 28)

        let loaded = try store.load(id: entry.id)
        #expect(loaded.entry.practice?.solutionShown == true)
        #expect(loaded.entry.practice?.hintsRevealed.map(\.text) == ["Hint 1"])
        #expect(loaded.report == nil && loaded.reportInput == nil)
    }

    /// The decision recorded on `practicedProblemIDs`: practice counts as practised.
    @Test func practiceCountsForThePractisedFilter() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        try store.savePractice(Self.record(), outcome: Self.outcome(submit: false, hints: 0))
        #expect(store.practicedProblemIDs() == [Fixtures.dossier().id])
    }

    @Test func aRecordFromBeforePracticeReadsAsAnInterview() throws {
        let record = try SessionJSON.decode(SessionRecord.self, from: Data(OlderFilesTests.preSamplingConfig.utf8))
        #expect(record.kind == .interview)
    }

    @Test func anUnknownKindReadsAsAnInterviewInsteadOfLosingTheSettings() throws {
        var json = try JSONDecoder().decode(JSONValue.self, from: JSONEncoder().encode(OpenGrindSettings()))
        guard case .object(var root) = json, case .object(var interview)? = root["interview"] else {
            Issue.record("settings don't encode as an object")
            return
        }
        interview["kind"] = "pairProgramming"
        root["interview"] = .object(interview)
        json = .object(root)
        let settings = try SettingsStore.decode(JSONEncoder().encode(json))
        #expect(settings.interview.kind == .interview)
        var practice = OpenGrindSettings()
        practice.interview.kind = .practice
        #expect(try SettingsStore.decode(JSONEncoder().encode(practice)).interview.kind == .practice)
    }

    @Test func tallyKeepsExamplesAndHiddenApart() {
        let tally = try! #require(Self.outcome().lastSubmit)
        #expect(tally.examplesPassed == 1 && tally.examplesTotal == 1)
        #expect(tally.hiddenPassed == 1 && tally.hiddenTotal == 2)
        #expect(tally.passed == 2 && tally.total == 3)
        #expect(!tally.passedEveryTest)
    }

    /// Before 31 Oct 2026 Run checked the examples and Submit ran everything; files from then
    /// have no `runEveryTest`. History's verdict is the last Submit, else an examples-only Run.
    @Test func olderAttemptsReadByTheirSubmit() throws {
        var older = Self.outcome(submit: true)
        older.runEveryTest = nil
        #expect(older.finalTally == older.lastSubmit && older.examplesOnlyTally == nil)
        var runOnly = Self.outcome(submit: false)
        runOnly.runEveryTest = nil
        #expect(runOnly.finalTally == nil && runOnly.examplesOnlyTally == runOnly.lastRun)
        let new = Self.outcome(submit: false)
        #expect(new.runEveryTest == true)
        #expect(new.finalTally == new.lastRun && new.examplesOnlyTally == nil)
        // An older file decodes without the flag.
        var json = try JSONSerialization.jsonObject(with: SessionJSON.encode(runOnly)) as! [String: Any]
        json.removeValue(forKey: "runEveryTest")
        let decoded = try SessionJSON.decode(PracticeOutcome.self, from: JSONSerialization.data(withJSONObject: json))
        #expect(decoded.runEveryTest == nil && decoded.examplesOnlyTally != nil)
    }

    @Test func targetComesFromTheSolvingPhasesOfThePlan() {
        var dossier = Fixtures.dossier()
        dossier.timePlan = .standard45  // approach 9 + coding 18 + testing 6
        #expect(PracticeTarget.minutes(for: dossier) == 33)
        // A 90-minute plan is scaled to the 45-minute reference it should have been.
        dossier.timePlan = TimePlan(intro: 4, clarify: 8, approach: 18, coding: 36, testing: 12, followUps: 8, wrapUp: 4)
        #expect(PracticeTarget.minutes(for: dossier) == 33)
        // Kept within 10…60.
        dossier.timePlan = TimePlan(intro: 20, clarify: 20, approach: 1, coding: 1, testing: 1, followUps: 1, wrapUp: 1)
        #expect(PracticeTarget.minutes(for: dossier) == 10)
        // No plan: the difficulty.
        dossier.timePlan = TimePlan(intro: 0, clarify: 0, approach: 0, coding: 0, testing: 0, followUps: 0, wrapUp: 0)
        dossier.difficulty = .hard
        #expect(PracticeTarget.minutes(for: dossier) == 40)
    }

    @Test func aPracticeFileNeedsOnlyWhatTheAttemptIs() throws {
        var outcome = Self.outcome(solution: true)
        outcome.continuedFrom = "2026-10-30-1200-x-abcdef"
        outcome.finalLanguage = .java
        outcome.languageSwitches = [LanguageSwitch(at: 60, from: .python, to: .java)]
        try SavedFileKeysTests.check(outcome, required: [
            "endedAt", "timeTaken", "targetMinutes", "finalCode",
            "hintsRevealed[0].level", "hintsRevealed[0].text", "hintsRevealed[0].at",
            "lastRun.status", "lastRun.examplesPassed", "lastRun.examplesTotal", "lastRun.hiddenPassed",
            "lastRun.hiddenTotal", "lastRun.at",
            "lastSubmit.status", "lastSubmit.examplesPassed", "lastSubmit.examplesTotal", "lastSubmit.hiddenPassed",
            "lastSubmit.hiddenTotal", "lastSubmit.at",
            "languageSwitches[0].at", "languageSwitches[0].from", "languageSwitches[0].to",
        ]) { try SessionJSON.decode(PracticeOutcome.self, from: $0) }
    }
}
