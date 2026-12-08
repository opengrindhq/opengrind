import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The folders in mac/Tests/HarnessKinds, through the app's runner in every language: graphs, random
/// pointers, node references, provided APIs and globals, codecs. jobs/verify/kinds.py runs
/// the same folders through the verifier, so the app and CI agree on every kind.
@Suite("Every kind, every language")
struct KindCoverageTests {
    static let root = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
        .appendingPathComponent("HarnessKinds")

    static var fixtures: [String] {
        let names = (try? FileManager.default.contentsOfDirectory(atPath: root.path)) ?? []
        return names.filter { FileManager.default.fileExists(atPath: root.appendingPathComponent("\($0)/fixture.json").path) }.sorted()
    }

    struct Fixture: Decodable {
        struct Param: Decodable {
            var name: String
            var type: String
            var mutated: Bool?
            var passed: Bool?
            var maxCalls: Int?
        }
        struct Method: Decodable {
            var name: String
            var params: [Param]
            var returns: String
        }
        struct Signature: Decodable {
            var kind: String
            var name: String
            var params: [Param]?
            var returns: String?
            var returnsNode: Bool?
            var returnsCopy: Bool?
            var constructor: [Param]?
            var methods: [Method]?
        }
        struct Test: Decodable {
            var id: String
            var args: [String: JSONValue]
            var expected: JSONValue
        }
        var signature: Signature
        var tests: [Test]
        var mustFail: String?
    }

    /// The catalog's spelling (`tree<int>`, `linked<int>`) in the runner's grammar, as CatalogQuestion maps it.
    static func type(_ t: String) throws -> ValueType {
        if t.hasPrefix("tree<") { return .treeNode }
        if t.hasPrefix("linked<") { return .listNode }
        if t.hasPrefix("list<"), t.hasSuffix(">") { return .list(try type(String(t.dropFirst(5).dropLast()))) }
        return try ValueType.parse(t)
    }

    static func signature(_ s: Fixture.Signature) throws -> Signature {
        func params(_ list: [Fixture.Param]?) throws -> [Param] {
            try (list ?? []).map { Param(name: $0.name, type: try type($0.type), passed: $0.passed, maxCalls: $0.maxCalls) }
        }
        if s.kind == "class" {
            let methods = try (s.methods ?? []).map { DesignSignature.Method(name: $0.name, params: try params($0.params), returns: try type($0.returns)) }
            return .design(DesignSignature(className: s.name, constructor: try params(s.constructor), methods: methods))
        }
        return .function(FunctionSignature(
            name: s.name, params: try params(s.params), returns: try type(s.returns ?? "void"),
            inPlaceArgument: s.params?.firstIndex { $0.mutated == true }, returnsNode: s.returnsNode, returnsCopy: s.returnsCopy))
    }

    static func code(_ folder: URL, _ language: CodeLanguage) -> String? {
        let files = (try? FileManager.default.contentsOfDirectory(atPath: folder.path)) ?? []
        let name: String? = switch language {
        case .sql: ""
        case .python: files.first { $0 == "solution.py" }
        case .javascript: files.first { $0 == "solution.js" }
        case .cpp: files.first { $0 == "solution.cpp" }
        case .java: files.filter { $0.hasSuffix(".java") }.sorted().first
        }
        return name.flatMap { try? String(contentsOf: folder.appendingPathComponent($0), encoding: .utf8) }
    }

    @Test(arguments: CodeLanguage.programming)
    func everyFixturePasses(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        #expect(Self.fixtures.count >= 31)
        for name in Self.fixtures {
            let folder = Self.root.appendingPathComponent(name)
            let fixture = try JSONDecoder().decode(Fixture.self, from: Data(contentsOf: folder.appendingPathComponent("fixture.json")))
            guard let code = Self.code(folder, language) else {
                Issue.record("\(name) has no \(language.displayName) solution")
                continue
            }
            let signature = try Self.signature(fixture.signature)
            let tests = fixture.tests.map { test in
                let args: [JSONValue] = fixture.signature.kind == "class"
                    ? [test.args["calls"] ?? .array([]), test.args["inputs"] ?? .array([])]
                    : (fixture.signature.params ?? []).map { test.args[$0.name] ?? .null }
                return TestCase(id: test.id, args: args, expected: test.expected)
            }
            let result = await sharedRunner.run(code: code, language: language, dossier: makeDossier(name, signature), tests: tests)
            if let mustFail = fixture.mustFail {
                for c in result.cases {
                    #expect(!c.passed, "\(name) \(c.testID) should fail")
                    if !mustFail.isEmpty { #expect((c.error ?? "").contains(mustFail), "\(name) \(c.testID): \(c.error ?? "no error")") }
                }
                #expect(result.cases.count == tests.count, "\(name)\n\(result.debugText)")
            } else {
                #expect(result.status == .passed, "\(name)\n\(result.debugText)")
            }
        }
    }
}
