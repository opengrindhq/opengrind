import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Dossier verifier")
struct DossierVerifierTests {
    typealias Program = FakeCodeRunner.Program

    private func verify(
        _ draft: DossierDraft, extra: [(String, Program)] = [], languages: [CodeLanguage] = [.python],
        policy: DossierVerifier.Policy = .init(), reportsSkippedTests: Bool = false
    ) async -> (VerificationResult, FakeCodeRunner) {
        let runner = FakeCodeRunner(languages: languages, reportsSkippedTests: reportsSkippedTests, extra + Fixtures.closestPairPrograms())
        let result = await DossierVerifier(runner: runner, policy: policy).verify(draft)
        return (result, runner)
    }

    private func draft(_ change: (inout DossierDraft) -> Void) -> DossierDraft {
        var draft = Fixtures.closestPairDraft
        change(&draft)
        return draft
    }

    /// The optimal reference with a deliberate mistake on inputs matching `when`.
    private func buggy(_ name: String, when: @escaping @Sendable ([Int64], Int64) -> Bool, answer: Int64 = 99) -> (String, Program) {
        ("def closest_pair_sum(nums, target):  # \(name)", .function { args in
            let (nums, target) = Fixtures.arguments(args)
            return .int(when(nums, target) ? answer : Fixtures.closestPairSum(nums, target))
        })
    }

    // MARK: - Truth

    @Test("a correct dossier verifies cleanly")
    func cleanDossier() async {
        let (result, runner) = await verify(Fixtures.closestPairDraft)
        let report = result.report
        #expect(report.issues.isEmpty, "\(report.issues)")
        #expect(report.passed)
        #expect(report.count(.verified) == 17)
        #expect(result.dossier == Fixtures.closestPair)
        #expect(report.wrongApproaches.map(\.kind) == [.confirmed, .confirmed])
        #expect(report.references.map(\.solutionID) == ["sort_two_pointers", "brute_force"])
        #expect(report.references.allSatisfy { $0.agreed == 17 && $0.status == .passed })
        // One batch for the optimal reference, one for the brute force, one per check.
        #expect(runner.calls.count == 4)
        #expect(report.summary == "17 tests kept (17 verified, 0 corrected, 0 generated); 2/2 wrong approaches confirmed; 0 errors, 0 warnings")
    }

    @Test("a wrong expected value is corrected from the optimal reference")
    func fixesExpected() async throws {
        let wrong = draft { $0.dossier = $0.dossier.replacingTest("mixed-1") { $0.expected = 99 } }
        let (result, _) = await verify(wrong)
        let outcome = try #require(result.report.outcome("mixed-1"))
        #expect(outcome.kind == .fixed)
        #expect(outcome.previousExpected == 99)
        #expect(result.dossier.test("mixed-1")?.expected == Fixtures.closestPair.test("mixed-1")?.expected)
        #expect(result.report.passed, "\(result.report.errors)")
        #expect(result.report.references[0].failing == ["mixed-1"])
    }

    @Test("a test the optimal references disagree on is dropped")
    func optimalReferencesDisagree() async throws {
        let second = buggy("second optimal", when: { nums, _ in nums == [9, -2, 14, 3, 6, -7] })
        let input = draft {
            $0.dossier.solutionLadder.append(SolutionStep(
                id: "hash_scan", name: "Second optimal", idea: "", timeComplexity: "O(n log n)", spaceComplexity: "O(n)",
                optimal: true, keyInsight: "", referencePython: second.0
            ))
        }
        let (result, _) = await verify(input, extra: [second])
        #expect(result.report.outcome("unsorted")?.kind == .dropped)
        #expect(result.dossier.test("unsorted") == nil)
        #expect(result.report.errors.contains { $0.code == .referencesDisagree && $0.subject == "hash_scan" })
        #expect(result.report.count(.verified) == 16)
    }

