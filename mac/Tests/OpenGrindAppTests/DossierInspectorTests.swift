import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindApp

/// The dossier sheet showed nothing: the pretty-printed JSON of a bundled dossier, whose large
/// hidden tests hold arrays of 20,000 values, made a text too tall for AppKit to draw.
@Suite struct DossierInspectorTests {
    @Test func longArraysAndStringsArePreviewedWithTheirSize() {
        let big = JSONValue.array((1...20_000).map { .int(Int64($0)) })
        #expect(TestValuePreview.text(big) == "[1, 2, 3, 4, 5, 6, 7, 8, …] (20,000 values)")
        #expect(TestValuePreview.text(.array([.int(1), .int(2)])) == "[1, 2]")
        let long = JSONValue.string(String(repeating: "a", count: 100))
        #expect(TestValuePreview.text(long).hasSuffix("(100 characters)"))
        #expect(TestValuePreview.text(.string("abc")) == "\"abc\"")
    }

    @Test func nestedValuesAreCutToOnePreviewLength() {
        // Eight items at each of four levels would be 4,096 leaves; the preview stays one short line.
        var value = JSONValue.int(1)
        for _ in 0..<4 { value = .array(Array(repeating: value, count: 8)) }
        let text = TestValuePreview.text(value)
        #expect(text.count <= TestValuePreview.total + 1)
        #expect(text.hasSuffix("…"))
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first")) func everyBundledDossiersTestsPreviewShortly() async throws {
        let dossiers: [Void] = try await BuiltCatalog.eachDossier(hiddenTests: true) { dossier in
            for test in dossier.tests {
                let line = test.args.map(TestValuePreview.text).joined(separator: ", ") + TestValuePreview.text(test.expected)
                #expect(line.count < 2_000, "\(dossier.id) \(test.id): \(line.count) characters")
            }
        }
        #expect(dossiers.count >= 6)
    }
}
