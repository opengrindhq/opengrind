import Foundation
import OpenGrindCore

/// Proves a dossier by running its code. See docs/mac/modules/dossier.md § Verification for
/// the policy and why it is this one.
///
/// 1. Tidy: rescale the time plan to 45 minutes, rename duplicate test ids, drop tests
///    whose arguments don't fit the signature or are too big.
/// 2. Run each large-test generator to get its arguments.
/// 3. Run the optimal references. The first that runs defines the answer to every test;
///    every other optimal reference must agree, or the test is dropped. A stated expected
///    value that disagrees is replaced with the references' answer.
/// 4. Run the other references (brute force) on the small tests. A disagreement is a red
///    flag; if a brute force sides with the model's original expected value against the
///    optimal reference, that test is dropped as disputed.
/// 5. Run each wrong approach's naive implementation on its counterexample test. If it
///    gets the right answer, the counterexample is wrong and the approach is dropped.
/// 6. Check the invariants on the result.
///
/// All comparisons go through the runner, so they follow the dossier's compare mode,
/// including custom checkers, exactly as the candidate's code will be judged.
public struct DossierVerifier: Sendable {
    public struct Policy: Sendable, Hashable {
        /// A test whose arguments are bigger than this as compact JSON is dropped. The
        /// dossier sits in the prompt prefix of every interview call.
        public var maxTestBytes: Int
        /// Remove a wrong approach whose counterexample doesn't break its naive
        /// implementation. A counterexample the interviewer says aloud that turns out to
        /// work for the candidate is worse than no counterexample.
        public var dropRefutedWrongApproaches: Bool
        /// The runner's per-test time limit (`LocalCodeRunner`'s default is 2 s), for the
        /// slow-reference warning: an optimal reference that needs more than half of it on
        /// a test can time out when the machine is busy, and a candidate's optimal Python
        /// would be about as slow.
        public var perTestTimeLimit: Duration

        public init(maxTestBytes: Int = 256 * 1024, dropRefutedWrongApproaches: Bool = true, perTestTimeLimit: Duration = .seconds(2)) {
            self.maxTestBytes = maxTestBytes
            self.dropRefutedWrongApproaches = dropRefutedWrongApproaches
            self.perTestTimeLimit = perTestTimeLimit
        }

        var perTestTimeLimitMs: Double {
            Double(perTestTimeLimit.components.seconds) * 1000 + Double(perTestTimeLimit.components.attoseconds) / 1e15
        }
    }

    public let runner: any CodeRunner
    public var policy: Policy

    public init(runner: any CodeRunner, policy: Policy = Policy()) {
        self.runner = runner
        self.policy = policy
    }

    /// Re-verifies a finished dossier (bundled, hand-written or saved). Its wrong approaches
    /// are recorded as unchecked without a warning: the naive implementations that prove
    /// them live only in the draft the dossier was built from.
    public func verify(_ dossier: ProblemDossier, progress: @Sendable (VerificationStage) -> Void = { _ in }) async -> VerificationResult {
        await verify(DossierDraft(dossier: dossier), input: .dossier, progress: progress)
    }

    public func verify(_ draft: DossierDraft, progress: @Sendable (VerificationStage) -> Void = { _ in }) async -> VerificationResult {
        await verify(draft, input: .draft, progress: progress)
    }

    private func verify(
        _ draft: DossierDraft, input: VerificationReport.Input, progress: @Sendable (VerificationStage) -> Void
    ) async -> VerificationResult {
        progress(.checkingStructure)
        var ledger = Ledger(dossier: draft.dossier, input: input)
        ledger.normalizeTimePlan()
        ledger.renameDuplicateTests()
        ledger.dropUnrunnableTests(maxBytes: policy.maxTestBytes)
        ledger.dropBadFigures()

        if await runner.availableLanguages().contains(.python) {
            if !draft.largeTests.isEmpty {
                progress(.generatingLargeTests(count: draft.largeTests.count))
                for spec in draft.largeTests { await materialize(spec, into: &ledger) }
            }
            let truthEstablished = await establishTruth(&ledger, progress: progress)
            if truthEstablished {
                await checkBruteForce(&ledger, progress: progress)
            }
            await checkWrongApproaches(draft.wrongApproachChecks, in: &ledger, progress: progress)
        } else {
            ledger.issue(.error, .pythonUnavailable, "Python 3 isn't available to the runner, so nothing could be run")
            ledger.markUnverified(generatedReason: "no Python to run the generator")
        }

        let result = ledger.finish()
        progress(.finished)
        return result
    }

