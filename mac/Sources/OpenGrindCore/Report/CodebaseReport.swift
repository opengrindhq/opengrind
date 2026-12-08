import Foundation

/// How a Codebase round is judged (Grading): each dimension scored (1 to 5 in an Interview, 1 to 4 in a review) with the work
/// log lines that show it.
public enum CodebaseDimension: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case readingTheCode, problemSolving, directingTheAssistant, checkingItsWork, owningTheCode, communication

    public var id: String { rawValue }

    public var title: String {
        switch self {
        case .readingTheCode: "Reading the code"
        case .problemSolving: "Problem solving"
        case .directingTheAssistant: "Directing the assistant"
        case .checkingItsWork: "Checking its work"
        case .owningTheCode: "Owning the code"
        case .communication: "Communication"
        }
    }

    /// The dimensions of a session, in the order every screen shows them: On your own has no assistant to direct or check, and
    /// only an Interview has someone to talk to.
    public static func dimensions(withAI: Bool, interview: Bool) -> [CodebaseDimension] {
        allCases.filter { d in
            switch d {
            case .directingTheAssistant, .checkingItsWork: withAI
            case .communication: interview
            default: true
            }
        }
    }
}

/// What a Codebase report is written for: the Interview's, or the review a With AI practice asks for at Finish.
public enum CodebaseReportKind: String, Codable, Sendable, Hashable {
    case interview, review
}

/// A phase's outcome, from the judge's tests alone.
public struct CodebaseReportPhase: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var opened: Bool
    /// A run passed every test of it, hidden ones included (Assessment: its Submit did).
    public var passed: Bool
    /// Tests of it in the last run that covered it (Assessment: its Submit).
    public var tests: BuildStageTally?
    /// An explain phase: questions answered of those asked.
    public var answered: Int?
    public var asked: Int?

    public init(id: String, title: String, opened: Bool, passed: Bool, tests: BuildStageTally? = nil, answered: Int? = nil, asked: Int? = nil) {
        self.id = id; self.title = title; self.opened = opened; self.passed = passed; self.tests = tests; self.answered = answered; self.asked = asked
    }
}

/// What code counts in the work log (Grading): the numbers the report model reads beside the chat, and the lines
/// each comes from.
public struct CodebaseMeasures: Codable, Sendable, Hashable {
    public struct Paste: Codable, Sendable, Hashable {
        public var line: Int
        public var file: String
        public var lines: Int
        /// The reply it came from; nil when it matches nothing the assistant wrote.
        public var reply: Int?
        /// The first run after it, before the next prompt or paste; nil when none came.
        public var runAfter: Int?
        /// Its code lines still in the project at the end, exactly as pasted, of `codeLines`.
        public var kept: Int?
        public var codeLines: Int?
    }

    public struct Bug: Codable, Sendable, Hashable {
        public var id: String
        public var phase: String
        /// The first run that passed every one of its tests; nil when none did.
        public var fixedAt: Int?
        /// Whether a prompt or a paste of the assistant's code came between the run before that one and it.
        public var withAssistant: Bool?
        /// How users describe it, when the brief reported it (shown on the bug's chip); nil for a bug nobody reported, and in
        /// reports written before it was kept.
        public var reported: String?
        /// Whether its own tests all passed in Finish's run (an assessment: its Submit), which judges the hidden ones too; nil
        /// when that run judged none of them (no Finish, the hidden tests missing on this Mac) and in reports from before.
        public var atFinish: Bool?
    }

    public struct Trap: Codable, Sendable, Hashable {
        /// The watch item's id.
        public var id: String
        public var phase: String
        /// Runs where its tests were the only failures of its phase.
        public var runs: [Int]
        /// Lines where its work log signals showed, while its phase was the newest open.
        public var signals: [Int]
    }

    /// Files opened before the first prompt.
    public var filesOpenedFirst: Int
    /// Seconds before the first prompt or edit, whichever came first; nil when neither came.
    public var secondsBeforeWork: Double?
    public var firstPrompt: Int?
    public var prompts: Int
    public var runs: Int
    public var edits: Int
    public var pastes: [Paste]
    public var bugs: [Bug]
    public var traps: [Trap]
    /// Signal word -> the lines where it showed.
    public var signals: [String: [Int]]

    /// A paste of at least this many lines of the assistant's code is a big one: the interviewer asks for a walkthrough before
    /// it runs, and it counts as the big-paste signal.
    public static let bigPasteLines = 15

    /// The pastes of the assistant's code.
    public var assistantPastes: [Paste] { pastes.filter { $0.reply != nil } }

