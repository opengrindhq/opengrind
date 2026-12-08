import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Dossier schema")
struct DossierSchemaTests {
    static let schemas: [(String, JSONValue)] = [("dossier", DossierSchema.dossier), ("draft", DossierSchema.draft)]

    /// Keywords Claude structured outputs accept that the schema uses. Anything else
    /// (minLength, minimum, pattern, oneOf, …) is either rejected by the API or not needed.
    static let allowedKeywords: Set<String> = [
        "type", "properties", "required", "additionalProperties", "items", "enum", "const", "anyOf", "$ref", "$defs", "description",
    ]

    // MARK: - Structured-output rules

    @Test("follows the structured-output rules", arguments: schemas)
    func followsStructuredOutputRules(name: String, schema: JSONValue) {
        var problems: [String] = []
        Self.walk(schema, path: name, problems: &problems)
        #expect(problems.isEmpty, "\(problems.joined(separator: "\n"))")
        #expect(schema["type"] == "object")
    }

    @Test("every $ref resolves and no definition refers back to itself", arguments: schemas)
    func referencesResolveWithoutRecursion(name: String, schema: JSONValue) throws {
        let defs = try #require(schema["$defs"]?.objectValue)
        var refs: [String] = []
        Self.collectRefs(schema, into: &refs)
        for ref in refs {
            #expect(ref.hasPrefix("#/$defs/"), "\(ref) is not local")
            #expect(defs[String(ref.dropFirst(8))] != nil, "\(ref) is dangling")
        }
        // Depth-first search for a cycle through definitions.
        func reaches(_ start: String, _ target: String, _ seen: inout Set<String>) -> Bool {
            var direct: [String] = []
            Self.collectRefs(defs[start] ?? .null, into: &direct)
            for next in direct.map({ String($0.dropFirst(8)) }) {
                if next == target { return true }
                if seen.insert(next).inserted, reaches(next, target, &seen) { return true }
            }
            return false
        }
        for name in defs.keys {
            var seen: Set<String> = []
            #expect(!reaches(name, name, &seen), "definition \(name) is recursive")
        }
    }

    /// The API allows 16 union-typed parameters and 24 optional ones per request. It isn't
    /// documented whether a `$ref` used twice counts twice, so both readings must fit.
    @Test("union and optional counts fit the API limits", arguments: schemas)
    func complexityLimits(name: String, schema: JSONValue) {
        var optional = 0
        var unionsInDocument = 0
        Self.visit(schema) { node in
            if node["anyOf"] != nil { unionsInDocument += 1 }
            if node["type"] == "object" {
                optional += (node["properties"]?.objectValue?.count ?? 0) - (node["required"]?.arrayValue?.count ?? 0)
            }
        }
        let unionsExpanded = Self.expandedUnionCount(schema, root: schema)
        #expect(optional == 0)
        #expect(unionsInDocument <= 16, "\(unionsInDocument) anyOf nodes in the document")
        #expect(unionsExpanded <= 16, "\(unionsExpanded) anyOf nodes with references expanded")
    }

    @Test("enumerated value types parse and print back unchanged")
    func enumeratedTypesParse() throws {
        for text in DossierSchema.returnTypes {
            let type = try ValueType.parse(text)
            #expect(type.description == text)
        }
        #expect(DossierSchema.returnTypes.contains("void"))
        #expect(!DossierSchema.parameterTypes.contains("void"))
        #expect(DossierSchema.parameterTypes.contains("list<list<int>>"))
        #expect(DossierSchema.parameterTypes.contains("list<TreeNode>"))
    }

    // MARK: - Schema ⇄ Codable

