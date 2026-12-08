import Foundation

/// Drops a spoken turn that is the interviewer's own voice coming back through the speakers
///. Echo cancellation leaves a faint tail of the line,
/// and the recogniser turns it into words: in a recorded Learn session, "What is the
/// lowest price so far there?" came back as "Which time so far they have?", and was answered.
///
/// Echo stops when the line stops. Every echo of that session began over the line and ended
/// within 0.2 s of its end; the candidate's own early answer ran 1.8 s past it. So a turn counts
/// as echo only when it began over the line, ended within `endWindow` of the line's end (before
/// or after: a turn that paused well before it, with the line still going, is not a tail), and
/// either the recogniser was unsure of it (the echoes scored 0.44–0.70; real speech 0.84–1.0)
/// or its words are the line's own. Never on headphones, which carry no echo, and never for
/// speech that began after the line: an answer, however short, is untouched.
public struct EchoFilter: Sendable, Hashable {
    public var isEnabled = true
    /// The turn's pause came at most this long before or after the line ended.
    public var endWindow: TimeInterval = 0.6
    /// …and the recogniser's confidence was below this.
    public var maxConfidence: Float = 0.8

    public init() {}

    /// Why the turn is echo, for the log; nil if it counts.
    public func echoReason(
        route: OutputRoute, beganDuringLine: Bool, endedAfterLine: TimeInterval, text: String,
        evidence: SpeechEvidence?, line: String
    ) -> String? {
        guard isEnabled, route != .headphones, beganDuringLine, abs(endedAfterLine) <= endWindow,
              let evidence, !line.isEmpty else { return nil }
        let ended = String(format: "began over the line, ended %.2f s after it", endedAfterLine)
        if let c = evidence.recognizerConfidence, c < maxConfidence {
            return "echo: " + ended + String(format: ", recogniser %.2f", c)
        }
        let lineWords = Set(line.lowercased().spokenWords)
        let words = text.lowercased().spokenWords
        if !words.isEmpty, words.allSatisfy({ Self.isInLine($0, lineWords) }) {
            return "echo: " + ended + ", only the line's words"
        }
        return nil
    }

    /// Why speech heard over the line is echo, judged while the line still plays; nil if it may
    /// be the candidate. On speakers only, for words the live recogniser never heard (no partial)
    /// that the re-decode made out of the sound and is unsure of (below `maxConfidence`, or no
    /// score). Every stop of that kind in the recorded sessions that was echo scored
    /// 0.41–0.76 or had no score; the one sure real answer among them scored 0.82. Once such a
    /// turn has stopped the line it ends with it, so `echoReason` nearly always dropped it then
    /// anyway: this mostly spares the line the stop.
    public func overLineReason(route: OutputRoute, evidence: SpeechEvidence?) -> String? {
        guard isEnabled, route != .headphones, let evidence, !evidence.streamingHeard else { return nil }
        if let c = evidence.recognizerConfidence, c >= maxConfidence { return nil }
        let score = evidence.recognizerConfidence.map { String(format: "recogniser %.2f", $0) } ?? "no recogniser score"
        return "echo: over the line, no live words, " + score
    }

    /// The word is one of the line's, or sounds like one: the recogniser hears an echoed "days"
    /// as "ways". Words of three letters or more within one edit of a line word count.
    public static func isInLine(_ word: String, _ lineWords: Set<String>) -> Bool {
        if lineWords.contains(word) { return true }
        guard word.count >= 3 else { return false }
        return lineWords.contains { $0.count >= 3 && abs($0.count - word.count) <= 1 && withinOneEdit(word, $0) }
    }

    static func withinOneEdit(_ a: String, _ b: String) -> Bool {
        let a = Array(a), b = Array(b)
        if a.count == b.count { return zip(a, b).filter { $0 != $1 }.count <= 1 }
        let (short, long) = a.count < b.count ? (a, b) : (b, a)
        var i = 0, j = 0, skipped = false
        while i < short.count && j < long.count {
            if short[i] == long[j] { i += 1; j += 1; continue }
            if skipped { return false }
            skipped = true
            j += 1
        }
        return true
    }
}
