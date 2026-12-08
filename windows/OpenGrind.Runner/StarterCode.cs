using System.Text.RegularExpressions;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner;

/// The code a candidate starts from: the signature the harness calls, with empty bodies,
/// and the `ListNode`/`TreeNode` definitions shown as comments (the harness provides the
/// real ones), the way online judges present them.
internal static class StarterCode
{
    internal static string Make(Signature signature, CodeLanguage language)
    {
        var definitions = NodeDefinitions(signature, language);
        var body = (language, signature) switch
        {
            (CodeLanguage.Python, Signature.Function f) => Python(f.Value),
            (CodeLanguage.Python, Signature.Design d) => Python(d.Value),
            (CodeLanguage.Cpp, Signature.Function f) => Cpp(f.Value),
            (CodeLanguage.Cpp, Signature.Design d) => Cpp(d.Value),
            (CodeLanguage.Java, Signature.Function f) => Java(f.Value),
            (CodeLanguage.Java, Signature.Design d) => Java(d.Value),
            (CodeLanguage.JavaScript, Signature.Function f) => JavaScript(f.Value),
            (CodeLanguage.JavaScript, Signature.Design d) => JavaScript(d.Value),
            // A SQL question's starter comes from its task (`Sql`), not from a signature.
            (CodeLanguage.Sql, _) => "",
            _ => throw new InvalidOperationException(),
        };
        var header = "";
        if (language == CodeLanguage.Python)
        {
            var typing = new List<string>();
            if (signature.AllTypes.Any(t => t.IsList)) typing.Add("List");
            if (signature.Mentions(new ValueType.ListNode()) || signature.Mentions(new ValueType.TreeNode())
                || signature.Kinds.Any(k => k.ClassName == "Node" || k == ValueType.KindType.Employee)) typing.Add("Optional");
            if (typing.Count > 0) header = $"from typing import {string.Join(", ", typing)}\n\n";
        }
        if (language == CodeLanguage.JavaScript) header = JavaScriptLibraryNote;
        return header + definitions + body;
    }