    @Test("a draft is schema-valid once canonicalised and decodes into a DossierDraft")
    func generatedDraftDecodes() throws {
        let value = try JSONValue.parse(Fixtures.generatedTallyJSON)
        var strict = SchemaValidator(root: DossierSchema.draft)
        strict.missingNullableIsNull = false

        // Claude may return "Easy" for the enum value "easy"; that is the only violation.
        let raw = strict.validate(value)
        #expect(raw.map(\.path) == ["dossier.difficulty"])
        #expect(strict.validate(strict.canonicalized(value)).isEmpty)

        let draft = try DossierJSON.decodeDraft(JSONEncoder().encode(strict.canonicalized(value)))
        let dossier = draft.dossier
        #expect(dossier.difficulty == .easy)
        #expect(dossier.compare == .exact)
        guard case .design(let design) = dossier.signature else {
            Issue.record("expected a design signature")
            return
        }
        #expect(design.className == "Tally")
        #expect(design.methods.map(\.returns) == [.void, .int])
        #expect(dossier.examples[0].explanation == nil)
        #expect(dossier.examples[1].explanation == "Nothing was added.")
        #expect(dossier.solutionLadder[1].referencePython == nil)
        #expect(dossier.tests[0].expected == [nil, nil, nil, 2])
        #expect(dossier.tests[1].category == .edge)
        #expect(dossier.timePlan == .standard45)
        #expect(draft.largeTests.map(\.id) == ["many-adds"])
        // Learn's teaching fields.
        #expect(dossier.teaching?.intuition == "Store every value, then count on demand.")
        #expect(dossier.teaching?.prerequisites == ["hash maps"])
    }

    @Test("encoded dossiers validate against the schema and decode back unchanged", arguments: [Fixtures.closestPair, Fixtures.tally])
    func encodedDossiersRoundTrip(dossier: ProblemDossier) throws {
        let data = try JSONEncoder().encode(dossier)
        let value = try JSONValue.parse(String(decoding: data, as: UTF8.self))
        let violations = SchemaValidator(root: DossierSchema.dossier).validate(value)
        #expect(violations.isEmpty, "\(violations)")
        #expect(try JSONDecoder().decode(ProblemDossier.self, from: data) == dossier)
    }

    @Test("a full draft validates against the draft schema")
    func draftValidates() throws {
        let value = try JSONValue.parse(DossierJSON.compact(Fixtures.closestPairDraft))
        #expect(SchemaValidator(root: DossierSchema.draft).validate(value).isEmpty)
    }

    @Test("every compare mode and signature shape fits the schema", arguments: [
        CompareMode.exact, .unorderedList, .unorderedNested, .float(tolerance: 1e-6), .custom(pythonChecker: "def check(args, expected, actual):\n    return True"),
    ])
    func compareModesValidate(mode: CompareMode) throws {
        var dossier = Fixtures.closestPair
        dossier.compare = mode
        dossier.signature = .function(FunctionSignature(name: "f", params: [Param(name: "a", type: .list(.list(.char)))], returns: .void, inPlaceArgument: 0))
        let data = try JSONEncoder().encode(dossier)
        let value = try JSONValue.parse(String(decoding: data, as: UTF8.self))
        #expect(SchemaValidator(root: DossierSchema.dossier).validate(value).isEmpty)
        #expect(try JSONDecoder().decode(ProblemDossier.self, from: data).compare == mode)
    }

    @Test("test values may nest three arrays deep, not four")
    func testValueDepth() {
        let schema: JSONValue = ["$defs": DossierSchema.draft["$defs"]!, "$ref": "#/$defs/jsonValue3"]
        let validator = SchemaValidator(root: schema)
        #expect(validator.validate([[[1, "a", nil, true, 2.5]]]).isEmpty)
        #expect(!validator.validate([[[[1]]]]).isEmpty)
    }

    // MARK: - Validator behaviour

    @Test("violations name the path")
    func violationsNamePath() throws {
        guard case .object(var root) = try JSONValue.parse(Fixtures.generatedTallyJSON),
              case .object(var dossier) = root["dossier"],
              case .array(var tests) = dossier["tests"],
              case .object(var first) = tests[0]
        else { Issue.record("fixture shape changed"); return }
        first["args"] = "oops"
        first["surprise"] = true
        tests[0] = .object(first)
        dossier["tests"] = .array(tests)
        root["dossier"] = .object(dossier)

        let paths = SchemaValidator(root: DossierSchema.draft).validate(.object(root)).map(\.path)
        #expect(paths.contains("dossier.tests[0].args"))
        #expect(paths.contains("dossier.tests[0].surprise"))
    }

