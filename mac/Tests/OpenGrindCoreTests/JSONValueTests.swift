import Foundation
import Testing
@testable import OpenGrindCore

/// `JSONValue` has three ways in: `init(from:)` through any `Decoder`, `parse` (one
/// `JSONSerialization` pass, then a conversion), and `decode(_:from:)` (a `JSONDecoder`
/// that reads every `JSONValue` from that same pre-parsed document). The fast two must
/// give exactly what the original probe-by-probe decoding gave, on every input, and fail
/// where it failed. `Reference` below is that original decoding, kept as the oracle.
@Suite("JSONValue")
struct JSONValueTests {
    /// The decoding `JSONValue` shipped with first: nil, Bool, Int64, Double, String,
    /// array, object, each tried with `try?`.
    struct Reference: Decodable {
        var value: JSONValue

        init(from decoder: Decoder) throws {
            let c = try decoder.singleValueContainer()
            if c.decodeNil() { value = .null; return }
            if let b = try? c.decode(Bool.self) { value = .bool(b); return }
            if let i = try? c.decode(Int64.self) { value = .int(i); return }
            if let d = try? c.decode(Double.self) { value = .double(d); return }
            if let s = try? c.decode(String.self) { value = .string(s); return }
            if let a = try? c.decode([Reference].self) { value = .array(a.map(\.value)); return }
            if let o = try? c.decode([String: Reference].self) { value = .object(o.mapValues(\.value)); return }
            throw DecodingError.dataCorruptedError(in: c, debugDescription: "Unsupported JSON value")
        }
    }

    /// Like `==`, but a double must match bit for bit, so `-0.0` and `0.0` differ.
    static func identical(_ a: JSONValue, _ b: JSONValue) -> Bool {
        switch (a, b) {
        case (.double(let x), .double(let y)): x.bitPattern == y.bitPattern
        case (.array(let x), .array(let y)): x.count == y.count && zip(x, y).allSatisfy { identical($0, $1) }
        case (.object(let x), .object(let y)):
            x.count == y.count && x.allSatisfy { key, value in y[key].map { identical(value, $0) } ?? false }
        default: a == b
        }
    }

    /// Numbers, booleans and strings that are easy to get wrong when converting
    /// Foundation objects: booleans vs 0 and 1, integral doubles, the Int64 and UInt64
    /// edges, numbers too precise or too big for a Double, negative zero, escapes.
    static let scalars = [
        "true", "false", "null", "0", "1", "-1", "0.0", "-0", "-0.0", "1.0", "3.0", "1e2", "1E2", "1e-2", "2.5", "-2.5",
        "0.1", "0.30000000000000004", "1.0000000000000002", "123.456e1", "1.5e300", "5e-324", "2.2250738585072014e-308",
        "1e308", "1e400", "-1e400", "1e-400",
        "9007199254740992", "9007199254740993", "9007199254740993.0", "-9007199254740993",
        "9223372036854775807", "9223372036854775808", "-9223372036854775808", "-9223372036854775809",
        "18446744073709551615", "18446744073709551616", "123456789012345678901234567890",
        "12345678901234567890.5", "0.123456789012345678901234567890", "1.7976931348623157e308", "4.9e-324",
        "\"\"", "\"abc\"", "\"1\"", "\"true\"", "\"null\"", "\"a\\\"b\\\\c\\/d\\n\\t\\u00e9\\ud83d\\ude00\"", "\"é😀\"",
        "\"\\ud800\"", "\"\\udc00x\"",
    ]

    /// Containers, including the shapes dossier tests use, and inputs that must fail.
    static let documents = [
        "[]", "{}", "[[]]", "[1, true, 0, false, null, \"x\", 2.5]", "[[1, 2], [3]]", "{\"a\": 1, \"b\": [true, 1.0]}",
        "[[\"Tally\", \"add\", \"count\"], [[], [5], [5]]]", "{\"a\": {\"b\": {\"c\": [1, [2, [3]]]}}}",
        "{\"a\": 1, \"a\": 2}", "[1, 2,]", "{\"a\": 1,}", "[1 2]", "", " ", "[", "]", "{\"a\"}", "{1: 2}", "nan", "NaN",
        "Infinity", "[01]", "[1.]", "[.5]", "[+1]", "[0x10]", "'a'", "[1] [2]", "[1] x", "\u{FEFF}[1]", "  [1]  ",
    ]

