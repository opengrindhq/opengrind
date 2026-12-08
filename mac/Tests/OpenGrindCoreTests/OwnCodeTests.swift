import Foundation
import Testing
@testable import OpenGrindCore

/// The candidate's own lines are their code less the starter, both read the same way, with no rule
/// that knows a language.
@Suite struct OwnCodeTests {
    static let starter = "class Solution {\n    public int f(int[] a) {\n\n    }\n}\n"

    @Test("The starter itself is nobody's code, however it is indented or spaced")
    func starterIsZero() {
        let respaced = Self.starter.replacingOccurrences(of: "    ", with: "\t") + "\n\n"
        #expect(OwnCode.count(in: respaced, starter: Self.starter) == 0)
    }

    @Test("A typed line counts, and so does a comment or a line of plan they wrote")
    func typedLinesCount() {
        let one = Self.starter.replacingOccurrences(of: "{\n\n    }", with: "{\n        return a.length;\n    }")
        #expect(OwnCode.lines(in: one, starter: Self.starter) == ["return a.length;"])
        let planned = Self.starter.replacingOccurrences(of: "{\n\n    }", with: "{\n        // sort, then walk\n        -- two pointers\n    }")
        #expect(OwnCode.count(in: planned, starter: Self.starter) == 2)
    }

    @Test("A starter line they changed is theirs")
    func changedLineCounts() {
        let changed = Self.starter.replacingOccurrences(of: "int[] a", with: "int[] nums")
        #expect(OwnCode.lines(in: changed, starter: Self.starter) == ["public int f(int[] nums) {"])
    }

    @Test("Starter lines moved or pasted again stay the starter's, each taken once")
    func movedAndRepasted() {
        let moved = "}\n}\npublic int f(int[] a) {\nclass Solution {\n"
        #expect(OwnCode.count(in: moved, starter: Self.starter) == 0)
        // The starter has two "}" lines: a third is theirs.
        let extra = Self.starter + "}\n"
        #expect(OwnCode.lines(in: extra, starter: Self.starter) == ["}"])
        let twice = Self.starter + Self.starter
        #expect(OwnCode.count(in: twice, starter: Self.starter) == 4, "the second copy's lines are each a line more than the starter has")
    }

    @Test("A Build project's file headers are the app's marker, never code")
    func headersIgnored() {
        let project = "=== shelf.py ===\nclass Shelf:\n    pass\n=== book.py ===\nclass Book:\n    pass\n"
        #expect(OwnCode.lines(in: project, starter: "class Shelf:\n    pass\n") == ["class Book:", "pass"])
    }

    @Test("With an empty starter every line that isn't blank counts")
    func noStarter() {
        #expect(OwnCode.count(in: "# a note\n\nx = 1\n   \n", starter: "") == 2)
        #expect(OwnCode.count(in: Fixtures.solution, starter: "") == 7)
    }
}
