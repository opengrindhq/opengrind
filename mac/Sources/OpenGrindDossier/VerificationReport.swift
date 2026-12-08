import Foundation
import OpenGrindCore

/// What the verifier found and what it changed, as `opengrind dossier verify` prints and writes it.
public struct VerificationReport: Codable, Sendable, Hashable {
    /// What was verified.
    public enum Input: String, Codable, Sendable, Hashable {
        /// A dossier plus large-test generators and naive implementations of the wrong approaches.
        case draft
        /// A finished dossier (bundled, hand-written or saved). It carries no naive
        /// implementations, so its wrong approaches can't be checked: its draft proves them.
        case dossier
    }

    public var input: Input
    public var issues: [Issue]
    public var tests: [TestOutcome]
    public var references: [ReferenceOutcome]
    public var wrongApproaches: [WrongApproachOutcome]

    public init(
        input: Input = .draft, issues: [Issue] = [], tests: [TestOutcome] = [], references: [ReferenceOutcome] = [],
        wrongApproaches: [WrongApproachOutcome] = []
    ) {
        self.input = input
        self.issues = issues
        self.tests = tests
        self.references = references
        self.wrongApproaches = wrongApproaches
    }

    public enum Severity: String, Codable, Sendable, Hashable, Comparable {
        /// Something the verifier changed on its own, for the record.
        case info
        /// Usable, but weaker than it should be.
        case warning
        /// Wrong or unproven in a way the verifier couldn't fix. Triggers a repair round.
        case error

        private var rank: Int { self == .info ? 0 : self == .warning ? 1 : 2 }
        public static func < (a: Severity, b: Severity) -> Bool { a.rank < b.rank }
    }

    /// Stable identifiers for issue kinds, so the app and tests don't match on prose.
    public enum Code: String, Codable, Sendable, Hashable {
        // Structure
        case invalidID, duplicateID, renamedTest, invalidIdentifier, reservedWord, invalidSignature
        case malformedTest, testTooLarge, compareMode
        // Content
        case statement, visibleTests, testCount, examples, clarifications, solutionLadder, wrongApproaches, hints
        case timePlan, rubric, neverReveal, revealsInsight, vocabulary, followUps
        case figure, unsafeFigure
        // Running code
        case pythonUnavailable, noOptimalReference, referenceBroken, referenceCrashed, referenceTimeout, referenceSlow
        case referencesDisagree, bruteForceDisagrees, disputedTest, droppedTests, generatorFailed
        case counterexampleRefuted, counterexampleInconclusive, wrongApproachUnchecked, invalidCheck
    }

    public struct Issue: Codable, Sendable, Hashable, CustomStringConvertible {
        public var severity: Severity
        public var code: Code
        /// The id of the test, solution or wrong approach concerned, or a field name.
        public var subject: String?
        public var message: String

        public init(_ severity: Severity, _ code: Code, subject: String? = nil, _ message: String) {
            self.severity = severity
            self.code = code
            self.subject = subject
            self.message = message
        }

        public var description: String {
            "\(severity.rawValue) [\(code.rawValue)]\(subject.map { " \($0):" } ?? "") \(message)"
        }
    }

    public struct TestOutcome: Codable, Sendable, Hashable {
        public enum Kind: String, Codable, Sendable, Hashable {
            /// The stated expected value matched every optimal reference.
            case verified
            /// The expected value was replaced by the optimal references' answer.
            case fixed
            /// Arguments came from a generator; the expected value from the references.
            case generated
            /// Removed: malformed, disputed, or the references couldn't run it.
            case dropped
            /// Kept as written because nothing could check it (no runnable reference).
            case unverified
        }

        public var testID: String
        public var kind: Kind
        public var detail: String?
        /// For `fixed`: the value the model wrote.
        public var previousExpected: JSONValue?

        public init(testID: String, kind: Kind, detail: String? = nil, previousExpected: JSONValue? = nil) {
            self.testID = testID
            self.kind = kind
            self.detail = detail
            self.previousExpected = previousExpected
        }
    }

    public struct ReferenceOutcome: Codable, Sendable, Hashable {
        public var solutionID: String
        public var optimal: Bool
        /// The optimal reference whose answers became the expected values (the first one
        /// that ran).
        public var baseline: Bool
        public var status: RunResult.Status
        /// Tests whose answer matched the expected value it was checked against: the
        /// written one for the baseline optimal reference, the established answer for the
        /// others.
        public var agreed: Int
        public var total: Int
        /// Tests where it gave a different answer, crashed or ran out of time.
        public var failing: [String]
        /// The test it spent the most time on, and that time in milliseconds (time inside
        /// the reference, as the harness measures it).
        public var slowestTestID: String?
        public var slowestMs: Double?

