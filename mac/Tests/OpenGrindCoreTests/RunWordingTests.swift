import Foundation
import Testing
@testable import OpenGrindCore

/// What a run that never reached the tests is called comes from why it stopped and the language,
/// in one table, and every place that says it goes by that table.
@Suite struct RunWordingTests {
    static func stopped(_ language: CodeLanguage, _ rejected: RunResult.Rejection? = nil) -> RunResult {
        RunResult(status: .compileError, language: language, cases: [], message: "line 3: bad", wallTimeMs: 4, rejected: rejected)
            .covering(Fixtures.dossier.tests)
    }

    @Test("Each kind of language and each reason has its own words")
    func table() {
        #expect(CodeLanguage.java.kind == .compiled && CodeLanguage.cpp.kind == .compiled)
        #expect(CodeLanguage.python.kind == .script && CodeLanguage.javascript.kind == .script && CodeLanguage.sql.kind == .query)
        #expect(RunWording(language: .java).notStarted == "it did not compile")
        #expect(RunWording(language: .python).notStarted == "it did not start: an error before any test ran")
        #expect(RunWording(language: .sql).notStarted == "it was rejected before it ran")
        #expect(RunWording(language: .sql).noun == "query error" && RunWording(language: .sql).messageLabel == "SQLite")
        for language in CodeLanguage.allCases {
            #expect(RunWording(language: language, rejected: .project).noun == "project not accepted")
            #expect(RunWording(language: language, rejected: .empty).notStarted == "it had nothing to run")
        }
        // No two kinds share a phrase.
        let all = [RunWording(language: .java), RunWording(language: .python), RunWording(language: .sql),
                   RunWording(language: .java, rejected: .project), RunWording(language: .sql, rejected: .empty)]
        #expect(Set(all.map(\.verb)).count == all.count && Set(all.map(\.headline)).count == all.count)
    }

    @Test("An app task's failed test reads as the framework's message, with no expected value")
    func appTestReadsAsItsMessage() {
        let failed = CaseResult(testID: "books-the-next-slot", passed: false, visible: true, args: [], expected: .null, actual: nil,
                                error: "AssertionError: Status expected:<201> but was:<409>", outcome: .wrong)
        let run = RunResult(status: .failed, language: .java, cases: [failed], wallTimeMs: 4)
        #expect(failed.onlyMessage == "AssertionError: Status expected:<201> but was:<409>")
        #expect(run.summary == "0/1 tests passed; failing: books-the-next-slot (AssertionError: Status expected:<201> but was:<409>)")
        // A crash on a test that expects null keeps its expected value.
        let crashed = CaseResult(testID: "empty-list", passed: false, visible: true, args: [.array([])], expected: .null, actual: nil,
                                 error: "NameError: x", outcome: .error)
        #expect(crashed.onlyMessage == nil)
        #expect(RunResult(status: .failed, language: .python, cases: [crashed], wallTimeMs: 4).summary
                == "0/1 tests passed; failing: empty-list (expected null got NameError: x)")
    }

    @Test("Every reader of a stopped run uses the table", arguments: [CodeLanguage.java, .python, .sql])
    func everyReader(language: CodeLanguage) throws {
        let run = Self.stopped(language)
        let words = RunWording(run)
        #expect(run.summary == "\(words.headline): line 3: bad")
        #expect(InterviewEngine.shortSummary(run) == words.noun)
        #expect(TalkerTurnState.outcome(run) == words.verb)
        var facts = PhaseFacts(phase: .testing, elapsed: 600, total: 2700, phaseStartedAt: 500, plan: .standard45,
                               timeLimits: TimeLimitSettings())
        facts.lastRun = run
        #expect(PhaseGuards.runState(facts) == "their last run \(words.verb)")

        let brief = RunBrief(run, tests: Fixtures.dossier.tests, in: Fixtures.dossier)
        #expect(brief.tally(in: language) == words.notStarted)
        let check = QuietCheck(at: 60, language: language, stage: nil, brief: brief)
        let lines = QuietCheckNote(check: check, ofCurrentCode: true, examples: []).lines()
        #expect(lines[0].hasSuffix("\(words.notStarted)."))
        #expect(lines.contains("  \(words.messageLabel): line 3: bad"))
        #expect(FactSheet.describe(check, switched: false) == words.notStarted)
    }

    @Test("A SQL run that never ran reads as a query's, never as a compiler's")
    func sqlReadsAsAQuery() {
        let run = Self.stopped(.sql)
        let brief = RunBrief(run, in: Fixtures.dossier)
        let note = QuietCheckNote(check: QuietCheck(at: 1, language: .sql, stage: nil, brief: brief), ofCurrentCode: true, examples: [])
        let text = note.lines().joined(separator: "\n") + run.summary + InterviewEngine.shortSummary(run)
        #expect(text.contains("query") && !text.lowercased().contains("compil"))
    }

    @Test("A project the app refused, and an empty query, are not the language's errors")
    func rejectionsAreTheirOwn() {
        #expect(Self.stopped(.java, .project).summary.hasPrefix("Project not accepted:"))
        #expect(RunBrief(Self.stopped(.sql, .empty), in: Fixtures.dossier).tally(in: .sql) == "it had nothing to run")
    }
}
