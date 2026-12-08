import Foundation
import Synchronization

/// Fans one stream of values out to any number of `AsyncStream` subscribers.
///
/// The engine's snapshot stream and the model manager's status stream each allow one
/// consumer; the app (several views) and the CLI may want more. Each subscriber gets the
/// latest value straight away and then keeps only the newest unread value, so a slow
/// subscriber skips intermediate states instead of falling behind (the engine's own policy).
final class Broadcast<Element: Sendable>: Sendable {
    private struct State {
        var subscribers: [UUID: AsyncStream<Element>.Continuation] = [:]
        var latest: Element?
        var finished = false
    }

    private let state = Mutex(State())

    init() {}

    /// A new subscription. Finishes when the broadcast finishes (immediately if it already has).
    func subscribe() -> AsyncStream<Element> {
        let (stream, continuation) = AsyncStream.makeStream(of: Element.self, bufferingPolicy: .bufferingNewest(1))
        let id = UUID()
        let finished = state.withLock { s -> Bool in
            if let latest = s.latest { continuation.yield(latest) }
            if !s.finished { s.subscribers[id] = continuation }
            return s.finished
        }
        if finished {
            continuation.finish()
        } else {
            continuation.onTermination = { [weak self] _ in
                _ = self?.state.withLock { $0.subscribers.removeValue(forKey: id) }
            }
        }
        return stream
    }

    func yield(_ value: Element) {
        let subscribers = state.withLock { s -> [AsyncStream<Element>.Continuation] in
            guard !s.finished else { return [] }
            s.latest = value
            return Array(s.subscribers.values)
        }
        for subscriber in subscribers { subscriber.yield(value) }
    }

    func finish() {
        let subscribers = state.withLock { s -> [AsyncStream<Element>.Continuation] in
            s.finished = true
            defer { s.subscribers = [:] }
            return Array(s.subscribers.values)
        }
        for subscriber in subscribers { subscriber.finish() }
    }

    var latest: Element? { state.withLock { $0.latest } }
}