    // MARK: - Large tests

    /// Name of the function wrapped around a generator. It returns the arguments as a JSON
    /// string, because a string passes through every harness unchanged, whatever shapes
    /// the arguments have.
    static let generatorEntryPoint = "opengrind_generate_args"

    private func materialize(_ spec: LargeTestSpec, into ledger: inout Ledger) async {
        let id = ledger.uniqueTestID(spec.id.trimmed.isEmpty ? "large" : spec.id)
        var probe = ledger.dossier
        probe.signature = .function(FunctionSignature(name: Self.generatorEntryPoint, params: [], returns: .string))
        probe.compare = .exact
        probe.tests = []
        let code = spec.generatorPython + """


            def \(Self.generatorEntryPoint)():
                import json
                return json.dumps(generate(), separators=(",", ":"))
            """
        let test = TestCase(id: id, args: [], expected: .string(""), category: .large)
        let result = await runner.run(code: code, language: .python, dossier: probe, tests: [test])

        guard let output = result.cases.first?.actual?.stringValue, !output.isEmpty else {
            ledger.generatorFailed(id, result.cases.first?.error ?? result.message ?? "status \(result.status.rawValue)")
            return
        }
        guard let args = (try? JSONValue.parse(output))?.arrayValue else {
            ledger.generatorFailed(id, "generate() didn't return a list of arguments")
            return
        }
        let generated = TestCase(id: id, args: args, expected: .null, category: .large, visible: false, note: spec.note)
        if let problem = DossierInvariants.malformation(of: generated, signature: ledger.dossier.signature) {
            ledger.generatorFailed(id, "generate() returned arguments that don't fit the signature: \(problem)")
            return
        }
        let size = JSONValue.array(args).compactText.utf8.count
        guard size <= policy.maxTestBytes else {
            ledger.issue(.warning, .testTooLarge, subject: id, "generated arguments are \(size / 1024) KB, over the \(policy.maxTestBytes / 1024) KB limit")
            ledger.recordDropped(id: id, reason: "generated input too large")
            return
        }
        ledger.appendGenerated(generated)
    }

    // MARK: - Truth

