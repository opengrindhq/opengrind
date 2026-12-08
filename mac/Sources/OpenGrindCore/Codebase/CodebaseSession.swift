import Foundation
import Observation

/// One exchange with the assistant, as the room shows it.
public struct CodebaseChatTurn: Codable, Sendable, Hashable, Identifiable {
    public enum State: Codable, Sendable, Hashable {
        case streaming, done
        case failed(String)
    }

    /// The work log id of the prompt.
    public var id: Int
    public var prompt: String
    public var model: CodebaseAssistantModel
    /// What the person attached to the prompt, as it was sent: the chat shows a line for each.
    public var attached: [CodebaseAttached] = []
    /// What the assistant looked up before it answered, in order: the chat shows a line for each.
    public var lookups: [CodebaseLookup] = []
    /// The reply with the format's rights applied: what the person sees, copies and is matched on when they paste.
    public var reply: CodebaseReply
    /// The reply as the model wrote it: what the next request sends back, so a cut note never reaches the model.
    public var raw: String = ""
    /// The work log id of the reply, once it is complete.
    public var replyLine: Int?
    public var state: State
    /// Why the reply may end before it is finished, when it may: at the output limit, or for any other reason but a finished turn
    /// (the context window, a pause, a stream that sent no ending). The room says so under it and offers Continue.
    public enum Cut: String, Codable, Sendable, Hashable {
        case limit, early

        /// The line under the reply.
        public var line: String { self == .limit ? CodebaseAssistantPrompt.cutLine : CodebaseAssistantPrompt.earlyLine }
    }

    public var cut: Cut?
}

extension CodebaseChatTurn {
    private enum Keys: String, CodingKey { case id, prompt, model, attached, lookups, reply, raw, replyLine, state, cut }

    /// Reads a turn saved before `cut` existed (and before `raw` did) as one that wasn't cut, and one saved before lookups as
    /// one that made none, and one saved before attachments as one with none.
    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: Keys.self)
        id = try c.decode(Int.self, forKey: .id)
        prompt = try c.decode(String.self, forKey: .prompt)
        model = try c.decode(CodebaseAssistantModel.self, forKey: .model)
        attached = try c.decodeIfPresent([CodebaseAttached].self, forKey: .attached) ?? []
        lookups = try c.decodeIfPresent([CodebaseLookup].self, forKey: .lookups) ?? []
        reply = try c.decode(CodebaseReply.self, forKey: .reply)
        raw = try c.decodeIfPresent(String.self, forKey: .raw) ?? ""
        replyLine = try c.decodeIfPresent(Int.self, forKey: .replyLine)
        state = try c.decode(State.self, forKey: .state)
        // `cut` was a Bool in a first build of this: true is the limit.
        if let kind = try? c.decodeIfPresent(Cut.self, forKey: .cut) {
            cut = kind
        } else if (try? c.decodeIfPresent(Bool.self, forKey: .cut)) == true {
            cut = .limit
        } else {
            cut = nil
        }
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: Keys.self)
        try c.encode(id, forKey: .id)
        try c.encode(prompt, forKey: .prompt)
        try c.encode(model, forKey: .model)
        if !attached.isEmpty { try c.encode(attached, forKey: .attached) }
        if !lookups.isEmpty { try c.encode(lookups, forKey: .lookups) }
        try c.encode(reply, forKey: .reply)
        try c.encode(raw, forKey: .raw)
        try c.encodeIfPresent(replyLine, forKey: .replyLine)
        try c.encode(state, forKey: .state)
        try c.encodeIfPresent(cut, forKey: .cut)
    }
}

extension CodebaseReply: Codable {
    private enum Keys: String, CodingKey { case text, codeBlocks, cutBlocks }
    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: Keys.self)
        text = try c.decode(String.self, forKey: .text)
        codeBlocks = try c.decode([String].self, forKey: .codeBlocks)
        cutBlocks = try c.decodeIfPresent([Int].self, forKey: .cutBlocks) ?? []
    }
    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: Keys.self)
        try c.encode(text, forKey: .text)
        try c.encode(codeBlocks, forKey: .codeBlocks)
        if !cutBlocks.isEmpty { try c.encode(cutBlocks, forKey: .cutBlocks) }
    }
}

/// A run of a Codebase project, kept with the dossier it ran on (the phases it covered).
public struct CodebaseRun: Sendable, Hashable {
    public var result: RunResult
    public var dossier: ProblemDossier
    /// Seconds into the session.
    public var at: TimeInterval
    /// The phase this run opened, if it opened one.
    public var opened: String?
    /// An app task's run: the framework's report, which the room's output lists. Nil for a project.
    public var report: AppReport?

    /// The run's failed tests by cause among `cases`: an app task's run that didn't compile counts every test as not compiled.
    public func failures(_ cases: [CaseResult]) -> CodebaseFailures {
        CodebaseFailures(cases, compileError: report != nil && result.status == .compileError)
    }

    /// Per phase, in the question's order.
    public func tallies(order: [CodebasePhase]) -> [BuildStageTally] {
        let byPhase = Dictionary(result.phaseTallies(in: dossier).map { ($0.stage, $0) }, uniquingKeysWith: { first, _ in first })
        return order.compactMap { byPhase[$0.id] }
    }

