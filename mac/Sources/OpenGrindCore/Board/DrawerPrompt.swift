import Foundation

/// The drawer's prompt: the app's `Resources/Prompts/drawer.md` filled with the drawer's session sheet, the
/// outline of its reply, the format's rules and the minimal replies the budget leaves room for. Rendered from `SheetFacts` and
/// the bundled copies of formats/figure.schema.json, figure.json, cues.json and drawer.json alone, byte for byte the same as
/// mac/tools/board-bench/sheet.py's `drawer_prompt`; the conformance files under jobs/verify/conformance/sheets/drawer prove it.
///
/// The minimal replies are not searched for here: the search's judge is the format's whole figure check, which only the
/// reference holds. formats/drawer.json keeps what it finds for each room and each way values reach a figure.
public enum DrawerPrompt {
    /// What the whole drawer instruction may cost, in tokens, and how they are counted without a tokenizer (sheet.py's
    /// DRAWER_TOKENS and CHARACTERS_PER_TOKEN). Characters are Unicode scalars, as Python's `len` counts them.
    public static let tokens = 2500
    public static let charactersPerToken = 4

    public enum Failure: Error, CustomStringConvertible {
        case format(String)
        public var description: String { switch self { case .format(let why): "drawer prompt: \(why)" } }
    }

    /// The filled template: the sheet, the shape with as many minimal replies as the budget leaves room for (the first always),
    /// the request and the numbers the learner said.
    public static func text(facts: SheetFacts, room: BoardRoom, request: String, said: String) throws -> String {
        let format = try DrawerFormat.load()
        let template = try PromptLibrary.template(named: "drawer")
        let base = ["SHEET": try drawerSheet(facts: facts, room: room), "REQUEST": request, "SAID": said]
        func fill(_ shape: String) throws -> String {
            try PromptLibrary.render(template, name: "drawer", values: base.merging(["SHAPE": shape]) { $1 })
        }
        let channel = channel(facts.has)
        let head = try format.outline(hidden: Set(try format.refused(room: room, channel: channel))) + (try format.rules())
        var shown: [String] = []
        for reply in try format.replies(room: room, channel: channel) {
            if !shown.isEmpty, try fill(shape(head, shown + [reply])).unicodeScalars.count > tokens * charactersPerToken { break }
            shown.append(reply)
        }
        return try fill(shape(head, shown))
    }

    private static func shape(_ head: String, _ shown: [String]) -> String {
        guard !shown.isEmpty else { return head }
        return head + "MINIMAL REPLIES, made by code, that the check passes here. Each value is a meta-token, the name of its field or "
            + "kind: put yours in its place.\n" + shown.map { $0 + "\n" }.joined()
    }

    /// How values reach a figure for a question like this (`formats/figure.json` numbers.channels).
    public static func channel(_ has: BoardHas) -> String {
        has.tests ? "tests" : has.estimates ? "estimates" : "neither"
    }

    /// The drawer's session sheet, from the question's facts alone.
    public static func drawerSheet(facts: SheetFacts, room: BoardRoom) throws -> String {
        let format = try DrawerFormat.load()
        let has = facts.has
        var out = ["SESSION SHEET. Made by code for this question and this room."]
        out.append("Room: \(room.rawValue). \(format.cues["rights"]?["rooms"]?[room.rawValue]?.string ?? "")")
        guard CueReader.rights(room: room, has: has).contains("draw") else {
            out.append("The drawer is never asked in this room.")
            return out.joined(separator: "\n") + "\n"
        }
        out.append("Values: " + (format.figure["numbers"]?["channels"]?[channel(has)]?.string ?? ""))
        let json = facts.json
        let estimates = (json["assumptions"]?.arrayValue ?? []) + (json["formulas"]?.arrayValue ?? [])
        if has.estimates, !estimates.isEmpty {
            out.append("Estimates you may bind, each as one placeholder: " + estimates.map { e in
                let id = e["id"]?.stringValue ?? ""
                let label = e["label"]?.stringValue ?? ""
                return "{{" + id + "}}" + " (\(label.isEmpty ? id : label))"
            }.joined(separator: ", ") + ".")
        } else {
            out.append("Estimates you may bind: none.")
        }
        let nets = (json["figures"]?.arrayValue ?? []).filter { !($0["nodes"]?.arrayValue ?? []).isEmpty }
        if !nets.isEmpty {
            out.append("Figures of this question, for of: a node or an actor with of and an id takes that node's words. "
                       + nets.map { f in
                           "\(f["id"]?.stringValue ?? "") has " + (f["nodes"]?.arrayValue ?? []).compactMap(\.stringValue).joined(separator: " ")
                       }.joined(separator: "; ") + ".")
        } else {
            out.append("Figures of this question, for of: none.")
        }
        let library = (json["pictures"]?.arrayValue ?? []).compactMap(\.stringValue)
        out.append("Pictures from the library that this question's own text names, for a picture item, a node or a sketch's pic: "
                   + (library.isEmpty ? "none" : library.joined(separator: " ")) + ". Any other box is drawn plain.")
        return out.joined(separator: "\n") + "\n"
    }