    /// Runs the optimal references and settles every pending test. Returns false if no
    /// optimal reference could run, in which case the tests stay unverified.
    private func establishTruth(_ ledger: inout Ledger, progress: @Sendable (VerificationStage) -> Void) async -> Bool {
        let optimal = ledger.dossier.solutionLadder.filter { $0.optimal && $0.referencePython != nil }
        guard !optimal.isEmpty else {
            // The invariants report the missing reference; here the tests just stay unchecked.
            ledger.markUnverified(generatedReason: "no optimal reference to compute the expected value")
            return false
        }
        let pending = ledger.pendingTests

        // The first optimal reference that runs at all becomes the baseline.
        var baseline: (step: SolutionStep, run: ReferenceRun)?
        var others: [SolutionStep] = []
        for step in optimal {
            if baseline != nil { others.append(step); continue }
            progress(.runningReference(id: step.id, optimal: true))
            let run = await runReference(step, on: pending, dossier: ledger.dossier)
            if let broken = run.broken {
                ledger.referenceBroken(step, optimal: true, total: pending.count, broken)
            } else {
                baseline = (step, run)
            }
        }
        guard let baseline else {
            ledger.markUnverified(generatedReason: "no optimal reference ran")
            return false
        }
        let base = baseline.step.id

        // What the baseline says each test's answer is.
        var truth: [String: JSONValue] = [:]
        var crashed: [String: String] = [:]
        var timedOut: [String] = []
        var timeoutMessage = ""
        var notRun: [String] = []
        for test in pending {
            switch baseline.run.verdicts[test.id] ?? .failed("no result", .crash) {
            case .agree: truth[test.id] = test.expected
            case .disagree(let actual): truth[test.id] = actual
            case .failed(let message, .crash): crashed[test.id] = message
            case .failed(let message, .timeout):
                if timedOut.isEmpty { timeoutMessage = Self.timeoutReason(message) }
                timedOut.append(test.id)
            case .failed(_, .notRun): notRun.append(test.id)
            }
        }
        // A generated test has no written answer to disagree with: any answer counts.
        var recorded = baseline.run
        for (id, verdict) in baseline.run.verdicts where ledger.isGenerated(id) {
            if case .disagree = verdict { recorded.verdicts[id] = .agree }
        }
        ledger.recordReference(baseline.step, optimal: true, baseline: true, run: recorded, tests: pending)
        if !crashed.isEmpty {
            let ids = pending.map(\.id).filter { crashed[$0] != nil }
            ledger.issue(.error, .referenceCrashed, subject: base,
                         "crashed on \(ids.count) tests (\(ids.prefix(6).joined(separator: ", "))): \(crashed[ids[0]] ?? "")")
            for id in ids { ledger.drop(id, "optimal reference \(base) crashed: \(crashed[id] ?? "")") }
        }
        if !timedOut.isEmpty {
            // Name the reference, not the test: an optimal solution takes milliseconds on
            // anything the size guidance allows, so a timeout usually means the reference
            // is slower than it claims.
            var message = "the optimal reference \(base), which sets the expected values, ran out of time on "
                + "\(Wording.list(timedOut)) (\(timeoutMessage)), so they were dropped. An optimal solution takes "
                + "milliseconds on inputs within the size guidance: check the complexity of \(base) before making the tests smaller."
            if !notRun.isEmpty { message += " \(Wording.list(notRun)) weren't run after the timeout and were dropped too." }
            ledger.issue(.warning, .referenceTimeout, subject: base, message)
            for id in timedOut { ledger.drop(id, "optimal reference \(base) timed out") }
            for id in notRun { ledger.drop(id, "not run after optimal reference \(base) timed out") }
        } else if !notRun.isEmpty {
            // Stopped by a memory or output kill, which the crash above already reports.
            for id in notRun { ledger.drop(id, "not run after optimal reference \(base) failed") }
        }
        warnIfSlow(baseline.step, recorded, baseline: true, into: &ledger)

        // Every other optimal reference must give the same answers.
        for step in others {
            progress(.runningReference(id: step.id, optimal: true))
            let tests = ledger.pendingTests.compactMap { test -> TestCase? in
                guard let answer = truth[test.id] else { return nil }
                var test = test
                test.expected = answer
                return test
            }
            let run = await runReference(step, on: tests, dossier: ledger.dossier)
            if let broken = run.broken {
                ledger.referenceBroken(step, optimal: true, total: tests.count, broken)
                continue
            }
            ledger.recordReference(step, optimal: true, run: run, tests: tests)
            let ids = tests.map(\.id)
            let disputed = ids.filter { if case .disagree = run.verdicts[$0] { true } else { false } }
            if !disputed.isEmpty {
                ledger.issue(.error, .referencesDisagree, subject: step.id,
                             "disagrees with \(base) on \(disputed.joined(separator: ", ")); one of them is wrong")
                for id in disputed { ledger.drop(id, "optimal references \(base) and \(step.id) disagree") }
            }
            let crashes = ids.filter { if case .failed(_, .crash) = run.verdicts[$0] { true } else { false } }
            if !crashes.isEmpty {
                let message = run.verdicts[crashes[0]].flatMap(\.failureMessage) ?? ""
                ledger.issue(.error, .referenceCrashed, subject: step.id,
                             "the optimal reference \(step.id) crashed on \(Wording.list(crashes)), which \(base) answers: \(message)")
                for id in crashes { ledger.drop(id, "optimal reference \(step.id) crashed where \(base) didn't") }
            }
            // A timeout says nothing about the answer, which the baseline settled, so the
            // test stays. But a step marked optimal that can't finish what the baseline
            // finishes is a wrong claim the interviewer would repeat: an error.
            let slow = ids.filter { if case .failed(_, .timeout) = run.verdicts[$0] { true } else { false } }
            if !slow.isEmpty {
                let skipped = ids.filter { if case .failed(_, .notRun) = run.verdicts[$0] { true } else { false } }
                let baseTimes = slow.compactMap { baseline.run.times[$0] }
                let reason = run.verdicts[slow[0]].flatMap(\.failureMessage).map(Self.timeoutReason) ?? "timed out"
                var message = "the optimal reference \(step.id) ran out of time on \(Wording.list(slow)) (\(reason)), which "
                    + "\(base) finished" + (baseTimes.max().map { " in at most \(Wording.duration($0))" } ?? "")
                    + ": it is probably slower than optimal."
                if !skipped.isEmpty { message += " \(Wording.list(skipped)) weren't run after it, so it wasn't compared on them." }
                ledger.issue(.error, .referenceTimeout, subject: step.id, message)
            }
            warnIfSlow(step, run, baseline: false, into: &ledger)
        }

        for test in ledger.pendingTests {
            guard let answer = truth[test.id] else { continue }
            if ledger.isGenerated(test.id) {
                ledger.settle(test.id, expected: answer, as: .generated)
            } else if case .agree = baseline.run.verdicts[test.id] {
                ledger.settle(test.id, expected: answer, as: .verified)
            } else {
                ledger.settle(test.id, expected: answer, as: .fixed, detail: "\(base) returns \(answer.compactText)")
            }
        }
        return true
    }

