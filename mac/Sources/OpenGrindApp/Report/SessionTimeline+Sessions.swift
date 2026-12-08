import Foundation
import OpenGrindCore
import OpenGrindSession

/// The timeline of each kind of session the app saves, from what it saved.
extension SessionTimeline {
    /// An interview: its phases against the plan, who talked when, the code changing, each run's count, the board, and the
    /// report's moments.
    static func interview(_ document: ReportDocument) -> SessionTimeline {
        let layout = PhaseTimelineLayout(
            timings: document.phaseTimings, durationMinutes: document.durationMinutes, elapsed: document.outcome?.elapsed,
            format: document.format, round: document.designRound)
        let lanes = SessionLanes(document: document)
        let bands = document.phaseTimings.compactMap { row -> Band? in
            guard let start = row.start, let actual = row.actual, actual > 0 else { return nil }
            let name = PhaseTimelineLayout.name(row.phase, document.format, document.designRound)
            let over = row.planned > 0 && actual - row.planned >= PhaseTimelineLayout.threshold * 60 ? start + row.planned : nil
            return Band(title: name, start: start, end: start + actual, overFrom: over,
                        help: "\(name) · \(PhaseTimelineLayout.whole(actual / 60)) of \(PhaseTimelineLayout.whole(row.planned / 60)) min planned · \(Format.clock(start))–\(Format.clock(start + actual))")
        }
        var rows = [talkLane(lanes, other: document.interviewerName.isEmpty ? "The interviewer" : document.interviewerName,
                             name: document.interviewerName.isEmpty ? "Interviewer" : document.interviewerName)]
        if !document.isDesign {
            rows.append(Lane(id: "code", title: "Code", style: .ticks, marks: lanes.code.map { Mark(start: $0, tone: .neutral, help: "\(Format.clock($0)) · The code changed") }))
            rows.append(Lane(id: "runs", title: "Tests", style: .chips, marks: lanes.runs.map {
                Mark(start: $0.at, tone: $0.clean ? .pass : .fail, passed: $0.passed, total: $0.total, label: $0.label,
                     help: "\(Format.clock($0.at)) · " + ($0.label.map { "The code \($0)" } ?? "Ran: \($0.passed) of \($0.total) passed"))
            }))
        }
        rows.append(boardLane(document, other: document.interviewerName.isEmpty ? "The interviewer" : document.interviewerName))
        let used = document.outcome?.elapsed ?? document.phaseTimings.compactMap(\.actual).reduce(0, +)
        // A moment the report placed past the end is put at the end: the picture, its time and the transcript then agree.
        let pins = (document.report?.timeline ?? []).enumerated().map { index, entry in
            Pin(id: "moment-\(index)", number: 0, at: used > 0 ? min(max(entry.minute * 60, 0), used) : max(entry.minute * 60, 0), topic: PhaseTimelineLayout.name(entry.phase, document.format, document.designRound), text: entry.event)
        }
        let summary = lanes.yourShare.map { "\(layout.summary) · \(said($0))" } ?? layout.summary
        return SessionTimeline(seconds: layout.scaleMinutes * 60, used: used, bands: bands, lanes: rows, pins: numbered(pins), summary: summary)
    }

    /// You and the interviewer or teacher talking, as one strip.
    private static func talkLane(_ lanes: SessionLanes, other: String, name: String) -> Lane {
        talk(you: lanes.you.map { ($0.start, $0.end) }, them: lanes.interviewer.map { ($0.start, $0.end) }, other: other, name: name)
    }

    /// The board: your settled pictures and the interviewer's or teacher's drawings, from `events.jsonl`.
    private static func boardLane(_ document: ReportDocument, other: String) -> Lane {
        let drew = document.boardChanges.map { Mark(start: $0, tone: .neutral, help: "\(Format.clock($0)) · You drew on the board") }
            + document.interviewerDrew.map { Mark(start: $0, tone: .other, help: "\(Format.clock($0)) · \(other) drew on the board") }
        return Lane(id: "board", title: "Board", style: .ticks, marks: drew.sorted { $0.start < $1.start })
    }

