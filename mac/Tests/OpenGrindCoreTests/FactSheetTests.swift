import Foundation
import Testing
@testable import OpenGrindCore

/// The report's fact sheet: bugs worked out from quiet checks and their own runs.
@Suite struct FactSheetTests {
    /// A run where the named tests pass and the rest of `tests` fail; "e*" tests are visible examples.
    static func run(_ passing: Set<String>, tests: [String] = ["e1", "h1", "h2"], language: CodeLanguage = .python,
                    status: RunResult.Status? = nil, error: String? = nil, message: String? = nil) -> RunResult {
        let cases = tests.enumerated().map { i, id in
            CaseResult(testID: id, passed: passing.contains(id), visible: id.hasPrefix("e"), args: [.int(Int64(i + 1))],
                       expected: true, actual: error == nil ? .bool(passing.contains(id)) : nil,
                       error: passing.contains(id) ? nil : error)
        }
        return RunResult(status: status ?? (passing.count == tests.count ? .passed : .failed), language: language, cases: cases,
                         message: message, wallTimeMs: 30)
    }

    static func quiet(_ at: TimeInterval, _ result: RunResult, final: Bool? = nil) -> QuietCheck {
        QuietCheck(at: at, final: final, language: result.language, stage: nil, brief: RunBrief(result, in: Fixtures.dossier))
    }

    static func input(runs: [(TimeInterval, RunResult)] = [], quiet: [QuietCheck]?, switches: [LanguageSwitch]? = nil,
                      finalCode: String = "x") -> ReportInput {
        ReportInput(
            config: InterviewConfig(dossier: Fixtures.dossier, language: .python), transcript: [],
            codeTimeline: [CodeSnapshot(at: 0, code: finalCode)],
            testRuns: runs.map { TestRunRecord(at: $0.0, code: finalCode, result: $0.1) }, evidence: [], finalNotebook: nil,
            phaseTimeline: [], hintLevelGiven: 0, endReason: .userEnded, elapsed: 600, languageSwitches: switches, quietChecks: quiet)
    }