    /// Per phase, in the question's order: its examples, hidden tests and large tests, each counted over every test the run was
    /// given, so a test it never reached counts as not passed. What the result screen shows after Finish; no test is named.
    public func outcomes(order: [CodebasePhase]) -> [CodebasePhaseOutcome] {
        let passed = Set(result.testedCases.filter(\.passed).map(\.testID))
        return order.compactMap { phase in
            let tests = dossier.tests.filter { $0.stage == phase.id }
            guard !tests.isEmpty else { return nil }
            func count(_ pick: (TestCase) -> Bool) -> CodebasePhaseOutcome.Count {
                let some = tests.filter(pick)
                return .init(passed: some.filter { passed.contains($0.id) }.count, total: some.count)
            }
            let ids = Set(tests.map(\.id))
            let failures = failures(result.cases.filter { ids.contains($0.testID) })
            return CodebasePhaseOutcome(
                phase: phase.id, title: phase.title, examples: count { $0.visible && !$0.isLarge },
                hidden: count { !$0.visible && !$0.isLarge }, large: count(\.isLarge), failed: failures.isEmpty ? nil : failures)
        }
    }
}

/// One phase of a judged run (Finish's verdict, or an assessment's Submit), as the result screen and the record keep it:
/// examples, hidden tests and large tests counted apart. A hidden test is never named: its id names the edge it checks.
public struct CodebasePhaseOutcome: Codable, Sendable, Hashable {
    public struct Count: Codable, Sendable, Hashable {
        public var passed: Int
        public var total: Int
        public init(passed: Int, total: Int) { self.passed = passed; self.total = total }
    }

    public var phase: String
    public var title: String
    public var examples: Count
    public var hidden: Count
    public var large: Count
    /// Why the phase's failed tests failed, hidden and large ones counted with the rest; nil when none failed or in a record from before.
    public var failed: CodebaseFailures?

    public init(phase: String, title: String, examples: Count, hidden: Count, large: Count, failed: CodebaseFailures? = nil) {
        self.phase = phase; self.title = title; self.examples = examples; self.hidden = hidden; self.large = large; self.failed = failed
    }

    /// Every test of the phase passed.
    public var passed: Bool {
        let all = [examples, hidden, large]
        return all.reduce(0) { $0 + $1.total } > 0 && all.allSatisfy { $0.passed == $0.total }
    }
}

public enum CodebaseSessionError: Error, Sendable, Hashable, LocalizedError {
    case formatNotOffered(CodebaseFormat)
    case noProject(CodeLanguage)
    /// A With AI format needs its assistant's models; On your own must never be given any.
    case assistantMissing
    case assistantNotAllowed
    case noAssistant
    case strongNotAllowed
    case emptyPrompt
    case busy
    /// Continue, when the newest reply wasn't cut short.
    case nothingToContinue
    /// The model stopped at its output limit before writing a word: its thinking used the room.
    case outOfRoom
    /// The model stopped for another reason before writing a word (or a continuation added nothing).
    case stoppedEmpty
    /// The model declined; whatever it wrote is dropped unread.
    case declined
    case notAnAssessment
    /// Submit judges the hidden tests, so it waits until they are on this Mac.
    case hiddenTestsMissing
    case unknownQuestion(String)
    /// A kept practice brought back into a session for another question, format or language, or one already under way.
    case notThisAttempt

    public var errorDescription: String? {
        switch self {
        case .formatNotOffered(let format): "This question doesn't offer \(format.title)."
        case .noProject(let language): "This project doesn't come in \(language.displayName)."
        case .assistantMissing: "A With AI format needs the assistant's model."
        case .assistantNotAllowed: "On your own has no assistant."
        case .noAssistant: "There is no assistant in this format."
        case .strongNotAllowed: "This format has one fast model only."
        case .emptyPrompt: "Write something to ask first."
        case .busy: "The assistant is still answering."
        case .nothingToContinue: "There is no cut reply to carry on."
        case .outOfRoom: "The assistant ran out of room before it wrote anything. Ask again."
        case .stoppedEmpty: "The assistant stopped before it wrote anything. Ask again."
        case .declined: "The assistant declined to answer that."
        case .notAnAssessment: "Only an assessment has Submit."
        case .hiddenTestsMissing: "Submit needs this question's hidden tests, which aren't downloaded yet."
        case .unknownQuestion(let id): "There is no explain question \(id)."
        case .notThisAttempt: "This kept practice is for another question, format or language."
        }
    }
}

/// A Codebase practice session, with no view: the project as it is now, the phases, Run and Submit, the
/// assistant in a With AI format, the explain answers, and the work log of everything the person did. The room's views, the
/// simulated candidates and the tests all drive this one type.
///
/// What it holds is only what the room may read. What the room holds back is reached through `heldBack`, and only to show an
/// explain key in On your own after an answer; the assistant's request never has it as an input.
@MainActor
@Observable
public final class CodebaseSession {
    /// The question as this room reads it: every name filled in for `language`.
    public let question: CodebaseQuestion
    public let format: CodebaseFormat
    public let language: CodeLanguage
    /// The files as they are now.
    public private(set) var project: BuildProject
    public private(set) var progress: CodebaseProgress
    public private(set) var chat: [CodebaseChatTurn] = []
    public private(set) var log = CodebaseWorkLog()
    public private(set) var lastRun: CodebaseRun?
    /// Assessment's Submit: every hidden test, the large ones included.
    public private(set) var submission: CodebaseRun?
    /// Finish's verdict: every test of the open phases, hidden ones included. Nil until Finish, and always in an assessment,
    /// whose verdict is its Submit.
    public private(set) var verdict: CodebaseRun?
    /// The assistant's model the next prompt goes to.
    public private(set) var model: CodebaseAssistantModel = .fast
    public private(set) var isRunning = false
    public private(set) var isAsking = false
    /// The answers' keys shown so far (On your own only), by question id.
    public private(set) var revealedKeys: [String: String] = [:]
    /// Paste line id -> the text pasted: what the review compares with the project at the end.
    public private(set) var pasted: [Int: String] = [:]
    /// Every run of the open phases, by its line: the tests that passed and failed, for the review's measures.
    public private(set) var runMarks: [CodebaseRunMark] = []