    @Test("all optimal references must agree before a test is corrected")
    func agreeingReferencesFix() async {
        let second = ("def closest_pair_sum(nums, target):  # twin", Program.function { args in
            let (nums, target) = Fixtures.arguments(args)
            return .int(Fixtures.closestPairSum(nums, target))
        })
        let input = draft {
            $0.dossier = $0.dossier.replacingTest("zeros") { $0.expected = 5 }
            $0.dossier.solutionLadder.append(SolutionStep(
                id: "twin", name: "Twin", idea: "", timeComplexity: "", spaceComplexity: "", optimal: true, keyInsight: "", referencePython: second.0
            ))
        }
        let (result, _) = await verify(input, extra: [second])
        #expect(result.report.outcome("zeros")?.kind == .fixed)
        #expect(result.dossier.test("zeros")?.expected == 1)
        #expect(result.report.passed)
    }

    @Test("a brute force that agrees with the original answer against the optimal reference disputes the fix")
    func disputedFix() async {
        let bug = buggy("off on duplicates", when: { nums, _ in nums == [2, 2, 3, 3] })
        let input = draft { $0.dossier.solutionLadder[1].referencePython = bug.0 }
        let (result, _) = await verify(input, extra: [bug])
        #expect(result.report.outcome("duplicates")?.kind == .dropped)
        #expect(result.report.errors.contains { $0.code == .disputedTest && $0.subject == "duplicates" })
        #expect(!result.report.has(.bruteForceDisagrees))
    }

    @Test("a brute force that disagrees on a verified test is an error but the test stays")
    func buggyBruteForce() async {
        let bug = buggy("brute off on zeros", when: { nums, _ in nums == [0, 0, 0] }, answer: 7)
        let input = draft { $0.dossier.solutionLadder[0].referencePython = bug.0 }
        let (result, _) = await verify(input, extra: [bug])
        #expect(result.report.outcome("zeros")?.kind == .verified)
        #expect(result.report.errors.contains { $0.code == .bruteForceDisagrees && $0.message.contains("zeros") })
        #expect(result.report.references.first { $0.solutionID == "brute_force" }?.failing == ["zeros"])
    }

    @Test("a test the optimal reference crashes on is dropped")
    func referenceCrash() async {
        let crashing = ("def closest_pair_sum(nums, target):  # crashes", Program.function { args in
            let (nums, target) = Fixtures.arguments(args)
            if nums.contains(1_000_000_000) { throw FakeCodeRunner.Failure.crash("OverflowError") }
            return .int(Fixtures.closestPairSum(nums, target))
        })
        let input = draft { $0.dossier.solutionLadder[1].referencePython = crashing.0 }
        let (result, _) = await verify(input, extra: [crashing])
        #expect(result.report.outcome("extremes")?.kind == .dropped)
        #expect(result.report.errors.contains { $0.code == .referenceCrashed && $0.message.contains("OverflowError") })
        #expect(result.report.count(.verified) == 16)
    }

    @Test("if the first optimal reference doesn't run, the next one becomes the baseline")
    func brokenReferenceFallsBack() async {
        let broken = ("def closest_pair_sum(nums, target) # missing colon", Program.compileError("SyntaxError: expected ':'"))
        let input = draft {
            $0.dossier.solutionLadder.insert(SolutionStep(
                id: "broken", name: "Broken", idea: "", timeComplexity: "", spaceComplexity: "", optimal: true, keyInsight: "", referencePython: broken.0
            ), at: 1)
        }
        let (result, _) = await verify(input, extra: [broken])
        #expect(result.report.errors.map(\.code) == [.referenceBroken])
        #expect(result.report.references.first?.status == .compileError)
        #expect(result.report.count(.verified) == 17)
    }

    @Test("without Python nothing is dropped and nothing is verified")
    func noPython() async {
        let (result, runner) = await verify(Fixtures.closestPairDraft, languages: [])
        #expect(runner.calls.isEmpty)
        #expect(result.report.count(.unverified) == 17)
        #expect(result.report.has(.pythonUnavailable, .error))
        #expect(result.dossier.tests == Fixtures.closestPair.tests)
    }

