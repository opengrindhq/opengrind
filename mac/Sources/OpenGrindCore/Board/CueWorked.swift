import Foundation

/// Worked numbers (`formats/cues.json` reading.worked): integers that are structure, and statements whose working code checks. The
/// reference reading is `jobs/verify/figure_format.py` worked_refusals; the conformance set holds the two to the same answers.
extension CueReader {
    /// The numbers of a typed verb's words that are refused, in written order, each with its hint (tag.checks typed-number).
    /// `worked` is whether the room takes worked: without, no statement is read and only structure is spared.
    public static func workedRefusals(_ words: String, given: Given, worked: Bool) -> [(literal: String, hint: String)] {
        let g = CueGrammar.shared
        let ns = NSMutableString(string: words)
        g.braces.replaceMatches(in: ns, range: NSRange(location: 0, length: ns.length), withTemplate: " ")
        // A power written raised (reading.worked derived).
        let text = Array((ns as String).replacingOccurrences(of: "²", with: "^2").replacingOccurrences(of: "³", with: "^3").unicodeScalars)
        let (tokens, numbers) = WorkedTokens.read(text)
        var known = given
        let bare = "in the words was not given in any form by the learner, the question or your sentence; "
            + (worked ? "a value you worked out goes up only with its working in the same words, from given numbers or results before it, as in "
                + "A x B = C, and code checks it" : "a value worked out from given ones is not shown so")
        var refused: [Int: String] = [:], inStatement = Set<Int>()
        func side(_ s: WorkedStatement.Side) -> String {
            String(String.UnicodeScalarView(text[tokens[s.first].start..<tokens[s.last].end]))
        }
        if worked {
            let reader = WorkedStatement.Reader(tokens: tokens)
            var p = 0
            while p < tokens.count {
                guard reader.operandAt(p), let found = reader.statement(p) else { p += 1; continue }
                p = found.next
                let ops = found.sides.map { $0.node.operands }
                for side in ops { for k in side { inStatement.insert(numbers[tokens[k].item!].start) } }
                let unknown = ops.flatMap { $0 }.filter { !numbers[tokens[$0].item!].known(by: known) }
                guard !unknown.isEmpty else { continue }
                let lone = found.sides.indices.map { ops[$0].count == 1 && found.sides[$0].node.isNumber }
                func refuse(_ hint: String) {
                    for k in unknown where refused[numbers[tokens[k].item!].start] == nil { refused[numbers[tokens[k].item!].start] = hint }
                }
                var loose: Int?
                search: for (i, side) in ops.enumerated() {
                    for k in side where unknown.contains(k) && !(i > 0 && lone[i] && ["=", "≈"].contains(found.relations[i - 1])) {
                        loose = k
                        break search
                    }
                }
                let every = Array(Set(ops.flatMap { $0 })).sorted()
                var lists = every.map { numbers[tokens[$0].item!].values }
                if lists.contains(where: \.isEmpty) {
                    refuse("\(side(found.sides[0])) gives no number")
                    continue
                }
                if lists.reduce(1, { $0 * $1.count }) > 64 { lists = lists.map { Array($0.prefix(1)) } }
                func check(_ choice: [Int: Double]) -> (Int?, [Double?]) {
                    let vals = found.sides.map { $0.node.value(choice) }
                    for (i, rel) in found.relations.enumerated() {
                        let loneSide = lone[i + 1] ? (numbers[tokens[ops[i + 1][0]].item!], vals[i + 1]) : nil
                        if !holds(rel, vals[i], vals[i + 1], loneSide, derived: true) { return (i, vals) }
                    }
                    return (nil, vals)
                }
                var choices: [[Double]] = [[]]
                for list in lists { choices = choices.flatMap { c in list.map { c + [$0] } } }
                // A statement that holds goes up, whichever of its numbers were given: true arithmetic is never refused, and its
                // numbers are given from then on (reading.worked derived).
                if choices.contains(where: { check(Dictionary(uniqueKeysWithValues: zip(every, $0))).0 == nil }) {
                    for k in unknown {
                        let item = numbers[tokens[k].item!]
                        known.values += item.forms
                        known.literals.insert(item.literal.replacingOccurrences(of: ",", with: ""))
                    }
                    continue
                }
                if let loose {
                    refuse("\(numbers[tokens[loose].item!].literal) is a number the working in the words works from, and each one it works "
                        + "from must be given or the result of a statement earlier in the words")
                    continue
                }
                let (failed, vals) = check(Dictionary(uniqueKeysWithValues: every.map { ($0, numbers[tokens[$0].item!].values[0]) }))
                let i = failed ?? 0
                var hint: String
                if vals[i] == nil || vals[i + 1] == nil {
                    hint = "\(side(found.sides[vals[i] == nil ? i : i + 1])) gives no number"
                } else if ["=", "≈"].contains(found.relations[i]) {
                    hint = "\(side(found.sides[i])) comes to \(workedText(vals[i]!)), not \(side(found.sides[i + 1]))"
                } else {
                    hint = "\(side(found.sides[i])) \(found.relations[i]) \(side(found.sides[i + 1])) does not hold, as \(side(found.sides[i])) comes to \(workedText(vals[i]!))"
                }
                refuse(hint + ": a statement in the words must hold, so write what its working comes to, a rounded value marked with ≈")
            }
        }
        // A number neither given nor in a statement follows by plain arithmetic from the words' other numbers (reading.worked derived).
        var mine = numbers.filter { !$0.structure && refused[$0.start] == nil && (inStatement.contains($0.start) || $0.known(by: known)) }
            .flatMap(\.values)
        for item in numbers where !item.structure && refused[item.start] == nil && !inStatement.contains(item.start) {
            if item.known(by: known) { continue }
            let before = String(String.UnicodeScalarView(text[..<item.start]))
            let approx = before.range(of: #"(?:≈|~|\babout|\baround|\broughly|\bnearly)\s*$"#, options: [.regularExpression, .caseInsensitive]) != nil
            if worked && derivable(item, words: mine, pool: known.values, approx: approx) {
                mine += item.values
                continue
            }
            refused[item.start] = "\(item.literal) \(bare)"
        }
        return refused.keys.sorted().map { start in (numbers.first { $0.start == start }!.literal, refused[start]!) }
    }

    /// A value as a statement's hint writes it (reading.worked refused).
    static func workedText(_ v: Double) -> String {
        if abs(v) < 1e15, abs(v - v.rounded()) <= 1e-9 * max(1, abs(v)) { return String(Int64(v.rounded())) }
        return String(format: "%.6g", v)
    }

    /// The given numbers derivation reads at most (reading.worked derived).
    static let derived = 300

    /// Whether a number not given follows by plain arithmetic (reading.worked derived): it is, to the digit it is written to, a
    /// number of `words` or a given one (at most `derived` of those, distinct) rounded, or one of the words' with one of those
    /// added, taken, times or over, rounded either way; with ≈ or about before it (`approx`), within a twentieth of one of those.
    /// Two given numbers alone reach too much to stand for a working, unless they make a number with a point exactly.
    static func derivable(_ item: WorkedNumber, words: [Double], pool: [Double], approx: Bool = false) -> Bool {
        guard !item.values.isEmpty else { return false }
        var plain = ""
        for scalar in item.literal.unicodeScalars where scalar != "," {
            if scalar.properties.numericType == .decimal, let v = scalar.properties.numericValue { plain += String(Int(v)) } else { plain.unicodeScalars.append(scalar) }
        }
        let step = plain.firstIndex(of: ".").map { pow(10, -Double(plain[plain.index(after: $0)...].count)) } ?? 1
        var others: [Double] = []
        for v in words + pool where !others.contains(v) {
            others.append(v)
            if others.count == derived { break }
        }
        for v in item.values {
            let unit = step * ((item.base ?? 0) != 0 ? abs(v / item.base!) : 1)
            // x rounded down or up to v's digit: within a unit, and x itself when x is already on that digit.
            func near(_ x: Double?) -> Bool {
                guard let x else { return false }
                let tiny = 1e-9 * max(abs(v), abs(x))
                return abs(v - x) <= tiny || abs(v - x) < unit - tiny
            }
            if others.contains(where: { near($0) }) || (approx && others.contains { abs(v - $0) <= abs($0) / 20 }) { return true }
            for a in words {
                for b in others {
                    if near(a + b) || near(a - b) || near(b - a) || near(a * b) || near(b != 0 ? a / b : nil) || near(a != 0 ? b / a : nil) {
                        return true
                    }
                }
            }
            // A number with a point that two given ones make exactly: a decimal that exact is no accident.
            if plain.contains(".") {
                for a in others {
                    for b in others where same(v, a + b) || same(v, a - b) || same(v, a * b) || (b != 0 && same(v, a / b)) {
                        return true
                    }
                }
            }
        }
        return false
    }

    static func holds(_ rel: String, _ a: Double?, _ b: Double?, _ lone: (WorkedNumber, Double?)?, derived: Bool = false) -> Bool {
        guard let a, let b else { return false }
        // A number written rounded stands for its value rounded (reading.worked derived).
        let rel = rel == "=" && derived && lone.map({ $0.0.rounded }) == true ? "≈" : rel
        switch rel {
        case "=": return same(a, b)
        case "≈":
            guard let (item, value) = lone, let value else { return same(a, b) }
            let ratio = (item.base ?? 0) != 0 ? value / item.base! : 1
            return abs(a - b) <= item.unit * abs(ratio) / 2 + 1e-9 * max(abs(a), abs(b))
        case "<", "≤": return a < b || (same(a, b) && rel == "≤")
        default: return a > b || (same(a, b) && rel == "≥")
        }
    }
}

/// One number in digits of a typed verb's words (reading.worked tokens).
struct WorkedNumber {
    var literal: String
    var start: Int
    var end: Int
    var base: Double?
    /// The values reading.forms after gives it, for matching given ones.
    var forms: [Double]
    var time: [Double]?
    var structure: Bool
    /// Its values as an operand: with a word of scale, or over 100 after a %.
    var values: [Double] = []

