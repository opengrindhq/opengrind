import Foundation
import OpenGrindCore
import Synchronization

/// A `ChatModel` that plays back scripted responses, for engine tests and CLI dry runs.
///
/// It streams like a real model: `.firstByte` after a simulated first-token delay, the
/// text in word-sized deltas at a simulated pace, then `.completed`. Every request it
/// receives is recorded, so tests can assert on what the talker or thinker sent.
public final class ScriptedChatModel: ChatModel {
    /// One scripted reply.
    public struct Response: Sendable {
        public var text: String
        public var stopReason: ChatCompletion.StopReason
        public var usage: Usage
        /// Defaults to one text block holding `text`.
        public var rawContent: [JSONValue]?
        /// Thrown instead of answering, after the first-token delay.
        public var error: (any Error)?
        /// Overrides the model's pacing for this reply.
        public var pacing: Pacing?

        public init(
            _ text: String, stopReason: ChatCompletion.StopReason = .endTurn, usage: Usage = Usage(),
            rawContent: [JSONValue]? = nil, pacing: Pacing? = nil
        ) {
            self.text = text; self.stopReason = stopReason; self.usage = usage
            self.rawContent = rawContent; self.pacing = pacing
        }

        /// A reply that fails with `error`.
        public static func failure(_ error: any Error, pacing: Pacing? = nil) -> Response {
            var response = Response("", pacing: pacing)
            response.error = error
            return response
        }
    }

    /// Simulated timing.
    public struct Pacing: Sendable, Hashable {
        /// From the request to the first byte and first token.
        public var firstTokenDelay: Duration
        /// Between consecutive text deltas.
        public var perTokenDelay: Duration

        public init(firstTokenDelay: Duration, perTokenDelay: Duration) {
            self.firstTokenDelay = firstTokenDelay; self.perTokenDelay = perTokenDelay
        }

        public static let instant = Pacing(firstTokenDelay: .zero, perTokenDelay: .zero)
        /// Roughly a fast cloud model: 400 ms to first token, ~100 tokens per second.
        public static let realistic = Pacing(firstTokenDelay: .milliseconds(400), perTokenDelay: .milliseconds(10))
    }

    /// Where replies come from.
    public enum Script: Sendable {
        /// Replies in order, whatever the request.
        case sequence([Response])
        /// A separate queue per purpose, so talker and thinker calls can interleave freely.
        case byPurpose([ChatRequest.Purpose: [Response]])
        /// Computed from the request and its 0-based index among all requests.
        case handler(@Sendable (ChatRequest, Int) async throws -> Response)
    }

    /// What to do when a queue runs dry.
    public enum Exhaustion: Sendable {
        /// Fail the request with `ScriptError.exhausted`.
        case fail
        /// Keep answering with the queue's last reply.
        case repeatLast
    }

    public enum ScriptError: Error, Equatable, LocalizedError {
        case exhausted(purpose: ChatRequest.Purpose)

        public var errorDescription: String? {
            switch self {
            case .exhausted(let purpose): "The scripted \(purpose.rawValue) model ran out of replies."
            }
        }
    }

    private struct State {
        var requests: [ChatRequest] = []
        var sequence: [Response] = []
        var byPurpose: [ChatRequest.Purpose: [Response]] = [:]
        var lastServed: [ChatRequest.Purpose?: Response] = [:]
    }

    public let providerName: String
    /// What `acceptsImages(model:)` answers for every model: false, as for a local server, unless
    /// a test wants the pictures.
    public let seesImages: Bool
    private let pacing: Pacing
    private let exhaustion: Exhaustion
    private let handler: (@Sendable (ChatRequest, Int) async throws -> Response)?
    private let state: Mutex<State>

