import Foundation

/// Why a test failed, in words a person and a review can both use. A wrong answer is not a slow one: on 27 Nov the room showed two
/// large tests that failed on wrong answers as a time and a cross, the person took it for speed, asked for more speed, and the
/// review counted that against them.
public enum CodebaseTestFailure: String, Codable, Sendable, Hashable, CaseIterable {
    case wrong, slow, crashed, memory, output, notRun
    /// An app task's run whose project didn't compile: every test of it counts here.
    case compile

    /// The failure a test's outcome is, nil for one that passed.
    public init?(_ outcome: CaseResult.Outcome) {
        switch outcome {
        case .passed: return nil
        case .wrong: self = .wrong
        case .timeout: self = .slow
        case .error: self = .crashed
        case .memoryLimit: self = .memory
        case .outputLimit: self = .output
        case .notRun: self = .notRun
        }
    }

    /// What one test says: "wrong answer", "too slow".
    public var label: String {
        switch self {
        case .wrong: "wrong answer"
        case .slow: "too slow"
        case .crashed: "crashed"
        case .memory: "out of memory"
        case .output: "printed too much"
        case .notRun: "didn't run"
        case .compile: "didn't compile"
        }
    }

    func phrase(_ count: Int) -> String {
        switch self {
        case .wrong: count == 1 ? "1 wrong answer" : "\(count) wrong answers"
        default: "\(count) \(label)"
        }
    }
}

/// How many tests of a run failed, by cause. Kept on the run's work log line and in a phase's verdict; never names a test.
public struct CodebaseFailures: Codable, Sendable, Hashable {
    public private(set) var counts: [CodebaseTestFailure: Int] = [:]

    public init() {}
    public init(counts: [CodebaseTestFailure: Int]) { self.counts = counts.filter { $0.value > 0 } }

    /// The failures among `cases`. With `compileError` (an app task's run whose project didn't compile) every test that didn't
    /// run counts as not compiled.
    public init(_ cases: [CaseResult], compileError: Bool = false) {
        for result in cases where !result.passed {
            guard var why = CodebaseTestFailure(result.status) else { continue }
            if compileError, why == .notRun { why = .compile }
            counts[why, default: 0] += 1
        }
    }

    public var isEmpty: Bool { counts.isEmpty }
    public var total: Int { counts.values.reduce(0, +) }

    /// "1 wrong answer, 2 too slow", in a fixed order.
    public var text: String {
        CodebaseTestFailure.allCases.compactMap { why in counts[why].map { why.phrase($0) } }.joined(separator: ", ")
    }

    private struct Key: CodingKey {
        var stringValue: String
        var intValue: Int? { nil }
        init(stringValue: String) { self.stringValue = stringValue }
        init?(intValue: Int) { nil }
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: Key.self)
        for why in CodebaseTestFailure.allCases {
            if let n = try c.decodeIfPresent(Int.self, forKey: Key(stringValue: why.rawValue)), n > 0 { counts[why] = n }
        }
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: Key.self)
        for why in CodebaseTestFailure.allCases {
            if let n = counts[why] { try c.encode(n, forKey: Key(stringValue: why.rawValue)) }
        }
    }
}
