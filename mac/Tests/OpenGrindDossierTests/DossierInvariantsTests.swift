import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Dossier invariants")
struct DossierInvariantsTests {
    private func codes(_ dossier: ProblemDossier, _ severity: VerificationReport.Severity = .error) -> [VerificationReport.Code] {
        DossierInvariants.check(dossier).filter { $0.severity == severity }.map(\.code)
    }

    @Test("the fixtures are clean")
    func fixturesAreClean() {
        #expect(DossierInvariants.check(Fixtures.closestPair).isEmpty, "\(DossierInvariants.check(Fixtures.closestPair))")
        // The tally fixture is deliberately thin: only warnings, never errors.
        #expect(codes(Fixtures.tally).isEmpty)
        #expect(Set(codes(Fixtures.tally, .warning)) == [.testCount, .wrongApproaches])
    }

    @Test("identifiers must suit every harness language")
    func identifiers() {
        var dossier = Fixtures.closestPair
        dossier.signature = .function(FunctionSignature(
            name: "closestPairSum",
            params: [Param(name: "from", type: .list(.int)), Param(name: "char", type: .int), Param(name: "x", type: .void)],
            returns: .int, inPlaceArgument: 5
        ))
        let errors = DossierInvariants.check(dossier).filter { $0.severity == .error }
        #expect(errors.contains { $0.code == .invalidIdentifier && $0.subject == "closestPairSum" })
        #expect(errors.contains { $0.code == .reservedWord && $0.subject == "from" })
        #expect(errors.contains { $0.code == .reservedWord && $0.subject == "char" })
        #expect(errors.contains { $0.code == .invalidSignature && $0.subject == "x" })
        #expect(errors.contains { $0.code == .invalidSignature && $0.message.contains("inPlaceArgument") })
    }

    @Test("ids must be unique and the dossier id a slug")
    func ids() {
        var dossier = Fixtures.closestPair
        dossier.id = "Closest Pair"
        dossier.tests[1].id = dossier.tests[0].id
        dossier.wrongApproaches[1].id = dossier.wrongApproaches[0].id
        let errors = DossierInvariants.check(dossier).filter { $0.severity == .error }
        #expect(errors.contains { $0.code == .invalidID })
        #expect(errors.filter { $0.code == .duplicateID }.compactMap(\.subject).sorted() == ["adjacent_after_sort", "example-1"])
    }

    @Test("hint levels must strictly increase")
    func hintLevels() {
        var dossier = Fixtures.closestPair
        dossier.hints[2].level = 2
        #expect(codes(dossier).contains(.hints))
        dossier.hints = []
        #expect(codes(dossier).contains(.hints))
        dossier.hints = [Hint(level: 2, text: "a", when: "b"), Hint(level: 3, text: "c", when: "d"), Hint(level: 5, text: "e", when: "f")]
        #expect(!codes(dossier).contains(.hints))
        #expect(codes(dossier, .warning).contains(.hints))
    }

    @Test("needs two visible tests and an optimal reference")
    func visibleTestsAndTruth() {
        var dossier = Fixtures.closestPair
        dossier.tests[1].visible = false
        dossier.solutionLadder[1].referencePython = nil
        let errors = codes(dossier)
        #expect(errors.contains(.visibleTests))
        #expect(errors.contains(.noOptimalReference))
        dossier.solutionLadder[1].optimal = false
        #expect(codes(dossier).contains(.solutionLadder))
    }

    @Test("candidate-facing text must not contain a neverReveal phrase")
    func leaks() {
        var dossier = Fixtures.closestPair
        dossier.statement += " Hint: use Two  Pointers."
        dossier.clarifications[0].answer = "You could sort the array first."
        let issues = DossierInvariants.check(dossier).filter { $0.code == .revealsInsight }
        #expect(issues.contains { $0.severity == .error && $0.subject == "two pointers" })
        #expect(issues.contains { $0.severity == .warning && $0.subject == "sort the array first" })
    }

    @Test("phrases match on word boundaries")
    func wordBoundaries() {
        #expect(DossierInvariants.contains("Use a heap.", phrase: "heap"))
        #expect(DossierInvariants.contains("A MIN\nHEAP works", phrase: "min heap"))
        #expect(!DossierInvariants.contains("That is cheap.", phrase: "heap"))
        #expect(!DossierInvariants.contains("heaps of fun", phrase: "heap"))
    }

