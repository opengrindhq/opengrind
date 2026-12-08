import Foundation
import Testing
@testable import OpenGrindAudio

@Suite struct TranscriptScoringTests {
    @Test func notationIdentifiersAndNumbersCompareEqual() {
        let words = TranscriptScoring.words
        #expect(words("O(n log n)") == words("O of n log n"))
        #expect(words("O(N^2) space") == ["o", "of", "n", "squared", "space"])
        #expect(words("O(n²)") == words("o of n squared"))
        #expect(words("O(n*amount)") == words("O of n times amount"))
        #expect(words("O(1)") == ["o", "of", "one"])
        #expect(words("maxProfit and max_profit") == ["max", "profit", "and", "max", "profit"])
        #expect(words("KthLargest") == ["kth", "largest"])
        #expect(words("min-heap, self.heap") == ["min", "heap", "self", "heap"])
        #expect(words("27 coins, 10,000 and 3rd") == ["twenty", "seven", "coins", "ten", "thousand", "and", "third"])
        #expect(words("10^5") == words("ten to the five"))
        #expect(words("Oh, I see.") == ["o", "i", "see"])
    }

    @Test func mishearingsStayErrors() {
        let heard = TranscriptScoring.words("I often forget the teacher, it's OFN")
        #expect(!TranscriptScoring.contains(term: "O of n", in: heard))
        #expect(!TranscriptScoring.contains(term: "integer", in: heard))
        #expect(TranscriptScoring.contains(term: "often", in: heard))
    }

    @Test func termsMatchAnyAlternativeAsWholeWordsInOrder() {
        let heard = TranscriptScoring.words("I'll import heap Q, then heappush.")
        #expect(TranscriptScoring.contains(term: "heapq|heap q", in: heard))
        #expect(TranscriptScoring.contains(term: "heap push|heappush", in: heard))
        #expect(!TranscriptScoring.contains(term: "heap pop", in: heard))
        #expect(!TranscriptScoring.contains(term: "port", in: heard), "whole words only")
    }

    @Test func editDistanceCountsWords() {
        #expect(TranscriptScoring.editDistance(reference: ["a", "b", "c"], hypothesis: ["a", "c", "d"]) == 2)
        #expect(TranscriptScoring.editDistance(reference: [], hypothesis: ["a"]) == 1)
        #expect(TranscriptScoring.editDistance(reference: ["a"], hypothesis: []) == 1)
    }
}

@Suite struct RecognitionVocabularyTests {
    @Test func prepareKeepsTheCallersOrderUpToTheLimit() {
        let prepared = VocabularyTerms.prepare(["O of n", "o of N", "dp", "hash map", "heapify"], limit: 2)
        #expect(prepared == ["O of n", "hash map"])
    }

    @Test func knownMishearingsAreKeyedBySpokenForm() {
        #expect(VocabularyTerms.mishearings(of: "O of n").contains("often"))
        #expect(VocabularyTerms.mishearings(of: "integer") == ["teacher"])
        #expect(VocabularyTerms.mishearings(of: "max profit").isEmpty)
    }
}
