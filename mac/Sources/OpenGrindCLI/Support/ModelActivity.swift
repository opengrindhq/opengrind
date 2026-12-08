import Foundation
import OpenGrindCore
import Synchronization

/// Every model call a CLI run made, as it happens: what is in flight right now (the simulator
/// freezes virtual time while the interviewer's models are working) and how long each call
/// took in real time (the latency tables in the run summary and `bench llm`).
final class ModelActivity: Sendable {
    struct Call: Sendable, Codable {
        enum Outcome: String, Sendable, Codable { case running, completed, cancelled, failed }
        var id: UUID
        var purpose: ChatRequest.Purpose
        var provider: String
        var model: String
        var startedAt: Date
        /// Seconds from the call to the first response byte.
        var firstByte: TimeInterval?
        /// Seconds from the call to the first visible text.
        var firstToken: TimeInterval?
        /// Seconds from the call to its end (completed, cancelled or failed).
        var total: TimeInterval?
        var outcome: Outcome
        var usage: Usage?
        var stopReason: ChatCompletion.StopReason?
        var error: String?
        var outputCharacters: Int
        /// Interview-clock seconds when the call started and ended (simulations), so a slow
        /// thinker's lag can be read in interview time.
        var interviewStart: TimeInterval?
        var interviewEnd: TimeInterval?
    }

    private let state = Mutex<[UUID: Call]>([:])
    private let order = Mutex<[UUID]>([])
    private let interviewClock = Mutex<(any InterviewClock)?>(nil)

    init() {}

    /// The interview clock, once there is one; calls then record interview times too.
    func setInterviewClock(_ clock: any InterviewClock) {
        interviewClock.withLock { $0 = clock }
    }

    func begin(purpose: ChatRequest.Purpose, provider: String, model: String) -> UUID {
        let id = UUID()
        let call = Call(
            id: id, purpose: purpose, provider: provider, model: model, startedAt: Date(), outcome: .running,
            outputCharacters: 0, interviewStart: interviewClock.withLock { $0?.now })
        state.withLock { $0[id] = call }
        order.withLock { $0.append(id) }
        return id
    }

    func update(_ id: UUID, _ body: (inout Call) -> Void) {
        state.withLock { calls in
            guard var call = calls[id] else { return }
            body(&call)
            calls[id] = call
        }
    }

    /// Marks the call finished unless it already is (a stream can end and be cancelled).
    func finish(_ id: UUID, _ outcome: Call.Outcome, error: String? = nil) {
        update(id) { call in
            guard call.outcome == .running else { return }
            call.outcome = outcome
            call.total = Date().timeIntervalSince(call.startedAt)
            call.error = error
            call.interviewEnd = interviewClock.withLock { $0?.now }
        }
    }

    /// Calls still running for any of `purposes`.
    func inFlight(_ purposes: Set<ChatRequest.Purpose>) -> Int {
        state.withLock { $0.values.filter { $0.outcome == .running && purposes.contains($0.purpose) }.count }
    }

    /// Every call, in the order they started.
    var calls: [Call] {
        let ids = order.withLock { $0 }
        return state.withLock { calls in ids.compactMap { calls[$0] } }
    }
}

/// Wraps a `ChatModel` and records each call in a `ModelActivity`. Events pass through
/// unchanged; cancelling the consumer cancels the wrapped stream (the barge-in and `[WAIT]`
/// paths depend on that).
struct InstrumentedChatModel: ChatModel {
    let inner: any ChatModel
    let activity: ModelActivity
    /// Shown in the activity log instead of the request's model id, which is a Claude id
    /// even when a local server answers.
    let modelName: String?

    var providerName: String { inner.providerName }
    func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        let activity = activity
        let id = activity.begin(purpose: request.purpose, provider: inner.providerName, model: modelName ?? request.model)
        let upstream = inner.stream(request)
        return AsyncThrowingStream { continuation in
            let task = Task {
                let start = Date()
                do {
                    for try await event in upstream {
                        switch event {
                        case .firstByte:
                            activity.update(id) { $0.firstByte = $0.firstByte ?? Date().timeIntervalSince(start) }
                        case .textDelta(let text):
                            activity.update(id) {
                                $0.firstToken = $0.firstToken ?? Date().timeIntervalSince(start)
                                $0.outputCharacters += text.count
                            }
                        case .completed(let completion):
                            activity.update(id) {
                                $0.usage = completion.usage
                                $0.stopReason = completion.stopReason
                            }
                        }
                        continuation.yield(event)
                    }
                    activity.finish(id, Task.isCancelled ? .cancelled : .completed)
                    continuation.finish()
                } catch {
                    let cancelled = error is CancellationError || Task.isCancelled
                    activity.finish(id, cancelled ? .cancelled : .failed, error: cancelled ? nil : describe(error))
                    continuation.finish(throwing: error)
                }
            }
            continuation.onTermination = { _ in
                task.cancel()
                activity.finish(id, .cancelled)
            }
        }
    }
}

/// An error as a sentence for the terminal. Model errors (`ChatModelError`,
/// `StructuredReplyError`) carry their own readable text.
func describe(_ error: Error) -> String {
    if let error = error as? LocalizedError, let text = error.errorDescription { return text }
    return String(describing: error)
}
