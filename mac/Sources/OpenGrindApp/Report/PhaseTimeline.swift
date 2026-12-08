import Foundation
import OpenGrindCore
import SwiftUI

/// An interview's phases against its plan: the overruns, the time to spare and the summary line the session's timeline shows
/// (`SessionTimeline.interview`). Pure layout, so the rules are unit-tested.
struct PhaseTimelineLayout: Equatable {
    struct Segment: Equatable, Identifiable {
        enum Kind: Equatable { case planned, actual, overrun, spare }
        var phase: Phase?
        var kind: Kind
        var minutes: Double
        /// Text in the bar: "Coding 15" (planned), "12", "+2", "7 min to spare".
        var label: String
        var help: String
        /// A planned phase's name cut short, for a pill too narrow for the whole of it: "Wrap".
        var short: String = ""
        var id: String { "\(kind)-\(phase?.rawValue ?? "spare")" }
    }

    /// Minutes the bars span: the booked length, or longer if the interview ran over.
    var scaleMinutes: Double
    var planned: [Segment]
    var actual: [Segment]
    /// "38 of 45 min used · Clarify and Approach ran 3 min over between them".
    var summary: String
    var format: SessionFormat
    var round: DesignRound

    /// Below this a difference isn't drawn: half a minute rounds to nothing on a 45-minute bar.
    static let threshold = 0.5

    init(timings: [PhaseTiming], durationMinutes: Double, elapsed: TimeInterval?, format: SessionFormat = .coding, round: DesignRound = .hld) {
        self.format = format
        self.round = round
        let used = elapsed ?? timings.compactMap(\.actual).reduce(0, +)
        scaleMinutes = max(durationMinutes, used / 60)
        planned = timings.filter { $0.planned > 0 }.map { row in
            let minutes = row.planned / 60
            return Segment(phase: row.phase, kind: .planned, minutes: minutes,
                           label: "\(Self.name(row.phase, format, round)) \(Self.whole(minutes))",
                           help: "\(Self.name(row.phase, format, round)): \(Self.whole(minutes)) min planned",
                           short: Self.abbreviation(Self.name(row.phase, format, round)))
        }
        var actual: [Segment] = []
        var overruns: [(Phase, Double)] = []
        for row in timings {
            guard let seconds = row.actual, seconds > 0 else { continue }
            let minutes = seconds / 60
            let plannedMinutes = row.planned / 60
            let over = minutes - plannedMinutes
            let range = row.start.map { "\(Format.clock($0))–\(Format.clock($0 + seconds))" } ?? ""
            let help = "\(Self.name(row.phase, format, round)) · \(Self.whole(minutes)) of \(Self.whole(plannedMinutes)) min · \(range)"
            if over >= Self.threshold, plannedMinutes > 0 {
                actual.append(Segment(phase: row.phase, kind: .actual, minutes: plannedMinutes, label: Self.whole(minutes), help: help))
                actual.append(Segment(phase: row.phase, kind: .overrun, minutes: over, label: "+\(Self.whole(over))", help: help))
                overruns.append((row.phase, over))
            } else {
                actual.append(Segment(phase: row.phase, kind: .actual, minutes: minutes, label: Self.whole(minutes), help: help))
            }
        }
        let spare = scaleMinutes - actual.map(\.minutes).reduce(0, +)
        if spare >= Self.threshold {
            actual.append(Segment(phase: nil, kind: .spare, minutes: spare, label: "\(Self.whole(spare)) min to spare",
                                  help: "\(Self.whole(spare)) of \(Int(durationMinutes)) min not used"))
        }
        self.actual = actual

        var summary = Format.minutesUsed(used, of: durationMinutes) + " used"
        let total = Self.whole(overruns.map(\.1).reduce(0, +))
        let names = overruns.map { Self.name($0.0, format, round) }
        switch names.count {
        case 0: summary += " · every phase within its plan"
        case 1: summary += " · \(names[0]) ran \(total) min over"
        default:
            summary += " · \(names.dropLast().joined(separator: ", ")) and \(names.last!) ran \(total) min over between them"
        }
        self.summary = summary
    }

    static func name(_ phase: Phase, _ format: SessionFormat = .coding, _ round: DesignRound = .hld) -> String {
        if format != .coding { return phase.name(for: format, round: round) }
        return phase == .clarify ? "Clarify" : phase.displayName
    }

    /// A phase's name short enough for a narrow pill: its first word if that is short ("Wrap-up" → "Wrap",
    /// "Deep dive" → "Deep"), else that word's first four letters and a point ("Clarify" → "Clar.").
    static func abbreviation(_ name: String) -> String {
        let first = name.split(whereSeparator: { $0 == " " || $0 == "-" }).first.map(String.init) ?? name
        return first.count <= 6 ? first : first.prefix(4) + "."
    }

    /// Whole minutes, at least 1 for anything that happened.
    static func whole(_ minutes: Double) -> String {
        String(max(1, Int(minutes.rounded())))
    }
}

/// Who was talking, what the code and the tests did, and the moments that mattered, along the
/// session. Everything here comes from what was recorded; none of it is a model's opinion except
/// the moments, which are the report's own timeline.
struct SessionLanes: Equatable {
    struct Span: Equatable { var start: TimeInterval; var end: TimeInterval }
    struct Run: Equatable {
        var at: TimeInterval; var passed: Int; var total: Int; var clean: Bool
        /// Words in place of the count, for a run that never reached its tests.
        var label: String? = nil
    }
    struct Moment: Equatable { var at: TimeInterval; var text: String }

