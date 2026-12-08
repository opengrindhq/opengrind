import Foundation

/// An incremental parser for `text/event-stream` bodies (the WHATWG server-sent events
/// format), fed with chunks that may split anywhere: inside a line, inside a UTF-8
/// sequence, or between the `\r` and `\n` of a CRLF.
///
/// It splits on bytes rather than characters, which is safe because `\r` and `\n` never
/// occur inside a multi-byte UTF-8 sequence; a line is only decoded once it is complete.
struct SSEParser {
    struct Event: Equatable, Sendable {
        /// The `event:` field, if the server sent one.
        var name: String?
        /// The `data:` lines joined with `\n`.
        var data: String
    }

    private var line: [UInt8] = []
    private var previousByteWasCR = false
    private var atStreamStart = true
    private var eventName: String?
    private var dataLines: [String] = []

    /// Consumes a chunk and returns the events it completed.
    mutating func feed(_ chunk: some Sequence<UInt8>) -> [Event] {
        var events: [Event] = []
        for byte in chunk {
            switch byte {
            case 0x0A where previousByteWasCR:
                // The LF of a CRLF whose CR ended the line already.
                previousByteWasCR = false
            case 0x0A, 0x0D:
                previousByteWasCR = byte == 0x0D
                if let event = endLine() { events.append(event) }
            default:
                previousByteWasCR = false
                line.append(byte)
            }
        }
        return events
    }

    /// Flushes what is left when the body ends. The spec says to drop an event that was
    /// never terminated by a blank line; we dispatch it instead, so a server that forgets
    /// the final blank line doesn't lose its last event (`message_stop`, `[DONE]`).
    mutating func finish() -> [Event] {
        var events: [Event] = []
        if !line.isEmpty, let event = endLine() { events.append(event) }
        if let event = dispatch() { events.append(event) }
        return events
    }

    private mutating func endLine() -> Event? {
        defer { line.removeAll(keepingCapacity: true) }
        var bytes = line[...]
        if atStreamStart {
            atStreamStart = false
            // A UTF-8 byte order mark at the very start of the stream is ignored.
            if bytes.starts(with: [0xEF, 0xBB, 0xBF]) { bytes = bytes.dropFirst(3) }
        }
        if bytes.isEmpty { return dispatch() }
        let text = String(decoding: bytes, as: UTF8.self)
        if text.hasPrefix(":") { return nil }  // comment / keep-alive
        let field: Substring
        var value: Substring
        if let colon = text.firstIndex(of: ":") {
            field = text[..<colon]
            value = text[text.index(after: colon)...]
            if value.hasPrefix(" ") { value = value.dropFirst() }
        } else {
            field = text[...]
            value = ""
        }
        switch field {
        case "event": eventName = String(value)
        case "data": dataLines.append(String(value))
        default: break  // `id` and `retry` don't matter for one-shot request streams
        }
        return nil
    }

    private mutating func dispatch() -> Event? {
        defer { eventName = nil; dataLines.removeAll() }
        guard !dataLines.isEmpty else { return nil }
        return Event(name: eventName, data: dataLines.joined(separator: "\n"))
    }
}
