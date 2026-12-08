import Foundation

/// A session as one picture across its time: its phases as bands, one lane per kind of thing that happened, and
/// the report's moments as numbered pins. Every mark is something the session recorded; only the pins' words are a model's.
/// Each kind of session builds one from what it saves (an interview's transcript and runs, a Codebase work log, a practice's
/// runs and hints), and one view draws them all.
public struct SessionTimeline: Sendable, Hashable {
    /// What a mark's colour says. The view maps these to the palette.
    public enum Tone: String, Sendable, Hashable {
        /// The person (the accent).
        case you
        /// The interviewer or teacher.
        case other
        /// The AI assistant of a With AI round (violet).
        case assistant
        case neutral
        case pass
        case fail
        case warning
    }

    public enum Style: String, Sendable, Hashable {
        /// Bars with a length: who was talking.
        case spans
        /// Thin upright ticks: an edit, a file opened.
        case ticks
        /// Small round marks, bigger for more: a prompt, a paste.
        case dots
        /// A count in a pill: a run's passed of total.
        case chips
    }

    public struct Band: Sendable, Hashable {
        public var title: String
        /// Seconds into the session.
        public var start: Double
        public var end: Double
        /// Where it passed its planned length, when it did.
        public var overFrom: Double?
        public var help: String

        public init(title: String, start: Double, end: Double, overFrom: Double? = nil, help: String) {
            self.title = title; self.start = start; self.end = end; self.overFrom = overFrom; self.help = help
        }
    }

    public struct Mark: Sendable, Hashable {
        public var start: Double
        /// Equal to `start` for a tick, a dot or a chip.
        public var end: Double
        public var tone: Tone
        /// 0 to 1: how big a dot is drawn (a paste of many lines is bigger).
        public var weight: Double
        /// A chip's count.
        public var passed: Int?
        public var total: Int?
        /// A chip's words in place of a count, for a run that never reached its tests ("didn't compile").
        public var label: String?
        /// What the mark was, in a few words, for the pointer and a screen reader.
        public var help: String

        public init(
            start: Double, end: Double? = nil, tone: Tone, weight: Double = 0.5, passed: Int? = nil, total: Int? = nil, label: String? = nil,
            help: String
        ) {
            self.start = start; self.end = end ?? start; self.tone = tone; self.weight = weight; self.passed = passed; self.total = total
            self.label = label; self.help = help
        }
    }

    public struct Lane: Sendable, Hashable, Identifiable {
        public var id: String
        public var title: String
        public var style: Style
        public var marks: [Mark]

        public init(id: String, title: String, style: Style, marks: [Mark]) {
            self.id = id; self.title = title; self.style = style; self.marks = marks
        }
    }

    /// A moment the report picked out, numbered in the order it happened.
    public struct Pin: Sendable, Hashable, Identifiable {
        public var id: String
        public var number: Int
        public var at: Double
        /// What it is about (a dimension's name), when the report says.
        public var topic: String?
        public var text: String

        public init(id: String, number: Int, at: Double, topic: String? = nil, text: String) {
            self.id = id; self.number = number; self.at = at; self.topic = topic; self.text = text
        }
    }

    /// The scale's length: the time booked or used, whichever is longer.
    public var seconds: Double
    /// Time used. Between it and `seconds` is time to spare.
    public var used: Double
    public var bands: [Band]
    /// Lanes with nothing in them are left out.
    public var lanes: [Lane]
    public var pins: [Pin]
    /// One line of facts beside the title.
    public var summary: String
    /// What the bands are called beside them: a lesson's are its stages.
    public var bandsTitle = "Phases"

    public init(seconds: Double, used: Double, bands: [Band], lanes: [Lane], pins: [Pin], summary: String) {
        self.seconds = max(seconds, used, 1)
        self.used = used
        self.bands = bands
        self.lanes = lanes.filter { !$0.marks.isEmpty }
        self.pins = pins
        self.summary = summary
    }

    /// Numbers pins in the order they happened, from 1; ties keep their given order.
    public static func numbered(_ pins: [Pin]) -> [Pin] {
        pins.enumerated().sorted { ($0.element.at, $0.offset) < ($1.element.at, $1.offset) }.enumerated().map { index, pair in
            var pin = pair.element
            pin.number = index + 1
            return pin
        }
    }

    /// A typed or spoken line's place on the scale when only its moment and words are known: about 2.5 words a second, ending
    /// at that moment (a typed line is saved when it is sent), never before the start.
    public static func span(endingAt at: Double, words: Int) -> (start: Double, end: Double) {
        let length = Double(words) / 2.5
        return at >= length ? (at - length, at) : (0, max(length, at))
    }

    /// Who talked when, as one lane: the other side in grey first, then you in the accent drawn over it. One strip in place of a
    /// lane each keeps the picture quiet, and an interruption still shows. Its title is its key, "You · Sam": the view colours
    /// each name as its marks. `other` names them in a mark's words ("The interviewer"), `name` in the title ("Interviewer").
    public static func talk(you: [(start: Double, end: Double)], them: [(start: Double, end: Double)], other: String, name: String) -> Lane {
        let theirs = them.map { Mark(start: $0.start, end: $0.end, tone: .other, help: "\(other), \(clock($0.start))–\(clock($0.end))") }
        let yours = you.map { Mark(start: $0.start, end: $0.end, tone: .you, help: "You, \(clock($0.start))–\(clock($0.end))") }
        return Lane(id: "talk", title: "You · \(name)", style: .spans, marks: theirs + yours)
    }

