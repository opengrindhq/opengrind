import Foundation
import OpenGrindCore

/// One question as the catalog publishes it (`q/<id>.json`, schema 2; docs/catalog-format.md),
/// and its conversion into the dossier the rooms run on.
///
/// The rooms were built on the dossier format (schema 1). Rather than teach every room the new
/// format, a question is converted once when it's loaded: arguments stored by name become
/// positional, class tests become the op-list form, the examples' text is rendered from their
/// arguments, and the teaching notes come from `learn.md`.
public struct CatalogQuestion: Decodable, Sendable, Hashable {
    public var id: String
    public var title: String
    public var summary: String
    public var knownAs: [String]?
    public var difficulty: Difficulty
    public var topics: Topics
    public var status: String?
    public var signature: CatalogSignature?
    public var compare: Compare?
    public var hints: [Hint]?
    public var neverReveal: [String]?
    public var related: [Related]?
    public var provenance: Provenance?
    public var statement: String?
    public var figures: [Figure]?
    public var learn: String?
    public var interview: Interview?
    public var solutions: Solutions?
    public var editorial: String?
    /// The solution's text with its figure lines, and every picture the build drew, the statement's too. Apart from editorial
    /// and figures, which an app released before them reads, so that app never shows the tags or the pictures (docs/catalog-format.md).
    public var editorialPlaced: String?
    public var placedFigures: [Figure]?
    public var tests: Tests?
    public var stub: Bool?
    /// A SQL question: the tables the candidate sees and how a result is judged. Such a question has
    /// no signature; its tests carry the dataset's INSERT statements as `args` (a string) and the expected table.
    public var sql: SQLPart?
    /// "build" for a low-level design question converted to a blueprint.
    public var domain: String?
    public var formats: [String]?
    public var build: BuildPart?
    /// A Build question's solution as a chapter, for each format it offers.
    public var chapter: BuildChapter?
    /// A Build question's dossier, which opens Interview and Learn. The page's key is `dossier`; `decode` reads it.
    public var buildDossier: BuildDossier?
    /// A Build question's solution written as a story. The page's key is `story`; `decode` reads it.
    public var buildStory: SystemDesignStory?

    /// What a blueprint adds to a page. The formats and the signature's stages are on the page itself.
    public struct BuildPart: Codable, Sendable, Hashable {
        public var scenario: BuildScenario
        public var requirements: [BuildRequirement]
        public var stages: [BuildStage]
        public var twists: [BuildTwist]
        public var design: BuildDesign
    }

    public struct SQLPart: Codable, Sendable, Hashable {
        public var schema: String
        public var columns: [String]
        public var ordered: Bool
        public var tolerance: Double?
        public var tables: [SQLSchemaTable]?
    }

    /// The rows an example puts in one table, worked out by the build.
    public typealias SQLTable = SQLRows

    public struct Topics: Codable, Sendable, Hashable {
        public var primary: String
        public var also: [String]?
        public var all: [String] { [primary] + (also ?? []) }
    }

    public struct Compare: Codable, Sendable, Hashable {
        public var mode: String
        public var tolerance: Double?
        public var checkerCode: String?
    }

    public struct Related: Codable, Sendable, Hashable {
        public var id: String
        public var relation: String
    }

    public struct Provenance: Codable, Sendable, Hashable {
        public var by: String
        public var model: String?
        public var author: String?
        public var at: String
        public var reviewer: String?
    }

    public struct Figure: Codable, Sendable, Hashable {
        public var id: String
        public var kind: String
        public var caption: String
        public var alt: String
        public var svg: String?
        /// Data kinds: the example test they draw and which of its parameters.
        public var test: String?
        public var height: String?
        public var value: String?
        public var directed: Bool?
        public var marks: [Mark]?
        /// A figure the build drew (kind `drawn`): which text places it, `statement` or `solution`, how many steps it has when it
        /// steps, and where it opens (`start` for a run).
        public var at: String?
        public var steps: Int?
        public var opens: String?

