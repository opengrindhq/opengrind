import Foundation
import OpenGrindCore

/// One paid model call made by a developer command (`opengrind dev call`), sent through the app's own clients, with a hard
/// cap on what all such calls may spend together. The cap is kept in an append-only ledger file: before a call, the spend
/// the ledger already holds plus the call's worst case must stay within the cap, or the call is never sent. The worst case
/// is written to the ledger before the request goes out and settled after it, so a call that is killed, cut or never
/// settled stays charged at its worst case.
///
/// The key never passes through here as text: `makeModel` builds a client the way the app does, and it reads the key.
public enum DevCall {
    /// No cap may be set above this: the maintainer's limit for all paid testing (docs/mac/modules/cli.md § dev).
    public static let ceilingUSD = 3.00
    public static let defaultCapUSD = 2.50
    /// Characters a token, for a worst case. The densest prompts the app has measured (report requests: code, JSON schema,
    /// timestamps) came to 2.72; 2 leaves a margin of a third for denser text.
    public static let worstCharactersPerToken = 2.0
    /// Tokens the provider adds that the request's text doesn't show (structured-output instructions, message framing).
    public static let worstOverheadTokens = 500
    /// The one ledger every paid developer call adds to, whichever worktree or script runs it, so the cap counts all of them.
    public static var standardLedger: URL {
        OpenGrindPaths.standard.root.appending(path: "dev-ledger.jsonl", directoryHint: .notDirectory)
    }

    /// What a job file holds. Every field is what the app would put in a `ChatRequest`.
    public struct Job: Codable, Sendable, Hashable {
        public var id: String?
        /// anthropic (the default), gemini, openai, openrouter or groq.
        public var provider: String?
        public var model: String
        public var system: String
        /// A prompt-cache breakpoint after the system prompt, as the app's calls put one.
        public var cacheSystem: Bool?
        /// The one user message; or `messages` for a conversation (a retry that shows the model its first answer).
        public var user: String?
        public var messages: [Message]?
        public var effort: Effort?
        /// on (adaptive), off (disabled) or default (left to the provider).
        public var thinking: String?
        public var maxTokens: Int
        /// A JSON schema for structured output.
        public var schema: JSONValue?

        public struct Message: Codable, Sendable, Hashable {
            public var role: String
            public var text: String
            public init(role: String, text: String) { self.role = role; self.text = text }
        }

        public init(
            id: String? = nil, provider: String? = nil, model: String, system: String, cacheSystem: Bool? = true,
            user: String? = nil, messages: [Message]? = nil, effort: Effort? = nil, thinking: String? = nil,
            maxTokens: Int, schema: JSONValue? = nil
        ) {
            self.id = id; self.provider = provider; self.model = model; self.system = system; self.cacheSystem = cacheSystem
            self.user = user; self.messages = messages; self.effort = effort; self.thinking = thinking
            self.maxTokens = maxTokens; self.schema = schema
        }

        public var modelProvider: ModelProvider? { ModelProvider(name: provider ?? "anthropic") }
    }

    public enum Failure: Error, LocalizedError, Equatable {
        case badJob(String)
        case unpriced(String)
        case overCap(spent: Double, worst: Double, cap: Double)
        case capAboveCeiling(Double)
        case noKey(String)
        case ledger(String)
        /// A settled call cost more than its worst case, so the bound itself is wrong.
        case boundBroken(String)
        /// The reply's file (or the folder kept for replies that can't be written there) can't be written. Nothing was sent.
        case output(String)
        /// A paid reply couldn't be written to its file. `kept` is where it was saved instead; when that failed too,
        /// `reply` holds it, for the command to print.
        case replyNotSaved(out: String, why: String, kept: String?, reply: String?)

        public var errorDescription: String? {
            switch self {
            case .badJob(let why): "The job file can't be sent: \(why)"
            case .unpriced(let model): "No price is known for \(model), so its worst case can't be bounded. Nothing was sent."
            case .overCap(let spent, let worst, let cap):
                String(format: "Refused: the ledger holds $%.4f, and this call could cost up to $%.4f, which would pass the cap of $%.2f. Nothing was sent.", spent, worst, cap)
            case .capAboveCeiling(let cap):
                String(format: "A cap of $%.2f is above the $%.2f all paid testing may spend.", cap, DevCall.ceilingUSD)
            case .noKey(let provider): "No API key for \(provider) in the Keychain or the environment. Nothing was sent."
            case .ledger(let why): "The ledger can't be used: \(why)"
            case .boundBroken(let job):
                "Refused: \(job) cost more than its worst case, so the worst-case rule is wrong. Fix it before any other call. Nothing was sent."
            case .output(let why): "Refused: \(why). Nothing was sent."
            case .replyNotSaved(let out, let why, let kept, _):
                if let kept {
                    "The call was paid for, but its reply couldn't be written to \(out) (\(why)). The reply is kept at \(kept)."
                } else {
                    "The call was paid for, but its reply couldn't be written to \(out) (\(why)), nor kept beside the ledger. The reply is printed below."
                }
            }
        }
    }

