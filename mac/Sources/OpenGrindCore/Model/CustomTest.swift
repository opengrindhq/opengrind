import Foundation

/// A test the person adds to a coding question in Practice: one text per field, as typed. Its expected answer comes from running
/// the question's reference solution on it, and it never counts towards a verdict.
public struct CustomTest: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    /// What each field holds, in `CustomTests.fields(for:)`'s order. Kept as typed, so a field still being written comes back as it
    /// was left.
    public var fields: [String]

    public init(id: String, fields: [String]) {
        self.id = id
        self.fields = fields
    }
}

/// What a custom test's expected answer is: the reference solution's answer on its input, or why there is none.
public enum ReferenceAnswer: Sendable, Hashable {
    case answer(JSONValue)
    /// Said after "No expected answer: ".
    case none(String)

    /// Whether the answer can be kept for the next run of the same input: an answer, and a failure the input itself causes. A
    /// timeout (a busy machine), a missing toolchain or a runner failure is tried again.
    public var isLasting: Bool {
        switch self {
        case .answer: true
        case .none(let reason): CustomTests.lastingReasons.contains(reason) || reason.hasPrefix(CustomTests.errorReasonPrefix)
        }
    }
}

/// A custom test after a run: the person's result, judged against the reference's answer when there is one.
public struct CustomTestResult: Sendable, Hashable {
    public var id: String
    /// The person's run of it. `expected` is the reference's answer, or null when there is none.
    public var result: CaseResult
    /// Why there is no expected answer, when there isn't one: the row says so in place of a verdict.
    public var noExpected: String?

    public init(id: String, result: CaseResult, noExpected: String? = nil) {
        self.id = id
        self.result = result
        self.noExpected = noExpected
    }

    /// Judged: there was an expected answer to judge it against.
    public var isJudged: Bool { noExpected == nil }
}

/// Custom tests on a coding question: the fields its input takes, Example 1 to start from, reading what was typed in the examples'
/// own notation (`[5, -2, 8, 1]`, `"abc"`, `root[3]`), and the test the runner gets. Plain logic, tested without a runner.
public enum CustomTests {
    /// Every custom test's id starts with this, so it can never be taken for one of the question's own.
    public static let idPrefix = "custom-"

    /// One field of the input: a parameter, or a class question's operations or their arguments.
    public struct Field: Sendable, Hashable {
        public var name: String
        /// Nil for a class question's two fields, which are read as a whole (`parse`).
        public var type: ValueType?
        public init(name: String, type: ValueType?) { self.name = name; self.type = type }
    }

    /// A class question's two fields, as its examples show its input: the calls in order, and each call's arguments.
    public static let operationsField = "operations"
    public static let argumentsField = "arguments"

    /// Custom tests are offered on a coding question with a function or class to call: not SQL, Build, Codebase, system design or talk.
    public static func offered(for dossier: ProblemDossier) -> Bool {
        dossier.sql == nil && dossier.build == nil && dossier.buildRound == nil && dossier.codebaseRound == nil && dossier.design == nil
            && dossier.talk == nil && !fields(for: dossier).isEmpty
    }

    /// The fields the input takes: one per parameter, every parameter the examples show included; for a class question, its
    /// operations and their arguments.
    public static func fields(for dossier: ProblemDossier) -> [Field] {
        switch dossier.signature {
        case .function(let function): function.params.map { Field(name: $0.name, type: $0.type) }
        case .design: [Field(name: operationsField, type: nil), Field(name: argumentsField, type: nil)]
        }
    }

    /// Example 1's input, a field to a text, written as the results panel shows it. Empty fields when the question shows no example
    /// (a hidden test is never shown).
    public static func prefill(for dossier: ProblemDossier) -> [String] {
        let count = fields(for: dossier).count
        guard let example = dossier.tests.first(where: \.visible), example.args.count == count else {
            return Array(repeating: "", count: count)
        }
        return example.args.map(text(of:))
    }