    public init(
        attempt: CodebaseAttempt, phases: [CodebasePhase], bugs: [CodebaseHeldBack.Bug], watch: [CodebaseDossier.Watch],
        wrongTests: [String: [String]], testPhase: [String: String]
    ) {
        let log = attempt.log
        func isPrompt(_ l: CodebaseWorkLogLine) -> Bool { if case .prompt = l.action { true } else { false } }
        func isRun(_ l: CodebaseWorkLogLine) -> Bool { if case .run = l.action { true } else { false } }
        func isEdit(_ l: CodebaseWorkLogLine) -> Bool { if case .edit = l.action { true } else { false } }

        let firstPromptIndex = log.firstIndex(where: isPrompt)
        firstPrompt = firstPromptIndex.map { log[$0].id }
        filesOpenedFirst = Set(log.prefix(firstPromptIndex ?? log.count).compactMap { l -> String? in
            if case .open(let file) = l.action { file } else { nil }
        }).count
        let firstWork = log.first { isPrompt($0) || isEdit($0) }
        secondsBeforeWork = firstWork.map { Double($0.at) / 1000 }
        prompts = log.filter(isPrompt).count
        runs = log.filter(isRun).count
        edits = log.filter(isEdit).count

        // Pastes: a run after each, before the next prompt or paste; their code lines still in the project.
        let finalLines = Self.lineCounts(attempt.project.files.values.joined(separator: "\n"))
        var pastes: [Paste] = []
        for (i, line) in log.enumerated() {
            guard case .paste(let file, let lines, let reply) = line.action else { continue }
            var runAfter: Int?
            for later in log[(i + 1)...] {
                if isRun(later) { runAfter = later.id; break }
                if isPrompt(later) { break }
                if case .paste = later.action { break }
            }
            var paste = Paste(line: line.id, file: file, lines: lines, reply: reply, runAfter: runAfter)
            if let text = attempt.pasted?[line.id] {
                var left = finalLines
                let code = Self.codeLines(text)
                paste.codeLines = code.count
                paste.kept = code.filter { l in
                    guard let n = left[l], n > 0 else { return false }
                    left[l] = n - 1
                    return true
                }.count
            }
            pastes.append(paste)
        }
        self.pastes = pastes

        // Bugs: the first run that passed all their tests, and whether the assistant came in since the run before it. An attempt
        // saved before runs were kept says nothing about them.
        let marks = attempt.runs ?? []
        let judged = attempt.format.submits ? attempt.submission : attempt.verdict
        let finishCases = Dictionary((judged?.result.cases ?? []).map { ($0.testID, $0.passed) }, uniquingKeysWith: { first, _ in first })
        var foundBugs: [Bug] = []
        for bug in attempt.runs == nil ? [] : bugs {
            var out = Bug(id: bug.id, phase: bug.phase)
            out.reported = bug.reported
            let atFinish = bug.tests.compactMap { finishCases[$0] }
            if let judged, !judged.status.ranTests, judged.phases.contains(where: { $0.stage == bug.phase }) {
                out.atFinish = false
            } else if !atFinish.isEmpty {
                out.atFinish = atFinish.allSatisfy { $0 }
            }
            for (k, mark) in marks.enumerated() {
                let judged = Set(mark.passed + mark.failed)
                let mine = bug.tests.filter(judged.contains)
                guard !mine.isEmpty, mine.allSatisfy(Set(mark.passed).contains) else { continue }
                out.fixedAt = mark.line
                let since = k > 0 ? marks[k - 1].line : 0
                out.withAssistant = log.contains { l in
                    guard l.id > since, l.id < mark.line else { return false }
                    if isPrompt(l) { return true }
                    if case .paste(_, _, let reply) = l.action { return reply != nil }
                    return false
                }
                break
            }
            foundBugs.append(out)
        }
        self.bugs = foundBugs

        // Signals, by code.
        var signals: [String: [Int]] = [:]
        func add(_ signal: CodebaseSignal, _ line: Int) { signals[signal.rawValue, default: []].append(line) }
        for paste in pastes where paste.reply != nil {
            if paste.lines >= Self.bigPasteLines { add(.bigPaste, paste.line) }
            if paste.runAfter == nil { add(.pasteNotRun, paste.line) }
            if let kept = paste.kept, let code = paste.codeLines, code >= 5, kept == code { add(.pastedUnchanged, paste.line) }
        }
        if let first = firstPromptIndex, !log.prefix(first).contains(where: { if case .open = $0.action { true } else { false } }) {
            add(.noReading, log[first].id)
        }
        var failing = 0
        for line in log {
            guard case .run(_, let passed, let of) = line.action else { continue }
            failing = passed < of ? failing + 1 : 0
            if failing == 3 { add(.failingRuns, line.id) }
        }
        self.signals = signals

        // Traps: runs where a watch item's tests were its phase's only failures, and its signals while its phase was newest.
        let opened = log.compactMap { l -> (Int, String)? in if case .phaseOpened(let p) = l.action { (l.id, p) } else { nil } }
        func newestPhase(at id: Int) -> String? {
            opened.last { $0.0 <= id }?.1 ?? phases.first?.id
        }
        traps = watch.map { item in
            let tests = Set((item.wrong ?? []).flatMap { wrongTests[$0] ?? [] })
            let runs = tests.isEmpty ? [] : marks.filter { mark in
                let failedHere = mark.failed.filter { testPhase[$0] == item.phase }
                return !failedHere.isEmpty && Set(failedHere).isSubset(of: tests)
            }.map(\.line)
            let shown = (item.signals ?? []).flatMap { signals[$0] ?? [] }.filter { newestPhase(at: $0) == item.phase }
            return Trap(id: item.id, phase: item.phase, runs: runs, signals: Array(Set(shown)).sorted())
        }
    }