    /// Whether it is written rounded (reading.worked derived): with a decimal point, or a word of scale after it.
    var rounded: Bool { literal.contains(".") || !(values.count == 1 && base != nil && values[0] == base!) }

    /// Whether it is given (reading.forms match and constant).
    func known(by given: CueReader.Given) -> Bool {
        if given.literals.contains(literal.replacingOccurrences(of: ",", with: "")) { return true }
        if forms.contains(where: { v in given.values.contains { CueReader.same(v, $0) } }) { return true }
        let sizes = CueGrammar.shared.time.values.flatMap { $0 }
        if let time, forms.contains(where: { v in time.contains { t in sizes.contains { $0 > t && CueReader.same(v * t, $0) } } }) { return true }
        return false
    }

    /// A unit of its last significant digit written (reading.worked check).
    var unit: Double {
        var plain = ""
        for scalar in literal.unicodeScalars {
            if scalar.properties.numericType == .decimal, let v = scalar.properties.numericValue { plain += String(Int(v)) }
            else if scalar != "," { plain.unicodeScalars.append(scalar) }
        }
        if let dot = plain.firstIndex(of: ".") { return pow(10, -Double(plain[plain.index(after: dot)...].count)) }
        let stripped = plain.reversed().drop { $0 == "0" }
        return stripped.isEmpty ? 1 : pow(10, Double(plain.count - stripped.count))
    }
}

/// A token of the words (reading.worked tokens).
struct WorkedToken {
    enum Kind { case num, op, rel, open, close, word, stop }
    var kind: Kind
    /// The operator or relation it names, and whether it was written as a word.
    var sign: String = ""
    var isWord = false
    /// The index of its number, for an operand.
    var item: Int?
    var start: Int
    var end: Int
}

enum WorkedTokens {
    static func isLetter(_ c: Unicode.Scalar) -> Bool { ("a"..."z").contains(c) || ("A"..."Z").contains(c) }
    static func isNameChar(_ c: Unicode.Scalar) -> Bool { isLetter(c) || c == "_" }
    static func isDigit(_ c: Unicode.Scalar) -> Bool { c.properties.numericType == .decimal || c.properties.numericType == .digit }

