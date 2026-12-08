import OpenGrindCore

/// The code a candidate starts from: the signature the harness calls, with empty bodies,
/// and the `ListNode`/`TreeNode` definitions shown as comments (the harness provides the
/// real ones), the way online judges present them.
enum StarterCode {
    static func make(for signature: Signature, language: CodeLanguage) -> String {
        let definitions = nodeDefinitions(for: signature, language: language)
        let body: String
        switch (language, signature) {
        case (.python, .function(let f)): body = python(f)
        case (.python, .design(let d)): body = python(d)
        case (.cpp, .function(let f)): body = cpp(f)
        case (.cpp, .design(let d)): body = cpp(d)
        case (.java, .function(let f)): body = java(f)
        case (.java, .design(let d)): body = java(d)
        case (.javascript, .function(let f)): body = javaScript(f)
        case (.javascript, .design(let d)): body = javaScript(d)
        // A SQL question's starter comes from its task (`sql(_:)`), not from a signature.
        case (.sql, _): body = ""
        }
        var header = ""
        if language == .python {
            var typing: [String] = []
            if signature.allTypes.contains(where: \.isList) { typing.append("List") }
            if signature.mentions(.listNode) || signature.mentions(.treeNode)
                || signature.kinds.contains(where: { $0.className == "Node" || $0 == .employee }) { typing.append("Optional") }
            if !typing.isEmpty { header = "from typing import \(typing.joined(separator: ", "))\n\n" }
        }
        if language == .javascript { header = javaScriptLibraryNote }
        return header + definitions + body
    }

    /// What a SQL candidate starts from: the columns to return, and where the query goes.
    static func sql(_ task: SQLTask) -> String {
        let columns = task.columns.joined(separator: ", ")
        let order = task.ordered ? "in the order the statement gives" : "in any row order"
        return "-- Return the columns \(columns), \(order).\n-- One SELECT, or WITH … SELECT, in SQLite.\n\nSELECT "
    }

    /// The usual judge JavaScript environment has these priority queues as globals and says so on its
    /// environment page; OpenGrind has no such page, so the starter says it. Every JavaScript
    /// starter carries it, so it hints at nothing about a particular problem.
    ///
    /// It names the classes and nothing else, because the editor text counts as something
    /// the candidate said: the output filter lets the interviewer use any `neverReveal`
    /// phrase the candidate's text contains (`InterviewEngine.filterContext`). The filter
    /// reads `MinPriorityQueue` as one word, but the package path it used to quote,
    /// `@datastructures-js/priority-queue`, reads as "priority queue" and unlocked that
    /// phrase in every JavaScript interview. Its words also go first into the speech
    /// recogniser's vocabulary, which takes the first 60 identifiers in the code.
    static let javaScriptLibraryNote = """
        // Preloaded: MinPriorityQueue, MaxPriorityQueue, PriorityQueue.


        """

    /// What a Build candidate can trip on when the project grows past one file. One comment, generated per language.
    static func projectNote(_ language: CodeLanguage) -> String {
        switch language {
        case .python: "# Other classes can go in new files: from helpers import Thing.\n# Each file imports what it uses, and no file imports this one.\n\n"
        case .java: "// Other classes can go in new files beside this one, with no package line.\n\n"
        case .cpp: "// Other classes can go in new .hpp and .cpp files. Never #include a .cpp file, and don't write main.\n\n"
        case .javascript: "// Keep this class in this file. Other files use module.exports, and this one require('./models').\n\n"
        case .sql: ""
        }
    }

    /// `code` with each four-space step of a line's leading spaces made `indentSize` spaces, for the editor's indent setting.
    /// Spaces left over (a comment's ` * `) stay as they are.
    static func reindent(_ code: String, indentSize: Int) -> String {
        guard indentSize != 4 else { return code }
        let lines = code.split(separator: "\n", omittingEmptySubsequences: false).map { (line: Substring) -> String in
            let spaces: Int = line.prefix { $0 == " " }.count
            let indent = String(repeating: " ", count: spaces / 4 * indentSize + spaces % 4)
            return indent + String(line.dropFirst(spaces))
        }
        return lines.joined(separator: "\n")
    }

