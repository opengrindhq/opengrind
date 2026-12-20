import Foundation

/// When the session may draw: always, or only when asked (an inputs-when-asked interviewer, R16).
public enum SheetWhen: String, Codable, Sendable, Hashable {
    case always, asked
}

/// The session sheet: one session's names and a worked cue for each verb, rendered from `SheetFacts` and the
/// fixed words of `formats/sheet.json` alone, byte for byte the same as mac/tools/board-bench/sheet.py's `Session`. The verbs
/// listed are the room's rights for what the question has, within `verbs`, in the order of `formats/cues.json`.
///
/// Every number, closed word and room text comes from the bundled copies of formats/cues.json, figure.json and sheet.json, so
/// a format change reaches this sheet with no change here. The conformance files under jobs/verify/conformance/sheets prove the
/// two sheets agree.
public struct SessionSheet: Sendable, Hashable {
    public var facts: SheetFacts
    public var room: BoardRoom
    public var verbs: [String]
    public var when: SheetWhen
    /// The caller records the learner's runs (`formats/sheet.json` session.build.record): run and step stay listed when the facts
    /// list no run, since a run of theirs may come (`CueRights.records`).
    public var records: Bool
    /// The teacher walks the learner through the lesson (`formats/sheet.json` session.build.walk): the lesson's room and rights,
    /// with its own words on when a group goes up and on names of its own.
    public var walks: Bool

    public init(facts: SheetFacts, room: BoardRoom, verbs: [String], when: SheetWhen = .always, records: Bool = false,
                walks: Bool = false) {
        self.facts = facts; self.room = room; self.verbs = verbs; self.when = when; self.records = records; self.walks = walks
    }

    public var text: String { SheetSession(self).text() }

    /// The line that says what a help room's board opens once the solution is shown (`formats/sheet.json` session.opened):
    /// the solutions' runs when the lesson lists run, try when it is newly a verb, and every group of a menu figure. Nil when
    /// none opens.
    public static func openedLine(facts: SheetFacts, newly: [String], lessonVerbs: [String]) -> String? {
        let format = SheetFormat.shared
        var seen = Set<String>()
        let solutions = (facts.json["runs"]?.arrayValue ?? []).filter { !truthy($0["wrong"]) }
            .compactMap { $0["solution"]?.stringValue }.filter { seen.insert($0).inserted }
        var open: [String] = []
        if lessonVerbs.contains("run"), !solutions.isEmpty {
            open.append(fillSlots(format.word("openedRuns"), ["runs": solutions.joined(separator: format.joiner("list"))]))
        }
        if newly.contains("try") { open.append(format.word("openedTry")) }
        if !(facts.json["figures"]?.arrayValue ?? []).isEmpty, lessonVerbs.contains("show") { open.append(format.word("openedGroups")) }
        // cues.json rights.takes worked: a lesson's reader checks the working of a number, a help room's before then reads none.
        if !lessonVerbs.filter(format.typed.contains).isEmpty { open.append(format.word("openedWorked")) }
        guard !open.isEmpty else { return nil }
        return fillSlots(format.word("opened"), ["open": open.joined(separator: format.joiner("items"))])
    }

    /// The verbs the sheet lists: the room's rights for what the question has, within `verbs`, in cues.json's order.
    public var listedVerbs: [String] { SheetSession(self).verbs }

    /// The worked line of each listed verb that has one, without the tag around it.
    public var workedLines: [String: String] { SheetSession(self).lines }
}

// MARK: - Sheets from lines of facts

extension SessionSheet {
    /// One sheet as `opengrind dev sheet` prints it. verbs is the list the sheet was given, not the verbs it lists.
    public struct Line: Codable, Sendable, Hashable {
        public var id: String
        public var room: String
        public var verbs: [String]
        public var when: String
        public var text: String
    }

    /// A line of facts that can't be read: its number from 1, and why.
    public struct LineError: Error, CustomStringConvertible {
        public var line: Int
        public var reason: String
        public var description: String { "line \(line) \(reason)" }
    }

    /// The sheets of JSON lines `{"id", "facts"}`, as mac/tools/board-bench/sheet.py facts prints them: one per line and room,
    /// in that order. Blank lines are skipped. This is `opengrind dev sheet`, so that sheet.py twin compares the app's own path.
    public static func lines(_ input: String, rooms: [BoardRoom], verbs: [String], when: SheetWhen) throws -> [Line] {
        var out: [Line] = []
        for (number, text) in input.split(separator: "\n", omittingEmptySubsequences: false).enumerated()
        where !text.trimmingCharacters(in: .whitespaces).isEmpty {
            let row: JSONValue
            do {
                row = try JSONValue.parse(String(text))
            } catch {
                throw LineError(line: number + 1, reason: "is not JSON: \(error)")
            }
            guard let id = row["id"]?.stringValue, let facts = row["facts"] else {
                throw LineError(line: number + 1, reason: "has no id and facts")
            }
            for room in rooms {
                let sheet = SessionSheet(facts: SheetFacts(json: facts), room: room, verbs: verbs, when: when)
                out.append(Line(id: id, room: room.rawValue, verbs: verbs, when: when.rawValue, text: sheet.text))
            }
        }
        return out
    }
}

// MARK: - The format files, read with their key order

/// A JSON value that keeps an object's keys in written order: the sheet lists verbs and what a question has in the order
/// formats/cues.json writes them, which `JSONValue` (a dictionary) does not keep. The drawer's prompt reads it too (`DrawerPrompt`).
indirect enum SheetJSON: Sendable {
    case null
    case bool(Bool)
    case number(String)
    case string(String)
    case array([SheetJSON])
    case object([(String, SheetJSON)])

    subscript(key: String) -> SheetJSON? {
        if case .object(let pairs) = self { return pairs.first { $0.0 == key }?.1 }
        return nil
    }

    var keys: [String] { if case .object(let pairs) = self { return pairs.map(\.0) }; return [] }
    var string: String? { if case .string(let s) = self { return s }; return nil }
    var array: [SheetJSON] { if case .array(let a) = self { return a }; return [] }
    var int: Int? { if case .number(let n) = self { return Int(n) }; return nil }

    static func parse(_ data: Data) throws -> SheetJSON {
        var reader = SheetJSONReader(Array(String(decoding: data, as: UTF8.self).unicodeScalars))
        let value = try reader.value()
        reader.space()
        guard reader.at == reader.text.count else { throw SheetJSONReader.Failure(at: reader.at) }
        return value
    }
}

struct SheetJSONReader {
    struct Failure: Error { var at: Int }

    let text: [Unicode.Scalar]
    var at = 0

    init(_ text: [Unicode.Scalar]) { self.text = text }

    mutating func space() {
        while at < text.count, [" ", "\n", "\r", "\t"].contains(text[at]) { at += 1 }
    }

    mutating func expect(_ s: String) throws {
        for c in s.unicodeScalars {
            guard at < text.count, text[at] == c else { throw Failure(at: at) }
            at += 1
        }
    }

    mutating func value() throws -> SheetJSON {
        space()
        guard at < text.count else { throw Failure(at: at) }
        switch text[at] {
        case "{":
            at += 1
            var pairs: [(String, SheetJSON)] = []
            space()
            if at < text.count, text[at] == "}" { at += 1; return .object(pairs) }
            while true {
                space()
                let key = try string()
                space()
                try expect(":")
                pairs.append((key, try value()))
                space()
                guard at < text.count else { throw Failure(at: at) }
                if text[at] == "," { at += 1; continue }
                try expect("}")
                return .object(pairs)
            }
        case "[":
            at += 1
            var items: [SheetJSON] = []
            space()
            if at < text.count, text[at] == "]" { at += 1; return .array(items) }
            while true {
                items.append(try value())
                space()
                guard at < text.count else { throw Failure(at: at) }
                if text[at] == "," { at += 1; continue }
                try expect("]")
                return .array(items)
            }
        case "\"": return .string(try string())
        case "t": try expect("true"); return .bool(true)
        case "f": try expect("false"); return .bool(false)
        case "n": try expect("null"); return .null
        default:
            let start = at
            while at < text.count, "-+.eE0123456789".unicodeScalars.contains(text[at]) { at += 1 }
            guard at > start else { throw Failure(at: at) }
            var s = ""
            s.unicodeScalars.append(contentsOf: text[start..<at])
            return .number(s)
        }
    }

