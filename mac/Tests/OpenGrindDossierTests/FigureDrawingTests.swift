import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// The data kinds drawn from an example, and the figure a question gets when it has none. Every drawing must pass the sanitiser untouched and use only themed classes.
@Suite("Figures drawn from data")
struct FigureDrawingTests {
    // MARK: - Helpers

    static func test(_ args: String, expected: String = "null", id: String = "example-1") throws -> CatalogQuestion.Test {
        CatalogQuestion.Test(id: id, args: try JSONValue.parse(args), expected: try JSONValue.parse(expected))
    }

    static func function(_ params: [(String, String)], returns: String = "int") -> CatalogSignature {
        CatalogSignature(kind: "function", name: "solve", params: params.map { CatalogParam(name: $0.0, type: $0.1) }, returns: returns)
    }

    static func figure(_ kind: String, value: String? = nil, directed: Bool? = nil, marks: [CatalogQuestion.Figure.Mark] = []) -> CatalogQuestion.Figure {
        CatalogQuestion.Figure(id: "example-1-\(kind)", kind: kind, caption: "Example 1.", alt: "An example drawn from its data.",
                               svg: nil, test: "example-1", height: nil, value: value, directed: directed, marks: marks)
    }

    /// The figure passes the allowlist as written and every class is one the statement themes.
    @discardableResult
    static func clean(_ svg: String?, sourceLocation: SourceLocation = #_sourceLocation) throws -> String {
        let svg = try #require(svg, sourceLocation: sourceLocation)
        let result = FigureSanitizer.sanitize(svg)
        #expect(result.problems.isEmpty, "\(result.problems)", sourceLocation: sourceLocation)
        #expect(result.styleProblems.isEmpty, "\(result.styleProblems)", sourceLocation: sourceLocation)
        #expect(result.clean != nil, sourceLocation: sourceLocation)
        return svg
    }

    static func count(_ needle: String, in text: String) -> Int { text.components(separatedBy: needle).count - 1 }

    static func list(_ values: [Int]) -> String { "[" + values.map(String.init).joined(separator: ", ") + "]" }

    /// A level-order list of a full tree of `count` nodes.
    static func fullTree(_ count: Int) -> String { list(Array(1...count)) }

    static func numbers(_ svg: String, attribute: String, in element: String) -> [Double] {
        svg.components(separatedBy: "<\(element) ").dropFirst().compactMap { piece in
            guard let range = piece.range(of: "\(attribute)=\"") else { return nil }
            return Double(piece[range.upperBound...].prefix { $0 != "\"" })
        }
    }

    static let treeSignature = function([("root", "tree<int>")])

    // MARK: - Default figure: trees

