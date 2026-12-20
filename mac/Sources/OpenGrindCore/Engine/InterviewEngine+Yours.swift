import Foundation

/// Live try, the host's part: after a lesson's code run that failed, the learner's own code is recorded on one
/// test it failed and sent to the page by the trace call, so `run yours` can step it; the models learn of it in one line beside
/// the last test run (`formats/cues.json` reading.record, `formats/sheet.json` yours). try's runs are in `InterviewEngine+Drawing.swift`.
extension InterviewEngine {
    /// How long the host holds a code run's news, and a try cue at its word, for a recording (reading.record, reading.notRun).
    /// A record takes 44 to 94 ms (measured 15 Nov).
    static let recordHold: TimeInterval = 1.5

    /// Where the trace and args calls go: the room's chain of calls to the page. Nil records nothing.
    public func setBoardPage(_ call: BoardPageCall?) { boardPage = call }

    /// The session records runs: the record flag, a recorder and a page to send them to.
    var recordsRuns: Bool { CueRights.records(config) && deps.runRecorder != nil }

    // MARK: - The learner's run

    /// What one code run asks of the recorder (reading.record).
    enum YoursPlan: Equatable {
        /// No run comes of it and nothing is said: every test passed, the code is in a language this Mac can't record, or no test
        /// it failed was seen.
        case forget
        /// No run comes of it, and the line says why (a key of sheet.json yours.reasons).
        case noRun(test: String, why: String)
        /// Record the code on these tests, at most `recordMost`, in the order they are offered to the page.
        case record([CaseResult])
    }

    /// How many failing tests one code run records, for a page that finds nothing to step on the shorter ones (reading.record).
    static let recordMost = 3

    /// reading.record's choice: of the tests that ran and failed by a wrong answer or an error, those the learner has seen fail
    /// (every failing example, and when no example fails, the one hidden test the room shows), up to three, those whose arguments
    /// are shortest as JSON first, the earlier in run order on a tie. When every failing test seen ran out of time or memory, none,
    /// ranOut.
    static func yoursPlan(_ result: RunResult, recordable: Bool) -> YoursPlan {
        guard recordable, result.status.ranTests, !result.passedEveryTest else { return .forget }
        var seen = result.cases.filter { $0.visible && $0.ranAndFailed }
        if seen.isEmpty, let shown = result.shownFailure { seen = [shown] }
        let eligible = seen.filter { $0.status == .wrong || $0.status == .error }
        guard !eligible.isEmpty else {
            if let out = seen.first(where: { $0.status == .timeout || $0.status == .memoryLimit }) { return .noRun(test: out.testID, why: "ranOut") }
            return .forget
        }
        func length(_ c: CaseResult) -> Int { JSONValue.array(c.args).compactText.unicodeScalars.count }
        let ordered = eligible.enumerated().sorted { a, b in
            let (x, y) = (length(a.element), length(b.element))
            return x != y ? x < y : a.offset < b.offset
        }
        return .record(ordered.prefix(recordMost).map(\.element))
    }