    @Test("time plan sanity")
    func timePlan() {
        var dossier = Fixtures.closestPair
        dossier.timePlan.coding = -1
        #expect(codes(dossier).contains(.timePlan))
        dossier.timePlan = TimePlan.standard45.scaled(to: 60)
        #expect(!codes(dossier).contains(.timePlan))
        #expect(codes(dossier, .warning).contains(.timePlan))
        dossier.timePlan = TimePlan(intro: 10, clarify: 10, approach: 10, coding: 5, testing: 5, followUps: 3, wrapUp: 2)
        #expect(codes(dossier, .warning).contains(.timePlan))
    }

    @Test("function test shapes")
    func functionShapes() {
        let signature = Fixtures.closestPair.signature
        let good = TestCase(id: "t", args: [[1, 2], 3], expected: 0)
        #expect(DossierInvariants.malformation(of: good, signature: signature) == nil)
        #expect(DossierInvariants.malformation(of: TestCase(id: "t", args: [[1, 2]], expected: 0), signature: signature)?.contains("expects 2") == true)
        #expect(DossierInvariants.malformation(of: TestCase(id: "t", args: ["[1, 2]", 3], expected: 0), signature: signature)?.contains("nums") == true)
        #expect(DossierInvariants.malformation(of: TestCase(id: "t", args: [[1, 2.5], 3], expected: 0), signature: signature) != nil)
    }

    @Test("design test shapes")
    func designShapes() {
        let signature = Fixtures.tally.signature
        func problem(_ args: [JSONValue]) -> String? {
            DossierInvariants.malformation(of: TestCase(id: "t", args: args, expected: nil), signature: signature)
        }
        #expect(problem([["Tally", "add", "count"], [[], [1], [1]]]) == nil)
        #expect(problem([["Counter", "add"], [[], [1]]])?.contains("constructor") == true)
        #expect(problem([["Tally", "remove"], [[], [1]]])?.contains("unknown method") == true)
        #expect(problem([["Tally", "add"], [[], [1, 2]]])?.contains("takes 1") == true)
        #expect(problem([["Tally", "add"], [[]]])?.contains("same length") == true)
        #expect(problem([["Tally", "add"]]) != nil)
        // A call named after the class makes a new instance, as its constructor would.
        #expect(problem([["Tally", "add", "Tally", "count"], [[], [1], [], [1]]]) == nil)
        #expect(problem([["Tally", "add", "Tally"], [[], [1], [1]]])?.contains("takes 0") == true)
        // An output passed on to a later call, which can only be an earlier one.
        #expect(problem([["Tally", "add", "add"], [[], [1], [["from": 1]]]]) == nil)
        #expect(problem([["Tally", "add", "add"], [[], [1], [["from": 2]]]])?.contains("should be") == true)
        #expect(problem([["Tally", "add", "add"], [[], [1], [["from": -1]]]]) != nil)
        #expect(problem([["Tally", "add", "add"], [[], [1], [["from": 1, "also": 1]]]]) != nil)

        var dossier = Fixtures.tally
        dossier.tests[0].expected = [nil, 1, nil, 2]
        #expect(DossierInvariants.check(dossier).contains { $0.code == .malformedTest && $0.severity == .warning && $0.subject == "example-1" })
    }

    @Test("JSON forms of value types")
    func valueTypes() {
        #expect(DossierInvariants.matches(3, .int))
        #expect(DossierInvariants.matches(3.0, .int))
        #expect(!DossierInvariants.matches(3.5, .long))
        #expect(!DossierInvariants.matches(true, .int))
        #expect(DossierInvariants.matches(3, .double))
        #expect(DossierInvariants.matches("a", .char))
        #expect(!DossierInvariants.matches("ab", .char))
        #expect(DossierInvariants.matches(nil, .void))
        #expect(DossierInvariants.matches([[1], []], .list(.list(.int))))
        #expect(DossierInvariants.matches([1, nil, 2, nil, 3], .treeNode))
        #expect(DossierInvariants.matches(nil, .treeNode))
        #expect(!DossierInvariants.matches([1, nil], .listNode))
        #expect(!DossierInvariants.matches([[1]], .treeNode))
    }

    @Test("compare modes are checked against the answer type")
    func compareModes() {
        var dossier = Fixtures.closestPair
        dossier.compare = .float(tolerance: 0)
        #expect(codes(dossier).contains(.compareMode))
        dossier.compare = .custom(pythonChecker: "return True")
        #expect(codes(dossier).contains(.compareMode))
        dossier.compare = .unorderedList
        #expect(codes(dossier, .warning).contains(.compareMode))
    }
}