    /// Warns when an optimal reference spends more than half the per-test limit on a
    /// test. It passed, but a busy machine can push it over, and a candidate's optimal
    /// solution in Python would take about as long.
    private func warnIfSlow(_ step: SolutionStep, _ run: ReferenceRun, baseline: Bool, into ledger: inout Ledger) {
        let limit = policy.perTestTimeLimitMs
        let slow = run.times.filter { $0.value > limit / 2 }.sorted { ($1.value, $0.key) < ($0.value, $1.key) }
        guard let slowest = slow.first else { return }
        let others = slow.count > 1 ? " (and \(Wording.list(slow.dropFirst().map(\.key))))" : ""
        ledger.issue(.warning, .referenceSlow, subject: step.id,
                     "the optimal reference \(step.id)\(baseline ? ", which sets the expected values," : "") took "
                     + "\(Wording.duration(slowest.value)) on \(slowest.key)\(others), more than half the "
                     + "\(Wording.duration(limit)) per-test limit: under load it can time out, and so can a candidate's "
                     + "optimal Python. Make the test smaller or check the reference's complexity.")
    }

    /// "took longer than 2 s" from the runner's "Timed out: took longer than 2 s".
    static func timeoutReason(_ message: String) -> String {
        let prefix = "Timed out: "
        return message.hasPrefix(prefix) ? String(message.dropFirst(prefix.count)) : message
    }

    // MARK: - Brute force

    private func checkBruteForce(_ ledger: inout Ledger, progress: @Sendable (VerificationStage) -> Void) async {
        for step in ledger.dossier.solutionLadder where !step.optimal && step.referencePython != nil {
            let small = ledger.keptTests.filter { $0.category != .large }
            guard !small.isEmpty else { return }
            progress(.runningReference(id: step.id, optimal: false))
            let run = await runReference(step, on: small, dossier: ledger.dossier)
            if let broken = run.broken {
                ledger.referenceBroken(step, optimal: false, total: small.count, broken)
                continue
            }
            ledger.recordReference(step, optimal: false, run: run, tests: small)

            let wrong = small.filter { if case .disagree = run.verdicts[$0.id] { true } else { false } }
            // A fixed test where the brute force agrees with what the model first wrote:
            // two independent answers against the optimal reference. Don't trust either.
            let fixedAndWrong = wrong.compactMap { test -> TestCase? in
                guard let previous = ledger.previousExpected(test.id) else { return nil }
                var test = test
                test.expected = previous
                return test
            }
            var sidesWithOriginal: Set<String> = []
            if !fixedAndWrong.isEmpty {
                let recheck = await runReference(step, on: fixedAndWrong, dossier: ledger.dossier)
                sidesWithOriginal = Set(fixedAndWrong.map(\.id).filter { recheck.verdicts[$0]?.isAgreement == true })
            }
            for id in wrong.map(\.id) where sidesWithOriginal.contains(id) {
                ledger.issue(.error, .disputedTest, subject: id,
                             "\(step.id) agrees with the original expected value, the optimal reference doesn't; dropped")
                ledger.drop(id, "disputed: \(step.id) and the original expected value disagree with the optimal reference")
            }
            let unexplained = wrong.map(\.id).filter { !sidesWithOriginal.contains($0) }
            if !unexplained.isEmpty {
                ledger.issue(.error, .bruteForceDisagrees, subject: step.id,
                             "gives a different answer from the optimal reference on \(unexplained.joined(separator: ", "))")
            }
            let crashed = small.filter { if case .failed(_, .crash) = run.verdicts[$0.id] { true } else { false } }
            if !crashed.isEmpty {
                ledger.issue(.warning, .referenceCrashed, subject: step.id,
                             "crashed on \(crashed.map(\.id).prefix(6).joined(separator: ", "))")
            }
            // A slow brute force is normal, but the runner stops a batch at the first
            // timeout, so every small test after it goes unchecked; say how many.
            let timedOut = small.map(\.id).filter { if case .failed(_, .timeout) = run.verdicts[$0] { true } else { false } }
            if !timedOut.isEmpty {
                let skipped = small.map(\.id).filter { if case .failed(_, .notRun) = run.verdicts[$0] { true } else { false } }
                let checked = small.filter { run.verdicts[$0.id]?.answered == true }.count
                let reason = run.verdicts[timedOut[0]].flatMap(\.failureMessage).map(Self.timeoutReason) ?? "timed out"
                ledger.issue(.warning, .referenceTimeout, subject: step.id,
                             "the reference \(step.id) (not optimal) ran out of time on \(Wording.list(timedOut)) (\(reason))"
                             + (skipped.isEmpty ? "" : "; the \(Wording.count(skipped.count, "small test")) after it weren't run")
                             + ", so it cross-checked \(checked) of \(small.count). Put tests it finds expensive last, or keep them smaller.")
            }
        }
    }