    /// Told of every line the work log gains or grows (an edit joins the line before it), after it is recorded: an Interview's
    /// room passes them on to the interviewer. Never told of Submit, which is no line.
    @ObservationIgnored public var onLine: (@MainActor (CodebaseWorkLogLine) -> Void)?

    /// An app task's framework: the one whose code is `language`. Nil for a project.
    public var framework: CodebaseFramework? { question.frameworks.first { $0.language == language } }
    /// The files the candidate reads and never changes: an app task's visible test files.
    public var readOnly: Set<String> { question.readOnly(in: language) }

    /// The question as given, its names not yet filled in: a fresh attempt in another language starts from this.
    public let original: CodebaseQuestion
    @ObservationIgnored private let runner: any CodeRunner
    @ObservationIgnored private let clock: any InterviewClock
    @ObservationIgnored private let assistant: CodebaseAssistantModels?
    @ObservationIgnored private let heldBack: (@Sendable () async throws -> CodebaseHeldBack)?
    /// The question with its large tests unpacked, made the first time a run needs them.
    @ObservationIgnored private var runnable: CodebaseQuestion?

    /// - Parameters:
    ///   - assistant: the assistant's models, for a With AI format; nil for On your own, which never reaches a model.
    ///   - heldBack: loads what the room holds back; used only for On your own's explain keys.
    public init(
        question: CodebaseQuestion, format: CodebaseFormat, language: CodeLanguage, runner: any CodeRunner,
        clock: any InterviewClock = SystemClock(), assistant: CodebaseAssistantModels? = nil,
        heldBack: (@Sendable () async throws -> CodebaseHeldBack)? = nil
    ) throws {
        guard question.formats.contains(format) else { throw CodebaseSessionError.formatNotOffered(format) }
        guard let start = question.start[language] else { throw CodebaseSessionError.noProject(language) }
        if format.withAI, assistant == nil { throw CodebaseSessionError.assistantMissing }
        if !format.withAI, assistant != nil { throw CodebaseSessionError.assistantNotAllowed }
        original = question
        let filled = question.rendered(in: language)
        self.question = filled
        self.format = format
        self.language = language
        self.runner = runner
        self.clock = clock
        self.assistant = assistant
        self.heldBack = heldBack
        project = start
        progress = CodebaseProgress(question: filled, format: format)
    }

    public var rights: CodebaseAssistantRights? { format.assistant }

    /// A new attempt at the same question in `language`, for starting over in another language: the same format, runner, held-back
    /// loader and assistant models (reused, never built again), and the model the person had picked. Its project is the start of
    /// `language` and its log is empty but for a Strong pick. Throws when the project doesn't come in `language`.
    public func fresh(in language: CodeLanguage, clock: (any InterviewClock)? = nil) throws -> CodebaseSession {
        let next = try CodebaseSession(
            question: original, format: format, language: language, runner: runner, clock: clock ?? self.clock, assistant: assistant,
            heldBack: heldBack)
        if model == .strong { try? next.choose(.strong) }
        return next
    }

    /// The phases this format runs, open or not, in order.
    public var phases: [CodebasePhase] { progress.phases }

    /// The example tests of the open phases: what the tests view shows. Hidden and large tests never appear.
    public var visibleTests: [TestCase] { question.tests(ofPhases: Set(progress.open.map(\.id)), hidden: false) }

    /// The explain questions of the open explain phases.
    public var openQuestions: [CodebaseExplainQuestion] {
        progress.open.filter { $0.kind == .explain }.flatMap { question.explainQuestions(in: $0.id) }
    }

    private var now: TimeInterval { clock.now + offset }
    /// Seconds the clock is behind the attempt's own time: a resumed practice carries on from where it was kept.
    @ObservationIgnored private var offset: TimeInterval = 0

    /// Records a line and tells `onLine`.
    @discardableResult
    private func record(_ action: CodebaseAction, at seconds: TimeInterval? = nil) -> Int {
        let id = log.record(action, at: seconds ?? now)
        if let line = log.lines.last { onLine?(line) }
        return id
    }

    // MARK: - Files

    /// The person opened a file in the editor.
    public func open(file: String) {
        record(.open(file: file))
    }

    /// The person typed in a file (or made it): its whole text now. Gathered into one edit line per stretch of typing.
    public func edit(file: String, text: String) {
        guard !readOnly.contains(file) else { return }
        let old = project.files[file] ?? ""
        guard old != text || project.files[file] == nil else { return }
        let change = CodebaseWorkLog.lineChanges(from: old, to: text)
        project.files[file] = text
        record(.edit(file: file, added: change.added, removed: change.removed))
    }