    /// After a code run in a lesson that records: records the learner's run as reading.record says and returns once the run's
    /// news may be told to the models, the recording in or 1.5 seconds gone; the screen has the result already (`runTests`). A recording that lands later is told when it lands. Every code run
    /// sends forget, before its trace or alone when no run of theirs comes of it; a try never does.
    func recordYours(after result: RunResult, code: String, language: CodeLanguage, at: TimeInterval) async {
        guard recordsRuns, let bare = boardPage, let recorder = deps.runRecorder else { return }
        // forget takes a run of theirs off the board, so its answer carries the page's report.
        let page: BoardPageCall = { [weak self] op in
            let answer = await bare(op)
            if case .forget = op, let report = answer?.report { await self?.boardReport(report) }
            return answer
        }
        yoursGeneration += 1
        let generation = yoursGeneration
        yoursLine = nil
        yoursHeld = nil
        yoursCode = nil
        let dossier = config.dossier
        let task: Task<Void, Never>
        let recordable = await recorder.canRecord(language)
        switch Self.yoursPlan(result, recordable: recordable) {
        case .forget:
            task = onYoursChain { _ = await page(.forget) }
        case .noRun(let test, let why):
            task = onYoursChain { _ = await page(.forget) }
            yoursLanded(generation: generation, at: at, line: YoursWords.none(test: test, why: why), held: nil)
        case .record(let failed):
            yoursCode = code
            task = onYoursChain { [weak self] in
                let current: @Sendable () async -> Bool = { [weak self] in await self?.yoursGeneration == generation }
                let (line, held) = await Self.recordYoursRuns(failed, code: code, language: language, dossier: dossier,
                                                              recorder: recorder, page: page, isCurrent: current)
                await self?.yoursLanded(generation: generation, at: at, line: line, held: held)
            }
        }
        await Self.wait(for: task, until: now + Self.recordHold, clock: deps.clock)
        yoursToldGeneration = generation
    }

    /// Puts page work about the learner's runs at the end of their one chain: it starts when the work before it has ended.
    @discardableResult
    func onYoursChain(_ work: @escaping @Sendable () async -> Void) -> Task<Void, Never> {
        let earlier = yoursChain
        let task = Task {
            await earlier?.value
            await work()
        }
        yoursChain = task
        return task
    }

    /// The learner's code recorded on the tests it failed, in one call, and sent to the page one by one until it holds one: the
    /// line to tell, and the run the page holds. Forget goes first, so the page lets go of every run of their earlier code and
    /// chooses the walk afresh for this code. The next test is sent only when the page refuses the one before as nothing to step
    /// (unbound-name), which a longer input can fix; any other end is final. No run comes of a refusal, an answer the compare
    /// mode accepts (the failure did not repeat), or a run the page refuses.
    static func recordYoursRuns(_ failed: [CaseResult], code: String, language: CodeLanguage = .python, dossier: ProblemDossier,
                                recorder: any RunRecorder,
                                page: BoardPageCall, isCurrent: @Sendable () async -> Bool = { true }) async -> (line: String?, held: BoardHeld.Held?) {
        // A newer code run began while this waited its turn: its own forget follows, and nothing of this code is sent.
        guard await isCurrent() else { return (nil, nil) }
        _ = await page(.forget)
        guard let first = failed.first else { return (nil, nil) }
        let requests = failed.map { RunRecordRequest(code: code, language: language, solution: "yours", test: $0.testID, args: $0.args, stops: true) }
        let outcomes = await recorder.record(requests, dossier: dossier)
        for (index, test) in failed.enumerated() {
            let outcome = outcomes.indices.contains(index) ? outcomes[index] : .refused(code: "ranOut", why: "the recorder gave no answer")
            switch outcome {
            case .refused(let code, _):
                return (YoursWords.none(test: test.testID, why: YoursWords.reasons[code] == nil ? "error" : code), nil)
            case .recorded(let trace, let actual):
                if let actual, await accepted(actual, for: test, dossier: dossier, recorder: recorder) {
                    return (YoursWords.none(test: test.testID, why: "passed"), nil)
                }
                let run = BoardRequest.recordedRun(solution: "yours", test: test.testID, args: named(test.args, dossier: dossier),
                                                   expected: test.expected, trace: trace)
                guard await isCurrent() else { return (nil, nil) }
                switch await page(.trace(run: run))?.held {
                case .holds(let held)?:
                    return (YoursWords.held(held, trace: trace, expected: test.expected), held)
                case .refused(let code, _, _)? where code == "unbound-name" && index + 1 < failed.count:
                    continue
                case .refused(let code, _, _)?:
                    // Nothing to step on any test tried: the line names the first, the one the learner saw shortest.
                    let named = code == "unbound-name" ? first.testID : test.testID
                    return (YoursWords.none(test: named, why: code == "unbound-name" ? "unstepped" : "unseen"), nil)
                case nil:
                    return (nil, nil)
                }
            }
        }
        return (nil, nil)
    }