    // MARK: - Wrong approaches

    private func checkWrongApproaches(
        _ checks: [WrongApproachCheck], in ledger: inout Ledger, progress: @Sendable (VerificationStage) -> Void
    ) async {
        let approaches = ledger.dossier.wrongApproaches
        if checks.isEmpty && !approaches.isEmpty {
            // A finished dossier never carries naive implementations, so this is expected
            // there and not worth a warning; a draft gets one line, not one per approach.
            let finished = ledger.input == .dossier
            for approach in approaches {
                ledger.recordWrongApproach(approach.id, .unchecked, finished ? "checked from the draft, not the dossier" : "no naive implementation")
            }
            if !finished {
                ledger.issue(.warning, .wrongApproachUnchecked,
                             "the draft has no wrongApproachChecks, so none of its \(Wording.count(approaches.count, "counterexample")) is proven")
            }
            return
        }
        let known = Set(approaches.map(\.id))
        for check in checks where !known.contains(check.wrongApproachId) {
            ledger.issue(.warning, .invalidCheck, subject: check.wrongApproachId, "a wrong-approach check names an unknown wrong approach")
        }
        for approach in approaches {
            guard let check = checks.first(where: { $0.wrongApproachId == approach.id }) else {
                ledger.issue(.warning, .wrongApproachUnchecked, subject: approach.id, "no naive implementation, so the counterexample is unproven")
                ledger.recordWrongApproach(approach.id, .unchecked, "no naive implementation")
                continue
            }
            guard let test = ledger.keptTests.first(where: { $0.id == check.counterexampleTestId }),
                  ledger.isSettled(test.id)
            else {
                let reason = ledger.hasTest(check.counterexampleTestId)
                    ? "its counterexample test \(check.counterexampleTestId) was dropped or couldn't be verified"
                    : "its counterexample test \(check.counterexampleTestId) doesn't exist"
                ledger.issue(.warning, .counterexampleInconclusive, subject: approach.id, reason)
                ledger.recordWrongApproach(approach.id, .inconclusive, reason, testID: check.counterexampleTestId)
                continue
            }
            progress(.checkingWrongApproach(id: approach.id))
            let result = await runner.run(code: check.naivePython, language: .python, dossier: ledger.dossier, tests: [test])
            if let broken = Self.brokenRun(result, testCount: 1) {
                let reason = "the naive implementation didn't run: \(broken.message)"
                ledger.issue(.warning, .counterexampleInconclusive, subject: approach.id, reason)
                ledger.recordWrongApproach(approach.id, .inconclusive, reason, testID: test.id)
                continue
            }
            switch Self.verdicts(of: result, for: [test])[test.id] ?? .failed("no result", .crash) {
            case .agree:
                let dropped = policy.dropRefutedWrongApproaches
                ledger.issue(.warning, .counterexampleRefuted, subject: approach.id,
                             "the naive implementation gets \(test.id) right, so the counterexample doesn't break it\(dropped ? "; dropped" : "")")
                ledger.recordWrongApproach(approach.id, .refuted,
                                           "returns \(DossierInvariants.preview(test.expected)), the right answer, on \(test.id)", testID: test.id)
                if dropped { ledger.dossier.wrongApproaches.removeAll { $0.id == approach.id } }
            case .disagree(let actual):
                ledger.recordWrongApproach(approach.id, .confirmed,
                                           "returns \(DossierInvariants.preview(actual)) instead of \(DossierInvariants.preview(test.expected)) on \(test.id)",
                                           testID: test.id)
            case .failed(let message, _):
                let reason = "the naive implementation failed on \(test.id): \(message)"
                ledger.issue(.warning, .counterexampleInconclusive, subject: approach.id, reason)
                ledger.recordWrongApproach(approach.id, .inconclusive, reason, testID: test.id)
            }
        }
    }

    // MARK: - Running

    enum Verdict: Sendable, Hashable {
        enum Failure: Sendable, Hashable {
            /// An exception, a crash or a memory kill.
            case crash
            case timeout
            /// The runner stopped the batch after an earlier test's timeout (or memory or
            /// output kill) and never ran this one.
            case notRun
        }