        public struct Mark: Codable, Sendable, Hashable {
            public var type: String
            public var from: Int?
            public var to: Int?
            public var at: [Int]?
            public var label: String?

            public init(type: String, from: Int? = nil, to: Int? = nil, at: [Int]? = nil, label: String? = nil) {
                self.type = type
                self.from = from
                self.to = to
                self.at = at
                self.label = label
            }
        }
    }

    /// The figures shown with the statement: all but those the solution's text places.
    public var statementFigures: [Figure] { ((figures ?? []) + (placedFigures ?? [])).filter { $0.at != "solution" } }

    /// The solution's text as its pages read it: with the lines that place its figures, when it has any.
    public var solutionText: String? { editorialPlaced ?? editorial }

    /// The figures the solution's text places, drawn by the build, as its pages show them.
    public var solutionFigures: [StatementFigure] {
        ((figures ?? []) + (placedFigures ?? [])).filter { $0.at == "solution" && $0.kind == "drawn" }.compactMap { f in
            f.svg.map { StatementFigure(id: f.id, svg: $0, caption: f.caption, alt: f.alt, drawn: true, steps: f.steps, opens: f.opens) }
        }
    }

    public struct Interview: Codable, Sendable, Hashable {
        public var clarifications: [Clarification]?
        public var followUps: [FollowUp]?
        public var timePlan: TimePlan?
        public var rubric: [RubricItem]?
        public var interviewerNotes: String?
        public var vocabulary: [String]?
    }

    public struct Solutions: Codable, Sendable, Hashable {
        public var approaches: [Approach]
        public var wrongApproaches: [Wrong]?
    }

    public struct Approach: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var name: String
        public var idea: String
        /// Missing for a SQL approach: a query has no complexity to state.
        public var time: String?
        public var space: String?
        public var optimal: Bool
        public var keyInsight: String?
        public var commonBugs: [String]?
        /// Language (`python`, `cpp`, `java`, `javascript`) to source.
        public var code: [String: String]
        /// A Build reference, in several files: language to relative path to source.
        public var files: [String: [String: String]]?
        public var tooSlowFor: [String]?
    }

    public struct Wrong: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var idea: String
        public var whyWrong: String
        public var counterexample: String
        public var say: String
        public var probe: String
        /// The wrong approach's code, as the build reads it from `wrong/`: Python for a DSA question.
        public var code: String?
    }

    public struct Tests: Codable, Sendable, Hashable {
        public var examples: [Test]
        public var hidden: [Test]
    }

    public struct Test: Codable, Sendable, Hashable {
        public var id: String
        /// By parameter name, or `{calls, inputs}` for a class.
        public var args: JSONValue
        public var expected: JSONValue
        public var explain: String?
        public var covers: [String]?
        public var note: String?
        /// A SQL example's tables with their rows.
        public var tables: [SQLTable]?
        /// A Build question's test: the stage it belongs to.
        public var stage: String?
    }

    /// Whether there is enough to practise it: a Reported question has only its identity.
    public var isPlayable: Bool {
        stub != true && (signature != nil || sql != nil) && tests != nil && solutions != nil && statement != nil
    }

    /// The question in `data`. With `hiddenTests: false` its hidden tests are left out before anything is parsed: they are
    /// nearly all of a question's bytes, and a check that reads the rest (the statement, the phrases, the figures) needn't pay for them.
    public static func decode(_ data: Data, hiddenTests: Bool = true) throws -> CatalogQuestion {
        let data = hiddenTests ? data : withoutHiddenTests(data)
        var question = try JSONValue.decode(CatalogQuestion.self, from: data)
        if question.domain == "build" {
            // A dossier this version can't read only closes Interview and Learn; Practice still opens.
            struct Probe: Decodable { var dossier: BuildDossier? }
            question.buildDossier = (try? JSONValue.decode(Probe.self, from: data))?.dossier
            // A story it can't read leaves the chapter, which says the same.
            struct StoryProbe: Decodable { var story: SystemDesignStory? }
            question.buildStory = (try? JSONValue.decode(StoryProbe.self, from: data))?.story
        }
        return question
    }

    /// `data` with its `tests.hidden` emptied, or `data` itself when it has none. A scan finds the array's bytes and parses nothing.
    static func withoutHiddenTests(_ data: Data) -> Data {
        guard let found = valueRange(at: ["tests", "hidden"], in: data) else { return data }
        var cut = Data(capacity: data.count - found.count + 2)
        cut.append(data[data.startIndex ..< data.startIndex + found.lowerBound])
        cut.append(contentsOf: [UInt8(ascii: "["), UInt8(ascii: "]")])
        cut.append(data[data.startIndex + found.upperBound ..< data.endIndex])
        return cut
    }

    /// Where the value under `keys` (one per level of objects from the root) lies in `data`, as byte offsets, a string's quotes
    /// included; nil when there is none, or the document isn't the shape a scan reads. Everything else is skipped, not parsed.
    static func valueRange(at keys: [String], in data: Data) -> Range<Int>? {
        data.withUnsafeBytes { raw in
            var scan = JSONScan(bytes: raw.bindMemory(to: UInt8.self))
            return scan.valueRange(at: keys)
        }
    }
}