    /// Whether a recorded answer passes the test it failed: the same answer the code run gave was judged wrong already, so only
    /// another answer is asked of the comparator.
    static func accepted(_ actual: JSONValue, for failed: CaseResult, dossier: ProblemDossier, recorder: any RunRecorder) async -> Bool {
        if failed.status == .wrong, failed.actual == actual { return false }
        return await recorder.accepts(actual, expected: failed.expected, args: failed.args, dossier: dossier)
    }

    /// A test's arguments by parameter name, as the trace call carries them (`formats/board.schema.json` run args): a class
    /// question's are its calls and their inputs.
    static func named(_ args: [JSONValue], dossier: ProblemDossier) -> [String: JSONValue] {
        switch dossier.signature {
        case .function(let signature):
            return Dictionary(zip(signature.params.map(\.name), args), uniquingKeysWith: { first, _ in first })
        case .design:
            return args.count == 2 ? ["calls": args[0], "inputs": args[1]] : [:]
        }
    }

    /// The learner's run landed: its line goes beside the last test run, to the voice while that code run is the last and to the
    /// thinker once. Dropped when a newer code run came first.
    func yoursLanded(generation: Int, at: TimeInterval, line: String?, held: BoardHeld.Held?) {
        guard !ended, generation == yoursGeneration else { return }
        // Edited while it was recorded: the run is of code that is gone.
        if let ran = yoursCode, ran != code {
            forgetYours(because: "their code changed while it was recorded")
            return
        }
        yoursHeld = held
        guard let line else {
            logGuard("the learner's run: the board did not answer")
            return
        }
        yoursLine = (generation, line)
        yoursForThinker.append((at, line))
        logGuard("the learner's run: " + line)
        publish()
        // Landed after its code run's news: the thinker's turn for that run has gone without it, so it gets one of its own.
        if generation == yoursToldGeneration { requestThinker(.boardChanged, delay: 0) }
    }

    /// The line for the voice's state now: the learner's run of the last code run, while it is the last.
    var yoursLineNow: String? {
        guard let yoursLine, yoursLine.generation == yoursGeneration else { return nil }
        return yoursLine.line
    }

    /// The lines about the learner's run the thinker has not had; marks them told.
    func yoursForThinkerLog() -> [(at: TimeInterval, line: String)] {
        defer { yoursForThinker = [] }
        return yoursForThinker
    }

    /// Waits until `task` ends or the clock reaches `deadline`, whichever comes first. The task goes on either way.
    static func wait(for task: Task<Void, Never>, until deadline: TimeInterval, clock: any InterviewClock) async {
        let once = Once()
        await withCheckedContinuation { (continuation: CheckedContinuation<Void, Never>) in
            let sleeper = Task {
                try? await clock.sleep(until: deadline)
                if once.first() { continuation.resume() }
            }
            Task {
                await task.value
                sleeper.cancel()
                if once.first() { continuation.resume() }
            }
        }
    }
}

/// True for the first caller only.
private final class Once: @unchecked Sendable {
    private let lock = NSLock()
    private var done = false

    func first() -> Bool {
        lock.lock(); defer { lock.unlock() }
        if done { return false }
        done = true
        return true
    }
}

/// What became of a try cue's run (`formats/cues.json` reading.notRun).
enum TryRun: Sendable, Hashable {
    /// Asked of the page, or being recorded.
    case asking
    /// The page holds the run: the cue goes.
    case ready
    /// No run: the cue is dropped with not-run, and this says why.
    case failed(String)
    /// The page refused the cue when asked, "<code>: <hint>": told as the page's results are.
    case refused(String)
}