    /// A value as the examples show it: JSON, and a node given by position bare (`root[3]`).
    public static func text(of value: JSONValue) -> String {
        if let reference = value.stringValue, isNodeReference(reference) { return reference }
        return value.compactText
    }

    /// `root[3]`: a node of another argument, by its position in that argument's level order.
    public static func isNodeReference(_ text: String) -> Bool {
        text.wholeMatch(of: /[A-Za-z_][A-Za-z0-9_]*\[[0-9]+\]/) != nil
    }

    /// What was typed, read: the arguments when every field reads, and a message per field that doesn't (nil for one that does).
    public struct Parsed: Sendable, Hashable {
        public var args: [JSONValue]?
        public var errors: [String?]
        public var isValid: Bool { args != nil }
    }

    /// Reads each field in the examples' notation and checks it against the parameter's type; a class question's calls are checked
    /// against its methods and their arguments' counts and types. A field may start with its own name (`nums = [1, 2]`), as an
    /// example's line does.
    public static func parse(_ texts: [String], for dossier: ProblemDossier) -> Parsed {
        let fields = fields(for: dossier)
        var errors = [String?](repeating: nil, count: fields.count)
        guard texts.count == fields.count else {
            return Parsed(args: nil, errors: errors.map { _ in "This test was written for another version of the question." })
        }
        var values: [JSONValue?] = []
        for (index, field) in fields.enumerated() {
            switch read(texts[index], name: field.name) {
            case .success(let value):
                values.append(value)
                if let type = field.type, let problem = check(value, as: type) { errors[index] = problem }
            case .failure(let problem):
                values.append(nil)
                errors[index] = problem.message(for: field.type)
            }
        }
        if case .design(let design) = dossier.signature, fields.count == 2 {
            let (operations, arguments) = checkCalls(values[0], values[1], design: design)
            errors[0] = errors[0] ?? operations
            errors[1] = errors[1] ?? arguments
        }
        guard errors.allSatisfy({ $0 == nil }) else { return Parsed(args: nil, errors: errors) }
        return Parsed(args: values.compactMap { $0 }, errors: errors)
    }

    /// The test the runner gets for a custom test that reads. Its expected value is a placeholder: the answer is judged afterwards
    /// against the reference's (`CustomTestRun`). Visible, so what it prints is kept.
    public static func testCase(id: String, args: [JSONValue]) -> TestCase {
        TestCase(id: id, args: args, expected: .null, category: .basic, visible: true)
    }

    public static func isCustom(_ testID: String) -> Bool { testID.hasPrefix(idPrefix) }

    /// The next free id among `tests`.
    public static func nextID(after tests: [CustomTest]) -> String {
        let used = Set(tests.map(\.id))
        var number = tests.count + 1
        while used.contains("\(idPrefix)\(number)") { number += 1 }
        return "\(idPrefix)\(number)"
    }

    /// Where the reference's answer on one input is kept: the question, the language the reference ran in, and the input.
    public static func cacheKey(question: String, language: CodeLanguage, args: [JSONValue]) -> String {
        "\(question)\u{1F}\(language.rawValue)\u{1F}\(JSONValue.array(args).compactText)"
    }

    /// The reference solution to run, and its language: the person's language when the question has its reference in it and it runs
    /// here, else the first that does, Python first (it starts fastest). The optimal approach's code, else any approach's.
    public static func reference(for dossier: ProblemDossier, preferred: CodeLanguage, available: [CodeLanguage]) -> (language: CodeLanguage, code: String)? {
        let steps = dossier.solutionLadder.filter(\.optimal) + dossier.solutionLadder.filter { !$0.optimal }
        let order = [preferred] + ([CodeLanguage.python] + CodeLanguage.programming).filter { $0 != preferred }
        var seen = Set<CodeLanguage>()
        for language in order where available.contains(language) && language != .sql && seen.insert(language).inserted {
            if let code = steps.lazy.compactMap({ $0.code(in: language) }).first { return (language, code) }
        }
        return nil
    }

    // MARK: - Reasons there is no expected answer