    @Test("a tree parameter gets a tree, captioned and described from Example 1")
    func defaultTree() throws {
        let example = try Self.test(#"{"root": [3, 9, 20, null, null, 15, 7]}"#)
        let made = try #require(FigureDrawing.defaultFigure(signature: Self.treeSignature, examples: [example]))
        #expect(made.kind == "tree")
        #expect(made.figure.id == "example-1-tree")
        #expect(made.figure.caption == "Example 1: root = [3, 9, 20, null, null, 15, 7]")
        #expect(made.figure.alt.hasPrefix("Binary nodes joined from the top, root being the root, 3."))
        #expect(made.figure.alt.contains("3 has children 9 and 20."))
        #expect(made.figure.alt.contains("20 has children 15 and 7."))
        #expect(made.figure.alt.count >= 20)
        let svg = try Self.clean(made.figure.svg)
        #expect(Self.count("<circle", in: svg) == 5)
        #expect(Self.count("<line", in: svg) == 4)
        #expect(svg.contains(">15</text>"))
    }

    @Test("a tree is laid out with its nodes apart and children below their parent")
    func treeLayout() throws {
        let svg = try #require(FigureDrawing.tree(JSONValue.parse(Self.fullTree(31)), marks: []).map { FigureDrawing.compose([.init(name: nil, drawing: $0)]) })
        try Self.clean(svg)
        let xs = Self.numbers(svg, attribute: "cx", in: "circle"), ys = Self.numbers(svg, attribute: "cy", in: "circle")
        let r = try #require(Self.numbers(svg, attribute: "r", in: "circle").first)
        #expect(xs.count == 31)
        for i in 0..<xs.count {
            #expect(xs[i] - r >= 0 && xs[i] + r <= 400, "node \(i) leaves the canvas")
            for j in (i + 1)..<xs.count where ys[i] == ys[j] {
                #expect(abs(xs[i] - xs[j]) >= 2 * r, "nodes \(i) and \(j) overlap")
            }
        }
        // The root is the highest, its children one level down on either side.
        #expect(ys[0] < ys[1] && ys[1] == ys[2] && xs[1] < xs[0] && xs[0] < xs[2])
    }

    @Test("too many nodes or levels to read is no figure")
    func treeTooBig() throws {
        #expect(FigureDrawing.tree(try JSONValue.parse(Self.fullTree(31)), marks: []) != nil)
        #expect(FigureDrawing.tree(try JSONValue.parse(Self.fullTree(32)), marks: []) == nil)
        // A chain eight deep: [1, null, 2, null, 3, …]
        let chain = "[1" + String(repeating: ", null, 2", count: 7) + "]"
        #expect(FigureDrawing.tree(try JSONValue.parse(chain), marks: []) == nil)
        #expect(FigureDrawing.tree(try JSONValue.parse("[]"), marks: []) == nil)
        #expect(FigureDrawing.tree(try JSONValue.parse("[null, 1]"), marks: []) == nil)
        #expect(FigureDrawing.tree(try JSONValue.parse(#""original[4]""#), marks: []) == nil)
    }

    @Test("a caption too long to read says how big the example is instead")
    func longCaption() throws {
        let big = Self.list((1...25).map { 1_000_000 + $0 })
        let example = try Self.test(#"{"root": \#(big)}"#)
        // 25 seven-digit nodes don't fit at a readable size; with short ones the figure is drawn and the caption shortened.
        #expect(FigureDrawing.defaultFigure(signature: Self.treeSignature, examples: [example]) == nil)
        let medium = Self.list(Array(10...34))
        let made = try #require(FigureDrawing.defaultFigure(signature: Self.treeSignature, examples: [try Self.test(#"{"root": \#(medium)}"#)]))
        #expect(made.figure.caption == "Example 1: root, 25 nodes")
    }

    // MARK: - Default figure: linked lists

    @Test("a linked list parameter gets a row of nodes ending in null")
    func defaultLinked() throws {
        let sig = Self.function([("head", "linked<int>")])
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"head": [1, 2, 4]}"#)]))
        #expect(made.kind == "linked")
        #expect(made.figure.caption == "Example 1: head = [1, 2, 4]")
        #expect(made.figure.alt.contains("A chain of 3 nodes, head, holding 1, 2, 4 from first to last"))
        let svg = try Self.clean(made.figure.svg)
        #expect(Self.count("<rect", in: svg) == 3)
        #expect(Self.count("marker-end", in: svg) == 3)
        #expect(svg.contains(">null</text>"))
        #expect(!svg.contains("<path d=\"M"), "a short list stays on one row")
    }

    @Test("a longer list wraps to a second row, a much longer one isn't drawn")
    func linkedWraps() throws {
        let wrapped = try Self.clean(FigureDrawing.linked(try JSONValue.parse(Self.fullTree(12)), marks: []).map { FigureDrawing.compose([.init(name: nil, drawing: $0)]) })
        #expect(wrapped.contains("<path d=\"M"))
        #expect(Self.count("<rect", in: wrapped) == 12)
        #expect(FigureDrawing.linked(try JSONValue.parse(Self.fullTree(19)), marks: []) == nil)
        // A list that links back into itself isn't a plain list.
        #expect(FigureDrawing.linked(try JSONValue.parse(#"{"values": [3, 2], "tailTo": "head[1]"}"#), marks: []) == nil)
        let sig = Self.function([("head", "linked<int>")])
        #expect(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"head": {"values": [3, 2], "tailTo": "head[1]"}}"#)]) == nil)
    }

    @Test("two lists are drawn one above the other, each named")
    func twoParameters() throws {
        let sig = Self.function([("l1", "linked<int>"), ("l2", "linked<int>")], returns: "linked<int>")
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"l1": [1, 2], "l2": [3]}"#)]))
        #expect(made.figure.caption == "Example 1: l1 = [1, 2], l2 = [3]")
        let svg = try Self.clean(made.figure.svg)
        #expect(svg.contains(">l1</text>") && svg.contains(">l2</text>"))
        #expect(svg.contains("translate("))
        #expect(Self.count("<marker", in: svg) == 1)
        let single = try #require(FigureDrawing.defaultFigure(signature: Self.function([("head", "linked<int>")]), examples: [try Self.test(#"{"head": [1]}"#)]))
        #expect(!single.figure.svg.contains(">head</text>"), "a lone drawing needs no label")
    }