    mutating func string() throws -> String {
        try expect("\"")
        var out = String.UnicodeScalarView()
        var pendingHigh: UInt32?
        while at < text.count {
            let c = text[at]
            at += 1
            if c == "\"" { return String(out) }
            guard c == "\\" else { out.append(c); continue }
            guard at < text.count else { break }
            let e = text[at]
            at += 1
            switch e {
            case "n": out.append("\n")
            case "t": out.append("\t")
            case "r": out.append("\r")
            case "b": out.append("\u{8}")
            case "f": out.append("\u{c}")
            case "u":
                guard at + 4 <= text.count, let code = UInt32(String(String.UnicodeScalarView(text[at..<at + 4])), radix: 16) else {
                    throw Failure(at: at)
                }
                at += 4
                if (0xD800..<0xDC00).contains(code) {
                    pendingHigh = code
                } else if (0xDC00..<0xE000).contains(code), let high = pendingHigh {
                    pendingHigh = nil
                    if let scalar = Unicode.Scalar(0x10000 + ((high - 0xD800) << 10) + (code - 0xDC00)) { out.append(scalar) }
                } else if let scalar = Unicode.Scalar(code) {
                    out.append(scalar)
                }
            default: out.append(e)
            }
        }
        throw Failure(at: at)
    }
}

/// What the sheet reads of formats/cues.json, figure.json and sheet.json, read once from the bundled copies.
private struct SheetFormat: Sendable {
    let words: SheetJSON
    let asked: String
    let verbOrder: [String]
    let patterns: [String: String]
    let hasOrder: [String]
    let hasText: [String: String]
    let roomText: [String: String]
    let rights: [String: [String: [String]]]
    let nothing: String
    let most: [String: Int]
    let longest: Int
    let tokens: [String: String]
    /// cues.json tag.typed, and figure.json marks' text: how many characters of words each mark holds.
    let typed: [String]
    let markText: [String: Int]
    /// cues.json verbs' teach words, the views in order with their form, alias and type, and figure.json's kept words, mark
    /// kinds, mark ages and each room's most cells in a list (limits strip-cells).
    let teach: [String: SheetJSON]
    /// cues.json rights.takes: what else each right lets a room do, as the rooms that take it.
    let takes: [String: Set<String>]
    let views: [(word: String, form: String, alias: String?, type: String?)]
    let viewTeach: [String: String]
    let kept: [String]
    let markKinds: Set<String>
    let ages: Int
    let stripCells: [String: Int]

    static let shared: SheetFormat = {
        do {
            return try SheetFormat()
        } catch {
            fatalError("the bundled board formats can't be read for the session sheet: \(error)")
        }
    }()

    init() throws {
        let sheet = try SheetJSON.parse(BoardFormats.data("sheet"))
        let cues = try SheetJSON.parse(BoardFormats.data("cues"))
        let figure = try SheetJSON.parse(BoardFormats.data("figure"))
        words = sheet["session"] ?? .null
        asked = sheet["asked"]?.string ?? ""
        let verbs = cues["verbs"] ?? .null
        verbOrder = verbs.keys
        var patterns: [String: String] = [:]
        for verb in verbs.keys { patterns[verb] = verbs[verb]?["pattern"]?.string }
        self.patterns = patterns
        let rightsJSON = cues["rights"] ?? .null
        hasOrder = rightsJSON["has"]?.keys ?? []
        var hasText: [String: String] = [:]
        for k in hasOrder { hasText[k] = rightsJSON["has"]?[k]?.string }
        self.hasText = hasText
        var roomText: [String: String] = [:]
        for k in rightsJSON["rooms"]?.keys ?? [] { roomText[k] = rightsJSON["rooms"]?[k]?.string }
        self.roomText = roomText
        var rights: [String: [String: [String]]] = [:]
        let rightsVerbs = rightsJSON["verbs"] ?? .null
        for verb in rightsVerbs.keys where verb != "about" {
            guard case .object(let rooms)? = rightsVerbs[verb] else { continue }
            var byRoom: [String: [String]] = [:]
            for (room, needs) in rooms { byRoom[room] = needs.array.compactMap(\.string) }
            rights[verb] = byRoom
        }
        self.rights = rights
        nothing = rightsJSON["nothing"]?.string ?? ""
        var most: [String: Int] = [:]
        for k in cues["tag"]?["most"]?.keys ?? [] { most[k] = cues["tag"]?["most"]?[k]?.int }
        self.most = most
        longest = cues["tag"]?["longest"]?.int ?? 0
        typed = cues["tag"]?["typed"]?.array.compactMap(\.string) ?? []
        var markText: [String: Int] = [:]
        for verb in figure["marks"]?.keys ?? [] { if let n = figure["marks"]?[verb]?["text"]?.int { markText[verb] = n } }
        self.markText = markText
        var teach: [String: SheetJSON] = [:]
        for verb in verbs.keys { if let t = verbs[verb]?["teach"] { teach[verb] = t } }
        self.teach = teach
        var takes: [String: Set<String>] = [:]
        for k in rightsJSON["takes"]?.keys ?? [] where k != "about" {
            takes[k] = Set(rightsJSON["takes"]?[k]?.array.compactMap(\.string) ?? [])
        }
        self.takes = takes
        let viewsJSON = cues["views"] ?? .null
        views = viewsJSON.keys.compactMap { word in
            guard let form = viewsJSON[word]?["form"]?.string else { return nil }
            return (word, form, viewsJSON[word]?["alias"]?.string, viewsJSON[word]?["type"]?.string)
        }
        var viewTeach: [String: String] = [:]
        for word in viewsJSON.keys { if let t = viewsJSON[word]?["teach"]?.string { viewTeach[word] = t } }
        self.viewTeach = viewTeach
        kept = figure["identity"]?["kept"]?.array.compactMap(\.string) ?? []
        markKinds = Set(figure["marks"]?.keys ?? [])
        ages = figure["marks"]?["ages"]?.int ?? 0
        var stripCells: [String: Int] = [:]
        for limit in figure["limits"]?["list"]?.array ?? [] where limit["id"]?.string == "strip-cells" {
            for room in ["page", "lesson", "interview"] { stripCells[room] = limit[room]?.int }
        }
        self.stripCells = stripCells
        // As the reference merges them: figure.json's address tokens, then cues.json's own over them.
        var tokens: [String: String] = [:]
        let address = figure["address"]?["tokens"] ?? .null
        for k in address.keys { tokens[k] = address[k]?.string }
        let own = cues["tokens"] ?? .null
        for k in own.keys { tokens[k] = own[k]?.string }
        self.tokens = tokens
    }

    func word(_ key: String) -> String { words[key]?.string ?? "" }
    /// A teach text as the session writes it (`formats/sheet.json` session.forms.needs, sheet.py `parts`).
    func parts(_ value: SheetJSON?, _ flags: Set<String>) -> String {
        if let s = value?.string { return s }
        return (value?.array ?? []).compactMap { part -> String? in
            let needs = part["needs"]?.array.compactMap(\.string) ?? []
            return needs.isEmpty || needs.contains(where: flags.contains) ? part["text"]?.string : nil
        }.joined()
    }
    /// A number of the sheet's own words, such as menuPointsEach; 0 when it has none.
    func wordNumber(_ key: String) -> Int { words[key]?.int ?? 0 }
    var join: SheetJSON { words["join"] ?? .null }
    func joiner(_ key: String) -> String { join[key]?.string ?? "" }
    func line(_ verb: String) -> String { words["lines"]?[verb]?.string ?? "" }
    var sketches: [String] { words["sketches"]?.array.compactMap(\.string) ?? [] }
    func cueWords(_ key: String) -> String? { words["words"]?[key]?.string }
    var forms: SheetJSON { words["forms"] ?? .null }
    var means: SheetJSON { words["means"] ?? .null }
    var ownNames: [String] { words["ownNames"]?.array.compactMap(\.string) ?? [] }
    /// The most cells a list may draw in a room (`room_cells`).
    func roomCells(_ room: String) -> Int { stripCells[room] ?? stripCells["lesson"] ?? 0 }

    /// (least, most) from a token's `{a,b}`, as cues.json writes its lengths.
    func limits(_ token: String) -> (Int, Int)? {
        guard let pattern = tokens[token], let m = pattern.firstMatch(of: /\{(\d+),(\d+)\}/),
              let lo = Int(m.1), let hi = Int(m.2) else { return nil }
        return (lo, hi)
    }

    /// The tone token's words, as the sheet lists them after `as`.
    var tones: [String] {
        guard let tone = tokens["tone"] else { return [] }
        return tone.matches(of: /[a-z]+/).map { String($0.output) }
    }
}

// MARK: - Values written as a cue writes them

