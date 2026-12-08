import Foundation

/// Splits streaming text into sentences as early as it safely can, so the first sentence
/// can go to text-to-speech while the model is still writing the rest.
///
/// A boundary is a run of `.`, `!`, `?` or `…` (plus closing quotes or brackets) followed
/// by whitespace, or a newline. It does not split:
/// - inside numbers, dotted names and abbreviations with no space after the dot ("1.5", "node.next");
/// - after "e.g.", "i.e.", "vs.", "etc." and similar when the next word is lowercase;
/// - inside unclosed parentheses or brackets ("(e.g. sorted. Or not)");
/// - after a list marker at the start of a line ("1. First").
///
/// For a `.` the segmenter waits for the next non-space character before deciding, which
/// costs one streamed token; `!` and `?` followed by whitespace split immediately.
/// A sentence that grows past `softLimit` characters without a boundary is split at the
/// last clause break (comma, semicolon, colon, dash) so TTS isn't kept waiting.
public struct SentenceSegmenter: Sendable {
    public var softLimit: Int
    private var buffer: [Character] = []

    private static let abbreviations: Set<String> = [
        "e.g", "i.e", "eg", "ie", "vs", "etc", "approx", "cf", "mr", "mrs", "ms", "dr", "st", "no", "fig", "resp", "aka",
    ]
    private static let terminators: Set<Character> = [".", "!", "?", "…"]
    private static let closers: Set<Character> = ["\"", "'", ")", "]", "”", "’"]

    public init(softLimit: Int = 220) {
        self.softLimit = softLimit
    }

    /// Adds streamed text and returns any sentences that are now complete.
    public mutating func feed(_ text: String) -> [String] {
        buffer.append(contentsOf: text)
        return drain(final: false)
    }

    /// Ends the stream and returns whatever is left as a final sentence.
    public mutating func finish() -> [String] {
        drain(final: true)
    }

    /// Words of the sentence being written that no output has carried yet: where a board tag
    /// in the middle of it sits.
    public var pendingWordCount: Int {
        buffer.split(whereSeparator: \.isWhitespace).count
    }

    private mutating func drain(final: Bool) -> [String] {
        var out: [String] = []
        while true {
            switch nextBoundary(final: final) {
            case .split(let end, let resume):
                emit(String(buffer[..<end]), into: &out)
                buffer.removeFirst(resume)
            case .undecided, .none:
                if final {
                    emit(String(buffer), into: &out)
                    buffer.removeAll()
                } else if buffer.count > softLimit, let cut = softCut() {
                    emit(String(buffer[..<cut]), into: &out)
                    buffer.removeFirst(cut)
                    continue
                }
                return out
            }
        }
    }

    private func emit(_ sentence: String, into out: inout [String]) {
        let s = sentence.trimmed
        if !s.isEmpty { out.append(s) }
    }

    private enum Boundary {
        /// Sentence is `buffer[..<end]`; drop `resume` characters before continuing.
        case split(end: Int, resume: Int)
        /// A possible boundary needs more input to decide.
        case undecided
        case none
    }

    private func nextBoundary(final: Bool) -> Boundary {
        var depth = 0
        var i = 0
        let n = buffer.count
        while i < n {
            let ch = buffer[i]
            if ch == "\n" {
                return .split(end: i, resume: i + 1)
            }
            if ch == "(" || ch == "[" { depth += 1 }
            if (ch == ")" || ch == "]") && depth > 0 { depth -= 1 }
            guard Self.terminators.contains(ch) else { i += 1; continue }

            // Consume the whole terminator run and any closing quotes/brackets.
            var j = i
            while j < n, Self.terminators.contains(buffer[j]) { j += 1 }
            while j < n, Self.closers.contains(buffer[j]) {
                if (buffer[j] == ")" || buffer[j] == "]") && depth > 0 { depth -= 1 }
                j += 1
            }
            guard j < n else { return final ? .none : .undecided }
            guard buffer[j].isWhitespace else { i = j; continue }
            if depth > 0 { i = j; continue }

            let run = buffer[i..<j]
            let isDotOnly = run.allSatisfy { $0 == "." || Self.closers.contains($0) }
            if isDotOnly {
                if isListMarker(endingAt: i) || isAbbreviation(endingAt: i, mustBeFinal: true) { i = j; continue }
                // A dot needs to see the next word: a lowercase continuation means it wasn't an ending.
                var k = j
                while k < n, buffer[k].isWhitespace, buffer[k] != "\n" { k += 1 }
                guard k < n else { return final ? .none : .undecided }
                if buffer[k] != "\n", buffer[k].isLowercase { i = j; continue }
                if isAbbreviation(endingAt: i, mustBeFinal: false), buffer[k] != "\n", !buffer[k].isUppercase { i = j; continue }
            }
            return .split(end: j, resume: j)
        }
        return .none
    }

    /// The word right before position `dot` (exclusive), lowercased, with inner dots kept.
    private func word(before dot: Int) -> String {
        var s = dot
        while s > 0, buffer[s - 1].isLetter || buffer[s - 1] == "." { s -= 1 }
        return String(buffer[s..<dot]).lowercased()
    }

    /// "e.g." and "i.e." never end a sentence; others ("etc.") only before a capital.
    private func isAbbreviation(endingAt dot: Int, mustBeFinal: Bool) -> Bool {
        let w = word(before: dot)
        guard Self.abbreviations.contains(w) else { return false }
        let neverFinal: Set<String> = ["e.g", "i.e", "eg", "ie", "vs", "cf", "approx"]
        return mustBeFinal ? neverFinal.contains(w) : true
    }

    /// "1." or "12." alone at the start of a line is a list marker, not a sentence.
    private func isListMarker(endingAt dot: Int) -> Bool {
        var s = dot
        while s > 0, buffer[s - 1].isNumber { s -= 1 }
        guard s < dot, dot - s <= 2 else { return false }
        var k = s
        while k > 0, buffer[k - 1] == " " || buffer[k - 1] == "\t" { k -= 1 }
        return k == 0 || buffer[k - 1] == "\n"
    }

    /// Where to cut an over-long sentence: after the last clause break, else the last space.
    private func softCut() -> Int? {
        let minimum = 40
        var lastSpace: Int?
        for i in stride(from: buffer.count - 1, through: minimum, by: -1) {
            let ch = buffer[i]
            if ch == " " {
                let prev = buffer[i - 1]
                if prev == "," || prev == ";" || prev == ":" || prev == "—" || prev == "–" { return i }
                if lastSpace == nil { lastSpace = i }
            }
        }
        return lastSpace
    }
}