        public init(
            solutionID: String, optimal: Bool, baseline: Bool = false, status: RunResult.Status, agreed: Int, total: Int,
            failing: [String], slowestTestID: String? = nil, slowestMs: Double? = nil
        ) {
            self.solutionID = solutionID
            self.optimal = optimal
            self.baseline = baseline
            self.status = status
            self.agreed = agreed
            self.total = total
            self.failing = failing
            self.slowestTestID = slowestTestID
            self.slowestMs = slowestMs
        }
    }

    public struct WrongApproachOutcome: Codable, Sendable, Hashable {
        public enum Kind: String, Codable, Sendable, Hashable {
            /// The naive implementation gave a wrong answer on the counterexample.
            case confirmed
            /// The naive implementation got the counterexample right.
            case refuted
            /// It crashed or timed out, or the counterexample test was dropped.
            case inconclusive
            /// No check was provided.
            case unchecked
        }

        public var wrongApproachID: String
        public var kind: Kind
        /// What happened, for people: "returns 3 instead of 2 on greedy-trap".
        public var detail: String?
        /// The counterexample test it was checked on, when there was one.
        public var testID: String?

        public init(wrongApproachID: String, kind: Kind, detail: String? = nil, testID: String? = nil) {
            self.wrongApproachID = wrongApproachID
            self.kind = kind
            self.detail = detail
            self.testID = testID
        }
    }

    // MARK: - Reading the report

    public var errors: [Issue] { issues.filter { $0.severity == .error } }
    public var warnings: [Issue] { issues.filter { $0.severity == .warning } }

    /// No errors: every kept test agrees with every optimal reference and the dossier is
    /// structurally sound.
    public var passed: Bool { errors.isEmpty }

    public func count(_ kind: TestOutcome.Kind) -> Int { tests.filter { $0.kind == kind }.count }

    /// Tests that made it into the dossier.
    public var keptTests: Int { tests.filter { $0.kind != .dropped }.count }

    /// Warnings that say how loaded the machine was as much as anything about the
    /// dossier: a reference near the time limit, a brute force that ran out of time on
    /// part of its cross-check. The bar for shipping ignores them, since a gate that
    /// passes or fails with the load is worse than none. (An optimal reference that runs
    /// out of time still fails it: its tests are dropped, or it is an error.)
    static let loadDependent: Set<Code> = [.referenceSlow, .referenceTimeout]

    /// Why the dossier falls short of the bar for shipping it (`opengrind dossier verify
    /// --strict`); empty when it meets it: no errors; every test as written, none
    /// corrected or dropped; every wrong approach of a draft confirmed by running its
    /// naive implementation (a finished dossier's are unchecked by design); and no other
    /// warnings, except the load-dependent ones.
    public var strictFailures: [String] {
        var reasons: [String] = []
        if !errors.isEmpty { reasons.append(Wording.count(errors.count, "error")) }
        for (kind, verb) in [(TestOutcome.Kind.fixed, "corrected"), (.dropped, "dropped")] {
            let ids = tests.filter { $0.kind == kind }.map(\.testID)
            if !ids.isEmpty { reasons.append("\(Wording.count(ids.count, "test")) \(verb): \(Wording.list(ids))") }
        }
        for kind in [WrongApproachOutcome.Kind.refuted, .inconclusive, .unchecked] where kind != .unchecked || input == .draft {
            let ids = wrongApproaches.filter { $0.kind == kind }.map(\.wrongApproachID)
            if !ids.isEmpty { reasons.append("\(Wording.count(ids.count, "wrong approach", plural: "wrong approaches")) \(kind.rawValue): \(Wording.list(ids))") }
        }
        // Warnings not already counted above.
        let counted: Set<Code> = Self.loadDependent.union([
            .counterexampleRefuted, .counterexampleInconclusive, .wrongApproachUnchecked, .droppedTests,
        ])
        let others = warnings.filter { !counted.contains($0.code) }
        if !others.isEmpty {
            let codes = Set(others.map(\.code.rawValue)).sorted()
            reasons.append("\(Wording.count(others.count, "warning")) (\(codes.joined(separator: ", ")))")
        }
        return reasons
    }