    /// The person renamed or moved a file: one line, its text unchanged.
    public func rename(file: String, to new: String) {
        guard file != new, file != project.entry, !readOnly.contains(file), !readOnly.contains(new), let text = project.files.removeValue(forKey: file) else { return }
        project.files[new] = text
        record(.rename(file: file, to: new))
    }

    /// The person deleted a file.
    public func remove(file: String) {
        guard file != project.entry, !readOnly.contains(file), let old = project.files.removeValue(forKey: file) else { return }
        record(.edit(file: file, added: 0, removed: CodebaseWorkLog.lineChanges(from: old, to: "").removed))
    }

    /// The person pasted `pasted` into `file`, which now reads `text`. The paste is the assistant's when it matches one of its
    /// code blocks; the newest reply that has one is named.
    @discardableResult
    public func paste(_ pasted: String, into file: String, text: String) -> Int? {
        guard !readOnly.contains(file) else { return nil }
        project.files[file] = text
        let source = chat.reversed().first { turn in
            turn.replyLine != nil && turn.reply.codeBlocks.contains { CodebasePasteMatch.matches(pasted, block: $0) }
        }?.replyLine
        let lines = CodebaseReply.lines(of: pasted.trimmingCharacters(in: .newlines)).count
        let line = record(.paste(file: file, lines: lines, reply: source))
        self.pasted[line] = pasted
        return source
    }

    /// Copy on a reply's code block: its text, logged.
    public func copy(turn id: Int, block: Int) -> String? {
        guard let turn = chat.first(where: { $0.id == id }), let reply = turn.replyLine, turn.reply.codeBlocks.indices.contains(block) else { return nil }
        let text = turn.reply.codeBlocks[block]
        record(.copy(reply: reply, block: block, lines: CodebaseReply.lines(of: text).count))
        return text
    }

    /// A turn of the Interview transcript.
    public func say(_ who: CodebaseAction.Speaker, _ text: String) {
        record(.say(who: who, text: text))
    }

    // MARK: - Run and Submit

    /// Runs what the round shows: the open phases' examples, and an open scale or speed-up phase's large tests. A run that
    /// passes all of them opens the next phase. The hidden edge tests wait for Finish. Nil when no open phase has tests (only an
    /// explain phase is open), a run is already going, or Finish has judged.
    @discardableResult
    public func run() async -> CodebaseRun? {
        let open = progress.openTestPhases
        guard !isRunning, verdict == nil, let newest = open.last else { return nil }
        let ids = Set(open.map(\.id))
        let run = await judge(phases: ids) { $0.roundTests(ofPhases: ids) }
        guard var run else { return nil }
        let passed = run.result.testedCases.filter(\.passed).count
        let failed = run.failures(run.result.cases)
        let line = log.record(.run(phase: newest.id, passed: passed, of: run.dossier.tests.count), at: run.at, failed: failed.isEmpty ? nil : failed)
        runMarks.append(CodebaseRunMark(
            line: line, phases: open.map(\.id), passed: run.result.cases.filter(\.passed).map(\.testID),
            failed: run.result.cases.filter { !$0.passed }.map(\.testID)))
        lastRun = run
        if let recorded = log.lines.last { onLine?(recorded) }
        if let opened = progress.record(run.result, dossier: run.dossier) {
            run.opened = opened.id
            lastRun = run
            record(.phaseOpened(phase: opened.id))
        }
        lastRun = run
        return run
    }

    /// Assessment's Submit: the examples of its phases and every hidden test of the question, the scale or speed-up phase's
    /// included, though it shows no such phase. Not a run of the open phases, so it opens nothing and isn't a run line.
    public func submit() async throws -> CodebaseRun {
        guard format.submits else { throw CodebaseSessionError.notAnAssessment }
        guard !question.testsMissing else { throw CodebaseSessionError.hiddenTestsMissing }
        let shown = Set(phases.map(\.id))
        let all = Set(question.phases.filter(\.kind.hasTests).map(\.id))
        let run = await judge(phases: all) { q in
            q.tests(ofPhases: shown, hidden: false) + q.tests(ofPhases: all, examples: false)
        }
        guard let run else { throw CodebaseSessionError.busy }
        submission = run
        return run
    }

    /// Finish: the judge runs every test of the open phases, examples, hidden and large, once. That verdict is what the
    /// record keeps. An assessment's is its Submit: Finish hands the work in first if it wasn't, as an assessment does when
    /// its time ends, and judges nothing more after it. Nil without the hidden tests (nothing can count as finished on the
    /// examples alone), with no open phase that has tests, or while a run is going. Not a run line.
    @discardableResult
    public func finish() async -> CodebaseRun? {
        if format.submits {
            if submission == nil { _ = try? await submit() }
            return submission
        }
        if let verdict { return verdict }
        let open = progress.openTestPhases
        guard !question.testsMissing, !open.isEmpty else { return nil }
        let ids = Set(open.map(\.id))
        verdict = await judge(phases: ids) { $0.tests(ofPhases: ids) }
        return verdict
    }

    /// The phases the judge passed, in order: Finish's verdict's, or an assessment's Submit's (its own two phases). None before.
    public var phasesPassed: [String] {
        guard let judged = format.submits ? submission : verdict else { return [] }
        let passed = Set(judged.outcomes(order: question.phases).filter(\.passed).map(\.phase))
        return phases.map(\.id).filter(passed.contains)
    }