/// The words of `formats/sheet.json` yours, and how a value is written in them (report.run's value, `formats/figure.json`
/// steps.words), from the bundled copy.
enum YoursWords {
    private static let sheet: JSONValue = {
        guard let data = try? BoardFormats.data("sheet"), let sheet = try? JSONValue.parse(data) else {
            fatalError("the bundled Formats/sheet.json can't be read")
        }
        return sheet
    }()

    private static func word(_ key: String) -> String {
        guard let word = sheet["yours"]?[key]?.stringValue else { fatalError("the bundled Formats/sheet.json has no yours.\(key)") }
        return word
    }

    /// yours.reasons: why no run came, by the recorder's code or the host's own.
    static let reasons: [String: String] = (sheet["yours"]?["reasons"]?.objectValue ?? [:]).compactMapValues(\.stringValue)

    /// report.run.longest: a value's words longer than this are cut to one less and end in an ellipsis.
    static let longest: Int = Int(sheet["report"]?["run"]?["longest"]?.intValue ?? 40)

    static func fill(_ text: String, _ slots: [String: String]) -> String {
        slots.reduce(text) { $0.replacingOccurrences(of: "{\($1.key)}", with: $1.value) }
    }

    /// none: no run of their code on that test, and why.
    static func none(test: String, why: String) -> String {
        fill(word("none"), ["test": test, "why": reasons[why] ?? reasons["error"] ?? why])
    }

    /// ready or stopped, from the page's held answer and the run's trace: stopped when its last frame holds an error, ready when
    /// the trace has a result. Nil when it has neither.
    static func held(_ held: BoardHeld.Held, trace: JSONValue, expected: JSONValue) -> String? {
        let session = sheet["session"]
        // A class's run steps a call the test makes each: no function is named.
        let by = held.walk.steps != "call" ? session?["byLoop"]?.stringValue ?? ""
            : held.walk.fn.map { (session?["byCall"]?.stringValue ?? "").replacingOccurrences(of: "{fn}", with: $0) }
                ?? session?["byOperation"]?.stringValue ?? ""
        var slots = ["test": held.test, "steps": String(held.steps), "by": by,
                     "shows": held.shows.joined(separator: session?["join"]?["list"]?.stringValue ?? ", "),
                     "expected": cut(words(expected))]
        if let error = trace["frames"]?.arrayValue?.last?["error"]?.stringValue {
            slots["error"] = cut(error)
            return fill(word("stopped"), slots)
        }
        guard let result = trace["result"] else { return nil }
        slots["value"] = cut(words(result))
        return fill(word("ready"), slots)
    }

    /// Words longer than report.run.longest, cut to one less with an ellipsis. Counted in code points.
    static func cut(_ text: String) -> String {
        let scalars = text.unicodeScalars
        guard scalars.count > longest else { return text }
        return String(String.UnicodeScalarView(scalars.prefix(longest - 1))) + "…"
    }

    /// A value as steps.words writes it: a number in its shortest form, a text in double quotes, a list in square brackets and
    /// a map in curly brackets, items joined by a comma and a space, an endless number as the infinity sign.
    static func words(_ value: JSONValue) -> String {
        switch value {
        case .null: return "null"
        case .bool(let b): return b ? "true" : "false"
        case .int(let i): return String(i)
        case .double(let d):
            if d.isInfinite { return d > 0 ? "∞" : "-∞" }
            if d == d.rounded(), abs(d) < 1e15 { return String(Int64(d)) }
            return String(d)
        case .string(let s): return "\"" + s + "\""
        case .array(let items): return "[" + items.map(words).joined(separator: ", ") + "]"
        case .object(let fields):
            if fields.count == 1, let mark = fields["$"]?.stringValue, mark == "inf" || mark == "-inf" { return mark == "inf" ? "∞" : "-∞" }
            return "{" + fields.keys.sorted().map { "\"\($0)\": \(words(fields[$0] ?? .null))" }.joined(separator: ", ") + "}"
        }
    }
}
