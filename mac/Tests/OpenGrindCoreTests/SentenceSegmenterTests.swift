import Testing
@testable import OpenGrindCore

@Suite struct SentenceSegmenterTests {
    /// Feeds text in small pieces, the way a model streams, and collects every sentence.
    func segment(_ text: String, pieceSize: Int = 3) -> [String] {
        var s = SentenceSegmenter()
        var out: [String] = []
        var i = text.startIndex
        while i < text.endIndex {
            let j = text.index(i, offsetBy: pieceSize, limitedBy: text.endIndex) ?? text.endIndex
            out += s.feed(String(text[i..<j]))
            i = j
        }
        return out + s.finish()
    }

    @Test func splitsOnSentenceEnds() {
        #expect(segment("Okay. What's the complexity? Walk me through it!") ==
                ["Okay.", "What's the complexity?", "Walk me through it!"])
    }

    @Test(arguments: [1, 2, 5, 50])
    func resultDoesNotDependOnChunking(pieceSize: Int) {
        let text = "Right. So that's O(n log n). E.g. sorting first works, i.e. it's fine. What about 1.5 or 2.25? Done."
        #expect(segment(text, pieceSize: pieceSize) ==
                ["Right.", "So that's O(n log n).", "E.g. sorting first works, i.e. it's fine.", "What about 1.5 or 2.25?", "Done."])
    }

    @Test func doesNotSplitAbbreviationsOrDecimals() {
        #expect(segment("Use e.g. a set. Values like 3.14 are fine.") == ["Use e.g. a set.", "Values like 3.14 are fine."])
        #expect(segment("Compare it vs. the brute force.") == ["Compare it vs. the brute force."])
        #expect(segment("Check node.next before you move.") == ["Check node.next before you move."])
    }

    @Test func doesNotSplitInsideParentheses() {
        #expect(segment("Try a small case (e.g. one element. Or two) first. Then run it.") ==
                ["Try a small case (e.g. one element. Or two) first.", "Then run it."])
    }

    @Test func splitsAfterClosingParenAndQuotes() {
        #expect(segment("That's O(n). What about space?") == ["That's O(n).", "What about space?"])
        #expect(segment("You said \"sorted.\" Is it?") == ["You said \"sorted.\"", "Is it?"])
    }

    @Test func lowercaseAfterPeriodIsNotABoundary() {
        #expect(segment("It runs in approx. three passes.") == ["It runs in approx. three passes."])
    }

    @Test func newlinesSplitAndListMarkersStay() {
        #expect(segment("First line\nSecond line") == ["First line", "Second line"])
        #expect(segment("1. Sort it\n2. Scan it") == ["1. Sort it", "2. Scan it"])
    }

    @Test func waitsForTheNextWordBeforeSplittingAPeriod() {
        var s = SentenceSegmenter()
        #expect(s.feed("Okay.").isEmpty)
        #expect(s.feed(" ").isEmpty)
        #expect(s.feed("So") == ["Okay."])
        #expect(s.finish() == ["So"])
    }

    @Test func questionMarkSplitsWithoutWaitingForTheNextWord() {
        var s = SentenceSegmenter()
        #expect(s.feed("Is it sorted? ") == ["Is it sorted?"])
    }

    @Test func overlongSentenceSplitsAtAClauseBreak() {
        var s = SentenceSegmenter(softLimit: 80)
        let long = "So the idea would be that we keep a running window over the array, and every time it grows past the limit we shrink it from the left side until it fits again"
        let out = s.feed(long) + s.finish()
        #expect(out.count >= 2)
        #expect(out[0].hasSuffix(","))
        #expect(out.joined(separator: " ") == long)
    }

    @Test func ellipsisAndRunsOfPunctuation() {
        #expect(segment("Hmm... let me see. Really?! Okay.") == ["Hmm... let me see.", "Really?!", "Okay."])
    }
}