    /// Methods with empty bodies, indented as they sit inside the class.
    static func stubs(_ methods: [DesignSignature.Method], language: CodeLanguage) -> String {
        let blocks = methods.map { m -> String in
            let name = Naming.camelCase(m.name)
            switch language {
            case .python: return "    def \(m.name)(\(pythonParams(m.params, selfFirst: true))) -> \(PythonTypes.annotation(m.returns)):\n        pass\n"
            case .cpp: return "    \(CppTypes.value(m.returns)) \(name)(\(cppParams(m.params))) {\n        \n    }\n"
            case .java: return "    public \(JavaTypes.returnType(m.returns)) \(name)(\(javaParams(m.params))) {\n        \n    }\n"
            case .javascript: return jsDoc(m.params, returns: m.returns, indent: "    ")
                + "    \(name)(\(m.params.map { Naming.camelCase($0.name) }.joined(separator: ", "))) {\n        \n    }\n"
            case .sql: return ""
            }
        }
        return blocks.joined(separator: "\n")
    }

    // MARK: Python

    private static func pythonParams(_ params: [Param], selfFirst: Bool) -> String {
        let list = params.map { "\($0.name): \(PythonTypes.annotation($0.type))" }
        return ((selfFirst ? ["self"] : []) + list).joined(separator: ", ")
    }

    private static func python(_ f: FunctionSignature) -> String {
        "def \(f.name)(\(pythonParams(f.passedParams, selfFirst: false))) -> \(PythonTypes.annotation(f.returns)):\n    pass\n"
    }

    private static func python(_ d: DesignSignature) -> String {
        var out = "class \(d.className):\n\n"
        out += "    def __init__(\(pythonParams(d.constructor.filter(\.isPassed), selfFirst: true))):\n        pass\n"
        for m in d.methods {
            out += "\n    def \(m.name)(\(pythonParams(m.params, selfFirst: true))) -> \(PythonTypes.annotation(m.returns)):\n        pass\n"
        }
        return out
    }

    // MARK: C++

    private static func cppParams(_ params: [Param]) -> String {
        params.map { "\(CppTypes.parameter($0.type)) \(Naming.camelCase($0.name))" }.joined(separator: ", ")
    }

    private static func cpp(_ f: FunctionSignature) -> String {
        "class Solution {\npublic:\n    \(CppTypes.value(f.returns)) \(Naming.camelCase(f.name))(\(cppParams(f.passedParams))) {\n        \n    }\n};\n"
    }

    private static func cpp(_ d: DesignSignature) -> String {
        var out = "class \(d.className) {\npublic:\n"
        out += "    \(d.className)(\(cppParams(d.constructor.filter(\.isPassed)))) {\n        \n    }\n"
        for m in d.methods {
            out += "\n    \(CppTypes.value(m.returns)) \(Naming.camelCase(m.name))(\(cppParams(m.params))) {\n        \n    }\n"
        }
        return out + "};\n"
    }

    // MARK: Java

    private static func javaParams(_ params: [Param]) -> String {
        params.map { "\(JavaTypes.parameter($0.type)) \(Naming.camelCase($0.name))" }.joined(separator: ", ")
    }

    /// Java has no globals: a provided `isBadVersion` is a method of the class the solution extends.
    private static func javaExtends(_ params: [Param]) -> String {
        params.compactMap { $0.type.kind }.first(where: \.isGlobal).map { " extends \($0.className)" } ?? ""
    }

    private static func java(_ f: FunctionSignature) -> String {
        "class Solution\(javaExtends(f.params)) {\n    public \(JavaTypes.returnType(f.returns)) \(Naming.camelCase(f.name))(\(javaParams(f.passedParams))) {\n        \n    }\n}\n"
    }

    private static func java(_ d: DesignSignature) -> String {
        var out = "class \(d.className)\(javaExtends(d.constructor)) {\n\n"
        out += "    public \(d.className)(\(javaParams(d.constructor.filter(\.isPassed)))) {\n        \n    }\n"
        for m in d.methods {
            out += "\n    public \(JavaTypes.returnType(m.returns)) \(Naming.camelCase(m.name))(\(javaParams(m.params))) {\n        \n    }\n"
        }
        return out + "}\n"
    }

    // MARK: JavaScript