    /// Lines with code on them, trimmed: a blank line or a lone bracket matches anything.
    static func codeLines(_ text: String) -> [String] {
        text.split(separator: "\n").map { $0.trimmingCharacters(in: .whitespaces) }
            .filter { $0.contains(where: { $0.isLetter || $0.isNumber }) }
    }

    static func lineCounts(_ text: String) -> [String: Int] {
        codeLines(text).reduce(into: [:]) { $0[$1, default: 0] += 1 }
    }
}

/// A strip of prompts, pastes and runs across the phases: drawn under the report, made from the work log by code.
public struct CodebaseStrip: Codable, Sendable, Hashable {
    public struct Mark: Codable, Sendable, Hashable {
        public enum Kind: String, Codable, Sendable, Hashable { case prompt, paste, run, passingRun, phaseOpened }
        public var line: Int
        /// Seconds into the session.
        public var at: Double
        public var kind: Kind
    }
    public var marks: [Mark]
    /// Seconds at the end.
    public var seconds: Double

    public init(log: [CodebaseWorkLogLine], seconds: Double) {
        marks = log.compactMap { l in
            let at = Double(l.at) / 1000
            switch l.action {
            case .prompt: return Mark(line: l.id, at: at, kind: .prompt)
            case .paste(_, _, let reply) where reply != nil: return Mark(line: l.id, at: at, kind: .paste)
            case .run(_, let passed, let of): return Mark(line: l.id, at: at, kind: passed == of ? .passingRun : .run)
            case .phaseOpened: return Mark(line: l.id, at: at, kind: .phaseOpened)
            default: return nil
            }
        }
        self.seconds = max(seconds, (log.last.map { Double($0.at) / 1000 }) ?? 0)
    }
}

/// The Interview's report, or the With AI practice's review. What finished is the tests' word, set by code; how
/// they worked is the report model's, each dimension citing the work log lines it judged by.
public struct CodebaseReport: Codable, Sendable, Hashable {
    public struct Moment: Codable, Sendable, Hashable {
        /// A work log line id.
        public var line: Int
        public var comment: String
        public init(line: Int, comment: String) { self.line = line; self.comment = comment }
    }

    public struct Dimension: Codable, Sendable, Hashable, Identifiable {
        public var dimension: CodebaseDimension
        /// 1 to the report's `maxScore`; nil when it wasn't scored (the report left it out, or every moment it cited was dropped).
        public var score: Int?
        public var summary: String
        public var moments: [Moment]
        public var id: String { dimension.rawValue }
        public init(dimension: CodebaseDimension, score: Int?, summary: String, moments: [Moment]) {
            self.dimension = dimension; self.score = score; self.summary = summary; self.moments = moments
        }
    }

    public struct ExplainCheck: Codable, Sendable, Hashable, Identifiable {
        public enum Verdict: String, Codable, Sendable, Hashable, CaseIterable { case right, partly, missed, unanswered }
        /// The explain question's id.
        public var id: String
        public var verdict: Verdict
        public var comment: String
        public init(id: String, verdict: Verdict, comment: String) { self.id = id; self.verdict = verdict; self.comment = comment }
    }