    static var corpus: [String] {
        scalars + documents + scalars.map { "[\($0)]" } + scalars.map { "{\"k\": \($0)}" } + ["[" + scalars.joined(separator: ",") + "]"]
    }

    /// Every way in, against the reference: one line per disagreement.
    static func disagreements(on text: String) -> [String] {
        let data = Data(text.utf8)
        let reference = try? JSONDecoder().decode(Reference.self, from: data).value
        let paths: [(String, JSONValue?)] = [
            ("init(from:)", try? JSONDecoder().decode(JSONValue.self, from: data)),
            ("parse(Data)", try? JSONValue.parse(data)),
            ("parse(String)", try? JSONValue.parse(text)),
            ("decode(_:from:)", try? JSONValue.decode(JSONValue.self, from: data)),
        ]
        return paths.compactMap { name, value in
            switch (reference, value) {
            case (nil, nil): nil
            case (let r?, let v?) where identical(r, v): nil
            default: "\(name) on \(text.prefix(80)): \(String(describing: value)), reference \(String(describing: reference))"
            }
        }
    }

    @Test("parse, decode and init(from:) give exactly what the original decoding gives, or fail where it fails")
    func agreesWithReference() {
        for text in Self.corpus {
            for problem in Self.disagreements(on: text) { Issue.record(Comment(rawValue: problem)) }
        }
    }

    /// SplitMix64, so the random numbers below are the same on every run.
    struct SeededGenerator: RandomNumberGenerator {
        var state: UInt64
        mutating func next() -> UInt64 {
            state &+= 0x9E37_79B9_7F4A_7C15
            var z = state
            z = (z ^ (z >> 30)) &* 0xBF58_476D_1CE4_E5B9
            z = (z ^ (z >> 27)) &* 0x94D0_49BB_1331_11EB
            return z ^ (z >> 31)
        }
    }

    @Test("random numbers near the Int64 and Double edges read the same on every path")
    func randomNumbers() {
        var rng = SeededGenerator(state: 42)
        func digits(_ count: Int) -> String {
            String((0..<count).map { _ in Character(String(Int.random(in: 0...9, using: &rng))) })
        }
        var texts: [String] = []
        for _ in 0..<4_000 {
            var text = Bool.random(using: &rng) ? "-" : ""
            let whole = digits(Int.random(in: 1...21, using: &rng)).drop { $0 == "0" }
            text += whole.isEmpty ? "0" : String(whole)
            switch Int.random(in: 0..<4, using: &rng) {
            case 0: break
            case 1: text += "." + String(repeating: "0", count: Int.random(in: 1...4, using: &rng))
            default: text += "." + digits(Int.random(in: 1...20, using: &rng))
            }
            if Int.random(in: 0..<3, using: &rng) == 0 {
                text += ["e", "E", "e+", "e-"].randomElement(using: &rng)! + String(Int.random(in: 0...25, using: &rng))
            }
            texts.append(text)
        }
        // A hundred numbers per document, so each path also sees long arrays.
        for start in stride(from: 0, to: texts.count, by: 100) {
            let chunk = Array(texts[start..<min(start + 100, texts.count)])
            for problem in Self.disagreements(on: "[" + chunk.joined(separator: ", ") + "]") {
                let culprits = chunk.filter { !Self.disagreements(on: $0).isEmpty }
                Issue.record(Comment(rawValue: problem + "; numbers: \(culprits)"))
            }
        }
    }

    @Test("deep nesting is accepted and rejected where JSONDecoder accepts and rejects it")
    func deepNesting() async {
        // JSONDecoder recurses once per level, deeper than a test thread's stack allows in
        // a debug build, so this runs on a thread with a big stack.
        let problems: [String] = await withCheckedContinuation { continuation in
            let thread = Thread {
                var problems: [String] = []
                for depth in [255, 256, 257, 512, 513] {
                    let text = String(repeating: "[", count: depth) + "1" + String(repeating: "]", count: depth)
                    problems += Self.disagreements(on: text).map { "depth \(depth): \($0.prefix(60))" }
                }
                continuation.resume(returning: problems)
            }
            thread.stackSize = 256 << 20
            thread.start()
        }
        for problem in problems { Issue.record(Comment(rawValue: problem)) }
    }