/// Finds a value's bytes in a JSON document by its keys, skipping everything else without parsing it.
private struct JSONScan {
    let bytes: UnsafeBufferPointer<UInt8>
    var at = 0

    /// Where the value under `keys` (one per level of objects from the root) lies; nil when there is none, or the
    /// document isn't the shape a scan reads.
    mutating func valueRange(at keys: [String]) -> Range<Int>? {
        for key in keys {
            skipSpace()
            guard next() == UInt8(ascii: "{") else { return nil }
            while true {
                skipSpace()
                guard let name = string() else { return nil }
                skipSpace()
                guard next() == UInt8(ascii: ":") else { return nil }
                skipSpace()
                if name.elementsEqual(key.utf8) { break }
                guard skipValue() else { return nil }
                skipSpace()
                guard next() == UInt8(ascii: ",") else { return nil }
            }
        }
        let start = at
        guard skipValue() else { return nil }
        return start ..< at
    }

    private mutating func next() -> UInt8? {
        guard at < bytes.count else { return nil }
        defer { at += 1 }
        return bytes[at]
    }

    private mutating func skipSpace() {
        while at < bytes.count, bytes[at] == 0x20 || bytes[at] == 0x0A || bytes[at] == 0x0D || bytes[at] == 0x09 { at += 1 }
    }

    /// A string's bytes between its quotes, escapes as written.
    private mutating func string() -> Slice<UnsafeBufferPointer<UInt8>>? {
        guard at < bytes.count, bytes[at] == UInt8(ascii: "\"") else { return nil }
        let start = at + 1
        at = start
        while at < bytes.count {
            switch bytes[at] {
            case UInt8(ascii: "\\"): at += 2
            case UInt8(ascii: "\""):
                at += 1
                return bytes[start ..< at - 1]
            default: at += 1
            }
        }
        return nil
    }

    private mutating func skipValue() -> Bool {
        guard at < bytes.count else { return false }
        switch bytes[at] {
        case UInt8(ascii: "\""):
            return string() != nil
        case UInt8(ascii: "{"), UInt8(ascii: "["):
            var depth = 0
            while at < bytes.count {
                switch bytes[at] {
                case UInt8(ascii: "\""):
                    guard string() != nil else { return false }
                    continue
                case UInt8(ascii: "{"), UInt8(ascii: "["): depth += 1
                case UInt8(ascii: "}"), UInt8(ascii: "]"):
                    depth -= 1
                    if depth == 0 { at += 1; return true }
                default: break
                }
                at += 1
            }
            return false
        default:
            // A number, true, false or null.
            while at < bytes.count {
                switch bytes[at] {
                case UInt8(ascii: ","), UInt8(ascii: "}"), UInt8(ascii: "]"), 0x20, 0x0A, 0x0D, 0x09: return true
                default: at += 1
                }
            }
            return true
        }
    }
}

