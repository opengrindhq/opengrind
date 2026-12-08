import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// Statement figures: what the sanitiser lets through, what the invariants say about a figure
/// that gives the approach away, and that a generated figure goes from the model's answer to
/// the dossier (or is dropped) through the real builder with a fake model.
@Suite("Statement figures")
struct FigureTests {
    static let plain = #"<svg viewBox="0 0 400 100"><rect class="bar" x="10" y="10" width="20" height="80"/><text class="label" x="40" y="50">height 4</text></svg>"#

    static func figure(_ svg: String = plain, caption: String = "Example 1 as columns.", alt: String = "Four columns.") -> StatementFigure {
        StatementFigure(id: "example-1", svg: svg, caption: caption, alt: alt)
    }

    static func dossier(with figures: [StatementFigure]) -> ProblemDossier {
        var dossier = Fixtures.closestPair
        dossier.figures = figures
        return dossier
    }

    // MARK: - Sanitiser

    @Test("a themed figure passes untouched in meaning, written back out clean")
    func cleanFigurePasses() throws {
        let result = FigureSanitizer.sanitize(Self.plain)
        #expect(result.problems.isEmpty)
        #expect(result.styleProblems.isEmpty)
        #expect(result.text == ["height 4"])
        let clean = try #require(result.clean)
        #expect(clean.hasPrefix(#"<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 100">"#))
        #expect(clean.contains(#"<rect class="bar" height="80" width="20" x="10" y="10"></rect>"#))
    }