    /// Your share of the words said or typed, 0 to 1; nil when neither side said anything.
    public static func share(yours: Int, theirs: Int) -> Double? {
        yours + theirs > 0 ? Double(yours) / Double(yours + theirs) : nil
    }

    /// "you said 42% of the words", for a timeline's line of facts.
    public static func said(_ share: Double) -> String { "you said \(Int((share * 100).rounded()))% of the words" }

    /// Joins spans that are less than `gap` seconds apart: a lane of hairs says nothing.
    public static func joined(_ spans: [(start: Double, end: Double)], gap: Double = 4) -> [(start: Double, end: Double)] {
        var out: [(start: Double, end: Double)] = []
        for span in spans.sorted(by: { $0.start < $1.start }) {
            if let last = out.last, span.start - last.end < gap {
                out[out.count - 1].end = max(last.end, span.end)
            } else {
                out.append(span)
            }
        }
        return out
    }
}

// MARK: - A Codebase attempt

extension SessionTimeline {
    /// A Codebase attempt from its work log: its phases from the lines that opened them, the talk with the
    /// interviewer in an Interview, the assistant's prompts and the pastes of its code, edits, files opened and runs, and the
    /// report's moments as pins. `phases` are the format's phases in order, as (id, title).
    /// `firstIsKnown` is false when `phases` aren't the format's own (only the ones a run judged): the first of them may not be
    /// where the session began, so no band is drawn before the first phase a line opened.
    public static func codebase(
        log: [CodebaseWorkLogLine], seconds: Double, phases: [(id: String, title: String)], report: CodebaseReport?, withAI: Bool,
        interview: Bool, firstIsKnown: Bool = true
    ) -> SessionTimeline {
        let end = max(seconds, log.last.map { Double($0.at) / 1000 } ?? 0)
        func time(_ line: CodebaseWorkLogLine) -> Double { Double(line.at) / 1000 }
        func title(_ id: String) -> String { phases.first { $0.id == id }?.title ?? id.replacingOccurrences(of: "-", with: " ").capitalized }

        // Phases: the first is open from the start; each later one from the line that opened it.
        var opens: [(id: String, at: Double)] = firstIsKnown ? phases.first.map { [($0.id, 0)] } ?? [] : []
        for line in log {
            if case .phaseOpened(let id) = line.action, !opens.contains(where: { $0.id == id }) { opens.append((id, time(line))) }
        }
        let bands = opens.enumerated().map { index, open in
            let to = index + 1 < opens.count ? opens[index + 1].at : end
            return Band(title: title(open.id), start: open.at, end: to, help: "\(title(open.id)) · \(Self.clock(open.at))–\(Self.clock(to))")
        }

        var you: [(start: Double, end: Double)] = [], them: [(start: Double, end: Double)] = []
        var yourWords = 0, theirWords = 0
        var prompts: [Mark] = [], pastes: [Mark] = [], edits: [Mark] = [], opened: [Mark] = [], runs: [Mark] = []
        let biggest = Double(max(log.compactMap { l -> Int? in if case .paste(_, let n, _) = l.action { n } else { nil } }.max() ?? 1, 1))
        for line in log {
            let t = time(line)
            switch line.action {
            case .say(let who, let text):
                let words = text.split(whereSeparator: \.isWhitespace).count
                let span = Self.span(endingAt: t, words: words)
                if who == .candidate { you.append(span); yourWords += words } else { them.append(span); theirWords += words }
            case .prompt(let model, let words):
                prompts.append(Mark(start: t, tone: .assistant, weight: min(1, 0.3 + Double(words) / 120),
                                    help: "\(Self.clock(t)) · A prompt of \(words) words\(model == .strong ? ", strong model" : "")"))
            case .paste(let file, let lines, let reply):
                pastes.append(Mark(start: t, tone: reply == nil ? .neutral : .assistant, weight: 0.25 + 0.75 * Double(lines) / biggest,
                                   help: "\(Self.clock(t)) · Pasted \(lines) line\(lines == 1 ? "" : "s") into \(file)\(reply == nil ? "" : " from the assistant")"))
            case .edit(let file, let added, let removed):
                edits.append(Mark(start: t, tone: .neutral, help: "\(Self.clock(t)) · Edited \(file) (+\(added) −\(removed))"))
            case .open(let file):
                opened.append(Mark(start: t, tone: .neutral, help: "\(Self.clock(t)) · Opened \(file)"))
            case .run(_, let passed, let of):
                // Why the rest failed, when the run kept it: a wrong answer must never read as a slow one.
                let why = line.failed.map { $0.isEmpty ? "" : " (\($0.text))" } ?? ""
                runs.append(Mark(start: t, tone: passed == of && of > 0 ? .pass : .fail, passed: passed, total: of,
                                 help: "\(Self.clock(t)) · Ran the tests: \(passed) of \(of) passed\(why)"))
            case .rename(let file, let to):
                edits.append(Mark(start: t, tone: .neutral, help: "\(Self.clock(t)) · Renamed \(file) to \(to)"))
            case .reply, .copy, .phaseOpened, .modelSwitched, .lookup, .attach:
                break
            }
        }
        var lanes: [Lane] = []
        if interview {
            lanes.append(talk(you: joined(you), them: joined(them), other: "The interviewer", name: "Interviewer"))
        }
        if withAI {
            lanes.append(Lane(id: "prompts", title: "Prompts", style: .dots, marks: prompts))
        }
        lanes.append(Lane(id: "pastes", title: "Pastes", style: .dots, marks: pastes))
        lanes.append(Lane(id: "edits", title: "Edits", style: .ticks, marks: edits))
        lanes.append(Lane(id: "opened", title: "Files read", style: .ticks, marks: opened))
        lanes.append(Lane(id: "runs", title: "Runs", style: .chips, marks: runs))

        // Pins: every moment a dimension cites, at its line's time.
        let at = Dictionary(log.map { ($0.id, time($0)) }, uniquingKeysWith: { first, _ in first })
        var pins: [Pin] = []
        for dimension in report?.ordered(withAI: withAI) ?? [] {
            for (index, moment) in dimension.moments.enumerated() {
                guard let t = at[moment.line] else { continue }
                pins.append(Pin(id: Self.pinID(dimension.dimension, index), number: 0, at: t, topic: dimension.dimension.title, text: moment.comment))
            }
        }

        var facts = [Self.clock(end)]
        if !bands.isEmpty { facts.append(firstIsKnown ? "\(bands.count) of \(max(phases.count, bands.count)) phases opened" : count(bands.count, "phase") + " opened") }
        if withAI { facts.append(count(prompts.count, "prompt")) }
        facts.append(count(runs.count, "run"))
        let pasted = pastes.filter { $0.tone == .assistant }.count
        if withAI, pasted > 0 { facts.append("\(count(pasted, "paste")) of its code") }
        if interview, let yours = share(yours: yourWords, theirs: theirWords) { facts.append(said(yours)) }
        return SessionTimeline(seconds: end, used: end, bands: bands, lanes: lanes, pins: numbered(pins), summary: facts.joined(separator: " · "))
    }