/// A function, or a class with a constructor and methods. Types are the catalog's
/// (`grid<int>`, `tree<int>`, `linked<int>` …), mapped to the runner's grammar on conversion.
public struct CatalogSignature: Codable, Sendable, Hashable {
    public var kind: String
    public var name: String
    public var params: [CatalogParam]?
    public var returns: String?
    public var constructor: [CatalogParam]?
    public var methods: [CatalogMethod]?
    public var returnsNode: Bool?
    public var returnsCopy: Bool?
}

public struct CatalogParam: Codable, Sendable, Hashable {
    public var name: String
    public var type: String
    public var mutated: Bool?
    public var passed: Bool?
    public var maxCalls: Int?
}

public struct CatalogMethod: Codable, Sendable, Hashable {
    public var name: String
    public var params: [CatalogParam]
    public var returns: String
    /// A Build method: the stage it arrives in and one sentence for the spec.
    public var stage: String?
    public var about: String?
    /// A Codebase method: the phase it arrives in.
    public var phase: String?
}

public enum CatalogConversionError: Error, LocalizedError, Sendable, Hashable {
    case notPlayable(id: String)
    case badType(String)
    case missingArgument(test: String, parameter: String)
    case badExpected(String)

    public var errorDescription: String? {
        switch self {
        case .notPlayable(let id): "\"\(id)\" is reported but has no content yet, so it can't be practiced."
        case .badType(let type): "The catalog uses a type the runner doesn't know: \(type)."
        case .missingArgument(let test, let parameter): "Test \(test) has no value for \(parameter)."
        case .badExpected(let blob): "A test's stored answer couldn't be read (\(blob))."
        }
    }
}