    @Test("anything that could run, load, link or restyle is removed and reported", arguments: [
        (#"<svg viewBox="0 0 1 1"><script>alert(1)</script></svg>"#, "<script>", "alert"),
        (#"<svg viewBox="0 0 1 1"><foreignObject><div>hi</div></foreignObject></svg>"#, "<foreignObject>", "div"),
        (#"<svg viewBox="0 0 1 1" onload="alert(1)"><rect/></svg>"#, "event handler", "onload"),
        (#"<svg viewBox="0 0 1 1"><a href="https://example.com"><text>x</text></a></svg>"#, "<a>", "example.com"),
        (##"<svg viewBox="0 0 1 1" xmlns:xlink="http://www.w3.org/1999/xlink"><use xlink:href="#a"/></svg>"##, "<use>", "use"),
        (#"<svg viewBox="0 0 1 1"><image href="https://example.com/x.png"/></svg>"#, "<image>", "example.com"),
        (#"<svg viewBox="0 0 1 1"><rect style="fill:url(https://example.com/x)"/></svg>"#, "style attribute", "example.com"),
        (#"<svg viewBox="0 0 1 1"><style>@import url(https://example.com/a.css);</style></svg>"#, "<style>", "import"),
        (##"<svg viewBox="0 0 1 1"><line marker-end="url(https://example.com/m.svg#a)"/></svg>"##, "marker-end", "example.com"),
        (##"<svg viewBox="0 0 1 1"><rect fill="#ff0000"/></svg>"##, "fixed colour", "ff0000"),
    ])
    func unsafeContentIsRemoved(svg: String, reason: String, gone: String) throws {
        let result = FigureSanitizer.sanitize(svg)
        #expect(result.problems.contains { $0.contains(reason) }, "\(result.problems)")
        let clean = try #require(result.clean)
        #expect(!clean.contains(gone))
    }

    @Test("documents that aren't one plain SVG aren't drawn at all")
    func unreadableFigures() {
        for svg in [
            #"<!DOCTYPE svg [<!ENTITY x "boom">]><svg viewBox="0 0 1 1"><text>&x;</text></svg>"#,
            #"<?xml-stylesheet href="https://example.com/a.css"?><svg viewBox="0 0 1 1"/>"#,
            #"<html><body/></html>"#,
            "<svg viewBox=\"0 0 1 1\"><rect></svg>",
        ] {
            let result = FigureSanitizer.sanitize(svg)
            #expect(result.clean == nil, "\(svg)")
            #expect(!result.problems.isEmpty)
        }
    }

    @Test("size and element caps")
    func caps() {
        let rects = String(repeating: #"<rect class="bar" x="1" y="1" width="1" height="1"/>"#, count: 700)
        let result = FigureSanitizer.sanitize(#"<svg viewBox="0 0 1 1">"# + rects + "</svg>")
        #expect(result.problems.contains { $0.contains("KB") })
        #expect(result.problems.contains { $0.contains("elements") })
    }

    @Test("a class the app doesn't theme is a style problem, not a safety one")
    func unthemedClass() {
        let result = FigureSanitizer.sanitize(#"<svg viewBox="0 0 1 1"><rect class="bar heap-node"/></svg>"#)
        #expect(result.problems.isEmpty)
        #expect(result.styleProblems == [#"class "heap-node" isn't one the app themes"#])
    }

    // MARK: - Invariants

    @Test("the invariants turn an unsafe or unlabelled figure into errors")
    func invariantsReportFigures() {
        let unsafe = Self.figure(#"<svg viewBox="0 0 1 1"><script>x()</script></svg>"#)
        let issues = DossierInvariants.check(Self.dossier(with: [unsafe, Self.figure(alt: "")]))
        #expect(issues.contains { $0.code == .unsafeFigure && $0.severity == .error && $0.message.contains("<script>") })
        #expect(issues.contains { $0.code == .duplicateID && $0.subject == "example-1" })
        #expect(issues.contains { $0.code == .figure && $0.severity == .error && $0.message.contains("alt text") })
        #expect(DossierInvariants.check(Self.dossier(with: [Self.figure()])).filter { $0.severity == .error }.isEmpty)
    }

    /// The rule: a figure shows the input and what is asked, never the technique.
    @Test("a figure's words may not name the technique or a neverReveal phrase")
    func figuresDontLeak() {
        // closest-pair-sum's neverReveal: "two pointers", "sort the array first".
        let cases: [(StatementFigure, String)] = [
            (Self.figure(caption: "Two pointers walking inward."), "two pointers"),
            (Self.figure(alt: "Sort the array first, then scan."), "sort the array first"),
            (Self.figure(#"<svg viewBox="0 0 1 1"><text class="label">min-heap of size k</text></svg>"#), "heap"),
            (Self.figure(#"<svg viewBox="0 0 1 1"><g aria-label="the dp table"><rect class="bar"/></g></svg>"#), "table"),
            (Self.figure(caption: "The stack after each step."), "stack"),
        ]
        for (figure, word) in cases {
            let issues = DossierInvariants.check(Self.dossier(with: [figure]))
            #expect(issues.contains { $0.code == .revealsInsight && $0.severity == .error && $0.message.contains(word) },
                    "\(word): \(issues)")
        }
    }

    @Test("a technique word the problem itself says is no leak")
    func problemsOwnWordsAreFine() {
        var dossier = Self.dossier(with: [Self.figure(caption: "The stack of plates in example 1.")])
        dossier.statement += " Plates are kept in a stack."
        #expect(!DossierInvariants.check(dossier).contains { $0.code == .revealsInsight })
    }

    // MARK: - Decoding

    @Test("dossiers from before figures load; a figure missing its words still decodes")
    func lenientDecoding() throws {
        let old = try DossierJSON.encode(Fixtures.closestPair)
        #expect(!String(decoding: old, as: UTF8.self).contains("figures"))
        #expect(try DossierJSON.decodeDossier(old).statementFigures.isEmpty)

        let bare = try JSONDecoder().decode(StatementFigure.self, from: Data(#"{"svg": "<svg/>"}"#.utf8))
        #expect(bare.id.isEmpty && bare.caption.isEmpty && bare.alt.isEmpty)
    }

    @Test("figures survive the file format, written after the constraints")
    func fileRoundTrip() throws {
        let dossier = Self.dossier(with: [Self.figure()])
        let text = String(decoding: try DossierJSON.encode(dossier), as: UTF8.self)
        let constraints = try #require(text.range(of: "\"constraints\""))
        let figures = try #require(text.range(of: "\"figures\""))
        let signature = try #require(text.range(of: "\"signature\""))
        #expect(constraints.lowerBound < figures.lowerBound && figures.lowerBound < signature.lowerBound)
        #expect(try DossierJSON.decodeDossier(Data(text.utf8)) == dossier)
    }

    // MARK: - Generated figures

    @Test("the schema asks for figures")
    func schemaHasFigures() throws {
        let properties = try #require(DossierSchema.dossier.objectValue?["properties"]?.objectValue)
        #expect(properties["figures"] != nil)
    }

    // MARK: - Bundled

    @Test("every bundled problem has a clean, themed figure that gives nothing away", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func bundledFigures() async throws {
        let dossiers = try await BuiltCatalog.eachDossier(hiddenTests: false) { (id: $0.id, figures: $0.statementFigures.count) }
        #expect(Set(ProblemLibraryTests.bundledIDs).isSubset(of: dossiers.map(\.id)))
        for dossier in dossiers {
            // The five ported problems carry one hand-drawn SVG each. Container With Most Water's second figure, which drew
            // the answer before the lesson reached it, was taken out.
            if ProblemLibraryTests.bundledIDs.contains(dossier.id) {
                #expect(dossier.figures == 1, "\(dossier.id)")
            }
        }
        try await NeverRevealTests.expectNoIssues(.figures)
    }
}