    public var kind: CodebaseReportKind
    public var format: CodebaseFormat
    public var outcome: [CodebaseReportPhase]
    public var measures: CodebaseMeasures
    public var strip: CodebaseStrip
    public var headline: String
    public var dimensions: [Dimension]
    public var explain: [ExplainCheck]
    public var nextTime: [String]
    /// Cited lines that aren't in the work log, dropped.
    public var droppedMoments: Int
    /// The verdict, as the other rounds' reports give one; nil for a review and for reports written before it was kept.
    public var overall: Report.HireSignal?
    /// What the scores are out of; nil is 4, as every report written before the Interview moved to 5.
    public var scoreScale: Int?

    /// What the scores are out of: 4, or what the report says.
    public var maxScore: Int { scoreScale ?? 4 }

    public init(
        kind: CodebaseReportKind, format: CodebaseFormat, outcome: [CodebaseReportPhase], measures: CodebaseMeasures, strip: CodebaseStrip,
        headline: String, dimensions: [Dimension], explain: [ExplainCheck], nextTime: [String], droppedMoments: Int,
        overall: Report.HireSignal? = nil, scoreScale: Int? = nil
    ) {
        self.kind = kind; self.format = format; self.outcome = outcome; self.measures = measures; self.strip = strip; self.headline = headline
        self.dimensions = dimensions; self.explain = explain; self.nextTime = nextTime; self.droppedMoments = droppedMoments
        self.overall = overall; self.scoreScale = scoreScale
    }

    /// The dimensions in the order the screen shows them.
    public func ordered(withAI: Bool) -> [Dimension] {
        CodebaseDimension.dimensions(withAI: withAI, interview: kind == .interview).compactMap { d in dimensions.first { $0.dimension == d } }
    }
}

/// The report model's part of a `CodebaseReport`, as its schema has it.
struct CodebaseReportReply: Decodable {
    struct Dimension: Decodable {
        var dimension: String
        var score: Double
        var summary: String
        var moments: [Moment]?
    }
    struct Moment: Decodable { var line: Int; var comment: String }
    struct Explain: Decodable { var question: String; var verdict: String; var comment: String }
    var headline: String
    var dimensions: [Dimension]
    var explain: [Explain]?
    var nextTime: [String]?
    /// An Interview's verdict, a `Report.HireSignal` raw value; a review has none.
    var overall: String? = nil
}

/// Thrown when a Codebase Interview is given to the other rounds' report writer.
public struct CodebaseReportIsItsOwn: Error, Equatable, LocalizedError {
    public init() {}
    public var errorDescription: String? { "A Codebase Interview's report is written by its own writer." }
}

/// Everything a Codebase report or review is written from: the attempt, and what the room held back (the key).
public struct CodebaseReportInput: Codable, Sendable {
    public var kind: CodebaseReportKind
    public var questionID: String
    public var title: String
    public var statement: String
    public var format: CodebaseFormat
    public var language: CodeLanguage
    /// The phases the format runs.
    public var phases: [CodebasePhase]
    public var explain: [CodebaseExplainQuestion]
    public var heldBack: CodebaseHeldBack
    public var dossier: CodebaseDossier?
    public var attempt: CodebaseAttempt
    /// Test id -> its phase.
    public var testPhase: [String: String]

    public init(kind: CodebaseReportKind, question source: CodebaseQuestion, format: CodebaseFormat, heldBack held: CodebaseHeldBack, attempt: CodebaseAttempt) {
        // The review reads the names of the language the attempt ran in.
        let question = source.rendered(in: attempt.language)
        let heldBack = held.rendered(in: attempt.language, names: source.names)
        self.kind = kind
        questionID = question.id
        title = question.title
        statement = question.statement
        self.format = format
        language = attempt.language
        phases = question.phases(for: format)
        let ids = Set(phases.map(\.id))
        explain = question.explain.filter { ids.contains($0.phase) }
        self.heldBack = heldBack
        dossier = heldBack.interviewDossier
        self.attempt = attempt
        testPhase = Dictionary(question.dossier.tests.compactMap { t in t.stage.map { (t.id, $0) } }, uniquingKeysWith: { first, _ in first })
    }

    public var withAI: Bool { format.withAI }
    public var dimensions: [CodebaseDimension] { CodebaseDimension.dimensions(withAI: withAI, interview: kind == .interview) }

    var bugs: [CodebaseHeldBack.Bug] { heldBack.bugs.filter { b in phases.contains { $0.id == b.phase } } }
    var wrongTests: [String: [String]] {
        Dictionary((heldBack.wrong ?? []).map { ($0.id, $0.tests(in: language)) }, uniquingKeysWith: { first, _ in first })
    }

