import Foundation
import OpenGrindCore
import Synchronization

/// The engine's session log, for a simulation: written to `events.jsonl` when there is an
/// output directory, kept in memory, and read by the driver to know what the interviewer just
/// did (a line finished, a `[WAIT]`, a cut-in, the end) without polling the engine.
final class SimulationSink: SessionEventSink {
    struct Counters: Sendable {
        /// Interviewer lines that finished (heard in full or cut off).
        var linesFinished = 0
        /// Talker replies of any kind, and how many were `[WAIT]`.
        var replies = 0
        var waits = 0
        var lastReply: TalkerReplyRecord?
        var cutIns = 0
        var nudges = 0
        var ended: EndReason?
    }

    private let file: JSONLinesEventSink?
    private let state = Mutex<(events: [SessionEvent], counters: Counters, closed: Bool)>(([], Counters(), false))
    /// Mirrors events to the terminal as they happen.
    private let echo: (@Sendable (SessionEvent) -> Void)?

    init(fileURL: URL?, echo: (@Sendable (SessionEvent) -> Void)? = nil) throws {
        file = try fileURL.map { try JSONLinesEventSink(url: $0) }
        self.echo = echo
    }

    func record(_ event: SessionEvent) {
        let accepted = state.withLock { s -> Bool in
            guard !s.closed else { return false }
            file?.record(event)
            s.events.append(event)
            switch event.kind {
            case .transcript(let entry) where entry.speaker == .interviewer && entry.end != nil:
                s.counters.linesFinished += 1
            case .talkerReply(let record):
                s.counters.replies += 1
                s.counters.lastReply = record
                if record.tags.contains(.wait) { s.counters.waits += 1 }
            case .cutIn:
                s.counters.cutIns += 1
            case .nudge:
                s.counters.nudges += 1
            case .ended(let reason):
                s.counters.ended = reason
            default:
                break
            }
            return true
        }
        if accepted { echo?(event) }
    }

    var counters: Counters { state.withLock { $0.counters } }
    var events: [SessionEvent] { state.withLock { $0.events } }

    func close() {
        state.withLock { s in
            guard !s.closed else { return }
            s.closed = true
            file?.close()
        }
    }
}