    /// The evidence behind the verdict, for people (`opengrind dossier verify`): what each
    /// reference agreed with and its slowest test, and what became of each wrong approach.
    public var evidenceLines: [String] {
        var lines: [String] = []
        if !references.isEmpty { lines.append("references:") }
        for reference in references {
            let role = !reference.optimal ? "not optimal" : reference.baseline ? "optimal, sets the expected values" : "optimal"
            var line = "  \(reference.solutionID) (\(role)): \(reference.status.rawValue), agreed on \(reference.agreed)/\(reference.total)"
            if let test = reference.slowestTestID, let ms = reference.slowestMs {
                line += ", slowest \(Wording.duration(ms)) on \(test)"
            }
            if !reference.failing.isEmpty { line += "; failed on \(Wording.list(reference.failing))" }
            lines.append(line)
        }
        guard !wrongApproaches.isEmpty else { return lines }
        if input == .dossier && wrongApproaches.allSatisfy({ $0.kind == .unchecked }) {
            lines.append("wrong approaches: \(wrongApproaches.count) unchecked, as expected for a finished dossier: "
                + "the naive implementations that prove them live in its draft, so verify the draft")
            return lines
        }
        let confirmed = wrongApproaches.filter { $0.kind == .confirmed }.count
        lines.append("wrong approaches: \(confirmed) of \(wrongApproaches.count) confirmed")
        for outcome in wrongApproaches {
            lines.append("  \(outcome.wrongApproachID): \(outcome.kind.rawValue)" + (outcome.detail.map { ", \($0)" } ?? ""))
        }
        return lines
    }

    /// One line for logs and the UI.
    public var summary: String {
        var parts = ["\(keptTests) tests kept (\(count(.verified)) verified, \(count(.fixed)) corrected, \(count(.generated)) generated"]
        if count(.unverified) > 0 { parts[0] += ", \(count(.unverified)) unverified" }
        parts[0] += ")"
        if count(.dropped) > 0 { parts.append("\(count(.dropped)) dropped") }
        if input == .dossier && !wrongApproaches.isEmpty && wrongApproaches.allSatisfy({ $0.kind == .unchecked }) {
            parts.append("\(wrongApproaches.count) wrong approaches not rechecked (no draft)")
        } else if !wrongApproaches.isEmpty {
            let confirmed = wrongApproaches.filter { $0.kind == .confirmed }.count
            parts.append("\(confirmed)/\(wrongApproaches.count) wrong approaches confirmed")
        }
        parts.append("\(Wording.count(errors.count, "error")), \(Wording.count(warnings.count, "warning"))")
        return parts.joined(separator: "; ")
    }
}

/// How the verifier and its report word numbers and lists.
enum Wording {
    /// "2 s", "1.24 s", "12 ms", "1.6 ms", "0.042 ms": two significant digits below 10 ms.
    static func duration(_ ms: Double) -> String {
        if ms >= 1000 {
            let seconds = ms / 1000
            return seconds == seconds.rounded() ? "\(Int(seconds)) s" : String(format: "%.2f s", seconds)
        }
        if ms >= 10 || ms == ms.rounded() { return "\(Int(ms.rounded())) ms" }
        return String(format: "%.2g ms", ms)
    }

    /// "a, b, c" or "a, b, c, d, e, f and 4 more".
    static func list(_ ids: [String], limit: Int = 6) -> String {
        ids.count <= limit ? ids.joined(separator: ", ") : ids.prefix(limit).joined(separator: ", ") + " and \(ids.count - limit) more"
    }

    /// "1 test", "3 tests".
    static func count(_ n: Int, _ noun: String, plural: String? = nil) -> String {
        "\(n) \(n == 1 ? noun : plural ?? noun + "s")"
    }
}

/// A dossier after verification, with the report that explains what changed.
public struct VerificationResult: Sendable, Hashable {
    public var dossier: ProblemDossier
    public var report: VerificationReport

    public init(dossier: ProblemDossier, report: VerificationReport) {
        self.dossier = dossier
        self.report = report
    }

    /// Ordering for picking between an original and a repaired dossier: fewer errors,
    /// then more tests that made it through.
    public func isBetter(than other: VerificationResult) -> Bool {
        let (mine, theirs) = (report.errors.count, other.report.errors.count)
        if mine != theirs { return mine < theirs }
        return report.keptTests - report.count(.unverified) > other.report.keptTests - other.report.count(.unverified)
    }
}