    /// A Learn session: its stages as bands, you and the teacher talking, the board, the code
    /// and each run, and the summary's wrong turns as pins. Learn has no plan, so the scale is the time spent.
    static func learn(_ document: ReportDocument) -> SessionTimeline {
        let stages = LearnStep.stages(document)
        let used = document.outcome?.elapsed ?? stages.last?.end ?? 0
        let teacher = document.interviewerName.isEmpty ? "The teacher" : document.interviewerName
        let lanes = SessionLanes(document: document)
        var rows = [talkLane(lanes, other: teacher, name: document.interviewerName.isEmpty ? "Teacher" : document.interviewerName),
                    boardLane(document, other: teacher)]
        if !document.isDesign {
            rows.append(Lane(id: "code", title: "Code", style: .ticks, marks: lanes.code.map { Mark(start: $0, tone: .neutral, help: "\(Format.clock($0)) · The code changed") }))
            rows.append(Lane(id: "runs", title: "Tests", style: .chips, marks: lanes.runs.map {
                Mark(start: $0.at, tone: $0.clean ? .pass : .fail, passed: $0.passed, total: $0.total, label: $0.label,
                     help: "\(Format.clock($0.at)) · " + ($0.label.map { "The code \($0)" } ?? "Ran: \($0.passed) of \($0.total) passed"))
            }))
        }
        // The wrong turns the summary dates; one placed past the end is put at the end, as an interview's moments are.
        let pins = (document.summary?.mistakes ?? []).enumerated().compactMap { index, mistake -> Pin? in
            guard let minute = mistake.minute else { return nil }
            let at = used > 0 ? min(max(minute * 60, 0), used) : max(minute * 60, 0)
            return Pin(id: LearnStep.pinID(index), number: 0, at: at, topic: LearnStep.stage(at: at, in: stages)?.title, text: mistake.mistake)
        }
        var facts = [Format.clock(used)]
        let walked = !document.lessonSteps.isEmpty
        if walked {
            let reached = Set(stages.compactMap(\.number)).count
            facts.append("\(reached) step\(reached == 1 ? "" : "s")")
        } else if !stages.isEmpty { facts.append("\(stages.count) of \(LearnStage.allCases.count) stages") }
        if !lanes.runs.isEmpty { facts.append("\(lanes.runs.count) run\(lanes.runs.count == 1 ? "" : "s")") }
        if let share = lanes.yourShare { facts.append(said(share)) }
        var timeline = SessionTimeline(
            seconds: used, used: used,
            bands: stages.map { Band(title: $0.title, start: $0.start, end: $0.end, help: "\($0.title) · \(Format.clock($0.start))–\(Format.clock($0.end))") },
            lanes: rows, pins: numbered(pins), summary: facts.joined(separator: " · "))
        timeline.bandsTitle = walked ? "Steps" : "Stages"
        return timeline
    }

    /// A practice attempt: its runs, the hints and the solution when they were opened, help joined, and language switches. No
    /// phases and no moments: practice has no plan and no report. An attempt saved before every run was kept shows its last run.
    static func practice(_ practice: PracticeOutcome, startedAt: Date, help: [SavedSession]) -> SessionTimeline {
        let end = practice.timeTaken
        let runs = practice.runLog ?? [practice.lastSubmit, practice.lastRun].compactMap { $0 }
        var lanes = [
            Lane(id: "runs", title: practice.runLog == nil ? "Last run" : "Runs", style: .chips, marks: runs.map { run in
                let label = run.status.ranTests && run.total > 0 ? nil : SessionLanes.didNotRun(run.status)
                return Mark(start: run.at, tone: run.passedEveryTest ? .pass : .fail, passed: run.passed, total: run.total, label: label,
                            help: "\(Format.clock(run.at)) · " + (label.map { "The code \($0)" } ?? "\(run.passed) of \(run.total) passed"
                                + (run.hiddenTotal > 0 ? " (hidden \(run.hiddenPassed) of \(run.hiddenTotal))" : "")))
            }),
            Lane(id: "hints", title: "Hints", style: .ticks, marks: practice.hintsRevealed.enumerated().map { index, hint in
                Mark(start: hint.at, tone: .warning, help: "\(Format.clock(hint.at)) · Hint \(index + 1) opened")
            }),
        ]
        if let at = practice.solutionShownAt {
            lanes.append(Lane(id: "solution", title: "Solution", style: .ticks, marks: [Mark(start: at, tone: .warning, help: "\(Format.clock(at)) · The solution was shown")]))
        }
        lanes.append(Lane(id: "help", title: "Help", style: .spans, marks: help.compactMap { session in
            let from = session.entry.date.timeIntervalSince(startedAt)
            guard from >= 0 else { return nil }
            let to = from + (session.entry.duration ?? 0)
            return Mark(start: from, end: to, tone: .other, help: "Help, \(Format.clock(from))–\(Format.clock(to))")
        }))
        lanes.append(Lane(id: "language", title: "Language", style: .ticks, marks: (practice.languageSwitches ?? []).map {
            Mark(start: $0.at, tone: .neutral, help: "\(Format.clock($0.at)) · Switched to \($0.to.displayName)")
        }))
        // The time against the target when the timer ran: the page has no other place for it.
        var facts = [practice.timerUsed ? "\(Format.clock(end)) of \(Int(practice.targetMinutes)) min" : Format.clock(end),
                     "\(practice.runs) run\(practice.runs == 1 ? "" : "s")"]
        if !practice.hintsRevealed.isEmpty { facts.append("\(practice.hintsRevealed.count) hint\(practice.hintsRevealed.count == 1 ? "" : "s")") }
        if practice.solutionShown { facts.append("solution shown") }
        if !help.isEmpty { facts.append("with help") }
        return SessionTimeline(seconds: end, used: end, bands: [], lanes: lanes, pins: [], summary: facts.joined(separator: " · "))
    }
}