    private func judge(phases ids: Set<String>, tests pick: (CodebaseQuestion) -> [TestCase]) async -> CodebaseRun? {
        guard !isRunning else { return nil }
        isRunning = true
        defer { isRunning = false }
        let started = now
        if question.isApp { return await judgeApp(phases: ids, tests: pick(question), at: started) }
        let tests: [TestCase]
        let dossier: ProblemDossier
        do {
            let q = try await inflatedQuestion()
            tests = pick(q)
            dossier = q.dossier(forPhases: ids, tests: tests)
        } catch {
            let failed = RunResult(status: .internalError, language: language, cases: [], message: error.localizedDescription, wallTimeMs: 0)
            let shown = pick(question)
            return CodebaseRun(result: failed.covering(shown), dossier: question.dossier(forPhases: ids, tests: shown), at: started)
        }
        let result = await runner.run(project: project, dossier: dossier, tests: tests)
        return CodebaseRun(result: result, dossier: dossier, at: started)
    }

    /// An app task's run: the framework runs the visible test files, and the hidden ones when `tests` has a hidden test.
    private func judgeApp(phases ids: Set<String>, tests: [TestCase], at started: TimeInterval) async -> CodebaseRun {
        let dossier = question.dossier(forPhases: ids, tests: tests)
        guard let framework else {
            let failed = RunResult(status: .unavailable, language: language, cases: [], message: "This task doesn't come in \(language.displayName).", wallTimeMs: 0)
            return CodebaseRun(result: failed.covering(tests), dossier: dossier, at: started, report: AppReport.unavailable(failed.message ?? ""))
        }
        let hidden = tests.contains { !$0.visible } ? question.hiddenFiles : nil
        let sent = CodebaseAppRun.files(project: project, start: question.start[language], framework: framework, hidden: hidden)
        var report = await runner.run(app: sent.files, framework: framework.id, tests: sent.tests)
        if hidden != nil { report = CodebaseAppRun.withHiddenTests(report) }
        return CodebaseRun(result: CodebaseAppRun.result(report, tests: tests, language: language), dossier: dossier, at: started, report: report)
    }

    private func inflatedQuestion() async throws -> CodebaseQuestion {
        if let runnable { return runnable }
        let q = question
        let inflated = try await Task.detached { try q.inflated() }.value
        runnable = inflated
        return inflated
    }

    // MARK: - Explain

    /// An answer to an explain question; empty clears it. The next phase opens once every question of the phase has one.
    public func answer(_ id: String, _ text: String) throws {
        guard question.explain.contains(where: { $0.id == id }) else { throw CodebaseSessionError.unknownQuestion(id) }
        if let opened = progress.answer(id, text) { record(.phaseOpened(phase: opened.id)) }
    }

    /// On your own: an answered question's key, as a card's Reveal shows one. Nil in a With AI format, whose answers wait for
    /// the review after Finish, and before an answer.
    public func revealKey(for id: String) async throws -> String? {
        guard format == .onYourOwn, progress.answers[id] != nil, let heldBack else { return nil }
        if let shown = revealedKeys[id] { return shown }
        let key = try await heldBack().rendered(in: language, names: original.names).key(for: id)
        if let key { revealedKeys[id] = key }
        return key
    }

    // MARK: - The assistant

    /// Picks the model the next prompt goes to. Strong only where the format allows it.
    public func choose(_ next: CodebaseAssistantModel) throws {
        guard let rights else { throw CodebaseSessionError.noAssistant }
        guard next == .fast || (rights.strongOnRequest && assistant?.strong != nil) else { throw CodebaseSessionError.strongNotAllowed }
        guard next != model else { return }
        model = next
        record(.modelSwitched(to: next))
    }

    /// The model and client a turn goes to: the strong one only where the format allows it and it is picked.
    private func chosen(_ wanted: CodebaseAssistantModel, rights: CodebaseAssistantRights, assistant: CodebaseAssistantModels)
        -> (CodebaseAssistantModel, CodebaseAssistantModels.Choice) {
        wanted == .strong && rights.strongOnRequest ? (assistant.strong.map { (.strong, $0) } ?? (.fast, assistant.fast)) : (.fast, assistant.fast)
    }

    /// What a request sends for `current`: the earlier turns, the finished ones before `end`, each with what was attached to it, its
    /// lookups and its reply as the model wrote it, and the message being answered. Blocks older than the last few turns go as
    /// one-line notes (`CodebaseContext.messages`).
    private func requestTurns(before end: Int, then current: CodebaseChatTurn) -> (history: [CodebaseAssistantPrompt.Turn], prompt: String) {
        // A turn with nothing written (a reply that never came) is never sent back: an empty assistant message is refused.
        let done = chat[..<end].filter { $0.state == .done && !$0.raw.isEmpty }
        let texts = CodebaseContext.messages(done.map { ($0.prompt, $0.attached) } + [(current.prompt, current.attached)])
        let history = zip(done, texts).map { CodebaseAssistantPrompt.Turn(prompt: $1, lookups: $0.lookups, reply: $0.raw) }
        return (history, texts[texts.count - 1])
    }

