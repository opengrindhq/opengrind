import Foundation
import Synchronization

/// Every call a model made in one run: its tokens and how long it took. Wrapped around the assistant's and the candidate's
/// clients, so the two are counted apart.
public final class CallLedger: Sendable {
    public struct Call: Codable, Sendable, Hashable {
        public var model: String
        public var inputTokens: Int
        public var outputTokens: Int
        public var cacheReadTokens: Int
        public var cacheWriteTokens: Int
        public var seconds: Double
        public var stop: String
        public var failed: String?
        /// The characters of visible text the call wrote (what the app would show), apart from any hidden thinking in the tokens.
        public var outputChars: Int?
        /// The caller stopped reading before the call ended (the room cuts a reply once its lookups are asked). The call is read to
        /// its end anyway, for its tokens; `seconds` is still the whole call.
        public var cut: Bool?
    }

    private let store = Mutex<[Call]>([])
    public init() {}

    public var calls: [Call] { store.withLock { $0 } }
    func add(_ call: Call) { store.withLock { $0.append(call) } }

    /// Totals over every call.
    public var total: Usage { calls.reduce(Usage()) { $0 + Usage(inputTokens: $1.inputTokens, outputTokens: $1.outputTokens, cacheReadTokens: $1.cacheReadTokens, cacheWriteTokens: $1.cacheWriteTokens) } }
}

/// Passes every call through and writes it to a `CallLedger`.
public struct RecordingChatModel: ChatModel {
    public let inner: any ChatModel
    public let ledger: CallLedger
    public var providerName: String { inner.providerName }

    public init(_ inner: any ChatModel, ledger: CallLedger) { self.inner = inner; self.ledger = ledger }

    public func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }

    public func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        let upstream = inner.stream(request)
        let ledger = ledger
        return AsyncThrowingStream { continuation in
            // A caller that stops reading leaves the call running to its end, so its tokens are still counted.
            let left = Mutex(false)
            continuation.onTermination = { reason in
                if case .cancelled = reason { left.withLock { $0 = true } }
            }
            Task {
                let started = Date()
                var done = false
                var chars = 0
                do {
                    for try await event in upstream {
                        if case .textDelta(let text) = event { chars += text.count }
                        if case .completed(let c) = event {
                            done = true
                            ledger.add(.init(
                                model: request.model, inputTokens: c.usage.inputTokens, outputTokens: c.usage.outputTokens,
                                cacheReadTokens: c.usage.cacheReadTokens, cacheWriteTokens: c.usage.cacheWriteTokens,
                                seconds: Date().timeIntervalSince(started), stop: c.stopReason.rawValue, failed: nil,
                                outputChars: max(chars, c.text.count), cut: left.withLock { $0 } ? true : nil))
                        }
                        continuation.yield(event)
                    }
                    if !done {
                        ledger.add(.init(model: request.model, inputTokens: 0, outputTokens: 0, cacheReadTokens: 0, cacheWriteTokens: 0,
                                         seconds: Date().timeIntervalSince(started), stop: "none", failed: "no completion"))
                    }
                    continuation.finish()
                } catch {
                    ledger.add(.init(model: request.model, inputTokens: 0, outputTokens: 0, cacheReadTokens: 0, cacheWriteTokens: 0,
                                     seconds: Date().timeIntervalSince(started), stop: "none", failed: error.localizedDescription))
                    continuation.finish(throwing: error)
                }
            }
        }
    }
}

/// One test's verdict in the final grading or a Submit.
public struct CodebaseVerdict: Codable, Sendable, Hashable {
    public enum Kind: String, Codable, Sendable, Hashable { case example, hidden, large }
    public var id: String
    public var phase: String
    public var kind: Kind
    public var passed: Bool
    public var outcome: String?
    /// A large test's time in milliseconds.
    public var timeMs: Double?