    @Test("enum and const casing is repaired, other strings are left alone")
    func canonicalisesCasing() {
        let schema: JSONValue = [
            "type": "object", "additionalProperties": false, "required": ["kind", "mode", "name"],
            "properties": ["kind": ["type": "string", "const": "function"], "mode": ["type": "string", "enum": ["unorderedList", "exact"]],
                           "name": ["type": "string"]],
        ]
        let fixed = SchemaValidator(root: schema).canonicalized(["kind": "Function", "mode": "UnorderedList", "name": "Keep Me"])
        #expect(fixed == ["kind": "function", "mode": "unorderedList", "name": "Keep Me"])
    }

    // MARK: - Helpers

    private static func walk(_ node: JSONValue, path: String, problems: inout [String]) {
        guard let fields = node.objectValue else {
            problems.append("\(path): a schema must be an object")
            return
        }
        for key in fields.keys where !allowedKeywords.contains(key) {
            problems.append("\(path): keyword \(key) is not allowed")
        }
        if fields["type"] == "object" {
            if fields["additionalProperties"] != false { problems.append("\(path): additionalProperties must be false") }
            let properties = Set(fields["properties"]?.objectValue?.keys.map { $0 } ?? [])
            let required = Set(fields["required"]?.arrayValue?.compactMap(\.stringValue) ?? [])
            if properties != required { problems.append("\(path): required \(required.sorted()) != properties \(properties.sorted())") }
        }
        if let values = fields["enum"]?.arrayValue, values.contains(where: { $0.arrayValue != nil || $0.objectValue != nil }) {
            problems.append("\(path): enum values must be scalars")
        }
        for (name, child) in fields["properties"]?.objectValue ?? [:] { walk(child, path: "\(path).\(name)", problems: &problems) }
        for (name, child) in fields["$defs"]?.objectValue ?? [:] { walk(child, path: "\(path).$defs.\(name)", problems: &problems) }
        if let items = fields["items"] { walk(items, path: "\(path)[]", problems: &problems) }
        for (index, branch) in (fields["anyOf"]?.arrayValue ?? []).enumerated() { walk(branch, path: "\(path)|\(index)", problems: &problems) }
    }

    private static func visit(_ node: JSONValue, _ body: (JSONValue) -> Void) {
        guard let fields = node.objectValue else { return }
        body(node)
        for child in fields["properties"]?.objectValue?.values.map({ $0 }) ?? [] { visit(child, body) }
        for child in fields["$defs"]?.objectValue?.values.map({ $0 }) ?? [] { visit(child, body) }
        if let items = fields["items"] { visit(items, body) }
        for branch in fields["anyOf"]?.arrayValue ?? [] { visit(branch, body) }
    }

    private static func collectRefs(_ node: JSONValue, into refs: inout [String]) {
        switch node {
        case .object(let fields):
            if let ref = fields["$ref"]?.stringValue { refs.append(ref) }
            for value in fields.values { collectRefs(value, into: &refs) }
        case .array(let items):
            for item in items { collectRefs(item, into: &refs) }
        default:
            break
        }
    }

    /// Union nodes reachable from the root, counting a definition again each time a
    /// reference to it is followed.
    private static func expandedUnionCount(_ node: JSONValue, root: JSONValue) -> Int {
        guard let fields = node.objectValue else { return 0 }
        if let ref = fields["$ref"]?.stringValue, let target = root["$defs"]?[String(ref.dropFirst(8))] {
            return expandedUnionCount(target, root: root)
        }
        var count = fields["anyOf"] == nil ? 0 : 1
        for child in fields["properties"]?.objectValue?.values.map({ $0 }) ?? [] { count += expandedUnionCount(child, root: root) }
        if let items = fields["items"] { count += expandedUnionCount(items, root: root) }
        for branch in fields["anyOf"]?.arrayValue ?? [] { count += expandedUnionCount(branch, root: root) }
        return count
    }
}