    public init(
        script: Script, pacing: Pacing = .instant, exhaustion: Exhaustion = .fail, providerName: String = "scripted",
        seesImages: Bool = false
    ) {
        self.providerName = providerName
        self.seesImages = seesImages
        self.pacing = pacing
        self.exhaustion = exhaustion
        var initial = State()
        switch script {
        case .sequence(let responses): initial.sequence = responses; handler = nil
        case .byPurpose(let queues): initial.byPurpose = queues; handler = nil
        case .handler(let h): handler = h
        }
        state = Mutex(initial)
    }

    /// Replies in order.
    public convenience init(_ texts: String..., pacing: Pacing = .instant) {
        self.init(script: .sequence(texts.map { Response($0) }), pacing: pacing)
    }

    public func acceptsImages(model: String) -> Bool { seesImages }

    /// Every request received so far, in arrival order.
    public var requests: [ChatRequest] { state.withLock { $0.requests } }

    public func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        // Recorded and dequeued synchronously, so the order of `stream` calls is the order
        // of the script even when the streams are consumed concurrently.
        let (index, scripted) = state.withLock { state -> (Int, Result<Response, ScriptError>?) in
            state.requests.append(request)
            let index = state.requests.count - 1
            guard handler == nil else { return (index, nil) }
            return (index, dequeue(&state, purpose: request.purpose))
        }
        return AsyncThrowingStream { continuation in
            let task = Task {
                do {
                    let response: Response
                    if let scripted { response = try scripted.get() } else { response = try await self.handler!(request, index) }
                    try await self.play(response, request: request, into: continuation)
                    continuation.finish()
                } catch {
                    continuation.finish(throwing: error)
                }
            }
            continuation.onTermination = { _ in task.cancel() }
        }
    }

    private func dequeue(_ state: inout State, purpose: ChatRequest.Purpose) -> Result<Response, ScriptError> {
        let usesPurpose = !state.byPurpose.isEmpty
        let key: ChatRequest.Purpose? = usesPurpose ? purpose : nil
        var next: Response?
        if usesPurpose {
            if var queue = state.byPurpose[purpose], !queue.isEmpty {
                next = queue.removeFirst()
                state.byPurpose[purpose] = queue
            }
        } else if !state.sequence.isEmpty {
            next = state.sequence.removeFirst()
        }
        if let next {
            state.lastServed[key] = next
            return .success(next)
        }
        if exhaustion == .repeatLast, let last = state.lastServed[key] { return .success(last) }
        return .failure(.exhausted(purpose: purpose))
    }

    private func play(
        _ response: Response, request: ChatRequest, into continuation: AsyncThrowingStream<ChatEvent, Error>.Continuation
    ) async throws {
        let pacing = response.pacing ?? self.pacing
        let clock = Stopwatch()
        if pacing.firstTokenDelay > .zero { try await Task.sleep(for: pacing.firstTokenDelay) }
        if let error = response.error { throw error }
        continuation.yield(.firstByte(latency: clock.elapsed))
        var timeToFirstToken: TimeInterval?
        for (i, token) in Self.tokens(response.text).enumerated() {
            if i > 0, pacing.perTokenDelay > .zero { try await Task.sleep(for: pacing.perTokenDelay) }
            if timeToFirstToken == nil { timeToFirstToken = clock.elapsed }
            continuation.yield(.textDelta(token))
        }
        continuation.yield(.completed(ChatCompletion(
            text: response.text, stopReason: response.stopReason, usage: response.usage,
            rawContent: response.rawContent ?? (response.text.isEmpty ? [] : [["type": "text", "text": .string(response.text)]]),
            timeToFirstToken: timeToFirstToken, totalTime: clock.elapsed, model: request.model)))
    }

    /// Word-sized pieces with their trailing whitespace, so the deltas join back to the
    /// exact text and a sentence segmenter downstream sees realistic boundaries.
    static func tokens(_ text: String) -> [String] {
        var tokens: [String] = []
        var current = ""
        for character in text {
            if !character.isWhitespace, let last = current.last, last.isWhitespace {
                tokens.append(current)
                current = ""
            }
            current.append(character)
        }
        if !current.isEmpty { tokens.append(current) }
        return tokens
    }
}