    @Test("without an optimal reference the tests stay unverified")
    func noOptimalReference() async {
        let input = draft { $0.dossier.solutionLadder[1].referencePython = nil }
        let (result, _) = await verify(input)
        #expect(result.report.count(.unverified) == 17)
        #expect(result.report.has(.noOptimalReference, .error))
    }

    // MARK: - Large tests

    private static let bigGenerator = "def generate():\n    return [list(range(20000)), 7]"
    private static let bigArgs: [JSONValue] = [.array((0..<20_000).map { .int(Int64($0)) }), 7]

    private func generatorProgram(_ code: String, _ args: [JSONValue]) -> (String, Program) {
        (code, .function { _ in .string(JSONValue.array(args).compactText) })
    }

    @Test("large tests come from their generator and take the expected value from the reference")
    func generatesLargeTests() async throws {
        let input = draft { $0.largeTests = [LargeTestSpec(id: "big-range", note: "20,000 ascending", generatorPython: Self.bigGenerator)] }
        let (result, runner) = await verify(input, extra: [generatorProgram(Self.bigGenerator, Self.bigArgs)])
        let big = try #require(result.dossier.test("big-range"))
        #expect(big.args == Self.bigArgs)
        #expect(big.expected == 0)  // 0 + 7
        #expect(big.category == .large)
        #expect(!big.visible)
        #expect(big.note == "20,000 ascending")
        #expect(result.report.outcome("big-range")?.kind == .generated)
        #expect(result.report.passed)
        #expect(result.report.references[0].failing.isEmpty, "a generated test has nothing to disagree with")

        // The generator ran wrapped so its output comes back as a JSON string.
        let generatorCall = try #require(runner.calls.first { $0.code.contains(Self.bigGenerator) })
        #expect(generatorCall.code.contains("def \(DossierVerifier.generatorEntryPoint)():"))
        // The large test ran on its own; the brute force never saw it.
        #expect(runner.calls(running: Fixtures.optimalPython).map { $0.tests.count } == [17, 1])
        #expect(runner.calls(running: Fixtures.brutePython).allSatisfy { !$0.tests.contains { $0.id == "big-range" } })
    }

    @Test("a large test that times out is dropped without hiding the others")
    func largeTestTimeout() async {
        let slow = ("def closest_pair_sum(nums, target):  # quadratic", Program.function { args in
            let (nums, target) = Fixtures.arguments(args)
            if nums.count > 1_000 { throw FakeCodeRunner.Failure.timeout }
            return .int(Fixtures.closestPairSum(nums, target))
        })
        let input = draft {
            $0.dossier.solutionLadder[1].referencePython = slow.0
            $0.largeTests = [LargeTestSpec(id: "big-range", note: "", generatorPython: Self.bigGenerator)]
        }
        let (result, _) = await verify(input, extra: [slow, generatorProgram(Self.bigGenerator, Self.bigArgs)])
        #expect(result.report.outcome("big-range")?.kind == .dropped)
        #expect(result.report.has(.referenceTimeout, .warning))
        #expect(result.report.count(.verified) == 17)
        #expect(result.report.passed)
    }

    @Test("generators that fail, misfit the signature or produce too much are dropped")
    func badGenerators() async {
        let crashing = "def generate():\n    raise ValueError('nope')"
        let misfit = "def generate():\n    return [[1, 2, 3]]"
        let input = draft {
            $0.largeTests = [
                LargeTestSpec(id: "crash", note: "", generatorPython: crashing),
                LargeTestSpec(id: "misfit", note: "", generatorPython: misfit),
                LargeTestSpec(id: "huge", note: "", generatorPython: Self.bigGenerator),
                LargeTestSpec(id: "example-1", note: "", generatorPython: "def generate():\n    return [[5, 6], 11]"),
            ]
        }
        let extra: [(String, Program)] = [
            (crashing, .function { _ in throw FakeCodeRunner.Failure.crash("ValueError: nope") }),
            generatorProgram(misfit, [[1, 2, 3]]),
            generatorProgram(Self.bigGenerator, Self.bigArgs),
            generatorProgram("def generate():\n    return [[5, 6], 11]", [[5, 6], 11]),
        ]
        let (result, _) = await verify(input, extra: extra, policy: .init(maxTestBytes: 10_000))
        let report = result.report
        #expect(report.outcome("crash")?.kind == .dropped)
        #expect(report.outcome("misfit")?.kind == .dropped)
        #expect(report.outcome("huge")?.kind == .dropped)
        #expect(report.issues.filter { $0.code == .generatorFailed }.compactMap(\.subject) == ["crash", "misfit"])
        #expect(report.has(.testTooLarge, .warning))
        // A generator whose id collides with a hand-written test gets a fresh id.
        #expect(report.outcome("example-1-2")?.kind == .generated)
        #expect(result.dossier.tests.count == 18)
    }

