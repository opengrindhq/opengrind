import Foundation

indirect enum V { case null, bool(Bool), int(Int64), double(Double), string(String), array([V]), object([String: V]) }

struct Reference: Decodable {
    var value: V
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

func enc(_ v: V) -> Any {
    switch v {
    case .null: return "n"
    case .bool(let b): return ["b": b]
    case .int(let i): return ["i": String(i)]
    case .double(let d): return ["d": String(d.bitPattern, radix: 16)]
    case .string(let s): return ["s": s]
    case .array(let a): return a.map(enc)
    case .object(let o): return ["o": o.mapValues(enc)]
    }
}

let scalars = [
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
let documents = [
    "[]", "{}", "[[]]", "[1, true, 0, false, null, \"x\", 2.5]", "[[1, 2], [3]]", "{\"a\": 1, \"b\": [true, 1.0]}",
    "[[\"Tally\", \"add\", \"count\"], [[], [5], [5]]]", "{\"a\": {\"b\": {\"c\": [1, [2, [3]]]}}}",
    "{\"a\": 1, \"a\": 2}", "[1, 2,]", "{\"a\": 1,}", "[1 2]", "", " ", "[", "]", "{\"a\"}", "{1: 2}", "nan", "NaN",
    "Infinity", "[01]", "[1.]", "[.5]", "[+1]", "[0x10]", "'a'", "[1] [2]", "[1] x", "\u{FEFF}[1]", "  [1]  ",
]
var corpus = scalars + documents + scalars.map { "[\($0)]" } + scalars.map { "{\"k\": \($0)}" } + ["[" + scalars.joined(separator: ",") + "]"]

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
var rng = SeededGenerator(state: 42)
func digits(_ count: Int) -> String { String((0..<count).map { _ in Character(String(Int.random(in: 0...9, using: &rng))) }) }
var numbers: [String] = []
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
    numbers.append(text)
}
corpus += numbers
for depth in [255, 256, 257, 300, 500, 512, 513] {
    corpus.append(String(repeating: "[", count: depth) + "1" + String(repeating: "]", count: depth))
}

let semaphore = DispatchSemaphore(value: 0)
var out: [[String: Any]] = []
let thread = Thread {
    for text in corpus {
        let r = try? JSONDecoder().decode(Reference.self, from: Data(text.utf8)).value
        out.append(["text": text, "value": r.map(enc) ?? NSNull()])
    }
    semaphore.signal()
}
thread.stackSize = 256 << 20
thread.start()
semaphore.wait()
let data = try! JSONSerialization.data(withJSONObject: ["recordedBy": "record.swift: Swift's JSONDecoder, probing nil, Bool, Int64, Double, String, array, object", "cases": out], options: [.sortedKeys, .prettyPrinted])
FileManager.default.createFile(atPath: CommandLine.arguments[1], contents: data)