    /// The SHAPE section: the outline, the format's rules, and the minimal replies shown (each one line of compact JSON).
    public static func shapeText(shown: [String] = [], hidden: Set<String> = []) throws -> String {
        shape(try outlineText(hidden: hidden) + rulesText(), shown)
    }

    /// The outline of the drawer's reply, made from formats/figure.schema.json's drawn. hidden: the reply's own fields this
    /// session refuses a drawer outright, left out with all that only they reach.
    public static func outlineText(hidden: Set<String> = []) throws -> String {
        try DrawerFormat.load().outline(hidden: hidden)
    }

    /// What the outline can't say, from formats/figure.json: what each mark takes, the address grammar and the sketch's.
    public static func rulesText() throws -> String {
        try DrawerFormat.load().rules()
    }

    /// The minimal reply of a form in a room and channel, as compact JSON, or nil when no figure of that form passes there.
    public static func minimalInstance(form: String, room: BoardRoom, channel: String) throws -> String? {
        let format = try DrawerFormat.load()
        return try format.replyValues(room: room, channel: channel).first { $0["form"]?.string == form }.map(pythonJSON)
    }

    /// The minimal replies this room and question allow, in the order of the forms, as compact JSON.
    public static func allowedInstances(room: BoardRoom, facts: SheetFacts) throws -> [String] {
        try DrawerFormat.load().replies(room: room, channel: channel(facts.has))
    }

    /// The reply's own fields this room and question refuse a drawer outright, sorted.
    public static func refusedFields(room: BoardRoom, facts: SheetFacts) throws -> [String] {
        try DrawerFormat.load().refused(room: room, channel: channel(facts.has))
    }
}

// MARK: - The format files

private struct DrawerFormat: Sendable {
    let defs: [(String, SheetJSON)]
    let drawn: SheetJSON
    let figure: SheetJSON
    let cues: SheetJSON
    let drawer: SheetJSON
    let formWords: [String]
    let namedTexts: [String]

    private static let shared: Result<DrawerFormat, any Error> = Result {
        try DrawerFormat(
            schema: SheetJSON.parse(BoardFormats.data("figure.schema")), figure: SheetJSON.parse(BoardFormats.data("figure")),
            cues: SheetJSON.parse(BoardFormats.data("cues")), drawer: SheetJSON.parse(BoardFormats.data("drawer")))
    }

    static func load() throws -> DrawerFormat { try shared.get() }

    init(schema: SheetJSON, figure: SheetJSON, cues: SheetJSON, drawer: SheetJSON) throws {
        guard let defs = schema["$defs"], let drawn = defs["drawn"] else { throw DrawerPrompt.Failure.format("figure.schema.json has no $defs.drawn") }
        self.defs = defs.pairs
        self.drawn = drawn
        self.figure = figure
        self.cues = cues
        self.drawer = drawer
        formWords = drawn["properties"]?["form"]?["enum"]?.array.compactMap(\.string) ?? []
        namedTexts = self.defs.filter { $0.1["type"]?.string == "string" }.map(\.0)
    }