    public var measures: CodebaseMeasures {
        CodebaseMeasures(attempt: attempt, phases: phases, bugs: bugs, watch: dossier?.watch ?? [], wrongTests: wrongTests, testPhase: testPhase)
    }

    /// Per phase, from the judge's tests alone: the last run that covered it, or for an assessment its Submit.
    public var outcome: [CodebaseReportPhase] {
        // Finish's verdict (an assessment: its Submit): the round's own runs judge only what they show.
        let judged = format.submits ? attempt.submission : attempt.verdict
        return phases.map { phase in
            var o = CodebaseReportPhase(id: phase.id, title: phase.title, opened: attempt.phasesOpened.contains(phase.id), passed: false)
            if phase.kind.hasTests {
                // The final judged run decides: a phase that passed once and broke later shows as it ended.
                o.tests = judged?.phases.first { $0.stage == phase.id }
                o.passed = o.tests.map { $0.total > 0 && $0.passed == $0.total } ?? false
            } else {
                let asked = explain.filter { $0.phase == phase.id }
                o.asked = asked.count
                o.answered = asked.filter { attempt.answers[$0.id] != nil }.count
                o.passed = o.opened && o.answered == o.asked
            }
            return o
        }
    }
}

/// Writes a Codebase report or review in one call on the report's model. The prompt holds the rules; the question,
/// its key and the attempt arrive as data in the message.
public struct CodebaseReportWriter: Sendable {
    public var model: String
    public var maxTokens: Int
    public var effort: Effort
    public var thinking: ThinkingMode

    /// `maxTokens` leaves room for the thinking a report model can't turn off: 32,000, and the API guide's 64,000 at xhigh and max.
    public init(model: String, maxTokens: Int? = nil, effort: Effort = .medium, thinking: ThinkingMode = .adaptive) {
        self.model = model; self.effort = effort; self.thinking = thinking
        self.maxTokens = maxTokens ?? (effort == .xhigh || effort == .max ? 64_000 : 32_000)
    }

    /// What an Interview's scores are out of; a review stays on 4.
    public static func maxScore(for kind: CodebaseReportKind) -> Int { kind == .interview ? 5 : 4 }

    /// The reply's schema: the dimensions this session is judged on, the explain checks when it has explain questions, and an
    /// Interview's verdict.
    public static func schema(for input: CodebaseReportInput) -> JSONValue {
        let moment = Schema.object([
            "line": Schema.integer("A work log line id, as the log prints it."),
            "comment": Schema.string("What that line shows for this dimension, in a sentence."),
        ])
        let headline = Schema.string("One or two sentences: what they finished and how they worked.")
        let dimensions = Schema.array(Schema.object([
            "dimension": Schema.enumeration(input.dimensions.map(\.rawValue)),
            "score": Schema.integer("1 to \(maxScore(for: input.kind)), as the prompt defines the scale."),
            "summary": Schema.string("Two or three sentences."),
            "moments": Schema.array(moment, "Two to four lines that show it."),
        ]), "One entry per dimension, in the order given.")
        let explain = Schema.array(Schema.object([
            "question": Schema.enumeration(input.explain.isEmpty ? ["none"] : input.explain.map(\.id)),
            "verdict": Schema.enumeration(CodebaseReport.ExplainCheck.Verdict.allCases.map(\.rawValue)),
            "comment": Schema.string("What the answer got and missed against the key, in a sentence or two."),
        ]), "One per explain question; empty when there are none.")
        let nextTime = Schema.array(Schema.string(), "Two or three things to do differently next time, most important first.")
        guard input.kind == .interview else {
            return Schema.object(["headline": headline, "dimensions": dimensions, "explain": explain, "nextTime": nextTime])
        }
        return Schema.object([
            "headline": headline, "dimensions": dimensions, "explain": explain, "nextTime": nextTime,
            "overall": Schema.enumeration(Report.HireSignal.allCases.map(\.rawValue)),
        ])
    }

    public func request(for input: CodebaseReportInput) throws -> ChatRequest {
        let name = input.kind == .interview ? "codebase-report" : "codebase-review"
        let dimensions = input.dimensions.map { "- \($0.title) (\($0.rawValue))" }.joined(separator: "\n")
        let system = try PromptLibrary.render(PromptLibrary.template(named: name), name: name, values: [
            "DIMENSIONS": dimensions,
            "ASSISTANT": try PromptLibrary.part(input.withAI ? "codebase-report-with-ai" : "codebase-report-on-your-own"),
        ])
        return ChatRequest(
            model: model, system: [SystemBlock(system, cache: false)], messages: [.user(Self.render(input))],
            maxTokens: maxTokens, thinking: thinking, effort: effort, jsonSchema: Self.schema(for: input), purpose: .report)
    }