/// A JSON value's truth as the reference's language reads it: null, false, zero, an empty text, list or object are false.
private func truthy(_ v: JSONValue?) -> Bool {
    switch v {
    case nil, .null?: false
    case .bool(let b)?: b
    case .int(let i)?: i != 0
    case .double(let d)?: d != 0
    case .string(let s)?: !s.isEmpty
    case .array(let a)?: !a.isEmpty
    case .object(let o)?: !o.isEmpty
    }
}

/// A value as a slot holds it: a text as written, a whole number in digits.
private func slotText(_ v: JSONValue?) -> String {
    switch v {
    case .string(let s)?: s
    case .int(let i)?: String(i)
    case .double(let d)?: sessionSheetNumberText(d)
    case .bool(let b)?: b ? "True" : "False"
    case nil, .null?: "None"
    case let other?: other.compactText
    }
}

/// formats/figure.json placeholders.shown (R10): the shortest digits that read back as the same number, in positional form and
/// never with an exponent. A whole number of any size is an integer, minus zero is 0, NaN is empty and infinity keeps its sign.
func sessionSheetNumberText(_ d: Double) -> String {
    if d.isNaN { return "" }
    if d.isInfinite { return d > 0 ? "∞" : "-∞" }
    if d == d.rounded(.towardZero) {
        if abs(d) < 0x1p62 { return String(Int64(d)) }
        return (d < 0 ? "-" : "") + wholeDigits(abs(d))
    }
    // The shortest digits that read back as d, moved into positional form.
    let shortest = "\(abs(d))"
    let parts = shortest.split(separator: "e", maxSplits: 1)
    let exponent = parts.count > 1 ? Int(parts[1]) ?? 0 : 0
    let mantissa = parts[0].split(separator: ".", maxSplits: 1)
    let whole = String(mantissa[0])
    let fraction = mantissa.count > 1 ? String(mantissa[1]) : ""
    var digits = whole + fraction
    var point = whole.count + exponent
    while digits.count > 1, digits.first == "0" { digits.removeFirst(); point -= 1 }
    while digits.count > 1, digits.last == "0", digits.count > point { digits.removeLast() }
    let body: String
    if point <= 0 {
        body = "0." + String(repeating: "0", count: -point) + digits
    } else if point >= digits.count {
        body = digits + String(repeating: "0", count: point - digits.count)
    } else {
        body = String(digits.prefix(point)) + "." + String(digits.dropFirst(point))
    }
    return (d < 0 ? "-" : "") + body
}

/// The exact decimal digits of a whole double too big for an Int64.
private func wholeDigits(_ d: Double) -> String {
    let shift = d.exponent - 52
    var mantissa = UInt64(d / Double(sign: .plus, exponent: shift, significand: 1))
    var digits: [UInt8] = []   // least significant first
    while mantissa > 0 { digits.append(UInt8(mantissa % 10)); mantissa /= 10 }
    for _ in 0..<max(0, Int(shift)) {
        var carry: UInt8 = 0
        for i in digits.indices {
            let v = digits[i] * 2 + carry
            digits[i] = v % 10
            carry = v / 10
        }
        if carry > 0 { digits.append(carry) }
    }
    return digits.isEmpty ? "0" : String(digits.reversed().map { Character(String($0)) })
}

/// A number of the cue grammar: formats/cues.json tokens.value, its number.
private func isCueNumber(_ s: String) -> Bool {
    s.wholeMatch(of: /-?[0-9]+(?:\.[0-9]+)?/) != nil
}

/// A text in double quotes, with every character a quoted value can't hold written as \x and two hex digits.
private func quotedValue(_ s: String) -> String {
    var out = "\""
    for c in s.unicodeScalars {
        if "\"[]\\".unicodeScalars.contains(c) || c.value < 32 || c.value == 127 {
            out += String(format: "\\x%02x", c.value)
        } else {
            out.unicodeScalars.append(c)
        }
    }
    return out + "\""
}

private func scalarValue(_ v: JSONValue) -> String? {
    switch v {
    case .null: return "null"
    case .bool(let b): return b ? "true" : "false"
    case .int(let i): return String(i)
    case .double(let d):
        let s = sessionSheetNumberText(d)
        return isCueNumber(s) ? s : nil
    case .string(let s): return quotedValue(s)
    case .array, .object: return nil
    }
}

/// Values as formats/cues.json tokens.values writes them: spaces between, / before the next row. Nil when the value can't be
/// written so: a map, a list nested deeper than rows, an empty list.
private func cueValues(_ v: JSONValue) -> String? {
    guard case .array(let items) = v else { return scalarValue(v) }
    if items.isEmpty { return nil }
    func isScalar(_ x: JSONValue) -> Bool {
        if case .array = x { return false }
        if case .object = x { return false }
        return true
    }
    var parts: [String?]
    if items.allSatisfy(isScalar) {
        parts = items.map(scalarValue)
    } else if items.allSatisfy({ if case .array(let row) = $0 { return !row.isEmpty && row.allSatisfy(isScalar) }; return false }) {
        var rows: [String] = []
        for item in items {
            guard case .array(let row) = item else { return nil }
            let cells = row.map(scalarValue)
            if cells.contains(where: { $0 == nil }) { return nil }
            rows.append(cells.compactMap { $0 }.joined(separator: " "))
        }
        parts = [rows.joined(separator: " / ")]
    } else {
        return nil
    }
    if parts.contains(where: { $0 == nil }) { return nil }
    return parts.compactMap { $0 }.joined(separator: " ")
}

/// The sheet's slots filled in one pass, `{name}` alone (never `{{name}}`): a value is never read again for slots.
private func fillSlots(_ template: String, _ slots: [String: String]) -> String {
    let s = Array(template.unicodeScalars)
    var out = String.UnicodeScalarView()
    var i = 0
    func isSlotLetter(_ c: Unicode.Scalar) -> Bool { ("a"..."z").contains(c) || c == "_" }
    while i < s.count {
        if s[i] == "{", i == 0 || s[i - 1] != "{" {
            var j = i + 1
            while j < s.count, isSlotLetter(s[j]) { j += 1 }
            if j > i + 1, j < s.count, s[j] == "}", j + 1 == s.count || s[j + 1] != "}" {
                var name = String.UnicodeScalarView()
                name.append(contentsOf: s[(i + 1)..<j])
                if let value = slots[String(name)] {
                    out.append(contentsOf: value.unicodeScalars)
                    i = j + 1
                    continue
                }
            }
        }
        out.append(s[i])
        i += 1
    }
    return String(out)
}

private func codePoints(_ s: String) -> Int { s.unicodeScalars.count }

// MARK: - The grammar, written from formats/cues.json's patterns

/// One item of a verb's pattern: a literal, a token, or a group of alternatives with its quantifier (sheet.py `_pattern_items`).
private indirect enum PatternItem: Equatable {
    case lit(String)
    case tok(String)
    case grp([[PatternItem]], String?)
}

private func patternItems(_ p: [Character], _ start: Int) -> ([[PatternItem]], Int) {
    var alts: [[PatternItem]] = [], items: [PatternItem] = []
    var i = start
    while i < p.count {
        let c = p[i]
        if c == ")" { break }
        if c == "|" {
            alts.append(items); items = []; i += 1
        } else if c == "(", i + 2 < p.count, p[i + 1] == "?", p[i + 2] == ":" {
            let (inner, end) = patternItems(p, i + 3)
            i = end + 1
            var quant: String?
            if i < p.count, "?*+".contains(p[i]) {
                quant = String(p[i]); i += 1
            } else if i < p.count, p[i] == "{", let close = p[i...].firstIndex(of: "}"),
                      String(p[(i + 1)..<close]).wholeMatch(of: /\d*,\d*/) != nil {
                quant = String(p[i...close]); i = close + 1
            }
            items.append(.grp(inner, quant))
        } else if c == "<", let close = p[i...].firstIndex(of: ">") {
            items.append(.tok(String(p[(i + 1)..<close]))); i = close + 1
        } else if c == "\\", i + 1 < p.count {
            items.append(.lit(String(p[i + 1]))); i += 2
        } else if c == "[", let close = p[i...].firstIndex(of: "]") {
            items.append(.lit(String(p[i...close]))); i = close + 1
        } else {
            items.append(.lit(String(c))); i += 1
        }
    }
    alts.append(items)
    return (alts, i)
}

private func hasToken(_ items: [PatternItem], _ name: String) -> Bool {
    items.contains { item in
        switch item {
        case .tok(let t): t == name
        case .grp(let alts, _): alts.contains { hasToken($0, name) }
        case .lit: false
        }
    }
}