    func def(_ name: String) throws -> SheetJSON {
        guard let node = defs.first(where: { $0.0 == name })?.1 else { throw DrawerPrompt.Failure.format("no $defs.\(name)") }
        return node
    }

    // MARK: Replies

    func channelOf(room: BoardRoom, channel: String) throws -> SheetJSON {
        guard let found = drawer["rooms"]?[room.rawValue]?[channel] else {
            throw DrawerPrompt.Failure.format("drawer.json has no rooms.\(room.rawValue).\(channel)")
        }
        return found
    }

    func replyValues(room: BoardRoom, channel: String) throws -> [SheetJSON] {
        try channelOf(room: room, channel: channel)["replies"]?.array ?? []
    }

    func replies(room: BoardRoom, channel: String) throws -> [String] {
        try replyValues(room: room, channel: channel).map(pythonJSON)
    }

    func refused(room: BoardRoom, channel: String) throws -> [String] {
        try channelOf(room: room, channel: channel)["refused"]?.array.compactMap(\.string) ?? []
    }

    // MARK: Outline

    func kind(_ node: SheetJSON, _ used: inout [String]) throws -> String {
        if let ref = refName(node) {
            used.append(ref)
            return meta(ref)
        }
        if let values = node["enum"] { return values.array.map(pythonStr).joined(separator: "|") }
        let type = node["type"]
        if type?.string == "array", let items = node["items"] { return "[" + (try kind(items, &used)) + "]" }
        if type?.string == "object", node["properties"] != nil { return try object(node, &used) }
        // A map by name (a group's given): its keys' kind, then the values a given holds.
        if type?.string == "object" {
            var keys = "TEXT"
            if let names = node["propertyNames"] { keys = try kind(names, &used) }
            return "{" + keys + ": NUMBER|TEXT|[NUMBER]|[TEXT]}"
        }
        if let type, type.array.count == 2, type.array.map(\.string) == ["string", "null"] { return "TEXT|null" }
        switch type?.string {
        case "string": return "TEXT" + (node["pattern"]?.string.map { " matching \($0)" } ?? "")
        case "integer": return "WHOLE"
        case "number": return "NUMBER"
        case "boolean": return "true|false"
        default: throw DrawerPrompt.Failure.format("a schema node of no kind the outline knows")
        }
    }

    func object(_ node: SheetJSON, _ used: inout [String], body: [String] = [], hidden: Set<String> = []) throws -> String {
        let required = Set(node["required"]?.array.compactMap(\.string) ?? [])
        var parts: [String] = [], folded = false
        for (key, sub) in node["properties"]?.pairs ?? [] {
            // drawer false: a field only a writer's figure sets, so the drawer isn't told of it.
            if case .bool(false)? = sub["drawer"] { continue }
            if hidden.contains(key) { continue }
            if body.contains(key) {
                if !folded {
                    parts.append("FORM: BODY")
                    folded = true
                }
                continue
            }
            parts.append("\(key)\(required.contains(key) ? "" : "?"): " + (try kind(sub, &used)))
        }
        return "{" + parts.joined(separator: ", ") + "}"
    }