extension CatalogQuestion {
    /// The dossier the rooms run on.
    public func dossier() throws -> ProblemDossier {
        if let sql { return try sqlDossier(sql) }
        guard isPlayable, let signature, let tests, let solutions, let statement else {
            throw CatalogConversionError.notPlayable(id: id)
        }
        let runnerSignature = try Self.runnerSignature(signature)
        let (body, constraints) = Self.split(statement: statement)
        let order = signature.kind == "class" ? [] : (signature.params ?? []).map(\.name)

        func positional(_ test: Test) throws -> [JSONValue] {
            if signature.kind == "class" {
                return [test.args["calls"] ?? .array([]), test.args["inputs"] ?? .array([])]
            }
            return try order.map { name in
                guard let value = test.args[name] else { throw CatalogConversionError.missingArgument(test: test.id, parameter: name) }
                return value
            }
        }

        var runnerTests: [TestCase] = []
        for test in tests.examples {
            runnerTests.append(TestCase(id: test.id, args: try positional(test), expected: test.expected, category: .basic, visible: true, note: test.explain, stage: test.stage))
        }
        for test in tests.hidden {
            runnerTests.append(TestCase(
                id: test.id, args: try positional(test), expected: try Self.unpacked(test.expected), category: Self.category(test), visible: false,
                note: test.note, stage: test.stage))
        }

        let examples = tests.examples.map { test in
            Example(input: Self.exampleInput(test, signature: signature),
                    output: signature.returnsNode == true ? Self.renderNode(test.expected) : Self.exampleOutput(test.expected),
                    explanation: test.explain, stage: test.stage)
        }

        let ladder = solutions.approaches.map { approach in
            var step = SolutionStep(
                id: approach.id, name: approach.name, idea: approach.idea, timeComplexity: approach.time ?? "",
                spaceComplexity: approach.space ?? "", optimal: approach.optimal, keyInsight: approach.keyInsight ?? "",
                referencePython: approach.code["python"], commonBugs: approach.commonBugs ?? [])
            step.referenceCode = Self.referenceCode(approach)
            return step
        }
        // The interviewer says a counterexample out loud, so the spoken form is what it gets.
        let wrong = (solutions.wrongApproaches ?? []).map { w in
            WrongApproach(id: w.id, idea: w.idea, whyWrong: w.whyWrong, counterexample: w.say, probe: w.probe, referencePython: w.code,
                          test: w.counterexample)
        }

        var dossier = ProblemDossier(
            id: id, schemaVersion: 2, title: title, difficulty: difficulty, topics: topics.all.map(Self.topicWords),
            statement: body, examples: examples, constraints: constraints, signature: runnerSignature,
            compare: Self.compareMode(compare), clarifications: interview?.clarifications ?? [], solutionLadder: ladder,
            wrongApproaches: wrong, hints: hints ?? [], tests: runnerTests, followUps: interview?.followUps ?? [],
            timePlan: interview?.timePlan ?? .standard45, rubric: interview?.rubric ?? [], neverReveal: neverReveal ?? [],
            vocabulary: interview?.vocabulary ?? [], interviewerNotes: interview?.interviewerNotes ?? "",
            provenance: Self.provenanceLine(provenance))
        dossier.figures = statementFigures.compactMap { figure in
            if figure.kind == "drawn" { return figure.svg.map { StatementFigure(id: figure.id, svg: $0, caption: figure.caption, alt: figure.alt, drawn: true) } }
            var svg = figure.svg
            if svg == nil, let drawn = Self.drawn(figure, signature: signature, examples: tests.examples) {
                // A drawing the sanitiser would have to change is left out rather than shown wrong.
                let check = FigureSanitizer.sanitize(drawn)
                svg = check.problems.isEmpty && check.styleProblems.isEmpty ? drawn : nil
            }
            return svg.map { StatementFigure(id: figure.id, svg: $0, caption: figure.caption, alt: figure.alt) }
        }
        // A question with no figures.yaml gets one figure drawn from its signature and Example 1
        //, unless that would say more than the data: a technique word in it, a
        // phrase the interviewer's filter holds back, or an SVG the sanitiser has to change.
        if let build {
            dossier.build = BuildBlueprint(
                formats: (formats ?? []).compactMap(BuildFormat.init(rawValue:)), scenario: build.scenario, requirements: build.requirements,
                stages: build.stages, twists: build.twists, design: build.design,
                methodStages: Dictionary((signature.methods ?? []).compactMap { m in m.stage.map { (m.name, $0) } }, uniquingKeysWith: { first, _ in first }),
                methodNotes: Dictionary((signature.methods ?? []).compactMap { m in m.about.map { (m.name, $0) } }, uniquingKeysWith: { first, _ in first }),
                reference: solutions.approaches.first?.files ?? [:], chapter: chapter, dossier: buildDossier)
        } else if statementFigures.isEmpty, let drawn = FigureDrawing.defaultFigure(signature: signature, examples: tests.examples) {
            let clean = FigureSanitizer.sanitize(drawn.figure.svg)
            let issues = DossierInvariants.figure(drawn.figure, number: 1, in: dossier).filter { $0.severity == .error }
            // The interviewer reads the alt text aloud, so it has to pass the filter that guards what it may say.
            let filter = OutputFilter(dossier: dossier)
            let said = [drawn.figure.caption, drawn.figure.alt] + clean.text
            let leaks = said.contains { filter.leaks($0, context: OutputFilter.Context(phase: .approach)) }
            if clean.problems.isEmpty, clean.styleProblems.isEmpty, issues.isEmpty, !leaks { dossier.figures = [drawn.figure] }
        }
        dossier.editorial = Self.editorialText(editorial)
        if let learn, !learn.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty {
            dossier.teaching = Self.teaching(from: learn)
        }
        return dossier
    }

    // MARK: - Pieces of the conversion

