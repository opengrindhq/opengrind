import Foundation
import Testing
@testable import OpenGrindLLM

@Suite struct SSEParserTests {
    private func parse(_ chunks: [[UInt8]]) -> [SSEParser.Event] {
        var parser = SSEParser()
        var events = chunks.flatMap { parser.feed($0) }
        events += parser.finish()
        return events
    }

    private let stream = "event: a\ndata: {\"t\":\"café ✓\"}\n\n: comment\n\ndata: line1\ndata: line2\n\nevent: b\ndata:no-space\n\n"
    private let expected = [
        SSEParser.Event(name: "a", data: "{\"t\":\"café ✓\"}"),
        SSEParser.Event(name: nil, data: "line1\nline2"),
        SSEParser.Event(name: "b", data: "no-space"),
    ]

    @Test(arguments: ["\n", "\r\n", "\r"])
    func everySplitPointGivesTheSameEvents(newline: String) {
        let bytes = Array(stream.replacingOccurrences(of: "\n", with: newline).utf8)
        #expect(parse([bytes]) == expected)
        #expect(parse(bytes.map { [$0] }) == expected)
        for cut in 1..<bytes.count {
            #expect(parse([Array(bytes[..<cut]), Array(bytes[cut...])]) == expected, "split at \(cut)")
        }
    }

    @Test func crAndLfInSeparateChunksAreOneLineEnding() {
        let events = parse([Array("data: x\r".utf8), Array("\n\r".utf8), Array("\ndata: y\r\n\r\n".utf8)])
        #expect(events == [SSEParser.Event(name: nil, data: "x"), SSEParser.Event(name: nil, data: "y")])
    }

    @Test func eventNameResetsAfterDispatchAndEmptyDataIsSkipped() {
        let events = parse([Array("event: ping\n\nevent: x\ndata: 1\n\ndata: 2\n\n".utf8)])
        #expect(events == [SSEParser.Event(name: "x", data: "1"), SSEParser.Event(name: nil, data: "2")])
    }

    @Test func leadingByteOrderMarkIsIgnored() {
        let events = parse([[0xEF, 0xBB], Array([0xBF] + Array("data: ok\n\n".utf8))])
        #expect(events == [SSEParser.Event(name: nil, data: "ok")])
    }

    @Test func unterminatedLastEventIsStillDelivered() {
        #expect(parse([Array("data: [DONE]".utf8)]) == [SSEParser.Event(name: nil, data: "[DONE]")])
    }
}