    func outline(hidden: Set<String>) throws -> String {
        var used: [String] = [], done = Set<String>()
        let forms = formWords.joined(separator: "|")
        var lines = [
            "OUTLINE of the reply, made by code from the schema. A key with ? may be left out, every other key must be "
                + "there, and no other key is taken. A|B is one of them, [X] a list of X, and a word in small letters is written as it stands.",
            "REPLY: " + (try object(drawn, &used, body: formWords, hidden: hidden)).replacingOccurrences(of: "form: " + forms, with: "form: FORM"),
            "FORM: " + forms + ". No other word is a form. The reply holds one body, under the form's word as its key: "
                + "the outline below in capitals, ROW for row and so on.",
        ]
        let bodyNames = formWords.compactMap { drawn["properties"]?[$0].flatMap(refName) }
        var queue = bodyNames + used
        while !queue.isEmpty {
            let name = queue.removeFirst()
            if done.contains(name) || namedTexts.contains(name) { continue }
            done.insert(name)
            var mine: [String] = []
            let node = try def(name)
            // Where the reply may give no values, a group may change none either (its given).
            lines.append("\(meta(name)): " + (node["type"]?.string == "object" ? try object(node, &mine, hidden: hidden.intersection(["given"])) : try kind(node, &mine)))
            queue += mine.filter { !done.contains($0) }
        }
        let reached = wordRuns(lines.joined(separator: "\n"))
        for name in namedTexts where reached.contains(meta(name)) {
            let about = try def(name)["description"]?.string ?? "A text."
            lines.append("\(meta(name)): " + replace(unseenFile, in: firstSentence(about), with: ""))
        }
        let words = wordRuns(lines.joined(separator: "\n"))
        let plain = [("TEXT", "words"), ("WHOLE", "a whole number"), ("NUMBER", "a number")]
        lines.append(plain.filter { $0.0 == "TEXT" || words.contains($0.0) }.map { "\($0.0): \($0.1)." }.joined(separator: " "))
        return lines.joined(separator: "\n") + "\n"
    }

    // MARK: Rules

    func rules() throws -> String {
        var lines: [String] = []
        let marks = (figure["marks"]?.pairs ?? []).filter { if case .object = $0.1 { return $0.1["targets"] != nil }; return false }
        lines.append("MARKS: " + marks.map { key, v in
            let targets = v["targets"]?.numberText ?? ""
            var s = "\(key) takes \(targets) target\((Double(targets) ?? 0) > 1 ? "s" : "")"
            if truthy(v["to"]) { s += " and a to" }
            if truthy(v["text"]) {
                s += ", text ≤\(v["text"]?.numberText ?? "")" + (truthy(v["needsText"]) ? " and required" : "")
            } else {
                s += ", no text"
            }
            return s
        }.joined(separator: "; ") + ".")
        let address = figure["address"]
        let about = address?["about"]?.string ?? ""
        guard let cut = about.range(of: ". ") else { throw DrawerPrompt.Failure.format("figure.json address.about has one sentence") }
        var grammar = "ADDRESS GRAMMAR: " + firstSentence(String(about[cut.upperBound...])) + " "
        grammar += (address?["targets"]?.pairs ?? []).compactMap { name, value -> String? in
            guard let text = value.string, !matchesAtStart(elsewhereOnly, text) else { return nil }
            let sentence = firstSentence(text)
            let head = text.range(of: ": ").map { String(text[..<$0.lowerBound]) } ?? text
            var shortest = head.unicodeScalars.count < sentence.unicodeScalars.count ? head : sentence
            while shortest.hasSuffix(".") { shortest.removeLast() }
            return "\(name): \(shortest)."
        }.joined(separator: " ")
        lines.append(grammar)
        let sketch = figure["sketch"]
        lines.append("SKETCH: the canvas is \(sketch?["canvas"]?.string ?? "") Shapes: \(sketch?["reads"]?.string ?? "")")
        return lines.joined(separator: "\n") + "\n"
    }

    // MARK: Helpers

    func refName(_ node: SheetJSON) -> String? {
        guard let ref = node["$ref"]?.string else { return nil }
        return ref.split(separator: "/", omittingEmptySubsequences: false).last.map(String.init)
    }
}

// MARK: - Python's text rules