    static let errorReasonPrefix = "the reference solution failed on this input"
    static let noReference = "this question has no reference solution that runs here"
    static let referenceMemory = "the reference solution ran out of memory on this input"
    static let referenceOutput = "the reference solution printed too much on this input"
    static let referenceTimeout = "the reference solution took too long on this input"
    static let lastingReasons: Set<String> = [referenceMemory, referenceOutput]

    /// The reference's answer from its run of one input.
    public static func answer(from reference: CaseResult, run: RunResult) -> ReferenceAnswer {
        switch reference.status {
        case .passed, .wrong:
            guard let actual = reference.actual else { return .none(errorReasonPrefix) }
            return .answer(actual)
        case .error:
            let detail = reference.error?.split(separator: "\n").last.map { String($0).trimmingCharacters(in: .whitespaces) } ?? ""
            return .none(detail.isEmpty ? errorReasonPrefix : "\(errorReasonPrefix) (\(detail))")
        case .timeout: return .none(referenceTimeout)
        case .memoryLimit: return .none(referenceMemory)
        case .outputLimit: return .none(referenceOutput)
        case .notRun:
            switch run.status {
            case .unavailable: return .none("\(run.language.displayName) can't run here")
            case .compileError: return .none("the reference solution didn't build here")
            default: return .none("the reference solution didn't run")
            }
        }
    }

    /// The person's result judged: `accepted` is the question's own comparison of their answer with the reference's. A test that
    /// errored, timed out or didn't run keeps that outcome; with no expected answer it keeps what it got, unjudged.
    public static func judged(_ person: CaseResult, answer: ReferenceAnswer, accepted: Bool) -> CustomTestResult {
        var result = person
        switch answer {
        case .answer(let expected):
            result.expected = expected
            if person.status == .passed || person.status == .wrong {
                result.passed = accepted
                result.outcome = accepted ? .passed : .wrong
            }
            return CustomTestResult(id: person.testID, result: result, noExpected: nil)
        case .none(let reason):
            // Nothing to pass: it ran (or didn't), and the row says what it got.
            result.expected = .null
            result.passed = false
            if person.status == .wrong { result.outcome = .passed }
            return CustomTestResult(id: person.testID, result: result, noExpected: reason)
        }
    }

    // MARK: - Reading a field

    enum ReadProblem: Error {
        case empty
        case unreadable

        func message(for type: ValueType?) -> String {
            switch self {
            case .empty: "Enter a value."
            case .unreadable:
                if let type { "Can't read this. Write it as the examples do, like \(sample(of: type))." }
                else { "Can't read this. Write it as the examples do, in square brackets." }
            }
        }
    }

    static func read(_ text: String, name: String) -> Result<JSONValue, ReadProblem> {
        var body = text.trimmingCharacters(in: .whitespacesAndNewlines)
        // "nums = [1, 2]", as an example's line reads.
        if body.hasPrefix(name) {
            let rest = body.dropFirst(name.count).drop { $0 == " " || $0 == "\t" }
            if rest.hasPrefix("="), !rest.hasPrefix("==") {
                body = String(rest.dropFirst()).trimmingCharacters(in: .whitespacesAndNewlines)
            }
        }
        if body.isEmpty { return .failure(.empty) }
        if isNodeReference(body) { return .success(.string(body)) }
        guard let value = try? JSONValue.parse(body) else { return .failure(.unreadable) }
        return .success(value)
    }

    /// A short value of `type`, as an example would write it.
    static func sample(of type: ValueType) -> String {
        switch type {
        case .int, .long: "5"
        case .double: "2.5"
        case .bool: "true"
        case .string: "\"abc\""
        case .char: "\"a\""
        case .void: "null"
        case .listNode: "[1, 2, 3]"
        case .treeNode: "[1, null, 2]"
        case .kind: "the examples' form"
        case .list(let inner):
            switch inner {
            case .int, .long: "[1, 2, 3]"
            case .double: "[1.5, 2]"
            case .bool: "[true, false]"
            case .string, .char: "[\"a\", \"b\"]"
            case .kind: "[…]"
            default: "[\(sample(of: inner)), \(sample(of: inner))]"
            }
        }
    }

