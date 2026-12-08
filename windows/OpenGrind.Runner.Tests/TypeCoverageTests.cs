using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// Every `ValueType`, as a parameter and as a return value, through a design problem
/// (constructor, state, a void method) in every language. Each method computes
/// something, so a value that arrived as the wrong native type would show.
public class TypeCoverageTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    /// A JSON list, as Swift writes one as a literal.
    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    private static readonly JSONValue Nil = JSONValue.NullValue;

    private static DesignSignature.Method Method(string name, List<(string, string)> @params, string returns) =>
        new(name, @params.Select(p => new Param(p.Item1, ValueType.Parse(p.Item2))).ToList(), ValueType.Parse(returns));

    public static readonly Signature Signature = new Signature.Design(new DesignSignature(
        "TypeEcho",
        [new Param("seed", new ValueType.Int())],
        [
            Method("echo_int", [("x", "int")], "int"),
            Method("echo_long", [("x", "long")], "long"),
            Method("echo_double", [("x", "double")], "double"),
            Method("echo_bool", [("x", "bool")], "bool"),
            Method("echo_string", [("s", "string")], "string"),
            Method("echo_char", [("c", "char")], "char"),
            Method("echo_ints", [("xs", "list<int>")], "list<int>"),
            Method("echo_grid", [("grid", "list<list<int>>")], "list<list<int>>"),
            Method("echo_words", [("words", "list<string>")], "list<string>"),
            Method("echo_board", [("board", "list<list<char>>")], "list<list<char>>"),
            Method("list_values", [("head", "ListNode")], "list<int>"),
            Method("make_list", [("values", "list<int>")], "ListNode"),
            Method("tree_preorder", [("root", "TreeNode")], "list<int>"),
            Method("mirror_tree", [("root", "TreeNode")], "TreeNode"),
            Method("count_nodes", [("lists", "list<ListNode>")], "int"),
            Method("halve_all", [("xs", "list<double>")], "list<double>"),
            Method("negate_all", [("flags", "list<bool>")], "list<bool>"),
            Method("sum_longs", [("xs", "list<long>")], "long"),
            Method("reset", [], "void"),
        ]));

    /// (operation, arguments, expected). The last operation is spelled in camelCase, as
    /// judge-style tests do; the runner maps it to the signature's name.
    private static readonly (string Operation, JSONValue Arguments, JSONValue Expected)[] steps =
    [
        ("TypeEcho", L(1), Nil),
        ("echo_int", L(41), 42),
        ("echo_long", L(5_000_000_000), 10_000_000_000),
        ("echo_double", L(2.5), 1.25),
        ("echo_bool", L(true), false),
        ("echo_string", L("héllo \"q\"\n\t✓"), "héllo \"q\"\n\t✓!"),
        ("echo_char", L("a"), "b"),
        ("echo_ints", L(L(3, -1, 2)), L(2, -1, 3)),
        ("echo_grid", L(L(L(1, 2), L(3))), L(L(3), L(1, 2))),
        ("echo_words", L(L("a", "bc")), L("bc", "a")),
        ("echo_board", L(L(L("a", "b"), L("c", "d"))), L(L("a", "b"), L("c", "d"))),
        ("list_values", L(L(1, 2, 3)), L(1, 2, 3)),
        ("make_list", L(L(4, 5)), L(4, 5)),
        ("make_list", L(L()), L()),
        ("tree_preorder", L(L(1, Nil, 2, 3)), L(1, 2, 3)),
        ("mirror_tree", L(L(1, 2, 3, 4, 5, Nil, 7)), L(1, 3, 2, 7, Nil, 5, 4)),
        ("mirror_tree", L(L()), L()),
        ("count_nodes", L(L(L(1, 2), L(), L(3))), 3),
        ("halve_all", L(L(1.0, 3.0)), L(0.5, 1.5)),
        ("negate_all", L(L(true, false)), L(false, true)),
        ("sum_longs", L(L(5_000_000_000, 5_000_000_000)), 10_000_000_000),
        ("reset", L(), Nil),
        ("echoInt", L(1), 1),
    ];

    public static readonly TestCase AllTypesCase = new(
        "all-types",
        [new List<JSONValue>(steps.Select(s => (JSONValue)s.Operation)), new List<JSONValue>(steps.Select(s => s.Arguments))],
        new List<JSONValue>(steps.Select(s => s.Expected)));

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task EveryTypeRoundTrips(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Fixtures.MakeDossier("type-echo", Signature);
        var result = await Fixtures.SharedRunner.Run(Code(language), language, dossier, [AllTypesCase]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        var problems = new List<string>();
        if (result.Cases.FirstOrDefault()?.Actual is JSONValue.Array actual && AllTypesCase.Expected is JSONValue.Array expected)
        {
            foreach (var (i, (a, e)) in actual.Value.Zip(expected.Value).Index())
            {
                if (!Comparator.Equal(e, a, absoluteTolerance: null))
                    problems.Add($"{language} step {i} {steps[i].Operation}: expected {e.CompactText} got {a.CompactText}");
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task InPlaceArgumentIsTheAnswer(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Fixtures.MakeDossier("reverse-string", Fixtures.Function("reverse_string", [("s", "list<char>")], returns: "void", inPlace: 0));
        var code = language switch
        {
            CodeLanguage.Sql => "",
            CodeLanguage.Python => "def reverse_string(s):\n    s.reverse()\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    void reverseString(vector<char>& s) { reverse(s.begin(), s.end()); }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public void reverseString(char[] s) {\n        for (int i = 0, j = s.length - 1; i < j; i++, j--) { char t = s[i]; s[i] = s[j]; s[j] = t; }\n    }\n}\n",
            CodeLanguage.JavaScript => "function reverseString(s) {\n    s.reverse();\n}\n",
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
        List<TestCase> tests =
        [
            Fixtures.Test("hello", [L("h", "e", "l", "l", "o")], L("o", "l", "l", "e", "h")),
            Fixtures.Test("empty", [L()], L()),
        ];
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task DesignExceptionReportsTheOperationAndPartialOutput(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var signature = new Signature.Design(new DesignSignature(
            "Stack", [],
            [new("push", [new Param("x", new ValueType.Int())], new ValueType.Void()),
             new("pop", [], new ValueType.Int())]));
        var code = language switch
        {
            CodeLanguage.Sql => "",
            CodeLanguage.Python => "class Stack:\n    def __init__(self):\n        self.items = []\n    def push(self, x):\n        self.items.append(x)\n    def pop(self):\n        return self.items.pop()\n",
            CodeLanguage.Cpp => "class Stack {\n    vector<int> items;\npublic:\n    void push(int x) { items.push_back(x); }\n    int pop() { if (items.empty()) throw out_of_range(\"empty\"); int x = items.back(); items.pop_back(); return x; }\n};\n",
            CodeLanguage.Java => "class Stack {\n    private final Deque<Integer> items = new ArrayDeque<>();\n    public void push(int x) { items.push(x); }\n    public int pop() { return items.pop(); }\n}\n",
            CodeLanguage.JavaScript => "class Stack {\n    constructor() { this.items = []; }\n    push(x) { this.items.push(x); }\n    pop() { if (this.items.length === 0) throw new Error('empty'); return this.items.pop(); }\n}\n",
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
        var ops = L("Stack", "push", "pop", "pop");
        List<TestCase> tests = [new("underflow", [ops, L(L(), L(7), L(), L())], L(Nil, Nil, 7, -1))];
        var result = await Fixtures.SharedRunner.Run(code, language, Fixtures.MakeDossier("stack", signature), tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        var failure = Assert.Single(result.Cases);
        Assert.Equal(L(Nil, Nil, 7), failure.Actual);
        Assert.True(failure.Error?.EndsWith("[operation 3: pop]", StringComparison.Ordinal) == true, failure.Error ?? "");
    }

    public static string Code(CodeLanguage language) => language switch
    {
        CodeLanguage.Sql => "",
        CodeLanguage.Python => """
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
            """,
        // A mix of by-value, reference, const-reference and const-method declarations:
        // the harness deduces each from the candidate's own signature.
        CodeLanguage.Cpp => """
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
            """,
        // Arrays and Lists mixed on purpose: the harness converts to whatever is declared.
        CodeLanguage.Java => """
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
            """,
        CodeLanguage.JavaScript => """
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
            """,
        _ => throw new ArgumentOutOfRangeException(nameof(language)),
    };
}