    /// What `attachments` send now, each logged against `prompt`: what the newest finished block of the same thing says already
    /// goes as a note, and two chips that send the same lines send them once.
    private func attach(_ attachments: [CodebaseAttachment], prompt: Int, rights: CodebaseAssistantRights) -> [CodebaseAttached] {
        let finished = chat.filter { $0.state == .done }
        let earlier = finished.flatMap(\.attached)
        let turn = finished.count + 1
        var out: [CodebaseAttached] = []
        var seen: Set<String> = []
        for attachment in attachments {
            guard let fresh = CodebaseContext.attach(attachment, in: project, readLines: rights.readLines, turn: turn),
                  seen.insert("\(fresh.kind)|\(fresh.target)|\(fresh.from ?? 0)|\(fresh.to ?? 0)|\(fresh.body)").inserted,
                  var one = CodebaseContext.attach(attachment, in: project, readLines: rights.readLines, turn: turn, earlier: earlier) else { continue }
            one.logLine = record(one.action(prompt: prompt))
            out.append(one)
        }
        return out
    }

    /// Sends a prompt with the brief and the list of files, and what the person attached (`attaching`): a file's text, lines or a
    /// failing test, sent with the prompt and logged after it. The assistant may look things up first: a reply that is a lookup
    /// line is run on the files as they are now, kept in the turn and logged, and the model is asked again, until it answers or
    /// its lookups are spent. The answer streams into `chat`, cut where the format's rights say. A reply that stops at the
    /// output limit is kept and marked `cut`; `continueReply` carries it on.
    @discardableResult
    public func ask(_ text: String, attaching: [CodebaseAttachment] = []) async throws -> CodebaseChatTurn {
        guard let rights, let assistant else { throw CodebaseSessionError.noAssistant }
        let prompt = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !prompt.isEmpty else { throw CodebaseSessionError.emptyPrompt }
        guard !isAsking else { throw CodebaseSessionError.busy }
        let used = chosen(model, rights: rights, assistant: assistant)
        isAsking = true
        defer { isAsking = false }

        let brief = CodebaseAssistantPrompt.brief(question: question, openPhases: progress.open)
        let promptLine = record(.prompt(model: used.0, words: prompt.split(whereSeparator: \.isWhitespace).count))
        let attached = attach(attaching, prompt: promptLine, rights: rights)
        chat.append(CodebaseChatTurn(
            id: promptLine, prompt: prompt, model: used.0, attached: attached, reply: CodebaseReply(raw: "", codeBlockLines: rights.codeBlockLines),
            state: .streaming))
        let index = chat.count - 1
        let (history, sent) = requestTurns(before: index, then: chat[index])
        /// Lookups asked for after the last ones allowed: not run; the model is told none are left, and what comes next is the answer.
        var pending: String?
        while true {
            var request = try CodebaseAssistantPrompt.request(
                rights: rights, brief: brief, project: project, history: history, prompt: sent, lookups: chat[index].lookups,
                model: used.1.model, effort: used.1.effort)
            if let pending { request.messages += [.assistant(pending), .user(try CodebaseAssistantPrompt.lookupsSpent())] }
            try await receive(request, from: used.1.client, into: index, rights: rights, after: "", lookups: pending == nil)
            let lines = CodebaseLookup.lookupLines(chat[index].raw)
            guard pending == nil, !lines.isEmpty else { break }
            if CodebaseLookup.spent(chat[index].lookups) {
                pending = lines.joined(separator: "\n")
            } else {
                lookUp(lines, into: index, prompt: promptLine, rights: rights)
            }
        }
        chat[index].replyLine = record(.reply(prompt: promptLine, lines: chat[index].reply.lineCount, codeLines: chat[index].reply.codeLineCount))
        return chat[index]
    }

    /// Runs the lookups `lines` ask for on the project as it is now (`CodebaseLookup.round`), keeps them in the turn, logs them,
    /// and clears the reply for the next call. The round that spends the last lookup or the last round tells the model so.
    private func lookUp(_ lines: [String], into index: Int, prompt promptLine: Int, rights: CodebaseAssistantRights) {
        let round = CodebaseLookup.runRound(
            lines, after: chat[index].lookups, in: project, readLines: rights.readLines, spentNote: try? CodebaseAssistantPrompt.lookupsSpent())
        for var lookup in round {
            if let action = lookup.action(prompt: promptLine) { lookup.logLine = record(action) }
            chat[index].lookups.append(lookup)
        }
        chat[index].raw = ""
        chat[index].reply = CodebaseReply(raw: "", codeBlockLines: rights.codeBlockLines)
        chat[index].cut = nil
        chat[index].state = .streaming
    }

    /// Carries on the newest reply if it was cut short: the model is asked to go on from where it stopped, and what it writes
    /// is added to that same reply. The work log's line for the reply grows with it.
    @discardableResult
    public func continueReply() async throws -> CodebaseChatTurn {
        guard let rights, let assistant else { throw CodebaseSessionError.noAssistant }
        guard !isAsking else { throw CodebaseSessionError.busy }
        guard let index = chat.indices.last, chat[index].cut != nil, chat[index].state == .done, !chat[index].raw.isEmpty else {
            throw CodebaseSessionError.nothingToContinue
        }
        let used = chosen(chat[index].model, rights: rights, assistant: assistant)
        isAsking = true
        defer { isAsking = false }

        let turn = chat[index]
        let (history, sent) = requestTurns(before: index, then: turn)
        let request = try CodebaseAssistantPrompt.request(
            rights: rights, brief: CodebaseAssistantPrompt.brief(question: question, openPhases: progress.open), project: project,
            history: history, prompt: sent, lookups: turn.lookups, model: used.1.model, effort: used.1.effort,
            continuing: turn.raw)
        try await receive(request, from: used.1.client, into: index, rights: rights, after: turn.raw, lookups: false)
        if let line = chat[index].replyLine {
            log.extendReply(id: line, lines: chat[index].reply.lineCount, codeLines: chat[index].reply.codeLineCount)
            if let grown = log.lines.first(where: { $0.id == line }) { onLine?(grown) }
        }
        return chat[index]
    }