        /// Passed: its answer matched the expected value under the compare mode.
        case agree
        /// Returned a different answer.
        case disagree(JSONValue)
        /// Produced no answer.
        case failed(String, Failure)

        var isAgreement: Bool { self == .agree }
        /// It returned something, right or wrong.
        var answered: Bool { if case .failed = self { false } else { true } }
        var failureMessage: String? { if case .failed(let message, _) = self { message } else { nil } }
    }

    /// Code that didn't run at all: a syntax error, a missing toolchain, a crash on import.
    struct BrokenRun: Sendable, Hashable {
        var status: RunResult.Status
        var message: String
    }

    struct ReferenceRun {
        var verdicts: [String: Verdict]
        /// Milliseconds inside the reference, for each test it answered.
        var times: [String: Double] = [:]
        var broken: BrokenRun?
    }

    /// Runs the small tests together and each large test on its own, so one slow large
    /// input can't hide the results of the others behind a timeout.
    private func runReference(_ step: SolutionStep, on tests: [TestCase], dossier: ProblemDossier) async -> ReferenceRun {
        guard let code = step.referencePython else {
            return ReferenceRun(verdicts: [:], broken: BrokenRun(status: .internalError, message: "no code"))
        }
        let small = tests.filter { $0.category != .large }
        let batches = (small.isEmpty ? [] : [small]) + tests.filter { $0.category == .large }.map { [$0] }
        var run = ReferenceRun(verdicts: [:])
        for (index, batch) in batches.enumerated() {
            let result = await runner.run(code: code, language: .python, dossier: dossier, tests: batch)
            if index == 0, let broken = Self.brokenRun(result, testCount: batch.count) {
                return ReferenceRun(verdicts: [:], broken: broken)
            }
            let verdicts = Self.verdicts(of: result, for: batch)
            run.verdicts.merge(verdicts) { $1 }
            for outcome in result.cases where verdicts[outcome.testID]?.answered == true {
                run.times[outcome.testID] = outcome.timeMs
            }
        }
        return run
    }

    static func brokenRun(_ result: RunResult, testCount: Int) -> BrokenRun? {
        switch result.status {
        case .compileError, .unavailable, .internalError:
            return BrokenRun(status: result.status, message: "\(result.status.rawValue): \(result.message ?? "no details")")
        case .runtimeError where testCount > 0 && result.cases.allSatisfy({ $0.status == .notRun }):
            return BrokenRun(status: result.status, message: "runtime error before any test ran: \(result.message ?? "no details")")
        default:
            return nil
        }
    }

    /// Reads each test's outcome, one per test (`RunResult.covering`): a test the runner gave no
    /// result for was not run. The words of an error are kept for the report, never read.
    static func verdicts(of result: RunResult, for tests: [TestCase]) -> [String: Verdict] {
        var verdicts: [String: Verdict] = [:]
        for outcome in result.covering(tests).cases {
            switch outcome.status {
            case .passed:
                verdicts[outcome.testID] = .agree
            case .notRun:
                verdicts[outcome.testID] = .failed(outcome.error ?? "not run", .notRun)
            case .timeout:
                verdicts[outcome.testID] = .failed(outcome.error ?? "timed out", .timeout)
            case .error, .memoryLimit, .outputLimit:
                verdicts[outcome.testID] = .failed(outcome.error ?? result.message ?? "no output", .crash)
            case .wrong:
                if let error = outcome.error {
                    verdicts[outcome.testID] = .failed(error, .crash)
                } else if let actual = outcome.actual {
                    verdicts[outcome.testID] = .disagree(actual)
                } else {
                    verdicts[outcome.testID] = .failed("no output", .crash)
                }
            }
        }
        return verdicts
    }

}

/// What the verifier is doing, for the UI.
public enum VerificationStage: Sendable, Equatable {
    case checkingStructure
    case generatingLargeTests(count: Int)
    case runningReference(id: String, optimal: Bool)
    case checkingWrongApproach(id: String)
    case finished
}

// MARK: - Ledger

/// The verifier's working state: the dossier being rewritten, each test's fate, and the
/// report. Kept in one place so that "drop", "fix" and "record" can't drift apart.
private struct Ledger {
    enum Fate {
        case pending, verified, fixed(previous: JSONValue), generated, dropped, unverified
    }

    struct Entry {
        var test: TestCase
        var fate: Fate = .pending
        var detail: String?
        var generated = false
    }

    var dossier: ProblemDossier
    private var entries: [Entry]
    private var report: VerificationReport