    /// A run of [A-Za-z_][A-Za-z0-9_]* at i, or nil.
    static func wordRun(_ text: [Unicode.Scalar], _ i: Int) -> String? {
        guard i < text.count, isNameChar(text[i]) else { return nil }
        var j = i + 1
        while j < text.count, isNameChar(text[j]) || ("0"..."9").contains(text[j]) { j += 1 }
        return String(String.UnicodeScalarView(text[i..<j]))
    }

    static func lettersAt(_ text: [Unicode.Scalar], _ i: Int) -> String? {
        var j = i
        while j < text.count, isLetter(text[j]) { j += 1 }
        return j > i ? String(String.UnicodeScalarView(text[i..<j])) : nil
    }

    static func isTime(_ word: String) -> Bool { CueReader.listed(CueGrammar.shared.time, word) != nil }

    /// Whether letters right after an integer of so many digits make it structure.
    static func namedBy(_ letters: String, digits: Int) -> Bool {
        if isTime(letters) { return false }
        return CueReader.listed(CueGrammar.shared.scale, letters) == nil
            || (letters.unicodeScalars.count == 1 && ("a"..."z").contains(letters.unicodeScalars.first!) && digits == 1)
    }

    /// Whether a name ends right before `end`.
    static func nameEnds(_ text: [Unicode.Scalar], at end: Int) -> Bool {
        var i = end
        while i > 0, isNameChar(text[i - 1]) { i -= 1 }
        if i == end { return false }
        if i > 0, isDigit(text[i - 1]) {
            var j = i
            while j > 0, isDigit(text[j - 1]) { j -= 1 }
            let letters = String(String.UnicodeScalarView(text[i..<end]))
            return !letters.contains("_") && namedBy(letters, digits: i - j)
        }
        return true
    }

