/// Removes `<think>…</think>` spans from streamed text, for local reasoning models that
/// write their chain of thought inline. Stream-safe: a tag split across chunks is held
/// back until it can be recognised, and text inside a span is never emitted.
struct ThinkTagFilter {
    static let open = "<think>"
    static let close = "</think>"

    private var inside: Bool
    private var pending = ""
    /// Models put a blank line after `</think>`; it would reach TTS as leading silence.
    private var skipLeadingWhitespace = false

    /// - Parameter startsInside: For chat templates that already open `<think>` in the
    ///   prompt, so the output begins mid-thought and only the closing tag appears.
    init(startsInside: Bool = false) {
        inside = startsInside
    }

    /// Feeds a chunk; returns the visible text it completes.
    mutating func feed(_ chunk: String) -> String {
        var buffer = pending + chunk
        pending = ""
        var visible = ""
        while true {
            let tag = inside ? Self.close : Self.open
            if let range = buffer.range(of: tag) {
                if !inside { visible += emit(String(buffer[..<range.lowerBound])) }
                buffer = String(buffer[range.upperBound...])
                inside.toggle()
                if !inside { skipLeadingWhitespace = true }
                continue
            }
            // Hold back a tail that could be the start of the tag we're looking for.
            let held = Self.longestSuffix(of: buffer, thatPrefixes: tag)
            pending = String(buffer.suffix(held))
            if !inside { visible += emit(String(buffer.dropLast(held))) }
            return visible
        }
    }

    /// Flushes held-back text at the end of the stream. An unclosed `<think>` swallows the
    /// rest: showing half a thought is worse than showing nothing.
    mutating func finish() -> String {
        defer { pending = "" }
        return inside ? "" : emit(pending)
    }

    private mutating func emit(_ text: String) -> String {
        guard skipLeadingWhitespace else { return text }
        let trimmed = text.drop(while: \.isWhitespace)
        if !trimmed.isEmpty { skipLeadingWhitespace = false }
        return String(trimmed)
    }

    private static func longestSuffix(of text: String, thatPrefixes tag: String) -> Int {
        for length in stride(from: min(tag.count - 1, text.count), through: 1, by: -1)
        where text.hasSuffix(tag.prefix(length)) {
            return length
        }
        return 0
    }
}
