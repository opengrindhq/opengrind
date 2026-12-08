import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// Every type the catalog's signatures use, rendered from a real test as a failing case: within
/// budget, never as plain JSON, for functions and call sequences alike.
@Suite struct CatalogCaseTextTests {
    @Test("A real test of every signature type renders by its type, in budget", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func everyCatalogType() async throws {
        let library = BuiltCatalog.library()
        // Each question's signature, found without the hidden tests; only the first question of each signature is read whole.
        let keys = try await BuiltCatalog.eachDossier(hiddenTests: false) { (id: $0.id, key: Self.key($0)) }
        var seen: Set<String> = []
        let firsts = keys.filter { seen.insert($0.key).inserted }
        let done = try await BuiltCatalog.eachDossier(ids: firsts.map(\.id), hiddenTests: true) { Self.rendersItsLargestTest($0) }
        var rendered = done.filter { $0 }.count
        // A first with no tests gives way to the next question of its signature, as when the listing was read in order.
        for (first, ok) in zip(firsts, done) where !ok {
            let after = keys.drop { $0.id != first.id }.dropFirst().filter { $0.key == first.key }
            for next in after where Self.rendersItsLargestTest(try library.load(id: next.id)) {
                rendered += 1
                break
            }
        }
        #expect(rendered > 10)
    }

    /// Renders `dossier`'s largest test as a failing case and checks it reads by its types, in budget; false when it has no test.
    static func rendersItsLargestTest(_ dossier: ProblemDossier) -> Bool {
        guard let test = dossier.tests.max(by: { $0.args.compactSize < $1.args.compactSize }) else { return false }
        let types: [ValueType] = switch dossier.signature {
        case .function(let f): f.params.map(\.type) + [f.returns]
        case .design(let d): d.constructor.map(\.type) + d.methods.flatMap { $0.params.map(\.type) + [$0.returns] }
        }
        for type in types {
            if case .plain = ValueShape(type) { Issue.record("\(dossier.id): \(type) reads as plain") }
        }
        let failing = CaseResult(testID: test.id, passed: false, visible: test.visible, args: test.args, expected: test.expected,
                                 actual: .null, outcome: .wrong)
        let r = CaseText(dossier).render(failing)
        #expect(r.input.count <= CaseText.inputBudget + 80, "\(dossier.id): \(r.input.count) characters")
        #expect(r.expected.count <= CaseText.valueBudget + 60, "\(dossier.id)")
        return true
    }

    /// The types a question's signature uses, as one line; every SQL question is one kind.
    static func key(_ dossier: ProblemDossier) -> String {
        var key: [String]
        switch dossier.signature {
        case .function(let f): key = f.params.map(\.type.description) + [f.returns.description]
        case .design(let d): key = ["design"] + d.methods.map(\.returns.description) + d.constructor.map(\.type.description)
        }
        if dossier.sql != nil { key = ["sql"] }
        return key.joined(separator: ",")
    }
}

private extension Array where Element == JSONValue {
    var compactSize: Int { JSONValue.array(self).compactText.count }
}