    /// Streams one reply (or the rest of one, after `before`) into `chat[index]` and reads its stop reason: stopped at the limit
    /// is kept and marked cut, a refusal is dropped, a stream that fails keeps what the turn had before it began. With `lookups`,
    /// a reply that may still turn out to be a lookup line isn't shown while it streams.
    private func receive(
        _ request: ChatRequest, from client: any ChatModel, into index: Int, rights: CodebaseAssistantRights, after before: String,
        lookups: Bool
    ) async throws {
        let wasCut = chat[index].cut
        if !before.isEmpty { chat[index].state = .streaming; chat[index].cut = nil }
        var written = ""
        var stop: ChatCompletion.StopReason?
        func show() {
            let raw = before + written
            chat[index].raw = raw
            let hidden = lookups && before.isEmpty && CodebaseLookup.mayBeLookup(raw)
            chat[index].reply = CodebaseReply(raw: hidden ? "" : raw, codeBlockLines: rights.codeBlockLines)
        }
        do {
            reading: for try await event in client.stream(request) {
                switch event {
                case .textDelta(let delta):
                    written += delta
                    show()
                    // A reply that has asked for all its lookups is read no further: leaving the stream ends the call, so what
                    // the model would write after them is neither waited for nor, where the route stops on a closed stream, paid.
                    if lookups, before.isEmpty, CodebaseLookup.lookupsComplete(written) {
                        stop = .stopSequence
                        break reading
                    }
                case .completed(let completion):
                    if !completion.text.isEmpty { written = completion.text }
                    stop = completion.stopReason
                case .firstByte:
                    break
                }
            }
        } catch {
            if before.isEmpty {
                chat[index].state = .failed(error.localizedDescription)
            } else {
                written = ""
                show()
                chat[index].state = .done
                chat[index].cut = wasCut
            }
            throw error
        }
        if stop == .refusal {
            // The API says to drop a refusal's partial text unread.
            written = ""
            show()
            if before.isEmpty {
                chat[index].state = .failed(CodebaseSessionError.declined.localizedDescription)
            } else {
                chat[index].state = .done
                chat[index].cut = wasCut
            }
            throw CodebaseSessionError.declined
        }
        show()
        let blank = written.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
        if blank, stop != .endTurn || !before.isEmpty {
            // Nothing came, whatever the reason: a first reply fails, and a continuation that adds nothing leaves the reply as it was,
            // still marked, so Continue stays and the person is told.
            let why: CodebaseSessionError = stop == .maxTokens ? .outOfRoom : .stoppedEmpty
            if before.isEmpty {
                chat[index].state = .failed(why.localizedDescription)
            } else {
                chat[index].state = .done
                chat[index].cut = wasCut
            }
            throw why
        }
        // Anything but a finished turn, or a stream that sent no ending, is a reply that may stop short of its end.
        chat[index].cut = stop == .maxTokens ? .limit : stop == .endTurn ? nil : .early
        chat[index].state = .done
    }

    // MARK: - Resuming

    /// A kept practice brought back into this new session, as `attempt()` saved it: the files, the phases open and the gate's passed
    /// ones (`gatePassed`, which the attempt's own `phasesPassed`, the judge's, doesn't keep), the answers, the chat, the work log,
    /// the runs so far, Submit's verdict, the keys already shown and the model picked. The clock carries on from the attempt's time. A
    /// reply that was still coming when it was kept ends there: cut short, with its reply line, so Continue carries it on, or, with
    /// nothing written yet, failed, so it is asked again and never sent back. Throws when the attempt is another question's,
    /// format's or language's, or this session has already begun.
    public func resume(from attempt: CodebaseAttempt, gatePassed: [String], revealedKeys: [String: String] = [:]) throws {
        guard attempt.question == question.id, attempt.format == format, attempt.language == language, attempt.project.language == language,
              log.lines.isEmpty, chat.isEmpty, lastRun == nil, !isRunning, !isAsking
        else { throw CodebaseSessionError.notThisAttempt }
        project = attempt.project
        progress.restore(openCount: attempt.phasesOpened.count, passed: gatePassed, answers: attempt.answers)
        log = CodebaseWorkLog(lines: attempt.log)
        chat = attempt.chat.map { turn in
            guard turn.state == .streaming else { return turn }
            var kept = turn
            guard !turn.raw.isEmpty else {
                kept.state = .failed(CodebaseSessionError.stoppedEmpty.localizedDescription)
                return kept
            }
            kept.state = .done
            kept.cut = .early
            if kept.replyLine == nil {
                kept.replyLine = log.record(.reply(prompt: turn.id, lines: turn.reply.lineCount, codeLines: turn.reply.codeLineCount), at: attempt.seconds)
            }
            return kept
        }
        pasted = attempt.pasted ?? [:]
        runMarks = attempt.runs ?? []
        if let kept = attempt.lastRun {
            // The dossier that run used: the phases open then, and what a Run of them judges.
            let ids = Set(runMarks.last?.phases ?? kept.phases.map(\.stage))
            lastRun = CodebaseRun(result: kept.result, dossier: question.dossier(forPhases: ids, tests: question.roundTests(ofPhases: ids)), at: kept.at)
        }
        if let submitted = attempt.submission {
            let all = Set(question.phases.filter(\.kind.hasTests).map(\.id))
            submission = CodebaseRun(result: submitted.result, dossier: question.dossier(forPhases: all, tests: question.tests(ofPhases: all)), at: submitted.at)
        }
        let picked = attempt.log.reversed().lazy.compactMap { line -> CodebaseAssistantModel? in
            if case .modelSwitched(let to) = line.action { to } else { nil }
        }.first
        if let picked, let rights, picked == .fast || (rights.strongOnRequest && assistant?.strong != nil) { model = picked }
        self.revealedKeys = format == .onYourOwn ? revealedKeys : [:]
        offset = max(0, attempt.seconds) - clock.now
    }

