import Foundation
import OpenGrindCore

/// JSON Schemas for Claude structured outputs (`output_config.format`).
///
/// Claude's grammar compiler accepts a subset of JSON Schema: every object needs
/// `additionalProperties: false`; there are no numeric or string length constraints and
/// no recursion; at most 24 optional properties and 16 union-typed (`anyOf`) properties
/// per request. So every property is listed in `required`, optional fields are
/// `anyOf [T, null]`, and arbitrary JSON test values are unrolled to a fixed depth
/// instead of a recursive definition. The schemas decode into `ProblemDossier` and
/// `DossierDraft` through their normal `Codable` conformances; the tests walk both
/// schemas to enforce the rules. See docs/mac/modules/dossier.md § Schema.
public enum DossierSchema {
    /// Schema of a single `ProblemDossier`.
    public static let dossier: JSONValue = root(dossierObject)

    /// Schema of the generator's output, a `DossierDraft`.
    public static let draft: JSONValue = root(
        object([
            ("dossier", dossierObject),
            ("largeTests", array(largeTestObject)),
            ("wrongApproachChecks", array(wrongApproachCheckObject)),
        ])
    )

    /// Every type string the generator may use for a parameter. The type grammar is
    /// recursive (`list<T>`), which the schema can't express, so the useful finite part of
    /// it is enumerated: an enum also guarantees the string parses.
    public static let parameterTypes: [String] = {
        let scalars = ["int", "long", "double", "bool", "string", "char"]
        let nodes = ["ListNode", "TreeNode"]
        return scalars + nodes + (scalars + nodes).map { "list<\($0)>" } + scalars.map { "list<list<\($0)>>" }
    }()

    /// Parameter types plus `void`.
    public static let returnTypes: [String] = parameterTypes + ["void"]

    /// Depth of nested arrays a test value may have (`[[["a"]]]` is depth 3). Enough for
    /// `list<list<T>>` arguments and for design op lists whose methods take lists.
    public static let jsonValueDepth = 3

    // MARK: - Definitions

    private static func root(_ body: JSONValue) -> JSONValue {
        guard case .object(var fields) = body else { return body }
        fields["$defs"] = .object(definitions)
        return .object(fields)
    }

    private static var definitions: [String: JSONValue] {
        var defs: [String: JSONValue] = [
            "parameterType": ["type": "string", "enum": .array(parameterTypes.map { .string($0) })],
            "returnType": ["type": "string", "enum": .array(returnTypes.map { .string($0) })],
            "param": object([("name", string), ("type", ref("parameterType"))]),
            "jsonValue0": ["anyOf": .array(jsonScalars)],
        ]
        for depth in 1...jsonValueDepth {
            defs["jsonValue\(depth)"] = [
                "anyOf": .array(jsonScalars + [["type": "array", "items": ref("jsonValue\(depth - 1)")]])
            ]
        }
        return defs
    }

    private static let jsonScalars: [JSONValue] = [
        ["type": "null"], ["type": "boolean"], ["type": "integer"], ["type": "number"], ["type": "string"],
    ]

    private static var testValue: JSONValue { ref("jsonValue\(jsonValueDepth)") }

    // MARK: - Dossier

    private static var dossierObject: JSONValue {
        object([
            ("id", described(string, "Kebab-case slug of the title.")),
            ("schemaVersion", ["type": "integer", "const": 1]),
            ("title", string),
            ("difficulty", enumeration(Difficulty.allCases.map(\.rawValue))),
            ("topics", array(string)),
            ("statement", described(string, "Candidate-facing Markdown. No hints, no examples, no constraints.")),
            ("examples", array(exampleObject)),
            ("constraints", array(string)),
            ("figures", nullable(described(array(figureObject), "0–2 SVG diagrams of the input and what is asked; never the technique or the answer."))),
            ("signature", signatureSchema),
            ("compare", compareSchema),
            ("clarifications", array(clarificationObject)),
            ("solutionLadder", array(solutionStepObject)),
            ("wrongApproaches", array(wrongApproachObject)),
            ("hints", array(hintObject)),
            ("tests", array(testObject)),
            ("followUps", array(object([("question", string), ("goodAnswer", string)]))),
            ("timePlan", timePlanObject),
            ("rubric", array(object([
                ("dimension", enumeration(RubricDimension.dimensions(for: .coding).map(\.rawValue))),
                ("strong", string),
                ("weak", string),
            ]))),
            ("neverReveal", array(string)),
            ("vocabulary", array(string)),
            ("interviewerNotes", string),
            ("provenance", string),
            ("teaching", described(nullable(teachingObject), "For Learn's teacher; generated dossiers always fill it.")),
        ])
    }

    /// `TeachingNotes` (Learn).
    private static var teachingObject: JSONValue {
        object([
            ("intuition", described(string, "Brute force, why it is slow, the realisation that removes the waste.")),
            ("prerequisites", array(string)),
        ])
    }