    // MARK: - Default figure: grids

    @Test("a grid parameter gets a grid of cells")
    func defaultGrid() throws {
        let sig = Self.function([("grid", "grid<int>"), ("k", "int")], returns: "grid<int>")
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"grid": [[1, 2], [3, 4]], "k": 1}"#)]))
        #expect(made.kind == "grid")
        #expect(made.figure.caption == "Example 1: grid = [[1, 2], [3, 4]]")
        #expect(made.figure.alt == "A grid, grid, of 2 rows and 2 columns. Row 1: 1, 2. Row 2: 3, 4.")
        let svg = try Self.clean(made.figure.svg)
        #expect(Self.count("<rect", in: svg) == 4)
        #expect(!svg.contains("answer"), "the default shows the input only")
    }

    @Test("letters in a grid are drawn too")
    func charGrid() throws {
        let sig = Self.function([("board", "grid<char>")], returns: "bool")
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"board": [["X", "O"], ["O", "X"]]}"#)]))
        let svg = try Self.clean(made.figure.svg)
        #expect(svg.contains(">X</text>") && svg.contains(">O</text>"))
    }

    @Test("a grid up to 12 by 12 is drawn, a bigger one isn't, and it stays small as a file")
    func gridSize() throws {
        func square(_ n: Int, _ value: Int) -> String { "[" + Array(repeating: Self.list(Array(repeating: value, count: n)), count: n).joined(separator: ", ") + "]" }
        let sig = Self.function([("grid", "grid<int>")])
        let largest = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"grid": \#(square(12, 99))}"#)]))
        let svg = try Self.clean(largest.figure.svg)
        #expect(svg.utf8.count < FigureSanitizer.maxBytes * 3 / 4)
        #expect(largest.figure.caption == "Example 1: grid, 12 rows of 12")
        #expect(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"grid": \#(square(13, 1))}"#)]) == nil)
        // Three digits in twelve columns would need text smaller than the figure allows.
        #expect(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"grid": \#(square(12, 1234))}"#)]) == nil)
    }

    // MARK: - Default figure: what gets none

    @Test("a bare list of lists, a lone number, a grid of words or a list of trees gets no default")
    func ambiguousGetsNothing() throws {
        let example = try Self.test(#"{"a": [[1, 2], [3, 4]], "n": 5, "k": 2.5, "ok": true}"#)
        for (name, type) in [("a", "list<list<int>>"), ("a", "grid<string>"), ("a", "list<tree<int>>"), ("a", "narytree"),
                             ("n", "int"), ("n", "long"), ("k", "double"), ("ok", "bool")] {
            #expect(FigureDrawing.defaultFigure(signature: Self.function([(name, type)]), examples: [example]) == nil, "\(type)")
        }
        #expect(FigureDrawing.defaultFigure(signature: nil, examples: [example]) == nil)
        #expect(FigureDrawing.defaultFigure(signature: Self.treeSignature, examples: []) == nil)
    }

    // MARK: - Default figure: plain lists and strings

    @Test("a plain list of five or more values is drawn as cells with their positions")
    func defaultArray() throws {
        let sig = Self.function([("nums", "list<int>"), ("k", "int")])
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"nums": [4, 1, 3, 0, 1, 5], "k": 2}"#)]))
        #expect(made.kind == "array")
        #expect(made.figure.id == "example-1-array")
        #expect(made.figure.caption == "Example 1: nums = [4, 1, 3, 0, 1, 5]")
        #expect(made.figure.alt == "A row of 6 values, nums, numbered from 0 to 5: 4, 1, 3, 0, 1, 5.")
        let svg = try Self.clean(made.figure.svg)
        #expect(Self.count("<rect", in: svg) == 6)
        #expect(svg.contains(">5</text>"))
        #expect(!svg.contains(">k</text>"), "a lone number is not drawn")
        #expect(!svg.contains("<g class=\"target\"><rect"), "no marks on a default")
    }

    @Test("the line between a list worth drawing and one the example already shows is five values, and 24 at the top")
    func arrayLimits() throws {
        let sig = Self.function([("nums", "list<int>")])
        func made(_ n: Int) throws -> (kind: String, figure: StatementFigure)? {
            FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"nums": \#(Self.list(Array(0..<n)))}"#)])
        }
        #expect(try made(0) == nil)
        #expect(try made(4) == nil)
        #expect(try made(5) != nil)
        #expect(try made(24) != nil)
        #expect(try made(25) == nil)
        #expect(FigureDrawing.defaultSequenceSize == 5...24)
    }

    @Test("a long list says how big it is in the caption; words get wider cells; words too wide are not drawn")
    func arrayCaptionAndWords() throws {
        let sig = Self.function([("nums", "list<int>")])
        let big = Self.list((1...24).map { 1000 + $0 })
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"nums": \#(big)}"#)]))
        #expect(made.figure.caption == "Example 1: nums, 24 values")
        let words = Self.function([("words", "list<string>")])
        let some = try #require(FigureDrawing.defaultFigure(signature: words, examples: [try Self.test(#"{"words": ["ab", "abab", "ba", "aba", "xyzzy"]}"#)]))
        #expect(some.figure.caption == "Example 1: words = [\"ab\", \"abab\", \"ba\", \"aba\", \"xyzzy\"]")
        try Self.clean(some.figure.svg)
        let long = #"{"words": ["internationalization", "localization", "accessibility", "documentation", "configuration"]}"#
        #expect(FigureDrawing.defaultFigure(signature: words, examples: [try Self.test(long)]) == nil)
        for type in ["list<char>", "list<bool>", "list<double>", "list<long>"] {
            let value = type == "list<char>" ? #"["a", "b", "c", "d", "e"]"# : type == "list<bool>" ? "[true, false, true, true, false]" : "[1.5, 2, 3.25, 4, 5]"
            #expect(FigureDrawing.defaultFigure(signature: Self.function([("xs", type)]), examples: [try Self.test(#"{"xs": \#(value)}"#)]) != nil, "\(type)")
        }
    }

    @Test("a string of five to 24 characters is drawn character by character")
    func defaultString() throws {
        let sig = Self.function([("s", "string")], returns: "bool")
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"s": "abcabcbb"}"#)]))
        #expect(made.kind == "string")
        #expect(made.figure.caption == "Example 1: s = \"abcabcbb\"")
        #expect(made.figure.alt == "A string, s, of 8 characters: \"abcabcbb\".")
        let svg = try Self.clean(made.figure.svg)
        #expect(Self.count("<rect", in: svg) == 8)
        func drawn(_ text: String) throws -> Bool {
            FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"s": "\#(text)"}"#)]) != nil
        }
        #expect(try !drawn("abcd"))
        #expect(try drawn("abcde"))
        #expect(try drawn(String(repeating: "a", count: 24)))
        #expect(try !drawn(String(repeating: "a", count: 25)))
        #expect(try !drawn(""))
    }

    @Test("two plain lists share one figure, each named; a number beside them isn't drawn; a third list isn't either")
    func twoSequences() throws {
        let sig = Self.function([("nums1", "list<int>"), ("nums2", "list<int>"), ("k", "int")])
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"nums1": [1, 2, 3, 4, 5], "nums2": [6, 7, 8, 9, 10], "k": 3}"#)]))
        #expect(made.kind == "array+array")
        #expect(made.figure.caption == "Example 1: nums1 = [1, 2, 3, 4, 5], nums2 = [6, 7, 8, 9, 10]")
        let svg = try Self.clean(made.figure.svg)
        #expect(svg.contains(">nums1</text>") && svg.contains(">nums2</text>"))
        #expect(Self.count("<rect", in: svg) == 10)
        let three = Self.function([("a", "list<int>"), ("b", "list<int>"), ("c", "list<int>")])
        let one = try #require(FigureDrawing.defaultFigure(signature: three, examples: [try Self.test(#"{"a": [1,2,3,4,5], "b": [1,2,3,4,5], "c": [1,2,3,4,5]}"#)]))
        #expect(Self.count("<rect", in: one.figure.svg) == 10)
        // A list too short to draw is skipped, and the string beside it is drawn on its own.
        let mixed = Self.function([("nums", "list<int>"), ("s", "string")])
        let only = try #require(FigureDrawing.defaultFigure(signature: mixed, examples: [try Self.test(#"{"nums": [1, 2], "s": "hello"}"#)]))
        #expect(only.kind == "string")
        #expect(!only.figure.svg.contains(">s</text>"), "a lone drawing needs no label")
    }

    @Test("a tree and a list in one signature: the first two that can be drawn, in the signature's order")
    func structuredAndSequence() throws {
        let sig = Self.function([("root", "tree<int>"), ("path", "list<int>")])
        let made = try #require(FigureDrawing.defaultFigure(signature: sig, examples: [try Self.test(#"{"root": [1, 2, 3], "path": [1, 2, 3, 4, 5]}"#)]))
        #expect(made.kind == "tree+array")
        #expect(made.figure.caption == "Example 1: root = [1, 2, 3], path = [1, 2, 3, 4, 5]")
    }

    // MARK: - Default figure: classes

    static let kth = CatalogSignature(kind: "class", name: "KthLargest")

    @Test("a class gets its calls with what each returned")
    func defaultCalls() throws {
        let example = try Self.test(
            #"{"calls": ["KthLargest", "add", "add", "add"], "inputs": [[3, [4, 5, 8, 2]], [3], [5], [10]]}"#,
            expected: "[null, 4, 5, 5]")
        let made = try #require(FigureDrawing.defaultFigure(signature: Self.kth, examples: [example]))
        #expect(made.kind == "calls")
        #expect(made.figure.caption == "Example 1: the calls made to KthLargest and what each returns.")
        #expect(made.figure.alt == "The calls made to KthLargest, one after another. First, KthLargest(3, [4, 5, 8, 2]). add(3) returns 4. add(5) returns 5. add(10) returns 5.")
        let svg = try Self.clean(made.figure.svg)
        #expect(svg.contains(">KthLargest(3, [4, 5, 8, 2])</text>"))
        #expect(svg.contains(">add(3)</text>"))
        #expect(Self.count("<rect", in: svg) == 4)
    }

    @Test("a call that returns nothing shows no result, and too many calls aren't drawn")
    func callsLimits() throws {
        let some = try Self.test(#"{"calls": ["Stack", "push", "pop"], "inputs": [[], [1], []]}"#, expected: "[null, null, 1]")
        let drawing = try #require(FigureDrawing.calls(signature: Self.kth, test: some, limit: 10))
        let svg = try Self.clean(FigureDrawing.compose([.init(name: nil, drawing: drawing)]))
        #expect(Self.count("→", in: svg) == 1)
        let many = try Self.test(
            #"{"calls": ["C"\#(String(repeating: ", \"m\"", count: 10))], "inputs": [[]\#(String(repeating: ", []", count: 10))]}"#,
            expected: "[null" + String(repeating: ", 1", count: 10) + "]")
        #expect(FigureDrawing.calls(signature: Self.kth, test: many, limit: 10) == nil)
        #expect(FigureDrawing.calls(signature: Self.kth, test: many, limit: 14) != nil)
        let wide = try Self.test(#"{"calls": ["C", "m"], "inputs": [[], [\#(Self.list(Array(1...40)))]]}"#, expected: "[null, 1]")
        #expect(FigureDrawing.calls(signature: Self.kth, test: wide, limit: 10) == nil)
    }

    // MARK: - Explicit figures

    static let shift = function([("grid", "list<list<int>>"), ("k", "int")], returns: "list<list<int>>")

    @Test("a grid figure with no value draws the first grid and the answer beside it")
    func explicitGrid() throws {
        let example = try Self.test(#"{"grid": [[1, 2], [3, 4]], "k": 1}"#, expected: "[[4, 1], [2, 3]]")
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("grid"), signature: Self.shift, examples: [example]))
        #expect(Self.count("<rect", in: svg) == 8)
        #expect(svg.contains(">answer</text>") && svg.contains(">grid</text>"))
        #expect(svg.contains("marker-end"))
        #expect(svg.contains(">4</text>"))
    }

    @Test("a grid's marks: cells, rows and the cells of a path")
    func gridMarks() throws {
        let example = try Self.test(#"{"grid": [[1, 2, 3], [4, 5, 6]], "k": 1}"#, expected: "[[6, 1, 2], [3, 4, 5]]")
        let marks = [
            CatalogQuestion.Figure.Mark(type: "cell", at: [0, 1]),
            CatalogQuestion.Figure.Mark(type: "range", from: 1, to: 1),
            CatalogQuestion.Figure.Mark(type: "path", at: [0, 0, 0, 1, 1, 1]),
        ]
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("grid", value: "grid", marks: marks), signature: Self.shift, examples: [example]))
        let target = try #require(svg.components(separatedBy: "<g class=\"target\">").dropFirst().first?.components(separatedBy: "</g>").first)
        // Cell [0, 1], row 1, and the path [0, 0], [0, 1], [1, 1] make five cells.
        #expect(Self.count("<rect", in: target) == 5)
    }

    @Test("a figure that names a missing test or parameter draws nothing")
    func missing() throws {
        let example = try Self.test(#"{"grid": [[1]], "k": 1}"#)
        #expect(FigureDrawing.svg(for: Self.figure("grid", value: "nope"), signature: Self.shift, examples: [example]) == nil)
        var other = Self.figure("grid")
        other.test = "example-9"
        #expect(FigureDrawing.svg(for: other, signature: Self.shift, examples: [example]) == nil)
        #expect(FigureDrawing.svg(for: Self.figure("hologram"), signature: Self.shift, examples: [example]) == nil)
    }

    @Test("an array with a marked range and a label")
    func arrayMarks() throws {
        let example = try Self.test(#"{"nums": [4, 1, 3, 0, 1, 5]}"#)
        let sig = Self.function([("nums", "list<int>")])
        let marks = [CatalogQuestion.Figure.Mark(type: "range", from: 1, to: 3, label: "this part"), CatalogQuestion.Figure.Mark(type: "cell", at: [5])]
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("array", marks: marks), signature: sig, examples: [example]))
        let target = try #require(svg.components(separatedBy: "<g class=\"target\">").dropFirst().first?.components(separatedBy: "</g>").first)
        #expect(Self.count("<rect", in: target) == 4)
        #expect(svg.contains(">this part</text>"))
        #expect(svg.contains(">5</text>"))
        let tooLong = try Self.test(#"{"nums": \#(Self.list(Array(0..<37)))}"#)
        #expect(FigureDrawing.svg(for: Self.figure("array"), signature: sig, examples: [tooLong]) == nil)
    }

    @Test("a long array wraps to rows with their positions underneath")
    func arrayWraps() throws {
        let example = try Self.test(#"{"nums": \#(Self.list(Array(1...30)))}"#)
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("array"), signature: Self.function([("nums", "list<int>")]), examples: [example]))
        #expect(Self.count("<rect", in: svg) == 30)
        #expect(svg.contains(">29</text>"))
    }

    @Test("a string is drawn character by character, a space as a visible mark")
    func stringFigure() throws {
        let example = try Self.test(#"{"s": "ab c"}"#)
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("string", marks: [.init(type: "range", from: 0, to: 1)]), signature: Self.function([("s", "string")]), examples: [example]))
        #expect(Self.count("<rect", in: svg) == 4)
        #expect(svg.contains(">␣</text>"))
        #expect(FigureDrawing.string(try JSONValue.parse("\"\""), marks: []) == nil)
        #expect(FigureDrawing.string(.string(String(repeating: "a", count: 37)), marks: []) == nil)
    }

    @Test("intervals are bars on a shared line, in the order given")
    func intervalsFigure() throws {
        let example = try Self.test(#"{"intervals": [[1, 3], [2, 6], [8, 10], [5, 5]]}"#)
        let sig = Self.function([("intervals", "list<list<int>>")])
        let marked = try Self.clean(FigureDrawing.svg(for: Self.figure("intervals", marks: [.init(type: "cell", at: [1])]), signature: sig, examples: [example]))
        #expect(marked.contains("<g class=\"target\"><rect"))
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("intervals"), signature: sig, examples: [example]))
        #expect(Self.count("<rect", in: svg) == 3)
        #expect(Self.count("<circle", in: svg) == 1, "a point interval is a dot")
        #expect(svg.contains(">[8, 10]</text>"))
        let xs = Self.numbers(svg, attribute: "x", in: "rect")
        #expect(xs[0] < xs[1] && xs[1] < xs[2])
        #expect(FigureDrawing.intervals(try JSONValue.parse("[[4, 2]]"), marks: []) == nil)
        #expect(FigureDrawing.intervals(try JSONValue.parse("[[1, 2, 3]]"), marks: []) == nil)
        #expect(FigureDrawing.intervals(try JSONValue.parse("[]"), marks: []) == nil)
    }

    @Test("a graph from pairs: undirected lines, or arrows when it says directed")
    func graphFigure() throws {
        let example = try Self.test(#"{"edges": [[0, 1], [1, 2], [2, 0]], "n": 3}"#)
        let sig = Self.function([("edges", "list<list<int>>"), ("n", "int")])
        let plain = try Self.clean(FigureDrawing.svg(for: Self.figure("graph"), signature: sig, examples: [example]))
        #expect(Self.count("<circle", in: plain) == 3)
        #expect(Self.count("<line", in: plain) == 3)
        #expect(!plain.contains("marker-end"))
        let arrows = try Self.clean(FigureDrawing.svg(for: Self.figure("graph", value: "edges", directed: true), signature: sig, examples: [example]))
        #expect(Self.count("marker-end", in: arrows) == 3)
        let marks = [CatalogQuestion.Figure.Mark(type: "path", at: [0, 1, 2]), CatalogQuestion.Figure.Mark(type: "node", at: [2])]
        let lit = try Self.clean(FigureDrawing.svg(for: Self.figure("graph", marks: marks), signature: sig, examples: [example]))
        let picked = try #require(lit.components(separatedBy: "<g class=\"line\">").dropFirst().first?.components(separatedBy: "</g>").first)
        #expect(Self.count("<line", in: picked) == 2)
    }

    @Test("the provided graph's node list is drawn with its values, each link once")
    func providedGraph() throws {
        let example = try Self.test(#"{"node": [[5, [1, 2]], [6, [0, 2]], [7, [0, 1]]]}"#)
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("graph"), signature: Self.function([("node", "graph")]), examples: [example]))
        #expect(Self.count("<circle", in: svg) == 3 && Self.count("<line", in: svg) == 3)
        #expect(svg.contains(">5</text>") && svg.contains(">7</text>"))
        #expect(FigureDrawing.graph(try JSONValue.parse("[[0, 1], [2, 3], [4, 5], [6, 7], [8, 9], [10, 11], [12, 13]]"), marks: [], directed: false) == nil)
        #expect(FigureDrawing.graph(try JSONValue.parse(#"[["a", "b"]]"#), marks: [], directed: false) == nil)
    }

    @Test("a tree's marks: nodes and a path from the root")
    func treeMarks() throws {
        let example = try Self.test(#"{"root": [3, 9, 20, null, null, 15, 7]}"#)
        let marks = [CatalogQuestion.Figure.Mark(type: "path", at: [0, 2, 6]), CatalogQuestion.Figure.Mark(type: "node", at: [1])]
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("tree", marks: marks), signature: Self.treeSignature, examples: [example]))
        let picked = try #require(svg.components(separatedBy: "<g class=\"line\">").dropFirst().first?.components(separatedBy: "</g>").first)
        #expect(Self.count("<line", in: picked) == 2)
        let lit = try #require(svg.components(separatedBy: "<g class=\"target\">").dropFirst().first?.components(separatedBy: "</g>").first)
        #expect(Self.count("<circle", in: lit) == 4, "the path's three nodes and the marked one")
    }

    @Test("calls as an explicit figure")
    func explicitCalls() throws {
        let example = try Self.test(#"{"calls": ["C", "go"], "inputs": [[], [2]]}"#, expected: "[null, 7]")
        let svg = try Self.clean(FigureDrawing.svg(for: Self.figure("calls"), signature: Self.kth, examples: [example]))
        #expect(svg.contains(">go(2)</text>") && svg.contains(">7</text>"))
    }

    @Test("columns still go through the original drawing")
    func columnsStillDrawn() throws {
        let example = try Self.test(#"{"height": [4, 1, 3]}"#)
        var columns = Self.figure("columns")
        columns.height = "height"
        let svg = try Self.clean(CatalogQuestion.drawn(columns, signature: Self.function([("height", "list<int>")]), examples: [example]))
        #expect(svg.contains("class=\"bar\""))
    }

    // MARK: - Through the dossier

    static func question(parameter: String = "values", figures: String = "[]", neverReveal: String = "[]") throws -> CatalogQuestion {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
            .replacingOccurrences(of: #"{"name": "a", "type": "int"}"#, with: #"{"name": "\#(parameter)", "type": "linked<int>"}"#)
            .replacingOccurrences(of: #""a": 2"#, with: #""\#(parameter)": [1, 2]"#)
            .replacingOccurrences(of: #""a": -4"#, with: #""\#(parameter)": [4]"#)
            .replacingOccurrences(of: #""figures": []"#, with: #""figures": \#(figures)"#)
            .replacingOccurrences(of: #""neverReveal": []"#, with: #""neverReveal": \#(neverReveal)"#)
        return try CatalogQuestion.decode(Data(json.utf8))
    }

    @Test("a question with no figures.yaml gets the default; one with a figures.yaml doesn't")
    func dossierGetsDefault() throws {
        let dossier = try Self.question().dossier()
        let figure = try #require(dossier.figures?.first)
        #expect(dossier.figures?.count == 1)
        #expect(figure.id == "example-1-linked")
        #expect(figure.caption == "Example 1: values = [1, 2]")
        #expect(DossierInvariants.check(dossier).filter { $0.severity == .error && $0.subject == figure.id }.isEmpty)

        let own = #"[{"id": "mine", "kind": "svg", "svg": "<svg viewBox=\"0 0 10 10\"><rect class=\"bar\" x=\"1\" y=\"1\" width=\"4\" height=\"4\"/></svg>", "caption": "Mine.", "alt": "A single square drawn by hand."}]"#
        let drawn = try Self.question(figures: own).dossier()
        #expect(drawn.figures?.map(\.id) == ["mine"])
    }

    @Test("a default whose words are a technique word or a neverReveal phrase is left out")
    func dossierDropsRevealingDefault() throws {
        // "stack" names a data structure; this statement never says it.
        #expect(try Self.question(parameter: "stack").dossier().figures?.isEmpty ?? true)
        #expect(try Self.question(parameter: "head", neverReveal: #"["head"]"#).dossier().figures?.isEmpty ?? true)
        #expect(try Self.question(parameter: "head").dossier().figures?.count == 1)
        // The interviewer's filter holds back a locked phrase wherever it would be said, a figure's alt text included.
        #expect(try Self.question(parameter: "head", neverReveal: #"["chain of"]"#).dossier().figures?.isEmpty ?? true)
    }

    static func listQuestion(parameter: String, values: String = "[1, 2, 3, 4, 5]", neverReveal: String = "[]") throws -> CatalogQuestion {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
            .replacingOccurrences(of: #"{"name": "a", "type": "int"}"#, with: #"{"name": "\#(parameter)", "type": "list<int>"}"#)
            .replacingOccurrences(of: #""a": 2"#, with: #""\#(parameter)": \#(values)"#)
            .replacingOccurrences(of: #""a": -4"#, with: #""\#(parameter)": [4]"#)
            .replacingOccurrences(of: #""neverReveal": []"#, with: #""neverReveal": \#(neverReveal)"#)
        return try CatalogQuestion.decode(Data(json.utf8))
    }

    @Test("a plain list reaches the dossier, unless a word in the figure is one the figure may not say")
    func dossierList() throws {
        let figure = try #require(try Self.listQuestion(parameter: "values").dossier().figures?.first)
        #expect(figure.id == "example-1-array")
        #expect(figure.caption == "Example 1: values = [1, 2, 3, 4, 5]")
        #expect(try Self.listQuestion(parameter: "sorted_values").dossier().figures?.isEmpty ?? true, "a technique word in the name")
        #expect(try Self.listQuestion(parameter: "values", neverReveal: #"["numbered from"]"#).dossier().figures?.isEmpty ?? true)
        #expect(try Self.listQuestion(parameter: "values", values: "[1, 2, 3]").dossier().figures?.isEmpty ?? true, "too short to be worth a figure")
    }

    @Test("an example the figure can't draw leaves the dossier without one")
    func dossierWithoutDrawable() throws {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
        let dossier = try CatalogQuestion.decode(Data(json.utf8)).dossier()
        #expect(dossier.figures?.isEmpty ?? true)
    }
}
