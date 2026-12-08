import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("Compare modes, end to end")
struct CompareModeTests {
    /// Returns the input's elements in reverse order.
    static let reversedPython = "def items(nums):\n    return nums[::-1]\n"
    static let itemsSignature = function("items", [("nums", "list<int>")], returns: "list<int>")

    @Test func exactModeCaresAboutOrder() async throws {
        try await requireInstalled(.python)
        let result = await sharedRunner.run(code: Self.reversedPython, language: .python,
                                            dossier: makeDossier("items", Self.itemsSignature),
                                            tests: [test("t", [[1, 2, 3]], [1, 2, 3])])
        #expect(result.status == .failed, "\(result.debugText)")
    }

    @Test func unorderedListIgnoresTopLevelOrder() async throws {
        try await requireInstalled(.python)
        let dossier = makeDossier("items", Self.itemsSignature, compare: .unorderedList)
        let result = await sharedRunner.run(code: Self.reversedPython, language: .python, dossier: dossier,
                                            tests: [test("same", [[1, 2, 2, 3]], [2, 3, 1, 2]), test("different", [[1, 2]], [1, 1])])
        #expect(result.cases.map(\.passed) == [true, false], "\(result.debugText)")
        #expect(result.status == .failed)
    }

    @Test func unorderedNestedIgnoresBothLevels() async throws {
        try await requireInstalled(.python)
        let code = """
        def group_anagrams(words):
            groups = {}
            for w in words:
                groups.setdefault("".join(sorted(w)), []).append(w)
            return list(groups.values())
        """
        let dossier = makeDossier("anagrams", function("group_anagrams", [("words", "list<string>")], returns: "list<list<string>>"),
                                  compare: .unorderedNested)
        let words: JSONValue = ["eat", "tea", "tan", "ate", "nat", "bat"]
        let result = await sharedRunner.run(code: code, language: .python, dossier: dossier, tests: [
            test("anagrams", [words], [["bat"], ["nat", "tan"], ["ate", "eat", "tea"]]),
            test("wrong", [words], [["bat", "tan"], ["nat"], ["ate", "eat", "tea"]]),
        ])
        #expect(result.cases.map(\.passed) == [true, false], "\(result.debugText)")
    }

    @Test func floatModeUsesTheTolerance() async throws {
        try await requireInstalled(.python)
        let code = "def third(x):\n    return round(x / 3, 4)\n"
        let signature = function("third", [("x", "double")], returns: "double")
        let loose = await sharedRunner.run(code: code, language: .python,
                                           dossier: makeDossier("third", signature, compare: .float(tolerance: 1e-3)),
                                           tests: [test("t", [1], 0.3333333333)])
        #expect(loose.status == .passed, "\(loose.debugText)")
        let strict = await sharedRunner.run(code: code, language: .python,
                                            dossier: makeDossier("third", signature, compare: .float(tolerance: 1e-6)),
                                            tests: [test("t", [1], 0.3333333333)])
        #expect(strict.status == .failed, "\(strict.debugText)")
    }

    /// Any valid pair of indices is accepted; the checker sees plain JSON values.
    static let pairChecker = """
    def check(args, expected, actual):
        nums, target = args
        if not isinstance(actual, list) or len(actual) != 2 or actual[0] == actual[1]:
            return False
        return nums[actual[0]] + nums[actual[1]] == target
    """

    @Test(arguments: CodeLanguage.programming)
    func customCheckerDecides(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        try await requireInstalled(.python)
        // Returns [j, i] instead of [i, j]; exact comparison would fail every test.
        let code = TwoSumCode.correct(language)
            .replacingOccurrences(of: "[seen[target - x], i]", with: "[i, seen[target - x]]")
            .replacingOccurrences(of: "{it->second, i}", with: "{i, it->second}")
            .replacingOccurrences(of: "new int[] {j, i}", with: "new int[] {i, j}")
            .replacingOccurrences(of: "[seen.get(target - nums[i]), i]", with: "[i, seen.get(target - nums[i])]")
        let dossier = makeDossier("two-sum", twoSum.signature, compare: .custom(pythonChecker: Self.pairChecker))
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.first?.actual == [1, 0])
    }

    @Test func checkerThatRaisesFailsThatCaseWithTheReason() async throws {
        try await requireInstalled(.python)
        let checker = "def check(args, expected, actual):\n    if args[1] == 6:\n        raise KeyError('no')\n    return True\n"
        let dossier = makeDossier("two-sum", twoSum.signature, compare: .custom(pythonChecker: checker))
        let result = await sharedRunner.run(code: TwoSumCode.correct(.python), language: .python, dossier: dossier, tests: twoSumTests)
        #expect(result.cases.map(\.passed) == [true, false, false], "\(result.debugText)")
        #expect(result.cases[1].error == "the custom checker raised KeyError: 'no'")
        #expect(result.status == .failed)
    }

    @Test func brokenCheckerIsAnInternalError() async throws {
        try await requireInstalled(.python)
        let dossier = makeDossier("two-sum", twoSum.signature, compare: .custom(pythonChecker: "def check(args, expected, actual:\n"))
        let result = await sharedRunner.run(code: TwoSumCode.correct(.python), language: .python, dossier: dossier, tests: twoSumTests)
        #expect(result.cases.allSatisfy { !$0.passed })
        #expect(result.cases.first?.error?.contains("failed to load") == true, "\(result.debugText)")
    }
}