    private static var exampleObject: JSONValue {
        object([("input", string), ("output", string), ("explanation", nullable(string))])
    }

    private static var figureObject: JSONValue {
        object([
            ("id", described(string, "kebab-case")),
            ("svg", described(string, "One <svg> with a viewBox, themed by class names only.")),
            ("caption", string),
            ("alt", string),
        ])
    }

    /// `Signature` encodes as `{kind, function}` or `{kind, design}`: a union of two
    /// closed objects, so the absent branch never appears (the decoder ignores it anyway).
    private static var signatureSchema: JSONValue {
        let method = object([("name", string), ("params", array(ref("param"))), ("returns", ref("returnType"))])
        let function = object([
            ("name", described(string, "snake_case")),
            ("params", array(ref("param"))),
            ("returns", ref("returnType")),
            ("inPlaceArgument", nullable(["type": "integer"])),
        ])
        let design = object([
            ("className", described(string, "PascalCase")),
            ("constructor", array(ref("param"))),
            ("methods", array(method)),
        ])
        return [
            "anyOf": [
                object([("kind", constant("function")), ("function", function)]),
                object([("kind", constant("design")), ("design", design)]),
            ]
        ]
    }

    /// `CompareMode` encodes as `{mode}`, `{mode, tolerance}` or `{mode, pythonChecker}`.
    private static var compareSchema: JSONValue {
        [
            "anyOf": [
                object([("mode", enumeration(["exact", "unorderedList", "unorderedNested"]))]),
                object([("mode", constant("float")), ("tolerance", ["type": "number"])]),
                object([("mode", constant("custom")), ("pythonChecker", described(string, "Python defining check(args, expected, actual) -> bool."))]),
            ]
        ]
    }

    private static var clarificationObject: JSONValue {
        object([("question", string), ("answer", string), ("volunteer", boolean)])
    }

    private static var solutionStepObject: JSONValue {
        object([
            ("id", string),
            ("name", string),
            ("idea", string),
            ("timeComplexity", string),
            ("spaceComplexity", string),
            ("optimal", boolean),
            ("keyInsight", string),
            ("referencePython", nullable(string)),
            ("commonBugs", array(string)),
        ])
    }

    private static var wrongApproachObject: JSONValue {
        object([("id", string), ("idea", string), ("whyWrong", string), ("counterexample", string), ("probe", string)])
    }

    private static var hintObject: JSONValue {
        object([("level", ["type": "integer"]), ("text", string), ("when", string)])
    }

    private static var testObject: JSONValue {
        object([
            ("id", string),
            ("args", described(array(testValue), "Positional arguments in JSON form; for design problems [ops, opArgs].")),
            ("expected", testValue),
            ("category", enumeration(["basic", "edge", "large"])),
            ("visible", boolean),
            ("note", nullable(string)),
        ])
    }

    private static var timePlanObject: JSONValue {
        let number: JSONValue = ["type": "number"]
        return object(["intro", "clarify", "approach", "coding", "testing", "followUps", "wrapUp"].map { ($0, number) })
    }

    private static var largeTestObject: JSONValue {
        object([
            ("id", string),
            ("note", string),
            ("generatorPython", described(string, "Python defining generate() -> positional args in JSON form, seeded.")),
        ])
    }

    private static var wrongApproachCheckObject: JSONValue {
        object([("wrongApproachId", string), ("counterexampleTestId", string), ("naivePython", string)])
    }

    // MARK: - Builders

    private static let string: JSONValue = ["type": "string"]
    private static let boolean: JSONValue = ["type": "boolean"]

    /// A closed object whose properties are all required. `JSONValue.object` is a
    /// dictionary, so the property order given here does not survive serialisation.
    private static func object(_ properties: [(String, JSONValue)]) -> JSONValue {
        [
            "type": "object",
            "properties": .object(Dictionary(properties, uniquingKeysWith: { $1 })),
            "required": .array(properties.map { .string($0.0) }),
            "additionalProperties": false,
        ]
    }

    private static func array(_ items: JSONValue) -> JSONValue { ["type": "array", "items": items] }
    private static func nullable(_ schema: JSONValue) -> JSONValue { ["anyOf": [schema, ["type": "null"]]] }
    private static func enumeration(_ values: [String]) -> JSONValue {
        ["type": "string", "enum": .array(values.map { .string($0) })]
    }
    private static func constant(_ value: String) -> JSONValue { ["type": "string", "const": .string(value)] }
    private static func ref(_ name: String) -> JSONValue { ["$ref": .string("#/$defs/\(name)")] }

    private static func described(_ schema: JSONValue, _ text: String) -> JSONValue {
        guard case .object(var fields) = schema else { return schema }
        fields["description"] = .string(text)
        return .object(fields)
    }
}
