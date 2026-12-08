import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("Starter code")
struct StarterCodeTests {
    @Test func twoSumInEveryLanguage() {
        #expect(LocalCodeRunner.starterCode(for: twoSum, language: .python) == """
            from typing import List

            def two_sum(nums: List[int], target: int) -> List[int]:
                pass

            """)
        // The empty body's line is indented, so the editor's caret starts where the code goes.
        #expect(LocalCodeRunner.starterCode(for: twoSum, language: .cpp)
            == "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        \n    }\n};\n")
        #expect(LocalCodeRunner.starterCode(for: twoSum, language: .java)
            == "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        \n    }\n}\n")
        #expect(LocalCodeRunner.starterCode(for: twoSum, language: .javascript) == """
            // Preloaded: MinPriorityQueue, MaxPriorityQueue, PriorityQueue.

            /**
             * @param {number[]} nums
             * @param {number} target
             * @return {number[]}
             */
            function twoSum(nums, target) {
            \("    ")
            }

            """)
    }

    @Test func designBodiesAreIndentedInsideTheClass() {
        let dossier = makeDossier("type-echo", TypeCoverageTests.signature)
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .cpp).contains("    void reset() {\n        \n    }\n"))
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .java).contains("    public void reset() {\n        \n    }\n"))
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .javascript).contains("    reset() {\n        \n    }\n"))
        #expect(LocalCodeRunner.starterCode(for: dossier, language: .python).contains("    def reset(self) -> None:\n        pass\n"))
        #expect(LocalCodeRunner.methodStubs(for: dossier, methods: ["reset"], language: .java) == "    public void reset() {\n        \n    }\n")
    }

    @Test func reindentingHalvesEveryFourSpaceStep() {
        let java = "class A {\n    void f() {\n        \n    }\n}\n /** a comment\n  */\n"
        #expect(LocalCodeRunner.reindented(java, indentSize: 2) == "class A {\n  void f() {\n    \n  }\n}\n /** a comment\n  */\n")
        #expect(LocalCodeRunner.reindented(java, indentSize: 4) == java)
    }

    @Test func nodeDefinitionsAppearOnlyWhenUsed() {
        let list = makeDossier("reverse", function("reverse_list", [("head", "ListNode")], returns: "ListNode"))
        let tree = makeDossier("depth", function("max_depth", [("root", "TreeNode")], returns: "int"))
        for language in CodeLanguage.programming {
            let listStarter = LocalCodeRunner.starterCode(for: list, language: language)
            #expect(listStarter.contains("Definition for singly-linked list."))
            #expect(!listStarter.contains("binary tree"))
            let treeStarter = LocalCodeRunner.starterCode(for: tree, language: language)
            #expect(treeStarter.contains("Definition for a binary tree node."))
            #expect(!LocalCodeRunner.starterCode(for: twoSum, language: language).contains("Definition"))
        }
        #expect(LocalCodeRunner.starterCode(for: list, language: .python).contains(
            "def reverse_list(head: Optional[ListNode]) -> Optional[ListNode]:"))
        #expect(LocalCodeRunner.starterCode(for: list, language: .python).hasPrefix("from typing import Optional\n"))
        #expect(LocalCodeRunner.starterCode(for: list, language: .cpp).contains("ListNode* reverseList(ListNode* head) {"))
        #expect(LocalCodeRunner.starterCode(for: tree, language: .java).contains("public int maxDepth(TreeNode root) {"))
        #expect(LocalCodeRunner.starterCode(for: tree, language: .javascript).contains("@param {TreeNode} root"))
    }

    @Test func javaReturnTypesFollowTheDocumentedRule() throws {
        #expect(JavaTypes.returnType(try ValueType.parse("list<int>")) == "int[]")
        #expect(JavaTypes.returnType(try ValueType.parse("list<char>")) == "char[]")
        #expect(JavaTypes.returnType(try ValueType.parse("list<string>")) == "List<String>")
        #expect(JavaTypes.returnType(try ValueType.parse("list<list<int>>")) == "List<List<Integer>>")
        #expect(JavaTypes.returnType(try ValueType.parse("list<ListNode>")) == "List<ListNode>")
        #expect(JavaTypes.parameter(try ValueType.parse("list<list<char>>")) == "char[][]")
        #expect(JavaTypes.parameter(try ValueType.parse("list<string>")) == "String[]")
        #expect(CppTypes.parameter(try ValueType.parse("list<list<int>>")) == "vector<vector<int>>&")
        #expect(CppTypes.parameter(.string) == "string")
        #expect(PythonTypes.annotation(try ValueType.parse("list<list<char>>")) == "List[List[str]]")
        #expect(JavaScriptTypes.jsDoc(try ValueType.parse("list<list<char>>")) == "character[][]")
    }

    @Test func designStarterHasEveryMember() {
        let dossier = makeDossier("type-echo", TypeCoverageTests.signature)
        let cpp = LocalCodeRunner.starterCode(for: dossier, language: .cpp)
        #expect(cpp.contains("    TypeEcho(int seed) {"))
        #expect(cpp.contains("    vector<vector<char>> echoBoard(vector<vector<char>>& board) {"))
        #expect(cpp.contains("    void reset() {"))
        let java = LocalCodeRunner.starterCode(for: dossier, language: .java)
        #expect(java.contains("    public TypeEcho(int seed) {"))
        #expect(java.contains("    public List<List<Integer>> echoGrid(int[][] grid) {"))
        let python = LocalCodeRunner.starterCode(for: dossier, language: .python)
        #expect(python.contains("    def __init__(self, seed: int):"))
        #expect(python.contains("    def count_nodes(self, lists: List[Optional[ListNode]]) -> int:"))
        let js = LocalCodeRunner.starterCode(for: dossier, language: .javascript)
        #expect(js.contains("    constructor(seed) {"))
        #expect(js.contains("    sumLongs(xs) {"))
    }

    /// The starter's types must be ones the harness can pass and return: fill each empty
    /// body with a default return and the code must compile and run (and fail the tests).
    @Test(arguments: CodeLanguage.programming)
    func starterTypesAreAcceptedByTheHarness(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let dossier = makeDossier("type-echo", TypeCoverageTests.signature)
        let code = Self.withDefaultReturns(LocalCodeRunner.starterCode(for: dossier, language: language), language: language)
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: [TypeCoverageTests.allTypesCase])
        #expect(result.status == .failed, "\(result.debugText)\n\(code)")
    }

    /// Puts `return <default>;` into each empty non-void body of a C++ or Java starter.
    static func withDefaultReturns(_ starter: String, language: CodeLanguage) -> String {
        guard language == .cpp || language == .java else { return starter }
        var lines = starter.components(separatedBy: "\n")
        let header = try! NSRegularExpression(pattern: #"^    (?:public )?(.+) \w+\(.*\) \{$"#)
        for i in lines.indices.dropLast() where lines[i + 1].trimmingCharacters(in: .whitespaces).isEmpty {
            let line = lines[i]
            guard let m = header.firstMatch(in: line, range: NSRange(line.startIndex..., in: line)),
                  let range = Range(m.range(at: 1), in: line) else { continue }
            let type = String(line[range])
            // "public" here is a Java constructor (`public TypeEcho(int seed) {`).
            if type == "void" || type == "public" { continue }
            let value = language == .cpp ? "{}" : (["int", "long", "double", "char"].contains(type) ? "0" : type == "boolean" ? "false" : "null")
            lines[i + 1] = "        return \(value);"
        }
        return lines.joined(separator: "\n")
    }
}