/// A verb's pattern written as a form in meta-names (`formats/sheet.json` session.forms, sheet.py `verb_form`).
/// The literal text of a group's items, its subgroups' included (sheet.py `_words_of`).
private func literalWords(_ items: [PatternItem]) -> String {
    items.map { item -> String in
        switch item {
        case .lit(let t): t
        case .tok: "\0"
        case .grp(let alts, _): literalWords(alts.flatMap { $0 })
        }
    }.joined()
}

func sessionSheetForm(_ verb: String, flags: Set<String>?) -> String {
    let format = SheetFormat.shared
    let forms = format.forms
    let number = forms["number"]?.string ?? ""
    let pattern = (format.patterns[verb] ?? "").replacing(/\[[0-9]-[0-9]\](?:\[[0-9]-[0-9]\][?*+]?)*/, with: number)
    let (alts, _) = patternItems(Array(pattern), 0)
    let mark = format.markKinds.contains(verb)
    let opt = forms["option"]?.array.compactMap(\.string) ?? ["", ""]
    let grp = forms["group"]?.array.compactMap(\.string) ?? ["", ""]
    let repeatWord = forms["repeat"]?.string ?? ""
    let either = forms["or"]?.string ?? ""
    var seen: [String: Int] = [:]

    func meta(_ name: String, _ before: String) -> String {
        if name == "id", before.hasSuffix("named ") { return forms["named"]?[mark ? "mark" : "figure"]?.string ?? "" }
        let own = (name == "id" || name == "slug") ? forms[name + "s"]?[verb]?.array.compactMap(\.string) : nil
        let k = seen[name, default: 0]
        seen[name] = k + 1
        if let own, k < own.count { return own[k] }
        return forms["tokens"]?[name]?.string ?? name.uppercased()
    }
    func seq(_ items: [PatternItem]) -> String {
        var out = ""
        for item in items {
            switch item {
            case .lit(let t): out += t
            case .tok(let t): out += meta(t, out)
            case .grp(let a, let q): out += group(a, q)
            }
        }
        return out
    }
    func group(_ alts: [[PatternItem]], _ quant: String?) -> String {
        if quant == "?", let flags {
            for option in forms["options"]?.array ?? [] {
                let needs = option["needs"]?.array.compactMap(\.string) ?? []
                let holds: Bool
                if let token = option["token"]?.string {
                    holds = alts.contains { hasToken($0, token) }
                } else {
                    let words = option["words"]?.string ?? "\u{1}"
                    holds = alts.contains { literalWords($0).contains(words) }
                }
                if holds, !needs.contains(where: flags.contains) { return "" }
            }
        }
        guard let quant else {
            let texts = alts.map(seq)
            return texts.count == 1 ? texts[0] : grp[0] + texts.joined(separator: either) + grp[1]
        }
        var lead = ""
        let inner: String
        if alts.count == 1 {
            var items = alts[0]
            if items.first == .lit(" ") { lead = " "; items.removeFirst() }
            if items.count == 1, case .grp(let a, nil) = items[0] {
                inner = a.map(seq).joined(separator: either)
            } else {
                inner = seq(items)
            }
        } else {
            inner = alts.map(seq).joined(separator: either)
        }
        return lead + opt[0] + inner + opt[1] + (quant == "?" ? "" : repeatWord)
    }
    return alts.map(seq).joined(separator: either)
}

/// The meta-names the texts use, each that sheet.json session.means explains, in its order (sheet.py `metas_of`).
private func sessionSheetMetas(_ texts: [String]) -> [String] {
    var used = Set<String>()
    for t in texts { for m in t.matches(of: /\b[A-Z]+\b/.wordBoundaryKind(.simple)) { used.insert(String(m.output)) } }
    return SheetFormat.shared.means.keys.filter { used.contains($0) }
}

// MARK: - Sizes and shapes of a test's value

private func isScalar(_ v: JSONValue) -> Bool {
    switch v { case .array, .object: false; default: true }
}

/// How many cells a value draws (sheet.py `cells`): a text at the top is its characters, a list its leaves.
private func valueCells(_ v: JSONValue, top: Bool = true) -> Int? {
    switch v {
    case .string(let s): return top ? s.unicodeScalars.count : 1
    case .array(let items):
        var total = 0
        for x in items { guard let n = valueCells(x, top: false) else { return nil }; total += n }
        return total
    case .object: return nil
    default: return 1
    }
}

/// A value cut to at most `most` cells (sheet.py `smaller`).
private func smallerValue(_ v: JSONValue, _ most: Int) -> JSONValue? {
    if case .string(let s) = v {
        let cut = String(String.UnicodeScalarView(s.unicodeScalars.prefix(most)))
        return cut.isEmpty ? nil : .string(cut)
    }
    guard case .array(let items) = v, !items.isEmpty else { return nil }
    if items.allSatisfy(isScalar) { return .array(Array(items.prefix(most))) }
    var kept: [JSONValue] = [], total = 0
    for row in items {
        guard let n = valueCells(row, top: false), total + n <= most else { break }
        kept.append(row); total += n
    }
    return kept.isEmpty ? nil : .array(kept)
}

private func isNumberValue(_ v: JSONValue) -> Bool {
    switch v { case .int, .double: true; default: false }
}

private func isFlat(_ v: JSONValue) -> Bool {
    guard case .array(let items) = v else { return false }
    return !items.isEmpty && items.allSatisfy(isScalar)
}

/// The address of one part of the figure a view draws a value as, or nil when that view would draw nothing of it (sheet.py
/// `family_address`).
private func familyAddress(_ view: (word: String, form: String, alias: String?, type: String?), _ value: JSONValue, _ fid: String) -> String? {
    let items = value.arrayValue ?? []
    switch view.form {
    case "chart":
        if view.alias == "pairs" {
            let ok = !items.isEmpty && items.allSatisfy { pair in
                guard let ends = pair.arrayValue, ends.count == 2, ends.allSatisfy(isNumberValue),
                      let a = ends[0].doubleValue, let b = ends[1].doubleValue else { return false }
                return a <= b
            }
            return ok ? "\(fid).0" : nil
        }
        return isFlat(value) && items.allSatisfy(isNumberValue) ? (items.count > 1 ? "1" : "0") : nil
    case "grid":
        if view.alias == "binary" {
            let ok = isFlat(value) && items.allSatisfy { v in
                guard isNumberValue(v), let d = v.doubleValue else { return false }
                return d == d.rounded(.towardZero) && d >= 0
            }
            return ok ? "0/0" : nil
        }
        if view.alias == nil, !items.isEmpty, items.allSatisfy(isFlat) { return "0/0" }
        return nil
    case "row":
        if view.alias == nil, view.type == "list", isFlat(value) { return items.count > 1 ? "1" : "0" }
        return nil
    default:
        return nil
    }
}

// MARK: - One session

/// sheet.py's `Session`, step for step: the verbs, the names, one worked line per verb, and the text.
private struct SheetSession {
    let format = SheetFormat.shared
    let f: JSONValue
    let room: String
    let when: SheetWhen
    /// build.walk: a walkthrough's words for roles and own names.
    let walks: Bool
    let has: JSONValue?
    let viewsRight: Bool
    /// What a teach part may need (`formats/sheet.json` session.forms.needs): the verbs, what the question has, the rights the
    /// room takes, and grid when a passed input or a table is drawn as a grid.
    let flags: Set<String>
    let verbs: [String]
    var lines: [String: String] = [:]
    var skipped: [String] = []
    /// build.worked: the lines after the verbs' own, one for each other way to draw the input, and one of the learner's own names.
    var families: [String] = []
    var owned: [String] = []

    let menu: JSONValue?
    /// facts.runs: the runs the page can put up, in their order.
    let runs: [JSONValue]
    var data: [JSONValue]?
    var put: [JSONValue]?
    let pictures: [String]
    /// build.worked: an interview's see of a test whose input is over the room's cells.
    var big = false

