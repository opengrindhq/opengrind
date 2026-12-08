import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The hashes below were written by jobs/verify/runner.py; the app must reach the same ones, or a
/// large test the verifier passed would fail for every candidate.
@Suite("Large answers stored as fingerprints")
struct FingerprintTests {
    static func print(_ sha256: String, _ bytes: Int) -> JSONValue {
        .object(["sha256": .string(sha256), "bytes": .int(Int64(bytes))])
    }

    @Test func exactListMatchesPythonsHash() {
        let expected = Self.print("51bda7ab4e44726cde71fcb6e4b515357059bb6b6dd5146d1fc50f73f11678c6", 7)
        #expect(Comparator.matches(expected: expected, actual: .array([.int(3), .int(1), .int(2)]), mode: .exact))
        #expect(!Comparator.matches(expected: expected, actual: .array([.int(1), .int(2), .int(3)]), mode: .exact))
    }

    @Test func unorderedNestedSortsBothLevels() {
        let expected = Self.print("03a4cc702aa6e4f169ff34dd055714141eae3d2d7c50f6f053150cc72ef12638", 13)
        let actual = JSONValue.array([.array([.int(3), .int(4)]), .array([.int(1), .int(2)])])
        #expect(Comparator.matches(expected: expected, actual: actual, mode: .unorderedNested))
    }

    @Test func stringsEscapeLikePython() {
        let expected = Self.print("e15efcf1ac90af69bb6219354da5f393a66f48c349d8d4c59048c2f45e1a64b9", 31)
        let actual = JSONValue.array([.array([.string("c")]), .array([.string("b"), .string("a\"\\\n\u{e9}\u{01}")])])
        #expect(Comparator.matches(expected: expected, actual: actual, mode: .unorderedList))
    }

    @Test func wholeDoublesHashAsIntegers() {
        let expected = Self.print("1ccca23ee68bb951c9f7bf04caac1616b1784f2d89c6764091b31c8d574f45d8", 15)
        #expect(Comparator.matches(expected: expected, actual: .array([.int(1), .double(2), .bool(true), .null]), mode: .exact))
        #expect(!Comparator.matches(expected: expected, actual: .array([.double(1.5), .int(2), .bool(true), .null]), mode: .exact))
    }

    @Test func decimalsHashToTwelveSignificantDigits() {
        // A median stream's answers: 0.1 + 0.2 and 0.3 must hash alike, as they compare alike.
        let expected = Self.print("87c93a76b75c1f02367483b76c7503950b164dd9ff6155ba5d2285e43f81920a", 22)
        let actual = JSONValue.array([.null, .double(3.5), .double(0.1 + 0.2), .int(2), .double(1e-05)])
        #expect(Comparator.matches(expected: expected, actual: actual, mode: .exact))
        #expect(!Comparator.matches(expected: expected, actual: .array([.null, .double(3.25), .double(0.3), .int(2), .double(1e-05)]), mode: .exact))
    }

    @Test func anOrdinaryObjectIsNotAFingerprint() {
        #expect(Fingerprint(.object(["sha256": .string("x")])) == nil)
        #expect(Fingerprint(.array([])) == nil)
    }
}