    @Test func aBugAppearsAndGoes() {
        // Their run includes h1, which passes; a later quiet check has it failing; a still later one passing.
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1", "h1"]))], quiet: [
            Self.quiet(200, Self.run(["e1"])), Self.quiet(300, Self.run(["e1", "h1"])),
        ]))
        let bug = try! #require(sheet.bugs.first { $0.tests == ["h1"] })
        #expect(bug.appearedAt == 200 && bug.wentAt == 300 && bug.regression)
        #expect(bug.smallest?.testID == "h1")
        #expect(bug.theirRuns == 0)
        let text = sheet.lines().joined(separator: "\n")
        #expect(text.contains("h1 (hidden): appeared at 3:20 (it had passed before), went at 5:00."))
        #expect(text.contains("happened while they were writing, not a bug they found and fixed"))
    }

    @Test func testsFailingTogetherAreOneBug() {
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1", "h1", "h2"]))], quiet: [
            Self.quiet(200, Self.run(["e1"])), Self.quiet(300, Self.run(["e1", "h1", "h2"])),
        ]))
        #expect(sheet.bugs.count == 1)
        #expect(sheet.bugs.first?.tests == ["h1", "h2"])
    }

    @Test func theirOwnRunThatShowedItIsNamed() {
        // h2 fails in a run of theirs that shows h1 (the first hidden failure): h2 was only a count.
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1"])), (400, Self.run(["e1", "h1", "h2"]))], quiet: []))
        let h1 = try! #require(sheet.bugs.first { $0.tests.contains("h1") })
        #expect(h1.shownToThemAt == 100 && h1.wentAt == 400 && !h1.regression)
        #expect(h1.tests == ["h1", "h2"], "they appeared and went together")
        let lines = FactSheet(Self.input(runs: [(100, Self.run(["e1", "h1"])), (200, Self.run(["e1", "h1"], tests: ["e1", "h1"])),
                                                (300, Self.run(["e1", "h1", "h2"]))], quiet: [])).lines().joined(separator: "\n")
        #expect(lines.contains("showed them this failure with its input"))
    }

    @Test func aHiddenFailureThatWasNotFirstWasNotShown() {
        // At 100, h1 and h2 fail; the room showed h1 in full, h2 only as a tick.
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1"])), (200, Self.run(["e1", "h2"])), (300, Self.run(["e1", "h1", "h2"]))],
                                         quiet: []))
        let h2 = try! #require(sheet.bugs.first { $0.tests == ["h2"] })
        #expect(h2.shownToThemAt == nil && h2.countedForThemAt == 100 && h2.wentAt == 200)
        let h1 = try! #require(sheet.bugs.first { $0.tests == ["h1"] })
        #expect(h1.shownToThemAt == 100 && h1.wentAt == 300)
        #expect(sheet.lines().joined(separator: "\n").contains("showed it only as a failing count (first at 1:40), never with its input"))
    }

    @Test func aHiddenFailurePastTheSmallestTenIsStillHidden() {
        let tests = (1...10).map { "e\($0)" } + ["h1", "h2", "h3"]
        let sheet = FactSheet(Self.input(runs: [(100, Self.run([], tests: tests))], quiet: []))
        let bug = try! #require(sheet.bugs.first)
        #expect(bug.hidden == ["h1", "h2", "h3"])
        #expect(sheet.lines().joined(separator: "\n").contains("e9, h1 (hidden), h2 (hidden), h3 (hidden)"))
    }

    /// Two tests in one bug with inputs of the same size: the earlier test is named, every time.
    @Test func theSmallestInputOfATieIsFixed() {
        let input = Self.input(runs: [(100, Self.run(["e1", "h1", "h2"]))], quiet: [Self.quiet(200, Self.run(["e1"]))])
        let first = FactSheet(input).lines()
        for _ in 0..<40 {
            let sheet = FactSheet(input)
            #expect(sheet.bugs.first?.smallest?.testID == "h1")
            #expect(sheet.lines() == first)
        }
    }

    @Test func compileErrorsCarryNoBugInformation() {
        let broken = RunResult(status: .compileError, language: .python, cases: [], message: "SyntaxError", wallTimeMs: 5)
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1", "h1", "h2"]))], quiet: [
            Self.quiet(200, broken), Self.quiet(300, Self.run(["e1", "h1", "h2"])),
        ]))
        #expect(sheet.bugs.isEmpty)
        #expect(sheet.lines().contains("- 3:20: it did not start: an error before any test ran"), "a script is not compiled")
    }

    @Test func aLoadErrorCarriesNoBugInformation() {
        let load = Self.run([], status: .runtimeError, error: "NameError: x", message: "NameError: x")
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1", "h1", "h2"]))], quiet: [
            Self.quiet(200, load), Self.quiet(300, Self.run(["e1", "h1", "h2"])),
        ]))
        #expect(sheet.bugs.isEmpty)
    }

    /// The first checks of half-written code fail everything; that is not a bug that appeared and went.
    @Test func unfinishedCodeIsNotABug() {
        let sheet = FactSheet(Self.input(quiet: [
            Self.quiet(100, Self.run([])), Self.quiet(200, Self.run(["e1"])), Self.quiet(300, Self.run(["e1", "h1", "h2"])),
        ]))
        #expect(sheet.bugs.isEmpty)
        #expect(sheet.lines().contains { $0.hasPrefix("When each test first passed: e1 3:20, h1 5:00, h2 5:00") })
    }

    /// A Build stage just opened: its tests fail until the new methods exist. Not armed, so not a bug.
    @Test func aNewStagesMissingMethodsAreNotABug() {
        let stage1 = ["e1", "h1"], both = ["e1", "h1", "s2"]
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(Set(stage1), tests: stage1))], quiet: [
            Self.quiet(200, Self.run(Set(stage1), tests: both)), Self.quiet(300, Self.run(Set(both), tests: both)),
        ]))
        #expect(sheet.bugs.isEmpty)
    }

    @Test func aRegressionIsMarked() {
        let sheet = FactSheet(Self.input(quiet: [
            Self.quiet(100, Self.run(["e1", "h1", "h2"])), Self.quiet(200, Self.run(["e1", "h2"])),
        ]))
        let bug = try! #require(sheet.bugs.first)
        #expect(bug.regression && bug.wentAt == nil)
        #expect(sheet.lines().joined(separator: "\n").contains("still failing at the end"))
    }

    @Test func aLanguageSwitchIsNotAFix() {
        let sheet = FactSheet(Self.input(runs: [(100, Self.run(["e1"]))], quiet: [
            Self.quiet(300, Self.run(["e1", "h1", "h2"], language: .java)),
        ], switches: [LanguageSwitch(at: 200, from: .python, to: .java)]))
        let bug = try! #require(sheet.bugs.first)
        #expect(bug.language == .python && bug.wentAt == nil && bug.leftAtSwitch == 200)
        #expect(sheet.lines().joined(separator: "\n").contains("still failing when they switched language at 3:20; not fixed, left behind."))
    }

    @Test func unchangedChecksCollapse() {
        let sheet = FactSheet(Self.input(quiet: [
            Self.quiet(100, Self.run(["e1"])), Self.quiet(200, Self.run(["e1"])), Self.quiet(300, Self.run(["e1"])),
            Self.quiet(400, Self.run(["e1", "h1"])),
        ]))
        #expect(sheet.checks.count == 2 && sheet.checks[0].count == 3)
        #expect(sheet.lines().contains("- 1:40–5:00: 1 of 3 passed (failing h1, h2), the same each time (3 checks)"))
    }

    @Test func theFinalRunIsTheFinalCheck() {
        let theirs = Self.run(["e1", "h1"])
        let sheet = FactSheet(Self.input(runs: [(500, theirs)], quiet: [
            Self.quiet(200, Self.run(["e1"])),
            QuietCheck(at: 600, final: true, fromTheirRun: true, language: .python, stage: nil, brief: RunBrief(theirs, in: Fixtures.dossier)),
        ]))
        #expect(sheet.finalRun?.at == 600 && sheet.finalAlsoTheirRunAt == 500)
        #expect(sheet.checks.count == 1, "the final check is not listed among the others")
        let text = sheet.lines().joined(separator: "\n")
        #expect(text.contains("Final run, on the code as it stood at the end (10:00): 2 of 3 passed (failing h2)."))
        #expect(text.contains("Their own last run, at 8:20, ran this same code."))
        #expect(FactSheet(Self.input(quiet: [])).lines().contains { $0.hasPrefix("Final run: none was recorded") })
        #expect(FactSheet(Self.input(quiet: [])).lines().contains { $0.hasPrefix("- None: their code never stayed unchanged") })
    }

    /// Older inputs, Learn, design, and interviews with checks off render exactly as before.
    @Test func anOldInputRendersNoSection() throws {
        let old = Self.input(runs: [(100, Self.run(["e1"]))], quiet: nil)
        #expect(FactSheet(old).lines().isEmpty)
        let text = ReportGenerator.renderSession(old)
        #expect(!text.contains("Facts worked out by code"))
        var withChecks = old
        withChecks.quietChecks = []
        let longer = ReportGenerator.renderSession(withChecks)
        let section = FactSheet(withChecks).lines().joined(separator: "\n")
        #expect(longer.contains("## Test runs\n- 1:40: 1/3 tests passed"))
        let after = try #require(longer.range(of: section)).upperBound
        #expect(longer[after...].hasPrefix("\n\n## Observations"), "right after the test runs")
        #expect(longer.replacingOccurrences(of: "\n" + section, with: "") == text, "and nothing else changes")
    }
}