    /// Why `value` isn't a `type`, or nil when it is. A structure the harness builds from its own JSON (a graph, a nested list) is
    /// left to the run, which says when it can't build it.
    static func check(_ value: JSONValue, as type: ValueType) -> String? {
        switch type {
        case .int:
            guard case .int(let number) = value else { return "Expected a whole number, like 5." }
            return number < Int64(Int32.min) || number > Int64(Int32.max) ? "Too big for an int." : nil
        case .long:
            guard case .int = value else { return "Expected a whole number, like 5." }
            return nil
        case .double:
            guard value.doubleValue != nil else { return "Expected a number, like 2.5." }
            return nil
        case .bool:
            return value.boolValue == nil ? "Expected true or false." : nil
        case .string:
            return value.stringValue == nil ? "Expected text in double quotes, like \"abc\"." : nil
        case .char:
            guard let text = value.stringValue, text.count == 1 else { return "Expected one character in double quotes, like \"a\"." }
            return nil
        case .void, .kind:
            return nil
        case .listNode, .treeNode:
            if let reference = value.stringValue, isNodeReference(reference) { return nil }
            guard let items = value.arrayValue else { return "Expected a list in square brackets, like \(sample(of: type))." }
            if let index = items.firstIndex(where: { $0.arrayValue != nil || $0.objectValue != nil }) {
                return "Item \(index + 1): expected a single value."
            }
            if type == .listNode, let index = items.firstIndex(of: .null) { return "Item \(index + 1): a list has no null." }
            return nil
        case .list(let inner):
            guard let items = value.arrayValue else { return "Expected a list in square brackets, like \(sample(of: type))." }
            for (index, item) in items.enumerated() {
                if let problem = check(item, as: inner) { return "Item \(index + 1): \(lowercasedFirst(problem))" }
            }
            return nil
        }
    }

    /// A class question's calls against its class: they start with the constructor, name its methods, and give each call one list
    /// with as many arguments as it takes, of its types. One message for each field, nil where it is fine.
    static func checkCalls(_ operations: JSONValue?, _ arguments: JSONValue?, design: DesignSignature) -> (String?, String?) {
        var names: [String]?
        var operationsProblem: String?
        if let operations {
            if let items = operations.arrayValue, items.allSatisfy({ $0.stringValue != nil }) {
                names = items.compactMap(\.stringValue)
            } else {
                operationsProblem = "Expected a list of names in double quotes, like [\"\(design.className)\", …]."
            }
        }
        var lists: [[JSONValue]]?
        var argumentsProblem: String?
        if let arguments {
            if let items = arguments.arrayValue, items.allSatisfy({ $0.arrayValue != nil }) {
                lists = items.compactMap(\.arrayValue)
            } else {
                argumentsProblem = "Expected a list with one list of arguments per call, like [[], [1]]."
            }
        }
        guard let names else { return (operationsProblem, argumentsProblem) }
        guard let first = names.first, first == design.className else {
            return ("Start with \"\(design.className)\", which makes the object.", argumentsProblem)
        }
        var params: [[Param]] = [design.constructor]
        for (index, name) in names.enumerated().dropFirst() {
            guard let method = design.methods.first(where: { spelling($0.name) == spelling(name) }) else {
                return ("Item \(index + 1): \"\(name)\" isn't a method of \(design.className).", argumentsProblem)
            }
            params.append(method.params)
        }
        guard let lists else { return (nil, argumentsProblem) }
        guard lists.count == names.count else {
            return (nil, "There \(names.count == 1 ? "is 1 call" : "are \(names.count) calls") and \(lists.count == 1 ? "1 list" : "\(lists.count) lists") of arguments: give one list per call.")
        }
        for (index, list) in lists.enumerated() {
            let wanted = params[index]
            guard list.count == wanted.count else {
                let takes = wanted.count == 1 ? "1 argument" : "\(wanted.count) arguments"
                return (nil, "Item \(index + 1): \(names[index]) takes \(takes), not \(list.count).")
            }
            for (position, (value, param)) in zip(list, wanted).enumerated() {
                if let problem = check(value, as: param.type) {
                    return (nil, "Item \(index + 1), argument \(position + 1): \(lowercasedFirst(problem))")
                }
            }
        }
        return (nil, nil)
    }