    init(_ sheet: SessionSheet) {
        let room = sheet.room.rawValue
        // build.menu: a room that shows no answers lists each figure's example groups alone.
        let takes = SheetFormat.shared.takes
        var facts = sheet.facts.json
        if !(takes["answers"]?.contains(room) ?? false), case .object(var all) = facts {
            all["figures"] = .array(Self.interviewMenu(facts["figures"]?.arrayValue ?? []))
            facts = .object(all)
        }
        f = facts
        self.room = room
        when = sheet.when
        walks = sheet.walks
        has = facts["has"]
        var rights = Set<String>()
        for (verb, rooms) in SheetFormat.shared.rights {
            guard let needs = rooms[room] else { continue }
            if needs.isEmpty || needs.contains(where: { truthy(facts["has"]?[$0]) }) { rights.insert(verb) }
        }
        viewsRight = takes["views"]?.contains(room) ?? false
        let allowed = Set(sheet.verbs)
        // build.verbs: in a room with no views, a put names nothing it can read unless a parameter is passed or a table is there.
        let puttable = viewsRight || (facts["params"]?.arrayValue ?? []).contains { truthy($0["passed"]) }
            || !(facts["tables"]?.arrayValue ?? []).isEmpty
        // build.verbs: run and step are left out when the facts list no run (facts.runs): the page holds nothing to put up, unless
        // the caller records the learner's runs.
        // build.runs: a room without solutions lists only the wrong ideas' runs, which its host lets through.
        let solutions = takes["solutions"]?.contains(room) ?? false
        let listed = (facts["runs"]?.arrayValue ?? []).filter { solutions || truthy($0["wrong"]) }
        let walkable = !listed.isEmpty || sheet.records
        let figures = facts["figures"]?.arrayValue ?? []
        // build.verbs: an interview whose menu holds no example group has nothing for show or add.
        let showable = (takes["answers"]?.contains(room) ?? false) || !figures.isEmpty
        verbs = SheetFormat.shared.verbOrder.filter {
            rights.contains($0) && allowed.contains($0) && ($0 != "put" || puttable) && (walkable || !["run", "step", "try"].contains($0))
                && (showable || ($0 != "show" && $0 != "add"))
        }
        var flags = Set(verbs)
        for k in SheetFormat.shared.hasOrder where truthy(facts["has"]?[k]) { flags.insert(k) }
        for (k, rooms) in takes where rooms.contains(room) { flags.insert(k) }
        let gridInput = (facts["params"]?.arrayValue ?? []).contains { truthy($0["passed"]) && $0["draw"]?["form"]?.stringValue == "grid" }
        if gridInput || !(facts["tables"]?.arrayValue ?? []).isEmpty { flags.insert("grid") }
        // build.rules: a lesson's map, the system figure diagram (formats/figure.json engine.map).
        if flags.contains("column"), figures.contains(where: { $0["id"]?.stringValue == "diagram" && $0["nodes"] != nil }) { flags.insert("map") }
        self.flags = flags
        menu = figures.first { ($0["parts"]?.arrayValue?.count ?? 0) > 1 } ?? figures.first
        runs = listed
        data = truthy(facts["data"]) ? facts["data"]?.arrayValue : nil
        put = truthy(facts["put"]) ? facts["put"]?.arrayValue : nil
        pictures = (facts["pictures"]?.arrayValue ?? []).compactMap(\.stringValue)
        sizeForRoom()
        work()
    }

    /// build.worked: a see whose input is over the room's cells has no line, a put's values are cut to fit, and the marks land on
    /// no figure that would never go up. In an interview every input is held to it, in a lesson an input drawn as a row.
    mutating func sizeForRoom() {
        let most = format.roomCells(room)
        let room = room
        func held(_ name: String) -> Bool { room == "interview" || formOf(name) == "row" }
        if let name = data?.first?.stringValue, held(name) {
            let value = valueOf(name)
            let n = value.flatMap { valueCells($0) }
            big = n == nil || n! > most
        }
        if let name = put?.first?.stringValue, held(name) {
            let value = valueOf(name)
            let n = value.flatMap { valueCells($0) }
            if n == nil || n! > most {
                let vals = value.flatMap { smallerValue($0, most) }.flatMap(cueValues)
                put = vals.map { [.string(name), .string($0)] }
            }
        }
        if big {
            let putFigure = put?.first?.stringValue.map { $0.lowercased().replacingOccurrences(of: "_", with: "-") }
            let dataFigure = (data?.count ?? 0) > 1 ? data?[1].stringValue : nil
            if putFigure == nil || putFigure != dataFigure { data = nil }
        }
    }

    /// The form an input is drawn as: a parameter's draw, or a table's grid.
    func formOf(_ name: String) -> String? {
        guard let param = (f["params"]?.arrayValue ?? []).first(where: { $0["name"]?.stringValue == name }) else {
            return (f["tables"]?.arrayValue ?? []).contains { $0["name"]?.stringValue == name } ? "grid" : nil
        }
        return param["draw"]?["form"]?.stringValue
    }

    /// The first example's value of an input: a parameter's argument, or a table's rows.
    func valueOf(_ name: String) -> JSONValue? {
        let example = f["example"]
        if let v = example?["args"]?.objectValue?[name] { return v }
        return example?["tables"]?[name]?["rows"]
    }

    /// sheet.json ownNames that name nothing of this question: its parameters, tables and figures.
    func ownNames() -> [String] {
        var used = Set<String>()
        for p in f["params"]?.arrayValue ?? [] { if let n = p["name"]?.stringValue { used.insert(n.lowercased()) } }
        for t in f["tables"]?.arrayValue ?? [] { if let n = t["name"]?.stringValue { used.insert(n.lowercased()) } }
        for x in f["figures"]?.arrayValue ?? [] { if let n = x["id"]?.stringValue { used.insert(n) } }
        return format.ownNames.filter { !used.contains($0) }
    }

    func hasIt(_ key: String) -> Bool { truthy(has?[key]) }

    /// The menu an interview may show (`formats/sheet.json` build.menu): each figure whose first group is an example, cut to its
    /// leading example groups, with the parts no later group adds; points, cells and words to quote only when nothing is cut.
    static func interviewMenu(_ figures: [JSONValue]) -> [JSONValue] {
        figures.compactMap { x -> JSONValue? in
            guard case .object(let o) = x else { return nil }
            let roles = o["roles"]?.arrayValue ?? []
            var kept: [String] = []
            for triple in roles {
                let items = triple.arrayValue ?? []
                guard items.count == 3, items[1].stringValue == "example", let g = items[0].stringValue else { break }
                kept.append(g)
            }
            guard !kept.isEmpty else { return nil }
            let groups = o["groups"]?.arrayValue ?? []
            let adds = o["adds"]?.arrayValue ?? []
            func first(_ v: JSONValue) -> String? { v.arrayValue?.first?.stringValue }
            var later = Set<String>()
            for a in adds where !kept.contains(first(a) ?? "") {
                for p in a.arrayValue?.dropFirst().first?.arrayValue ?? [] { if let p = p.stringValue { later.insert(p) } }
            }
            let parts = (o["parts"]?.arrayValue ?? []).filter { !later.contains($0.stringValue ?? "") }
            let shown = Set(parts.compactMap(\.stringValue))
            var cut: [String: JSONValue] = [
                "id": o["id"] ?? .null, "parts": .array(parts), "groups": .array(kept.map { .string($0) }), "caption": o["caption"] ?? .null,
                "labels": .array((o["labels"]?.arrayValue ?? []).filter { shown.contains(first($0) ?? "") }),
                "adds": .array(adds.filter { kept.contains(first($0) ?? "") }),
                "roles": .array(roles.filter { kept.contains(first($0) ?? "") }),
            ]
            if kept.count == groups.count { for k in ["points", "cells", "quotes"] { if let v = o[k] { cut[k] = v } } }
            return .object(cut)
        }
    }

    func say(_ key: String, _ slots: [String: String] = [:]) -> String { fillSlots(format.word(key), slots) }

    /// One series of a chart's points on the menu line (`formats/sheet.json` build.menu): each point with its words while they
    /// are few, else the run of addresses once and the words in order, else the address's form alone.
    func pointSeries(_ series: String, _ words: [String]) -> String {
        let list = format.joiner("list")
        if words.isEmpty { return say("menuPointForm", ["series": series]) }
        if words.count <= format.wordNumber("menuPointsEach") {
            return words.enumerated().map { say("menuPart", ["id": "\(series).\($0.offset)", "words": $0.element]) }.joined(separator: list)
        }
        return say("menuPointRun", [
            "first": "\(series).0", "last": "\(series).\(words.count - 1)",
            "words": words.map { say("menuPointWords", ["words": $0]) }.joined(separator: list),
        ])
    }

    func line(_ verb: String, _ slots: [String: String] = [:]) -> String { fillSlots(format.line(verb), slots) }

    func tag(_ cues: String) -> String { say("tag", ["cues": cues]) }

    func fits(_ cue: String) -> Bool { codePoints(tag(cue)) <= format.longest }

