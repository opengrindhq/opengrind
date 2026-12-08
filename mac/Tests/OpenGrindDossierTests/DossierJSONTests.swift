import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Dossier files")
struct DossierJSONTests {
    @Test("encoding round-trips", arguments: [Fixtures.closestPair, Fixtures.tally])
    func roundTrip(dossier: ProblemDossier) throws {
        #expect(try DossierJSON.decodeDossier(DossierJSON.encode(dossier)) == dossier)
    }

    @Test("a draft round-trips")
    func draftRoundTrip() throws {
        #expect(try DossierJSON.decodeDraft(DossierJSON.encode(Fixtures.closestPairDraft)) == Fixtures.closestPairDraft)
    }

    @Test("output is identical from run to run")
    func deterministic() throws {
        let first = try DossierJSON.encode(Fixtures.closestPair)
        for _ in 0..<5 { #expect(try DossierJSON.encode(Fixtures.closestPair) == first) }
    }

    @Test("keys follow the model's declaration order, not the alphabet")
    func keyOrder() throws {
        let text = String(decoding: try DossierJSON.encode(Fixtures.closestPair), as: UTF8.self)
        func position(_ key: String) throws -> String.Index {
            try #require(text.range(of: "\"\(key)\":")).lowerBound
        }
        #expect(text.hasPrefix("{\n  \"id\": \"closest-pair-sum\",\n  \"schemaVersion\": 1,\n  \"title\":"))
        #expect(try position("statement") < position("examples"))
        #expect(try position("solutionLadder") < position("wrongApproaches"))
        #expect(try position("tests") < position("timePlan"))
        #expect(try position("kind") < position("function"))
        // Inside the time plan, followUps comes after testing.
        let plan = try #require(text.range(of: "\"timePlan\": {")).upperBound
        let planText = text[plan...]
        let testing = try #require(planText.range(of: "\"testing\"")).lowerBound
        let followUps = try #require(planText.range(of: "\"followUps\"")).lowerBound
        #expect(testing < followUps)
    }

    @Test("every key the model writes has a place in the key order")
    func everyKeyIsOrdered() throws {
        var dossier = Fixtures.closestPair
        dossier.compare = .custom(pythonChecker: "def check(args, expected, actual):\n    return True")
        dossier.examples[0].explanation = "Because."
        if case .function(var function) = dossier.signature {
            function.inPlaceArgument = 0
            dossier.signature = .function(function)
        }
        var draft = Fixtures.closestPairDraft
        draft.dossier = dossier
        draft.largeTests = [LargeTestSpec(id: "big", note: "", generatorPython: "def generate(): ...")]
        var float = Fixtures.tally
        float.compare = .float(tolerance: 1e-6)

        func keys(_ value: JSONValue) -> Set<String> {
            switch value {
            case .object(let fields): Set(fields.keys).union(fields.values.flatMap(keys))
            case .array(let items): Set(items.flatMap(keys))
            default: []
            }
        }
        var all: Set<String> = []
        for text in [try DossierJSON.compact(draft), try DossierJSON.compact(float)] { all.formUnion(keys(try JSONValue.parse(text))) }
        #expect(all.contains("inPlaceArgument") && all.contains("className"))
        #expect(all.subtracting(DossierJSON.keyOrder.keys).sorted() == [])
    }

    @Test("an older file with a site link and company tags still decodes")
    func olderKeysIgnored() throws {
        let text = String(decoding: try DossierJSON.encode(Fixtures.closestPair), as: UTF8.self)
        let closing = try #require(text.range(of: "}", options: .backwards))
        let older = text[..<closing.lowerBound].trimmingCharacters(in: .whitespacesAndNewlines) + """
            ,
              "source": {"site": "elsewhere", "number": 1, "slug": "two-sum", "title": "Two Sum", "url": "https://example.com/two-sum/"},
              "companies": [{"company": "google", "recency": "thirty-days", "frequency": 12.5}]
            }
            """
        #expect(try DossierJSON.decodeDossier(Data(older.utf8)) == Fixtures.closestPair)
    }

    @Test("arrays without objects stay on one line")
    func inlineArrays() throws {
        let text = String(decoding: try DossierJSON.encode(Fixtures.closestPair), as: UTF8.self)
        #expect(text.contains("\"args\": [[2, 7, 11, 15], 20],"))
        #expect(text.contains("\"neverReveal\": [\"two pointers\", \"sort the array first\"],"))
        let tally = String(decoding: try DossierJSON.encode(Fixtures.tally), as: UTF8.self)
        #expect(tally.contains("\"args\": [[\"Tally\", \"add\", \"add\", \"count\"], [[], [5], [5], [5]]],"))
        #expect(tally.contains("\"expected\": [null, null, null, 2],"))
    }

    @Test("strings with quotes, escapes, braces and non-ASCII survive")
    func awkwardStrings() throws {
        var dossier = Fixtures.closestPair
        dossier.statement = "Say \"hi\" {not json} [nor this], a\\b, tab\there, naïve – ✓\nnext line"
        dossier.interviewerNotes = "}"
        let decoded = try DossierJSON.decodeDossier(DossierJSON.encode(dossier))
        #expect(decoded.statement == dossier.statement)
        #expect(decoded.interviewerNotes == "}")
    }
}
