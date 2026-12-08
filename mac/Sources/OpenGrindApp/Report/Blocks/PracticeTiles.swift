import Foundation
import OpenGrindCore
import OpenGrindSession

/// One of a practice attempt's four figures: what it counts, the number or word, and a short line under it.
struct PracticeTile: Equatable {
    enum Tone: Equatable { case plain, good, bad }
    var label: String
    var value: String
    var detail: String
    /// The detail's colour: good for quicker than last time, bad for slower.
    var tone: Tone = .plain
    /// The value is words ("Not opened"), drawn smaller than a number.
    var isWords = false
}

/// What a practice attempt's page says at the top: Solved or Not solved with its tests, then four figures (the time, the runs to
/// green, the hints, the solution). Only facts the attempt kept.
enum PracticeTiles {
    /// The attempt passed every test, hidden ones included: the rule a question's status uses (`QuestionStatus.of`).
    static func solved(_ practice: PracticeOutcome) -> Bool { practice.finalTally?.passedEveryTest == true }

    /// "Solved" or "Not solved".
    static func headline(_ practice: PracticeOutcome) -> String { solved(practice) ? "Solved" : "Not solved" }

    /// The tests under the headline: "22 of 22 tests · examples 3/3 · hidden 19/19"; an attempt whose hidden tests never ran says so.
    /// A Codebase project, whose phases are judged, gives its number of `tasks`: "2 of 3 tasks passed".
    static func testsLine(_ practice: PracticeOutcome, tasks: Int? = nil) -> String {
        if let tasks, tasks > 0 { return "\(practice.phasesPassed?.count ?? 0) of \(tasks) tasks passed" }
        if let final = practice.finalTally { return "\(final.passed) of \(final.total) tests · " + PracticeFacts.testsDetail(practice) }
        if let run = practice.examplesOnlyTally { return "Examples \(run.examplesPassed) of \(run.examplesTotal) · hidden tests never ran" }
        return "The tests never ran"
    }

    /// "6 min", "40 s": a moment of the attempt, said as time since its start.
    static func at(_ seconds: TimeInterval) -> String { "at \(Format.duration(seconds))" }

    /// The four figures. `past` is the question's solves before this attempt (`SolveMoment.pastSolves`, earlier ones only); `hintsTotal`
    /// is how many hints the question has, when its dossier was read.
    static func tiles(_ practice: PracticeOutcome, past: [PastSolve], hintsTotal: Int?) -> [PracticeTile] {
        [time(practice, past: past), runs(practice), hints(practice, total: hintsTotal), solution(practice)]
    }

    /// Time to solve, against the last solve: "▼ 7 min vs last time". A Build attempt, and one not solved, has its time taken: a Build
    /// log's runs can't tell the stage that solved it (`SolveMoment.solveSeconds`).
    static func time(_ practice: PracticeOutcome, past: [PastSolve]) -> PracticeTile {
        let planned = "of \(Int(practice.targetMinutes)) min"
        guard practice.buildFormat == nil, solved(practice), let seconds = SolveMoment.solveSeconds(practice) else {
            return PracticeTile(label: "Time taken", value: Format.duration(practice.timeTaken), detail: planned)
        }
        guard let delta = SolveMoment.delta(seconds: seconds, past: past) else {
            return PracticeTile(label: "Time to solve", value: Format.duration(seconds), detail: past.isEmpty ? "first solve" : planned)
        }
        if abs(delta) < 30 { return PracticeTile(label: "Time to solve", value: Format.duration(seconds), detail: "same as last time") }
        let words = Format.duration(abs(delta))
        return delta < 0
            ? PracticeTile(label: "Time to solve", value: Format.duration(seconds), detail: "▼ \(words) vs last time", tone: .good)
            : PracticeTile(label: "Time to solve", value: Format.duration(seconds), detail: "▲ \(words) vs last time", tone: .bad)
    }

    /// The runs until every test passed, and how the first one went: "4", "first 1/3 at 6 min".
    static func runs(_ practice: PracticeOutcome) -> PracticeTile {
        let log = practice.runLog ?? []
        // Runs to green only for a solved attempt: one that went green and then broke is Not solved.
        if practice.buildFormat == nil, solved(practice), let index = log.firstIndex(where: \.passedEveryTest) {
            let first = log[0]
            let detail = index == 0 ? "green on the first run"
                : first.total == 0 ? "first run didn't compile" : "first \(first.passed)/\(first.total) \(at(first.at))"
            return PracticeTile(label: "Runs to green", value: "\(index + 1)", detail: detail)
        }
        if let best = log.max(by: { $0.passed < $1.passed }) {
            // A Build attempt says its stages passed, when it kept them.
            let detail = practice.buildFormat != nil ? practice.stagesPassed.flatMap { $0.isEmpty ? nil : Format.count($0.count, "stage") + " passed" } : nil
            return PracticeTile(label: "Runs", value: "\(log.count)", detail: detail ?? (best.total == 0 ? "never compiled" : "best \(best.passed)/\(best.total)"))
        }
        let count = practice.runs + practice.submits
        return PracticeTile(label: "Runs", value: "\(count)", detail: count == 0 ? "never run" : "their times weren't kept")
    }

    /// The hints asked for, of how many the question has, and when: "1", "of 3 · at 14 min".
    static func hints(_ practice: PracticeOutcome, total: Int?) -> PracticeTile {
        let shown = practice.hintsRevealed
        var parts = total.map { ["of \($0)"] } ?? []
        if !shown.isEmpty {
            parts.append("at " + shown.prefix(3).map { Format.duration($0.at) }.joined(separator: ", ") + (shown.count > 3 ? "…" : ""))
        } else if total == nil {
            parts.append("none asked")
        }
        return PracticeTile(label: "Hints", value: "\(shown.count)", detail: parts.joined(separator: " · "))
    }

    /// Whether the solution was opened, and when.
    static func solution(_ practice: PracticeOutcome) -> PracticeTile {
        if practice.solutionShown {
            return PracticeTile(label: "Solution", value: "Opened", detail: practice.solutionShownAt.map(at) ?? "", isWords: true)
        }
        let own = solved(practice) && practice.hintsRevealed.isEmpty && !practice.hadHelp
        return PracticeTile(label: "Solution", value: "Not opened", detail: own ? "solved on your own" : "", isWords: true)
    }

    /// The question's solves before this attempt ended: what "vs last time" compares with. A later solve isn't "last time" for an old
    /// attempt.
    static func pastSolves(_ history: [SessionHistoryEntry], question id: String, attempt: String, endedAt: Date,
                           mark: LocalProgress.Mark?) -> [PastSolve] {
        SolveMoment.pastSolves(history, question: id, excluding: attempt, mark: mark).filter { $0.date < endedAt }
    }
}
