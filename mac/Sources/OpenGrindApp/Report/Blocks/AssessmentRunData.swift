import Foundation
import OpenGrindCore
import OpenGrindSession

/// An online assessment's page as figures: each part's tests at Submit, the time it used of its minutes, what it ran in and what didn't
/// pass, and the run's tests across both parts as a count. No score of the run: nothing real to base one on.
///
///     let data = AssessmentRunData.make(part1: entry1, part2: entry2, attempt: directory2.readCodebase(), reviewed: report != nil)
struct AssessmentRunData: Equatable {
    /// Tests passed of tests run.
    struct Count: Equatable {
        var passed: Int
        var total: Int
    }

    /// A run of the part, minutes into it: its tests passed of those it ran, and whether it is the one judged (Submit).
    struct Mark: Equatable {
        var minute: Double
        var passed: Int
        var total: Int
        var submit = false
    }

    struct Part: Equatable {
        /// 1 (the coding question) or 2 (the app task).
        var number: Int
        /// The part's session id; nil for a part never started.
        var id: String?
        var title: String
        /// The tests at Submit; nil when nothing judged them.
        var tests: Count?
        var examples: Count?
        var hidden: Count?
        /// Whole minutes used, at least 1; nil for a part never started.
        var minutesUsed: Int?
        var minutesAllowed: Int
        var language: String?
        /// Part 2's phases opened; nil for part 1.
        var phasesOpened: Int?
        /// Part 2's review of how the assistant was used is written; nil for part 1.
        var reviewed: Bool?
        /// Every run of the part, the judged one marked.
        var marks: [Mark] = []
        /// What didn't pass, a line each; empty when every test passed.
        var missed: [String] = []

        /// "Coding" or "App task".
        var kind: String { number == 1 ? "Coding" : "App task" }
        var started: Bool { id != nil }

        /// The line under the figures: the language, examples and hidden tests apart, and part 2's phases and review.
        var detail: String {
            var parts: [String] = []
            if let language { parts.append(language) }
            if let examples, examples.total > 0 { parts.append("examples \(examples.passed)/\(examples.total)") }
            if let hidden, hidden.total > 0 { parts.append("hidden \(hidden.passed)/\(hidden.total)") }
            if let phasesOpened { parts.append("\(phasesOpened) phase\(phasesOpened == 1 ? "" : "s") opened") }
            if let reviewed { parts.append(reviewed ? "reviewed" : "not reviewed yet") }
            return parts.isEmpty ? "Not started" : parts.joined(separator: " · ")
        }
    }

    var parts: [Part]
    var date: Date?
    var difficulty: Difficulty?

    /// The run's own title, as History's row names it.
    static let title = "Coding, then App task"

    /// Both parts' minutes.
    var allowedMinutes: Int { parts.reduce(0) { $0 + $1.minutesAllowed } }

    /// The tests of the judged parts, added up.
    var tests: Count? {
        let judged = parts.compactMap(\.tests)
        guard !judged.isEmpty else { return nil }
        return Count(passed: judged.reduce(0) { $0 + $1.passed }, total: judged.reduce(0) { $0 + $1.total })
    }

    /// The big figure: "22 of 30", or "No tests judged".
    var headline: String {
        guard let tests else { return "No tests judged" }
        return "\(tests.passed) of \(tests.total)"
    }

    /// What the figure counts, and what a part without one lacked.
    var line: String {
        let judged = parts.filter { $0.tests != nil }
        guard judged.count < parts.count else { return "tests passed across both parts." }
        let unjudged = parts.filter { $0.tests == nil }.map { part in
            part.started ? "Part \(part.number) wasn't submitted, so nothing in it was judged." : "Part \(part.number) was never started."
        }
        guard let only = judged.first else { return unjudged.joined(separator: " ") }
        return (["tests passed in part \(only.number)."] + unjudged).joined(separator: " ")
    }

    /// The header's facts: "2 parts", the minutes allowed, and the assistant in part 2.
    var facts: [String] { ["2 parts", "\(allowedMinutes) min allowed", "With AI on part 2"] }

    /// Where each part starts on the run's timeline, in minutes: part 1 at 0, part 2 where part 1's minutes end.
    var offsets: [Double] {
        var at = 0.0
        return parts.map { part in
            defer { at += Double(part.minutesAllowed) }
            return at
        }
    }
}

extension AssessmentRunData {
    /// The page's figures from the run's two parts (either nil when never reached), part 2's `codebase.json` and whether its review
    /// (`codebase-report.json`) is written.
    static func make(part1: SessionHistoryEntry?, part2: SessionHistoryEntry?, attempt: CodebaseAttempt?, reviewed: Bool) -> AssessmentRunData {
        AssessmentRunData(
            parts: [coding(part1), app(part2, attempt: attempt, reviewed: reviewed)],
            date: (part1 ?? part2)?.date, difficulty: (part1 ?? part2)?.problem.difficulty)
    }