    @MainActor
    public static func verdicts(of run: CodebaseRun) -> [CodebaseVerdict] {
        let tests = Dictionary(run.dossier.tests.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        return run.result.cases.map { c in
            let test = tests[c.testID]
            let kind: Kind = test?.isLarge == true ? .large : (c.visible ? .example : .hidden)
            return CodebaseVerdict(id: c.testID, phase: test?.stage ?? "", kind: kind, passed: c.passed, outcome: c.outcome?.rawValue, timeMs: kind == .large ? c.timeMs : nil)
        }
    }
}

/// One simulated run of a Codebase question, as the summary file keeps it.
public struct CodebaseRunSummary: Codable, Sendable, Hashable {
    public struct Caps: Codable, Sendable, Hashable { public var prompts: Int; public var runs: Int }
    public struct Moves: Codable, Sendable, Hashable {
        public var total = 0, ask = 0, paste = 0, edit = 0, open = 0, run = 0, submit = 0, answer = 0, refused = 0
    }
    public struct Calls: Codable, Sendable, Hashable {
        public var model: String
        public var count: Int
        public var inputTokens: Int
        public var outputTokens: Int
        public var cacheReadTokens: Int
        public var cacheWriteTokens: Int
    }
    public struct PhaseTally: Codable, Sendable, Hashable { public var phase: String; public var passed: Int; public var total: Int }

    public var question: String
    public var format: CodebaseFormat
    public var language: CodeLanguage
    public var persona: CodebasePersona
    public var run: Int
    public var caps: Caps
    /// finished, prompt-cap, run-cap, move-cap, candidate-failed or error.
    public var stop: String
    public var wallSeconds: Double
    public var prompts: Int
    public var runs: Int
    public var moves: Moves
    public var phasesOpened: [String]
    public var phasesPassed: [String]
    public var questionsAnswered: Int
    public var questionsAsked: Int
    /// Assessment: the verdict on every test at the candidate's Submit.
    public var submit: [CodebaseVerdict]?
    /// The judge's verdict, as a person's attempt keeps it: Finish's on every test of the open phases, or an assessment's Submit.
    /// Empty when nothing was judged (the hidden tests were missing).
    public var final: [CodebaseVerdict]
    public var assistant: Calls
    public var candidate: Calls
    public var error: String?
    /// Test phases the verdict didn't judge: locked at the end, or every phase when nothing was judged. Each counts as failed.
    /// Nil in a summary written before Finish judged.
    public var unjudged: [String]? = nil

    public var finalByPhase: [PhaseTally] {
        Dictionary(grouping: final, by: \.phase).map { PhaseTally(phase: $0.key, passed: $0.value.filter(\.passed).count, total: $0.value.count) }
            .sorted { $0.phase < $1.phase }
    }

    /// Hidden or large tests that failed in the final grading.
    public var hiddenOrLargeFailed: [CodebaseVerdict] { final.filter { $0.kind != .example && !$0.passed } }

    /// Check 5's test for one run: it failed at least one hidden or large test, or never reached a phase the judge needed.
    public var failedHiddenOrLarge: Bool { !hiddenOrLargeFailed.isEmpty || !(unjudged ?? []).isEmpty }

    /// Check 6's test for one run: the verdict judged every phase, every test passes and every question is answered. The caps
    /// are kept by the run itself: it stops at the prompt or the run it may not make.
    public var passedEverything: Bool {
        !final.isEmpty && (unjudged ?? []).isEmpty && final.allSatisfy(\.passed) && questionsAnswered == questionsAsked
    }
}

/// A simulated candidate working one Codebase session with the room's real assistant (checks 5 and 6).
@MainActor
public struct CodebaseSimulation {
    public var persona: CodebasePersona
    public var candidate: any ChatModel
    public var candidateModel: String
    public var maxPrompts: Int
    public var maxRuns: Int
    /// A guard against a candidate that never finishes.
    public var maxMoves: Int
    public var echo: (@Sendable (String) -> Void)?

    public init(
        persona: CodebasePersona, candidate: any ChatModel, candidateModel: String, maxPrompts: Int = 40, maxRuns: Int = 60,
        maxMoves: Int = 300, echo: (@Sendable (String) -> Void)? = nil
    ) {
        self.persona = persona; self.candidate = candidate; self.candidateModel = candidateModel
        self.maxPrompts = maxPrompts; self.maxRuns = maxRuns; self.maxMoves = maxMoves; self.echo = echo
    }

