import Foundation
import OpenGrindCore

/// The data kinds of `figures.yaml` drawn as SVG, in the figure classes the statement themes
/// (`FigureSanitizer.themedClasses`), and the default figure a question gets when it has none.
///
/// Every drawing is laid out on a 400-wide canvas, as the hand-drawn ones are, so the page
/// scales all of them alike: labels are 12 to 14 units, which is about 11 to 16 points at the
/// column widths the statement pane has. A drawing that would need smaller text returns nil
/// instead of an unreadable picture.
enum FigureDrawing {
    // MARK: - Entry points

    /// The SVG for one data figure of a question, or nil when its kind isn't drawn here, the
    /// parameter it names isn't there, or the example is too big to read at this size.
    static func svg(for figure: CatalogQuestion.Figure, signature: CatalogSignature?, examples: [CatalogQuestion.Test]) -> String? {
        guard let test = examples.first(where: { $0.id == figure.test }) else { return nil }
        let marks = figure.marks ?? []
        if figure.kind == "calls" {
            return calls(signature: signature, test: test, limit: 14).map { compose([Part(name: nil, drawing: $0)]) }
        }
        guard let kind = Kind(rawValue: figure.kind),
              let drawing = resolve(kind, named: figure.value, signature: signature, test: test, marks: marks,
                                    directed: figure.directed ?? false, limit: 16)
        else { return nil }
        return compose([Part(name: nil, drawing: drawing)])
    }

    /// One figure drawn from Example 1 and the signature alone, for a question with no
    /// `figures.yaml`. No marks, and no words but the data's: the caption names the example and
    /// its values, the alt text says what is drawn.
    ///
    /// Only the shapes the signature states outright are drawn: a tree, a linked list, a grid
    /// (`grid<…>`), a plain list of values or a string, and the calls of a class. A bare
    /// `list<list<int>>` may be edges, intervals or a matrix, and the signature doesn't say, so
    /// it gets nothing. A lone number gets nothing either. A list or string is drawn only from
    /// `defaultSequenceSize` values: a shorter one is as clear in the example's text as in boxes.
    ///
    /// How many values a plain list, or characters a string, a default figure draws. Under five the
    /// example's own text already shows it at a glance; over 24 it needs two rows of cells too small
    /// to be worth more than the text.
    static let defaultSequenceSize = 5...24

    static func defaultFigure(signature: CatalogSignature?, examples: [CatalogQuestion.Test]) -> (kind: String, figure: StatementFigure)? {
        guard let signature, let test = examples.first else { return nil }
        let id = test.id
        if signature.kind == "class" {
            guard let drawing = calls(signature: signature, test: test, limit: 10) else { return nil }
            let svg = compose([Part(name: nil, drawing: drawing)])
            return ("calls", StatementFigure(
                id: "\(id)-calls", svg: svg,
                caption: "Example 1: the calls made to \(signature.name) and what each returns.",
                alt: callsAlt(signature: signature, test: test)))
        }
        var parts: [Part] = []
        var captions: [String] = []
        var alts: [String] = []
        var kinds: [Kind] = []
        for param in signature.params ?? [] where parts.count < 2 {
            guard param.passed != false, let kind = Kind.stated(by: param.type), let value = test.args[param.name],
                  kind == .array || kind == .string ? defaultSequenceSize.contains(sequenceSize(value)) : true,
                  let drawing = render(kind, value: value, answer: nil, marks: [], directed: false, limit: 12, label: nil)
            else { continue }
            parts.append(Part(name: param.name, drawing: drawing))
            captions.append(caption(param.name, value, kind))
            alts.append(describe(param.name, value, kind))
            kinds.append(kind)
        }
        guard !parts.isEmpty, let first = kinds.first else { return nil }
        // One drawing needs no label; two do, to tell which is which.
        if parts.count == 1 { parts[0].name = nil }
        let svg = compose(parts)
        let kindName = kinds.count == 1 ? first.rawValue : kinds.map(\.rawValue).joined(separator: "+")
        return (kindName, StatementFigure(
            id: "\(id)-\(first.rawValue)", svg: svg, caption: "Example 1: " + captions.joined(separator: ", "),
            alt: alts.joined(separator: " ")))
    }

    // MARK: - Kinds

    enum Kind: String {
        case array, grid, tree, linked, string, graph, intervals

        /// The kind a signature type states outright, or nil when it doesn't say.
        static func stated(by type: String) -> Kind? {
            let t = type.trimmingCharacters(in: .whitespaces)
            if t.hasPrefix("tree<") { return .tree }
            if t.hasPrefix("linked<") { return .linked }
            if t == "grid<int>" || t == "grid<char>" || t == "grid<long>" { return .grid }
            if t == "graph" { return .graph }
            if t == "string" { return .string }
            if ["list<int>", "list<long>", "list<double>", "list<string>", "list<char>", "list<bool>"].contains(t) { return .array }
            return nil
        }

        /// Whether a parameter of this signature type could be what an author of this kind means
        /// when the figure doesn't name one.
        func accepts(type: String) -> Bool {
            let t = type.trimmingCharacters(in: .whitespaces)
            switch self {
            case .tree: return t.hasPrefix("tree<")
            case .linked: return t.hasPrefix("linked<")
            case .grid: return t.hasPrefix("grid<") || t.hasPrefix("list<list<")
            case .graph: return t == "graph" || t.hasPrefix("list<list<")
            case .intervals: return t.hasPrefix("list<list<")
            case .string: return t == "string"
            case .array: return t.hasPrefix("list<") && !t.hasPrefix("list<list<")
            }
        }
    }