    func spoken(_ items: [String]) -> String {
        guard let last = items.last else { return "" }
        return [items.dropLast().joined(separator: format.joiner("list")), last].filter { !$0.isEmpty }
            .joined(separator: format.joiner("both"))
    }

    // -- the names this session can use

    /// The figure the marks land on, and its targets (sheet.json build.facts).
    func target() -> (fid: String?, one: String?, pair: [String]?) {
        typealias Pick = (fid: String?, one: String?, pair: [String]?)
        var fromData: Pick?
        if hasIt("tests"), let data, data.count > 1, truthy(data[1]) {
            fromData = (data[1].stringValue, data.count > 2 ? data[2].stringValue : nil,
                        data.count > 3 ? data[3].arrayValue?.compactMap(\.stringValue) : nil)
        }
        var fromMenu: Pick?
        // build.facts: only the parts show puts up, those no later group adds.
        let first = menu?["groups"]?.arrayValue?.first?.stringValue
        var later = Set<String>()
        for add in menu?["adds"]?.arrayValue ?? [] {
            let items = add.arrayValue ?? []
            guard items.count == 2, items[0].stringValue != first else { continue }
            for p in items[1].arrayValue ?? [] { if let p = p.stringValue { later.insert(p) } }
        }
        let menuParts = (menu?["parts"]?.arrayValue ?? []).compactMap(\.stringValue).filter { !later.contains($0) }
        // In a room that shows no answers the figure is held to its example groups, so all reaches parts not on view.
        if let menu, verbs.contains("show"), !menuParts.isEmpty || (format.takes["answers"]?.contains(room) ?? false) {
            fromMenu = (menu["id"]?.stringValue, menuParts.first ?? "all", menuParts.count > 1 ? [menuParts[0], menuParts[1]] : nil)
        }
        let picks: [Pick?] = [
            (fromData.map { !($0.pair ?? []).isEmpty } ?? false) ? fromData : nil,
            (fromMenu != nil && !menuParts.isEmpty) ? fromMenu : nil,
            fromData, fromMenu,
        ]
        for pick in picks { if let pick { return pick } }
        return (nil, nil, nil)
    }

    // -- one worked line per verb

    mutating func work() {
        let (fid, one, pair) = target()
        let tests = (f["tests"]?.arrayValue ?? []).compactMap(\.stringValue)
        let test = tests.first
        let otherTest = tests.count > 1 ? tests[1] : test
        let menuID = menu?["id"]?.stringValue
        let figureIDs = Set((f["figures"]?.arrayValue ?? []).compactMap { $0["id"]?.stringValue })
        let drawn = format.sketches.first { !figureIDs.contains($0) && $0 != fid } ?? format.sketches.last ?? ""
        let fidText = fid.flatMap { $0.isEmpty ? nil : $0 }
        let some = fidText ?? (verbs.contains("show") ? menuID : nil)
        let wordsMost = format.limits("words")?.1 ?? 0
        func cut(_ key: String) -> String {
            guard let w = format.cueWords(key) else { return "" }
            return String(String.UnicodeScalarView(w.unicodeScalars.prefix(wordsMost)))
        }
        var out: [String: String] = [:]
        if let menuID, !menuID.isEmpty {
            out["show"] = line("show", ["figure": menuID])
            // show puts up the first group: a figure of one group leaves nothing to add.
            if (menu?["groups"]?.arrayValue?.count ?? 0) > 1 { out["add"] = line("add", ["figure": menuID]) }
        }
        if let fidText, let one, !one.isEmpty {
            for verb in ["point", "pointer", "highlight", "cross", "callout"] {
                out[verb] = line(verb, ["figure": fidText, "one": one, "words": cut(verb)])
            }
            out["unmark"] = line("unmark", ["figure": fidText])
        }
        if let fidText, let pair, pair.count > 1 {
            out["bracket"] = line("bracket", ["figure": fidText, "from": pair[0], "to": pair[1], "words": cut("bracket")])
            out["arrow"] = line("arrow", ["figure": fidText, "from": pair[0], "to": pair[1]])
        }
        // build.worked: on a grid of the data an arrow and a callout aim at whole rows, whose ends sit at the grid's edge.
        if let fidText, let one, let m = one.wholeMatch(of: /(\d+)\/\d+/), let r = Int(m.1),
           let data, data.count > 1, data[1].stringValue == fidText, let name = data.first?.stringValue,
           let rows = valueOf(name)?.arrayValue, rows.count > r + 1 {
            out["arrow"] = line("arrow", ["figure": fidText, "from": "\(r)/*", "to": "\(r + 1)/*"])
            out["callout"] = line("callout", ["figure": fidText, "one": format.word("menuAll"), "words": cut("callout")])
        }
        if let data, hasIt("tests"), !big {
            out["see"] = line("see", ["name": slotText(data.first)])
        }
        if let put, hasIt("tests") {
            out["put"] = line("put", ["name": slotText(put.first), "values": slotText(put.count > 1 ? put[1] : nil)])
        }
        // build.facts: run's worked line names the first of facts.runs, its solution and its test.
        if let first = runs.first, let solution = first["solution"]?.stringValue, !solution.isEmpty,
           let runTest = first["test"]?.stringValue, !runTest.isEmpty {
            out["run"] = line("run", ["solution": solution, "test": runTest])
            out["step"] = line("step")
        }
        if hasIt("tests") {
            let tryPut = put.map { line("try", ["name": slotText($0.first), "values": slotText($0.count > 1 ? $0[1] : nil)]) }
            if room == "interview", let tryPut, fits(tryPut) {
                out["try"] = tryPut
            } else if let otherTest, !otherTest.isEmpty {
                out["try"] = line("tryTest", ["test": otherTest])
            }
        } else if let a = f["assumptions"]?.arrayValue?.first {
            if let vals = cueValues(a["value"] ?? .null), isCueNumber(vals) {
                out["try"] = line("try", ["name": slotText(a["id"]), "values": vals])
            }
        }
        out["draw"] = line("draw", ["words": format.cueWords("draw") ?? "", "figure": drawn])
        out["note"] = line("note", ["words": cut("note")])
        if let picture = pictures.first {
            out["picture"] = line("picture", ["name": picture])
        }
        if let some, !some.isEmpty {
            out["clear"] = line("clear", ["figure": some])
        } else {
            out["clear"] = line("clearAll")
        }
        for verb in verbs {
            if let cue = out[verb], fits(cue) {
                lines[verb] = cue
            } else {
                skipped.append(verb)
            }
        }
        families = familyLines().filter(fits)
        owned = ownLine().filter(fits)
    }

    /// build.worked: for each form but the input's own, the first view of the question's that draws the first example's input
    /// so, as a see with a point at an address of that form.
    func familyLines() -> [String] {
        guard viewsRight, verbs.contains("see"), verbs.contains("point"), hasIt("tests"), let data,
              let name = data.first?.stringValue, data.count > 1, let fid = data[1].stringValue, !fid.isEmpty,
              let value = valueOf(name) else { return [] }
        guard let own = formOf(name), own == "row" || own == "grid", let n = valueCells(value), n <= format.roomCells(room) else { return [] }
        var done: Set<String> = [own, "card"]
        var out: [String] = []
        let taken = (f["params"]?.arrayValue ?? []).first { $0["name"]?.stringValue == name }?["views"]?.arrayValue ?? []
        for word in taken.compactMap(\.stringValue) {
            guard let view = format.views.first(where: { $0.word == word }), !done.contains(view.form),
                  let at = familyAddress(view, value, fid) else { continue }
            done.insert(view.form)
            out.append([line("seeAs", ["name": name, "view": word]), line("point", ["figure": fid, "one": at])]
                .joined(separator: format.joiner("cues")))
        }
        return out
    }

    /// build.worked: two lists of the learner's own names in one figure, from the first example's list, and a pointer at a place
    /// of the second.
    func ownLine() -> [String] {
        guard viewsRight, verbs.contains("put"), verbs.contains("pointer"), let put, let name = put.first?.stringValue,
              put.count > 1, let values = put[1].stringValue, let value = valueOf(name), isFlat(value),
              (value.arrayValue?.count ?? 0) > 1 else { return [] }
        let names = ownNames()
        guard names.count >= 2 else { return [] }
        let words = String(String.UnicodeScalarView((format.cueWords("pointer") ?? "").unicodeScalars.prefix(format.limits("words")?.1 ?? 0)))
        let at = "\(names[1]).1"
        return [[line("putTwo", ["name": names[0], "other": names[1], "values": values]),
                 line("pointer", ["figure": names[0], "one": at, "words": words])].joined(separator: format.joiner("cues"))]
    }