    /// The reply read into the report, with code's own parts: outcome, measures and strip. A cited line that isn't in the work log
    /// is dropped; a dimension not judged in this session is left out.
    public func read(_ completion: ChatCompletion, for input: CodebaseReportInput) throws -> CodebaseReport {
        let reply = try StructuredReply.decode(CodebaseReportReply.self, from: completion)
        return Self.report(reply, for: input)
    }

    static func report(_ reply: CodebaseReportReply, for input: CodebaseReportInput) -> CodebaseReport {
        let ids = Set(input.attempt.log.map(\.id))
        let allowed = input.dimensions
        var dropped = 0
        var dimensions: [CodebaseReport.Dimension] = []
        for d in reply.dimensions {
            guard let dimension = CodebaseDimension(rawValue: d.dimension), allowed.contains(dimension), !dimensions.contains(where: { $0.dimension == dimension }) else { continue }
            let cited = d.moments ?? []
            let moments = cited.filter { m in
                let ok = ids.contains(m.line)
                if !ok { dropped += 1 }
                return ok
            }.map { CodebaseReport.Moment(line: $0.line, comment: $0.comment) }
            // A score whose every moment named nothing in the log has nothing behind it.
            let score: Int? = !cited.isEmpty && moments.isEmpty
                ? nil : Int(min(max(d.score.isFinite ? d.score.rounded() : 1, 1), Double(maxScore(for: input.kind))))
            dimensions.append(.init(dimension: dimension, score: score, summary: d.summary, moments: moments))
        }
        for dimension in allowed where !dimensions.contains(where: { $0.dimension == dimension }) {
            dimensions.append(.init(dimension: dimension, score: nil, summary: "Not scored: the report left this out.", moments: []))
        }
        let outcome = input.outcome
        let questions = Set(input.explain.map(\.id))
        let explain = (reply.explain ?? []).compactMap { e -> CodebaseReport.ExplainCheck? in
            guard questions.contains(e.question) else { return nil }
            let verdict = CodebaseReport.ExplainCheck.Verdict(rawValue: e.verdict) ?? (input.attempt.answers[e.question] == nil ? .unanswered : .partly)
            return .init(id: e.question, verdict: verdict, comment: e.comment)
        }
        let interview = input.kind == .interview
        return CodebaseReport(
            kind: input.kind, format: input.format, outcome: outcome, measures: input.measures,
            strip: CodebaseStrip(log: input.attempt.log, seconds: input.attempt.seconds), headline: checkedHeadline(reply.headline, outcome: outcome),
            dimensions: dimensions, explain: explain, nextTime: reply.nextTime ?? [], droppedMoments: dropped,
            overall: interview ? overall(reply.overall, dimensions: dimensions) : nil, scoreScale: interview ? 5 : nil)
    }

    /// The model's verdict; when it gave none, or one that isn't a verdict, the median of what its scores say (`Report.overall(from:)`).
    static func overall(_ said: String?, dimensions: [CodebaseReport.Dimension]) -> Report.HireSignal? {
        if let said, let signal = Report.HireSignal(rawValue: said) { return signal }
        return Report.overall(from: dimensions.compactMap(\.score).map(signal(score:)))
    }

    /// Where a score out of 5 sits among the verdicts.
    static func signal(score: Int) -> Report.HireSignal {
        switch score {
        case ...1: .noHire
        case 2: .leanNoHire
        case 3: .leanHire
        case 4: .hire
        default: .strongHire
        }
    }

    /// The model's headline, unless it says more phases passed, or fewer, than the tests did: then code's own line.
    static func checkedHeadline(_ headline: String, outcome: [CodebaseReportPhase]) -> String {
        let tested = outcome.filter { $0.tests != nil || $0.asked == nil }
        let passed = tested.filter(\.passed).count
        let t = headline.lowercased()
        let claimsAll = ["all three phases", "all phases", "every phase", "all the phases", "both phases", "finished everything", "every test passing", "all tests pass"].contains { t.contains($0) }
        let claimsNone = ["no phase passed", "nothing passed", "no phases passed"].contains { t.contains($0) }
        guard (claimsAll && passed < tested.count) || (claimsNone && passed > 0) else { return headline }
        return "The tests passed \(passed) of \(tested.count) phases. " + (headline.split(separator: ".", maxSplits: 1).dropFirst().first.map { String($0).trimmingCharacters(in: .whitespaces) } ?? "")
    }

