import Foundation
import OpenGrindCore
import Synchronization

/// Estimated model spend for one interview, per purpose (talker, thinker, report, warm-up).
public struct CostSummary: Codable, Sendable, Hashable {
    public struct Line: Codable, Sendable, Hashable {
        public var purpose: ChatRequest.Purpose
        public var calls: Int
        public var usage: Usage
        public var costUSD: Double
        /// Model ids used for this purpose, in first-use order.
        public var models: [String]
    }

    /// Talker, thinker, report, then anything else.
    public var lines: [Line]
    public var totalUSD: Double
    /// Models without a price (a local server); their calls count as free.
    public var unpricedModels: [String]
    /// Calls whose prompt was over 100K tokens, which the provider prices higher than estimated.
    public var callsOverStandardContext: Int

    /// What the estimate leaves out, for the report screen.
    public static let caveat = "Estimated from list prices. Requests cancelled mid-stream (speculative starts, "
        + "replies cut short) are billed for their input but not counted here, so the real cost is somewhat higher."

    public init(ledger: UsageLedger) {
        lines = ledger.byPurpose
            .map { Line(purpose: $0.key, calls: $0.value.calls, usage: $0.value.usage, costUSD: $0.value.costUSD, models: $0.value.models) }
            .sorted { Self.rank($0.purpose) < Self.rank($1.purpose) }
        totalUSD = ledger.totalCostUSD
        unpricedModels = ledger.unpricedModels.sorted()
        callsOverStandardContext = ledger.callsOverStandardContext
    }

    public static let empty = CostSummary(ledger: UsageLedger())

    /// Adds one model call to a summary that was already built: a report written later from
    /// History, whose session's ledger is gone (only this summary was saved in `outcome.json`).
    /// Priced exactly as `UsageLedger` prices a call.
    public mutating func record(_ usage: Usage, model: String, purpose: ChatRequest.Purpose) {
        var call = UsageLedger()
        call.record(usage, model: model, purpose: purpose)
        let cost = call.totalCostUSD
        if let index = lines.firstIndex(where: { $0.purpose == purpose }) {
            lines[index].calls += 1
            lines[index].usage = lines[index].usage + usage
            lines[index].costUSD += cost
            if !lines[index].models.contains(model) { lines[index].models.append(model) }
        } else {
            lines.append(Line(purpose: purpose, calls: 1, usage: usage, costUSD: cost, models: [model]))
            lines.sort { Self.rank($0.purpose) < Self.rank($1.purpose) }
        }
        totalUSD += cost
        unpricedModels = Array(Set(unpricedModels).union(call.unpricedModels)).sorted()
        callsOverStandardContext += call.callsOverStandardContext
    }

    /// Talker, thinker, report, then anything else.
    private static func rank(_ purpose: ChatRequest.Purpose) -> Int {
        let order: [ChatRequest.Purpose] = [.talker, .thinker, .report, .warmup, .simulatedCandidate, .other]
        return order.firstIndex(of: purpose) ?? order.count
    }
}

/// How quickly the interviewer answered, from the engine's per-turn latency records.
///
/// Only replies to the candidate count (`candidateTurn` and `typed` triggers): the intro,
/// nudges and cut-ins have no "candidate stopped talking" moment, and mixing them in would
/// make the number mean something else. Totals run from the candidate's silence (or the end of
/// their typed turn) to the first audio of the reply, or to the first sentence shown in text
/// mode; see `TurnLatency.total`.
public struct LatencySummary: Codable, Sendable, Hashable {
    /// Median duration of one pipeline stage (the time from the previous recorded point to this one).
    public struct Stage: Codable, Sendable, Hashable {
        public var name: String
        public var median: TimeInterval
        /// Turns that recorded this stage.
        public var count: Int
    }

    /// Replies with a measured total.
    public var measuredTurns: Int
    public var medianTotal: TimeInterval?
    public var p90Total: TimeInterval?
    public var worstTotal: TimeInterval?
    /// Request sent → first text token: the talker's network plus model time.
    public var medianTimeToFirstToken: TimeInterval?
    /// In pipeline order.
    public var stages: [Stage]
    /// The connection warm-up round trip before the interview, a network baseline.
    public var connectionRoundTrip: TimeInterval?

    public static let replyTriggers: Set<String> = ["candidateTurn", "typed"]

    public init(turns: [TurnLatency], connectionRoundTrip: TimeInterval? = nil) {
        let replies = turns.filter { Self.replyTriggers.contains($0.trigger) }
        let totals = replies.compactMap(\.total).sorted()
        measuredTurns = totals.count
        medianTotal = Self.percentile(totals, 0.5)
        p90Total = Self.percentile(totals, 0.9)
        worstTotal = totals.last
        medianTimeToFirstToken = Self.percentile(
            replies.compactMap { t in t.requestSentAt.flatMap { sent in t.firstTokenAt.map { $0 - sent } } }.sorted(), 0.5)

        var byName: [String: [TimeInterval]] = [:]
        var order: [String] = []
        for turn in replies {
            for (name, seconds) in turn.stages {
                if byName[name] == nil { order.append(name) }
                byName[name, default: []].append(seconds)
            }
        }
        let canonical = ["pause detected", "end of turn", "request sent", "first byte", "first token", "first sentence",
                         "to speech", "first audio"]
        order.sort { (canonical.firstIndex(of: $0) ?? canonical.count) < (canonical.firstIndex(of: $1) ?? canonical.count) }
        stages = order.compactMap { name in
            guard let values = byName[name], let median = Self.percentile(values.sorted(), 0.5) else { return nil }
            return Stage(name: name, median: median, count: values.count)
        }
        self.connectionRoundTrip = connectionRoundTrip
    }

    public static let empty = LatencySummary(turns: [])

    /// Nearest-rank percentile of sorted values.
    static func percentile(_ sorted: [TimeInterval], _ p: Double) -> TimeInterval? {
        guard !sorted.isEmpty else { return nil }
        let rank = Int((p * Double(sorted.count)).rounded(.up))
        return sorted[min(max(rank, 1), sorted.count) - 1]
    }
}

/// The session's event sink: appends every event to `events.jsonl` and keeps the latency
/// records in memory for `LatencySummary`, so the summary doesn't have to re-read the log.
///
/// Events arriving after `close()` are dropped: engine tasks that were already in flight when
/// the interview ended can still log, and writing to a closed `FileHandle` raises.
final class SessionRecorder: SessionEventSink {
    private let file: JSONLinesEventSink?
    private let state = Mutex<(latencies: [TurnLatency], closed: Bool)>(([], false))

    /// - Parameter fileURL: `events.jsonl`; nil keeps nothing on disk.
    init(fileURL: URL?) throws {
        file = try fileURL.map { try JSONLinesEventSink(url: $0) }
    }

    func record(_ event: SessionEvent) {
        // Under the lock, so `close()` can't slip in between the check and the write.
        state.withLock { s in
            guard !s.closed else { return }
            file?.record(event)
            if case .latency(let turn) = event.kind { s.latencies.append(turn) }
        }
    }

    var latencies: [TurnLatency] { state.withLock { $0.latencies } }

    var isClosed: Bool { state.withLock { $0.closed } }

    func close() {
        state.withLock { s in
            guard !s.closed else { return }
            s.closed = true
            file?.close()
        }
    }
}