    private static func jsDoc(_ params: [Param], returns: ValueType?, indent: String) -> String {
        var lines = params.map { "\(indent) * @param {\(JavaScriptTypes.jsDoc($0.type))} \(Naming.camelCase($0.name))" }
        if let returns { lines.append("\(indent) * @return {\(JavaScriptTypes.jsDoc(returns))}") }
        guard !lines.isEmpty else { return "" }
        return "\(indent)/**\n" + lines.joined(separator: "\n") + "\n\(indent) */\n"
    }

    private static func javaScript(_ f: FunctionSignature) -> String {
        let params = f.passedParams.map { Naming.camelCase($0.name) }.joined(separator: ", ")
        return jsDoc(f.passedParams, returns: f.returns, indent: "")
            + "function \(Naming.camelCase(f.name))(\(params)) {\n    \n}\n"
    }

    private static func javaScript(_ d: DesignSignature) -> String {
        var out = "class \(d.className) {\n"
        let constructor = d.constructor.filter(\.isPassed)
        out += jsDoc(constructor, returns: nil, indent: "    ")
        out += "    constructor(\(constructor.map { Naming.camelCase($0.name) }.joined(separator: ", "))) {\n        \n    }\n"
        for m in d.methods {
            out += "\n" + jsDoc(m.params, returns: m.returns, indent: "    ")
            out += "    \(Naming.camelCase(m.name))(\(m.params.map { Naming.camelCase($0.name) }.joined(separator: ", "))) {\n        \n    }\n"
        }
        return out + "}\n"
    }

    // MARK: ListNode / TreeNode comments

    private static func nodeDefinitions(for signature: Signature, language: CodeLanguage) -> String {
        var blocks: [String] = []
        if signature.mentions(.listNode) { blocks.append(listNodeComment(language)) }
        if signature.mentions(.treeNode) { blocks.append(treeNodeComment(language)) }
        blocks += signature.kinds.map { KindDefinition($0).comment(language) }
        return blocks.map { $0 + "\n" }.joined()
    }

    private static func listNodeComment(_ language: CodeLanguage) -> String {
        switch language {
        case .python:
            """
            # Definition for singly-linked list.
            # class ListNode:
            #     def __init__(self, val=0, next=None):
            #         self.val = val
            #         self.next = next

            """
        case .cpp:
            """
            /**
             * Definition for singly-linked list.
             * struct ListNode {
             *     int val;
             *     ListNode *next;
             *     ListNode() : val(0), next(nullptr) {}
             *     ListNode(int x) : val(x), next(nullptr) {}
             *     ListNode(int x, ListNode *next) : val(x), next(next) {}
             * };
             */

            """
        case .java:
            """
            /**
             * Definition for singly-linked list.
             * class ListNode {
             *     int val;
             *     ListNode next;
             *     ListNode() {}
             *     ListNode(int val) { this.val = val; }
             *     ListNode(int val, ListNode next) { this.val = val; this.next = next; }
             * }
             */

            """
        case .sql: ""
        case .javascript:
            """
            /**
             * Definition for singly-linked list.
             * function ListNode(val, next) {
             *     this.val = (val === undefined ? 0 : val);
             *     this.next = (next === undefined ? null : next);
             * }
             */

            """
        }
    }

    private static func treeNodeComment(_ language: CodeLanguage) -> String {
        switch language {
        case .python:
            """
            # Definition for a binary tree node.
            # class TreeNode:
            #     def __init__(self, val=0, left=None, right=None):
            #         self.val = val
            #         self.left = left
            #         self.right = right

            """
        case .cpp:
            """
            /**
             * Definition for a binary tree node.
             * struct TreeNode {
             *     int val;
             *     TreeNode *left;
             *     TreeNode *right;
             *     TreeNode() : val(0), left(nullptr), right(nullptr) {}
             *     TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
             *     TreeNode(int x, TreeNode *left, TreeNode *right) : val(x), left(left), right(right) {}
             * };
             */

            """
        case .java:
            """
            /**
             * Definition for a binary tree node.
             * class TreeNode {
             *     int val;
             *     TreeNode left;
             *     TreeNode right;
             *     TreeNode() {}
             *     TreeNode(int val) { this.val = val; }
             *     TreeNode(int val, TreeNode left, TreeNode right) {
             *         this.val = val;
             *         this.left = left;
             *         this.right = right;
             *     }
             * }
             */

            """
        case .sql: ""
        case .javascript:
            """
            /**
             * Definition for a binary tree node.
             * function TreeNode(val, left, right) {
             *     this.val = (val === undefined ? 0 : val);
             *     this.left = (left === undefined ? null : left);
             *     this.right = (right === undefined ? null : right);
             * }
             */

            """
        }
    }
}

