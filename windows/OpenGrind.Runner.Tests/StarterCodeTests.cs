using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// Starter code.
public class StarterCodeTests
{
    /// A raw string written in this file, with the line endings the Mac's tests have.
    private static string Text(string text) => text.ReplaceLineEndings("\n");

    [Fact]
    public void TwoSumInEveryLanguage()
    {
        Assert.Equal(Text("""
            from typing import List

            def two_sum(nums: List[int], target: int) -> List[int]:
                pass

            """), LocalCodeRunner.StarterCode(Fixtures.TwoSum, CodeLanguage.Python));
        // The empty body's line is indented, so the editor's caret starts where the code goes.
        Assert.Equal("class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        \n    }\n};\n",
            LocalCodeRunner.StarterCode(Fixtures.TwoSum, CodeLanguage.Cpp));
        Assert.Equal("class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        \n    }\n}\n",
            LocalCodeRunner.StarterCode(Fixtures.TwoSum, CodeLanguage.Java));
        Assert.Equal(Text($$"""
            // Preloaded: MinPriorityQueue, MaxPriorityQueue, PriorityQueue.

            /**
             * @param {number[]} nums
             * @param {number} target
             * @return {number[]}
             */
            function twoSum(nums, target) {
            {{"    "}}
            }

            """), LocalCodeRunner.StarterCode(Fixtures.TwoSum, CodeLanguage.JavaScript));
    }

    [Fact]
    public void DesignBodiesAreIndentedInsideTheClass()
    {
        var dossier = Fixtures.MakeDossier("type-echo", TypeCoverageTests.Signature);
        Assert.Contains("    void reset() {\n        \n    }\n", LocalCodeRunner.StarterCode(dossier, CodeLanguage.Cpp));
        Assert.Contains("    public void reset() {\n        \n    }\n", LocalCodeRunner.StarterCode(dossier, CodeLanguage.Java));
        Assert.Contains("    reset() {\n        \n    }\n", LocalCodeRunner.StarterCode(dossier, CodeLanguage.JavaScript));
        Assert.Contains("    def reset(self) -> None:\n        pass\n", LocalCodeRunner.StarterCode(dossier, CodeLanguage.Python));
        Assert.Equal("    public void reset() {\n        \n    }\n", LocalCodeRunner.MethodStubs(dossier, ["reset"], CodeLanguage.Java));
    }

    [Fact]
    public void ReindentingHalvesEveryFourSpaceStep()
    {
        var java = "class A {\n    void f() {\n        \n    }\n}\n /** a comment\n  */\n";
        Assert.Equal("class A {\n  void f() {\n    \n  }\n}\n /** a comment\n  */\n", LocalCodeRunner.Reindented(java, 2));
        Assert.Equal(java, LocalCodeRunner.Reindented(java, 4));
    }

    [Fact]
    public void NodeDefinitionsAppearOnlyWhenUsed()
    {
        var list = Fixtures.MakeDossier("reverse", Fixtures.Function("reverse_list", [("head", "ListNode")], returns: "ListNode"));
        var tree = Fixtures.MakeDossier("depth", Fixtures.Function("max_depth", [("root", "TreeNode")], returns: "int"));
        foreach (var language in CodeLanguage.Programming)
        {
            var listStarter = LocalCodeRunner.StarterCode(list, language);
            Assert.Contains("Definition for singly-linked list.", listStarter);
            Assert.DoesNotContain("binary tree", listStarter);
            var treeStarter = LocalCodeRunner.StarterCode(tree, language);
            Assert.Contains("Definition for a binary tree node.", treeStarter);
            Assert.DoesNotContain("Definition", LocalCodeRunner.StarterCode(Fixtures.TwoSum, language));
        }
        Assert.Contains("def reverse_list(head: Optional[ListNode]) -> Optional[ListNode]:", LocalCodeRunner.StarterCode(list, CodeLanguage.Python));
        Assert.StartsWith("from typing import Optional\n", LocalCodeRunner.StarterCode(list, CodeLanguage.Python));
        Assert.Contains("ListNode* reverseList(ListNode* head) {", LocalCodeRunner.StarterCode(list, CodeLanguage.Cpp));
        Assert.Contains("public int maxDepth(TreeNode root) {", LocalCodeRunner.StarterCode(tree, CodeLanguage.Java));
        Assert.Contains("@param {TreeNode} root", LocalCodeRunner.StarterCode(tree, CodeLanguage.JavaScript));
    }