/// A description's pointer to a file the drawer never sees, and an address target kept for a stored figure or a cue.
private let unseenFile = try! NSRegularExpression(pattern: #"\s+in (?:formats/)?[a-z-]+\.json\b"#)
private let elsewhereOnly = try! NSRegularExpression(pattern: #"In an? [^:]+ only:"#)

private func replace(_ regex: NSRegularExpression, in text: String, with: String) -> String {
    regex.stringByReplacingMatches(in: text, range: NSRange(text.startIndex..., in: text), withTemplate: with)
}

private func matchesAtStart(_ regex: NSRegularExpression, _ text: String) -> Bool {
    regex.firstMatch(in: text, options: .anchored, range: NSRange(text.startIndex..., in: text)) != nil
}

/// A schema name as a meta-name in capitals: treeNode is TREE_NODE.
private func meta(_ name: String) -> String {
    var out = ""
    var previous: Unicode.Scalar?
    for c in name.unicodeScalars {
        if let p = previous, ("a"..."z").contains(p) || ("0"..."9").contains(p), ("A"..."Z").contains(c) { out += "_" }
        out.unicodeScalars.append(c)
        previous = c
    }
    return out.uppercased()
}

/// The text up to the first ". ", its dot kept.
private func firstSentence(_ text: String) -> String {
    guard let at = text.range(of: ". ") else { return text }
    return String(text[..<text.index(after: at.lowerBound)])
}

/// The words of a text that are whole runs of capitals and underscores starting with a capital: what Python's
/// `\b[A-Z][A-Z_]+\b` finds.
private func wordRuns(_ text: String) -> Set<String> {
    func isWord(_ c: Unicode.Scalar) -> Bool { c == "_" || c.properties.isAlphabetic || c.properties.numericType != nil }
    var out = Set<String>(), run = String.UnicodeScalarView()
    func close() {
        let s = String(run)
        if s.unicodeScalars.count >= 2, let first = s.unicodeScalars.first, ("A"..."Z").contains(first),
           s.unicodeScalars.allSatisfy({ ("A"..."Z").contains($0) || $0 == "_" }) {
            out.insert(s)
        }
        run = String.UnicodeScalarView()
    }
    for c in text.unicodeScalars {
        if isWord(c) { run.append(c) } else { close() }
    }
    close()
    return out
}

private func truthy(_ v: SheetJSON?) -> Bool {
    switch v {
    case nil, .null?: false
    case .bool(let b)?: b
    case .number(let n)?: (Double(n) ?? 0) != 0
    case .string(let s)?: !s.isEmpty
    case .array(let a)?: !a.isEmpty
    case .object(let o)?: !o.isEmpty
    }
}

/// Python's `str` of a JSON scalar in a closed list.
private func pythonStr(_ v: SheetJSON) -> String {
    switch v {
    case .null: "None"
    case .bool(let b): b ? "True" : "False"
    case .number(let n): n
    case .string(let s): s
    default: pythonJSON(v)
    }
}

/// Python's `json.dumps(value, separators=(",", ":"))`: keys in written order, every character past ASCII escaped.
private func pythonJSON(_ v: SheetJSON) -> String {
    switch v {
    case .null: return "null"
    case .bool(let b): return b ? "true" : "false"
    case .number(let n): return n
    case .string(let s): return pythonString(s)
    case .array(let a): return "[" + a.map(pythonJSON).joined(separator: ",") + "]"
    case .object(let pairs): return "{" + pairs.map { pythonString($0.0) + ":" + pythonJSON($0.1) }.joined(separator: ",") + "}"
    }
}

private func pythonString(_ s: String) -> String {
    var out = "\""
    func hex(_ value: UInt32) -> String {
        let h = String(value, radix: 16)
        return "\\u" + String(repeating: "0", count: max(0, 4 - h.count)) + h
    }
    for c in s.unicodeScalars {
        switch c {
        case "\"": out += "\\\""
        case "\\": out += "\\\\"
        case "\n": out += "\\n"
        case "\r": out += "\\r"
        case "\t": out += "\\t"
        case "\u{8}": out += "\\b"
        case "\u{c}": out += "\\f"
        default:
            if c.value >= 0x20, c.value <= 0x7e {
                out.unicodeScalars.append(c)
            } else if c.value > 0xFFFF {
                let v = c.value - 0x10000
                out += hex(0xD800 + (v >> 10)) + hex(0xDC00 + (v & 0x3FF))
            } else {
                out += hex(c.value)
            }
        }
    }
    return out + "\""
}

extension SheetJSON {
    fileprivate var pairs: [(String, SheetJSON)] { if case .object(let p) = self { return p }; return [] }
    fileprivate var numberText: String? { if case .number(let n) = self { return n }; return nil }
}