    /// The request the app would send for `job`.
    public static func request(for job: Job) throws -> ChatRequest {
        guard job.modelProvider != nil else { throw Failure.badJob("unknown provider \(job.provider ?? "")") }
        guard !job.model.trimmingCharacters(in: .whitespaces).isEmpty else { throw Failure.badJob("no model") }
        guard job.maxTokens > 0 else { throw Failure.badJob("maxTokens must be above 0") }
        let thinking: ThinkingMode
        switch job.thinking ?? "default" {
        case "on": thinking = .adaptive
        case "off": thinking = .disabled
        case "default": thinking = .providerDefault
        case let other: throw Failure.badJob("thinking is on, off or default, not \(other)")
        }
        let messages: [ChatMessage]
        switch (job.user, job.messages) {
        case (let user?, nil): messages = [.user(user)]
        case (nil, let list?) where !list.isEmpty:
            messages = try list.map { m in
                switch m.role {
                case "user": return .user(m.text)
                case "assistant": return .assistant(m.text)
                default: throw Failure.badJob("a message's role is user or assistant, not \(m.role)")
                }
            }
        default: throw Failure.badJob("give either user or messages")
        }
        guard messages.last?.role == .user else { throw Failure.badJob("the last message must be the user's") }
        return ChatRequest(
            model: job.model, system: [SystemBlock(job.system, cache: job.cacheSystem ?? true)], messages: messages,
            maxTokens: job.maxTokens, thinking: thinking, effort: job.effort, jsonSchema: job.schema, purpose: .other)
    }

    /// The most a request can be billed at list prices: every input token priced as a cache write (or as input, if that
    /// costs more), at most `worstCharactersPerToken` characters a token plus the overhead, and the whole output limit.
    public struct WorstCase: Codable, Sendable, Hashable {
        public var inputTokens: Int
        public var outputTokens: Int
        public var costUSD: Double
    }

    public static func worstCase(of request: ChatRequest, on date: Date = Date()) throws -> WorstCase {
        guard let pricing = Pricing.pricing(for: request.model, on: date) else { throw Failure.unpriced(request.model) }
        var characters = request.system.reduce(0) { $0 + $1.text.utf8.count }
        characters += request.messages.reduce(0) { $0 + $1.text.utf8.count }
        if let schema = request.jsonSchema, let data = try? JSONEncoder().encode(schema) { characters += data.count }
        let input = Int((Double(characters) / worstCharactersPerToken).rounded(.up)) + worstOverheadTokens
        let usage = pricing.cacheWriteMultiplier > 1
            ? Usage(outputTokens: request.maxTokens, cacheWriteTokens: input)
            : Usage(inputTokens: input, outputTokens: request.maxTokens)
        return WorstCase(inputTokens: input, outputTokens: request.maxTokens, costUSD: pricing.cost(of: usage))
    }

    /// One line of the ledger. Each call writes two: `reserved` at its worst case before it is sent, then `settled` at
    /// what it cost. A call that failed after it was sent is settled at its worst case: what it cost is unknown.
    public struct Entry: Codable, Sendable, Hashable {
        public var time: Date
        public var job: String?
        /// The call both lines belong to.
        public var call: String?
        /// reserved or settled.
        public var state: String?
        public var model: String
        public var usage: Usage?
        public var costUSD: Double
        public var worstCaseUSD: Double
        public var charged: String
        public var stopReason: String?
        public var error: String?
    }

    /// The ledger's entries. Only a file that does not exist is an empty ledger: any other failure to see or read it, and
    /// any line that can't be read, stops everything, since the cap would then be read short.
    public static func entries(in ledger: URL) throws -> [Entry] {
        var info = stat()
        if lstat(ledger.path, &info) != 0 {
            let code = errno
            if code == ENOENT { return [] }
            throw Failure.ledger("can't see \(ledger.path): \(String(cString: strerror(code)))")
        }
        let text: String
        do {
            text = try String(contentsOf: ledger, encoding: .utf8)
        } catch {
            throw Failure.ledger("can't read \(ledger.path)")
        }
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return try text.split(separator: "\n").enumerated().map { index, line in
            do {
                return try decoder.decode(Entry.self, from: Data(line.utf8))
            } catch {
                throw Failure.ledger("line \(index + 1) isn't an entry")
            }
        }
    }

