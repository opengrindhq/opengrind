import Foundation

/// Who hears what the new board's page did: the session in the app, the engine in a simulation. Both pass the
/// page's answers through `BoardPageAnswer`, so a report or a refusal reaches the engine the same way wherever the page runs.
public protocol BoardFeedback: Sendable {
    func boardReport(_ report: BoardReport) async
    func drawingFailed(tag: String, reason: String) async
    func boardCuesFailed(seq: Int, cues: [String], reason: String) async
    /// A cue the page performed by taking an older mark off to make room: `did` is the page's answer, which names it and why.
    /// Only for a page older than effects; a newer one's answer comes typed through `boardEffects`.
    func boardTookOff(cue: String, did: String) async
    /// What a done cue did beyond what it asked (`formats/figure.json` engine.effects): a figure replaced, a figure or a mark taken
    /// off and why. `cue` is empty for marks that aged off at a reply.
    func boardEffects(cue: String, effects: [BoardEffect]) async
    /// A cue the page refused after its word was said, with its typed refusal and the tag's seq.
    func drawingRefused(_ result: BoardResult, seq: Int) async
}

extension BoardFeedback {
    public func boardTookOff(cue: String, did: String) async {}
    public func boardEffects(cue: String, effects: [BoardEffect]) async {}
    public func drawingRefused(_ result: BoardResult, seq: Int) async {
        await drawingFailed(tag: result.cue, reason: result.failure ?? "refused")
    }
}

extension InterviewEngine: BoardFeedback {}

/// The page's answers to `open` and to a tag of cues, handed on to a session.
public enum BoardPageAnswer {
    /// What became of a tag of cues.
    public enum Applied: Sendable, Hashable {
        /// Nothing was done: the call failed, or the page refused the tag whole. Every cue of it is told with this reason.
        case whole(String)
        /// The page performed the call; each cue it refused, with "<code>: <hint>".
        case performed(refused: [Refusal])
    }

    public struct Refusal: Sendable, Hashable {
        public var cue: String
        public var reason: String
    }

    /// Why a call to the page's board engine came back with nothing done, as "<code>: <hint>"; nil when it was performed.
    public static func wholeFailure(_ response: BoardResponse?) -> String? {
        guard let response else { return "not-open: the board page did not answer" }
        guard !response.ok else { return nil }
        return response.error.map { "\($0.code.rawValue): \($0.hint)" } ?? "bad-request: the board refused the call"
    }

    /// The answer to `open`: its report goes to the session. Returns why it failed, nil when the board opened. After a failed
    /// open every cue is refused by the page (or its call fails) and told as such.
    @discardableResult
    public static func opened(_ response: BoardResponse?, feedback: some BoardFeedback) async -> String? {
        if let report = response?.report { await feedback.boardReport(report) }
        return wholeFailure(response)
    }

    /// The answer to a reply heard (`BoardRequest.Op.reply`): its report, which names the marks that aged out, goes to the session.
    /// A failed call tells nobody: nothing the teacher did was refused, and the marks stay until the next reply.
    public static func replied(_ response: BoardResponse?, feedback: some BoardFeedback) async {
        if let effects = response?.effects, !effects.isEmpty { await feedback.boardEffects(cue: "", effects: effects) }
        if let report = response?.report { await feedback.boardReport(report) }
    }

    /// The answer to a tag of cues published as drawing `seq`: each cue the page refused is told the way a refused drawing is,
    /// a tag refused whole fails every cue of it, and the report goes to the session.
    @discardableResult
    public static func applied(_ response: BoardResponse?, seq: Int, tag: CueTag, feedback: some BoardFeedback) async -> Applied {
        if let reason = wholeFailure(response) {
            await feedback.boardCuesFailed(seq: seq, cues: tag.cues.map(\.text), reason: reason)
            return .whole(reason)
        }
        var refused: [Refusal] = []
        for result in response?.results ?? [] {
            if result.ok, let effects = result.effects {
                // The typed answer: what the cue did beyond what it asked.
                let told = effects.filter { $0.kind == "replaced" || $0.kind == "took-off" || $0.kind == "fallback" }
                if !told.isEmpty { await feedback.boardEffects(cue: result.cue, effects: told) }
            } else if result.ok, let did = result.did, did.contains("took off") {
                // A page older than effects says it only in words.
                await feedback.boardTookOff(cue: result.cue, did: did)
            }
            guard let reason = result.failure else { continue }
            refused.append(Refusal(cue: result.cue, reason: reason))
            await feedback.drawingRefused(result, seq: seq)
        }
        if let report = response?.report { await feedback.boardReport(report) }
        return .performed(refused: refused)
    }
}
