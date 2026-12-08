import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// Every `ValueType`, as a parameter and as a return value, through a design problem
/// (constructor, state, a void method) in every language. Each method computes
/// something, so a value that arrived as the wrong native type would show.
@Suite("Every value type, every language")
struct TypeCoverageTests {
    static let signature: Signature = {
        func method(_ name: String, _ params: [(String, String)], _ returns: String) -> DesignSignature.Method {
            .init(name: name, params: params.map { Param(name: $0.0, type: try! ValueType.parse($0.1)) },
                  returns: try! ValueType.parse(returns))
        }
        return .design(DesignSignature(
            className: "TypeEcho",
            constructor: [Param(name: "seed", type: .int)],
            methods: [
                method("echo_int", [("x", "int")], "int"),
                method("echo_long", [("x", "long")], "long"),
                method("echo_double", [("x", "double")], "double"),
                method("echo_bool", [("x", "bool")], "bool"),
                method("echo_string", [("s", "string")], "string"),
                method("echo_char", [("c", "char")], "char"),
                method("echo_ints", [("xs", "list<int>")], "list<int>"),
                method("echo_grid", [("grid", "list<list<int>>")], "list<list<int>>"),
                method("echo_words", [("words", "list<string>")], "list<string>"),
                method("echo_board", [("board", "list<list<char>>")], "list<list<char>>"),
                method("list_values", [("head", "ListNode")], "list<int>"),
                method("make_list", [("values", "list<int>")], "ListNode"),
                method("tree_preorder", [("root", "TreeNode")], "list<int>"),
                method("mirror_tree", [("root", "TreeNode")], "TreeNode"),
                method("count_nodes", [("lists", "list<ListNode>")], "int"),
                method("halve_all", [("xs", "list<double>")], "list<double>"),
                method("negate_all", [("flags", "list<bool>")], "list<bool>"),
                method("sum_longs", [("xs", "list<long>")], "long"),
                method("reset", [], "void"),
            ]))
    }()

    /// (operation, arguments, expected). The last operation is spelled in camelCase, as
    /// judge-style tests do; the runner maps it to the signature's name.
    static let steps: [(String, JSONValue, JSONValue)] = [
        ("TypeEcho", [1], nil),
        ("echo_int", [41], 42),
        ("echo_long", [5_000_000_000], 10_000_000_000),
        ("echo_double", [2.5], 1.25),
        ("echo_bool", [true], false),
        ("echo_string", ["héllo \"q\"\n\t✓"], "héllo \"q\"\n\t✓!"),
        ("echo_char", ["a"], "b"),
        ("echo_ints", [[3, -1, 2]], [2, -1, 3]),
        ("echo_grid", [[[1, 2], [3]]], [[3], [1, 2]]),
        ("echo_words", [["a", "bc"]], ["bc", "a"]),
        ("echo_board", [[["a", "b"], ["c", "d"]]], [["a", "b"], ["c", "d"]]),
        ("list_values", [[1, 2, 3]], [1, 2, 3]),
        ("make_list", [[4, 5]], [4, 5]),
        ("make_list", [[]], []),
        ("tree_preorder", [[1, nil, 2, 3]], [1, 2, 3]),
        ("mirror_tree", [[1, 2, 3, 4, 5, nil, 7]], [1, 3, 2, 7, nil, 5, 4]),
        ("mirror_tree", [[]], []),
        ("count_nodes", [[[1, 2], [], [3]]], 3),
        ("halve_all", [[1.0, 3.0]], [0.5, 1.5]),
        ("negate_all", [[true, false]], [false, true]),
        ("sum_longs", [[5_000_000_000, 5_000_000_000]], 10_000_000_000),
        ("reset", [], nil),
        ("echoInt", [1], 1),
    ]

    static let allTypesCase = TestCase(
        id: "all-types",
        args: [.array(steps.map { .string($0.0) }), .array(steps.map(\.1))],
        expected: .array(steps.map(\.2)))

