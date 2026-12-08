import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindApp

/// The reference figure a design or Build report shows beside your board: the board's main figure named by its title, cut from the
/// chapter by its caption, never guessed.
@Suite struct ReferenceFigureTests {
    private static let figure = #"<figure class="sketch"><div class="plate"><svg class="sd" viewBox="0 0 10 10" aria-label="The whole system"><g><svg class="inner"></svg></g></svg></div><figcaption><b>Figure 3.</b> The whole system</figcaption></figure>"#

    private func page(figures: [[String: Any]], chapter: [String: Any]) throws -> Data {
        try JSONSerialization.data(withJSONObject: ["id": "q", "board": ["format": 1, "figures": figures], "chapter": chapter])
    }

    private func steps(_ html: String...) -> [String: Any] {
        ["steps": html.enumerated().map { ["step": $0.offset + 1, "title": "Step", "minutes": "5", "html": $0.element] }]
    }

    @Test("A design takes the board's diagram, a Build round its classes, anything else none")
    func figureIDs() {
        #expect(ReferenceFigure.boardFigureID(for: .systemDesign) == "diagram")
        #expect(ReferenceFigure.boardFigureID(for: .build) == "classes")
        #expect(ReferenceFigure.boardFigureID(for: .coding) == nil)
        #expect(ReferenceFigure.boardFigureID(for: .codebase) == nil)
    }

    @Test("The figure captioned with the diagram's title is cut whole, and its drawing taken from it")
    func cutsTheCaptionedFigure() throws {
        let other = #"<figure><div class="plate"><svg class="sd"><rect/></svg></div><figcaption><b>Figure 2.</b> A batch arrives</figcaption></figure>"#
        let data = try page(figures: [["id": "land", "title": "A batch arrives"], ["id": "diagram", "title": "The whole system"]],
                            chapter: steps("<p>Intro</p>\(other)", "<h2>Design</h2>\(Self.figure)<p>After</p>"))
        let svg = try #require(ReferenceFigure.svg(page: data, format: .systemDesign))
        #expect(svg.hasPrefix(#"<svg class="sd" viewBox="0 0 10 10""#))
        #expect(svg.hasSuffix("</svg>") && svg.contains(#"<svg class="inner"></svg></g></svg>"#), "to the drawing's own end, past one inside it")
        #expect(ReferenceFigure.figure(titled: "The whole system", in: ["x\(Self.figure)y"]) == Self.figure)
    }

    @Test("A caption's entities are read before it is compared")
    func entities() throws {
        let html = #"<figure><svg class="sd"></svg><figcaption><b>Figure 1.</b> The game&#x27;s classes &amp; their links</figcaption></figure>"#
        let data = try page(figures: [["id": "classes", "title": "The game's classes & their links"]],
                            chapter: ["classic": ["parts": [["part": 1, "title": "Part", "html": html]]]])
        #expect(ReferenceFigure.svg(page: data, format: .build) == #"<svg class="sd"></svg>"#)
        #expect(ReferenceFigure.caption("<b>Figure 12.</b>  A &lt;b&gt; &quot;c&quot; &#39;d&#39; ") == #"A <b> "c" 'd'"#)
    }

    @Test("A board figure's caption is what the chapter captions it with; its title only when it has none")
    func captionBeforeTitle() throws {
        let data = try page(figures: [["id": "diagram", "title": "Short name", "caption": "The whole system"]], chapter: steps(Self.figure))
        #expect(ReferenceFigure.svg(page: data, format: .systemDesign) != nil)
        let blank = try page(figures: [["id": "diagram", "title": "The whole system", "caption": " "]], chapter: steps(Self.figure))
        #expect(ReferenceFigure.svg(page: blank, format: .systemDesign) != nil)
    }

    @Test("No board figure, no title, no caption that matches exactly: no reference")
    func neverGuesses() throws {
        let chapter = steps(Self.figure)
        #expect(ReferenceFigure.svg(page: try page(figures: [], chapter: chapter), format: .systemDesign) == nil)
        #expect(ReferenceFigure.svg(page: try page(figures: [["id": "diagram"]], chapter: chapter), format: .systemDesign) == nil)
        #expect(ReferenceFigure.svg(page: try page(figures: [["id": "diagram", "title": "The whole"]], chapter: chapter), format: .systemDesign) == nil,
                "a caption that only starts with the title isn't it")
        #expect(ReferenceFigure.svg(page: try page(figures: [["id": "diagram", "title": "The whole system"]], chapter: chapter), format: .build) == nil,
                "a Build round looks for its classes, not a diagram")
        #expect(ReferenceFigure.svg(page: Data("not json".utf8), format: .systemDesign) == nil)
        #expect(ReferenceFigure.svg(page: try page(figures: [["id": "diagram", "title": "The whole system"]], chapter: [:]), format: .systemDesign) == nil)
    }

    @Test("A design's top shows the board, the reference, or both behind the toggle")
    func sides() {
        #expect(DesignBoardSides.of(board: true, reference: true) == .both)
        #expect(DesignBoardSides.of(board: true, reference: false) == .yours)
        #expect(DesignBoardSides.of(board: false, reference: true) == .reference)
        #expect(DesignBoardSides.of(board: false, reference: false) == nil)
        #expect(DesignBoardSides.title(.reference, build: false) == "Reference")
        #expect(DesignBoardSides.title(.yours, build: false) == "Your design")
        #expect(DesignBoardSides.title(.yours, build: true) == "Your classes")
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func everySystemDesignChapterHasItsDiagram() throws {
        let folder = BuiltCatalog.directory.appending(path: "q")
        let files = try FileManager.default.contentsOfDirectory(atPath: folder.path).filter { $0.hasPrefix("hld-") && $0.hasSuffix(".json") }
        #expect(!files.isEmpty)
        var found = 0
        for file in files {
            let data = try Data(contentsOf: folder.appending(path: file))
            guard let object = try JSONSerialization.jsonObject(with: data) as? [String: Any],
                  ReferenceFigure.boardFigureTitle(id: "diagram", page: object) != nil, object["chapter"] != nil else { continue }
            let svg = ReferenceFigure.svg(page: data, format: .systemDesign)
            #expect(svg?.hasPrefix("<svg") == true && svg?.hasSuffix("</svg>") == true, "\(file)")
            found += 1
        }
        #expect(found > 0)
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func everyBuildChapterHasItsClasses() throws {
        let folder = BuiltCatalog.directory.appending(path: "q")
        let files = try FileManager.default.contentsOfDirectory(atPath: folder.path).filter { $0.hasPrefix("lld-") && $0.hasSuffix(".json") }
        #expect(!files.isEmpty)
        var found = 0
        for file in files {
            let data = try Data(contentsOf: folder.appending(path: file))
            guard let object = try JSONSerialization.jsonObject(with: data) as? [String: Any],
                  ReferenceFigure.boardFigureTitle(id: "classes", page: object) != nil, object["chapter"] != nil else { continue }
            let svg = ReferenceFigure.svg(page: data, format: .build)
            #expect(svg?.hasPrefix("<svg") == true && svg?.hasSuffix("</svg>") == true, "\(file)")
            found += 1
        }
        #expect(found > 0)
    }
}