    /// A method's name with its spelling set aside: `add_num` and `addNum` are the same call, as the runner takes them.
    private static func spelling(_ name: String) -> String { name.replacingOccurrences(of: "_", with: "").lowercased() }

    private static func lowercasedFirst(_ text: String) -> String {
        guard let first = text.first else { return text }
        return first.lowercased() + text.dropFirst()
    }
}

/// The reference's answers on custom inputs, kept for the app's lifetime by `CustomTests.cacheKey`, so running the same test again
/// doesn't run the reference again.
public final class ReferenceAnswers: @unchecked Sendable {
    public static let shared = ReferenceAnswers()
    private let lock = NSLock()
    private var answers: [String: ReferenceAnswer] = [:]

    public init() {}

    public func answer(for key: String) -> ReferenceAnswer? {
        lock.lock()
        defer { lock.unlock() }
        return answers[key]
    }

    /// Keeps `answer` when it lasts (`ReferenceAnswer.isLasting`).
    public func keep(_ answer: ReferenceAnswer, for key: String) {
        guard answer.isLasting else { return }
        lock.lock()
        defer { lock.unlock() }
        answers[key] = answer
    }
}

/// One run of the person's custom tests: their code on the inputs, beside the reference solution on the inputs it hasn't answered
/// before, both at once; then each answer judged by the question's own comparison (`CodeRunner.accepts`). Separate from the run of
/// the question's own tests, so nothing here can reach that run's verdict, counts or record.
public enum CustomTestRun {
    public static func run(
        code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [(id: String, args: [JSONValue])],
        runner: any CodeRunner, answers: ReferenceAnswers = .shared
    ) async -> [CustomTestResult] {
        guard !tests.isEmpty else { return [] }
        let cases = tests.map { CustomTests.testCase(id: $0.id, args: $0.args) }
        let reference = CustomTests.reference(for: dossier, preferred: language, available: await runner.availableLanguages())
        var known: [String: ReferenceAnswer] = [:]
        var missing: [TestCase] = []
        if let reference {
            for test in cases {
                if let answer = answers.answer(for: CustomTests.cacheKey(question: dossier.id, language: reference.language, args: test.args)) {
                    known[test.id] = answer
                } else {
                    missing.append(test)
                }
            }
        }
        let unanswered = missing
        async let mine = runner.run(code: code, language: language, dossier: dossier, tests: cases)
        async let theirs: RunResult? = { () async -> RunResult? in
            guard let reference, !unanswered.isEmpty else { return nil }
            return await runner.run(code: reference.code, language: reference.language, dossier: dossier, tests: unanswered)
        }()
        let person = await mine
        if let reference, let run = await theirs {
            for test in missing {
                guard let result = run.cases.first(where: { $0.testID == test.id }) else { continue }
                let answer = CustomTests.answer(from: result, run: run)
                known[test.id] = answer
                answers.keep(answer, for: CustomTests.cacheKey(question: dossier.id, language: reference.language, args: test.args))
            }
        }
        var results: [CustomTestResult] = []
        for test in cases {
            let ran = person.cases.first { $0.testID == test.id } ?? CaseResult(notRun: test)
            let answer = known[test.id] ?? .none(reference == nil ? CustomTests.noReference : "the reference solution didn't run")
            var accepted = false
            if case .answer(let expected) = answer, let actual = ran.actual, ran.status == .passed || ran.status == .wrong {
                accepted = await runner.accepts(actual, expected: expected, args: test.args, compare: dossier.compare)
            }
            results.append(CustomTests.judged(ran, answer: answer, accepted: accepted))
        }
        return results
    }
}
