import Foundation
import Testing
@testable import OpenGrindCore

/// Stretches of a recorded practice interview (Best Time to Buy and Sell Stock, voice, C++,
/// 30 minutes, Haiku 5.5 talker, Sonnet 5.5 thinker), copied from its events.jsonl.
enum RecordedInterview1 {
    /// The speech-input events from the candidate's turn after the interviewer's "Okay." (engine
    /// clock 227) to "What do you think?" (clock 246), each with the clock it was logged at. The
    /// phase was approach. The talker answered all three turns with `[WAIT]`, and the next words
    /// were the candidate's "Hello, are you there?" 38 s later.
    static let waitedQuestion = """
        {"clock":227.2938,"event":{"speechStarted":{"at":227.127718125}}}
        {"clock":227.8962,"event":{"partial":{"at":227.86234312500002,"text":"this one"}}}
        {"clock":228.3176,"event":{"partial":{"at":228.29171812500002,"text":"this one i think"}}}
        {"clock":228.8098,"event":{"partial":{"at":228.71834312500002,"text":"this one i think i"}}}
        {"clock":228.8962,"event":{"paused":{"at":228.627718125}}}
        {"clock":228.9286,"event":{"turnScore":{"at":228.627718125,"probability":0.013071835041046143}}}
        {"clock":228.9592,"event":{"transcript":{"end":228.627718125,"start":227.127718125,"text":"Just one teacher value."}}}
        {"clock":229.1058,"event":{"partial":{"at":229.062343125,"text":"this one i think i do"}}}
        {"clock":232.5024,"event":{"speechStarted":{"at":232.347718125}}}
        {"clock":233.1273,"event":{"partial":{"at":233.091718125,"text":"and"}}}
        {"clock":233.205,"event":{"partial":{"at":233.17703062500001,"text":"and teach"}}}
        {"clock":233.5059,"event":{"partial":{"at":233.43303062500001,"text":"and teacher"}}}
        {"clock":233.6955,"event":{"paused":{"at":233.38771812500002}}}
        {"clock":233.7051,"event":{"partial":{"at":233.587718125,"text":"and teacher val"}}}
        {"clock":233.7413,"event":{"turnScore":{"at":233.38771812500002,"probability":0.7995262145996094}}}
        {"clock":233.7472,"event":{"transcript":{"end":233.38771812500002,"start":232.347718125,"text":"in teacher value."}}}
        {"clock":233.802,"event":{"resumed":{"at":233.627718125}}}
        {"clock":233.8082,"event":{"partial":{"at":233.777030625,"text":"and teacher value"}}}
        {"clock":234.1962,"event":{"paused":{"at":233.847718125}}}
        {"clock":234.2239,"event":{"turnScore":{"at":233.847718125,"probability":0.08354455232620239}}}
        {"clock":234.2534,"event":{"transcript":{"end":233.847718125,"start":232.347718125,"text":"And teacher value. Yeah."}}}
        {"clock":245.1938,"event":{"speechStarted":{"at":245.066849083}}}
        {"clock":245.7099,"event":{"partial":{"at":245.69084908300002,"text":"what do you"}}}
        {"clock":245.8146,"event":{"partial":{"at":245.776161583,"text":"what do you think"}}}
        {"clock":245.9941,"event":{"paused":{"at":245.706849083}}}
        {"clock":246.0231,"event":{"turnScore":{"at":245.706849083,"probability":0.028926610946655273}}}
        {"clock":246.0561,"event":{"transcript":{"end":245.706849083,"start":245.066849083,"text":"What do you think?"}}}
        {"clock":246.1059,"event":{"turnScore":{"at":245.706849083,"probability":0.5144633054733276}}}
        """
}

extension SpeechInputEvent {
    /// The same event `d` seconds later.
    func shifted(by d: TimeInterval) -> SpeechInputEvent {
        switch self {
        case .speechStarted(let at): .speechStarted(at: at + d)
        case .partial(let text, let at): .partial(text: text, at: at + d)
        case .paused(let at): .paused(at: at + d)
        case .resumed(let at): .resumed(at: at + d)
        case .turnScore(let p, let at): .turnScore(probability: p, at: at + d)
        case .transcript(let text, let start, let end): .transcript(text: text, start: start + d, end: end + d)
        case .level, .problem, .evidence, .roomMeasured: self
        }
    }
}

extension Harness {
    /// Sends logged speech-input events at their logged times, shifted so the first arrives
    /// `lead` seconds from now, and waits for the engine to take each one.
    ///
    /// A scripted reply takes no clock time, so before the clock moves on, any committed reply
    /// and its line are left to finish: moving on while one still streams lets the candidate's
    /// next words land before it, which the engine reads as a premature end of turn.
    func replaySpeech(_ lines: String, lead: TimeInterval = 1) async throws {
        struct Line: Decodable { var clock: TimeInterval; var event: SpeechInputEvent }
        let events = try lines.split(separator: "\n").map { try JSONDecoder().decode(Line.self, from: Data($0.utf8)) }
        guard let input, let first = events.first else { return }
        let offset = clock.now + lead - first.clock
        func taken() -> Int { sink.events.filter { if case .speechInput = $0.kind { true } else { false } }.count }
        func settled() async throws {
            try await eventually("the reply settled") {
                let committed = await engine.run.map { !$0.speculative } ?? false
                let speaking = await engine.utterance != nil
                return !committed && !speaking
            }
        }
        for line in events {
            let at = line.clock + offset
            if at > clock.now {
                try await settled()
                try await advance(by: at - clock.now)
            }
            try await settled()
            let before = taken()
            input.send(line.event.shifted(by: offset))
            try await eventually("replayed \(line.event)") { taken() > before }
        }
    }
}