    // MARK: - The attempt

    /// Everything to save with the attempt, at `seconds` into it (Finish). The phases passed are the judge's (`phasesPassed`).
    public func attempt() -> CodebaseAttempt {
        var attempt = CodebaseAttempt(
            question: question.id, format: format, language: language, project: project, phasesOpened: progress.open.map(\.id),
            phasesPassed: progress.passed, answers: progress.answers, chat: chat, log: log.lines, pasted: pasted, runs: runMarks,
            lastRun: lastRun.map { CodebaseAttempt.Run($0, phases: question.phases) },
            submission: submission.map { CodebaseAttempt.Run($0, phases: question.phases) }, seconds: now)
        attempt.phasesPassed = phasesPassed
        attempt.verdict = verdict.map { CodebaseAttempt.Run($0, phases: question.phases) }
        return attempt
    }
}

/// A Codebase attempt as it is saved (`codebase.json` beside the work log).
public struct CodebaseAttempt: Codable, Sendable, Hashable {
    /// A run as the record keeps it: per phase, without the tests' inputs, which the question has.
    public struct Run: Codable, Sendable, Hashable {
        public var status: RunResult.Status
        public var phases: [BuildStageTally]
        /// Seconds into the session.
        public var at: TimeInterval
        public var result: RunResult
        /// Per phase, examples, hidden and large tests counted apart; nil in a record saved before Finish judged.
        public var outcomes: [CodebasePhaseOutcome]?

        public init(_ run: CodebaseRun, phases order: [CodebasePhase]) {
            status = run.result.status
            phases = run.tallies(order: order)
            outcomes = run.outcomes(order: order)
            at = run.at
            var slim = run.result
            // A large test's inputs and answer run to megabytes; the record needs only whether it passed.
            let large = Set(run.dossier.tests.filter { $0.timeMs != nil || !$0.visible }.map(\.id))
            for i in slim.cases.indices where large.contains(slim.cases[i].testID) {
                slim.cases[i].args = []
                if run.dossier.tests.first(where: { $0.id == slim.cases[i].testID })?.timeMs != nil { slim.cases[i].actual = nil }
            }
            result = slim
        }
    }

    public var question: String
    public var format: CodebaseFormat
    public var language: CodeLanguage
    public var project: BuildProject
    public var phasesOpened: [String]
    public var phasesPassed: [String]
    public var answers: [String: String]
    public var chat: [CodebaseChatTurn]
    public var log: [CodebaseWorkLogLine]
    /// The last run of the round: examples, and a scale or speed-up phase's large tests.
    public var lastRun: Run?
    public var submission: Run?
    /// Seconds from the start to when this was taken.
    public var seconds: TimeInterval
    /// Paste line id -> the text pasted; nil in an attempt saved before the review.
    public var pasted: [Int: String]?
    /// Every run's tests that passed and failed; nil in an attempt saved before the review.
    public var runs: [CodebaseRunMark]?

    public init(
        question: String, format: CodebaseFormat, language: CodeLanguage, project: BuildProject, phasesOpened: [String],
        phasesPassed: [String], answers: [String: String], chat: [CodebaseChatTurn], log: [CodebaseWorkLogLine],
        pasted: [Int: String]? = nil, runs: [CodebaseRunMark]? = nil, lastRun: Run?, submission: Run?, seconds: TimeInterval
    ) {
        self.question = question; self.format = format; self.language = language; self.project = project
        self.phasesOpened = phasesOpened; self.phasesPassed = phasesPassed; self.answers = answers; self.chat = chat; self.log = log
        self.pasted = pasted; self.runs = runs; self.lastRun = lastRun; self.submission = submission; self.seconds = seconds
    }
    /// Finish's verdict on every test of the open phases; nil in an assessment, before Finish, or without the hidden tests.
    public var verdict: Run? = nil

    /// The work log as `formats/worklog.schema.json` lines.
    public var workLog: CodebaseWorkLog { CodebaseWorkLog(lines: log) }
}

/// One run of the open phases as the review's measures read it: its work log line and the tests that passed and failed. Kept with
/// the attempt, never shown: the ids of hidden tests name the edge each checks.
public struct CodebaseRunMark: Codable, Sendable, Hashable {
    public var line: Int
    public var phases: [String]
    public var passed: [String]
    public var failed: [String]
    public init(line: Int, phases: [String], passed: [String], failed: [String]) {
        self.line = line; self.phases = phases; self.passed = passed; self.failed = failed
    }
}
