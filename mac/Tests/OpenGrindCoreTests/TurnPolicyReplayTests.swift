import Foundation
import Testing
@testable import OpenGrindCore

/// The measurement behind `TurnPolicy.statementsWaitForMidScoreSilence`, kept reproducible: the
/// turn-taking events of the first 12-minute `--audio` simulation (PocketTTS candidate, real
/// ears; tools/turn-replay/) replayed through the real policy, with and without the rule.
///
/// For each pause the candidate spoke again after, end of turn would have come at the required
/// silence, or, when the re-decode covering the pause arrived later, at its arrival (waiting at
/// most `transcriptWait`), as `evaluateTurnEnd` does. A pause followed by more speech within 3 s is
/// a gap inside an answer: ending the turn before it closed is a premature end. Longer gaps were
/// real ends (the interviewer answered).
@Suite struct TurnPolicyReplayTests {
    static let run = URL(fileURLWithPath: #filePath)
        .deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appending(path: "tools/turn-replay/audio-best-time-12min.events.jsonl")

    struct Pause {
        var at: TimeInterval
        var phase: Phase
        var score: Double?
        var partial: String
        /// The re-decode covering this pause, and when the engine got it.
        var decoded: String?
        var decodedAt: TimeInterval?
        /// The candidate's next onset.
        var next: TimeInterval?
        var gap: TimeInterval? { next.map { $0 - at } }
    }

    static func pauses() throws -> [Pause] {
        let settings = EngineSettings()
        var phase = Phase.notStarted
        var partial = ""
        var out: [Pause] = []
        for line in try String(contentsOf: run, encoding: .utf8).split(separator: "\n") {
            let event = try JSONDecoder().decode(SessionEvent.self, from: Data(line.utf8))
            switch event.kind {
            case .phaseChanged(_, let to, _):
                phase = to
            case .speechInput(let input):
                switch input {
                case .partial(let text, _):
                    partial = text
                case .paused(let at):
                    out.append(Pause(at: at, phase: phase, partial: partial))
                case .turnScore(let p, let at) where out.last?.at == at:
                    out[out.count - 1].score = p
                case .transcript(let text, _, let end):
                    if var last = out.popLast() {
                        if last.next == nil, end >= last.at - settings.transcriptTolerance {
                            last.decoded = text
                            last.decodedAt = event.clock
                        }
                        out.append(last)
                    }
                case .resumed(let at), .speechStarted(let at):
                    for i in out.indices where out[i].next == nil && at >= out[i].at { out[i].next = at }
                    if case .speechStarted = input { partial = "" }
                default:
                    break
                }
            default:
                break
            }
        }
        return out
    }

    /// Premature ends of turn under `policy`.
    static func prematureEnds(_ pauses: [Pause], policy: TurnPolicy) -> Int {
        let wait = EngineSettings().transcriptWait
        return pauses.filter { p in
            guard let gap = p.gap, gap <= 3 else { return false }
            let required = policy.requiredSilence(score: p.score, text: p.decoded ?? p.partial, phase: p.phase)
            let transcript = p.decodedAt.map { $0 - p.at } ?? .infinity
            return max(required, min(transcript, required + wait)) < gap
        }.count
    }

    @Test func statementsAtAHighScoreWaitTheMidScoreSilence() throws {
        let pauses = try Self.pauses()
        #expect(pauses.count == 69)
        let gaps = pauses.compactMap(\.gap).filter { $0 <= 3 }.sorted()
        #expect(gaps.count == 62)
        #expect(abs(gaps[gaps.count / 2] - 0.32) < 0.01, "median gap inside an answer")
        #expect(gaps[Int(Double(gaps.count) * 0.9)] < 0.6)

        var before = TurnPolicy()
        before.statementsWaitForMidScoreSilence = false
        #expect(Self.prematureEnds(pauses, policy: before) == 29)
        #expect(Self.prematureEnds(pauses, policy: TurnPolicy()) == 5)
    }
}