@Suite("Comparator")
struct ComparatorTests {
    @Test func integersAndDoublesCompareByValue() {
        #expect(Comparator.matches(expected: 2, actual: 2.0, mode: .exact))
        #expect(Comparator.matches(expected: 0.3, actual: 0.30000000000000004, mode: .exact))
        #expect(!Comparator.matches(expected: 0.3, actual: 0.31, mode: .exact))
        #expect(!Comparator.matches(expected: 2, actual: 3, mode: .exact))
        // The tolerance for doubles is relative, so it scales with the magnitude…
        #expect(Comparator.matches(expected: 1e12, actual: .double(1e12 * (1 + 1e-12)), mode: .exact))
        #expect(!Comparator.matches(expected: 1e12, actual: .double(1e12 * (1 + 1e-6)), mode: .exact))
        // …and two integers are never "close enough".
        #expect(!Comparator.matches(expected: 9_007_199_254_740_993, actual: 9_007_199_254_740_992, mode: .exact))
    }

    @Test func exactIsStrictAboutKindsAndShapes() {
        #expect(!Comparator.matches(expected: true, actual: 1, mode: .exact))
        #expect(!Comparator.matches(expected: "1", actual: 1, mode: .exact))
        #expect(!Comparator.matches(expected: [], actual: nil, mode: .exact))
        #expect(!Comparator.matches(expected: [1, 2], actual: [1, 2, 3], mode: .exact))
        #expect(Comparator.matches(expected: [[1, 2], [3]], actual: [[1, 2.0], [3]], mode: .exact))
        #expect(Comparator.matches(expected: ["a": 1], actual: ["a": 1.0], mode: .exact))
        #expect(!Comparator.matches(expected: ["a": 1], actual: ["b": 1], mode: .exact))
    }

    @Test func floatToleranceIsAbsolute() {
        #expect(Comparator.matches(expected: [1.0, 2.0], actual: [1.0004, 1.9996], mode: .float(tolerance: 1e-3)))
        #expect(!Comparator.matches(expected: [1.0, 2.0], actual: [1.002, 2.0], mode: .float(tolerance: 1e-3)))
        #expect(Comparator.matches(expected: 1000, actual: 1000.5, mode: .float(tolerance: 1)))
    }

    @Test func unorderedListIsAMultisetComparison() {
        #expect(Comparator.matches(expected: [1, 2, 2], actual: [2, 1, 2], mode: .unorderedList))
        #expect(!Comparator.matches(expected: [1, 2, 2], actual: [1, 1, 2], mode: .unorderedList))
        #expect(Comparator.matches(expected: [[1, 2], [3]], actual: [[3], [1, 2]], mode: .unorderedList))
        // Only the top level is unordered.
        #expect(!Comparator.matches(expected: [[1, 2], [3]], actual: [[3], [2, 1]], mode: .unorderedList))
        // Integral doubles sort with their integer twins.
        #expect(Comparator.matches(expected: [3, 1, 2], actual: [1.0, 2.0, 3.0], mode: .unorderedList))
        #expect(!Comparator.matches(expected: [1], actual: 1, mode: .unorderedList))
    }

    @Test func unorderedNestedIgnoresInnerOrderToo() {
        #expect(Comparator.matches(expected: [[1, 2], [3]], actual: [[3], [2, 1]], mode: .unorderedNested))
        #expect(!Comparator.matches(expected: [[1, 2], [3]], actual: [[3], [2, 2]], mode: .unorderedNested))
        #expect(Comparator.matches(expected: [["eat", "tea"], ["bat"]], actual: [["bat"], ["tea", "eat"]], mode: .unorderedNested))
    }

    @Test func largeUnorderedListsAreFast() {
        let n = 200_000
        let expected = JSONValue.array((0..<n).map { .int(Int64($0)) })
        let actual = JSONValue.array((0..<n).reversed().map { .int(Int64($0)) })
        let clock = ContinuousClock()
        let elapsed = clock.measure { #expect(Comparator.matches(expected: expected, actual: actual, mode: .unorderedList)) }
        withinBudget(elapsed < .seconds(2), "\(elapsed)")
    }
}