    @Test(arguments: CodeLanguage.programming)
    func everyTypeRoundTrips(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = makeDossier("type-echo", Self.signature)
        let result = await sharedRunner.run(code: Self.code(language), language: language, dossier: dossier, tests: [Self.allTypesCase])
        #expect(result.status == .passed, "\(result.debugText)")
        if case .array(let actual)? = result.cases.first?.actual, case .array(let expected) = Self.allTypesCase.expected {
            for (i, (a, e)) in zip(actual, expected).enumerated() where !Comparator.equal(e, a, absoluteTolerance: nil) {
                Issue.record("\(language) step \(i) \(Self.steps[i].0): expected \(e.compactText) got \(a.compactText)")
            }
        }
    }

    @Test(arguments: CodeLanguage.programming)
    func inPlaceArgumentIsTheAnswer(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = makeDossier("reverse-string", function("reverse_string", [("s", "list<char>")], returns: "void", inPlace: 0))
        let code = switch language {
        case .sql: ""
        case .python: "def reverse_string(s):\n    s.reverse()\n"
        case .cpp: "class Solution {\npublic:\n    void reverseString(vector<char>& s) { reverse(s.begin(), s.end()); }\n};\n"
        case .java: "class Solution {\n    public void reverseString(char[] s) {\n        for (int i = 0, j = s.length - 1; i < j; i++, j--) { char t = s[i]; s[i] = s[j]; s[j] = t; }\n    }\n}\n"
        case .javascript: "function reverseString(s) {\n    s.reverse();\n}\n"
        }
        let tests = [test("hello", [["h", "e", "l", "l", "o"]], ["o", "l", "l", "e", "h"]), test("empty", [[]], [])]
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test(arguments: CodeLanguage.programming)
    func designExceptionReportsTheOperationAndPartialOutput(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let signature = Signature.design(DesignSignature(
            className: "Stack", constructor: [],
            methods: [.init(name: "push", params: [Param(name: "x", type: .int)], returns: .void),
                      .init(name: "pop", params: [], returns: .int)]))
        let code = switch language {
        case .sql: ""
        case .python: "class Stack:\n    def __init__(self):\n        self.items = []\n    def push(self, x):\n        self.items.append(x)\n    def pop(self):\n        return self.items.pop()\n"
        case .cpp: "class Stack {\n    vector<int> items;\npublic:\n    void push(int x) { items.push_back(x); }\n    int pop() { if (items.empty()) throw out_of_range(\"empty\"); int x = items.back(); items.pop_back(); return x; }\n};\n"
        case .java: "class Stack {\n    private final Deque<Integer> items = new ArrayDeque<>();\n    public void push(int x) { items.push(x); }\n    public int pop() { return items.pop(); }\n}\n"
        case .javascript: "class Stack {\n    constructor() { this.items = []; }\n    push(x) { this.items.push(x); }\n    pop() { if (this.items.length === 0) throw new Error('empty'); return this.items.pop(); }\n}\n"
        }
        let ops: JSONValue = ["Stack", "push", "pop", "pop"]
        let tests = [TestCase(id: "underflow", args: [ops, [[], [7], [], []]], expected: [nil, nil, 7, -1])]
        let result = await sharedRunner.run(code: code, language: language, dossier: makeDossier("stack", signature), tests: tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        let failure = try #require(result.cases.first)
        #expect(failure.actual == [nil, nil, 7])
        #expect(failure.error?.hasSuffix("[operation 3: pop]") == true, "\(failure.error ?? "")")
    }

    static func code(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python:
            """
            class TypeEcho:
                def __init__(self, seed):
                    self.seed = seed

                def echo_int(self, x):
                    return x + self.seed

                def echo_long(self, x):
                    return x * 2

                def echo_double(self, x):
                    return x / 2

                def echo_bool(self, x):
                    return not x

                def echo_string(self, s):
                    return s + "!"

                def echo_char(self, c):
                    return chr(ord(c) + 1)

                def echo_ints(self, xs):
                    return xs[::-1]

                def echo_grid(self, grid):
                    return grid[::-1]

                def echo_words(self, words):
                    return list(reversed(words))

                def echo_board(self, board):
                    return board

                def list_values(self, head):
                    out = []
                    while head:
                        out.append(head.val)
                        head = head.next
                    return out

                def make_list(self, values):
                    head = None
                    for v in reversed(values):
                        head = ListNode(v, head)
                    return head

                def tree_preorder(self, root):
                    if not root:
                        return []
                    return [root.val] + self.tree_preorder(root.left) + self.tree_preorder(root.right)

                def mirror_tree(self, root):
                    if root:
                        root.left, root.right = self.mirror_tree(root.right), self.mirror_tree(root.left)
                    return root

                def count_nodes(self, lists):
                    total = 0
                    for head in lists:
                        while head:
                            total += 1
                            head = head.next
                    return total

                def halve_all(self, xs):
                    return [x / 2 for x in xs]

                def negate_all(self, flags):
                    return [not f for f in flags]

                def sum_longs(self, xs):
                    return sum(xs)

                def reset(self):
                    self.seed = 0
            """
        case .cpp:
            // A mix of by-value, reference, const-reference and const-method declarations:
            // the harness deduces each from the candidate's own signature.
            """
            class TypeEcho {
                int seed;
            public:
                TypeEcho(int seed) : seed(seed) {}
                int echoInt(int x) { return x + seed; }
                long long echoLong(long long x) { return x * 2; }
                double echoDouble(double x) const { return x / 2; }
                bool echoBool(bool x) { return !x; }
                string echoString(const string& s) { return s + "!"; }
                char echoChar(char c) { return c + 1; }
                vector<int> echoInts(vector<int> xs) { reverse(xs.begin(), xs.end()); return xs; }
                vector<vector<int>> echoGrid(const vector<vector<int>>& grid) { return vector<vector<int>>(grid.rbegin(), grid.rend()); }
                vector<string> echoWords(vector<string>& words) { return {words.rbegin(), words.rend()}; }
                vector<vector<char>> echoBoard(vector<vector<char>>& board) { return board; }
                vector<int> listValues(ListNode* head) {
                    vector<int> out;
                    for (; head; head = head->next) out.push_back(head->val);
                    return out;
                }
                ListNode* makeList(vector<int>& values) {
                    ListNode* head = nullptr;
                    for (int i = (int)values.size() - 1; i >= 0; i--) head = new ListNode(values[i], head);
                    return head;
                }
                vector<int> treePreorder(TreeNode* root) {
                    if (!root) return {};
                    vector<int> out{root->val};
                    for (auto* child : {root->left, root->right}) {
                        auto sub = treePreorder(child);
                        out.insert(out.end(), sub.begin(), sub.end());
                    }
                    return out;
                }
                TreeNode* mirrorTree(TreeNode* root) {
                    if (root) {
                        TreeNode* left = mirrorTree(root->left);
                        root->left = mirrorTree(root->right);
                        root->right = left;
                    }
                    return root;
                }
                int countNodes(vector<ListNode*>& lists) {
                    int n = 0;
                    for (auto* h : lists) for (; h; h = h->next) n++;
                    return n;
                }
                vector<double> halveAll(const vector<double>& xs) {
                    vector<double> out;
                    for (double x : xs) out.push_back(x / 2);
                    return out;
                }
                vector<bool> negateAll(vector<bool> flags) {
                    for (size_t i = 0; i < flags.size(); i++) flags[i] = !flags[i];
                    return flags;
                }
                long long sumLongs(vector<long long>& xs) { return accumulate(xs.begin(), xs.end(), 0LL); }
                void reset() { seed = 0; }
            };
            """
        case .java:
            // Arrays and Lists mixed on purpose: the harness converts to whatever is declared.
            """
            class TypeEcho {
                private int seed;
                public TypeEcho(int seed) { this.seed = seed; }
                public int echoInt(int x) { return x + seed; }
                public long echoLong(long x) { return x * 2; }
                public double echoDouble(double x) { return x / 2; }
                public boolean echoBool(boolean x) { return !x; }
                public String echoString(String s) { return s + "!"; }
                public char echoChar(char c) { return (char) (c + 1); }
                public int[] echoInts(int[] xs) {
                    int[] out = new int[xs.length];
                    for (int i = 0; i < xs.length; i++) out[i] = xs[xs.length - 1 - i];
                    return out;
                }
                public int[][] echoGrid(List<List<Integer>> grid) {
                    int[][] out = new int[grid.size()][];
                    for (int i = 0; i < grid.size(); i++) out[i] = grid.get(grid.size() - 1 - i).stream().mapToInt(Integer::intValue).toArray();
                    return out;
                }
                public List<String> echoWords(String[] words) {
                    List<String> out = new ArrayList<>(Arrays.asList(words));
                    Collections.reverse(out);
                    return out;
                }
                public char[][] echoBoard(char[][] board) { return board; }
                public List<Integer> listValues(ListNode head) {
                    List<Integer> out = new ArrayList<>();
                    for (; head != null; head = head.next) out.add(head.val);
                    return out;
                }
                public ListNode makeList(int[] values) {
                    ListNode head = null;
                    for (int i = values.length - 1; i >= 0; i--) head = new ListNode(values[i], head);
                    return head;
                }
                public List<Integer> treePreorder(TreeNode root) {
                    List<Integer> out = new ArrayList<>();
                    walk(root, out);
                    return out;
                }
                private void walk(TreeNode node, List<Integer> out) {
                    if (node == null) return;
                    out.add(node.val);
                    walk(node.left, out);
                    walk(node.right, out);
                }
                public TreeNode mirrorTree(TreeNode root) {
                    if (root != null) {
                        TreeNode left = mirrorTree(root.left);
                        root.left = mirrorTree(root.right);
                        root.right = left;
                    }
                    return root;
                }
                public int countNodes(ListNode[] lists) {
                    int n = 0;
                    for (ListNode h : lists) for (; h != null; h = h.next) n++;
                    return n;
                }
                public double[] halveAll(double[] xs) { return Arrays.stream(xs).map(x -> x / 2).toArray(); }
                public List<Boolean> negateAll(List<Boolean> flags) {
                    List<Boolean> out = new ArrayList<>();
                    for (boolean f : flags) out.add(!f);
                    return out;
                }
                public long sumLongs(long[] xs) { return Arrays.stream(xs).sum(); }
                public void reset() { seed = 0; }
            }
            """
        case .javascript:
            """
            class TypeEcho {
                constructor(seed) { this.seed = seed; }
                echoInt(x) { return x + this.seed; }
                echoLong(x) { return x * 2; }
                echoDouble(x) { return x / 2; }
                echoBool(x) { return !x; }
                echoString(s) { return s + '!'; }
                echoChar(c) { return String.fromCharCode(c.charCodeAt(0) + 1); }
                echoInts(xs) { return [...xs].reverse(); }
                echoGrid(grid) { return [...grid].reverse(); }
                echoWords(words) { return [...words].reverse(); }
                echoBoard(board) { return board; }
                listValues(head) {
                    const out = [];
                    for (; head; head = head.next) out.push(head.val);
                    return out;
                }
                makeList(values) {
                    let head = null;
                    for (let i = values.length - 1; i >= 0; i--) head = new ListNode(values[i], head);
                    return head;
                }
                treePreorder(root) {
                    return root ? [root.val, ...this.treePreorder(root.left), ...this.treePreorder(root.right)] : [];
                }
                mirrorTree(root) {
                    if (root) {
                        const left = this.mirrorTree(root.left);
                        root.left = this.mirrorTree(root.right);
                        root.right = left;
                    }
                    return root;
                }
                countNodes(lists) {
                    let n = 0;
                    for (let h of lists) for (; h; h = h.next) n++;
                    return n;
                }
                halveAll(xs) { return xs.map((x) => x / 2); }
                negateAll(flags) { return flags.map((f) => !f); }
                sumLongs(xs) { return xs.reduce((a, b) => a + b, 0); }
                reset() { this.seed = 0; }
            }
            """
        }
    }
}
