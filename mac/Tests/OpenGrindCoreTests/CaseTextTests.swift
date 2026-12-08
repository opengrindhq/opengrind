import Foundation
import Testing
@testable import OpenGrindCore

/// A failing test's values are written and sized by their type from the signature, within a
/// budget; a call sequence shows the first call whose result differs.
@Suite struct CaseTextTests {
    static func dossier(_ params: [(String, ValueType)], returns: ValueType = .int) -> ProblemDossier {
        var d = Fixtures.dossier
        d.signature = .function(FunctionSignature(name: "f", params: params.map { Param(name: $0.0, type: $0.1) }, returns: returns))
        return d
    }

    static func failing(_ args: [JSONValue], expected: JSONValue = 1, actual: JSONValue? = 2, id: String = "t") -> CaseResult {
        CaseResult(testID: id, passed: false, visible: false, args: args, expected: expected, actual: actual, outcome: .wrong)
    }

    static func ints(_ n: Int) -> JSONValue { .array((0..<n).map { .int(Int64($0)) }) }

    @Test("A small value shows every value, named after its parameter")
    func smallIsWhole() {
        let r = CaseText(Self.dossier([("nums", .list(.int)), ("k", .int)])).render(Self.failing([[3, 1, 2], 2]))
        #expect(r.input == "nums = [3, 1, 2], k = 2")
        #expect(r.expected == "1" && r.got == "2" && r.size == 4)
    }

    @Test("A large value says how big it is, shows its ends, names the test, and stays in budget")
    func largeIsCut() {
        let text = CaseText(Self.dossier([("nums", .list(.int))]))
        let r = text.render(Self.failing([Self.ints(50_000)], id: "huge"))
        #expect(r.input.hasPrefix("nums = 50000 items: [0, 1, 2"))
        #expect(r.input.contains("more …") && r.input.contains("49999]"))
        #expect(r.input.hasSuffix("(full input: test huge)"))
        #expect(r.input.count <= CaseText.inputBudget + 40)
        let lists = CaseText(Self.dossier([("nums", .list(.int))], returns: .list(.int)))
        let big = lists.render(Self.failing([1], expected: Self.ints(9_000), actual: Self.ints(8_000)))
        #expect(big.expected.count <= CaseText.valueBudget + 20 && big.got.count <= CaseText.valueBudget + 20)
        #expect(big.expected.hasPrefix("9000 items:"))
    }

    @Test("Size grows with the value, by what the type counts")
    func sizeGrows() {
        let text = CaseText(Self.dossier([("nums", .list(.int))]))
        let sizes = [1, 10, 100, 1_000].map { text.render(Self.failing([Self.ints($0)])).size }
        #expect(sizes == [1, 10, 100, 1_000])
        // A short list of long lists is not small.
        let lists = CaseText(Self.dossier([("rows", .list(.list(.int)))]))
        #expect(lists.render(Self.failing([[Self.ints(500), Self.ints(500)]])).size > lists.render(Self.failing([[[1], [2], [3]]])).size)
    }