    /// Whether the number text[start..<end] is structure (reading.worked structure).
    static func structure(_ text: [Unicode.Scalar], _ start: Int, _ end: Int) -> Bool {
        let g = CueGrammar.shared
        if text[start..<end].contains(where: { $0 == "." || $0 == "," }) { return false }
        var a = start, b = end
        while a > 0, !text[a - 1].properties.isWhitespace { a -= 1 }
        while b < text.count, !text[b].properties.isWhitespace { b += 1 }
        guard text[a..<b].contains(where: { g.joins.contains($0) || g.brackets.contains($0) }) else { return false }
        if let after = lettersAt(text, end) { return namedBy(after, digits: end - start) }
        if start > 0, g.joins.contains(text[start - 1]), nameEnds(text, at: start - 1) { return true }
        if end < text.count, g.joins.contains(text[end]), end + 1 < text.count, isNameChar(text[end + 1]), let word = wordRun(text, end + 1) {
            return !(text[end] == "/" && isTime(word))
        }
        return false
    }

    /// The words as tokens, and every number of them in order.
    static func read(_ text: [Unicode.Scalar]) -> ([WorkedToken], [WorkedNumber]) {
        let g = CueGrammar.shared
        let plain = String(String.UnicodeScalarView(text))
        var numbers: [WorkedNumber] = [], marks: [Int: (Int, Int)] = [:]
        for m in g.number.matches(in: plain, range: NSRange(plain.startIndex..., in: plain)) {
            guard let range = Range(m.range, in: plain) else { continue }
            let us = plain.unicodeScalars
            let start = us.distance(from: us.startIndex, to: range.lowerBound.samePosition(in: us) ?? us.startIndex)
            let end = us.distance(from: us.startIndex, to: range.upperBound.samePosition(in: us) ?? us.endIndex)
            let literal = String(String.UnicodeScalarView(text[start..<end]))
            let base = CueReader.digitsValue(literal)
            let word = CueReader.wordAfter(text, end)
            let factors = word.flatMap { CueReader.listed(g.scale, $0) }
            let forms = base.map { b in factors.map { $0.map { b * $0 } } ?? [b] } ?? []
            var item = WorkedNumber(literal: literal, start: start, end: end, base: base, forms: forms,
                                    time: base == nil ? nil : word.flatMap { CueReader.listed(g.time, $0) }, structure: structure(text, start, end))
            if !item.structure {
                let percent = end < text.count && text[end] == "%"
                var stop = percent ? end + 1 : end
                if let word, factors != nil, !percent {
                    stop += (stop < text.count && text[stop] == " " ? 1 : 0) + word.unicodeScalars.count
                }
                item.values = base.map { b in percent ? [b / 100] : factors.map { $0.map { b * $0 } } ?? [b] } ?? []
                marks[start] = (numbers.count, stop)
            }
            numbers.append(item)
        }
        let signs = (Array(g.operators.keys) + Array(g.relations.keys)).filter { wordRun(Array($0.unicodeScalars), 0) != $0 }
            .sorted { $0.unicodeScalars.count > $1.unicodeScalars.count }
        var out: [WorkedToken] = [], i = 0
        while i < text.count {
            let ch = text[i]
            if let (index, stop) = marks[i] {
                out.append(WorkedToken(kind: .num, item: index, start: i, end: stop))
                i = stop
                continue
            }
            if ch.properties.isWhitespace || ch.properties.generalCategory == .currencySymbol { i += 1; continue }
            if ch == "(" || ch == ")" {
                out.append(WorkedToken(kind: ch == "(" ? .open : .close, start: i, end: i + 1))
                i += 1
                continue
            }
            if let run = wordRun(text, i) {
                let w = run.lowercased(), end = i + run.unicodeScalars.count
                if let op = g.operators[w] {
                    out.append(WorkedToken(kind: .op, sign: op, isWord: true, start: i, end: end))
                } else if let rel = g.relations[w] {
                    out.append(WorkedToken(kind: .rel, sign: rel, isWord: true, start: i, end: end))
                } else {
                    out.append(WorkedToken(kind: .word, start: i, end: end))
                }
                i = end
                continue
            }
            if let sign = signs.first(where: { s in
                let sc = Array(s.unicodeScalars)
                return i + sc.count <= text.count && Array(text[i..<(i + sc.count)]) == sc
            }) {
                let n = sign.unicodeScalars.count
                if let op = g.operators[sign] {
                    out.append(WorkedToken(kind: .op, sign: op, start: i, end: i + n))
                } else {
                    out.append(WorkedToken(kind: .rel, sign: g.relations[sign] ?? sign, start: i, end: i + n))
                }
                i += n
                continue
            }
            if isDigit(ch) {
                var j = i
                while j < text.count, text[j].properties.isAlphabetic || text[j].properties.numericType != nil || text[j] == "_" { j += 1 }
                out.append(WorkedToken(kind: .word, start: i, end: j))
                i = j
                continue
            }
            out.append(WorkedToken(kind: .stop, start: i, end: i + 1))
            i += 1
        }
        return (out, numbers)
    }
}

/// A statement read from the tokens (reading.worked statement).
enum WorkedStatement {
    indirect enum Node {
        case num(Int)
        case neg(Node)
        case bin(String, Node, Node)

        var operands: [Int] {
            switch self {
            case .num(let p): [p]
            case .neg(let n): n.operands
            case .bin(_, let a, let b): a.operands + b.operands
            }
        }

        var isNumber: Bool { if case .num = self { true } else { false } }

        func value(_ choice: [Int: Double]) -> Double? {
            switch self {
            case .num(let p): return choice[p]
            case .neg(let n): return n.value(choice).map { -$0 }
            case .bin(let op, let x, let y):
                guard let a = x.value(choice), let b = y.value(choice) else { return nil }
                let v: Double = switch op {
                case "+": a + b
                case "-": a - b
                case "*": a * b
                case "/": a / b
                default: pow(a, b)
                }
                return v.isFinite ? v : nil
            }
        }
    }