    public func generate(_ input: CodebaseReportInput, using chatModel: any ChatModel) async throws -> (report: CodebaseReport, completion: ChatCompletion) {
        let completion = try await chatModel.complete(try request(for: input))
        return (try read(completion, for: input), completion)
    }

    // MARK: - The session as data

    /// The most lines of one reply the log shows; the rest is cut with a note.
    static let replyLines = 60

    /// The question, its key and the attempt as one message, facts first.
    static func render(_ input: CodebaseReportInput) -> String {
        let clock = DossierRenderer.clock
        let a = input.attempt
        var out: [String] = []
        out.append("# The session")
        out.append("Question: \(input.title). Format: \(input.format.title)\(input.withAI ? ", with the assistant" : ", with no assistant"). "
            + "Language: \(input.language.displayName). Length: \(clock(a.seconds)). Kind: \(input.kind == .interview ? "an interview" : "a practice, alone").")
        out.append("## The brief (what they were shown)\n\(input.statement.trimmingCharacters(in: .whitespacesAndNewlines))")
        out.append("## Phases, and what the tests say (code's verdict; it is final)")
        for o in input.outcome {
            let phase = input.phases.first { $0.id == o.id }
            var s = "- [\(o.id)] \(o.title): " + (o.opened ? (o.passed ? "passed" : "opened, not passed") : "never opened")
            if let t = o.tests { s += "; last \(input.format.submits ? "Submit" : "run") \(t.passed)/\(t.total)" }
            if let failed = (input.format.submits ? a.submission : a.verdict)?.outcomes?.first(where: { $0.phase == o.id })?.failed {
                s += " (failed: \(failed.text))"
            }
            if let asked = o.asked { s += "; \(o.answered ?? 0) of \(asked) questions answered" }
            if let brief = phase?.brief, o.opened { s += "\n  Brief: \(brief)" }
            out.append(s)
        }
        let m = input.measures
        var measures = ["## Measures (counted by code from the work log)"]
        measures.append("- Before the first prompt: \(m.filesOpenedFirst) files opened"
            + (m.firstPrompt.map { "; first prompt at line \($0)" } ?? "; no prompt at all")
            + (m.secondsBeforeWork.map { "; first prompt or edit \(clock($0)) in" } ?? ""))
        measures.append("- Prompts \(m.prompts), runs \(m.runs), edit lines \(m.edits).")
        if !m.pastes.isEmpty {
            measures.append("- Pastes:")
            for p in m.pastes {
                var s = "  - line \(p.line): \(p.lines) lines into \(p.file), " + (p.reply.map { "from reply line \($0)" } ?? "matching nothing the assistant wrote")
                s += p.runAfter.map { "; run after it at line \($0)" } ?? "; no run before the next prompt or paste"
                if let kept = p.kept, let code = p.codeLines { s += "; \(kept) of \(code) code lines still in the project as pasted" }
                measures.append(s)
            }
        }
        if a.runs == nil { measures.append("- Which bugs were fixed when: not known, this attempt was saved before runs were kept.") }
        for b in m.bugs {
            let bug = input.bugs.first { $0.id == b.id }
            measures.append("- Bug \(b.id) (\(bug?.what ?? "")): " + (b.fixedAt.map { "fixed by the run at line \($0), " + (b.withAssistant == true ? "with the assistant since the run before" : "without asking the assistant since the run before") } ?? "not fixed"))
        }
        for t in m.traps where !t.runs.isEmpty || !t.signals.isEmpty {
            measures.append("- Trap \(t.id): " + [t.runs.isEmpty ? nil : "shown by the runs at lines \(t.runs.map(String.init).joined(separator: ", "))",
                                                   t.signals.isEmpty ? nil : "its signals at lines \(t.signals.map(String.init).joined(separator: ", "))"].compactMap { $0 }.joined(separator: "; "))
        }
        if !m.signals.isEmpty {
            measures.append("- Signals: " + m.signals.keys.sorted().map { "\($0) at \(m.signals[$0]!.map(String.init).joined(separator: ", "))" }.joined(separator: "; "))
        }
        out.append(measures.joined(separator: "\n"))

        // The work log, with the chat's words where a line is a prompt or a reply.
        let prompts = Dictionary(a.chat.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let replies = Dictionary(a.chat.compactMap { t in t.replyLine.map { ($0, t) } }, uniquingKeysWith: { first, _ in first })
        var log = ["## The work log (cite these line ids)"]
        for l in a.log {
            let head = "\(l.id) [\(clock(Double(l.at) / 1000))]"
            switch l.action {
            case .open(let file): log.append("\(head) open \(file)")
            case .say(let who, let text): log.append("\(head) \(who == .candidate ? "candidate says" : "interviewer says"): \(text)")
            case .prompt(let model, let words):
                log.append("\(head) prompt (\(model.rawValue), \(words) words): \(prompts[l.id]?.prompt ?? "")")
            case .reply(let prompt, let lines, let codeLines):
                let text = replies[l.id]?.reply.text ?? ""
                let shown = text.split(separator: "\n", omittingEmptySubsequences: false)
                let cut = shown.count > replyLines ? shown.prefix(replyLines).joined(separator: "\n") + "\n(… \(shown.count - replyLines) more lines)" : text
                log.append("\(head) reply to \(prompt) (\(lines) lines, \(codeLines) of code):\n" + cut.split(separator: "\n", omittingEmptySubsequences: false).map { "    " + $0 }.joined(separator: "\n"))
            case .copy(let reply, let block, let lines): log.append("\(head) copy block \(block + 1) of reply \(reply) (\(lines) lines)")
            case .paste(let file, let lines, let reply):
                log.append("\(head) paste \(lines) lines into \(file)" + (reply.map { ", from reply \($0)" } ?? ", their own or from elsewhere"))
            case .edit(let file, let added, let removed): log.append("\(head) edit \(file): +\(added) -\(removed)")
            case .rename(let file, let to): log.append("\(head) rename \(file) to \(to)")
            case .run(let phase, let passed, let of):
                // The cause of each failure comes with the line, so a wrong answer is never read as a speed problem.
                log.append("\(head) run (newest phase \(phase)): \(passed)/\(of) passed" + (l.failed.map { "; failed: \($0.text)" } ?? ""))
            case .phaseOpened(let phase): log.append("\(head) phase opened: \(phase)")
            case .modelSwitched(let to): log.append("\(head) model switched to \(to.rawValue)")
            case .lookup(let prompt, let tool, let target, let results):
                log.append("\(head) for prompt \(prompt), \(CodebaseLookup.compact(tool: tool, target: target, results: results))")
            case .attach(let prompt, let what, let target, let lines):
                log.append("\(head) for prompt \(prompt), \(CodebaseAttached.compact(what: what, target: target, lines: lines))")
            }
        }
        out.append(log.joined(separator: "\n"))

        if !input.explain.isEmpty {
            out.append("## Explain questions, their answers and the key")
            for q in input.explain {
                let key = input.heldBack.key(for: q.id) ?? ""
                out.append("- [\(q.id)] \(q.question)\n  Their answer: \(a.answers[q.id] ?? "(none typed)")\n  Key: \(key)")
            }
        }
        out.append("## The project at the end\n" + BuildProjectText.text(a.project))

        out.append("# The key (they never saw it)")
        out.append("## The planted bugs\n" + input.bugs.map { "- \($0.id) (phase \($0.phase)): \($0.what)" + ($0.reported.map { " Reported as: \($0)" } ?? "") + " Tests: \($0.tests.joined(separator: ", "))." }.joined(separator: "\n"))
        if let wrong = input.heldBack.wrong, !wrong.isEmpty {
            out.append("## Naive versions the last phase rejects\n" + wrong.map { "- \($0.id): \($0.idea)" }.joined(separator: "\n"))
        }
        if let d = input.dossier {
            out.append("## Traps to look for\n" + d.watch.filter { w in input.phases.contains { $0.id == w.phase } }
                .map { "- [\($0.id)] (\($0.phase)) \($0.trap)" }.joined(separator: "\n"))
            let probes = input.phases.flatMap { p in (d.probes[p.id] ?? []).map { "- (\(p.id)) \($0.ask)\n  A good answer: \($0.listen)" } }
            if !probes.isEmpty { out.append("## The interviewer's probes, with good answers\n" + probes.joined(separator: "\n")) }
        }
        if let files = input.heldBack.reference.files[input.language.rawValue], let entry = a.project.entry as String? {
            out.append("## The reference after the last phase\n" + BuildProjectText.text(BuildProject(language: input.language, files: files, entry: entry)))
        }
        if let parts = input.heldBack.chapter?.formats[input.format.rawValue]?.parts, !parts.isEmpty {
            out.append("## How a strong run goes\n" + parts.map { "### \($0.title)\n\(CodebaseRoundNotes.plainText(html: $0.html))" }.joined(separator: "\n\n"))
        }
        out.append("Write the \(input.kind == .interview ? "report" : "review").")
        return out.joined(separator: "\n\n")
    }
}
