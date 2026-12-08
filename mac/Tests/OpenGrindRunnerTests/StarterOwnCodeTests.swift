import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The real starters, rendered for every language: the starter is never the candidate's code, and
/// a line typed into it is exactly one of theirs. Nothing in `OwnCode` knows these languages.
@Suite struct StarterOwnCodeTests {
    static let signatures: [(String, Signature)] = [
        ("function", function("two_sum", [("nums", "list<int>"), ("target", "int")], returns: "list<int>")),
        ("linked list", function("reverse_list", [("head", "ListNode")], returns: "ListNode")),
        ("tree", function("max_depth", [("root", "TreeNode")], returns: "int")),
        ("design", .design(DesignSignature(
            className: "KthLargest", constructor: [Param(name: "k", type: .int), Param(name: "nums", type: .list(.int))],
            methods: [.init(name: "add", params: [Param(name: "val", type: .int)], returns: .int)]))),
    ]

    @Test("Each starter counts nothing, and one typed line counts one", arguments: CodeLanguage.programming)
    func everyLanguage(language: CodeLanguage) {
        for (name, signature) in Self.signatures {
            let starter = LocalCodeRunner.starterCode(for: makeDossier(name, signature), language: language)
            #expect(!starter.isEmpty, "\(name)")
            let reindented = starter.split(separator: "\n", omittingEmptySubsequences: false)
                .map { "\t" + $0.trimmingCharacters(in: .whitespaces) }.joined(separator: "\n") + "\n\n"
            #expect(OwnCode.count(in: reindented, starter: starter) == 0, "\(name) in \(language), indented anew")
            #expect(OwnCode.lines(in: starter + "\n    candidate_line_1\n", starter: starter) == ["candidate_line_1"], "\(name) in \(language)")
        }
    }

    @Test("A SQL question's starter counts nothing, and a typed line counts one")
    func sql() {
        var dossier = makeDossier("q", function("query", [], returns: "void"))
        dossier.sql = SQLTask(schema: "CREATE TABLE t (a INTEGER);", columns: ["a"], ordered: false)
        let starter = LocalCodeRunner.starterCode(for: dossier, language: .sql)
        #expect(OwnCode.count(in: starter + "\nSELECT a FROM t;\n", starter: starter) == 1)
    }
}