    /// A data figure drawn as SVG in the figure classes the statement themes: `columns` here,
    /// the other kinds in `FigureDrawing`.
    static func drawn(_ figure: Figure, signature: CatalogSignature? = nil, examples: [Test]) -> String? {
        if figure.kind != "columns" { return FigureDrawing.svg(for: figure, signature: signature, examples: examples) }
        guard let name = figure.height,
              let test = examples.first(where: { $0.id == figure.test }),
              let values = test.args[name]?.arrayValue?.compactMap(\.doubleValue), !values.isEmpty
        else { return nil }
        let n = values.count
        let width = min(32.0, 288.0 / Double(n))
        let left = 200.0 - width * Double(n) / 2
        let top = 46.0, ground = 166.0
        let peak = max(values.max() ?? 1, 1)
        func y(_ v: Double) -> Double { ground - (ground - top) * v / peak }
        func x(_ i: Int) -> Double { left + width * Double(i) }
        func f(_ v: Double) -> String { String(format: "%.1f", v) }
        var water = "", label = ""
        for mark in figure.marks ?? [] where mark.type == "span" {
            guard let a = mark.from, let b = mark.to, a < n, b < n, a < b else { continue }
            let level = min(values[a], values[b])
            water += "<rect x=\"\(f(x(a) + width))\" y=\"\(f(y(level)))\" width=\"\(f(x(b) - x(a) - width))\" height=\"\(f(ground - y(level)))\"/>"
            if let text = mark.label {
                label = "<text class=\"small strong label\" x=\"\(f((x(a) + x(b) + width) / 2))\" y=\"\(f(y(level) - 8))\" text-anchor=\"middle\">\(Self.escaped(text))</text>"
            }
        }
        let bars = values.enumerated().map { i, v in
            "<rect x=\"\(f(x(i) + 2))\" y=\"\(f(y(v)))\" width=\"\(f(width - 4))\" height=\"\(f(ground - y(v)))\"/>"
        }.joined()
        let numbers = values.enumerated().map { i, v in
            "<text x=\"\(f(x(i) + width / 2))\" y=\"187\" text-anchor=\"middle\">\(v.rounded() == v ? String(Int(v)) : String(v))</text>"
        }.joined()
        return """
            <svg viewBox="0 0 400 196">
            <g class="water">\(water)</g>
            <g class="bar">\(bars)</g>
            <line class="ground" x1="\(f(left - 14))" y1="166" x2="\(f(x(n) + 14))" y2="166"/>
            <g class="mono small label3">\(numbers)</g>
            \(label)
            </svg>
            """
    }

    static func escaped(_ text: String) -> String {
        text.replacingOccurrences(of: "&", with: "&amp;").replacingOccurrences(of: "<", with: "&lt;").replacingOccurrences(of: ">", with: "&gt;")
    }

    /// `grid<int>` → `list<list<int>>`, `tree<int>` → `TreeNode`, `linked<int>` → `ListNode`.
    /// A large test's long answer that can't be hashed (decimals compared with a tolerance) is stored
    /// compressed: `{"deflate": base64 of raw DEFLATE of its JSON, "bytes": n}` (jobs/verify/runner.py).
    /// Anything else, a fingerprint included, is returned as it is.
    static func unpacked(_ value: JSONValue) throws -> JSONValue {
        guard case .object(let fields) = value, fields.count == 2, case .string(let blob)? = fields["deflate"], fields["bytes"] != nil else {
            return value
        }
        guard let packed = Data(base64Encoded: blob),
              let json = try? (packed as NSData).decompressed(using: .zlib) as Data
        else { throw CatalogConversionError.badExpected(blob.prefix(24) + "…") }
        return try JSONValue.parse(json)
    }

    static func runnerType(_ type: String) throws -> ValueType {
        let t = type.trimmingCharacters(in: .whitespaces)
        if t.hasPrefix("tree<") { return .treeNode }
        if t.hasPrefix("linked<") { return .listNode }
        if t.hasPrefix("grid<"), t.hasSuffix(">") { return .list(.list(try runnerType(String(t.dropFirst(5).dropLast())))) }
        if t.hasPrefix("list<"), t.hasSuffix(">") { return .list(try runnerType(String(t.dropFirst(5).dropLast()))) }
        do { return try ValueType.parse(t) } catch { throw CatalogConversionError.badType(type) }
    }