    // MARK: - Timing

    /// A program that takes `slow` ms on the test whose numbers are `on`, and 2 ms otherwise.
    private func timed(_ name: String, slow: Double, on nums: [Int64]) -> (String, Program) {
        ("def closest_pair_sum(nums, target):  # \(name)", .timed { args in
            let (n, t) = Fixtures.arguments(args)
            return (.int(Fixtures.closestPairSum(n, t)), n == nums ? slow : 2)
        })
    }

    private func timingOut(_ name: String, when: @escaping @Sendable ([Int64]) -> Bool) -> (String, Program) {
        ("def closest_pair_sum(nums, target):  # \(name)", .function { args in
            let (nums, target) = Fixtures.arguments(args)
            if when(nums) { throw FakeCodeRunner.Failure.timeout }
            return .int(Fixtures.closestPairSum(nums, target))
        })
    }

    @Test("a timeout names the reference that was slow and says it is the optimal one, rather than blaming the test")
    func timeoutNamesTheReference() async throws {
        let slow = timingOut("quadratic") { $0.count > 1_000 }
        let input = draft {
            $0.dossier.solutionLadder[1].referencePython = slow.0
            $0.largeTests = [LargeTestSpec(id: "big-range", note: "", generatorPython: Self.bigGenerator)]
        }
        let (result, _) = await verify(input, extra: [slow, generatorProgram(Self.bigGenerator, Self.bigArgs)], reportsSkippedTests: true)
        let warning = try #require(result.report.issues.first { $0.code == .referenceTimeout })
        #expect(warning.severity == .warning)
        #expect(warning.subject == "sort_two_pointers")
        #expect(warning.message.hasPrefix(
            "the optimal reference sort_two_pointers, which sets the expected values, ran out of time on big-range (took longer than 2 s)"))
        #expect(!warning.message.contains("too big"))
        #expect(result.report.outcome("big-range")?.kind == .dropped)
    }

    @Test("tests the runner skipped after a timeout are dropped, not reported as crashes")
    func skippedAfterTimeout() async throws {
        let slow = timingOut("stalls on duplicates") { $0 == [2, 2, 3, 3] }
        let input = draft { $0.dossier.solutionLadder[1].referencePython = slow.0 }
        let (result, _) = await verify(input, extra: [slow], reportsSkippedTests: true)
        #expect(result.report.errors.isEmpty, "\(result.report.errors)")
        #expect(result.report.outcome("duplicates")?.kind == .dropped)
        #expect(result.report.outcome("below-all")?.detail == "not run after optimal reference sort_two_pointers timed out")
        let warning = try #require(result.report.issues.first { $0.code == .referenceTimeout })
        #expect(warning.message.hasSuffix("below-all weren't run after the timeout and were dropped too."))
        #expect(result.report.count(.verified) == 15)
    }

    @Test("an optimal reference that takes more than half the per-test limit is flagged as flaky under load")
    func slowReferenceWarning() async throws {
        let slow = timed("slow", slow: 1_500, on: [9, -2, 14, 3, 6, -7])
        let input = draft { $0.dossier.solutionLadder[1].referencePython = slow.0 }
        let (result, _) = await verify(input, extra: [slow])
        let warning = try #require(result.report.issues.first { $0.code == .referenceSlow })
        #expect(warning.subject == "sort_two_pointers")
        #expect(warning.message.contains("took 1.50 s on unsorted, more than half the 2 s per-test limit"))
        let baseline = try #require(result.report.references.first)
        #expect(baseline.baseline && baseline.slowestTestID == "unsorted" && baseline.slowestMs == 1_500)
        // It depends on the machine's load, so it doesn't fail --strict.
        #expect(result.report.strictFailures.isEmpty, "\(result.report.strictFailures)")

        let fine = timed("fine", slow: 900, on: [9, -2, 14, 3, 6, -7])
        let quick = draft { $0.dossier.solutionLadder[1].referencePython = fine.0 }
        let (ok, _) = await verify(quick, extra: [fine])
        #expect(!ok.report.has(.referenceSlow))
        let (strictLimit, _) = await verify(quick, extra: [fine], policy: .init(perTestTimeLimit: .seconds(1)))
        #expect(strictLimit.report.has(.referenceSlow, .warning))
    }

    @Test("a second optimal reference that runs out of time is an error, and the baseline's tests stay")
    func secondOptimalTimesOut() async throws {
        let twin = timingOut("twin") { $0.count > 1_000 }
        let input = draft {
            $0.dossier.solutionLadder.append(SolutionStep(
                id: "twin", name: "Twin", idea: "", timeComplexity: "", spaceComplexity: "", optimal: true, keyInsight: "", referencePython: twin.0
            ))
            $0.largeTests = [LargeTestSpec(id: "big-range", note: "", generatorPython: Self.bigGenerator)]
        }
        let (result, _) = await verify(input, extra: [twin, generatorProgram(Self.bigGenerator, Self.bigArgs)], reportsSkippedTests: true)
        let error = try #require(result.report.errors.first)
        #expect(error.code == .referenceTimeout && error.subject == "twin")
        #expect(error.message.hasPrefix("the optimal reference twin ran out of time on big-range (took longer than 2 s), which sort_two_pointers finished"))
        #expect(result.report.outcome("big-range")?.kind == .generated)
    }

    @Test("a brute force that runs out of time says how much it cross-checked")
    func bruteForceTimeout() async throws {
        let slow = timingOut("exponential brute") { $0 == [-10, -4, 0, 3, 9, 12] }
        let input = draft { $0.dossier.solutionLadder[0].referencePython = slow.0 }
        let (result, _) = await verify(input, extra: [slow], reportsSkippedTests: true)
        let warning = try #require(result.report.issues.first { $0.code == .referenceTimeout })
        #expect(warning.message == "the reference brute_force (not optimal) ran out of time on mixed-2 (took longer than 2 s); "
            + "the 5 small tests after it weren't run, so it cross-checked 11 of 17. Put tests it finds expensive last, or keep them smaller.")
        #expect(result.report.passed)
        #expect(result.report.strictFailures.isEmpty)
    }

    // MARK: - Wrong approaches

    @Test("a counterexample that doesn't break its approach removes the approach")
    func refutedCounterexample() async {
        let input = draft { $0.wrongApproachChecks[1].counterexampleTestId = "two-equal" }
        let (result, _) = await verify(input)
        #expect(result.report.wrongApproaches.map(\.kind) == [.confirmed, .refuted])
        #expect(result.dossier.wrongApproaches.map(\.id) == ["adjacent_after_sort"])
        #expect(result.report.has(.counterexampleRefuted, .warning))
        #expect(result.report.passed)

        let (kept, _) = await verify(input, policy: .init(dropRefutedWrongApproaches: false))
        #expect(kept.dossier.wrongApproaches.count == 2)
    }

    @Test("missing and broken checks are reported, not fatal")
    func missingChecks() async {
        let input = draft {
            $0.wrongApproachChecks = [
                WrongApproachCheck(wrongApproachId: "adjacent_after_sort", counterexampleTestId: "no-such-test", naivePython: Fixtures.adjacentPython),
                WrongApproachCheck(wrongApproachId: "ghost", counterexampleTestId: "adjacent-trap", naivePython: Fixtures.adjacentPython),
            ]
        }
        let (result, _) = await verify(input)
        #expect(result.report.wrongApproaches.map(\.kind) == [.inconclusive, .unchecked])
        #expect(result.report.has(.invalidCheck, .warning))
        #expect(result.report.has(.wrongApproachUnchecked, .warning))
        #expect(result.dossier.wrongApproaches.count == 2)
    }

    @Test("a naive implementation that doesn't run is inconclusive")
    func brokenNaive() async {
        let input = draft { $0.wrongApproachChecks[0].naivePython = "def closest_pair_sum(:" }
        let (result, _) = await verify(input)
        #expect(result.report.wrongApproaches.first?.kind == .inconclusive)
        #expect(result.dossier.wrongApproaches.count == 2)
        #expect(result.report.strictFailures == ["1 wrong approach inconclusive: adjacent_after_sort"])
    }

    // MARK: - Evidence and the bar for shipping

    @Test("a refuted wrong approach passes verification but not the bar for shipping")
    func refutedFailsStrict() async {
        let input = draft { $0.wrongApproachChecks[1].counterexampleTestId = "two-equal" }
        let (result, _) = await verify(input)
        #expect(result.report.passed)
        #expect(result.report.strictFailures == ["1 wrong approach refuted: nearest_to_half"])
        #expect(result.report.evidenceLines.suffix(3) == [
            "wrong approaches: 1 of 2 confirmed",
            "  adjacent_after_sort: confirmed, returns 1 instead of 0 on adjacent-trap",
            "  nearest_to_half: refuted, returns 0, the right answer, on two-equal",
        ])
    }

    @Test("a finished dossier's wrong approaches are unchecked by design: one line, no warnings, strict passes")
    func finishedDossier() async {
        let runner = FakeCodeRunner(Fixtures.closestPairPrograms())
        let report = await DossierVerifier(runner: runner).verify(Fixtures.closestPair).report
        #expect(report.input == .dossier)
        #expect(report.issues.isEmpty, "\(report.issues)")
        #expect(report.wrongApproaches.map(\.kind) == [.unchecked, .unchecked])
        #expect(report.strictFailures.isEmpty)
        #expect(report.evidenceLines.last == "wrong approaches: 2 unchecked, as expected for a finished dossier: "
            + "the naive implementations that prove them live in its draft, so verify the draft")
        #expect(report.summary == "17 tests kept (17 verified, 0 corrected, 0 generated); 2 wrong approaches not rechecked (no draft); 0 errors, 0 warnings")
    }

    @Test("a draft without naive implementations gets one warning, and fails the bar for shipping")
    func draftWithoutChecks() async {
        let (result, _) = await verify(draft { $0.wrongApproachChecks = [] })
        let report = result.report
        #expect(report.input == .draft)
        #expect(report.warnings.map(\.message) == ["the draft has no wrongApproachChecks, so none of its 2 counterexamples is proven"])
        #expect(report.strictFailures == ["2 wrong approaches unchecked: adjacent_after_sort, nearest_to_half"])
        #expect(report.evidenceLines.last == "  nearest_to_half: unchecked, no naive implementation")
    }

    @Test("other warnings, corrected tests and errors fail the bar for shipping")
    func strictCountsTheRest() async {
        let crashingBrute = ("def closest_pair_sum(nums, target):  # brute crashes", Program.function { args in
            let (nums, target) = Fixtures.arguments(args)
            if nums.isEmpty || nums.count == 2 { throw FakeCodeRunner.Failure.crash("IndexError") }
            return .int(Fixtures.closestPairSum(nums, target))
        })
        let input = draft {
            $0.dossier.solutionLadder[0].referencePython = crashingBrute.0
            $0.dossier = $0.dossier.replacingTest("mixed-1") { $0.expected = 99 }
        }
        let (result, _) = await verify(input, extra: [crashingBrute])
        #expect(result.report.passed)
        #expect(result.report.strictFailures == ["1 test corrected: mixed-1", "1 warning (referenceCrashed)"])
    }

    @Test("the evidence lists every reference with what it agreed on and its slowest test")
    func referenceEvidence() async {
        let slow = timed("timed optimal", slow: 12, on: [9, -2, 14, 3, 6, -7])
        let (result, _) = await verify(draft { $0.dossier.solutionLadder[1].referencePython = slow.0 }, extra: [slow])
        #expect(result.report.evidenceLines.prefix(3) == [
            "references:",
            "  sort_two_pointers (optimal, sets the expected values): passed, agreed on 17/17, slowest 12 ms on unsorted",
            "  brute_force (not optimal): passed, agreed on 17/17, slowest 0 ms on adjacent-trap",
        ])
    }

    @Test("the report round-trips through JSON, as --report writes it")
    func reportJSON() async throws {
        let (result, _) = await verify(draft { $0.wrongApproachChecks[1].counterexampleTestId = "two-equal" })
        let data = try JSONEncoder().encode(result.report)
        #expect(try JSONDecoder().decode(VerificationReport.self, from: data) == result.report)
    }

    // MARK: - Tidying

    @Test("malformed tests are dropped before anything runs and duplicate ids are renamed")
    func tidiesTests() async {
        let input = draft {
            $0.dossier.tests.append(TestCase(id: "bad-arity", args: [[1, 2]], expected: 0))
            $0.dossier.tests.append(TestCase(id: "example-1", args: [[1, 1], 2], expected: 0))
        }
        let (result, runner) = await verify(input)
        #expect(result.report.outcome("bad-arity")?.kind == .dropped)
        #expect(runner.calls.allSatisfy { !$0.tests.contains { $0.id == "bad-arity" } })
        #expect(result.report.outcome("example-1-2")?.kind == .verified)
        #expect(result.report.has(.renamedTest, .info))
        #expect(result.report.has(.malformedTest, .warning))
        #expect(result.report.has(.droppedTests, .warning))
    }

    @Test("a time plan written for another length is rescaled to 45 minutes")
    func rescalesTimePlan() async {
        let input = draft { $0.dossier.timePlan = TimePlan.standard45.scaled(to: 60) }
        let (result, _) = await verify(input)
        #expect(abs(result.dossier.timePlan.total - 45) < 1e-9)
        #expect(result.report.has(.timePlan, .info))
        #expect(!result.report.has(.timePlan, .warning))
    }

    // MARK: - Design problems and progress

    @Test("design problems verify through the op-list format")
    func designProblem() async {
        let tally = Program.function { args in
            guard let ops = args[0].arrayValue, let opArgs = args[1].arrayValue else { return nil }
            var counts: [JSONValue: Int64] = [:]
            return .array(zip(ops, opArgs).map { op, arguments -> JSONValue in
                switch op.stringValue {
                case "add": counts[arguments.arrayValue![0], default: 0] += 1; return nil
                case "count": return .int(counts[arguments.arrayValue![0]] ?? 0)
                default: return nil
                }
            })
        }
        var dossier = Fixtures.tally
        dossier.tests[1].expected = [nil, 3]
        let runner = FakeCodeRunner([(Fixtures.tallyPython, tally)])
        let result = await DossierVerifier(runner: runner).verify(dossier)
        #expect(result.report.outcome("example-1")?.kind == .verified)
        #expect(result.report.outcome("example-2")?.kind == .fixed)
        #expect(result.dossier.tests[1].expected == [nil, 0])
        #expect(result.report.passed)
    }

    @Test("progress names each stage in order")
    func progressStages() async {
        let stages = Recorder<VerificationStage>()
        let input = draft { $0.largeTests = [LargeTestSpec(id: "big", note: "", generatorPython: Self.bigGenerator)] }
        let runner = FakeCodeRunner([generatorProgram(Self.bigGenerator, Self.bigArgs)] + Fixtures.closestPairPrograms())
        _ = await DossierVerifier(runner: runner).verify(input) { stages.append($0) }
        #expect(stages.values == [
            .checkingStructure,
            .generatingLargeTests(count: 1),
            .runningReference(id: "sort_two_pointers", optimal: true),
            .runningReference(id: "brute_force", optimal: false),
            .checkingWrongApproach(id: "adjacent_after_sort"),
            .checkingWrongApproach(id: "nearest_to_half"),
            .finished,
        ])
    }
}
