import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// A custom test through the real runner: the person's Python and the reference's on the same input, judged by the question's
/// own comparison.
@Suite("Custom tests, end to end")
struct CustomTestRunTests {
    static func dossier() -> ProblemDossier {
        var dossier = makeDossier("items", function("items", [("nums", "list<int>")], returns: "list<int>"), compare: .unorderedList)
        dossier.solutionLadder = [SolutionStep(id: "sort", name: "Sort", idea: "", timeComplexity: "O(n log n)", spaceComplexity: "O(n)",
                                               optimal: true, keyInsight: "", referencePython: "def items(nums):\n    return sorted(nums)\n")]
        return dossier
    }

    @Test func aCustomTestIsJudgedAgainstTheReferenceWithTheQuestionsComparison() async throws {
        try await requireInstalled(.python)
        let results = await CustomTestRun.run(
            code: "def items(nums):\n    return nums[::-1]\n", language: .python, dossier: Self.dossier(),
            tests: [("custom-1", [[3, 1, 2]]), ("custom-2", [[]])], runner: sharedRunner, answers: ReferenceAnswers())
        #expect(results.map(\.result.expected) == [[1, 2, 3], []], "the reference's answers")
        #expect(results.map(\.result.passed) == [true, true], "order aside, as the question compares: \(results)")
    }

    @Test func aReferenceThatFailsGivesNoExpectedAnswer() async throws {
        try await requireInstalled(.python)
        var dossier = Self.dossier()
        dossier.solutionLadder[0].referencePython = "def items(nums):\n    return [nums[0]]\n"
        let results = await CustomTestRun.run(
            code: "def items(nums):\n    return nums\n", language: .python, dossier: dossier, tests: [("custom-1", [[]])],
            runner: sharedRunner, answers: ReferenceAnswers())
        #expect(results.first?.noExpected?.hasPrefix("the reference solution failed on this input") == true, "\(results)")
        #expect(results.first?.result.actual == [])
    }
}