    var you: [Span]
    var interviewer: [Span]
    var runs: [Run]
    var code: [TimeInterval]
    var moments: [Moment]
    /// The candidate's share of the words said or typed, 0 to 1; nil with nobody saying anything.
    var yourShare: Double?

    /// Pauses under this join two lines into one span: a lane of hairs says nothing.
    static let joinGap: TimeInterval = 4

    init(document: ReportDocument) {
        you = Self.spans(document.transcript, .candidate)
        interviewer = Self.spans(document.transcript, .interviewer)
        runs = document.testRuns.map {
            Run(at: $0.at, passed: $0.result.passedCount, total: $0.result.testedCases.count, clean: $0.result.passedEveryTest,
                label: $0.result.status.ranTests ? nil : Self.didNotRun($0.result.status))
        }
        code = document.codeChanges
        moments = Self.moments(document.report?.timeline ?? [])
        yourShare = Self.share(document.transcript)
    }

    /// A run that never reached its tests, in words: a "0/0" would read as a result.
    static func didNotRun(_ status: RunResult.Status) -> String {
        status == .compileError ? "didn't compile" : "didn't run"
    }

    /// The candidate's share of the words, 0 to 1; nil when neither side said anything.
    static func share(_ transcript: [TranscriptEntry]) -> Double? {
        let a = words(transcript, .candidate), b = words(transcript, .interviewer)
        return a + b > 0 ? Double(a) / Double(a + b) : nil
    }

    private static func words(_ transcript: [TranscriptEntry], _ speaker: Speaker) -> Int {
        transcript.filter { $0.speaker == speaker }.map { $0.text.split(whereSeparator: \.isWhitespace).count }.reduce(0, +)
    }

    /// The report's moments in the order they happened, which is the order the page lists them in.
    static func moments(_ timeline: [Report.TimelineEntry]) -> [Moment] {
        timeline.map { Moment(at: $0.minute * 60, text: $0.event) }.sorted { $0.at < $1.at }
    }

    /// Where a line sits on the time scale. A line without an end was still in progress when it
    /// was saved, and a typed message is saved with no length at the moment it was sent; both get
    /// a length from their words (about 2.5 a second), a typed one ending when it was sent.
    static func interval(_ e: TranscriptEntry) -> Span {
        let estimate = Double(e.text.split(whereSeparator: \.isWhitespace).count) / 2.5
        guard let end = e.end else { return Span(start: e.start, end: e.start + estimate) }
        if end > e.start { return Span(start: e.start, end: end) }
        // Sent sooner than it could have been written (early on): keep its length, from the start.
        return e.start >= estimate ? Span(start: e.start - estimate, end: e.start) : Span(start: 0, end: estimate)
    }

    static func spans(_ transcript: [TranscriptEntry], _ speaker: Speaker) -> [Span] {
        var out: [Span] = []
        for line in transcript.filter({ $0.speaker == speaker && !$0.text.isEmpty }).map(interval).sorted(by: { $0.start < $1.start }) {
            if let last = out.last, line.start - last.end < joinGap {
                out[out.count - 1].end = max(last.end, line.end)
            } else {
                out.append(line)
            }
        }
        return out
    }
}

/// Where a timeline's run chips go. A chip sits at its run's time; one that would overlap the chip
/// before it joins that chip instead, which then shows the latest run and lists them all on hover.
/// Pure, so the rule is unit-tested.
enum TestLabels {
    struct Chip: Equatable {
        var x: CGFloat
        var runs: [SessionLanes.Run]
        var shown: SessionLanes.Run { runs[runs.count - 1] }
        var help: String {
            runs.map { "Ran at \(Format.clock($0.at)): " + ($0.label ?? "\($0.passed) of \($0.total) passed") }.joined(separator: "\n")
        }
    }

    /// Room between two chips.
    static let gap: CGFloat = 4

    static func text(_ run: SessionLanes.Run) -> String { run.label ?? "\(run.passed)/\(run.total)" }

    /// The share of tests that passed, 0 to 1; nil for a run that never reached its tests.
    static func share(_ run: SessionLanes.Run) -> Double? {
        run.label == nil && run.total > 0 ? Double(run.passed) / Double(run.total) : nil
    }

    /// A chip's width: 10 pt monospaced digits, about 6.1 pt each, and 4 pt of padding a side.
    static func width(_ run: SessionLanes.Run) -> CGFloat { CGFloat(text(run).count) * 6.1 + 8 }

    static func place(_ runs: [SessionLanes.Run], scaleSeconds: Double, width lane: CGFloat) -> [Chip] {
        guard scaleSeconds > 0, lane > 0 else { return [] }
        var chips: [Chip] = []
        for run in runs.sorted(by: { $0.at < $1.at }) {
            chips.append(Chip(x: max(0, min(lane * CGFloat(run.at / scaleSeconds), lane - width(run))), runs: [run]))
            // Join the newest chip to the one before while they would touch. A joined chip shows its
            // latest run and stays inside the lane, which can pull it back over the chip before: so repeat.
            while chips.count >= 2 {
                let last = chips[chips.count - 1], before = chips[chips.count - 2]
                guard last.x < before.x + width(before.shown) + gap else { break }
                var joined = before
                joined.runs += last.runs
                joined.x = max(0, min(before.x, lane - width(joined.shown)))
                chips.removeLast(2)
                chips.append(joined)
            }
        }
        // A lane narrower than a chip has no room for its count: leave it out rather than draw past the edge.
        return chips.filter { width($0.shown) <= lane }
    }
}