/// What the starter shows for a kind: a structure's fields, an API's methods, or the
/// provided global, in each language's spelling. Python uses snake_case members, as it does everywhere.
private struct KindDefinition {
    enum Field { case int, bool, node, nodes, ints }
    var title: String
    var className: String
    var fields: [(String, Field)] = []
    /// Name, parameters (name and type as written for C++/Java), return type; `global` when provided free-standing.
    var methods: [(String, [(String, String)], String)] = []
    /// Constructors an API class offers the candidate (only NestedInteger has any).
    var constructors: [[(String, String)]] = []
    var note: String?
    var global = false
    /// A kind with no class (the buffer a method fills): the same lines in every language.
    var plain: [String]?

    init(_ kind: ValueType.Kind) {
        className = kind.className
        switch kind {
        case .graph: title = "a node in a graph"; fields = [("val", .int), ("neighbors", .nodes)]
        case .narytree: title = "an N-ary tree node"; fields = [("val", .int), ("children", .nodes)]
        case .randomlist: title = "a list node with a random pointer"; fields = [("val", .int), ("next", .node), ("random", .node)]
        case .nexttree: title = "a binary tree node with a next pointer"; fields = [("val", .int), ("left", .node), ("right", .node), ("next", .node)]
        case .multilevel: title = "a node of a multilevel doubly linked list"; fields = [("val", .int), ("prev", .node), ("next", .node), ("child", .node)]
        case .dlist: title = "a node of a doubly linked list"; fields = [("val", .int), ("prev", .node), ("next", .node)]
        case .treelist: title = "a binary tree node"; fields = [("val", .int), ("left", .node), ("right", .node)]
        case .quadtree:
            title = "a quad tree node"
            fields = [("val", .bool), ("isLeaf", .bool), ("topLeft", .node), ("topRight", .node), ("bottomLeft", .node), ("bottomRight", .node)]
        case .employee: title = "an employee"; fields = [("id", .int), ("importance", .int), ("subordinates", .ints)]
        case .nested:
            title = "a nested integer"
            note = "An integer, or a list of nested integers. NestedInteger() starts as an empty list; NestedInteger(value) is an integer."
            constructors = [[], [("value", "int")]]
            methods = [("isInteger", [], "bool"), ("getInteger", [], "int"), ("setInteger", [("value", "int")], "void"),
                       ("add", [("ni", "NestedInteger")], "void"), ("getList", [], "list<NestedInteger>")]
        case .mountain: title = "the mountain array you are given"; methods = [("get", [("index", "int")], "int"), ("length", [], "int")]
        case .master: title = "the guessing game you are given"; methods = [("guess", [("word", "string")], "int")]
        case .formula: title = "the hidden function you are given"; methods = [("f", [("x", "int"), ("y", "int")], "int")]
        case .iterator: title = "the iterator you are given"; methods = [("hasNext", [], "bool"), ("next", [], "int")]
        case .badversion: title = "provided"; methods = [("isBadVersion", [("version", "int")], "bool")]; global = true
        case .guessgame: title = "provided"; methods = [("guess", [("num", "int")], "int")]; global = true
        case .rand7: title = "provided: a random whole number from 1 to 7"; methods = [("rand7", [], "int")]; global = true
        case .read4:
            title = "provided: reads the next four characters of a file"
            note = "read4 copies up to four characters into buf4 and returns how many it copied (0 at the end of the file)."
            methods = [("read4", [("buf4", "readbuf")], "int")]; global = true
        case .readbuf:
            title = "the buffer you fill"
            plain = ["Provided (\(title)): write the characters you read into buf from index 0 and return how many you wrote."]
        case .matrix:
            title = "the matrix you are given"
            note = "get(row, col) is 0 or 1; each row is sorted. dimensions() is [rows, columns]."
            methods = [("get", [("row", "int"), ("col", "int")], "int"), ("dimensions", [], "list<int>")]
        case .pages:
            title = "the web pages you are given"
            note = "getUrls(url) is the list of links on that page."
            methods = [("getUrls", [("url", "string")], "list<string>")]
        case .reader:
            title = "the array reader you are given"
            note = "length() is the size. query(a, b, c, d) takes four different indices: 4 if the four values are equal, 2 if three are, 0 if two and two. compareSub(l, r, x, y) compares the sums of l..r and x..y: 1, 0 or -1."
            methods = [("length", [], "int"), ("query", [("a", "int"), ("b", "int"), ("c", "int"), ("d", "int")], "int"),
                       ("compareSub", [("l", "int"), ("r", "int"), ("x", "int"), ("y", "int")], "int")]
        case .sea:
            title = "the sea you are given"
            note = "hasShips(topRight, bottomLeft) says whether any ship is inside that rectangle, edges included."
            methods = [("hasShips", [("topRight", "ints"), ("bottomLeft", "ints")], "bool")]
        case .gridmaster:
            title = "the grid master you are given"
            note = "Directions are 'U', 'D', 'L', 'R'. move returns the cost of the cell it moved to, or -1 and stays if it is blocked."
            methods = [("canMove", [("direction", "char")], "bool"), ("move", [("direction", "char")], "int"), ("isTarget", [], "bool")]
        case .robot:
            title = "the robot you are given"
            note = "It faces up at the start. move() is false when the cell ahead is blocked."
            methods = [("move", [], "bool"), ("turnLeft", [], "void"), ("turnRight", [], "void"), ("clean", [], "void")]
        }
    }