    /// The pin of a dimension's moment, so the page can open that moment's text.
    public static func pinID(_ dimension: CodebaseDimension, _ index: Int) -> String { "\(dimension.rawValue)#\(index)" }

    /// "4 prompts", "1 run".
    static func count(_ n: Int, _ noun: String) -> String { "\(n) \(noun)\(n == 1 ? "" : "s")" }

    /// "12:05", "1:02:05".
    public static func clock(_ seconds: Double) -> String {
        let s = max(0, Int(seconds.rounded()))
        return s >= 3600 ? String(format: "%d:%02d:%02d", s / 3600, s / 60 % 60, s % 60) : String(format: "%d:%02d", s / 60, s % 60)
    }
}

// MARK: - What a Codebase attempt shows besides the picture

/// The planted bugs as a Codebase report's measures record them, each with how it ended. Only what something
/// judged: a bug fixed by a run says whether the assistant came in since the run before; one whose tests only Finish's run
/// judged is fixed by Finish (when isn't known) or not fixed; one nothing judged is not checked.
public struct CodebaseBugChip: Sendable, Hashable, Identifiable {
    public enum State: String, Sendable, Hashable { case byYou, withAssistant, byFinish, notFixed, notChecked }
    public var id: String
    public var label: String
    public var state: State

    public static func chips(_ report: CodebaseReport) -> [CodebaseBugChip] {
        // A report from before each bug's own Finish result was kept: a phase that passed at Finish passed every test in it, the
        // bug's too. One that didn't says nothing about a single bug.
        let passed = Set(report.outcome.filter(\.passed).map(\.id))
        var unnamed = 0
        return report.measures.bugs.map { bug in
            let label: String
            if let reported = bug.reported, !reported.isEmpty {
                label = reported
            } else {
                unnamed += 1
                label = "Bug \(unnamed)"
            }
            let state: State
            if bug.fixedAt != nil {
                state = bug.withAssistant == true ? .withAssistant : .byYou
            } else if let atFinish = bug.atFinish {
                state = atFinish ? .byFinish : .notFixed
            } else {
                state = passed.contains(bug.phase) ? .byFinish : .notChecked
            }
            return CodebaseBugChip(id: bug.id, label: label, state: state)
        }
    }
}

extension CodebaseWorkLogLine {
    /// The files opened before the first prompt, in the order opened; nil when there was no prompt.
    public static func readFirst(_ log: [CodebaseWorkLogLine]) -> [String]? {
        guard let first = log.firstIndex(where: { if case .prompt = $0.action { true } else { false } }) else { return nil }
        var files: [String] = []
        for line in log[..<first] {
            if case .open(let file) = line.action, !files.contains(file) { files.append(file) }
        }
        return files
    }
}