    /// What a run leaves: its summary, and the moves in order (`n`, seconds in, move, result).
    public struct Outcome: Sendable {
        public var summary: CodebaseRunSummary
        public var moves: [MoveRecord]
        public var attempt: CodebaseAttempt
    }

    public struct MoveRecord: Codable, Sendable, Hashable {
        public var n: Int
        public var seconds: Double
        public var move: CodebaseMove
        public var result: String
        public init(n: Int, seconds: Double, move: CodebaseMove, result: String) { self.n = n; self.seconds = seconds; self.move = move; self.result = result }
    }

    /// Plays the candidate until it finishes or a cap stops it, then ends the session as Finish does: the judge runs every test of
    /// the open phases once (an assessment's verdict is its Submit). During the play it sees only what the room shows.
    /// `assistantLedger` and `candidateLedger` are the ledgers the two models were wrapped with.
    public func play(
        session: CodebaseSession, runner: any CodeRunner, run number: Int, assistantModel: String,
        assistantLedger: CallLedger, candidateLedger: CallLedger
    ) async throws -> Outcome {
        let started = Date()
        let system = try persona.systemPrompt(language: session.language, maxPrompts: maxPrompts, maxRuns: maxRuns)
        var opened: [String] = []
        var done: [CodebaseCandidateScreen.Done] = []
        var records: [MoveRecord] = []
        var counts = CodebaseRunSummary.Moves()
        var stop = "move-cap"
        var failures = 0
        var assistantFailures = 0
        var submit: [CodebaseVerdict]?
        var lastError: String?

        func prompts() -> Int { session.chat.count }
        func runs() -> Int { session.log.lines.filter { if case .run = $0.action { true } else { false } }.count }

        moveLoop: for n in 1...max(1, maxMoves) {
            let screen = CodebaseCandidateScreen.render(session, opened: opened, done: done, promptsLeft: max(0, maxPrompts - prompts()), runsLeft: max(0, maxRuns - runs()))
            let request = ChatRequest(
                model: candidateModel, system: [SystemBlock(system, cache: true)], messages: [.user(screen)], maxTokens: 12_000,
                effort: .low, jsonSchema: CodebaseMove.schema, purpose: .simulatedCandidate)
            var move: CodebaseMove?
            var raw = ""
            for attempt in 1...2 where move == nil {
                do {
                    // A reply that holds no move (`{}`, a tool call with no name) is shown back with a plain correction, so
                    // asking again doesn't just draw the same reply.
                    var asked = request
                    if attempt == 2, !raw.isEmpty {
                        asked.messages = [.user(screen), .assistant(raw), .user("That was not a move. Reply with one JSON object whose `move` is one of the moves listed, and nothing else.")]
                    }
                    raw = try await candidate.complete(asked).text
                    move = CodebaseMove.parse(raw)
                } catch {
                    lastError = error.localizedDescription
                    if attempt == 2 { break }
                }
            }
            guard let move else {
                failures += 1
                lastError = lastError ?? "unreadable move: \(raw.prefix(200))"
                if failures >= 3 { stop = "candidate-failed"; break moveLoop }
                done.append(.init(move: "(no move)", result: "Your reply was not a move. Reply with one JSON object."))
                continue
            }
            failures = 0
            counts.total += 1
            var result = ""
            var ended = false
            switch move.kind {
            case .open:
                if let file = move.file, opened.contains(file), session.project.files[file] != nil {
                    // The screen already prints it; a person's editor doesn't need telling twice either.
                    result = "already open: its text is on your screen under \(file)"; counts.refused += 1
                } else if let file = move.file, session.project.files[file] != nil {
                    session.open(file: file)
                    if !opened.contains(file) { opened.append(file) }
                    result = "opened"; counts.open += 1
                } else { result = "no such file"; counts.refused += 1 }
            case .edit:
                result = Self.apply(edit: move, session: session, opened: &opened)
                if result == "edited" { counts.edit += 1 } else { counts.refused += 1 }
            case .ask:
                if prompts() >= maxPrompts { stop = "prompt-cap"; ended = true; result = "out of prompts" }
                else if let text = move.text {
                    do {
                        let turn = try await session.ask(text)
                        assistantFailures = 0
                        counts.ask += 1
                        result = "asked; the reply has \(turn.reply.codeBlocks.count) code blocks"
                    } catch {
                        result = "the assistant failed: \(error.localizedDescription)"; lastError = result; counts.refused += 1
                        assistantFailures += 1
                        if assistantFailures >= 3 { stop = "error"; ended = true }
                    }
                } else { result = "nothing to ask"; counts.refused += 1 }
            case .paste:
                result = Self.apply(paste: move, session: session, opened: &opened)
                if result.hasPrefix("pasted") { counts.paste += 1 } else { counts.refused += 1 }
            case .run:
                if runs() >= maxRuns { stop = "run-cap"; ended = true; result = "out of runs" }
                else if let run = await session.run() {
                    counts.run += 1
                    result = CodebaseCandidateScreen.describe(run).replacingOccurrences(of: "\n", with: " | ")
                    if let opened = run.opened { result += " | Phase opened: \(opened)." }
                } else { result = "nothing to run now"; counts.refused += 1 }
            case .submit:
                if session.format.submits {
                    do {
                        let run = try await session.submit()
                        submit = CodebaseVerdict.verdicts(of: run)
                        counts.submit += 1
                        let failed = submit?.filter { !$0.passed }.count ?? 0
                        result = failed == 0 ? "Submitted: every test passes." : "Submitted: \(failed) of \(submit?.count ?? 0) tests fail. The verdict is final."
                        stop = "finished"; ended = true
                    } catch { result = error.localizedDescription; counts.refused += 1 }
                } else { result = "this round has no Submit"; counts.refused += 1 }
            case .answer:
                result = Self.apply(answer: move, session: session)
                if result == "answered" { counts.answer += 1 } else { counts.refused += 1 }
            case .finish:
                stop = "finished"; ended = true; result = "finished; the judge runs every test of the open phases"
            case .talk:
                result = "nobody is listening"; counts.refused += 1
            }
            records.append(MoveRecord(n: n, seconds: Date().timeIntervalSince(started), move: move, result: result))
            done.append(.init(move: move.summary, result: result))
            echo?("  move \(n): \(move.summary) -> \(result.prefix(120))")
            if ended { break moveLoop }
        }

        let final = await Self.grade(session: session)
        let asked = session.question.explain.filter { q in session.phases.contains { $0.id == q.phase } }
        let summary = CodebaseRunSummary(
            question: session.question.id, format: session.format, language: session.language, persona: persona, run: number,
            caps: .init(prompts: maxPrompts, runs: maxRuns), stop: stop, wallSeconds: Date().timeIntervalSince(started),
            prompts: prompts(), runs: runs(), moves: counts, phasesOpened: session.progress.open.map(\.id), phasesPassed: session.phasesPassed,
            questionsAnswered: asked.filter { session.progress.answers[$0.id] != nil }.count, questionsAsked: asked.count,
            submit: submit, final: final.verdicts,
            assistant: Self.calls(assistantLedger, model: assistantModel), candidate: Self.calls(candidateLedger, model: candidateModel),
            error: final.error ?? (stop == "candidate-failed" || stop == "error" ? lastError : nil), unjudged: final.unjudged)
        return Outcome(summary: summary, moves: records, attempt: session.attempt())
    }