    struct Side { var node: Node; var first: Int; var last: Int }
    struct NoStatement: Error {}

    struct Reader {
        let tokens: [WorkedToken]

        func kind(_ p: Int, _ kinds: WorkedToken.Kind...) -> Bool { p < tokens.count && kinds.contains(tokens[p].kind) }
        func minus(_ p: Int) -> Bool { kind(p, .op) && tokens[p].sign == "-" && !tokens[p].isWord }

        func operandAt(_ p: Int) -> Bool { kind(p, .num, .open) || (minus(p) && operandAt(p + 1)) }

        func units(_ p: Int) -> Int {
            var p = p
            while p < tokens.count, tokens[p].kind == .word || ((tokens[p].kind == .op || tokens[p].kind == .rel) && tokens[p].isWord && !operandAt(p + 1))
                || (tokens[p].kind == .op && tokens[p].sign == "/" && !tokens[p].isWord && kind(p + 1, .word)) {
                p += 1
            }
            return p
        }

        func binary(_ p: Int, _ ops: [String]) throws -> Bool {
            guard kind(p, .op), ops.contains(tokens[p].sign) else { return false }
            if operandAt(p + 1) { return true }
            if !tokens[p].isWord { throw NoStatement() }
            return false
        }

        func sum(_ p: Int) throws -> (Node, Int, Int) {
            var (node, p, last) = try product(p)
            while try binary(p, ["+", "-"]) {
                let op = tokens[p].sign
                let (right, q, l) = try product(p + 1)
                node = .bin(op, node, right); p = q; last = l
            }
            return (node, p, last)
        }