    /// What a SQL candidate starts from: the columns to return, and where the query goes.
    internal static string Sql(SQLTask task)
    {
        var columns = string.Join(", ", task.Columns);
        var order = task.Ordered ? "in the order the statement gives" : "in any row order";
        return $"-- Return the columns {columns}, {order}.\n-- One SELECT, or WITH … SELECT, in SQLite.\n\nSELECT ";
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
    internal const string JavaScriptLibraryNote = "// Preloaded: MinPriorityQueue, MaxPriorityQueue, PriorityQueue.\n\n";

    /// What a Build candidate can trip on when the project grows past one file. One comment, generated per language.
    internal static string ProjectNote(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "# Other classes can go in new files: from helpers import Thing.\n# Each file imports what it uses, and no file imports this one.\n\n",
        CodeLanguage.Java => "// Other classes can go in new files beside this one, with no package line.\n\n",
        CodeLanguage.Cpp => "// Other classes can go in new .hpp and .cpp files. Never #include a .cpp file, and don't write main.\n\n",
        CodeLanguage.JavaScript => "// Keep this class in this file. Other files use module.exports, and this one require('./models').\n\n",
        CodeLanguage.Sql => "",
        _ => throw new InvalidOperationException(),
    };

    /// `code` with each four-space step of a line's leading spaces made `indentSize` spaces, for the editor's indent setting.
    /// Spaces left over (a comment's ` * `) stay as they are.
    internal static string Reindent(string code, int indentSize)
    {
        if (indentSize == 4) return code;
        return string.Join("\n", code.Split('\n').Select(line =>
        {
            var spaces = line.Length - line.TrimStart(' ').Length;
            return new string(' ', spaces / 4 * indentSize + spaces % 4) + line[spaces..];
        }));
    }

    /// Methods with empty bodies, indented as they sit inside the class.
    internal static string Stubs(List<DesignSignature.Method> methods, CodeLanguage language)
    {
        var blocks = methods.Select(m =>
        {
            var name = Naming.CamelCase(m.Name);
            switch (language)
            {
                case CodeLanguage.Python:
                    return $"    def {m.Name}({PythonParams(m.Params, selfFirst: true)}) -> {PythonTypes.Annotation(m.Returns)}:\n        pass\n";
                case CodeLanguage.Cpp:
                    return $"    {CppTypes.Value(m.Returns)} {name}({CppParams(m.Params)}) {{\n        \n    }}\n";
                case CodeLanguage.Java:
                    return $"    public {JavaTypes.ReturnType(m.Returns)} {name}({JavaParams(m.Params)}) {{\n        \n    }}\n";
                case CodeLanguage.JavaScript:
                    return JsDoc(m.Params, returns: m.Returns, indent: "    ")
                        + $"    {name}({string.Join(", ", m.Params.Select(p => Naming.CamelCase(p.Name)))}) {{\n        \n    }}\n";
                case CodeLanguage.Sql:
                    return "";
                default:
                    throw new InvalidOperationException();
            }
        });
        return string.Join("\n", blocks);
    }

    // MARK: Python

    private static string PythonParams(List<Param> parameters, bool selfFirst)
    {
        var list = parameters.Select(p => $"{p.Name}: {PythonTypes.Annotation(p.Type)}");
        return string.Join(", ", selfFirst ? list.Prepend("self") : list);
    }

    private static string Python(FunctionSignature f) =>
        $"def {f.Name}({PythonParams(f.PassedParams, selfFirst: false)}) -> {PythonTypes.Annotation(f.Returns)}:\n    pass\n";

    private static string Python(DesignSignature d)
    {
        var @out = $"class {d.ClassName}:\n\n";
        @out += $"    def __init__({PythonParams(d.Constructor.Where(p => p.IsPassed).ToList(), selfFirst: true)}):\n        pass\n";
        foreach (var m in d.Methods)
            @out += $"\n    def {m.Name}({PythonParams(m.Params, selfFirst: true)}) -> {PythonTypes.Annotation(m.Returns)}:\n        pass\n";
        return @out;
    }

    // MARK: C++

    private static string CppParams(List<Param> parameters) =>
        string.Join(", ", parameters.Select(p => $"{CppTypes.Parameter(p.Type)} {Naming.CamelCase(p.Name)}"));

    private static string Cpp(FunctionSignature f) =>
        $"class Solution {{\npublic:\n    {CppTypes.Value(f.Returns)} {Naming.CamelCase(f.Name)}({CppParams(f.PassedParams)}) {{\n        \n    }}\n}};\n";

    private static string Cpp(DesignSignature d)
    {
        var @out = $"class {d.ClassName} {{\npublic:\n";
        @out += $"    {d.ClassName}({CppParams(d.Constructor.Where(p => p.IsPassed).ToList())}) {{\n        \n    }}\n";
        foreach (var m in d.Methods)
            @out += $"\n    {CppTypes.Value(m.Returns)} {Naming.CamelCase(m.Name)}({CppParams(m.Params)}) {{\n        \n    }}\n";
        return @out + "};\n";
    }

    // MARK: Java

    private static string JavaParams(List<Param> parameters) =>
        string.Join(", ", parameters.Select(p => $"{JavaTypes.Parameter(p.Type)} {Naming.CamelCase(p.Name)}"));

    /// Java has no globals: a provided `isBadVersion` is a method of the class the solution extends.
    private static string JavaExtends(List<Param> parameters)
    {
        foreach (var kind in parameters.Select(p => p.Type.HeldKind).OfType<ValueType.KindType>())
        {
            if (kind.IsGlobal) return $" extends {kind.ClassName}";
        }
        return "";
    }

    private static string Java(FunctionSignature f) =>
        $"class Solution{JavaExtends(f.Params)} {{\n    public {JavaTypes.ReturnType(f.Returns)} {Naming.CamelCase(f.Name)}({JavaParams(f.PassedParams)}) {{\n        \n    }}\n}}\n";

    private static string Java(DesignSignature d)
    {
        var @out = $"class {d.ClassName}{JavaExtends(d.Constructor)} {{\n\n";
        @out += $"    public {d.ClassName}({JavaParams(d.Constructor.Where(p => p.IsPassed).ToList())}) {{\n        \n    }}\n";
        foreach (var m in d.Methods)
            @out += $"\n    public {JavaTypes.ReturnType(m.Returns)} {Naming.CamelCase(m.Name)}({JavaParams(m.Params)}) {{\n        \n    }}\n";
        return @out + "}\n";
    }

    // MARK: JavaScript

    private static string JsDoc(List<Param> parameters, ValueType? returns, string indent)
    {
        var lines = parameters.Select(p => $"{indent} * @param {{{JavaScriptTypes.JsDoc(p.Type)}}} {Naming.CamelCase(p.Name)}").ToList();
        if (returns is not null) lines.Add($"{indent} * @return {{{JavaScriptTypes.JsDoc(returns)}}}");
        if (lines.Count == 0) return "";
        return $"{indent}/**\n" + string.Join("\n", lines) + $"\n{indent} */\n";
    }

    private static string JavaScript(FunctionSignature f)
    {
        var parameters = string.Join(", ", f.PassedParams.Select(p => Naming.CamelCase(p.Name)));
        return JsDoc(f.PassedParams, returns: f.Returns, indent: "")
            + $"function {Naming.CamelCase(f.Name)}({parameters}) {{\n    \n}}\n";
    }

    private static string JavaScript(DesignSignature d)
    {
        var @out = $"class {d.ClassName} {{\n";
        var constructor = d.Constructor.Where(p => p.IsPassed).ToList();
        @out += JsDoc(constructor, returns: null, indent: "    ");
        @out += $"    constructor({string.Join(", ", constructor.Select(p => Naming.CamelCase(p.Name)))}) {{\n        \n    }}\n";
        foreach (var m in d.Methods)
        {
            @out += "\n" + JsDoc(m.Params, returns: m.Returns, indent: "    ");
            @out += $"    {Naming.CamelCase(m.Name)}({string.Join(", ", m.Params.Select(p => Naming.CamelCase(p.Name)))}) {{\n        \n    }}\n";
        }
        return @out + "}\n";
    }

    // MARK: ListNode / TreeNode comments

    private static string NodeDefinitions(Signature signature, CodeLanguage language)
    {
        var blocks = new List<string>();
        if (signature.Mentions(new ValueType.ListNode())) blocks.Add(ListNodeComment(language));
        if (signature.Mentions(new ValueType.TreeNode())) blocks.Add(TreeNodeComment(language));
        blocks.AddRange(signature.Kinds.Select(k => new KindDefinition(k).Comment(language)));
        return string.Concat(blocks.Select(b => b + "\n"));
    }

    /// Lines, each followed by a newline.
    private static string Lines(params string[] lines) => string.Join("\n", lines) + "\n";

    private static string ListNodeComment(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => Lines(
            "# Definition for singly-linked list.",
            "# class ListNode:",
            "#     def __init__(self, val=0, next=None):",
            "#         self.val = val",
            "#         self.next = next"),
        CodeLanguage.Cpp => Lines(
            "/**",
            " * Definition for singly-linked list.",
            " * struct ListNode {",
            " *     int val;",
            " *     ListNode *next;",
            " *     ListNode() : val(0), next(nullptr) {}",
            " *     ListNode(int x) : val(x), next(nullptr) {}",
            " *     ListNode(int x, ListNode *next) : val(x), next(next) {}",
            " * };",
            " */"),
        CodeLanguage.Java => Lines(
            "/**",
            " * Definition for singly-linked list.",
            " * class ListNode {",
            " *     int val;",
            " *     ListNode next;",
            " *     ListNode() {}",
            " *     ListNode(int val) { this.val = val; }",
            " *     ListNode(int val, ListNode next) { this.val = val; this.next = next; }",
            " * }",
            " */"),
        CodeLanguage.Sql => "",
        CodeLanguage.JavaScript => Lines(
            "/**",
            " * Definition for singly-linked list.",
            " * function ListNode(val, next) {",
            " *     this.val = (val === undefined ? 0 : val);",
            " *     this.next = (next === undefined ? null : next);",
            " * }",
            " */"),
        _ => throw new InvalidOperationException(),
    };

    private static string TreeNodeComment(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => Lines(
            "# Definition for a binary tree node.",
            "# class TreeNode:",
            "#     def __init__(self, val=0, left=None, right=None):",
            "#         self.val = val",
            "#         self.left = left",
            "#         self.right = right"),
        CodeLanguage.Cpp => Lines(
            "/**",
            " * Definition for a binary tree node.",
            " * struct TreeNode {",
            " *     int val;",
            " *     TreeNode *left;",
            " *     TreeNode *right;",
            " *     TreeNode() : val(0), left(nullptr), right(nullptr) {}",
            " *     TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}",
            " *     TreeNode(int x, TreeNode *left, TreeNode *right) : val(x), left(left), right(right) {}",
            " * };",
            " */"),
        CodeLanguage.Java => Lines(
            "/**",
            " * Definition for a binary tree node.",
            " * class TreeNode {",
            " *     int val;",
            " *     TreeNode left;",
            " *     TreeNode right;",
            " *     TreeNode() {}",
            " *     TreeNode(int val) { this.val = val; }",
            " *     TreeNode(int val, TreeNode left, TreeNode right) {",
            " *         this.val = val;",
            " *         this.left = left;",
            " *         this.right = right;",
            " *     }",
            " * }",
            " */"),
        CodeLanguage.Sql => "",
        CodeLanguage.JavaScript => Lines(
            "/**",
            " * Definition for a binary tree node.",
            " * function TreeNode(val, left, right) {",
            " *     this.val = (val === undefined ? 0 : val);",
            " *     this.left = (left === undefined ? null : left);",
            " *     this.right = (right === undefined ? null : right);",
            " * }",
            " */"),
        _ => throw new InvalidOperationException(),
    };
}

/// What the starter shows for a kind: a structure's fields, an API's methods, or the
/// provided global, in each language's spelling. Python uses snake_case members, as it does everywhere.
file sealed class KindDefinition
{
    internal enum Field { Int, Bool, Node, Nodes, Ints }

    internal string Title = "";
    internal string ClassName;
    internal List<(string Name, Field Field)> Fields = [];
    /// Name, parameters (name and type as written for C++/Java), return type; `Global` when provided free-standing.
    internal List<(string Name, (string Name, string Type)[] Params, string Returns)> Methods = [];
    /// Constructors an API class offers the candidate (only NestedInteger has any).
    internal List<(string Name, string Type)[]> Constructors = [];
    internal string? Note;
    internal bool Global;
    /// A kind with no class (the buffer a method fills): the same lines in every language.
    internal List<string>? Plain;

    internal KindDefinition(ValueType.KindType kind)
    {
        ClassName = kind.ClassName;
        switch (kind)
        {
            case ValueType.KindType.Graph: Title = "a node in a graph"; Fields = [("val", Field.Int), ("neighbors", Field.Nodes)]; break;
            case ValueType.KindType.Narytree: Title = "an N-ary tree node"; Fields = [("val", Field.Int), ("children", Field.Nodes)]; break;
            case ValueType.KindType.Randomlist: Title = "a list node with a random pointer"; Fields = [("val", Field.Int), ("next", Field.Node), ("random", Field.Node)]; break;
            case ValueType.KindType.Nexttree: Title = "a binary tree node with a next pointer"; Fields = [("val", Field.Int), ("left", Field.Node), ("right", Field.Node), ("next", Field.Node)]; break;
            case ValueType.KindType.Multilevel: Title = "a node of a multilevel doubly linked list"; Fields = [("val", Field.Int), ("prev", Field.Node), ("next", Field.Node), ("child", Field.Node)]; break;
            case ValueType.KindType.Dlist: Title = "a node of a doubly linked list"; Fields = [("val", Field.Int), ("prev", Field.Node), ("next", Field.Node)]; break;
            case ValueType.KindType.Treelist: Title = "a binary tree node"; Fields = [("val", Field.Int), ("left", Field.Node), ("right", Field.Node)]; break;
            case ValueType.KindType.Quadtree:
                Title = "a quad tree node";
                Fields = [("val", Field.Bool), ("isLeaf", Field.Bool), ("topLeft", Field.Node), ("topRight", Field.Node), ("bottomLeft", Field.Node), ("bottomRight", Field.Node)];
                break;
            case ValueType.KindType.Employee: Title = "an employee"; Fields = [("id", Field.Int), ("importance", Field.Int), ("subordinates", Field.Ints)]; break;
            case ValueType.KindType.Nested:
                Title = "a nested integer";
                Note = "An integer, or a list of nested integers. NestedInteger() starts as an empty list; NestedInteger(value) is an integer.";
                Constructors = [[], [("value", "int")]];
                Methods = [("isInteger", [], "bool"), ("getInteger", [], "int"), ("setInteger", [("value", "int")], "void"),
                           ("add", [("ni", "NestedInteger")], "void"), ("getList", [], "list<NestedInteger>")];
                break;
            case ValueType.KindType.Mountain: Title = "the mountain array you are given"; Methods = [("get", [("index", "int")], "int"), ("length", [], "int")]; break;
            case ValueType.KindType.Master: Title = "the guessing game you are given"; Methods = [("guess", [("word", "string")], "int")]; break;
            case ValueType.KindType.Formula: Title = "the hidden function you are given"; Methods = [("f", [("x", "int"), ("y", "int")], "int")]; break;
            case ValueType.KindType.Iterator: Title = "the iterator you are given"; Methods = [("hasNext", [], "bool"), ("next", [], "int")]; break;
            case ValueType.KindType.Badversion: Title = "provided"; Methods = [("isBadVersion", [("version", "int")], "bool")]; Global = true; break;
            case ValueType.KindType.Guessgame: Title = "provided"; Methods = [("guess", [("num", "int")], "int")]; Global = true; break;
            case ValueType.KindType.Rand7: Title = "provided: a random whole number from 1 to 7"; Methods = [("rand7", [], "int")]; Global = true; break;
            case ValueType.KindType.Read4:
                Title = "provided: reads the next four characters of a file";
                Note = "read4 copies up to four characters into buf4 and returns how many it copied (0 at the end of the file).";
                Methods = [("read4", [("buf4", "readbuf")], "int")];
                Global = true;
                break;
            case ValueType.KindType.Readbuf:
                Title = "the buffer you fill";
                Plain = [$"Provided ({Title}): write the characters you read into buf from index 0 and return how many you wrote."];
                break;
            case ValueType.KindType.Matrix:
                Title = "the matrix you are given";
                Note = "get(row, col) is 0 or 1; each row is sorted. dimensions() is [rows, columns].";
                Methods = [("get", [("row", "int"), ("col", "int")], "int"), ("dimensions", [], "list<int>")];
                break;
            case ValueType.KindType.Pages:
                Title = "the web pages you are given";
                Note = "getUrls(url) is the list of links on that page.";
                Methods = [("getUrls", [("url", "string")], "list<string>")];
                break;
            case ValueType.KindType.Reader:
                Title = "the array reader you are given";
                Note = "length() is the size. query(a, b, c, d) takes four different indices: 4 if the four values are equal, 2 if three are, 0 if two and two. compareSub(l, r, x, y) compares the sums of l..r and x..y: 1, 0 or -1.";
                Methods = [("length", [], "int"), ("query", [("a", "int"), ("b", "int"), ("c", "int"), ("d", "int")], "int"),
                           ("compareSub", [("l", "int"), ("r", "int"), ("x", "int"), ("y", "int")], "int")];
                break;
            case ValueType.KindType.Sea:
                Title = "the sea you are given";
                Note = "hasShips(topRight, bottomLeft) says whether any ship is inside that rectangle, edges included.";
                Methods = [("hasShips", [("topRight", "ints"), ("bottomLeft", "ints")], "bool")];
                break;
            case ValueType.KindType.Gridmaster:
                Title = "the grid master you are given";
                Note = "Directions are 'U', 'D', 'L', 'R'. move returns the cost of the cell it moved to, or -1 and stays if it is blocked.";
                Methods = [("canMove", [("direction", "char")], "bool"), ("move", [("direction", "char")], "int"), ("isTarget", [], "bool")];
                break;
            case ValueType.KindType.Robot:
                Title = "the robot you are given";
                Note = "It faces up at the start. move() is false when the cell ahead is blocked.";
                Methods = [("move", [], "bool"), ("turnLeft", [], "void"), ("turnRight", [], "void"), ("clean", [], "void")];
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    internal static string Snake(string name) =>
        Regex.Replace(name, "[A-Z]", m => "_" + m.Value.ToLowerInvariant(), RegexOptions.CultureInvariant);

    internal string Comment(CodeLanguage language)
    {
        if (Plain is { } plain)
            return language == CodeLanguage.Python ? string.Join("\n", plain.Select(line => "# " + line)) + "\n" : Block(plain);
        return language switch
        {
            CodeLanguage.Python => PythonLines(),
            CodeLanguage.Cpp => Block(CppLines()),
            CodeLanguage.Java => Block(JavaLines()),
            CodeLanguage.Sql => "",
            CodeLanguage.JavaScript => Block(JavaScriptLines()),
            _ => throw new InvalidOperationException(),
        };
    }

    private static string Block(List<string> lines) =>
        "/**\n" + string.Join("\n", lines.Select(line => " * " + line)) + "\n */\n";

    private string PythonLines()
    {
        List<string> lines;
        if (Fields.Count > 0)
        {
            var args = Fields.Select(f => Snake(f.Name) + (f.Field == Field.Int ? "=0" : f.Field == Field.Bool ? "=False" : "=None"));
            lines = [$"Definition for {Title}.", $"class {ClassName}:", $"    def __init__(self, {string.Join(", ", args)}):"];
            lines.AddRange(Fields.Select(f =>
            {
                var n = Snake(f.Name);
                return f.Field == Field.Nodes || f.Field == Field.Ints ? $"        self.{n} = {n} if {n} is not None else []" : $"        self.{n} = {n}";
            }));
        }
        else if (Global)
        {
            lines = Methods.Select(m =>
                $"Provided: {Snake(m.Name)}({string.Join(", ", m.Params.Select(p => $"{Snake(p.Name)}: {PyType(p.Type)}"))}) -> {PyType(m.Returns)}").ToList();
        }
        else
        {
            lines = [$"Provided ({Title}):"];
            if (Note is { } note) lines.Add(note);
            lines.Add($"class {ClassName}:");
            if (Constructors.Count > 0)
                lines.Add($"    def __init__(self{string.Concat(Constructors[^1].Select(p => $", {Snake(p.Name)}: {PyType(p.Type)} = None"))}): ...");
            lines.AddRange(Methods.Select(m =>
                $"    def {Snake(m.Name)}(self{string.Concat(m.Params.Select(p => $", {Snake(p.Name)}: {PyType(p.Type)}"))}) -> {PyType(m.Returns)}: ..."));
        }
        return string.Join("\n", lines.Select(line => "# " + line)) + "\n";
    }

    private static string PyType(string t) => t switch
    {
        "int" => "int",
        "bool" => "bool",
        "string" => "str",
        "char" => "str",
        "void" => "None",
        "list<NestedInteger>" => "List['NestedInteger']",
        "list<int>" => "List[int]",
        "list<string>" => "List[str]",
        "ints" => "List[int]",
        "readbuf" => "List[str]",
        _ => $"'{t}'",
    };

    private List<string> CppLines()
    {
        string TypeOf(Field f) => f switch
        {
            Field.Int => "int",
            Field.Bool => "bool",
            Field.Node => $"{ClassName}*",
            Field.Nodes => $"vector<{ClassName}*>",
            Field.Ints => "vector<int>",
            _ => throw new InvalidOperationException(),
        };
        static string CppType(string t) => t switch
        {
            "string" => "string",
            "list<NestedInteger>" => "const vector<NestedInteger>&",
            "NestedInteger" => "const NestedInteger&",
            "list<int>" => "vector<int>",
            "list<string>" => "vector<string>",
            "ints" => "const vector<int>&",
            "readbuf" => "char*",
            _ => t,
        };
        if (Fields.Count > 0)
        {
            var lines = new List<string> { $"Definition for {Title}.", (ClassName == "Node" ? "struct" : "class") + $" {ClassName} {{" };
            if (ClassName != "Node") lines.Add("public:");
            lines.AddRange(Fields.Select(f =>
                $"    {TypeOf(f.Field)} {f.Name}" + (f.Field == Field.Node ? " = nullptr;" : f.Field == Field.Int ? " = 0;" : f.Field == Field.Bool ? " = false;" : ";")));
            if (ClassName == "Node")
            {
                var first = Fields[0];
                lines.Add("    Node() {}");
                lines.Add($"    Node({TypeOf(first.Field)} _{first.Name}) : {first.Name}(_{first.Name}) {{}}");
                lines.Add($"    Node({string.Join(", ", Fields.Select(f => $"{TypeOf(f.Field)} _{f.Name}"))})");
                lines.Add($"        : {string.Join(", ", Fields.Select(f => $"{f.Name}(_{f.Name})"))} {{}}");
            }
            lines.Add("};");
            return lines;
        }
        var declarations = Methods.Select(m =>
            $"{CppType(m.Returns)} {m.Name}({string.Join(", ", m.Params.Select(p => $"{CppType(p.Type)} {p.Name}"))})"
            + (new[] { "isInteger", "getInteger", "getList", "hasNext" }.Contains(m.Name) ? " const;" : ";")).ToList();
        if (Global) return declarations.Select(d => "Provided: " + d).ToList();
        var made = Constructors.Select(c => $"{ClassName}({string.Join(", ", c.Select(p => $"{p.Type} {p.Name}"))});").ToList();
        var result = new List<string> { $"Provided ({Title}):" };
        if (Note is { } note) result.Add(note);
        result.Add($"class {ClassName} {{");
        result.Add("public:");
        result.AddRange(made.Concat(declarations).Select(line => "    " + line));
        result.Add("};");
        return result;
    }

    private List<string> JavaLines()
    {
        string TypeOf(Field f) => f switch
        {
            Field.Int => "int",
            Field.Bool => "boolean",
            Field.Node => ClassName,
            Field.Nodes => $"List<{ClassName}>",
            Field.Ints => "List<Integer>",
            _ => throw new InvalidOperationException(),
        };
        static string JavaType(string t) => t switch
        {
            "bool" => "boolean",
            "string" => "String",
            "list<NestedInteger>" => "List<NestedInteger>",
            "list<int>" => "List<Integer>",
            "list<string>" => "List<String>",
            "ints" => "int[]",
            "readbuf" => "char[]",
            _ => t,
        };
        if (Fields.Count > 0)
        {
            var lines = new List<string> { $"Definition for {Title}.", $"class {ClassName} {{" };
            lines.AddRange(Fields.Select(f => $"    public {TypeOf(f.Field)} {f.Name};"));
            if (ClassName == "Node")
            {
                var first = Fields[0];
                lines.Add("    public Node() {}");
                lines.Add($"    public Node({TypeOf(first.Field)} {first.Name}) {{ this.{first.Name} = {first.Name}; }}");
                lines.Add($"    public Node({string.Join(", ", Fields.Select(f => $"{TypeOf(f.Field)} {f.Name}"))}) {{ ... }}");
            }
            lines.Add("}");
            return lines;
        }
        var declarations = Methods.Select(m =>
            $"{JavaType(m.Returns)} {m.Name}({string.Join(", ", m.Params.Select(p => $"{JavaType(p.Type)} {p.Name}"))})").ToList();
        if (Global)
        {
            var provided = new List<string> { $"Provided by {ClassName}, which your class extends:" };
            provided.AddRange(declarations.Select(d => "    " + d));
            return provided;
        }
        if (ClassName == "Iterator") return [$"Provided ({Title}): java.util.Iterator<Integer>, with hasNext() and next()."];
        var made = Constructors.Select(c => $"public {ClassName}({string.Join(", ", c.Select(p => $"{p.Type} {p.Name}"))});").ToList();
        var result = new List<string> { $"Provided ({Title}):" };
        if (Note is { } note) result.Add(note);
        result.Add($"class {ClassName} {{");
        result.AddRange(made.Select(line => "    " + line));
        result.AddRange(declarations.Select(d => $"    public {d};"));
        result.Add("}");
        return result;
    }

    private List<string> JavaScriptLines()
    {
        if (Fields.Count > 0)
        {
            var lines = new List<string> { $"Definition for {Title}.", $"function {ClassName}({string.Join(", ", Fields.Select(f => f.Name))}) {{" };
            lines.AddRange(Fields.Select(f =>
            {
                var empty = f.Field == Field.Nodes || f.Field == Field.Ints ? "[]" : f.Field == Field.Int ? "0" : f.Field == Field.Bool ? "false" : "null";
                return $"    this.{f.Name} = ({f.Name} === undefined ? {empty} : {f.Name});";
            }));
            lines.Add("}");
            return lines;
        }
        var declarations = Methods.Select(m => $"{m.Name}({string.Join(", ", m.Params.Select(p => p.Name))})").ToList();
        if (Global) return declarations.Select(d => "Provided: " + d).ToList();
        var result = new List<string> { $"Provided ({Title}):" };
        if (Note is { } note) result.Add(note);
        result.Add($"class {ClassName} {{");
        if (Constructors.Count > 0) result.Add($"    constructor({string.Join(", ", Constructors[^1].Select(p => p.Name))})");
        result.AddRange(declarations.Select(d => $"    {d}"));
        result.Add("}");
        return result;
    }
}
