import Testing
@testable import OpenGrindLLM

@Suite struct ThinkTagFilterTests {
    private func run(_ chunks: [String], startsInside: Bool = false) -> String {
        var filter = ThinkTagFilter(startsInside: startsInside)
        return chunks.map { filter.feed($0) }.joined() + filter.finish()
    }

    private let text = "Hello <think>is the array sorted? </think>\n\nGo ahead and code it."

    @Test func stripsThinkSpansWherverTheChunksSplit() {
        let expected = "Hello Go ahead and code it."
        #expect(run([text]) == expected)
        #expect(run(text.map(String.init)) == expected)
        for cut in 1..<text.count {
            let i = text.index(text.startIndex, offsetBy: cut)
            #expect(run([String(text[..<i]), String(text[i...])]) == expected, "split at \(cut)")
        }
    }

    @Test func neverEmitsThinkingText() {
        var filter = ThinkTagFilter()
        var emitted: [String] = []
        for c in text { emitted.append(filter.feed(String(c))) }
        #expect(!emitted.joined().contains("sorted"))
        #expect(!emitted.joined().contains("<"))
    }

    @Test func outputThatStartsMidThought() {
        #expect(run(["plan: ask about", " dupes</th", "ink>\nAny duplicates?"], startsInside: true) == "Any duplicates?")
    }

    @Test func unclosedThinkSwallowsTheRest() {
        #expect(run(["Okay. <think>never", " closed"]) == "Okay. ")
    }

    @Test func lookalikesPassThrough() {
        #expect(run(["a < b, <thin", "king> and <b>"]) == "a < b, <thinking> and <b>")
        #expect(run(["ends with <"]) == "ends with <")
    }

    @Test func severalSpans() {
        #expect(run(["<think>a</think>One. <think>b</think> Two."]) == "One. Two.")
    }
}