    init(dossier: ProblemDossier, input: VerificationReport.Input) {
        self.dossier = dossier
        self.entries = dossier.tests.map { Entry(test: $0) }
        self.report = VerificationReport(input: input)
    }

    var input: VerificationReport.Input { report.input }

    // MARK: Tidying

    mutating func normalizeTimePlan() {
        let plan = dossier.timePlan
        let referenceMinutes = DossierInvariants.referenceMinutes
        guard plan.total.isFinite, plan.total > 0, abs(plan.total - referenceMinutes) > 0.5 else { return }
        dossier.timePlan = plan.scaled(to: referenceMinutes)
        issue(.info, .timePlan, "phases added up to \(plan.total) minutes; rescaled to \(Int(referenceMinutes))")
    }

    mutating func renameDuplicateTests() {
        var seen: Set<String> = []
        for index in entries.indices {
            let original = entries[index].test.id
            var id = original.trimmed.isEmpty ? "test-\(index + 1)" : original
            if seen.contains(id) {
                var counter = 2
                while seen.contains("\(id)-\(counter)") { counter += 1 }
                id = "\(id)-\(counter)"
            }
            seen.insert(id)
            if id != original {
                issue(.info, .renamedTest, subject: id, "test id \"\(original)\" was already used; renamed")
                entries[index].test.id = id
            }
        }
    }

    mutating func dropUnrunnableTests(maxBytes: Int) {
        for entry in entries {
            if let problem = DossierInvariants.malformation(of: entry.test, signature: dossier.signature) {
                drop(entry.test.id, "malformed: \(problem)")
                issue(.warning, .malformedTest, subject: entry.test.id, "\(problem); dropped")
            } else if JSONValue.array(entry.test.args).compactText.utf8.count > maxBytes {
                drop(entry.test.id, "arguments over \(maxBytes / 1024) KB")
                issue(.warning, .testTooLarge, subject: entry.test.id, "arguments are over \(maxBytes / 1024) KB; dropped")
            }
        }
    }

    /// A figure is optional: one that is unsafe, unreadable or gives the approach away is
    /// removed rather than sent back for a repair round, as an unrunnable test is.
    mutating func dropBadFigures() {
        guard let figures = dossier.figures, !figures.isEmpty else { return }
        var kept: [StatementFigure] = []
        for (index, figure) in figures.enumerated() {
            let errors = DossierInvariants.figure(figure, number: index + 1, in: dossier).filter { $0.severity == .error }
            if let first = errors.first {
                issue(.warning, first.code, subject: first.subject, "\(first.message); figure dropped")
            } else {
                kept.append(figure)
            }
        }
        dossier.figures = kept
    }

    // MARK: Tests

    var pendingTests: [TestCase] { entries.filter { if case .pending = $0.fate { true } else { false } }.map(\.test) }

    var keptTests: [TestCase] { entries.filter { if case .dropped = $0.fate { false } else { true } }.map(\.test) }

    func hasTest(_ id: String) -> Bool { entries.contains { $0.test.id == id } }

    func isGenerated(_ id: String) -> Bool { entries.first { $0.test.id == id }?.generated ?? false }

    /// Verified, fixed or generated: its expected value is backed by the references.
    func isSettled(_ id: String) -> Bool {
        switch entries.first(where: { $0.test.id == id })?.fate {
        case .verified, .fixed, .generated: true
        default: false
        }
    }

    func previousExpected(_ id: String) -> JSONValue? {
        if case .fixed(let previous) = entries.first(where: { $0.test.id == id })?.fate { return previous }
        return nil
    }

    mutating func uniqueTestID(_ base: String) -> String {
        let taken = Set(entries.map(\.test.id))
        guard taken.contains(base) else { return base }
        var counter = 2
        while taken.contains("\(base)-\(counter)") { counter += 1 }
        return "\(base)-\(counter)"
    }

    mutating func appendGenerated(_ test: TestCase) {
        entries.append(Entry(test: test, generated: true))
    }

    /// A test that never made it into the list (a failed generator), for the record.
    mutating func recordDropped(id: String, reason: String) {
        entries.append(Entry(test: TestCase(id: id, args: [], expected: .null, category: .large), fate: .dropped, detail: reason, generated: true))
    }

    mutating func generatorFailed(_ id: String, _ reason: String) {
        issue(.warning, .generatorFailed, subject: id, reason)
        recordDropped(id: id, reason: "generator failed: \(reason)")
    }

