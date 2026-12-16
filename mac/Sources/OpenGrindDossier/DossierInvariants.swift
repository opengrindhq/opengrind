import Foundation
import OpenGrindCore

/// Checks that need no code to run: identifiers, test shapes, counts, the hint ladder, the
/// time plan, and that nothing the candidate sees gives the insight away. The verifier runs
/// them on its output; the library tests run them on every bundled dossier.
public enum DossierInvariants {
    public typealias Issue = VerificationReport.Issue

    /// Reference length the time plan is written for (see `TimePlan`).
    public static let referenceMinutes: Double = 45

    public static func check(_ dossier: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        issues += identity(dossier)
        // A SQL question has a placeholder signature and a task of its own; its reference and expected tables were
        // computed by the verifier, so what is left to check here is the shape of its tests.
        if dossier.sql != nil {
            issues += sqlTests(dossier)
        } else {
            issues += signature(dossier.signature)
            issues += compareMode(dossier)
            issues += tests(dossier)
        }
        issues += content(dossier)
        issues += hints(dossier.hints)
        issues += timePlan(dossier.timePlan)
        issues += leaks(dossier)
        issues += figures(dossier)
        return issues
    }

    // MARK: - Identity and ids

    private static func identity(_ d: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        if !isSlug(d.id) {
            issues.append(Issue(.error, .invalidID, subject: "id", "\"\(d.id)\" is not a kebab-case slug (it names the file)"))
        }
        if d.title.trimmed.isEmpty || d.statement.trimmed.isEmpty {
            issues.append(Issue(.error, .statement, "title and statement must not be empty"))
        }
        for (kind, ids) in [("test", d.tests.map(\.id)), ("solution", d.solutionLadder.map(\.id)), ("wrong approach", d.wrongApproaches.map(\.id))] {
            for id in duplicates(ids) {
                issues.append(Issue(.error, .duplicateID, subject: id, "more than one \(kind) has the id \"\(id)\""))
            }
            for id in ids where id.trimmed.isEmpty {
                issues.append(Issue(.error, .invalidID, "a \(kind) has an empty id\(id.isEmpty ? "" : ": \"\(id)\"")"))
            }
        }
        return issues
    }

    static func isSlug(_ text: String) -> Bool {
        text.wholeMatch(of: /[a-z0-9]+(-[a-z0-9]+)*/) != nil
    }

    // MARK: - Signature

    private static func signature(_ signature: Signature) -> [Issue] {
        switch signature {
        case .function(let f):
            var issues = identifier(f.name, role: "function name", snakeCase: true)
            issues += parameters(f.params, owner: f.name)
            if let index = f.inPlaceArgument, !f.params.indices.contains(index) {
                issues.append(Issue(.error, .invalidSignature, subject: f.name, "inPlaceArgument \(index) is not a parameter index"))
            }
            return issues
        case .design(let d):
            var issues: [Issue] = []
            if d.className.wholeMatch(of: /[A-Z][A-Za-z0-9]*/) == nil {
                issues.append(Issue(.error, .invalidIdentifier, subject: d.className, "class name must be PascalCase"))
            }
            if d.methods.isEmpty {
                issues.append(Issue(.error, .invalidSignature, subject: d.className, "a design problem needs at least one method"))
            }
            issues += parameters(d.constructor, owner: "\(d.className) constructor")
            for method in d.methods {
                issues += identifier(method.name, role: "method name", snakeCase: true)
                issues += parameters(method.params, owner: method.name)
            }
            for name in duplicates(d.methods.map(\.name)) {
                issues.append(Issue(.error, .invalidSignature, subject: name, "method \"\(name)\" is declared twice"))
            }
            return issues
        }
    }

    private static func parameters(_ params: [Param], owner: String) -> [Issue] {
        var issues = params.flatMap { identifier($0.name, role: "parameter of \(owner)", snakeCase: false) }
        for param in params where param.type == .void {
            issues.append(Issue(.error, .invalidSignature, subject: param.name, "parameter of \(owner) can't be void"))
        }
        for name in duplicates(params.map(\.name)) {
            issues.append(Issue(.error, .invalidSignature, subject: name, "parameter \"\(name)\" of \(owner) is declared twice"))
        }
        return issues
    }

    private static func identifier(_ name: String, role: String, snakeCase: Bool) -> [Issue] {
        if snakeCase ? name.wholeMatch(of: /[a-z][a-z0-9_]*/) == nil : name.wholeMatch(of: /[A-Za-z_][A-Za-z0-9_]*/) == nil {
            return [Issue(.error, .invalidIdentifier, subject: name, "\(role) must be \(snakeCase ? "snake_case" : "an identifier")")]
        }
        if reservedWords.contains(name) {
            return [Issue(.error, .reservedWord, subject: name, "\(role) is a reserved word in one of the harness languages")]
        }
        return []
    }

    /// Words that can't name a function, method or parameter in Python, Java, C++ or
    /// JavaScript, because every language's harness is generated from the same signature.
    static let reservedWords: Set<String> = [
        // Python
        "False", "None", "True", "and", "as", "assert", "async", "await", "break", "class", "continue", "def",
        "del", "elif", "else", "except", "finally", "for", "from", "global", "if", "import", "in", "is",
        "lambda", "nonlocal", "not", "or", "pass", "raise", "return", "try", "while", "with", "yield",
        // Java
        "abstract", "boolean", "byte", "case", "catch", "char", "const", "default", "do", "double", "enum",
        "extends", "final", "float", "goto", "implements", "instanceof", "int", "interface", "long", "native",
        "new", "package", "private", "protected", "public", "short", "static", "strictfp", "super", "switch",
        "synchronized", "this", "throw", "throws", "transient", "void", "volatile",
        // C++
        "auto", "bool", "delete", "explicit", "friend", "inline", "mutable", "namespace", "operator",
        "register", "signed", "sizeof", "struct", "template", "typedef", "typename", "union", "unsigned",
        "using", "virtual",
        // JavaScript
        "arguments", "eval", "function", "let", "typeof", "undefined", "var",
    ]

    // MARK: - Compare mode

    private static func compareMode(_ d: ProblemDossier) -> [Issue] {
        let answerType: ValueType? = {
            guard case .function(let f) = d.signature else { return nil }
            if let index = f.inPlaceArgument, f.params.indices.contains(index) { return f.params[index].type }
            return f.returns
        }()
        switch d.compare {
        case .float(let tolerance) where !(tolerance > 0 && tolerance.isFinite):
            return [Issue(.error, .compareMode, "float tolerance must be a positive number")]
        case .custom(let checker) where !checker.contains("def check("):
            return [Issue(.error, .compareMode, "a custom checker must define check(args, expected, actual)")]
        case .unorderedList:
            if let type = answerType, case .list = type { return [] }
            return answerType == nil ? [] : [Issue(.warning, .compareMode, "unorderedList on a non-list answer")]
        case .unorderedNested:
            if let type = answerType, case .list(.list) = type { return [] }
            return answerType == nil ? [] : [Issue(.warning, .compareMode, "unorderedNested needs a list of lists")]
        default:
            return []
        }
    }

    // MARK: - Tests

    /// A SQL question's tests: each is one dataset (the INSERT statements, as text) and the table it must give.
    private static func sqlTests(_ d: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        for test in d.tests {
            guard test.args.count == 1, test.args[0].stringValue != nil else {
                issues.append(Issue(.error, .malformedTest, subject: test.id, "a SQL test is one argument, the dataset's INSERT statements"))
                continue
            }
            guard case .object(let table) = test.expected, table["columns"]?.arrayValue != nil, table["rows"]?.arrayValue != nil else {
                issues.append(Issue(.error, .malformedTest, subject: test.id, "a SQL test's expected value is {\"columns\": […], \"rows\": […]}"))
                continue
            }
        }
        let visible = d.tests.filter(\.visible).count
        if visible < 1 {
            issues.append(Issue(.error, .visibleTests, "needs at least 1 visible test (the example)"))
        }
        if d.examples.isEmpty {
            issues.append(Issue(.error, .examples, "the statement needs at least one example"))
        } else if d.examples.count != visible {
            issues.append(Issue(.warning, .examples, "\(d.examples.count) examples but \(visible) visible tests; each example should be a visible test"))
        }
        if d.tests.count - visible < 6 {
            issues.append(Issue(.warning, .testCount, "only \(d.tests.count - visible) hidden datasets; aim for 6 or more"))
        }
        return issues
    }

    private static func tests(_ d: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        for test in d.tests {
            if let problem = malformation(of: test, signature: d.signature) {
                issues.append(Issue(.error, .malformedTest, subject: test.id, problem))
            } else if !d.compare.isCustom, let problem = expectedMismatch(of: test, signature: d.signature) {
                issues.append(Issue(.warning, .malformedTest, subject: test.id, problem))
            }
        }
        let visible = d.tests.filter(\.visible).count
        if visible < 2 {
            issues.append(Issue(.error, .visibleTests, "needs at least 2 visible tests (the examples), has \(visible)"))
        }
        if d.examples.isEmpty {
            issues.append(Issue(.error, .examples, "the statement needs at least one example"))
        } else if d.examples.count != visible {
            issues.append(Issue(.warning, .examples, "\(d.examples.count) examples but \(visible) visible tests; each example should be a visible test"))
        }
        if d.tests.count < 15 {
            issues.append(Issue(.warning, .testCount, "only \(d.tests.count) tests; aim for 15 or more"))
        }
        return issues
    }

    /// Why `test` can't be run against `signature`, or nil if its arguments fit.
    public static func malformation(of test: TestCase, signature: Signature) -> String? {
        switch signature {
        case .function(let f):
            guard test.args.count == f.params.count else {
                return "expects \(f.params.count) arguments, has \(test.args.count)"
            }
            for (param, arg) in zip(f.params, test.args) where !matches(arg, param.type) {
                return "argument \(param.name) should be \(param.type), got \(preview(arg))"
            }
            return nil
        case .design(let d):
            guard test.args.count == 2, let ops = test.args[0].arrayValue?.compactMap(\.stringValue),
                  ops.count == test.args[0].arrayValue?.count, let opArgs = test.args[1].arrayValue
            else { return "design tests need args = [ops, opArgs]" }
            guard !ops.isEmpty, ops.count == opArgs.count else { return "ops and opArgs must be non-empty and the same length" }
            guard ops[0] == d.className else { return "the first op must be the constructor \(d.className), got \(ops[0])" }
            for (index, (op, rawArgs)) in zip(ops, opArgs).enumerated() {
                guard let args = rawArgs.arrayValue else { return "opArgs[\(index)] must be an array" }
                let params: [Param]
                if index == 0 || op == d.className {
                    params = d.constructor
                } else if let method = d.methods.first(where: { $0.name == op }) {
                    params = method.params
                } else {
                    return "op \(index) calls unknown method \(op)"
                }
                guard args.count == params.count else { return "op \(index) (\(op)) takes \(params.count) arguments, has \(args.count)" }
                for (param, arg) in zip(params, args) where !matches(arg, param.type) && !isEarlierCall(arg, before: index) {
                    return "op \(index) (\(op)) argument \(param.name) should be \(param.type), got \(preview(arg))"
                }
            }
            return nil
        }
    }

    /// `{"from": k}`: the output of the earlier call k, handed to a later one (a codec's text).
    private static func isEarlierCall(_ value: JSONValue, before index: Int) -> Bool {
        guard case .object(let fields) = value, fields.count == 1, let call = fields["from"]?.intValue else { return false }
        return call >= 0 && call < Int64(index)
    }

    /// A well-formed test whose expected value has the wrong shape for the answer type.
    static func expectedMismatch(of test: TestCase, signature: Signature) -> String? {
        switch signature {
        case .function(let f):
            let type = f.inPlaceArgument.flatMap { f.params.indices.contains($0) ? f.params[$0].type : nil } ?? f.returns
            return matches(test.expected, type) ? nil : "expected value should be \(type), got \(preview(test.expected))"
        case .design(let d):
            guard let ops = test.args.first?.arrayValue?.compactMap(\.stringValue), let expected = test.expected.arrayValue,
                  expected.count == ops.count
            else { return "expected should be an array with one entry per op" }
            if expected.first != .null { return "expected[0] (the constructor) should be null" }
            for (index, op) in ops.enumerated().dropFirst() {
                guard let method = d.methods.first(where: { $0.name == op }) else { continue }
                if !matches(expected[index], method.returns) {
                    return "expected[\(index)] (\(op)) should be \(method.returns), got \(preview(expected[index]))"
                }
            }
            return nil
        }
    }

    /// Whether `value` is the JSON form of `type`. An empty list or tree may be written as null.
    public static func matches(_ value: JSONValue, _ type: ValueType) -> Bool {
        switch type {
        case .int, .long: return value.intValue != nil && value.boolValue == nil
        case .double: return value.doubleValue != nil
        case .bool: return value.boolValue != nil
        case .string: return value.stringValue != nil
        case .char: return value.stringValue?.count == 1
        case .void: return value == .null
        case .list(let element): return value.arrayValue?.allSatisfy { matches($0, element) } ?? false
        case .listNode:
            if case .object(let fields) = value, let values = fields["values"] { return matches(values, type) && isNodeReference(fields["tailTo"]) }
            return value == .null || isNodeReference(value) || (value.arrayValue?.allSatisfy { isScalar($0) && $0 != .null } ?? false)
        case .treeNode: return value == .null || isNodeReference(value) || (value.arrayValue?.allSatisfy(isScalar) ?? false)
        // Each kind's shape is checked by the harnesses, which build it.
        case .kind: return true
        }
    }

    /// `"root[3]"`: the node at position 3 of the argument `root`.
    public static func isNodeReference(_ value: JSONValue?) -> Bool {
        guard let text = value?.stringValue else { return false }
        return text.wholeMatch(of: /[A-Za-z_][A-Za-z0-9_]*\[[0-9]+\]/) != nil
    }

    private static func isScalar(_ value: JSONValue) -> Bool { value.arrayValue == nil && value.objectValue == nil }

    // MARK: - Content

    private static func content(_ d: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        if !(6...10).contains(d.clarifications.count) {
            issues.append(Issue(.warning, .clarifications, "\(d.clarifications.count) clarifications; aim for 6–10"))
        }
        if d.solutionLadder.isEmpty {
            issues.append(Issue(.error, .solutionLadder, "the solution ladder is empty"))
        } else if !d.solutionLadder.contains(where: \.optimal) {
            issues.append(Issue(.error, .solutionLadder, "no step of the solution ladder is marked optimal"))
        } else if d.sql == nil, !d.solutionLadder.contains(where: { $0.optimal && $0.referencePython != nil }) {
            issues.append(Issue(.error, .noOptimalReference, "no optimal step has a Python reference, so nothing can verify the tests"))
        }
        if d.solutionLadder.count == 1 {
            issues.append(Issue(.warning, .solutionLadder, "only one step; the ladder should start from the brute force"))
        }
        if d.wrongApproaches.isEmpty {
            issues.append(Issue(.warning, .wrongApproaches, "no wrong approaches; the interviewer has nothing to probe with"))
        }
        let dimensions = d.rubric.map(\.dimension)
        let missing = RubricDimension.dimensions(for: .coding).filter { !dimensions.contains($0) }
        if !missing.isEmpty {
            issues.append(Issue(.warning, .rubric, "rubric is missing \(missing.map(\.rawValue).joined(separator: ", "))"))
        }
        for dimension in duplicates(dimensions.map(\.rawValue)) {
            issues.append(Issue(.warning, .rubric, subject: dimension, "rubric lists \(dimension) twice"))
        }
        if d.neverReveal.filter({ !$0.trimmed.isEmpty }).isEmpty {
            issues.append(Issue(.warning, .neverReveal, "neverReveal is empty, so the output filter can't stop leaks"))
        }
        if d.vocabulary.isEmpty {
            issues.append(Issue(.warning, .vocabulary, "vocabulary is empty"))
        }
        if d.followUps.isEmpty {
            issues.append(Issue(.warning, .followUps, "no follow-up questions"))
        }
        return issues
    }

    private static func hints(_ hints: [Hint]) -> [Issue] {
        guard let first = hints.first else { return [Issue(.error, .hints, "the hint ladder is empty")] }
        var issues: [Issue] = []
        if zip(hints, hints.dropFirst()).contains(where: { $0.level >= $1.level }) {
            issues.append(Issue(.error, .hints, "hint levels must strictly increase, got \(hints.map(\.level))"))
        } else if first.level != 1 {
            issues.append(Issue(.warning, .hints, "the first hint should be level 1"))
        }
        if !(3...4).contains(hints.count) {
            issues.append(Issue(.warning, .hints, "\(hints.count) hints; aim for 3–4"))
        }
        return issues
    }

    private static func timePlan(_ plan: TimePlan) -> [Issue] {
        let phases: [(String, Double)] = [
            ("intro", plan.intro), ("clarify", plan.clarify), ("approach", plan.approach), ("coding", plan.coding),
            ("testing", plan.testing), ("followUps", plan.followUps), ("wrapUp", plan.wrapUp),
        ]
        if phases.contains(where: { !$0.1.isFinite || $0.1 < 0 }) || plan.total <= 0 {
            return [Issue(.error, .timePlan, "every phase needs a non-negative number of minutes and the total must be positive")]
        }
        var issues: [Issue] = []
        if abs(plan.total - referenceMinutes) > 0.5 {
            issues.append(Issue(.warning, .timePlan, "phases add up to \(plan.total) minutes, not \(Int(referenceMinutes))"))
        }
        if plan.coding < 0.25 * plan.total {
            issues.append(Issue(.warning, .timePlan, "coding gets less than a quarter of the interview"))
        }
        for (name, minutes) in phases.prefix(5) where minutes == 0 {
            issues.append(Issue(.warning, .timePlan, subject: name, "the \(name) phase has no time"))
        }
        return issues
    }

    // MARK: - Leaks

    private static func leaks(_ d: ProblemDossier) -> [Issue] {
        let phrases = d.neverReveal.map(\.trimmed).filter { !$0.isEmpty }
        guard !phrases.isEmpty else { return [] }
        let candidateFacing: [(String, String)] = [("statement", d.statement)]
            + d.examples.enumerated().map { ("example \($0 + 1)", [$1.input, $1.output, $1.explanation ?? ""].joined(separator: "\n")) }
            + d.constraints.map { ("constraints", $0) }
        var issues: [Issue] = []
        for phrase in phrases {
            if let place = candidateFacing.first(where: { contains($0.1, phrase: phrase) })?.0 {
                issues.append(Issue(.error, .revealsInsight, subject: phrase, "the \(place) contains the neverReveal phrase"))
            }
            if d.clarifications.contains(where: { $0.volunteer && contains($0.answer, phrase: phrase) }) {
                issues.append(Issue(.warning, .revealsInsight, subject: phrase, "a volunteered clarification says the neverReveal phrase"))
            }
        }
        return issues
    }

    // MARK: - Figures

    /// At most this many figures: one usually says it, two can show a second example.
    public static let maxFigures = 3

    /// Words that name a technique or a data structure. A figure shows the input and what the
    /// question asks, never how to get the answer, so its
    /// caption, alt text and drawn labels must not say these, unless the problem itself does
    /// (its title or statement), when saying it again gives nothing away.
    public static let figureTechniqueWords = [
        "heap", "min-heap", "max-heap", "priority queue", "stack", "monotonic", "pointer", "pointers",
        "prefix", "suffix", "running max", "running min", "running maximum", "running minimum", "max so far",
        "min so far", "left max", "right max", "dynamic programming", "dp", "memo", "memoize", "table",
        "greedy", "sliding window", "binary search", "bfs", "dfs", "breadth first", "depth first", "queue",
        "knapsack", "recursion", "backtracking", "sorted", "hash map", "hash set", "tree", "graph",
    ]

    private static func figures(_ d: ProblemDossier) -> [Issue] {
        let figures = d.statementFigures
        guard !figures.isEmpty else { return [] }
        var issues: [Issue] = []
        if figures.count > maxFigures {
            issues.append(Issue(.warning, .figure, "\(figures.count) figures; \(maxFigures) at most, or the statement turns into a slide deck"))
        }
        for id in duplicates(figures.map(\.id)) {
            issues.append(Issue(.error, .duplicateID, subject: id, "more than one figure has the id \"\(id)\""))
        }
        for (index, figure) in figures.enumerated() {
            issues += self.figure(figure, number: index + 1, in: d)
        }
        return issues
    }

    /// What is wrong with one figure of `d`: an unsafe or unthemed SVG, missing words, or
    /// text that gives the approach away. The verifier drops a figure with an error here.
    public static func figure(_ figure: StatementFigure, number: Int, in d: ProblemDossier) -> [Issue] {
        var issues: [Issue] = []
        let phrases = d.neverReveal.map(\.trimmed).filter { !$0.isEmpty }
        let problemText = d.title + "\n" + d.statement
        let subject = figure.id.trimmed.isEmpty ? "figure \(number)" : figure.id
        if !isSlug(figure.id) {
            issues.append(Issue(.error, .invalidID, subject: subject, "a figure's id must be a kebab-case slug"))
        }
        // A figure the catalog's build drew is shown as built (StatementFigure.drawn): no figure classes to keep to.
        let result = figure.drawn ? FigureSanitizer.Result(clean: figure.svg, problems: [], text: [], styleProblems: []) : FigureSanitizer.sanitize(figure.svg)
        for problem in result.problems {
            issues.append(Issue(.error, .unsafeFigure, subject: subject, "the SVG \(problem)"))
        }
        for problem in result.styleProblems {
            issues.append(Issue(.warning, .figure, subject: subject, "\(problem), so it draws in black on both appearances"))
        }
        if figure.caption.trimmed.isEmpty {
            issues.append(Issue(.warning, .figure, subject: subject, "the figure has no caption"))
        }
        if figure.alt.trimmed.isEmpty {
            issues.append(Issue(.error, .figure, subject: subject, "the figure has no alt text, so VoiceOver and the interviewer can't tell what it shows"))
        }
        let texts: [(String, String)] = [("caption", figure.caption), ("alt text", figure.alt)]
            + result.text.map { ("drawn text", $0) }
        for phrase in phrases {
            if let place = texts.first(where: { contains($0.1, phrase: phrase) })?.0 {
                issues.append(Issue(.error, .revealsInsight, subject: subject, "the figure's \(place) says the neverReveal phrase \"\(phrase)\""))
            }
        }
        for word in figureTechniqueWords where !contains(problemText, phrase: word) {
            if let place = texts.first(where: { contains($0.1, phrase: word) })?.0 {
                issues.append(Issue(.error, .revealsInsight, subject: subject,
                                    "the figure's \(place) says \"\(word)\": a figure shows the input and the question, never the technique"))
            }
        }
        return issues
    }

    /// Case- and whitespace-insensitive phrase match on word boundaries, so "heap" doesn't
    /// match "cheap".
    static func contains(_ text: String, phrase: String) -> Bool {
        let haystack = normalized(text)
        let needle = normalized(phrase)
        guard !needle.isEmpty else { return false }
        var searchRange = haystack.startIndex..<haystack.endIndex
        while let range = haystack.range(of: needle, range: searchRange) {
            let before = range.lowerBound > haystack.startIndex ? haystack[haystack.index(before: range.lowerBound)] : " "
            let after = range.upperBound < haystack.endIndex ? haystack[range.upperBound] : " "
            if !before.isLetter && !before.isNumber && !after.isLetter && !after.isNumber { return true }
            searchRange = haystack.index(after: range.lowerBound)..<haystack.endIndex
        }
        return false
    }

    private static func normalized(_ text: String) -> String {
        text.lowercased().split(whereSeparator: \.isWhitespace).joined(separator: " ")
    }

    // MARK: - Helpers

    private static func duplicates(_ values: [String]) -> [String] {
        var seen: Set<String> = []
        var reported: Set<String> = []
        var result: [String] = []
        for value in values where !seen.insert(value).inserted && reported.insert(value).inserted {
            result.append(value)
        }
        return result
    }

    static func preview(_ value: JSONValue) -> String {
        let text = value.compactText
        return text.count > 40 ? String(text.prefix(37)) + "..." : text
    }
}

extension CompareMode {
    var isCustom: Bool { if case .custom = self { true } else { false } }
}

extension String {
    var trimmed: String { trimmingCharacters(in: .whitespacesAndNewlines) }
}
