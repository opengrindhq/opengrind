import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// What a question's page reads from History: only its own rows, newest first, and what each row says under its date.
@Suite("Question attempts")
struct QuestionAttemptsTests {
    private static func entry(_ id: String, question: String, kind: SessionKind, practice: PracticeOutcome? = nil) -> SessionHistoryEntry {
        var record = SessionRecord(
            sessionID: UUID(), startedAt: Date(), problem: SessionProblem(id: question, title: question, difficulty: .easy),
            isRandom: false, language: .python, durationMinutes: 30, strictness: .standard, mode: .text, interviewerName: "Sam",
            candidateName: nil, settings: OpenGrindSettings(), voiceUsed: nil)
        record.kind = kind
        return SessionHistoryEntry(id: id, directory: URL(filePath: "/tmp/\(id)"), record: record, outcome: nil, practice: practice)
    }

    private static func practice(minutes: Double, hints: Int, solutionShown: Bool) -> PracticeOutcome {
        PracticeOutcome(
            endedAt: Date(), timeTaken: minutes * 60, timerUsed: true, targetMinutes: 30, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0,
            finalCode: "", hintsRevealed: (0..<hints).map { PracticeHint(level: $0 + 1, text: "hint", at: 30) }, solutionShown: solutionShown,
            solutionShownAt: nil, continuedFrom: nil)
    }

    @Test func onlyTheQuestionsOwnRowsInHistorysOrder() {
        let history = [
            Self.entry("c", question: "two-sum", kind: .interview),
            Self.entry("b", question: "two-sum", kind: .help),
            Self.entry("x", question: "valid-anagram", kind: .practice),
            Self.entry("a", question: "two-sum", kind: .learn),
        ]
        #expect(QuestionAttempts.rows(history, question: "two-sum").map(\.id) == ["c", "a"], "a help session has no row of its own")
        #expect(QuestionAttempts.rows(history, question: "lru-cache").isEmpty)
    }

    @Test func aPracticeSaysItsTimeItsHelpAndItsLanguage() {
        let plain = Self.entry("a", question: "two-sum", kind: .practice, practice: Self.practice(minutes: 12, hints: 0, solutionShown: false))
        #expect(QuestionAttempts.details(plain) == "12 of 30 min · Python 3")
        let helped = Self.entry("b", question: "two-sum", kind: .practice, practice: Self.practice(minutes: 20, hints: 2, solutionShown: true))
        #expect(QuestionAttempts.details(helped) == "20 of 30 min · 2 hints · solution shown · Python 3")
        let one = Self.entry("c", question: "two-sum", kind: .practice, practice: Self.practice(minutes: 5, hints: 1, solutionShown: false))
        #expect(QuestionAttempts.details(one) == "5 of 30 min · 1 hint · Python 3")
    }

    @Test func aSessionThatNeverFinishedSaysOnlyItsLanguage() {
        #expect(QuestionAttempts.details(Self.entry("a", question: "two-sum", kind: .interview)) == "Python 3")
    }
}