    static func runnerSignature(_ s: CatalogSignature) throws -> Signature {
        func params(_ list: [CatalogParam]?) throws -> [Param] {
            try (list ?? []).map { Param(name: $0.name, type: try runnerType($0.type), passed: $0.passed, maxCalls: $0.maxCalls) }
        }
        if s.kind == "class" {
            let methods = try (s.methods ?? []).map {
                DesignSignature.Method(name: $0.name, params: try params($0.params), returns: try runnerType($0.returns))
            }
            return .design(DesignSignature(className: s.name, constructor: try params(s.constructor), methods: methods))
        }
        let mutated = (s.params ?? []).firstIndex { $0.mutated == true }
        return .function(FunctionSignature(
            name: s.name, params: try params(s.params), returns: try runnerType(s.returns ?? "void"), inPlaceArgument: mutated,
            returnsNode: s.returnsNode, returnsCopy: s.returnsCopy))
    }

    static func compareMode(_ compare: Compare?) -> CompareMode {
        switch compare?.mode {
        case "unordered": .unorderedList
        case "unordered-nested": .unorderedNested
        case "float": .float(tolerance: compare?.tolerance ?? 1e-6)
        case "checker": compare?.checkerCode.map { .custom(pythonChecker: $0) } ?? .exact
        default: .exact
        }
    }

    static func category(_ test: Test) -> TestCase.Category {
        let covers = Set(test.covers ?? [])
        if covers.contains("max-size") || test.id.hasPrefix("large") { return .large }
        if covers.isSubset(of: ["typical", "random"]) { return .basic }
        return .edge
    }

    /// The statement without its `## Constraints` section, and that section's bullets.
    static func split(statement: String) -> (body: String, constraints: [String]) {
        guard let range = statement.range(of: "## Constraints") else {
            return (statement.trimmingCharacters(in: .whitespacesAndNewlines), [])
        }
        let body = String(statement[..<range.lowerBound]).trimmingCharacters(in: .whitespacesAndNewlines)
        var rest = String(statement[range.upperBound...])
        if let next = rest.range(of: "\n## ") { rest = String(rest[..<next.lowerBound]) }
        let bullets = rest.split(separator: "\n").map { $0.trimmingCharacters(in: .whitespaces) }
            .filter { $0.hasPrefix("- ") || $0.hasPrefix("* ") }
            .map { line in
                var text = String(line.dropFirst(2)).trimmingCharacters(in: .whitespaces)
                if text.hasPrefix("`"), text.hasSuffix("`"), text.count > 1, !text.dropFirst().dropLast().contains("`") {
                    text = String(text.dropFirst().dropLast())
                }
                return text
            }
        return (body, bullets)
    }

    /// "coins = [2, 5, 10], amount = 27", or the calls and inputs on two lines for a class.
    static func exampleInput(_ test: Test, signature: CatalogSignature) -> String {
        if signature.kind == "class" {
            return "\(render(test.args["calls"] ?? .array([])))\n\(render(test.args["inputs"] ?? .array([])))"
        }
        // A table (a list of lists) gets a row to a line; then every argument goes on its own line.
        let args = (signature.params ?? []).map { param -> (name: String, text: String, table: ExampleTable.Table?) in
            let value = test.args[param.name] ?? .null
            return (param.name, renderNode(value), ExampleTable.table(value))
        }
        if args.contains(where: { $0.table != nil }) {
            return args.map { ExampleTable.labelled($0.name, $0.text, table: $0.table) }.joined(separator: "\n")
        }
        return args.map { "\($0.name) = \($0.text)" }.joined(separator: ", ")
    }