    /// What the ledger holds: every settled call at its cost, and every reservation never settled at its worst case.
    public static func spent(in ledger: URL) throws -> Double {
        spent(of: try entries(in: ledger))
    }

    static func spent(of entries: [Entry]) -> Double {
        let settled = Set(entries.filter { $0.state == "settled" }.compactMap(\.call))
        return entries.reduce(0) { sum, entry in
            if entry.state == "reserved", let call = entry.call, settled.contains(call) { return sum }
            return sum + entry.costUSD
        }
    }

    /// Where a paid reply is kept, by its call id, when its `out` file can't be written: a folder beside the ledger.
    public static func keptReplies(beside ledger: URL) -> URL {
        ledger.deletingLastPathComponent().appending(path: "dev-replies", directoryHint: .isDirectory)
    }

    /// A result as the command writes it.
    public static func encoded(_ result: Result) throws -> Data {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        return try encoder.encode(result)
    }

    /// Makes `out`'s folder and the folder for kept replies, and writes the call's reservation to `out`, so a call is
    /// sent only once its reply has somewhere it can be written.
    static func prepareOutput(_ out: URL, keep: URL, job: String?, call: String) throws {
        let fm = FileManager.default
        do {
            try fm.createDirectory(at: out.deletingLastPathComponent(), withIntermediateDirectories: true)
            let note = try JSONSerialization.data(
                withJSONObject: ["state": "reserved", "job": job ?? "", "call": call], options: [.sortedKeys])
            try note.write(to: out, options: .atomic)
        } catch {
            throw Failure.output("the reply can't be written to \(out.path): \(error.localizedDescription)")
        }
        do {
            try fm.createDirectory(at: keep, withIntermediateDirectories: true)
            let probe = keep.appending(path: ".write-check-\(call)", directoryHint: .notDirectory)
            try Data().write(to: probe)
            try fm.removeItem(at: probe)
        } catch {
            throw Failure.output("the folder for replies that can't be saved, \(keep.path), can't be written: \(error.localizedDescription)")
        }
    }

    /// What `run` wrote.
    public struct Result: Codable, Sendable {
        public var job: String?
        public var model: String
        public var text: String
        public var stopReason: String
        public var usage: Usage
        public var costUSD: Double
        public var worstCaseUSD: Double
        public var spentBeforeUSD: Double
        public var spentAfterUSD: Double
        public var capUSD: Double
        public var firstTokenSeconds: Double?
        public var totalSeconds: Double
    }

    /// Checks the cap, reserves the call's worst case in the ledger, sends the job and settles its cost. The ledger is
    /// locked from the check to the settling, so two runs at once can't both pass the same check.
    ///
    /// - Parameters:
    ///   - hasKey: whether a key is present; with none the call is never built.
    ///   - out: where the reply goes. Its folder is made and written to before the call is sent, or nothing is sent. If
    ///     writing the reply there still fails, the reply is kept in `keptReplies(beside: ledger)` under the call's id,
    ///     and `Failure.replyNotSaved` says where: a paid reply is never dropped.
    ///   - makeModel: builds the client, reading the key as the app does. Called only once every check has passed.
    public static func run(
        _ job: Job, ledger: URL, capUSD: Double = defaultCapUSD, hasKey: Bool, out: URL? = nil,
        now: @Sendable () -> Date = Date.init, makeModel: () throws -> any ChatModel
    ) async throws -> Result {
        guard capUSD <= ceilingUSD + 1e-9 else { throw Failure.capAboveCeiling(capUSD) }
        let request = try request(for: job)
        let worst = try worstCase(of: request, on: now())
        guard hasKey else { throw Failure.noKey(job.modelProvider?.rawValue ?? "the provider") }
        let lock = try LedgerLock(ledger)
        defer { lock.release() }
        let entries = try entries(in: ledger)
        if let broken = entries.first(where: { $0.state == "settled" && $0.costUSD > $0.worstCaseUSD + 1e-9 }) {
            throw Failure.boundBroken(broken.job ?? broken.call ?? "a call")
        }
        let before = spent(of: entries)
        guard before + worst.costUSD <= capUSD + 1e-9 else {
            throw Failure.overCap(spent: before, worst: worst.costUSD, cap: capUSD)
        }
        let call = UUID().uuidString
        let keep = keptReplies(beside: ledger)
        if let out { try prepareOutput(out, keep: keep, job: job.id, call: call) }
        let model = try makeModel()
        try append(Entry(time: now(), job: job.id, call: call, state: "reserved", model: job.model, usage: nil,
                         costUSD: worst.costUSD, worstCaseUSD: worst.costUSD, charged: "worst case, before sending",
                         stopReason: nil, error: nil), to: ledger)
        let completion: ChatCompletion
        do {
            completion = try await model.complete(request)
        } catch {
            try append(Entry(time: now(), job: job.id, call: call, state: "settled", model: job.model, usage: nil,
                             costUSD: worst.costUSD, worstCaseUSD: worst.costUSD,
                             charged: "worst case: the call failed after it was sent", stopReason: nil,
                             error: redacted(String(describing: error))), to: ledger)
            if let out { try? FileManager.default.removeItem(at: out) }
            throw error
        }
        // The higher of the two prices when the reply names another model than the job: never read a cost short.
        let replyModel = completion.model.isEmpty ? job.model : completion.model
        let prices = [Pricing.cost(of: completion.usage, model: replyModel, on: now()),
                      Pricing.cost(of: completion.usage, model: job.model, on: now())].compactMap { $0 }
        let priced = prices.max()
        let cost = max(priced ?? worst.costUSD, 0)
        try append(Entry(time: now(), job: job.id, call: call, state: "settled", model: replyModel,
                         usage: completion.usage, costUSD: cost, worstCaseUSD: worst.costUSD,
                         charged: priced == nil ? "worst case: the reply's model has no price" : "usage at list prices",
                         stopReason: completion.stopReason.rawValue, error: nil), to: ledger)
        let result = Result(
            job: job.id, model: completion.model, text: completion.text, stopReason: completion.stopReason.rawValue,
            usage: completion.usage, costUSD: cost, worstCaseUSD: worst.costUSD, spentBeforeUSD: before,
            spentAfterUSD: before + cost, capUSD: capUSD, firstTokenSeconds: completion.timeToFirstToken,
            totalSeconds: completion.totalTime)
        if let out { try save(result, to: out, keep: keep, call: call) }
        return result
    }