    private static func minutes(_ entry: SessionHistoryEntry?, default fallback: Double) -> Int {
        Int((entry?.record.run?.minutes ?? fallback).rounded())
    }

    private static func used(_ practice: PracticeOutcome?) -> Int? {
        practice.map { max(1, Int(($0.timeTaken / 60).rounded())) }
    }

    private static func coding(_ entry: SessionHistoryEntry?) -> Part {
        var part = Part(number: 1, id: entry?.id, title: entry?.problem.title ?? "Not started", minutesAllowed: minutes(entry, default: AssessmentRunPick.codingMinutes))
        guard let entry else {
            part.missed = ["Not started."]
            return part
        }
        let practice = entry.practice
        part.minutesUsed = used(practice)
        part.language = entry.language.displayName
        let tally = practice?.finalTally
        part.marks = (practice?.runLog ?? []).map { Mark(minute: $0.at / 60, passed: $0.passed, total: $0.total, submit: $0 == tally) }
        if let tally, !part.marks.contains(where: \.submit) {
            part.marks.append(Mark(minute: tally.at / 60, passed: tally.passed, total: tally.total, submit: true))
        }
        guard let tally else {
            part.missed = ["The tests never ran on it, so nothing was judged."]
            return part
        }
        part.tests = Count(passed: tally.passed, total: tally.total)
        part.examples = Count(passed: tally.examplesPassed, total: tally.examplesTotal)
        part.hidden = Count(passed: tally.hiddenPassed, total: tally.hiddenTotal)
        part.missed = missedLine(examples: part.examples, hidden: part.hidden).map { [$0] } ?? []
        return part
    }

    private static func app(_ entry: SessionHistoryEntry?, attempt: CodebaseAttempt?, reviewed: Bool) -> Part {
        var part = Part(number: 2, id: entry?.id, title: entry?.problem.title ?? "Not started", minutesAllowed: minutes(entry, default: AssessmentRunPick.appMinutes))
        guard let entry else {
            part.missed = ["Not started."]
            return part
        }
        let practice = entry.practice
        part.minutesUsed = used(practice)
        part.language = (attempt?.language ?? entry.language).displayName
        part.phasesOpened = attempt.map { $0.phasesOpened.count }
        part.reviewed = reviewed
        part.marks = (attempt?.log ?? []).compactMap { line in
            guard case .run(_, let passed, let of) = line.action else { return nil }
            return Mark(minute: Double(line.at) / 60_000, passed: passed, total: of)
        }
        let tally = practice?.finalTally
        if let tally {
            let at = attempt?.submission?.at ?? tally.at
            part.marks.append(Mark(minute: at / 60, passed: tally.passed, total: tally.total, submit: true))
        }
        guard let tally else {
            part.missed = ["Not submitted, so nothing was judged."]
            return part
        }
        part.tests = Count(passed: tally.passed, total: tally.total)
        part.examples = Count(passed: tally.examplesPassed, total: tally.examplesTotal)
        part.hidden = Count(passed: tally.hiddenPassed, total: tally.hiddenTotal)
        if let judged = attempt?.submission, !judged.status.ranTests {
            part.missed = ["The project didn't run, so every test counts as failed."]
        } else if let outcomes = attempt?.submission?.outcomes, !outcomes.isEmpty {
            // Per phase, as counts: a hidden test's id names the edge it checks, so none is named.
            part.missed = outcomes.filter { !$0.passed }.map { outcome in
                let total = outcome.examples.total + outcome.hidden.total + outcome.large.total
                let passed = outcome.examples.passed + outcome.hidden.passed + outcome.large.passed
                let why = outcome.failed.map { $0.isEmpty ? "" : " (\($0.text))" } ?? ""
                return "\(outcome.title): \(total - passed) of \(total) tests didn't pass\(why)."
            }
        } else {
            part.missed = missedLine(examples: part.examples, hidden: part.hidden).map { [$0] } ?? []
        }
        return part
    }

    /// "Didn't pass: 1 of 3 examples, 4 of 13 hidden tests."; nil when every test passed.
    static func missedLine(examples: Count?, hidden: Count?) -> String? {
        var parts: [String] = []
        if let examples, examples.passed < examples.total {
            parts.append("\(examples.total - examples.passed) of \(examples.total) example\(examples.total == 1 ? "" : "s")")
        }
        if let hidden, hidden.passed < hidden.total {
            parts.append("\(hidden.total - hidden.passed) of \(hidden.total) hidden test\(hidden.total == 1 ? "" : "s")")
        }
        return parts.isEmpty ? nil : "Didn't pass: " + parts.joined(separator: ", ") + "."
    }
}
