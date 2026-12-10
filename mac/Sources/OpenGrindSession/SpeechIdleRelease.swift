import Foundation
import Synchronization

/// When the speech models may go: `SpeechStack`'s clock for letting them go a while after the last voice session.
///
/// A voice interview's models hold about 1.4 GB on Windows (less on a Mac, where CoreML keeps them), and nothing needs them
/// between sessions. Anything that uses them takes a hold (`hold()`): a session from its preparation to its end, a preload
/// while it loads. When the last hold goes, or something uses the models without one (`touch()`: a voice sample, a
/// download), the release runs `delay` later unless a hold or a touch comes first.
public final class SpeechIdleRelease: Sendable {
    /// Long enough to read a report and start another session with the models warm; short enough that a person who has
    /// gone back to reading questions gets the memory back soon.
    public static let defaultDelay: Duration = .seconds(180)

    private struct State {
        var holds = 0
        /// Bumped by every hold and touch: a timer from before finds it changed and does nothing.
        var generation = 0
        var timer: Task<Void, Never>?
        var release: (@Sendable () async -> Void)?
    }

    public let delay: Duration
    private let state = Mutex(State())

    public init(after delay: Duration = defaultDelay) {
        self.delay = delay
    }

    /// What letting go does. Set once, by the owner.
    func setRelease(_ release: @escaping @Sendable () async -> Void) {
        state.withLock { $0.release = release }
    }

    /// Whether nothing holds the models now.
    public var isIdle: Bool { state.withLock { $0.holds == 0 } }

    /// Keeps the models until the hold is released (or goes away).
    public func hold() -> SpeechHold {
        state.withLock { state in
            state.holds += 1
            state.generation += 1
            state.timer?.cancel()
            state.timer = nil
        }
        return SpeechHold { [weak self] in self?.letGo() }
    }

    /// The models were used without a hold: the release waits `delay` from now.
    public func touch() {
        state.withLock { schedule(&$0) }
    }

    private func letGo() {
        state.withLock { state in
            state.holds = max(0, state.holds - 1)
            schedule(&state)
        }
    }

    private func schedule(_ state: inout State) {
        state.generation += 1
        state.timer?.cancel()
        state.timer = nil
        guard state.holds == 0 else { return }
        let generation = state.generation
        let delay = delay
        state.timer = Task { [weak self] in
            try? await Task.sleep(for: delay)
            guard !Task.isCancelled else { return }
            await self?.fire(generation)
        }
    }

    private func fire(_ generation: Int) async {
        let release: (@Sendable () async -> Void)? = state.withLock { state in
            guard state.generation == generation, state.holds == 0 else { return nil }
            state.timer = nil
            return state.release
        }
        await release?()
    }
}

/// One user of the speech models (`SpeechIdleRelease.hold()`). Released once, by `release()` or by going away.
public final class SpeechHold: Sendable {
    private let onRelease: Mutex<(@Sendable () -> Void)?>

    init(onRelease: @escaping @Sendable () -> Void) {
        self.onRelease = Mutex(Optional(onRelease))
    }

    public func release() {
        let release = onRelease.withLock { held in
            defer { held = nil }
            return held
        }
        release?()
    }

    deinit { release() }
}