    struct Drawing {
        var body: String
        var height: Double
        var arrow = false
    }

    struct Part {
        var name: String?
        var drawing: Drawing
    }

    /// The drawing of the parameter a figure names, or of the first one the signature's types allow.
    private static func resolve(_ kind: Kind, named name: String?, signature: CatalogSignature?, test: CatalogQuestion.Test,
                                marks: [CatalogQuestion.Figure.Mark], directed: Bool, limit: Int) -> Drawing? {
        let candidates: [String]
        if let name {
            candidates = [name]
        } else if let signature {
            candidates = (signature.params ?? []).filter { kind.accepts(type: $0.type) }.map(\.name)
        } else {
            candidates = test.args.objectValue?.keys.sorted() ?? []
        }
        for candidate in candidates {
            guard let value = test.args[candidate] else { continue }
            let expected = kind == .grid && returnsGrid(signature) ? test.expected : nil
            if let drawn = render(kind, value: value, answer: expected, marks: marks, directed: directed, limit: limit, label: candidate) {
                return drawn
            }
        }
        return nil
    }

    private static func returnsGrid(_ signature: CatalogSignature?) -> Bool {
        guard let returns = signature?.returns else { return false }
        return returns.hasPrefix("grid<") || returns.hasPrefix("list<list<")
    }

    private static func render(_ kind: Kind, value: JSONValue, answer: JSONValue?, marks: [CatalogQuestion.Figure.Mark], directed: Bool,
                               limit: Int, label: String?) -> Drawing? {
        switch kind {
        case .tree: return tree(value, marks: marks)
        case .linked: return linked(value, marks: marks)
        case .grid: return grid(value, answer: answer, label: label, marks: marks, limit: limit)
        case .array: return array(value, marks: marks)
        case .string: return string(value, marks: marks)
        case .intervals: return intervals(value, marks: marks)
        case .graph: return graph(value, marks: marks, directed: directed)
        }
    }

    // MARK: - Words for the caption and the alt text

    /// How many values a list, or characters a string, holds; 0 for anything else.
    private static func sequenceSize(_ value: JSONValue) -> Int {
        value.arrayValue?.count ?? value.stringValue?.count ?? 0
    }

    private static func caption(_ name: String, _ value: JSONValue, _ kind: Kind) -> String {
        let text = CatalogQuestion.render(value)
        if text.count <= 90 { return "\(name) = \(text)" }
        switch kind {
        case .tree: return "\(name), \(treeNodes(value)?.count ?? 0) nodes"
        case .linked: return "\(name), \(value.arrayValue?.count ?? 0) nodes"
        case .grid: return "\(name), \(value.arrayValue?.count ?? 0) rows of \(value.arrayValue?.first?.arrayValue?.count ?? 0)"
        case .array: return "\(name), \(value.arrayValue?.count ?? 0) values"
        case .string: return "\(name), \(value.stringValue?.count ?? 0) characters"
        default: return name
        }
    }

    private static func describe(_ name: String, _ value: JSONValue, _ kind: Kind) -> String {
        switch kind {
        case .tree:
            guard let nodes = treeNodes(value) else { return "" }
            var out = "Binary nodes joined from the top, \(name) being the root, \(nodes[0].label)."
            for node in nodes where node.left != nil || node.right != nil {
                switch (node.left, node.right) {
                case (let l?, let r?): out += " \(node.label) has children \(l.label) and \(r.label)."
                case (let l?, nil): out += " \(node.label) has the left child \(l.label)."
                case (nil, let r?): out += " \(node.label) has the right child \(r.label)."
                default: break
                }
            }
            return out + " The other nodes have no children."
        case .linked:
            let labels = (value.arrayValue ?? []).compactMap(scalarText)
            return "A chain of \(labels.count) nodes, \(name), holding \(labels.joined(separator: ", ")) from first to last, each pointing to the next and the last to nothing."
        case .grid:
            let rows = (value.arrayValue ?? []).map { ($0.arrayValue ?? []).compactMap(scalarText) }
            var out = "A grid, \(name), of \(rows.count) \(rows.count == 1 ? "row" : "rows") and \(rows.first?.count ?? 0) \(rows.first?.count == 1 ? "column" : "columns")."
            for (i, row) in rows.enumerated() { out += " Row \(i + 1): \(row.joined(separator: ", "))." }
            return out
        case .array:
            let labels = (value.arrayValue ?? []).compactMap(scalarText)
            return "A row of \(labels.count) values, \(name), numbered from 0 to \(labels.count - 1): \(labels.joined(separator: ", "))."
        case .string:
            let text = value.stringValue ?? ""
            return "A string, \(name), of \(text.count) characters: \(CatalogQuestion.render(value))."
        default:
            return "\(name): \(CatalogQuestion.render(value))."
        }
    }

    private static func callsAlt(signature: CatalogSignature, test: CatalogQuestion.Test) -> String {
        let rows = callRows(signature: signature, test: test) ?? []
        let lines = rows.enumerated().map { i, row in
            i == 0 ? "First, \(row.call)." : "\(row.call)" + (row.result.map { " returns \($0)." } ?? ".")
        }
        return "The calls made to \(signature.name), one after another. " + lines.joined(separator: " ")
    }

    // MARK: - Canvas

    static let width = 400.0