    // -- the sheet

    func text() -> String {
        let lineJoin = format.joiner("lines")
        let hasKeys = format.hasOrder.filter { hasIt($0) }
        var out = [
            say("head"),
            say("room", ["room": room, "about": format.roomText[room] ?? ""]),
            say("has", ["has": hasKeys.isEmpty ? say("hasNothing")
                : hasKeys.map { format.hasText[$0] ?? "" }.joined(separator: format.joiner("words"))]),
        ]
        if verbs.isEmpty {
            out.append(say("noVerbs", ["nothing": format.nothing]))
            return out.joined(separator: lineJoin) + lineJoin
        }
        let most = format.most[room == "interview" ? "interview" : "lesson"] ?? 0
        let (lo, hi) = format.limits("words") ?? (0, 0)
        let request = format.limits("request")
        let targets = targetLimits().map { say("targets", ["verb": $0.0, "count": String($0.1)]) }.joined()
        let marks = verbs.compactMap { verb -> String? in
            guard format.typed.contains(verb), let n = format.markText[verb], n < hi else { return nil }
            return say("markWords", ["verb": verb, "count": String(n)])
        }.joined()
        out.append(say("limits", [
            "most": String(most), "longest": String(format.longest), "least": String(lo), "words": String(hi),
            "request": verbs.contains("draw") ? say("request", ["least": String(request?.0 ?? 0), "most": String(request?.1 ?? 0)]) : "",
            "marks": marks, "targets": targets,
        ]))
        out.append(say("verbs", ["verbs": verbs.joined(separator: format.joiner("list"))]))
        if when == .asked { out.append(format.asked) }
        out.append("")
        out += grammar()
        out.append("")
        out.append(say("names"))
        out += names().map { say("name", ["line": $0]) }
        out.append("")
        out.append(say("worked", ["views": families.isEmpty ? "" : say("workedViews"), "own": owned.isEmpty ? "" : say("workedOwn")]))
        for verb in verbs {
            if let cue = lines[verb] { out.append(tag(cue)) }
        }
        out += (families + owned).map(tag)
        let none = verbs.filter { lines[$0] == nil }
        if !none.isEmpty {
            out.append(say("noLine", ["verbs": none.joined(separator: format.joiner("list"))]))
        }
        return out.joined(separator: lineJoin) + lineJoin
    }

    /// The GRAMMAR section (`formats/sheet.json` build.grammar): each verb's form and teach, then the rules its forms need.
    func grammar() -> [String] {
        let v = Set(verbs)
        let forms = verbs.map { sessionSheetForm($0, flags: flags) }
        var rows: [String] = []
        for (verb, form) in zip(verbs, forms) {
            rows.append(format.teach[verb].map { say("form", ["form": form, "teach": format.parts($0, flags)]) } ?? say("formBare", ["form": form]))
        }
        var rules: [String] = []
        if forms.contains(where: { $0.contains("VALS") }) {
            let kept = format.kept
            let joined = kept.count > 1
                ? [kept.dropLast().joined(separator: format.joiner("list")), kept[kept.count - 1]].joined(separator: format.joiner("or"))
                : kept.first ?? ""
            rules.append(say("values", ["kept": joined]))
        }
        if forms.contains(where: { f in f.matches(of: /\b[A-Z]+\b/.wordBoundaryKind(.simple)).contains { $0.output == "W" } }) {
            rules.append(fillSlots(format.parts(format.words["addresses"], flags), [:]))
        }
        let typed = verbs.filter { format.typed.contains($0) }
        // build.numbers: the rule the room's reader holds, with or without worked numbers.
        if !typed.isEmpty { rules.append(say("numbers", ["verbs": spoken(typed)]) + say(flags.contains("worked") ? "numbersWorked" : "numbersHeld")) }
        let lesson = room != "interview"
        if lesson, v.contains("note") { rules.append(say("echo")) }
        if flags.contains("column"), v.contains("note") { rules.append(say("column")) }
        if flags.contains("map"), v.contains("show") { rules.append(say("map")) }
        let marking = verbs.filter { format.markKinds.contains($0) }
        if lesson, !marking.isEmpty || v.contains("note") { rules.append(say("ageing", ["replies": String(format.ages)])) }
        let made = !v.isDisjoint(with: ["see", "put"]) ? format.parts(format.words["replaceMade"], flags) : ""
        let notes = ["note", "picture"].filter { v.contains($0) }
        let notesText = notes.isEmpty ? "" : say("replaceNotes", ["verbs": notes.joined(separator: format.joiner("either"))])
        let marks = marking.isEmpty ? "" : say("replaceMarks")
        if !made.isEmpty || !notesText.isEmpty || !marks.isEmpty {
            rules.append(say("replacing", ["made": made, "notes": notesText, "marks": marks]))
        }
        let metas = sessionSheetMetas(forms + rules)
        let head = say("grammar", ["metas": metas.map { say("meta", ["meta": $0, "means": format.means[$0]?.string ?? ""]) }
            .joined(separator: format.joiner("list"))])
        return [head] + rows + rules
    }

    /// build.runs: every run, ranked so the list holds for any question (each solution's first run, then each wrong idea's, then
    /// the rest, each group in the facts' order), as long as the line's runs fit runsBudget; then runsLeft.
    func runsListed() -> [String] {
        var firsts: [JSONValue] = [], wrong: [JSONValue] = [], rest: [JSONValue] = [], seen = Set<String>()
        for r in runs {
            if truthy(r["wrong"]) {
                wrong.append(r)
            } else if let s = r["solution"]?.stringValue, !seen.contains(s) {
                seen.insert(s); firsts.append(r)
            } else {
                rest.append(r)
            }
        }
        let items = format.joiner("items"), budget = format.wordNumber("runsBudget")
        var out: [String] = []
        for (k, r) in (firsts + wrong + rest).enumerated() {
            let call = r["by"]?.stringValue == "call"
            let text = say(truthy(r["wrong"]) ? "runWrong" : "run", [
                "solution": slotText(r["solution"]), "test": slotText(r["test"]), "steps": slotText(r["steps"]),
                // A class's run is stepped by the calls the test makes, with no fn (formats/board.schema.json facts.runs).
                "by": !call ? say("byLoop") : r["fn"].map { say("byCall", ["fn": slotText($0)]) } ?? say("byOperation"),
                "shows": (r["shows"]?.arrayValue ?? []).map { slotText($0) }.joined(separator: format.joiner("list")),
            ])
            if !out.isEmpty, codePoints((out + [text]).joined(separator: items)) > budget {
                out.append(say("runsLeft", ["count": String(runs.count - k)]))
                break
            }
            out.append(text)
        }
        return out
    }

    /// Each verb whose pattern repeats a target, with how many targets it takes.
    func targetLimits() -> [(String, Int)] {
        verbs.compactMap { verb in
            guard let pattern = format.patterns[verb], let m = pattern.firstMatch(of: /\{0,(\d+)\}/), let n = Int(m.1) else { return nil }
            return (verb, n + 1)
        }
    }