    @Test("a document nested as deep as JSONDecoder allows is read on a task-sized stack")
    func deepNestingOnASmallStack() async {
        // The runner reads a test's result on a task thread, whose stack is 512 KB: nothing
        // that reads or writes a value may need a stack frame per level of nesting.
        let problems: [String] = await withCheckedContinuation { continuation in
            let thread = Thread {
                var problems: [String] = []
                for depth in [300, 500, 512] {
                    let text = String(repeating: "[", count: depth) + "1" + String(repeating: "]", count: depth)
                    let data = Data(text.utf8)
                    var expected = JSONValue.int(1)
                    for _ in 0..<depth { expected = .array([expected]) }
                    if (try? JSONValue.parse(data)) != expected { problems.append("parse at depth \(depth)") }
                    if (try? JSONValue.decode(JSONValue.self, from: data)) != expected { problems.append("decode at depth \(depth)") }
                    let wrapped = Data("{\"actual\": \(text)}".utf8)
                    if depth < 512, ((try? JSONValue.decode([String: JSONValue].self, from: wrapped))?["actual"]) != expected {
                        problems.append("decode inside an object at depth \(depth)")
                    }
                    if (try? JSONValue.parse(Data(("[" + text + "]").utf8))) != nil && depth == 512 { problems.append("513 levels accepted") }
                }
                continuation.resume(returning: problems)
            }
            thread.stackSize = 512 << 10
            thread.start()
        }
        for problem in problems { Issue.record(Comment(rawValue: problem)) }
    }

    /// The values inside a decoded model come from the pre-parsed document by coding
    /// path; check paths through keyed and unkeyed containers, optionals and nesting.
    struct Model: Codable, Equatable {
        struct Case: Codable, Equatable {
            var id: String
            var args: [JSONValue]
            var expected: JSONValue
            var note: JSONValue?
        }
        var cases: [Case]
        var extra: [String: JSONValue]
        var nested: [[JSONValue]]
    }

    @Test("decode(_:from:) reads every JSONValue in a model from the right place")
    func modelPaths() throws {
        let scalars = Self.scalars.filter { (try? JSONDecoder().decode(Reference.self, from: Data($0.utf8))) != nil }
        let cases = scalars.enumerated().map { i, scalar in
            "{\"id\": \"c\(i)\", \"args\": [\(scalar), [\(scalar), {\"x\": \(scalar)}]], \"expected\": \(scalar)\(i % 2 == 0 ? ", \"note\": \(scalar)" : "")}"
        }
        let text = "{\"cases\": [\(cases.joined(separator: ", "))], \"extra\": {\"a\": [true, 1], \"b\": null}, \"nested\": [[1, true], [], [\"s\", 2.5]]}"
        let data = Data(text.utf8)
        let slow = try JSONDecoder().decode(Model.self, from: data)
        let fast = try JSONValue.decode(Model.self, from: data)
        #expect(fast.cases.count == scalars.count)
        for (a, b) in zip(slow.cases, fast.cases) {
            #expect(a.id == b.id)
            #expect(Self.identical(.array(a.args), .array(b.args)), "\(a.id)")
            #expect(Self.identical(a.expected, b.expected), "\(a.id)")
            #expect(a.note.map { Self.identical($0, b.note ?? .null) } ?? (b.note == nil), "\(a.id)")
        }
        #expect(slow.extra == fast.extra)
        #expect(slow.nested == fast.nested)
        #expect(fast.nested[0] == [.int(1), .bool(true)])
    }

    @Test("a boolean never becomes a number, and 0 and 1 never become booleans")
    func booleansStayBooleans() throws {
        let data = Data("[true, 1, false, 0, 1.0, [true], {\"t\": true, \"one\": 1}]".utf8)
        let expected: JSONValue = [.bool(true), 1, .bool(false), 0, 1, [.bool(true)], ["t": .bool(true), "one": 1]]
        #expect(try JSONValue.parse(data) == expected)
        #expect(try JSONValue.decode(JSONValue.self, from: data) == expected)
        #expect(try JSONDecoder().decode(JSONValue.self, from: data) == expected)
    }

    @Test("errors are JSONDecoder's")
    func errors() {
        #expect(throws: DecodingError.self) { try JSONValue.parse("[1, 2") }
        #expect(throws: DecodingError.self) { try JSONValue.decode([Int].self, from: Data("[1, true]".utf8)) }
        #expect(throws: DecodingError.self) { try JSONValue.decode(Model.self, from: Data("{\"cases\": 1}".utf8)) }
    }
}
