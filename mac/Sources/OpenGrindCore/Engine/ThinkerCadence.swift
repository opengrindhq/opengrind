import Foundation

/// When the thinker runs, as a pure value: the engine says what happened and asks
/// whether to run now, so a real session's trigger times can be replayed through the same rules
/// (`ThinkerCadenceReplayTests`; the numbers are in docs/mac/modules/core.md § The thinker's cadence).
///
/// - A candidate turn asks for a run `turnDebounce` later (another turn pushes it back), and no
///   sooner than `minTurnInterval` after the previous run of any kind. The first turn after the
///   problem is presented isn't held.
/// - A test run asks for one now; a phase change after `turnDebounce`; a stall now, ahead of
///   anything else. These aren't held: turns waiting for the interval go with them.
/// - An edit asks for one after `codeChangeDebounce` of quiet, if the thinker hasn't seen the code;
///   coding runs at least every `codingPeriod`. A settled whiteboard picture is treated the same
///   way, on its own timer, if the thinker hasn't seen the board.
/// - A quiet check's changed result asks for one now, held like a candidate turn to
///   `minTurnInterval` after the previous run.
/// - With `minRunInterval` set, no run but a stall comes sooner than that after the previous one.
/// - One run in flight. Requests meanwhile wait for it and go out together, with all their reasons.
struct ThinkerCadence: Sendable {
    var schedule: ThinkerSchedule
    private(set) var reasons: [ThinkerUpdate.Reason] = []
    private(set) var dueAt: TimeInterval?
    private(set) var lastRunAt: TimeInterval = -.infinity
    private(set) var codeChangeDue: TimeInterval?
    private(set) var boardChangeDue: TimeInterval?
    /// Runs that included a candidate turn.
    private(set) var turnRuns = 0

    init(schedule: ThinkerSchedule) { self.schedule = schedule }

    enum Decision: Equatable {
        /// Run now, for these reasons.
        case run([ThinkerUpdate.Reason])
        /// Nothing yet; check again at this time.
        case wait(until: TimeInterval)
        case idle
    }

    /// Asks for a run `delay` seconds after `now`; returns when it is due. A later request
    /// pushes an earlier one back (debounce), except that a stall keeps the earliest time.
    @discardableResult
    mutating func request(_ reason: ThinkerUpdate.Reason, at now: TimeInterval, delay: TimeInterval) -> TimeInterval {
        if !reasons.contains(reason) { reasons.append(reason) }
        let due = now + delay
        if reason == .stall {
            dueAt = min(dueAt ?? due, due)
        } else if !reasons.contains(.stall) || dueAt == nil {
            dueAt = due
        }
        return dueAt ?? due
    }

    /// The editor changed at `now`; returns when the quiet period ends.
    mutating func codeChanged(at now: TimeInterval) -> TimeInterval {
        let due = now + schedule.codeChangeDebounce
        codeChangeDue = due
        return due
    }

    /// The whiteboard settled into a new picture at `now`; returns when the quiet period ends.
    /// Pictures arrive only after the board has been still for a moment, but a candidate who
    /// draws, pauses and draws again sends several: the thinker sees the last.
    mutating func boardChanged(at now: TimeInterval) -> TimeInterval {
        let due = now + schedule.codeChangeDebounce
        boardChangeDue = due
        return due
    }

    /// - Parameters:
    ///   - inFlight: a thinker run hasn't answered yet.
    ///   - codeUnsent: the editor holds code the thinker hasn't seen.
    ///   - boardUnsent: the whiteboard has changed since the thinker last saw it.
    mutating func check(at now: TimeInterval, inFlight: Bool, phase: Phase, codeUnsent: Bool, boardUnsent: Bool = false) -> Decision {
        if let due = codeChangeDue, now >= due {
            codeChangeDue = nil
            if codeUnsent { request(.codeChanged, at: now, delay: 0) }
        }
        if let due = boardChangeDue, now >= due {
            boardChangeDue = nil
            if boardUnsent { request(.boardChanged, at: now, delay: 0) }
        }
        if phase == .coding && dueAt == nil && !inFlight && now - lastRunAt >= schedule.codingPeriod {
            request(.periodic, at: now, delay: 0)
        }
        guard let due = dueAt, !inFlight else { return .idle }
        if now < due { return .wait(until: due) }
        // A floor under every run but a stall (a Codebase interview's): its work log asks for a run on every
        // prompt, paste and run, and the requests that wait go out together.
        if schedule.minRunInterval > 0 && !reasons.contains(.stall) && now < lastRunAt + schedule.minRunInterval {
            return .wait(until: lastRunAt + schedule.minRunInterval)
        }
        if turnRuns > 0 && reasons.allSatisfy({ $0 == .candidateTurn }) && now < lastRunAt + schedule.minTurnInterval {
            return .wait(until: lastRunAt + schedule.minTurnInterval)
        }
        // A quiet check's result is held the same way, from the very first run: it comes from typing
        // that stopped, and wakes left unspaced would follow every pause in their coding.
        if reasons.contains(.quietCheck) && reasons.allSatisfy({ $0 == .candidateTurn || $0 == .quietCheck })
            && now < lastRunAt + schedule.minTurnInterval {
            return .wait(until: lastRunAt + schedule.minTurnInterval)
        }
        let ran = reasons
        reasons = []
        dueAt = nil
        lastRunAt = now
        if ran.contains(.candidateTurn) { turnRuns += 1 }
        return .run(ran)
    }
}