    static func snake(_ name: String) -> String {
        name.replacing(/[A-Z]/) { "_" + $0.output.lowercased() }
    }

    func comment(_ language: CodeLanguage) -> String {
        if let plain {
            return language == .python ? plain.map { "# " + $0 }.joined(separator: "\n") + "\n" : block(plain)
        }
        return switch language {
        case .python: python
        case .cpp: block(cpp)
        case .java: block(java)
        case .sql: ""
        case .javascript: block(javaScript)
        }
    }

    private func block(_ lines: [String]) -> String {
        "/**\n" + lines.map { " * " + $0 }.joined(separator: "\n") + "\n */\n"
    }

    private var python: String {
        var lines: [String]
        if !fields.isEmpty {
            let args = fields.map { name, field in Self.snake(name) + (field == .int ? "=0" : field == .bool ? "=False" : "=None") }
            lines = ["Definition for \(title).", "class \(className):", "    def __init__(self, \(args.joined(separator: ", "))):"]
            lines += fields.map { name, field in
                let n = Self.snake(name)
                return field == .nodes || field == .ints ? "        self.\(n) = \(n) if \(n) is not None else []" : "        self.\(n) = \(n)"
            }
        } else if global {
            lines = methods.map { name, params, returns in
                "Provided: \(Self.snake(name))(\(params.map { "\(Self.snake($0.0)): \(pyType($0.1))" }.joined(separator: ", "))) -> \(pyType(returns))"
            }
        } else {
            lines = ["Provided (\(title)):"] + (note.map { [$0] } ?? []) + ["class \(className):"]
            lines += constructors.last.map { params in
                ["    def __init__(self\(params.map { ", \(Self.snake($0.0)): \(pyType($0.1)) = None" }.joined())): ..."]
            } ?? []
            lines += methods.map { name, params, returns in
                "    def \(Self.snake(name))(self\(params.map { ", \(Self.snake($0.0)): \(pyType($0.1))" }.joined())) -> \(pyType(returns)): ..."
            }
        }
        return lines.map { "# " + $0 }.joined(separator: "\n") + "\n"
    }

    private func pyType(_ t: String) -> String {
        ["int": "int", "bool": "bool", "string": "str", "char": "str", "void": "None", "list<NestedInteger>": "List['NestedInteger']",
         "list<int>": "List[int]", "list<string>": "List[str]", "ints": "List[int]", "readbuf": "List[str]"][t] ?? "'\(t)'"
    }