    func names() -> [String] {
        let v = Set(verbs)
        let list = format.joiner("list"), items = format.joiner("items"), wordJoin = format.joiner("words")
        let tests = hasIt("tests")
        let params = f["params"]?.arrayValue ?? []
        let passed = params.filter { truthy($0["passed"]) }
        let tables = f["tables"]?.arrayValue ?? []
        let figures = f["figures"]?.arrayValue ?? []
        func strings(_ v: JSONValue?) -> [String] { (v?.arrayValue ?? []).map { slotText($0) } }
        var out: [String] = []
        if !figures.isEmpty, !v.isDisjoint(with: ["show", "add"]) {
            out.append(say("menu"))
            /// [key, value] pairs of the facts, as a lookup.
            func pairs(_ v: JSONValue?) -> [String: JSONValue] {
                var out: [String: JSONValue] = [:]
                for pair in v?.arrayValue ?? [] {
                    let items = pair.arrayValue ?? []
                    if items.count == 2, let key = items[0].stringValue, out[key] == nil { out[key] = items[1] }
                }
                return out
            }
            for x in figures {
                let labels = pairs(x["labels"]), adds = pairs(x["adds"])
                var bits: [String] = []
                let parts = strings(x["parts"]), groups = strings(x["groups"])
                if !parts.isEmpty {
                    bits.append(say("menuParts", ["parts": parts.map { p in
                        labels[p].map { say("menuPart", ["id": p, "words": slotText($0)]) } ?? p
                    }.joined(separator: list)]))
                } else {
                    // build.menu: a figure with no part ids says how it is reached.
                    var ways: [String] = []
                    if let cells = x["cells"]?.intValue, cells > 0 {
                        ways.append(cells > 1 ? say("menuCells", ["last": String(cells - 1)]) : say("menuCell"))
                    }
                    let quotes = strings(x["quotes"])
                    if !quotes.isEmpty { ways.append(say("menuQuotes", ["words": quotes.map { say("menuQuote", ["words": $0]) }.joined(separator: list)])) }
                    ways.append(say("menuAll"))
                    let joined = ways.count > 1
                        ? [ways.dropLast().joined(separator: list), ways[ways.count - 1]].joined(separator: format.joiner("or")) : ways[0]
                    bits.append(say("menuReach", ["ways": joined]))
                }
                let points = (x["points"]?.arrayValue ?? []).compactMap { pair -> String? in
                    let items = pair.arrayValue ?? []
                    guard items.count == 2, let series = items[0].stringValue else { return nil }
                    return pointSeries(series, strings(items[1]))
                }
                if !points.isEmpty { bits.append(say("menuPoints", ["points": points.joined(separator: list)])) }
                if !groups.isEmpty {
                    // build.menu: a group says its role, and its label, when the facts give the figure roles.
                    var roles: [String: (String, String?)] = [:]
                    for triple in x["roles"]?.arrayValue ?? [] {
                        let items = triple.arrayValue ?? []
                        if items.count == 3, let g = items[0].stringValue, roles[g] == nil {
                            roles[g] = (slotText(items[1]), items[2].stringValue)
                        }
                    }
                    func group(_ g: String) -> String {
                        guard let (role, label) = roles[g] else { return g }
                        return label.map { say("menuRoleLabel", ["group": g, "role": role, "label": $0]) } ?? say("menuRole", ["group": g, "role": role])
                    }
                    bits.append(say("menuGroups", ["groups": groups.map { g in
                        adds[g].map { say("menuAdds", ["group": group(g), "parts": strings($0).joined(separator: list)]) } ?? group(g)
                    }.joined(separator: list)]))
                }
                let caption = truthy(x["caption"]) ? say("menuCaption", ["caption": slotText(x["caption"])]) : ""
                out.append(say("menuFigure", [
                    "id": slotText(x["id"]), "caption": caption,
                    "bits": bits.isEmpty ? "" : say("menuBits", ["bits": bits.joined(separator: items)]),
                ]))
            }
            if figures.contains(where: { !($0["roles"]?.arrayValue ?? []).isEmpty }) {
                out.append(say(format.takes["answers"]?.contains(room) ?? false ? (walks ? "rolesWalk" : "roles") : "rolesHeld"))
            }
        } else if !v.isDisjoint(with: ["show", "add"]) {
            out.append(say("noMenu"))
        }
        if !v.isDisjoint(with: ["see", "put", "try"]), tests {
            if !params.isEmpty {
                out.append(say("params", [
                    "verbs": spoken(["see", "put", "try"].filter { v.contains($0) }),
                    "params": passed.map { say("param", ["name": slotText($0["name"]), "type": slotText($0["type"]), "drawn": slotText($0["drawn"])]) }
                        .joined(separator: list),
                ]))
                let hidden = params.filter { !truthy($0["passed"]) }.map { slotText($0["name"]) }
                if !hidden.isEmpty { out.append(say("notPassed", ["names": hidden.joined(separator: list)])) }
            }
            if !tables.isEmpty {
                out.append(say("tables", ["tables": tables.map {
                    say("table", ["name": slotText($0["name"]), "columns": strings($0["columns"]).joined(separator: list)])
                }.joined(separator: items)]))
            }
            if let k = f["class"], truthy(k) {
                func typed(_ ps: JSONValue?) -> String {
                    (ps?.arrayValue ?? []).map { say("typed", ["name": slotText($0["name"]), "type": slotText($0["type"])]) }.joined(separator: list)
                }
                let methods = (k["methods"]?.arrayValue ?? []).map { m -> String in
                    let returns: String
                    if let r = m["returns"], r != .null { returns = say("returns", ["returns": slotText(r)]) } else { returns = "" }
                    return say("method", ["name": slotText(m["name"]), "params": typed(m["params"]), "returns": returns])
                }.joined(separator: list)
                out.append(say("class", ["name": slotText(k["name"]), "constructor": typed(k["constructor"]), "methods": methods]))
            }
            if !params.isEmpty || !tables.isEmpty {
                let made = (passed + tables).filter { truthy($0["figure"]) }
                out.append(say("named", ["pairs": made.map { say("makes", ["name": slotText($0["name"]), "figure": slotText($0["figure"])]) }
                    .joined(separator: list)]))
            }
        }
        if v.contains("run"), !runs.isEmpty {
            // build.names: the runs line names the runs the page can put up, and only those (build.runs). It replaces the solutions
            // and wrong-ideas lines, which a session with runs never has.
            out.append(say("runs", ["runs": runsListed().joined(separator: items)]))
        }
        if !v.isDisjoint(with: ["run", "try"]), tests {
            out.append(say("tests", ["verbs": spoken(["run", "try"].filter { v.contains($0) }), "tests": strings(f["tests"]).joined(separator: list)]))
        }
        if hasIt("estimates"), v.contains("try") {
            out.append(say("assumptions", ["assumptions": (f["assumptions"]?.arrayValue ?? []).map { a in
                say("assumption", [
                    "id": slotText(a["id"]), "label": truthy(a["label"]) ? slotText(a["label"]) : slotText(a["id"]),
                    "unit": truthy(a["unit"]) ? say("unit", ["unit": slotText(a["unit"])]) : "",
                ])
            }.joined(separator: list)]))
            let formulas = f["formulas"]?.arrayValue ?? []
            if !formulas.isEmpty {
                out.append(say("formulas", ["formulas": formulas.map {
                    say("formula", ["id": slotText($0["id"]), "label": truthy($0["label"]) ? slotText($0["label"]) : slotText($0["id"])])
                }.joined(separator: list)]))
            }
        }
        let stages = f["stages"]?.arrayValue ?? []
        if !stages.isEmpty, !v.isDisjoint(with: ["show", "add"]) {
            out.append(say("stages", ["stages": stages.map { s -> String in
                let pair = s.arrayValue ?? []
                let id = slotText(pair.first), title = pair.count > 1 ? pair[1] : nil
                return truthy(title) ? say("stage", ["id": id, "title": slotText(title)]) : id
            }.joined(separator: list)]))
        }
        if viewsRight, !v.isDisjoint(with: ["see", "put"]), tests {
            // build.names: each passed input's own views (facts params' views), then the views drawn from a run when run is a verb.
            var each = passed.compactMap { p -> String? in
                let views = strings(p["views"])
                return views.isEmpty ? nil : say("viewsOf", ["name": slotText(p["name"]), "views": views.joined(separator: wordJoin)])
            }
            let norun = Set(strings(f["views"]?["norun"]))
            let ran = v.contains("run") ? strings(f["views"]?["run"]).filter { !norun.contains($0) } : []
            if !ran.isEmpty { each.append(say("viewsRun", ["views": ran.joined(separator: wordJoin)])) }
            if !each.isEmpty { out.append(say("views", ["views": each.joined(separator: items)])) }
        }
        if v.contains("put") {
            out.append(say("own", ["what": say(viewsRight ? (walks ? "ownWalk" : "ownLesson") : "ownInterview")]))
            if viewsRight {
                // build.names: a view a put can take with no input behind it reads a type, or reads values by their look (no alias,
                // no card); then the teach words of those views that have them.
                let own = format.views.filter { $0.type != nil || ($0.alias == nil && $0.form != "card") }
                out.append(say("ownViews", ["views": own.map(\.word).joined(separator: wordJoin)]))
                let taught = own.compactMap { view in format.viewTeach[view.word].map { say("viewTeach", ["view": view.word, "teach": $0]) } }
                if !taught.isEmpty { out.append(say("viewsTeach", ["views": taught.joined(separator: items)])) }
            }
        }
        if v.contains("highlight") {
            out.append(say("tones", ["tones": format.tones.joined(separator: wordJoin)]))
        }
        if v.contains("picture"), !pictures.isEmpty {
            out.append(say("pictures", ["pictures": pictures.joined(separator: list)]))
        }
        if v.contains("note"), !v.isDisjoint(with: ["pointer", "highlight", "bracket", "cross", "arrow", "callout"]) {
            out.append(say("reach"))
        }
        return out
    }
}