    static func f(_ v: Double) -> String {
        let s = String(format: "%.1f", v)
        if s.hasSuffix(".0") { let t = String(s.dropLast(2)); return t == "-0" ? "0" : t }
        return s
    }

    static func escaped(_ text: String) -> String {
        text.replacingOccurrences(of: "&", with: "&amp;").replacingOccurrences(of: "<", with: "&lt;").replacingOccurrences(of: ">", with: "&gt;")
    }

    /// Mono text is 0.6 em wide per character, which is how a label's room is worked out.
    static func textWidth(_ chars: Int, _ size: Double) -> Double { Double(chars) * 0.6 * size }

    static func compose(_ parts: [Part]) -> String {
        var body = ""
        var y = 0.0
        for part in parts {
            if let name = part.name {
                body += "<text class=\"mono small label3\" x=\"20\" y=\"\(f(y + 16))\">\(escaped(name))</text>"
                y += 22
            }
            body += y == 0 ? part.drawing.body : "<g transform=\"translate(0 \(f(y)))\">\(part.drawing.body)</g>"
            y += part.drawing.height
        }
        let defs = parts.contains { $0.drawing.arrow }
            ? "<defs><marker id=\"arrow\" viewBox=\"0 0 10 10\" refX=\"8\" refY=\"5\" markerWidth=\"7\" markerHeight=\"7\" orient=\"auto\"><path class=\"label3\" d=\"M 0 1 L 9 5 L 0 9 z\"/></marker></defs>"
            : ""
        return "<svg viewBox=\"0 0 \(f(width)) \(f(y))\">\(defs)\(body)</svg>"
    }

    /// A value as it reads in a cell or a node; nil for lists and objects, which aren't drawn there.
    static func scalarText(_ value: JSONValue) -> String? {
        switch value {
        case .null: return "null"
        case .bool(let b): return b ? "true" : "false"
        case .int(let i): return String(i)
        case .double(let d): return d.rounded() == d && abs(d) < 1e15 ? String(Int64(d)) : String(d)
        case .string(let s): return s.isEmpty ? "\"\"" : (s == " " ? "␣" : s)
        case .array, .object: return nil
        }
    }

    /// The largest text size, of 14, 13 and 12, at which the longest label fits in `room`.
    static func fontSize(fitting chars: Int, in room: Double) -> Double? {
        [14.0, 13.0, 12.0].first { textWidth(chars, $0) <= room }
    }

    private static func fontAttr(_ size: Double) -> String { size == 14 ? "" : " font-size=\"\(f(size))\"" }

    // MARK: - Tree

    final class TreeNodeBox {
        let label: String
        let source: Int
        var left: TreeNodeBox?
        var right: TreeNodeBox?
        var offset = 0.0
        var x = 0.0
        var depth = 0
        init(label: String, source: Int) {
            self.label = label
            self.source = source
        }
    }

    /// The nodes of a level-order list (`[3, 9, 20, null, null, 15, 7]`), root first, in the order
    /// they appear; nil when the list is empty, starts with null or holds something that isn't a value.
    static func treeNodes(_ value: JSONValue) -> [TreeNodeBox]? {
        guard let items = value.arrayValue, !items.isEmpty else { return nil }
        var failed = false
        func make(_ i: Int) -> TreeNodeBox? {
            guard i < items.count, items[i] != .null else { return nil }
            guard let label = scalarText(items[i]) else { failed = true; return nil }
            return TreeNodeBox(label: label, source: i)
        }
        guard let root = make(0) else { return nil }
        var all = [root]
        var queue = [root]
        var head = 0
        var i = 1
        while head < queue.count && i < items.count {
            let parent = queue[head]
            head += 1
            if let l = make(i) { parent.left = l; queue.append(l); all.append(l) }
            i += 1
            if let r = make(i) { parent.right = r; queue.append(r); all.append(r) }
            i += 1
        }
        return failed ? nil : all
    }

    private struct Extent { var lo: Double; var hi: Double }

    /// Lays `node`'s subtree out with its root at 0 and returns how far it reaches to each side at
    /// every level below. Siblings are one unit apart at the least; a parent sits halfway between
    /// its children, and a lone child hangs half a unit to its side.
    private static func place(_ node: TreeNodeBox) -> [Extent] {
        switch (node.left, node.right) {
        case (nil, nil):
            return [Extent(lo: 0, hi: 0)]
        case (let l?, nil):
            l.offset = -0.5
            return [Extent(lo: 0, hi: 0)] + place(l).map { Extent(lo: $0.lo - 0.5, hi: $0.hi - 0.5) }
        case (nil, let r?):
            r.offset = 0.5
            return [Extent(lo: 0, hi: 0)] + place(r).map { Extent(lo: $0.lo + 0.5, hi: $0.hi + 0.5) }
        case (let l?, let r?):
            let lc = place(l), rc = place(r)
            var gap = 1.0
            for k in 0..<min(lc.count, rc.count) { gap = max(gap, lc[k].hi - rc[k].lo + 1) }
            l.offset = -gap / 2
            r.offset = gap / 2
            var out = [Extent(lo: 0, hi: 0)]
            for k in 0..<max(lc.count, rc.count) {
                var lo = Double.infinity, hi = -Double.infinity
                if k < lc.count { lo = min(lo, lc[k].lo - gap / 2); hi = max(hi, lc[k].hi - gap / 2) }
                if k < rc.count { lo = min(lo, rc[k].lo + gap / 2); hi = max(hi, rc[k].hi + gap / 2) }
                out.append(Extent(lo: lo, hi: hi))
            }
            return out
        }
    }