    mutating func drop(_ id: String, _ reason: String) {
        guard let index = entries.firstIndex(where: { $0.test.id == id }) else { return }
        if case .dropped = entries[index].fate { return }
        entries[index].fate = .dropped
        entries[index].detail = reason
    }

    mutating func settle(_ id: String, expected: JSONValue, as kind: VerificationReport.TestOutcome.Kind, detail: String? = nil) {
        guard let index = entries.firstIndex(where: { $0.test.id == id }) else { return }
        let previous = entries[index].test.expected
        entries[index].test.expected = expected
        entries[index].detail = detail
        switch kind {
        case .verified: entries[index].fate = .verified
        case .fixed: entries[index].fate = .fixed(previous: previous)
        case .generated: entries[index].fate = .generated
        case .dropped: entries[index].fate = .dropped
        case .unverified: entries[index].fate = .unverified
        }
    }

    /// Nothing could run: hand-written tests stay as written, generated ones are lost.
    mutating func markUnverified(generatedReason: String) {
        for index in entries.indices {
            guard case .pending = entries[index].fate else { continue }
            if entries[index].generated {
                entries[index].fate = .dropped
                entries[index].detail = generatedReason
            } else {
                entries[index].fate = .unverified
            }
        }
    }

    // MARK: Report

    mutating func issue(_ severity: VerificationReport.Severity, _ code: VerificationReport.Code, subject: String? = nil, _ message: String) {
        report.issues.append(VerificationReport.Issue(severity, code, subject: subject, message))
    }

    mutating func referenceBroken(_ step: SolutionStep, optimal: Bool, total: Int, _ broken: DossierVerifier.BrokenRun) {
        issue(.error, .referenceBroken, subject: step.id, "the reference doesn't run: \(broken.message)")
        report.references.append(VerificationReport.ReferenceOutcome(
            solutionID: step.id, optimal: optimal, baseline: false, status: broken.status, agreed: 0, total: total, failing: []
        ))
    }

    mutating func recordReference(_ step: SolutionStep, optimal: Bool, baseline: Bool = false, run: DossierVerifier.ReferenceRun, tests: [TestCase]) {
        let verdicts = run.verdicts
        let failing = tests.map(\.id).filter { verdicts[$0]?.isAgreement != true }
        let timedOut = tests.contains { if case .failed(_, .timeout) = verdicts[$0.id] { true } else { false } }
        let crashed = tests.contains { if case .failed(_, .crash) = verdicts[$0.id] { true } else { false } }
        let status: RunResult.Status = timedOut ? .timeout : crashed ? .runtimeError : failing.isEmpty ? .passed : .failed
        // Ties go to the first id alphabetically, so the report is the same on every run.
        let slowest = run.times.max { ($0.value, $1.key) < ($1.value, $0.key) }
        report.references.append(VerificationReport.ReferenceOutcome(
            solutionID: step.id, optimal: optimal, baseline: baseline, status: status, agreed: tests.count - failing.count,
            total: tests.count, failing: failing, slowestTestID: slowest?.key, slowestMs: slowest?.value
        ))
    }

    mutating func recordWrongApproach(
        _ id: String, _ kind: VerificationReport.WrongApproachOutcome.Kind, _ detail: String? = nil, testID: String? = nil
    ) {
        report.wrongApproaches.append(VerificationReport.WrongApproachOutcome(wrongApproachID: id, kind: kind, detail: detail, testID: testID))
    }

    mutating func finish() -> VerificationResult {
        for index in entries.indices {
            if case .pending = entries[index].fate { entries[index].fate = .unverified }
        }
        report.tests = entries.map { entry in
            switch entry.fate {
            case .verified: .init(testID: entry.test.id, kind: .verified, detail: entry.detail)
            case .fixed(let previous): .init(testID: entry.test.id, kind: .fixed, detail: entry.detail, previousExpected: previous)
            case .generated: .init(testID: entry.test.id, kind: .generated, detail: entry.detail)
            case .dropped: .init(testID: entry.test.id, kind: .dropped, detail: entry.detail)
            case .unverified, .pending: .init(testID: entry.test.id, kind: .unverified, detail: entry.detail)
            }
        }
        let dropped = report.tests.filter { $0.kind == .dropped }
        if !dropped.isEmpty {
            issue(.warning, .droppedTests, "\(dropped.count) of \(entries.count) tests dropped: \(dropped.map(\.testID).prefix(10).joined(separator: ", "))")
        }
        dossier.tests = entries.filter { if case .dropped = $0.fate { false } else { true } }.map(\.test)
        report.issues += DossierInvariants.check(dossier)
        return VerificationResult(dossier: dossier, report: report)
    }
}