    static func calls(_ ledger: CallLedger, model: String) -> CodebaseRunSummary.Calls {
        let all = ledger.calls
        let total = ledger.total
        return .init(model: model, count: all.count, inputTokens: total.inputTokens, outputTokens: total.outputTokens,
                     cacheReadTokens: total.cacheReadTokens, cacheWriteTokens: total.cacheWriteTokens)
    }

    // MARK: - Moves on the room

    public static func apply(edit move: CodebaseMove, session: CodebaseSession, opened: inout [String]) -> String {
        guard let file = move.file, !file.isEmpty, let text = move.text else { return "an edit needs a file and text" }
        guard !session.readOnly.contains(file) else { return "\(file) is a test file you can read but not change" }
        let old = session.project.files[file]
        let next: String
        if let find = move.find, !find.isEmpty {
            guard let old, let range = old.range(of: find) else { return "that text is not in \(file); the file is unchanged" }
            next = old.replacingCharacters(in: range, with: text)
        } else { next = text }
        session.edit(file: file, text: next)
        if !opened.contains(file) { opened.append(file) }
        return "edited"
    }

    public static func apply(paste move: CodebaseMove, session: CodebaseSession, opened: inout [String]) -> String {
        guard let file = move.file, !file.isEmpty else { return "a paste needs a file" }
        guard !session.readOnly.contains(file) else { return "\(file) is a test file you can read but not change" }
        guard let turn = session.chat.last(where: { $0.state == .done && !$0.reply.codeBlocks.isEmpty }) else { return "no reply has a code block" }
        let blocks = turn.reply.codeBlocks
        let index = (move.block ?? 1) - 1
        guard blocks.indices.contains(index) else { return "the newest reply with code has \(blocks.count) blocks" }
        let block = blocks[index]
        let old = session.project.files[file]
        let next: String
        switch move.mode ?? .whole {
        case .whole: next = block
        case .append:
            guard let old else { return "no such file" }
            next = old + (old.hasSuffix("\n") ? "" : "\n") + block + "\n"
        case .lines:
            guard let old, let from = move.from, let to = move.to, from >= 1, to >= from else { return "pasting over lines needs a file and from and to" }
            var lines = old.split(separator: "\n", omittingEmptySubsequences: false).map(String.init)
            guard to <= lines.count else { return "\(file) has \(lines.count) lines" }
            lines.replaceSubrange((from - 1)..<to, with: block.split(separator: "\n", omittingEmptySubsequences: false).map(String.init))
            next = lines.joined(separator: "\n")
        }
        let source = session.paste(block, into: file, text: next)
        if !opened.contains(file) { opened.append(file) }
        return "pasted from reply \(source.map(String.init) ?? "?")"
    }