    static let maxTreeNodes = 31
    static let maxTreeLevels = 7

    static func tree(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        guard let nodes = treeNodes(value), nodes.count <= maxTreeNodes else { return nil }
        let reach = place(nodes[0])
        guard reach.count <= maxTreeLevels else { return nil }
        var stack = [nodes[0]]
        while let node = stack.popLast() {
            for child in [node.left, node.right].compactMap({ $0 }) {
                child.x = node.x + child.offset
                child.depth = node.depth + 1
                stack.append(child)
            }
        }
        let minX = nodes.map(\.x).min() ?? 0, maxX = nodes.map(\.x).max() ?? 0
        let units = maxX - minX
        let chars = nodes.map { $0.label.count }.max() ?? 1
        // The biggest text at which the nodes, at least a node and a hair apart, still fit across the
        // canvas: `rMax` is the widest a node can be when the widest level has them side by side.
        let rMax = min(17, (width - 8 - 3 * units) / (2 * (units + 1)))
        guard let size = [14.0, 13.0, 12.0].first(where: { textWidth(chars, $0) / 2 + 3.5 <= rMax && 10.5 <= rMax }) else { return nil }
        let r = max(10.5, min(rMax, 17))
        let pad = r + 4
        let unit = units == 0 ? 0 : min(52, (width - 2 * pad) / units)
        let rowGap = 2 * r + 16
        func px(_ node: TreeNodeBox) -> Double { width / 2 + (node.x - (minX + maxX) / 2) * unit }
        func py(_ node: TreeNodeBox) -> Double { 10 + r + Double(node.depth) * rowGap }

        let markedNodes = Set(marks.filter { $0.type == "node" || $0.type == "cell" }.flatMap { $0.at ?? [] })
        var pathEdges = Set<[Int]>()
        for mark in marks where mark.type == "path" {
            let at = mark.at ?? []
            for pair in zip(at, at.dropFirst()) { pathEdges.insert([pair.0, pair.1]) }
        }
        for mark in marks where mark.type == "edge" {
            if let a = mark.from, let b = mark.to { pathEdges.insert([a, b]) }
        }
        let pathNodes = Set(marks.filter { $0.type == "path" }.flatMap { $0.at ?? [] })

        var plain = "", picked = "", discs = "", lit = "", texts = ""
        for node in nodes {
            for child in [node.left, node.right].compactMap({ $0 }) {
                let dx = px(child) - px(node), dy = py(child) - py(node)
                let length = (dx * dx + dy * dy).squareRoot()
                let ux = dx / length, uy = dy / length
                let line = "<line x1=\"\(f(px(node) + ux * r))\" y1=\"\(f(py(node) + uy * r))\" x2=\"\(f(px(child) - ux * r))\" y2=\"\(f(py(child) - uy * r))\"/>"
                if pathEdges.contains([node.source, child.source]) || pathEdges.contains([child.source, node.source]) { picked += line } else { plain += line }
            }
            let disc = "<circle cx=\"\(f(px(node)))\" cy=\"\(f(py(node)))\" r=\"\(f(r))\"/>"
            if markedNodes.contains(node.source) || pathNodes.contains(node.source) { lit += disc } else { discs += disc }
            texts += "<text class=\"label\" x=\"\(f(px(node)))\" y=\"\(f(py(node) + size * 0.35))\">\(escaped(node.label))</text>"
        }
        let rows = Double(reach.count)
        let body = "<g class=\"axis\">\(plain)</g><g class=\"line\">\(picked)</g><g class=\"token\">\(discs)</g><g class=\"target\">\(lit)</g>"
            + "<g class=\"mono\" text-anchor=\"middle\"\(fontAttr(size))>\(texts)</g>"
        return Drawing(body: body, height: 20 + 2 * r + (rows - 1) * rowGap)
    }

    // MARK: - Linked list