        func product(_ p: Int) throws -> (Node, Int, Int) {
            var (node, p, last) = try unary(p)
            while try binary(p, ["*", "/"]) {
                let op = tokens[p].sign
                let (right, q, l) = try unary(p + 1)
                node = .bin(op, node, right); p = q; last = l
            }
            return (node, p, last)
        }

        func unary(_ p: Int) throws -> (Node, Int, Int) {
            if minus(p), operandAt(p + 1) {
                let (node, q, last) = try unary(p + 1)
                return (.neg(node), q, last)
            }
            return try power(p)
        }

        func power(_ p: Int) throws -> (Node, Int, Int) {
            var (node, p, last) = try primary(p)
            if try binary(p, ["^"]) {
                let (right, q, l) = try unary(p + 1)
                node = .bin("^", node, right); p = q; last = l
            }
            return (node, p, last)
        }

        func primary(_ p: Int) throws -> (Node, Int, Int) {
            if kind(p, .num) { return (.num(p), units(p + 1), p) }
            if kind(p, .open) {
                let (node, q, _) = try sum(p + 1)
                guard kind(q, .close) else { throw NoStatement() }
                return (node, units(q + 1), q)
            }
            throw NoStatement()
        }

        func statement(_ p: Int) -> (sides: [Side], relations: [String], next: Int)? {
            if p > 0, tokens[p - 1].kind == .op, !tokens[p - 1].isWord { return nil }
            do {
                let (first, q0, last0) = try sum(p)
                var sides = [Side(node: first, first: p, last: last0)], rels: [String] = [], q = q0
                while kind(q, .rel) {
                    var r = q
                    while kind(r, .rel) { r += 1 }
                    if !operandAt(r) { break }
                    let found = tokens[q..<r].map(\.sign)
                    let rel = found.first { ["<", ">", "≤", "≥"].contains($0) } ?? (found.contains("≈") ? "≈" : "=")
                    let (node, q2, last) = try sum(r)
                    sides.append(Side(node: node, first: r, last: last))
                    rels.append(rel)
                    q = q2
                }
                return rels.isEmpty ? nil : (sides, rels, q)
            } catch {
                return nil
            }
        }
    }
}