    private var cpp: [String] {
        func type(_ f: Field) -> String {
            switch f {
            case .int: "int"
            case .bool: "bool"
            case .node: "\(className)*"
            case .nodes: "vector<\(className)*>"
            case .ints: "vector<int>"
            }
        }
        func cppType(_ t: String) -> String {
            ["string": "string", "list<NestedInteger>": "const vector<NestedInteger>&", "NestedInteger": "const NestedInteger&",
         "list<int>": "vector<int>", "list<string>": "vector<string>", "ints": "const vector<int>&", "readbuf": "char*"][t] ?? t
        }
        if !fields.isEmpty {
            var lines = ["Definition for \(title).", (className == "Node" ? "struct" : "class") + " \(className) {"]
            if className != "Node" { lines.append("public:") }
            lines += fields.map { name, f in
                "    \(type(f)) \(name)" + (f == .node ? " = nullptr;" : f == .int ? " = 0;" : f == .bool ? " = false;" : ";")
            }
            if className == "Node" {
                let first = fields[0]
                lines.append("    Node() {}")
                lines.append("    Node(\(type(first.1)) _\(first.0)) : \(first.0)(_\(first.0)) {}")
                lines.append("    Node(\(fields.map { "\(type($0.1)) _\($0.0)" }.joined(separator: ", ")))")
                lines.append("        : \(fields.map { "\($0.0)(_\($0.0))" }.joined(separator: ", ")) {}")
            }
            return lines + ["};"]
        }
        let decls = methods.map { name, params, returns in
            "\(cppType(returns)) \(name)(\(params.map { "\(cppType($0.1)) \($0.0)" }.joined(separator: ", ")))"
                + (["isInteger", "getInteger", "getList", "hasNext"].contains(name) ? " const;" : ";")
        }
        if global { return decls.map { "Provided: " + $0 } }
        let made = constructors.map { "\(className)(\($0.map { "\($0.1) \($0.0)" }.joined(separator: ", ")));" }
        return ["Provided (\(title)):"] + (note.map { [$0] } ?? []) + ["class \(className) {", "public:"] + (made + decls).map { "    " + $0 } + ["};"]
    }

    private var java: [String] {
        func type(_ f: Field) -> String {
            switch f {
            case .int: "int"
            case .bool: "boolean"
            case .node: className
            case .nodes: "List<\(className)>"
            case .ints: "List<Integer>"
            }
        }
        func javaType(_ t: String) -> String {
            ["bool": "boolean", "string": "String", "list<NestedInteger>": "List<NestedInteger>", "list<int>": "List<Integer>",
         "list<string>": "List<String>", "ints": "int[]", "readbuf": "char[]"][t] ?? t
        }
        if !fields.isEmpty {
            var lines = ["Definition for \(title).", "class \(className) {"] + fields.map { "    public \(type($0.1)) \($0.0);" }
            if className == "Node" {
                let first = fields[0]
                lines += ["    public Node() {}", "    public Node(\(type(first.1)) \(first.0)) { this.\(first.0) = \(first.0); }",
                          "    public Node(\(fields.map { "\(type($0.1)) \($0.0)" }.joined(separator: ", "))) { ... }"]
            }
            return lines + ["}"]
        }
        let decls = methods.map { name, params, returns in
            "\(javaType(returns)) \(name)(\(params.map { "\(javaType($0.1)) \($0.0)" }.joined(separator: ", ")))"
        }
        if global { return ["Provided by \(className), which your class extends:"] + decls.map { "    " + $0 } }
        if className == "Iterator" { return ["Provided (\(title)): java.util.Iterator<Integer>, with hasNext() and next()."] }
        let made = constructors.map { "public \(className)(\($0.map { "\($0.1) \($0.0)" }.joined(separator: ", ")));" }
        return ["Provided (\(title)):"] + (note.map { [$0] } ?? []) + ["class \(className) {"] + made.map { "    " + $0 }
            + decls.map { "    public \($0);" } + ["}"]
    }

    private var javaScript: [String] {
        if !fields.isEmpty {
            return ["Definition for \(title).", "function \(className)(\(fields.map(\.0).joined(separator: ", "))) {"] + fields.map { name, f in
                let empty = f == .nodes || f == .ints ? "[]" : f == .int ? "0" : f == .bool ? "false" : "null"
                return "    this.\(name) = (\(name) === undefined ? \(empty) : \(name));"
            } + ["}"]
        }
        let decls = methods.map { name, params, _ in "\(name)(\(params.map(\.0).joined(separator: ", ")))" }
        if global { return decls.map { "Provided: " + $0 } }
        let made = constructors.last.map { ["    constructor(\($0.map(\.0).joined(separator: ", ")))"] } ?? []
        return ["Provided (\(title)):"] + (note.map { [$0] } ?? []) + ["class \(className) {"] + made + decls.map { "    \($0)" } + ["}"]
    }
}