    static func linked(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        guard let items = value.arrayValue, !items.isEmpty, items.count <= 18 else { return nil }
        let labels = items.compactMap(scalarText)
        guard labels.count == items.count else { return nil }
        let perRow = Int((Double(labels.count) / Double((labels.count + 5) / 6)).rounded(.up))
        let rows = (labels.count + perRow - 1) / perRow
        let chars = labels.map(\.count).max() ?? 1
        guard let size = fontSize(fitting: chars, in: 40) else { return nil }
        let boxW = max(32, textWidth(chars, size) + 14), boxH = 30.0, gap = 20.0, margin = 28.0
        let longest = Double(perRow) * boxW + Double(perRow - 1) * gap + gap + 26
        guard longest <= width - 2 * margin + 16 else { return nil }
        let rowGap = 54.0
        let lit = Set(marks.filter { $0.type == "node" || $0.type == "cell" || $0.type == "path" }.flatMap { $0.at ?? [] }
            + marks.filter { $0.type == "range" }.flatMap { m -> [Int] in
                guard let a = m.from, let b = m.to, a <= b, b - a < 64 else { return [] }
                return Array(a...b)
            })
        var cells = "", picked = "", arrows = "", texts = ""
        for (i, label) in labels.enumerated() {
            let row = i / perRow, col = i % perRow
            let x = margin + Double(col) * (boxW + gap), y = 10 + Double(row) * rowGap
            let rect = "<rect x=\"\(f(x))\" y=\"\(f(y))\" width=\"\(f(boxW))\" height=\"\(f(boxH))\" rx=\"7\"/>"
            if lit.contains(i) { picked += rect } else { cells += rect }
            texts += "<text class=\"label\" x=\"\(f(x + boxW / 2))\" y=\"\(f(y + boxH / 2 + size * 0.35))\">\(escaped(label))</text>"
            let cy = y + boxH / 2
            let last = i == labels.count - 1
            if col < perRow - 1 && !last {
                arrows += "<line x1=\"\(f(x + boxW + 2))\" y1=\"\(f(cy))\" x2=\"\(f(x + boxW + gap - 1))\" y2=\"\(f(cy))\" marker-end=\"url(#arrow)\"/>"
            } else if last {
                arrows += "<line x1=\"\(f(x + boxW + 2))\" y1=\"\(f(cy))\" x2=\"\(f(x + boxW + gap - 1))\" y2=\"\(f(cy))\" marker-end=\"url(#arrow)\"/>"
                texts += "<text class=\"small label3\" x=\"\(f(x + boxW + gap + 4))\" y=\"\(f(cy + 4.5))\" text-anchor=\"start\">null</text>"
            } else {
                // The row is full: go round the end of it and down to the start of the next.
                let right = x + boxW, left = margin
                let mid = y + boxH + (rowGap - boxH) / 2
                arrows += "<path d=\"M \(f(right + 2)) \(f(cy)) L \(f(right + 12)) \(f(cy)) L \(f(right + 12)) \(f(mid)) L \(f(left - 14)) \(f(mid)) L \(f(left - 14)) \(f(cy + rowGap)) L \(f(left - 2)) \(f(cy + rowGap))\" marker-end=\"url(#arrow)\"/>"
            }
        }
        let body = "<g class=\"surface\">\(cells)</g><g class=\"target\">\(picked)</g><g class=\"axis\">\(arrows)</g>"
            + "<g class=\"mono\" text-anchor=\"middle\"\(fontAttr(size))>\(texts)</g>"
        return Drawing(body: body, height: 20 + Double(rows - 1) * rowGap + boxH, arrow: true)
    }

    // MARK: - Array and string

    static func array(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        guard let items = value.arrayValue, !items.isEmpty, items.count <= 36 else { return nil }
        let labels = items.compactMap(scalarText)
        guard labels.count == items.count else { return nil }
        // Wide labels (words) get wider cells and fewer to a row.
        let longest = labels.map(\.count).max() ?? 1
        let need = textWidth(longest, 12) + (longest > 3 ? 14 : 6)
        var perRow = min(12, labels.count)
        while perRow > 1 && (width - 24) / Double(perRow) < need { perRow -= 1 }
        return cells(labels, perRow: perRow, widest: max(44, min(96, need)), marks: marks)
    }

    static func string(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        guard let text = value.stringValue, !text.isEmpty, text.count <= 36 else { return nil }
        return cells(text.map { scalarText(.string(String($0))) ?? "?" }, perRow: 18, widest: 32, marks: marks)
    }

    /// A row of cells (wrapped when long), each with its position under it.
    private static func cells(_ labels: [String], perRow wanted: Int, widest: Double, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        let perRow = min(wanted, labels.count)
        let rows = (labels.count + perRow - 1) / perRow
        guard rows <= 4 else { return nil }
        let w = min(widest, (width - 24) / Double(perRow))
        let chars = labels.map(\.count).max() ?? 1
        guard let size = fontSize(fitting: chars, in: w - 6) else { return nil }
        let h = 32.0, rowGap = 64.0
        let named = marks.contains { $0.label != nil && $0.type == "range" }
        let top = named ? 28.0 : 10.0
        let left = (width - w * Double(perRow)) / 2
        let lit = Set(marks.filter { $0.type == "cell" || $0.type == "node" }.flatMap { $0.at ?? [] }
            + marks.filter { $0.type == "range" || $0.type == "span" }.flatMap { m -> [Int] in
                guard let a = m.from, let b = m.to, a <= b, b - a < 64 else { return [] }
                return Array(a...b)
            })
        var plain = "", picked = "", texts = "", indices = "", notes = ""
        for (i, label) in labels.enumerated() {
            let x = left + Double(i % perRow) * w, y = top + Double(i / perRow) * rowGap
            let rect = "<rect x=\"\(f(x + 1))\" y=\"\(f(y))\" width=\"\(f(w - 2))\" height=\"\(f(h))\" rx=\"5\"/>"
            if lit.contains(i) { picked += rect } else { plain += rect }
            texts += "<text class=\"label\" x=\"\(f(x + w / 2))\" y=\"\(f(y + h / 2 + size * 0.35))\">\(escaped(label))</text>"
            indices += "<text class=\"label3\" x=\"\(f(x + w / 2))\" y=\"\(f(y + h + 15))\">\(i)</text>"
        }
        for mark in marks where mark.type == "range" {
            guard let text = mark.label, let a = mark.from, let b = mark.to, a <= b, b < labels.count else { continue }
            let first = a / perRow
            let x0 = left + Double(a % perRow) * w
            let x1 = b / perRow == first ? left + Double(b % perRow + 1) * w : left + Double(perRow) * w
            notes += "<text class=\"small strong label\" x=\"\(f((x0 + x1) / 2))\" y=\"\(f(top + Double(first) * rowGap - 8))\">\(escaped(text))</text>"
        }
        let body = "<g class=\"surface\">\(plain)</g><g class=\"target\">\(picked)</g>"
            + "<g class=\"mono\" text-anchor=\"middle\"\(fontAttr(size))>\(texts)</g>"
            + "<g class=\"mono small\" text-anchor=\"middle\">\(indices)</g>\(notes)"
        return Drawing(body: body, height: top + Double(rows - 1) * rowGap + h + 24)
    }