    /// Writes a paid reply to `out`; if that fails, keeps it under the call's id beside the ledger, and says where.
    static func save(_ result: Result, to out: URL, keep: URL, call: String) throws {
        let data = try encoded(result)
        do {
            try data.write(to: out, options: .atomic)
            return
        } catch let failed {
            let kept = keep.appending(path: "\(call).json", directoryHint: .notDirectory)
            do {
                try FileManager.default.createDirectory(at: keep, withIntermediateDirectories: true)
                try data.write(to: kept, options: .atomic)
                throw Failure.replyNotSaved(out: out.path, why: failed.localizedDescription, kept: kept.path, reply: nil)
            } catch let failure as Failure {
                throw failure
            } catch {
                throw Failure.replyNotSaved(out: out.path, why: failed.localizedDescription, kept: nil,
                                            reply: String(decoding: data, as: UTF8.self))
            }
        }
    }

    /// An error's text with anything shaped like a key or a key parameter cut out, for the ledger and the terminal. The
    /// clients send keys in headers, which errors don't print; this is the second guard.
    public static func redacted(_ text: String) -> String {
        var out = text
        for pattern in [#"sk-[A-Za-z0-9_\-]{8,}"#, #"AIza[0-9A-Za-z_\-]{16,}"#, #"gsk_[A-Za-z0-9]{8,}"#,
                        #"(?i)(key|token|authorization)(["']?\s*[:=]\s*["']?)[^\s"'&,}]+"#] {
            guard let regex = try? NSRegularExpression(pattern: pattern) else { continue }
            let range = NSRange(out.startIndex..., in: out)
            let template = pattern.hasPrefix("(?i)") ? "$1$2[redacted]" : "[redacted]"
            out = regex.stringByReplacingMatches(in: out, range: range, withTemplate: template)
        }
        return out
    }

    static func append(_ entry: Entry, to ledger: URL) throws {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        encoder.outputFormatting = [.sortedKeys]
        var line = try encoder.encode(entry)
        line.append(UInt8(ascii: "\n"))
        guard let handle = FileHandle(forWritingAtPath: ledger.path) else {
            throw Failure.ledger("can't open \(ledger.path) to append")
        }
        defer { try? handle.close() }
        try handle.seekToEnd()
        try handle.write(contentsOf: line)
        try handle.synchronize()
    }
}

/// An exclusive lock on the ledger, held from the cap check to the append.
private final class LedgerLock {
    private let fd: Int32

    init(_ ledger: URL) throws {
        try FileManager.default.createDirectory(at: ledger.deletingLastPathComponent(), withIntermediateDirectories: true)
        fd = open(ledger.path, O_RDWR | O_CREAT | O_APPEND, 0o644)
        guard fd >= 0 else { throw DevCall.Failure.ledger("can't open \(ledger.path)") }
        guard flock(fd, LOCK_EX) == 0 else {
            close(fd)
            throw DevCall.Failure.ledger("can't lock \(ledger.path)")
        }
    }

    func release() {
        flock(fd, LOCK_UN)
        close(fd)
    }
}