    @Test("A list of lists is a list of lists, rectangular or not: never called a grid")
    func listsOfLists() {
        let text = CaseText(Self.dossier([("pairs", .list(.list(.int)))]))
        let pairs = JSONValue.array((0..<400).map { .array([.int(Int64($0)), .int(Int64($0 + 1))]) })
        let rect = text.render(Self.failing([pairs])).input
        #expect(rect.hasPrefix("pairs = 400 lists, each of 2 values: [[0, 1], [1, 2]"), "\(rect)")
        let ragged = JSONValue.array((0..<300).map { Self.ints($0 % 4 + 1) })
        #expect(text.render(Self.failing([ragged])).input.hasPrefix("pairs = 300 lists, 750 values in all: "))
        for input in [rect, text.render(Self.failing([ragged])).input] { #expect(!input.lowercased().contains("grid") && !input.contains("×")) }
    }

    @Test("A tree, a linked list and a graph each read by their own shape")
    func structures() {
        let tree = CaseText(Self.dossier([("root", .treeNode)]))
        #expect(tree.render(Self.failing([[4, 2, 7, 1, 3, nil, 9]])).input == "root = [4, 2, 7, 1, 3, null, 9]")
        #expect(tree.render(Self.failing([[4, 2, 7, 1, 3, nil, 9]])).size == 6, "nodes, not nulls")
        let deep: [JSONValue] = (0..<200).map { .int(Int64($0)) }
        let cut = tree.render(Self.failing([.array(deep)])).input
        #expect(cut.hasPrefix("root = a tree of 200 nodes, depth 8, stored in order: [0, 1"), "\(cut)")

        let list = CaseText(Self.dossier([("head", .listNode)]))
        #expect(list.render(Self.failing([Self.ints(1_000)])).input.hasPrefix("head = a linked list of 1000 nodes"))

        let graph = CaseText(Self.dossier([("node", .kind(.graph))]))
        let records = JSONValue.array((0..<200).map { i in .array([.int(Int64(i)), .array([.int(Int64((i + 1) % 200))])]) })
        let g = graph.render(Self.failing([records])).input
        #expect(g.hasPrefix("node = a graph of 200 nodes, 200 links"), "\(g)")
    }

    @Test("A SQL test shows its dataset as text and its tables by rows")
    func sqlTables() {
        var d = Fixtures.sqlDossier
        d.tests = []
        let text = CaseText(d)
        let rows = JSONValue.array((0..<50).map { .array([.int(Int64($0)), .string("name \($0)")]) })
        let expected = JSONValue.object(["columns": .array([.string("id"), .string("name")]), "rows": rows])
        let small = JSONValue.object(["columns": .array([.string("id"), .string("name")]), "rows": .array([.array([.int(1), .string("a")])])])
        let dataset = JSONValue.string((0..<40).map { "INSERT INTO t VALUES (\($0));" }.joined(separator: "\n"))
        let r = text.render(Self.failing([dataset], expected: expected, actual: small))
        #expect(r.input.hasPrefix("dataset = 40 lines, "), "\(r.input)")
        #expect(r.expected.hasPrefix("columns id, name; 50 rows: [[0, \"name 0\"], [1, \"name 1\"]"), "\(r.expected)")
        #expect(r.expected.contains("more …") && r.expected.hasSuffix("[49, \"name 49\"]]"))
        #expect(r.got == "{\"columns\":[\"id\",\"name\"],\"rows\":[[1,\"a\"]]}")
    }

    static let shelf = DesignSignature(
        className: "Shelf", constructor: [Param(name: "size", type: .int)],
        methods: [.init(name: "put", params: [Param(name: "book", type: .int)], returns: .bool),
                  .init(name: "take", params: [], returns: .int)])

    static func calls(_ n: Int) -> [JSONValue] {
        let ops: [JSONValue] = [.string("Shelf")] + (1..<n).map { $0 % 2 == 1 ? .string("put") : .string("take") }
        let args: [JSONValue] = [.array([.int(3)])] + (1..<n).map { $0 % 2 == 1 ? .array([.int(Int64($0))]) : .array([]) }
        return [.array(ops), .array(args)]
    }

    @Test("A call sequence shows the first call whose result differs, and its size is the calls to reach it")
    func callSequence() {
        var d = Fixtures.dossier
        d.signature = .design(Self.shelf)
        let text = CaseText(d)
        let expected: JSONValue = [nil, true, 1, true, 3, true]
        let actual: JSONValue = [nil, true, 1, true, 4, true]
        let r = text.render(Self.failing(Self.calls(6), expected: expected, actual: actual))
        #expect(r.input.hasPrefix("6 calls; call 5: take(), after Shelf(3), put(1), take(), put(3)"), "\(r.input)")
        #expect(r.expected == "3" && r.got == "4" && r.size == 5)

        // Stopped early: the step where its results end, with the error.
        var early = Self.failing(Self.calls(6), expected: expected, actual: [nil, true])
        early.error = "IndexError"
        let e = text.render(early)
        #expect(e.input.hasPrefix("6 calls; call 3: take()") && e.got == "no result: IndexError" && e.size == 3)

        // No result at all.
        var none = Self.failing(Self.calls(6), expected: expected, actual: nil)
        none.error = "Timed out"
        let n = text.render(none)
        #expect(n.input.hasPrefix("6 calls; stopped before any result: Timed out. First call: Shelf(3)") && n.size == 6)

        // Nothing differs (a compare that isn't exact): the last call.
        let same = text.render(Self.failing(Self.calls(6), expected: expected, actual: expected))
        #expect(same.input.hasPrefix("6 calls; call 6: put(5)") && same.size == 6)

        // A long sequence stays in budget and names its test.
        let long = text.render(Self.failing(Self.calls(3_000), expected: .array([nil] + Array(repeating: 1, count: 2_999)),
                                            actual: .array([nil] + Array(repeating: 1, count: 2_000) + [2]), id: "ops"))
        #expect(long.size == 2_002 && long.input.count <= CaseText.inputBudget + 80 && long.input.hasSuffix("(full input: test ops)"))
    }

    static let everyType: [ValueType] = {
        let base: [ValueType] = [.int, .long, .double, .bool, .string, .char, .void, .listNode, .treeNode]
            + ValueType.Kind.allCases.map { .kind($0) }
        return base + base.map { .list($0) } + [.list(.list(.int)), .list(.list(.string))]
    }()

    @Test("Every type the signature grammar has reads by a row of its own, none as plain, and stays in budget")
    func everyTypeHasARow() {
        for type in Self.everyType {
            let shape = ValueShape(type)
            if case .plain = shape { Issue.record("\(type) falls back to plain") }
            let big = JSONValue.array((0..<3_000).map { .array([.int(Int64($0)), .array([.int(Int64($0 + 1))])]) })
            #expect(shape.render(big, budget: 160).count <= 160, "\(type)")
            #expect(shape.measure(big) >= 0)
        }
    }

    /// Values that test every way a budget can be broken: one huge item, a huge nested item, a wide
    /// row, a mid-sized list just under the budget in compact form, long text, deep nesting.
    static func hardValues(budget: Int) -> [JSONValue] {
        let star = JSONValue.array([.array([.int(1), .array((2...3000).map { .int(Int64($0)) })])]
            + (2...40).map { .array([.int(Int64($0)), .array([.int(1)])]) })
        let nested = JSONValue.array([Self.ints(3_000), 1, [2, [3, Self.ints(2_000)]]])
        let wideRow = JSONValue.object(["columns": ["a"], "rows": .array([.array([.string(String(repeating: "w", count: 5_000))])])])
        // Compact form just under the budget: the spaced form is about half as long again.
        let justUnder = JSONValue.array((0..<max(0, budget / 2 - 1)).map { .int(Int64($0 % 10)) })
        let deep = (0..<30).reduce(JSONValue.int(1)) { inner, _ in .array([inner, inner == .int(1) ? .int(2) : .int(3)]) }
        return [star, nested, wideRow, justUnder, deep, .string(String(repeating: "x ", count: 3_000)), Self.ints(9_999)]
    }

    @Test("No type's value, however it is built, renders past its budget")
    func budgetsHold() {
        let shapes = Self.everyType.map(ValueShape.init) + [.answer, .plain("unknown")]
        for budget in [1, 8, 24, 40, 160, 400] {
            for value in Self.hardValues(budget: budget) {
                for shape in shapes {
                    let shown = shape.render(value, budget: budget)
                    #expect(shown.count <= budget, "\(shape) at \(budget): \(shown.count)")
                }
            }
        }
        // A list just under the budget in compact form, as an answer and as an input.
        let text = CaseText(Self.dossier([("nums", .list(.int))], returns: .list(.int)))
        let answer = JSONValue.array((0..<50).map { .int(Int64(10 + $0)) })
        #expect(answer.compactText.count <= CaseText.valueBudget)
        let r = text.render(Self.failing([.array((0..<190).map { .int(Int64($0 % 10)) })], expected: answer, actual: answer))
        #expect(r.expected.count <= CaseText.valueBudget && r.got.count <= CaseText.valueBudget, "\(r.expected.count)")
        #expect(r.input.count <= CaseText.inputBudget + " (full input: test t)".count, "\(r.input.count)")
        // A graph with one node joined to every other, and a long parameter name with many arguments.
        let graph = CaseText(Self.dossier([("node", .kind(.graph))], returns: .kind(.graph)))
        let star = Self.hardValues(budget: 0)[0]
        let g = graph.render(Self.failing([star], expected: star, actual: star))
        #expect(g.input.count <= CaseText.inputBudget + 40 && g.expected.count <= CaseText.valueBudget && g.got.count <= CaseText.valueBudget)
        let longName = String(repeating: "n", count: 60)
        let many = CaseText(Self.dossier((0..<12).map { ("\(longName)\($0)", ValueType.list(.int)) }))
        let m = many.render(Self.failing((0..<12).map { _ in Self.ints(500) }))
        #expect(m.input.count <= CaseText.inputBudget + 40)
    }

    @Test("A number is never shortened into a different number")
    func numbersAreWhole() {
        let big: JSONValue = .int(1_700_000_000_123_456_789)
        #expect(ValueShape.scalar("long").render(big, budget: 4) == "1700000000123456789")
        #expect(ValueShape.scalar("double").render(.double(0.30000000000000004), budget: 3) == JSONValue.double(0.30000000000000004).compactText)
        var d = Fixtures.dossier
        d.signature = .design(DesignSignature(
            className: "Log", constructor: [],
            methods: [.init(name: "record", params: [Param(name: "t", type: .long), Param(name: "v", type: .double), Param(name: "w", type: .int)], returns: .void),
                      .init(name: "average", params: [], returns: .double)]))
        let ops: JSONValue = ["Log", "record", "record", "average"]
        let args: JSONValue = .array([[], .array([.int(1_700_000_000_123_456_789), .double(0.30000000000000004), 7]),
                                      .array([.int(1_700_000_000_123_456_790), 2.5, 8]), []])
        let r = CaseText(d).render(Self.failing([ops, args], expected: [nil, nil, nil, 1.5], actual: [nil, nil, nil, 2.5]))
        #expect(r.input.contains("1700000000123456789") && r.input.contains("1700000000123456790"), "\(r.input)")
        #expect(r.input.contains(JSONValue.double(0.30000000000000004).compactText))
    }

    /// The Swift side mirrors the shared table's names; this fails when the two drift apart.
    @Test("Every type's row name is one the shared type table has", .enabled(if: FileManager.default.fileExists(atPath: typesTable.path)))
    func namesMatchTheSharedTable() throws {
        let table = try #require(try JSONSerialization.jsonObject(with: Data(contentsOf: Self.typesTable)) as? [String: Any])
        let types = try #require(table["types"] as? [String: Any])
        let tests = (table["tests"] as? [String: Any] ?? [:]).filter { $0.value is [String: Any] }
        let rows = Set(types.keys).union(tests.keys)
        #expect(rows.count > 20)
        for type in Self.everyType {
            let name = ValueShape(type).typeName
            #expect(rows.contains(name), "\(type) reads as \(name), which the table has no row for")
        }
        #expect(rows.contains(ValueShape.answer.typeName))
    }

    static let typesTable = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
        .deletingLastPathComponent().deletingLastPathComponent().appendingPathComponent("formats/types.json")

    @Test("A value with no type to read it falls back to plain")
    func unknownIsPlain() {
        let text = CaseText(Self.dossier([("a", .int)]))
        let r = text.render(Self.failing([1, ["x": 1]]))
        #expect(r.input == "a = 1, {\"x\":1}")
        #expect(CaseText.plain.render(Self.failing([Self.ints(5)])).input == "[0, 1, 2, 3, 4]")
        #expect(ValueShape.plain("x").render(Self.ints(1_000), budget: 50).count == 50)
    }
}