    /// An expected output, as a table when it is one.
    static func exampleOutput(_ value: JSONValue) -> String {
        ExampleTable.table(value).map(ExampleTable.unlabelled) ?? render(value)
    }

    /// A value that may name a node: `"root[1]"` shows bare as root[1], and a list whose last node links
    /// back into a list as `[3, 2, 0, -4] → head[1]`. Anything else as `render` shows it.
    static func renderNode(_ value: JSONValue) -> String {
        if DossierInvariants.isNodeReference(value), let text = value.stringValue { return text }
        if case .object(let fields) = value, fields.count == 2, let values = fields["values"], let tail = fields["tailTo"],
           DossierInvariants.isNodeReference(tail), let target = tail.stringValue {
            return "\(render(values)) → \(target)"
        }
        return render(value)
    }

    /// JSON as people write it in an example: `[1, 2, 3]`, `"abc"`, `null`.
    public static func render(_ value: JSONValue) -> String {
        switch value {
        case .null: "null"
        case .bool(let b): b ? "true" : "false"
        case .int(let i): String(i)
        case .double(let d): d.rounded() == d && abs(d) < 1e15 ? String(format: "%.1f", d) : String(d)
        case .string(let s): JSONValue.string(s).compactText
        case .array(let items): "[" + items.map(render).joined(separator: ", ") + "]"
        case .object(let fields): "{" + fields.keys.sorted().map { "\(JSONValue.string($0).compactText): \(render(fields[$0]!))" }.joined(separator: ", ") + "}"
        }
    }

    /// "dynamic-programming/unbounded-knapsack" → "unbounded knapsack". The old dossiers' topics
    /// were plain words; reports and the mentor read them that way.
    static func topicWords(_ topic: String) -> String {
        let leaf = topic.split(separator: "/").last.map(String.init) ?? topic
        return leaf.replacingOccurrences(of: "-", with: " ")
    }

    static func provenanceLine(_ p: Provenance?) -> String {
        guard let p else { return "catalog" }
        let who = p.model ?? p.author ?? p.by
        return "\(p.by):\(who) \(p.at)" + (p.reviewer.map { " reviewed by \($0)" } ?? "")
    }

    /// `learn.md`'s sections, as the mentor's notes: the key insight and the questions that
    /// lead there become the intuition, the prerequisites stay a list.
    /// An approach's code by language, for the dossier's `referenceCode`; nil when it has none.
    static func referenceCode(_ approach: Approach) -> [String: String]? {
        let code = approach.code.filter { !$0.value.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
        return code.isEmpty ? nil : code
    }

    /// The page's editorial, for the dossier; nil when it has none.
    static func editorialText(_ editorial: String?) -> String? {
        guard let text = editorial?.trimmingCharacters(in: .whitespacesAndNewlines), !text.isEmpty else { return nil }
        return text
    }

    static func teaching(from learn: String) -> TeachingNotes {
        var sections: [String: String] = [:]
        var current: String?
        var lines: [String] = []
        func flush() {
            if let current { sections[current] = lines.joined(separator: "\n").trimmingCharacters(in: .whitespacesAndNewlines) }
            lines = []
        }
        for line in learn.split(separator: "\n", omittingEmptySubsequences: false) {
            if line.hasPrefix("## ") {
                flush()
                current = String(line.dropFirst(3)).trimmingCharacters(in: .whitespaces)
            } else {
                lines.append(String(line))
            }
        }
        flush()
        let intuition = ["Pattern", "Key insight", "Questions that lead there", "Traps"].compactMap { name in
            sections[name].flatMap { $0.isEmpty ? nil : "\(name): \($0)" }
        }.joined(separator: "\n\n")
        let prerequisites = (sections["Prerequisites"] ?? "").split(separator: "\n")
            .map { $0.trimmingCharacters(in: .whitespaces) }
            .filter { $0.hasPrefix("- ") }
            .map { String($0.dropFirst(2)) }
        return TeachingNotes(intuition: intuition, prerequisites: prerequisites)
    }
}
