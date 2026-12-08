import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Catalog questions")
struct CatalogQuestionTests {
    static var bundled: ProblemLibrary { BuiltCatalog.library() }

    static func question(_ json: String) throws -> CatalogQuestion {
        try CatalogQuestion.decode(Data(json.utf8))
    }

    @Test("every bundled question converts to a dossier", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"), arguments: ProblemLibraryTests.bundledIDs)
    func bundledConverts(id: String) throws {
        let question = try Self.bundled.catalogQuestion(id: id)
        #expect(question.isPlayable)
        let dossier = try question.dossier()
        #expect(dossier.id == id)
        #expect(dossier.title == question.title)
        #expect(dossier.schemaVersion == 2)
        #expect(!dossier.tests.isEmpty)
        #expect(dossier.tests.filter(\.visible).count == question.tests?.examples.count)
        #expect(dossier.examples.count == question.tests?.examples.count)
        #expect(!dossier.solutionLadder.isEmpty)
        #expect(dossier.solutionLadder.contains { $0.optimal && $0.referencePython != nil })
        #expect(!dossier.constraints.isEmpty)
        #expect(!dossier.statement.contains("## Constraints"))
        #expect(dossier.teaching != nil)
    }

    @Test("arguments stored by name become positional in the signature's order", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func argumentOrder() throws {
        let fixture = try Self.question(CatalogFixtures.questionJSON(id: "add-up", title: "Add Up"))
        let dossier = try fixture.dossier()
        // The example's args are written b first; the signature says a, b.
        #expect(dossier.tests.map(\.args) == [[2, 3], [-4, 1]])
        #expect(dossier.tests.map(\.visible) == [true, false])
        #expect(dossier.tests.map(\.category) == [.basic, .edge])

        let coinChange = try Self.bundled.load(id: "coin-change")
        #expect(coinChange.tests[0].args == [[2, 5, 10], 27])
        guard case .function(let function) = coinChange.signature else { Issue.record("not a function"); return }
        #expect(function.params.map(\.name) == ["coins", "amount"])
        #expect(function.params.map(\.type) == [.list(.int), .int])
        #expect(function.returns == .int)
    }

    @Test("read without its hidden tests, a question keeps its examples and everything else")
    func withoutHiddenTests() throws {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
        let whole = try CatalogQuestion.decode(Data(json.utf8))
        let light = try CatalogQuestion.decode(Data(json.utf8), hiddenTests: false)
        #expect(light.tests?.hidden == [])
        #expect(light.tests?.examples == whole.tests?.examples)
        var same = whole
        same.tests?.hidden = []
        #expect(light == same)
        #expect(try light.dossier().tests.map(\.id) == ["example-1"])
        // A string holding the key's name, brackets or an escaped quote is skipped as a string.
        let tricky = #"{"a": "tests \"hidden\" [ {", "tests": {"examples": [], "x": [1, {"y": "]"}], "hidden": [[1, 2], {"z": "}"}]}, "b": 1}"#
        let range = try #require(CatalogQuestion.valueRange(at: ["tests", "hidden"], in: Data(tricky.utf8)))
        #expect(String(decoding: Data(tricky.utf8)[range], as: UTF8.self) == #"[[1, 2], {"z": "}"}]"#)
        #expect(CatalogQuestion.valueRange(at: ["b"], in: Data(tricky.utf8)).map { String(decoding: Data(tricky.utf8)[$0], as: UTF8.self) } == "1")
        #expect(CatalogQuestion.valueRange(at: ["tests", "none"], in: Data(tricky.utf8)) == nil)
        #expect(CatalogQuestion.withoutHiddenTests(Data("[1]".utf8)) == Data("[1]".utf8))
    }

    @Test("a test missing an argument is an error, not a silent null")
    func missingArgument() throws {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
            .replacingOccurrences(of: #""args": {"a": -4, "b": 1}"#, with: #""args": {"a": -4}"#)
        #expect(throws: CatalogConversionError.missingArgument(test: "negative", parameter: "b")) {
            try Self.question(json).dossier()
        }
    }

    @Test("a class question's tests are [calls, inputs]", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func classTests() throws {
        let question = try Self.bundled.catalogQuestion(id: "kth-largest-element-in-a-stream")
        let dossier = try question.dossier()
        guard case .design(let design) = dossier.signature else { Issue.record("not a class"); return }
        #expect(design.className == "KthLargest")
        #expect(design.constructor.map(\.name) == ["k", "nums"])
        #expect(design.methods.map(\.name) == ["add"])

        let first = try #require(question.tests?.examples.first)
        #expect(dossier.tests[0].args == [try #require(first.args["calls"]), try #require(first.args["inputs"])])
        #expect(dossier.tests[0].args[0] == ["KthLargest", "add", "add", "add", "add"])
        for test in dossier.tests {
            #expect(test.args.count == 2, "\(test.id)")
            guard case .array(let calls) = test.args[0], case .array(let inputs) = test.args[1] else {
                Issue.record("\(test.id): calls and inputs aren't lists"); continue
            }
            #expect(calls.count == inputs.count, "\(test.id)")
        }
        // Rendered as the calls and inputs on two lines.
        #expect(dossier.examples[0].input == #"["KthLargest", "add", "add", "add", "add"]"# + "\n" + "[[3, [10, 4, 7]], [5], [12], [3], [8]]")
        #expect(dossier.examples[0].output == "[null, 5, 7, 7, 8]")
    }

    @Test("examples render the way people write them", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func exampleText() throws {
        let dossier = try Self.bundled.load(id: "coin-change")
        #expect(dossier.examples[0].input == "coins = [2, 5, 10], amount = 27")
        #expect(dossier.examples[0].output == "4")
        #expect(dossier.examples[0].explanation?.isEmpty == false)

        #expect(CatalogQuestion.render([1, 2.5, "x", nil, true, [] as JSONValue]) == #"[1, 2.5, "x", null, true, []]"#)
        #expect(CatalogQuestion.render(3.0) == "3.0")
        #expect(CatalogQuestion.render(["b": 1, "a": [2]]) == #"{"a": [2], "b": 1}"#)
    }

    @Test("the constraints section is split out of the statement", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func constraints() throws {
        let dossier = try Self.bundled.load(id: "coin-change")
        #expect(dossier.constraints == ["1 <= coins.length <= 12", "1 <= coins[i] <= 2^31 - 1", "0 <= amount <= 10^4"])
        #expect(!dossier.statement.contains("Constraints"))
        #expect(dossier.statement.hasSuffix("return `-1`."))

        let (body, bullets) = CatalogQuestion.split(statement: """
            Do the thing.

            ## Constraints

            - `1 <= n <= 10`
            * n is `odd` or `even`
            not a bullet

            ## Follow-up

            - Faster?
            """)
        #expect(body == "Do the thing.")
        #expect(bullets == ["1 <= n <= 10", "n is `odd` or `even`"])
        #expect(CatalogQuestion.split(statement: "  No constraints here.\n").body == "No constraints here.")
        #expect(CatalogQuestion.split(statement: "No constraints here.").constraints.isEmpty)
    }

    @Test("catalog types map to the runner's", arguments: [
        ("int", ValueType.int), ("list<int>", .list(.int)), ("grid<int>", .list(.list(.int))), ("grid<char>", .list(.list(.char))),
        ("tree<int>", .treeNode), ("linked<int>", .listNode), ("list<grid<int>>", .list(.list(.list(.int)))),
        ("list<tree<int>>", .list(.treeNode)), (" string ", .string),
    ])
    func types(catalog: String, runner: ValueType) throws {
        #expect(try CatalogQuestion.runnerType(catalog) == runner)
    }

    @Test("an unknown type is refused by name")
    func badType() {
        #expect(throws: CatalogConversionError.badType("matrix<int>")) { try CatalogQuestion.runnerType("matrix<int>") }
    }

    @Test("a tree parameter reaches the runner's signature")
    func treeSignature() throws {
        let json = CatalogFixtures.questionJSON(id: "add-up", title: "Add Up")
            .replacingOccurrences(of: #"{"name": "a", "type": "int"}"#, with: #"{"name": "a", "type": "tree<int>", "mutated": true}"#)
        guard case .function(let function) = try Self.question(json).dossier().signature else { Issue.record("not a function"); return }
        #expect(function.params.map(\.type) == [.treeNode, .int])
        #expect(function.inPlaceArgument == 0)
    }

    @Test("a Reported question (a stub) can't be practised")
    func stubNotPlayable() throws {
        let stub = try Self.question("""
            {"id": "rumoured", "title": "Rumoured", "summary": "Someone was asked it.", "difficulty": "medium",
             "topics": {"primary": "arrays"}, "status": "reported", "stub": true}
            """)
        #expect(!stub.isPlayable)
        #expect(throws: CatalogConversionError.notPlayable(id: "rumoured")) { try stub.dossier() }

        // Full content but marked a stub is still not playable.
        var marked = try Self.question(CatalogFixtures.questionJSON(id: "add-up", title: "Add Up"))
        marked.stub = true
        #expect(throws: CatalogConversionError.notPlayable(id: "add-up")) { try marked.dossier() }
    }

    @Test("learn.md becomes the mentor's teaching notes", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func teachingNotes() throws {
        let notes = CatalogQuestion.teaching(from: """
            ## Pattern

            A table over amounts.

            ## Key insight

            Each amount only needs solving once.

            ## Prerequisites

            - Recursion
            - Arrays
            not a bullet

            ## Questions that lead there

            1. Does greedy work?

            ## Traps

            ## Unrelated

            Ignored.
            """)
        #expect(notes.intuition == """
            Pattern: A table over amounts.

            Key insight: Each amount only needs solving once.

            Questions that lead there: 1. Does greedy work?
            """)
        #expect(notes.prerequisites == ["Recursion", "Arrays"])

        let dossier = try Self.bundled.load(id: "coin-change")
        let teaching = try #require(dossier.teaching)
        #expect(teaching.intuition.hasPrefix("Pattern: "))
        #expect(teaching.intuition.contains("Key insight: "))

        // An empty learn.md leaves no notes.
        var blank = try Self.question(CatalogFixtures.questionJSON(id: "add-up", title: "Add Up"))
        blank.learn = "  \n"
        #expect(try blank.dossier().teaching == nil)
    }

    @Test("topics become plain words, the interviewer gets the spoken counterexample", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func smallerPieces() throws {
        #expect(CatalogQuestion.topicWords("dynamic-programming/unbounded-knapsack") == "unbounded knapsack")
        #expect(CatalogQuestion.topicWords("graphs") == "graphs")
        let dossier = try Self.bundled.load(id: "coin-change")
        let question = try Self.bundled.catalogQuestion(id: "coin-change")
        #expect(dossier.topics == question.topics.all.map(CatalogQuestion.topicWords))
        #expect(dossier.wrongApproaches.map(\.counterexample) == (question.solutions?.wrongApproaches ?? []).map(\.say))
        #expect(CatalogQuestion.compareMode(nil) == .exact)
        #expect(CatalogQuestion.compareMode(.init(mode: "float", tolerance: 0.01)) == .float(tolerance: 0.01))
        #expect(CatalogQuestion.compareMode(.init(mode: "unordered")) == .unorderedList)
        #expect(CatalogQuestion.provenanceLine(.init(by: "generated", model: "m", at: "2026-10-29", reviewer: "r")) == "generated:m 2026-10-29 reviewed by r")
    }
}

/// jobs/verify/runner.py's `pack`: a long answer in float mode stored compressed.
@Suite("Compressed answers")
struct CompressedAnswerTests {
    @Test func aPackedAnswerUnpacksToItsValue() throws {
        // runner.pack([None, 1.5, 2.0])
        let packed = JSONValue.object(["deflate": .string("i84rzcnRMdQz1THSM4gFAA=="), "bytes": .int(14)])
        let plain = try JSONDecoder().decode(JSONValue.self, from: Data("[null,1.5,2.0]".utf8))
        #expect(try CatalogQuestion.unpacked(packed) == plain)
    }

    @Test func otherValuesAreLeftAlone() throws {
        let fingerprint = JSONValue.object(["sha256": .string("abc"), "bytes": .int(3)])
        #expect(try CatalogQuestion.unpacked(fingerprint) == fingerprint)
        #expect(try CatalogQuestion.unpacked(.int(4)) == .int(4))
    }

    @Test func aDamagedBlobIsAnError() {
        #expect(throws: CatalogConversionError.self) {
            try CatalogQuestion.unpacked(.object(["deflate": .string("not base64!"), "bytes": .int(1)]))
        }
    }
}
