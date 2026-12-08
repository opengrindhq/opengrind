import Foundation
import OpenGrindCore

/// How the thinker's calls relate to virtual time.
enum ThinkerPace: String, CaseIterable, Sendable {
    /// Time stands still while the thinker works: its notes are never stale.
    case gated
    /// The thinker runs in real time beside the virtual clock, so its notes arrive as many
    /// turns late as its real latency allows. For slow local models, where a gated thinker
    /// makes a 45-minute interview take hours.
    case async
    /// No thinker at all: the talker alone.
    case off
}

/// How time passes in a simulation.
enum SimulationSpeed: String, CaseIterable, Sendable {
    /// A `ManualClock` the driver moves: time stands still while the interviewer's models
    /// work, and otherwise jumps from one scheduled moment to the next. A 45-minute interview
    /// takes as long as its model calls do.
    case virtual
    /// The wall clock: a 45-minute interview takes 45 minutes, model latency included.
    case real
}

/// Moves interview time forward for the driver.
///
/// In virtual mode, `advance(to:)` steps the `ManualClock` from one sleeper's deadline to the
/// next (the engine's 250 ms tick, its precise wake-ups, the simulated mouth's sentence ends),
/// and before each step waits, in real time, until no talker or thinker call is in flight and
/// the engine isn't about to speak. So model latency counts as zero interview time: the
/// interviewer answers instantly and the thinker's notes are never stale. That is optimistic
/// (Claude's talker takes ~0.5 s and the thinker 3–15 s), but it makes runs reproducible in
/// shape whatever the local model's speed, which is what a simulation is for. The real
/// latencies are recorded separately (`ModelActivity`).
///
/// In real mode it just sleeps.
final class SimulationTime: @unchecked Sendable {
    let clock: any InterviewClock
    private let manual: ManualClock?
    private let activity: ModelActivity
    /// Set once the engine exists, so steps can wait for it to settle.
    var engine: InterviewEngine?
    /// The new board: true while a drawing the engine published hasn't been through the board page yet. Time
    /// stands still for it, as the page answers the app within milliseconds and its report reaches the next turn.
    var boardBehind: (@Sendable (EngineSnapshot) -> Bool)?
    /// Real seconds spent waiting for models while time stood still.
    private(set) var frozenRealSeconds: TimeInterval = 0
    /// Longest step: the engine's tick is 250 ms, so steps never skip one anyway.
    private let maxStep: TimeInterval = 0.25
    /// Model calls that stop the clock: the talker always; the thinker unless it runs
    /// asynchronously (`ThinkerPace.async`).
    private let gated: Set<ChatRequest.Purpose>

    init(speed: SimulationSpeed, activity: ModelActivity, thinkerPace: ThinkerPace = .gated) {
        self.activity = activity
        // A board repair is the talker's model mending a tag; it counts as no time, as the talker does. So does
        // the drawer: its real time is logged with each draw (boardDraw), and in virtual time its deadline would
        // otherwise pass while the server is still answering. So does the notes fallback: about a second on the talker's
        // model while the line plays, which a server slower than that would otherwise stretch past the line's end.
        let board: Set<ChatRequest.Purpose> = [.boardRepair, .drawer, .lessonNote]
        gated = thinkerPace == .gated ? board.union([.talker, .thinker]) : board.union([.talker])
        switch speed {
        case .virtual:
            let manual = ManualClock()
            self.manual = manual
            clock = manual
        case .real:
            manual = nil
            clock = SystemClock()
        }
    }

    var now: TimeInterval { clock.now }
    var isVirtual: Bool { manual != nil }

    func advance(by seconds: TimeInterval) async {
        await advance(to: now + seconds)
    }

    /// Lets interview time reach `target`, letting the engine act at every moment in between.
    /// `stop` is checked between steps; when it returns true the advance ends early.
    func advance(to target: TimeInterval, until stop: (() async -> Bool)? = nil) async {
        guard let manual else {
            while clock.now < target {
                if StopSignal.shared.isRequested { return }
                if let stop, await stop() { return }
                let step = min(0.05, target - clock.now)
                try? await Task.sleep(for: .milliseconds(Int(max(1, step * 1000))))
            }
            return
        }
        while manual.now < target - 1e-9 {
            await waitUntilQuiet()
            if StopSignal.shared.isRequested { return }
            if let stop, await stop() { return }
            var next = min(target, manual.now + maxStep)
            if let deadline = manual.nextDeadline, deadline > manual.now { next = min(next, deadline) }
            manual.advance(to: max(next, manual.now + 0.001))
            await settle()
        }
        await waitUntilQuiet()
    }

    /// Waits (real time) for the interviewer's models to finish and the engine to stop
    /// "thinking". Gives up after five minutes so a hung server can't hang the run.
    func waitUntilQuiet() async {
        guard manual != nil else { return }
        let started = Date()
        while Date().timeIntervalSince(started) < 300, !StopSignal.shared.isRequested {
            let busy = activity.inFlight(gated) > 0
            let snapshot = await engine?.currentSnapshot()
            let thinking = snapshot?.interviewer == .thinking
            let drawing = snapshot.map { boardBehind?($0) ?? false } ?? false
            if !busy && !thinking && !drawing { break }
            try? await Task.sleep(for: .milliseconds(10))
        }
        frozenRealSeconds += Date().timeIntervalSince(started)
    }

    /// Gives tasks woken by a clock step a moment to run (and start a model call, which then
    /// freezes time) before the next step.
    private func settle() async {
        for _ in 0..<3 { await Task.yield() }
        _ = await engine?.currentSnapshot()
        try? await Task.sleep(for: .milliseconds(1))
    }
}
