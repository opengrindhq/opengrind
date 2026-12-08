import Foundation

/// How a value of a signature type is read, sized and cut when it is shown to a model: the Swift
/// side of the shared type table, `formats/types.json`. The names and size kinds are that table's;
/// a type it doesn't list falls back to plain text, as the table's `unknown` row says.
///
/// Mirrored by hand, not read from the file at run time: the table is new and still being edited.
/// When it settles, a test should compare this mapping with it row by row. Two places differ on
/// purpose for now: `hidden` types are shown here as their stored state (the table says a board
/// never shows them, but the second interviewer and the report need the failing input), and a
/// `list<list<T>>` is a list of lists, never a grid, because the table keeps `grid<T>` for a type
/// that says so and the catalog has none yet.
public indirect enum ValueShape: Sendable, Hashable {
    /// int, long, double, bool, char: size `one`.
    case scalar(String)
    /// string: size `characters`.
    case text
    /// list<T>: size `items`.
    case list(ValueShape)
    /// A structure of linked objects (tree<T>, linked<T>, graph, narytree …): size `nodes`.
    case nodes(String, Reading)
    /// State behind an object the question provides (mountain, reader …): its row name and class.
    case hidden(String, className: String)
    /// void: size `none`.
    case none
    /// A SQL test's expected or returned table, `{columns, rows}`: size `rows`.
    case answer
    /// Not in the table: shown as its stored JSON, cut by characters.
    case plain(String)

    /// The table's `stored` readings that this side reads.
    public enum Reading: String, Sendable, Hashable {
        case levelOrder = "level-order", inOrder = "in-order", records, nested
    }

    /// The table's size kinds.
    public enum Size: String, Sendable, Hashable { case one, characters, items, nodes, rows, calls, none }

    public init(_ type: ValueType) {
        switch type {
        case .int, .long, .double, .bool, .char: self = .scalar(type.description)
        case .string: self = .text
        case .void: self = .none
        case .list(let inner): self = .list(ValueShape(inner))
        case .listNode: self = .nodes("linked<T>", .inOrder)
        case .treeNode: self = .nodes("tree<T>", .levelOrder)
        case .kind(let kind):
            switch kind {
            case .graph, .narytree, .randomlist, .multilevel, .employee: self = .nodes(kind.rawValue, .records)
            case .nexttree, .treelist: self = .nodes(kind.rawValue, .levelOrder)
            case .dlist: self = .nodes(kind.rawValue, .inOrder)
            case .quadtree, .nested: self = .nodes(kind.rawValue, .nested)
            case .mountain, .master, .formula, .iterator, .matrix, .pages, .reader, .sea, .gridmaster, .robot, .readbuf,
                 .badversion, .guessgame, .rand7, .read4:
                self = .hidden(kind.rawValue, className: kind.className)
            }
        }
    }

    /// The type's row name in `formats/types.json`.
    public var typeName: String {
        switch self {
        case .scalar(let name): name
        case .text: "string"
        case .list: "list<T>"
        case .nodes(let name, _): name
        case .hidden(let name, _): name
        case .none: "void"
        case .answer: "answer"
        case .plain(let name): name
        }
    }

    public var size: Size {
        switch self {
        case .scalar: .one
        case .text: .characters
        case .list: .items
        case .nodes: .nodes
        case .hidden, .plain: .characters
        case .none: .none
        case .answer: .rows
        }
    }

    /// How big a value is, to find the smallest failing input: what the table's size counts, and
    /// for a list of lists or objects its inner values too, so a short list of long lists is not
    /// taken for a small input.
    public func measure(_ value: JSONValue) -> Int {
        switch self {
        case .scalar: return 1
        case .text: return value.stringValue?.count ?? Self.leaves(value)
        case .list(let inner):
            guard let items = value.arrayValue else { return Self.leaves(value) }
            if case .scalar = inner { return items.count }
            return items.count + items.reduce(0) { $0 + inner.measure($1) }
        case .nodes(_, let reading):
            guard let items = value.arrayValue else { return value == .null ? 0 : 1 }
            switch reading {
            case .levelOrder, .inOrder, .records: return items.filter { $0 != .null }.count
            case .nested: return Self.leaves(value)
            }
        case .hidden, .plain: return Self.leaves(value)
        case .none: return 0
        case .answer: return value.objectValue?["rows"]?.arrayValue?.count ?? Self.leaves(value)
        }
    }

    /// The scalar values in a JSON value.
    static func leaves(_ value: JSONValue) -> Int {
        switch value {
        case .array(let items): items.reduce(0) { $0 + leaves($1) }
        case .object(let fields): fields.values.reduce(0) { $0 + leaves($1) }
        case .null: 0
        default: 1
        }
    }

    /// The value as text within `budget` characters. A small value shows every scalar; a large
    /// one says how big it is and shows its start (and a list its end), as the table's cut rules say.
    /// Every item shown inside a large value gets a share of the budget, and the whole is held to
    /// the budget at the end, so one huge item can't blow it. A number or a truth value is never
    /// cut: a shortened number reads as a different, valid one.
    public func render(_ value: JSONValue, budget: Int) -> String {
        let budget = max(1, budget)
        if Self.isAtom(value) { return value.compactText }
        let shown = self == .text ? value.compactText : Self.spaced(value)
        if shown.count <= budget { return shown }
        return Self.fit(cutForm(value, budget: budget), budget)
    }

    /// The shortened form of a value too big for its budget, before the final fit.
    private func cutForm(_ value: JSONValue, budget: Int) -> String {
        let whole = value.compactText
        switch self {
        case .scalar, .none: return Self.cut(whole, budget)
        case .text:
            guard let s = value.stringValue else { return Self.cut(whole, budget) }
            let lines = s.split(separator: "\n", omittingEmptySubsequences: false)
            if lines.count > 1 {
                let head = "\(lines.count) lines, \(s.count) characters: "
                return head + Self.cut(JSONValue.string(String(lines.prefix(3).joined(separator: "\n"))).compactText, max(20, budget - head.count))
            }
            return "\(s.count) characters: " + Self.cut(whole, max(20, budget - 20))
        case .list(let inner):
            guard let items = value.arrayValue else { return Self.cut(whole, budget) }
            var head = "\(items.count) items"
            if case .list = inner, let lengths = Optional(items.compactMap { $0.arrayValue?.count }), lengths.count == items.count {
                head = Set(lengths).count == 1
                    ? "\(items.count) lists, each of \(lengths.first ?? 0) values"
                    : "\(items.count) lists, \(lengths.reduce(0, +)) values in all"
            }
            head += ": "
            return head + Self.ends(items, budget: max(30, budget - head.count)) { inner.render($0, budget: max(24, budget / 6)) }
        case .nodes(let name, let reading):
            guard let items = value.arrayValue else { return Self.cut(whole, budget) }
            let count = measure(value)
            var head = "\(Self.noun(name)) of \(count) nodes"
            if reading == .levelOrder { head += ", depth \(Self.depth(levelOrder: items))" }
            if reading == .records {
                let links = items.reduce(0) { $0 + (($1.arrayValue?.dropFirst().reduce(0) { $0 + ($1.arrayValue?.count ?? ($1 == .null ? 0 : 1)) }) ?? 0) }
                head += ", \(links) links"
            }
            head += ", stored in order: "
            return head + Self.ends(items, budget: max(30, budget - head.count)) { Self.brief($0, budget: max(24, budget / 6)) }
        case .hidden(_, let className):
            let head = "\(className) over "
            return head + Self.cut(whole, max(20, budget - head.count))
        case .answer:
            guard let o = value.objectValue, let rows = o["rows"]?.arrayValue else { return Self.cut(whole, budget) }
            let columns = o["columns"]?.arrayValue?.compactMap(\.stringValue).joined(separator: ", ") ?? ""
            let head = "columns \(columns); \(rows.count) rows: "
            return head + Self.ends(rows, budget: max(30, budget - head.count)) { Self.brief($0, budget: max(24, budget / 4)) }
        case .plain:
            return Self.cut(whole, budget)
        }
    }

    // MARK: - Pieces

    /// The first items and the last within the budget, with how many are left out between them.
    static func ends(_ items: [JSONValue], budget: Int, _ show: (JSONValue) -> String) -> String {
        var front: [String] = [], back: [String] = []
        var used = 4
        var i = 0, j = items.count - 1
        while i <= j {
            let s = show(items[i])
            guard used + s.count + 2 <= budget * 2 / 3 || front.isEmpty else { break }
            front.append(s); used += s.count + 2; i += 1
            if i <= j {
                let t = show(items[j])
                guard used + t.count + 2 <= budget - 20 else { break }
                back.insert(t, at: 0); used += t.count + 2; j -= 1
            }
        }
        let left = j - i + 1
        let middle = left > 0 ? ["… \(left) more …"] : []
        return "[" + (front + middle + back).joined(separator: ", ") + "]"
    }

    static func cut(_ text: String, _ budget: Int) -> String {
        text.count <= budget ? text : String(text.prefix(max(0, budget - 1))) + "…"
    }

    /// The final hold to the budget, marked where it cuts.
    static func fit(_ text: String, _ budget: Int) -> String { cut(text, max(1, budget)) }

    /// A number, a truth value or null: shown whole, never cut.
    static func isAtom(_ value: JSONValue) -> Bool {
        switch value {
        case .int, .double, .bool, .null: true
        default: false
        }
    }

    /// Any stored value with no type to read it by (an item of a record, a nested item, a row),
    /// within a budget: whole if it fits, else a list's ends, each item with a share of the budget.
    static func brief(_ value: JSONValue, budget: Int) -> String {
        let budget = max(1, budget)
        if isAtom(value) { return value.compactText }
        let whole = spaced(value)
        if whole.count <= budget { return whole }
        guard let items = value.arrayValue else { return cut(whole, budget) }
        let head = "\(items.count) items: "
        return fit(head + ends(items, budget: max(12, budget - head.count)) { brief($0, budget: max(8, budget / 4)) }, budget)
    }

    /// Compact JSON with a space after each comma, as a person writes a list.
    static func spaced(_ value: JSONValue) -> String {
        switch value {
        case .array(let items): "[" + items.map(spaced).joined(separator: ", ") + "]"
        default: value.compactText
        }
    }

    static func noun(_ typeName: String) -> String {
        switch typeName {
        case "tree<T>": "a tree"
        case "linked<T>": "a linked list"
        default: "a \(typeName)"
        }
    }

    /// The depth of a tree stored in level order with nulls for missing children.
    static func depth(levelOrder items: [JSONValue]) -> Int {
        guard let first = items.first, first != .null else { return 0 }
        var depth = 1
        var level = 1  // real nodes on this level
        var i = 1
        while i < items.count {
            let slots = level * 2
            let row = items[i..<min(items.count, i + slots)]
            let real = row.filter { $0 != .null }.count
            i += slots
            if real == 0 { break }
            depth += 1
            level = real
        }
        return depth
    }
}