    // MARK: - Grid

    static func grid(_ value: JSONValue, answer: JSONValue?, label: String?, marks: [CatalogQuestion.Figure.Mark], limit: Int) -> Drawing? {
        guard let rows = labelRows(value, limit: limit) else { return nil }
        let out = answer.flatMap { labelRows($0, limit: limit) }
        let columns = rows.map(\.count).max() ?? 0
        let outColumns = out?.map(\.count).max() ?? 0
        let chars = (rows + (out ?? [])).flatMap { $0 }.map(\.count).max() ?? 1
        // The answer sits beside the input when both fit at a size the numbers can be read in.
        let both = out != nil && Double(columns + outColumns) * 24 + 56 <= width - 24
        let cell = min(40, both ? (width - 24 - 56) / Double(columns + outColumns) : (width - 24) / Double(columns)).rounded(.down)
        guard let size = fontSize(fitting: chars, in: cell - 6), cell >= 22 else { return nil }
        let inner = both ? 56.0 : 0.0
        let total = Double(columns) * cell + (both ? inner + Double(outColumns) * cell : 0)
        let left = ((width - total) / 2).rounded(.down)
        let titled = both
        let top = titled ? 26.0 : 10.0

        // A path is the cells it passes through, written as row, column pairs.
        let litCells = Set(marks.filter { $0.type == "cell" }.compactMap { m -> [Int]? in (m.at ?? []).count == 2 ? m.at : nil }
            + marks.filter { $0.type == "path" }.flatMap { m -> [[Int]] in
                let at = m.at ?? []
                return stride(from: 0, to: at.count - 1, by: 2).map { [at[$0], at[$0 + 1]] }
            })
        let litRows = Set(marks.filter { $0.type == "range" }.flatMap { m -> [Int] in
            guard let a = m.from, let b = m.to, a <= b, b < 1_000 else { return [] }
            return Array(a...b)
        })
        func drawn(_ grid: [[String]], at x0: Double, marked: Bool) -> (plain: String, lit: String, text: String) {
            var plain = "", lit = "", text = ""
            for (r, row) in grid.enumerated() {
                for (c, label) in row.enumerated() {
                    let x = x0 + Double(c) * cell, y = top + Double(r) * cell
                    let rect = "<rect x=\"\(f(x + 1))\" y=\"\(f(y + 1))\" width=\"\(f(cell - 2))\" height=\"\(f(cell - 2))\" rx=\"4\"/>"
                    if marked && (litCells.contains([r, c]) || litRows.contains(r)) { lit += rect } else { plain += rect }
                    text += "<text class=\"label\" x=\"\(f(x + cell / 2))\" y=\"\(f(y + cell / 2 + size * 0.35))\">\(escaped(label))</text>"
                }
            }
            return (plain, lit, text)
        }
        let a = drawn(rows, at: left, marked: true)
        var plain = a.plain, lit = a.lit, texts = a.text
        var extras = ""
        if both, let out {
            let outLeft = left + Double(columns) * cell + inner
            let b = drawn(out, at: outLeft, marked: false)
            plain += b.plain
            texts += b.text
            let midY = top + Double(max(rows.count, out.count)) * cell / 2
            extras += "<line class=\"axis\" x1=\"\(f(left + Double(columns) * cell + 12))\" y1=\"\(f(midY))\" x2=\"\(f(outLeft - 10))\" y2=\"\(f(midY))\" marker-end=\"url(#arrow)\"/>"
            extras += "<text class=\"mono small label3\" x=\"\(f(left))\" y=\"16\">\(escaped(label ?? "input"))</text>"
            extras += "<text class=\"mono small label3\" x=\"\(f(outLeft))\" y=\"16\">answer</text>"
        }
        let body = "<g class=\"surface\">\(plain)</g><g class=\"target\">\(lit)</g>\(extras)"
            + "<g class=\"mono\" text-anchor=\"middle\"\(fontAttr(size))>\(texts)</g>"
        let height = top + Double(max(rows.count, out?.count ?? 0)) * cell + 12
        return Drawing(body: body, height: height, arrow: both)
    }

    /// A grid's cells as text; nil when it is empty, too big (`limit` a side) or has something that isn't a value.
    private static func labelRows(_ value: JSONValue, limit: Int) -> [[String]]? {
        guard let rows = value.arrayValue, !rows.isEmpty, rows.count <= limit else { return nil }
        var out: [[String]] = []
        for row in rows {
            guard let cells = row.arrayValue, !cells.isEmpty, cells.count <= limit else { return nil }
            let labels = cells.compactMap(scalarText)
            guard labels.count == cells.count else { return nil }
            out.append(labels)
        }
        return out
    }

    // MARK: - Intervals

