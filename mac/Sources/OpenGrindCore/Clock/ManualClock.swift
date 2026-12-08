import Foundation
import Synchronization

/// An `InterviewClock` whose time moves only when someone advances it.
///
/// Tests use it to drive the engine's timers (end of turn, silence nudges, phase budgets,
/// time limits) without waiting in real time; replay tools use it to feed a recorded
/// session through the engine faster than real time. Sleepers whose deadline is reached
/// resume, in deadline order, when the clock is advanced past it.
public final class ManualClock: InterviewClock {
    private struct Sleeper {
        let id: UInt64
        let deadline: TimeInterval
        let continuation: CheckedContinuation<Void, Error>
    }

    private struct State {
        var now: TimeInterval
        var nextID: UInt64 = 0
        var sleepers: [Sleeper] = []
        /// Sleep calls that have started but not yet registered their continuation.
        var arriving: Set<UInt64> = []
        /// Arriving sleep calls whose task was cancelled before they registered.
        var cancelledArrivals: Set<UInt64> = []
    }

    private let state: Mutex<State>

    public init(now: TimeInterval = 0) {
        state = Mutex(State(now: now))
    }

    public var now: TimeInterval { state.withLock { $0.now } }

    /// Number of tasks currently suspended in `sleep(until:)`.
    public var sleeperCount: Int { state.withLock { $0.sleepers.count } }

    /// The earliest deadline anyone is waiting for, if any.
    public var nextDeadline: TimeInterval? { state.withLock { $0.sleepers.map(\.deadline).min() } }

    public func sleep(until deadline: TimeInterval) async throws {
        let id = state.withLock { s -> UInt64 in
            s.nextID += 1
            s.arriving.insert(s.nextID)
            return s.nextID
        }
        try await withTaskCancellationHandler {
            try await withCheckedThrowingContinuation { (continuation: CheckedContinuation<Void, Error>) in
                let immediate: Result<Void, Error>? = state.withLock { s in
                    s.arriving.remove(id)
                    if s.cancelledArrivals.remove(id) != nil { return .failure(CancellationError()) }
                    if deadline <= s.now { return .success(()) }
                    s.sleepers.append(Sleeper(id: id, deadline: deadline, continuation: continuation))
                    return nil
                }
                if let immediate { continuation.resume(with: immediate) }
            }
        } onCancel: {
            let sleeper: Sleeper? = state.withLock { s in
                if let i = s.sleepers.firstIndex(where: { $0.id == id }) { return s.sleepers.remove(at: i) }
                // Cancelled before the continuation was registered: leave a note for it.
                if s.arriving.contains(id) { s.cancelledArrivals.insert(id) }
                return nil
            }
            sleeper?.continuation.resume(throwing: CancellationError())
        }
    }

    /// Moves time forward by `seconds` and resumes every sleeper that is now due.
    public func advance(by seconds: TimeInterval) {
        advance(to: now + seconds)
    }

    /// Moves time forward to `time` (never backwards) and resumes every sleeper that is now due.
    public func advance(to time: TimeInterval) {
        let due: [Sleeper] = state.withLock { s in
            s.now = max(s.now, time)
            let now = s.now
            let due = s.sleepers.filter { $0.deadline <= now }.sorted { $0.deadline < $1.deadline }
            s.sleepers.removeAll { $0.deadline <= now }
            return due
        }
        for sleeper in due { sleeper.continuation.resume() }
    }
}