    [Fact]
    public void JavaReturnTypesFollowTheDocumentedRule()
    {
        Assert.Equal("int[]", JavaTypes.ReturnType(ValueType.Parse("list<int>")));
        Assert.Equal("char[]", JavaTypes.ReturnType(ValueType.Parse("list<char>")));
        Assert.Equal("List<String>", JavaTypes.ReturnType(ValueType.Parse("list<string>")));
        Assert.Equal("List<List<Integer>>", JavaTypes.ReturnType(ValueType.Parse("list<list<int>>")));
        Assert.Equal("List<ListNode>", JavaTypes.ReturnType(ValueType.Parse("list<ListNode>")));
        Assert.Equal("char[][]", JavaTypes.Parameter(ValueType.Parse("list<list<char>>")));
        Assert.Equal("String[]", JavaTypes.Parameter(ValueType.Parse("list<string>")));
        Assert.Equal("vector<vector<int>>&", CppTypes.Parameter(ValueType.Parse("list<list<int>>")));
        Assert.Equal("string", CppTypes.Parameter(new ValueType.String()));
        Assert.Equal("List[List[str]]", PythonTypes.Annotation(ValueType.Parse("list<list<char>>")));
        Assert.Equal("character[][]", JavaScriptTypes.JsDoc(ValueType.Parse("list<list<char>>")));
    }

    [Fact]
    public void DesignStarterHasEveryMember()
    {
        var dossier = Fixtures.MakeDossier("type-echo", TypeCoverageTests.Signature);
        var cpp = LocalCodeRunner.StarterCode(dossier, CodeLanguage.Cpp);
        Assert.Contains("    TypeEcho(int seed) {", cpp);
        Assert.Contains("    vector<vector<char>> echoBoard(vector<vector<char>>& board) {", cpp);
        Assert.Contains("    void reset() {", cpp);
        var java = LocalCodeRunner.StarterCode(dossier, CodeLanguage.Java);
        Assert.Contains("    public TypeEcho(int seed) {", java);
        Assert.Contains("    public List<List<Integer>> echoGrid(int[][] grid) {", java);
        var python = LocalCodeRunner.StarterCode(dossier, CodeLanguage.Python);
        Assert.Contains("    def __init__(self, seed: int):", python);
        Assert.Contains("    def count_nodes(self, lists: List[Optional[ListNode]]) -> int:", python);
        var js = LocalCodeRunner.StarterCode(dossier, CodeLanguage.JavaScript);
        Assert.Contains("    constructor(seed) {", js);
        Assert.Contains("    sumLongs(xs) {", js);
    }

    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    /// The starter's types must be ones the harness can pass and return: fill each empty
    /// body with a default return and the code must compile and run (and fail the tests).
    [Theory]
    [MemberData(nameof(Languages))]
    public async Task StarterTypesAreAcceptedByTheHarness(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Fixtures.MakeDossier("type-echo", TypeCoverageTests.Signature);
        var code = WithDefaultReturns(LocalCodeRunner.StarterCode(dossier, language), language);
        var result = await Fixtures.SharedRunner.Run(code, language, dossier, [TypeCoverageTests.AllTypesCase]);
        Assert.True(result.Status == RunResult.StatusType.Failed, $"{result.DebugText}\n{code}");
    }

    private static readonly System.Text.RegularExpressions.Regex methodHeader = new(@"^    (?:public )?(.+) \w+\(.*\) \{$");

    /// Puts `return <default>;` into each empty non-void body of a C++ or Java starter.
    internal static string WithDefaultReturns(string starter, CodeLanguage language)
    {
        if (language != CodeLanguage.Cpp && language != CodeLanguage.Java) return starter;
        var lines = starter.Split('\n');
        for (var i = 0; i < lines.Length - 1; i++)
        {
            if (lines[i + 1].Trim().Length != 0) continue;
            var match = methodHeader.Match(lines[i]);
            if (!match.Success) continue;
            var type = match.Groups[1].Value;
            // "public" here is a Java constructor (`public TypeEcho(int seed) {`).
            if (type == "void" || type == "public") continue;
            var value = language == CodeLanguage.Cpp ? "{}" : (type is "int" or "long" or "double" or "char" ? "0" : type == "boolean" ? "false" : "null");
            lines[i + 1] = $"        return {value};";
        }
        return string.Join("\n", lines);
    }
}