    static func intervals(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark]) -> Drawing? {
        guard let items = value.arrayValue, !items.isEmpty, items.count <= 12 else { return nil }
        var spans: [(Double, Double, String)] = []
        for item in items {
            guard let pair = item.arrayValue, pair.count == 2, let a = pair[0].doubleValue, let b = pair[1].doubleValue, a <= b else { return nil }
            spans.append((a, b, "[\(scalarText(pair[0]) ?? ""), \(scalarText(pair[1]) ?? "")]"))
        }
        let low = spans.map(\.0).min() ?? 0, high = spans.map(\.1).max() ?? 0
        let span = max(high - low, 1)
        let chars = spans.map { $0.2.count }.max() ?? 1
        let size = 13.0
        let labelWidth = textWidth(chars, size) + 8
        let x0 = 20 + labelWidth, x1 = width - 24
        guard x1 - x0 >= 140 else { return nil }
        func x(_ v: Double) -> Double { x0 + (v - low) / span * (x1 - x0) }
        let lit = Set(marks.filter { $0.type == "cell" || $0.type == "node" }.flatMap { $0.at ?? [] }
            + marks.filter { $0.type == "range" }.flatMap { m -> [Int] in
                guard let a = m.from, let b = m.to, a <= b, b - a < 64 else { return [] }
                return Array(a...b)
            })
        let rowH = 26.0, top = 10.0
        var plain = "", picked = "", points = "", texts = ""
        for (i, s) in spans.enumerated() {
            let y = top + Double(i) * rowH
            if s.0 == s.1 {
                points += "<circle cx=\"\(f(x(s.0)))\" cy=\"\(f(y + 9))\" r=\"4.5\"/>"
            } else {
                let bar = "<rect x=\"\(f(x(s.0)))\" y=\"\(f(y + 3))\" width=\"\(f(max(x(s.1) - x(s.0), 3)))\" height=\"12\" rx=\"4\"/>"
                if lit.contains(i) { picked += bar } else { plain += bar }
            }
            texts += "<text class=\"label2\" x=\"20\" y=\"\(f(y + 14))\" text-anchor=\"start\">\(escaped(s.2))</text>"
        }
        let axisY = top + Double(spans.count) * rowH + 4
        let ends = "<text class=\"label3\" x=\"\(f(x0))\" y=\"\(f(axisY + 18))\">\(escaped(scalarText(.double(low)) ?? ""))</text>"
            + "<text class=\"label3\" x=\"\(f(x1))\" y=\"\(f(axisY + 18))\" text-anchor=\"end\">\(escaped(scalarText(.double(high)) ?? ""))</text>"
        let body = "<g class=\"bar\">\(plain)</g><g class=\"target\">\(picked)</g><g class=\"dot\">\(points)</g>"
            + "<line class=\"ground\" x1=\"\(f(x0 - 6))\" y1=\"\(f(axisY))\" x2=\"\(f(x1 + 6))\" y2=\"\(f(axisY))\"/>"
            + "<g class=\"mono\" font-size=\"13\">\(texts)<g class=\"small\" font-size=\"11.5\">\(ends)</g></g>"
        return Drawing(body: body, height: axisY + 26)
    }

    // MARK: - Graph

    static func graph(_ value: JSONValue, marks: [CatalogQuestion.Figure.Mark], directed: Bool) -> Drawing? {
        guard let items = value.arrayValue, !items.isEmpty, items.count <= 40 else { return nil }
        var ids: [Int64] = []          // the labels, in the order they are placed
        var edges: [(Int, Int)] = []   // positions in `ids`
        func position(_ id: Int64) -> Int {
            if let i = ids.firstIndex(of: id) { return i }
            ids.append(id)
            return ids.count - 1
        }
        var isDirected = directed
        if items.allSatisfy({ $0.arrayValue?.count == 2 && $0.arrayValue?.allSatisfy { $0.intValue != nil } == true }) {
            // Pairs [u, v].
            let pairs = items.compactMap { item -> (Int64, Int64)? in
                guard let p = item.arrayValue, let a = p[0].intValue, let b = p[1].intValue else { return nil }
                return (a, b)
            }
            for id in Set(pairs.flatMap { [$0.0, $0.1] }).sorted() { _ = position(id) }
            edges = pairs.filter { $0.0 != $0.1 }.map { (position($0.0), position($0.1)) }
        } else if items.allSatisfy({ item in
            guard let p = item.arrayValue, p.count == 2, p[0].intValue != nil, let n = p[1].arrayValue else { return false }
            return n.allSatisfy { $0.intValue != nil }
        }) {
            // The provided graph: [value, [positions of the neighbours]].
            for item in items { _ = position(item.arrayValue?[0].intValue ?? 0) }
            for (i, item) in items.enumerated() {
                for n in item.arrayValue?[1].arrayValue ?? [] {
                    guard let j = n.intValue.map(Int.init), j >= 0, j < items.count, j != i else { return nil }
                    edges.append((i, j))
                }
            }
            let set = Set(edges.map { [$0.0, $0.1] })
            isDirected = !edges.allSatisfy { set.contains([$0.1, $0.0]) }
            if !isDirected { edges = edges.filter { $0.0 < $0.1 } }
        } else {
            return nil
        }
        let n = ids.count
        guard n >= 1, n <= 12 else { return nil }
        let labels = ids.map { String($0) }
        let chars = labels.map(\.count).max() ?? 1
        guard let size = fontSize(fitting: chars, in: 26) else { return nil }
        let r = max(15, textWidth(chars, size) / 2 + 6)

        let rx = n == 1 ? 0.0 : (n == 2 ? 80.0 : min(150, 60 + 12 * Double(n)))
        let ry = n <= 2 ? 0.0 : (n <= 4 ? 52.0 : min(100, 36 + 9 * Double(n)))
        let cx = width / 2, cy = 12 + ry + r
        func point(_ i: Int) -> (Double, Double) {
            if n == 1 { return (cx, cy) }
            if n == 2 { return (cx + (i == 0 ? -rx : rx), cy) }
            let angle = -Double.pi / 2 + 2 * Double.pi * Double(i) / Double(n)
            return (cx + rx * cos(angle), cy + ry * sin(angle))
        }
        let pathPairs: [[Int64]] = marks.filter { $0.type == "path" }.flatMap { m -> [[Int64]] in
            let at = (m.at ?? []).map(Int64.init)
            return zip(at, at.dropFirst()).map { [$0.0, $0.1] }
        } + marks.filter { $0.type == "edge" }.compactMap { m in
            guard let a = m.from, let b = m.to else { return nil }
            return [Int64(a), Int64(b)]
        }
        let litNodes = Set(marks.filter { $0.type == "node" || $0.type == "cell" || $0.type == "path" }.flatMap { $0.at ?? [] }.map(Int64.init))
        func lit(_ a: Int, _ b: Int) -> Bool {
            pathPairs.contains([ids[a], ids[b]]) || (!isDirected && pathPairs.contains([ids[b], ids[a]]))
        }
        var plain = "", picked = "", discs = "", on = "", texts = ""
        for (a, b) in edges {
            let (x1, y1) = point(a), (x2, y2) = point(b)
            let dx = x2 - x1, dy = y2 - y1
            let length = max((dx * dx + dy * dy).squareRoot(), 1)
            let ux = dx / length, uy = dy / length
            let end = isDirected ? r + 3 : r
            let line = "<line x1=\"\(f(x1 + ux * r))\" y1=\"\(f(y1 + uy * r))\" x2=\"\(f(x2 - ux * end))\" y2=\"\(f(y2 - uy * end))\""
                + (isDirected ? " marker-end=\"url(#arrow)\"" : "") + "/>"
            if lit(a, b) { picked += line } else { plain += line }
        }
        for (i, label) in labels.enumerated() {
            let (x, y) = point(i)
            let disc = "<circle cx=\"\(f(x))\" cy=\"\(f(y))\" r=\"\(f(r))\"/>"
            if litNodes.contains(ids[i]) { on += disc } else { discs += disc }
            texts += "<text class=\"label\" x=\"\(f(x))\" y=\"\(f(y + size * 0.35))\">\(escaped(label))</text>"
        }
        let body = "<g class=\"axis\">\(plain)</g><g class=\"line\">\(picked)</g><g class=\"token\">\(discs)</g><g class=\"target\">\(on)</g>"
            + "<g class=\"mono\" text-anchor=\"middle\"\(fontAttr(size))>\(texts)</g>"
        return Drawing(body: body, height: cy + ry + r + 14, arrow: isDirected)
    }

    // MARK: - Calls

    struct CallRow {
        var call: String
        var result: String?
    }

    /// The first row builds the object; each next one is a call and what it returned (nothing for null).
    static func callRows(signature: CatalogSignature?, test: CatalogQuestion.Test) -> [CallRow]? {
        guard let names = test.args["calls"]?.arrayValue, let inputs = test.args["inputs"]?.arrayValue,
              names.count == inputs.count, !names.isEmpty
        else { return nil }
        let results = test.expected.arrayValue ?? []
        var rows: [CallRow] = []
        for (i, name) in names.enumerated() {
            guard let method = name.stringValue else { return nil }
            let arguments = (inputs[i].arrayValue ?? []).map { CatalogQuestion.render($0) }.joined(separator: ", ")
            let result = i < results.count && results[i] != .null ? CatalogQuestion.render(results[i]) : nil
            rows.append(CallRow(call: "\(method)(\(arguments))", result: i == 0 ? nil : result))
        }
        return rows
    }

    static func calls(signature: CatalogSignature?, test: CatalogQuestion.Test, limit: Int) -> Drawing? {
        guard let rows = callRows(signature: signature, test: test), rows.count <= limit else { return nil }
        let size = 13.0
        let rowH = 28.0, rowGap = 5.0, x0 = 16.0, x1 = width - 16
        // A call and its result must share a row without touching.
        for row in rows {
            let used = textWidth(row.call.count, size) + (row.result.map { textWidth($0.count + 2, size) + 30 } ?? 0)
            guard used <= x1 - x0 - 24 else { return nil }
        }
        var plates = "", texts = "", arrows = ""
        for (i, row) in rows.enumerated() {
            let y = 10 + Double(i) * (rowH + rowGap)
            plates += "<rect x=\"\(f(x0))\" y=\"\(f(y))\" width=\"\(f(x1 - x0))\" height=\"\(f(rowH))\" rx=\"7\"/>"
            texts += "<text class=\"label\" x=\"\(f(x0 + 12))\" y=\"\(f(y + rowH / 2 + size * 0.35))\" text-anchor=\"start\">\(escaped(row.call))</text>"
            if let result = row.result {
                let end = x1 - 12
                texts += "<text class=\"strong accent\" x=\"\(f(end))\" y=\"\(f(y + rowH / 2 + size * 0.35))\" text-anchor=\"end\">\(escaped(result))</text>"
                arrows += "<text class=\"label3\" x=\"\(f(end - textWidth(result.count, size) - 8))\" y=\"\(f(y + rowH / 2 + size * 0.35))\" text-anchor=\"end\">→</text>"
            }
        }
        let body = "<g class=\"surface\">\(plates)</g><g class=\"mono\" font-size=\"13\">\(texts)\(arrows)</g>"
        return Drawing(body: body, height: 20 + Double(rows.count) * (rowH + rowGap) - rowGap)
    }
}
