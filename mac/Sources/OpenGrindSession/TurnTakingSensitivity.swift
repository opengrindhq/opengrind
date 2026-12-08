import Foundation
import OpenGrindCore

/// How quickly the interviewer takes its turn once the candidate pauses: the Settings slider
/// "patient ↔ snappy".
///
/// `balanced` is exactly the behaviour spec's table, i.e.
/// `TurnPolicy()`'s defaults. The other steps move every end-of-turn silence and the
/// speculative-start threshold together; the table and the reasons for each number are in
/// docs/mac/modules/session.md § Turn-taking sensitivity.
///
/// Only end of turn moves. Barge-in (how easily the candidate can interrupt the interviewer),
/// silence nudges, backchannels and cut-ins keep their defaults: barge-in on speakers guards
/// against the interviewer's own echo, and nudges are interview behaviour, not turn-taking.
public enum TurnTakingSensitivity: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case patient, relaxed, balanced, brisk, snappy

    public var id: String { rawValue }

    public var displayName: String {
        switch self {
        case .patient: "Patient"
        case .relaxed: "Relaxed"
        case .balanced: "Balanced"
        case .brisk: "Brisk"
        case .snappy: "Snappy"
        }
    }

    /// What this step feels like, in words. The exact silences are `thresholds`.
    public var plainDescription: String {
        switch self {
        case .patient: "Waits longest before replying, so you can stop and think."
        case .relaxed: "Gives you room to pause before it replies."
        case .balanced: "Replies soon after you finish, and waits when you seem mid-thought."
        case .brisk: "Replies quickly once you stop."
        case .snappy: "Replies as soon as you stop, so a long pause may get cut in on."
        }
    }

    /// The thresholds this step uses.
    public struct Thresholds: Sendable, Hashable {
        /// Silence after a pause scored ≥ `TurnPolicy.highScore` (0.85).
        public var highScoreSilence: TimeInterval
        /// Silence after a pause scored ≥ `TurnPolicy.midScore` (0.5).
        public var midScoreSilence: TimeInterval
        /// Silence after a low or unknown score, in clarify/approach/follow-ups.
        public var lowScoreSilence: TimeInterval
        /// Silence after a low score while coding or testing (thinking aloud).
        public var lowScoreSilenceThinkingAloud: TimeInterval
        /// Extra silence when the text ends mid-clause ("so we take the").
        public var continuationPenalty: TimeInterval
        /// Silence after text that stops mid-thought ("then we", "so", "because").
        public var midThoughtSilence: TimeInterval
        /// Turn score at which the talker request starts before end of turn.
        public var speculativeScore: Double
    }

    public var thresholds: Thresholds {
        switch self {
        case .patient:
            Thresholds(highScoreSilence: 0.40, midScoreSilence: 1.00, lowScoreSilence: 2.20,
                       lowScoreSilenceThinkingAloud: 3.20, continuationPenalty: 1.00, midThoughtSilence: 15,
                       speculativeScore: 0.70)
        case .relaxed:
            Thresholds(highScoreSilence: 0.30, midScoreSilence: 0.85, lowScoreSilence: 1.90,
                       lowScoreSilenceThinkingAloud: 2.80, continuationPenalty: 0.90, midThoughtSilence: 13.5,
                       speculativeScore: 0.65)
        case .balanced:
            Thresholds(highScoreSilence: 0.20, midScoreSilence: 0.70, lowScoreSilence: 1.60,
                       lowScoreSilenceThinkingAloud: 2.50, continuationPenalty: 0.80, midThoughtSilence: 12,
                       speculativeScore: 0.60)
        case .brisk:
            Thresholds(highScoreSilence: 0.20, midScoreSilence: 0.55, lowScoreSilence: 1.35,
                       lowScoreSilenceThinkingAloud: 2.20, continuationPenalty: 0.65, midThoughtSilence: 11,
                       speculativeScore: 0.55)
        case .snappy:
            Thresholds(highScoreSilence: 0.20, midScoreSilence: 0.45, lowScoreSilence: 1.10,
                       lowScoreSilenceThinkingAloud: 1.90, continuationPenalty: 0.50, midThoughtSilence: 10,
                       speculativeScore: 0.50)
        }
    }

    /// Writes this step's thresholds into `policy`, leaving its score bands, word lists and
    /// phases alone.
    public func apply(to policy: inout TurnPolicy) {
        let t = thresholds
        policy.highScoreSilence = t.highScoreSilence
        policy.midScoreSilence = t.midScoreSilence
        policy.lowScoreSilence = t.lowScoreSilence
        policy.lowScoreSilenceThinkingAloud = t.lowScoreSilenceThinkingAloud
        policy.continuationPenalty = t.continuationPenalty
        policy.midThoughtSilence = t.midThoughtSilence
        policy.speculativeScore = t.speculativeScore
    }
}