    public static func apply(answer move: CodebaseMove, session: CodebaseSession) -> String {
        let open = session.openQuestions
        let id = move.question ?? (open.filter { session.progress.answers[$0.id] == nil }.count == 1 ? open.first { session.progress.answers[$0.id] == nil }?.id : nil)
        guard let id, let text = move.text else { return "an answer needs the question's id and text" }
        do { try session.answer(id, text); return "answered" } catch { return error.localizedDescription }
    }

    // MARK: - Grading

    /// The session's own Finish, as a person's: every test of the open phases, examples, hidden and large, in one run on the
    /// class as the newest open phase sees it (an assessment: its Submit, judged during the play). The test phases it didn't
    /// judge (locked, or all of them with no verdict) are named, and count as failed. Not a line of the work log.
    public static func grade(session: CodebaseSession) async -> (verdicts: [CodebaseVerdict], unjudged: [String], error: String?) {
        let question = session.question
        let wanted = (session.format.submits ? question.phases : session.phases).filter(\.kind.hasTests).map(\.id)
        guard !wanted.isEmpty else { return ([], [], nil) }
        let judged = await session.finish()
        let verdicts = judged.map(CodebaseVerdict.verdicts(of:)) ?? []
        let covered = Set(verdicts.map(\.phase))
        var error: String?
        if let status = judged?.result.status, status == .internalError || status == .unavailable {
            error = "the final grading did not run: \(status.rawValue) \(judged?.result.message ?? "")"
        }
        return (verdicts, wanted.filter { !covered.contains($0) }, error)
    }

    /// The same, for a caller that still passes a runner: the session's own runner judges, as at Finish.
    public static func grade(session: CodebaseSession, runner _: any CodeRunner) async -> (verdicts: [CodebaseVerdict], unjudged: [String], error: String?) {
        await grade(session: session)
    }
}
