import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import SwiftUI
import Testing
@testable import OpenGrindApp

/// The statement page: Markdown that `Text(markdown:)` flattened now keeps its
/// blocks, the page can't run or load anything, figures go in only as the sanitiser writes
/// them, and its colours are the app's.
@Suite struct StatementRendererTests {
    @Test func blocksKeepTheirStructure() {
        let html = MarkdownHTML.render("""
            ## Rules

            Para with `code`, **bold**, *italic* and ~~gone~~,
            across a soft break.

            - one
              - nested a
              - nested b
            - two

            3. third
            4. fourth

            ```python
            def f(a):
                return a < 2
            ```

            > quoted
            """)
        #expect(html.contains("<h3>Rules</h3>"))
        #expect(html.contains("<p>Para with <code>code</code>, <strong>bold</strong>, <em>italic</em> and <del>gone</del>, across a soft break.</p>"))
        #expect(html.contains("<ul><li><p>one</p><ul><li><p>nested a</p></li><li><p>nested b</p></li></ul></li><li><p>two</p></li></ul>"))
        #expect(html.contains("<ol start=\"3\"><li><p>third</p></li><li><p>fourth</p></li></ol>"))
        #expect(html.contains("<pre><code class=\"language-python\"><span class=\"tok-k\">def</span> <span class=\"tok-f\">f</span>(a):\n    <span class=\"tok-k\">return</span> a &lt; <span class=\"tok-n\">2</span></code></pre>"))
        #expect(html.contains("<blockquote><p>quoted</p></blockquote>"))
    }

    @Test func tablesPadEmptyCellsAndKeepAlignment() {
        let html = MarkdownHTML.render("""
            | day | price |
            |-----|------:|
            | 0 | 9 |
            | 1 |   |
            """)
        #expect(html.contains("<thead><tr><th>day</th><th class=\"right\">price</th></tr></thead>"))
        #expect(html.contains("<tr><td>0</td><td class=\"right\">9</td></tr>"))
        // The empty cell has no text run; the row is padded to the table's two columns.
        #expect(html.contains("<tr><td>1</td><td></td></tr>"))
    }

    @Test func tablesWithOuterPipesHaveNoExtraColumn() {
        let html = MarkdownHTML.render("| Setting | Default |\n|---|---|\n| `zone` | UTC |\n| `ttl` | |\n")
        #expect(html.contains("<thead><tr><th>Setting</th><th>Default</th></tr></thead>"))
        #expect(html.contains("<tr><td><code>zone</code></td><td>UTC</td></tr>"))
        #expect(html.contains("<tr><td><code>ttl</code></td><td></td></tr>"))
    }

    @Test func rawHTMLImagesAndOddLinksAreInert() {
        let html = MarkdownHTML.render("""
            <script>alert(1)</script> <b>x</b> ![a chart](https://example.com/c.png)
            [web](https://example.com) [mail](mailto:a@b.c) [js](javascript:alert(1)) [file](file:///etc/passwd)
            """)
        #expect(!html.contains("<script"))
        #expect(html.contains("&lt;script&gt;"))
        #expect(!html.contains("<img"))
        #expect(html.contains("a chart"))
        #expect(html.contains("<a href=\"https://example.com\">web</a>"))
        #expect(html.contains("<a href=\"mailto:a@b.c\">mail</a>"))
        #expect(!html.contains("javascript:"))
        #expect(!html.contains("file:"))
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first")) func everyBundledStatementRenders() async throws {
        // A statement shows the examples, never the hidden tests, so each question is read without them.
        let dossiers = try await BuiltCatalog.eachDossier(hiddenTests: false) { dossier in
            let page = StatementHTML.page(StatementContent(dossier, title: true), style: .pane)
            #expect(page.contains("<h1 class=\"title\">"))
            // Container With Most Water's figures are data kinds, which the conversion doesn't carry.
            #expect(page.contains("<figure id=\"figure-") == !dossier.statementFigures.isEmpty, "\(dossier.id)")
            #expect(page.contains("<figcaption>") == !dossier.statementFigures.isEmpty, "\(dossier.id)")
            #expect(page.components(separatedBy: "class=\"example\"").count - 1 == dossier.examples.count)
            return (id: dossier.id, hasFigures: !dossier.statementFigures.isEmpty, statement: dossier.statement)
        }
        #expect(dossiers.count >= 6)
        let handMade = ["best-time-to-buy-and-sell-stock", "coin-change", "coin-change-ii", "container-with-most-water",
                        "kth-largest-element-in-a-stream", "trapping-rain-water"]
        #expect(handMade.allSatisfy { id in dossiers.first { $0.id == id }?.hasFigures == true })
        let kth = try #require(dossiers.first { $0.id == "kth-largest-element-in-a-stream" })
        // The class's two methods are a list, which `Text(markdown:)` drew as flat lines.
        #expect(MarkdownHTML.render(kth.statement).contains("<ul><li><p><code>KthLargest(k, nums)</code>"))
    }

    @Test func theReadingSizeReadsLargerAndTheRegularSizeIsTheCodingRoomsOwn() throws {
        let content = StatementContent(title: "Title", markdown: "Text")
        let regular = StatementHTML.page(content, style: .pane)
        let reading = StatementHTML.page(content, style: .pane, size: .reading)
        #expect(regular == StatementHTML.page(content, style: .pane, size: .regular))
        #expect(regular.contains("<body class=\"pane\">") && !regular.contains("reading"), "a coding room's page is as it was")
        #expect(regular.contains("font: 13.5px/1.62") && regular.contains("font-size: 19px"))
        #expect(reading.contains("<body class=\"pane reading\">"))
        #expect(reading.contains("body.reading { font-size: 15.5px; line-height: 1.68; }"))
        #expect(reading.contains("body.reading h1.title { font-size: 23px; line-height: 1.25;"))
        #expect(reading.contains("max-width: 62ch") && reading.contains("padding: 22px 16px 22px 26px"))
        #expect(StatementHTML.page(content, style: .inline, size: .reading).contains("<body class=\"inline reading\">"))
    }

    @Test func thePageCanRunAndLoadNothing() throws {
        let hostile = StatementFigure(
            id: "x", svg: #"<svg viewBox="0 0 10 10" onload="steal()"><script>steal()</script><rect class="bar" width="5" height="5"/></svg>"#,
            caption: "<b>caption</b>", alt: "\" onmouseover=\"x")
        let page = StatementHTML.page(StatementContent(markdown: "Text", figures: [hostile]), style: .inline)
        #expect(page.contains("Content-Security-Policy"))
        #expect(StatementHTML.contentSecurityPolicy.hasPrefix("default-src 'none';"))
        #expect(!StatementHTML.contentSecurityPolicy.contains("script-src"))
        #expect(!page.contains("<script"))
        #expect(!page.contains("steal"))
        #expect(!page.contains("onload"))
        #expect(!page.contains("onmouseover=\"x"))
        #expect(page.contains("&lt;b&gt;caption&lt;/b&gt;"))
        #expect(page.contains("<rect class=\"bar\""))
        // Nothing on the page points anywhere.
        #expect(!page.contains("http://") || page.components(separatedBy: "http://").count - 1 == page.components(separatedBy: "http://www.w3.org/2000/svg").count - 1)
        #expect(!page.contains("https://"))
    }

    /// The CSS tokens are hand-copied from `Palette` (the accent ones come from the theme on screen, as `Palette` does); this keeps them equal.
    @Test func pageColoursAreThePalettes() {
        let pairs: [(String, Color)] = [
            ("panel", Palette.panel), ("raised", Palette.raised), ("raised2", Palette.raised2), ("sunken", Palette.sunken),
            ("label", Palette.label), ("label2", Palette.label2), ("label3", Palette.label3),
            ("accent", Palette.accent), ("accent2", Palette.accent2), ("accent-text", Palette.accentText),
            ("line", Palette.line), ("line2", Palette.line2), ("glyph3", Palette.glyph3),
            ("accent-tint", Palette.accentTint), ("fill", Palette.fill),
        ]
        for (tokens, appearance) in [(StatementHTML.lightTokens, NSAppearance.Name.aqua), (StatementHTML.darkTokens, .darkAqua)] {
            let css = Dictionary(tokens, uniquingKeysWith: { a, _ in a })
            for (name, color) in pairs {
                let expected = Self.rgba(NSColor(color), in: appearance)
                let actual = Self.parse(css[name] ?? "")
                #expect(actual.map { Self.close($0, expected) } == true, "\(name) in \(appearance.rawValue): \(css[name] ?? "missing") vs \(expected)")
            }
        }
    }

    // MARK: - Helpers

    static func rgba(_ color: NSColor, in name: NSAppearance.Name) -> [Double] {
        var result: [Double] = []
        NSAppearance(named: name)!.performAsCurrentDrawingAppearance {
            let c = color.usingColorSpace(.sRGB)!
            result = [c.redComponent * 255, c.greenComponent * 255, c.blueComponent * 255, c.alphaComponent].map(Double.init)
        }
        return result
    }

    static func parse(_ css: String) -> [Double]? {
        if css.hasPrefix("#"), let value = Int(css.dropFirst(), radix: 16) {
            return [Double((value >> 16) & 0xFF), Double((value >> 8) & 0xFF), Double(value & 0xFF), 1]
        }
        guard css.hasPrefix("rgba(") else { return nil }
        let parts = css.dropFirst(5).dropLast().split(separator: ",").compactMap { Double($0.trimmingCharacters(in: .whitespaces)) }
        return parts.count == 4 ? parts : nil
    }

    static func close(_ a: [Double], _ b: [Double]) -> Bool {
        zip(a.prefix(3), b.prefix(3)).allSatisfy { abs($0 - $1) < 1.5 } && abs(a[3] - b[3]) < 0.01
    }
}

/// The room's column rules: what a drag may set, what the window leaves the editor, and what
/// Read borrows.
@Suite struct RoomColumnLayoutTests {
    typealias L = RoomColumnLayout

    @Test func defaultsAtTheDesignWidth() {
        // 1512 wide: 1512 − 2 × 8 outer − 2 × 8 between = 1480 for the columns.
        let widths = L.resolve(available: 1480, statement: L.statementDefault, interviewer: L.interviewerDefault, reading: false)
        #expect(widths == .init(statement: 420, editor: 744, interviewer: 316))
    }

    @Test func theSidePanelCanBeDraggedWiderBesideAWideStatement() {
        // The statement at its widest, or widened to read, used to leave the side panel no room to grow: 1480 − 760 − 480 = 240.
        let limit = L.sideDragLimit(available: 1480, showsStatement: true, sideLowest: L.interviewerFullMin)
        #expect(limit == L.interviewerMax)
        let widths = L.resolve(available: 1480, statement: 760, interviewer: limit, reading: true)
        #expect(widths.interviewer == L.interviewerMax, "the statement gives way")
        #expect(widths.editor == L.editorMin && widths.statement == 1480 - L.interviewerMax - L.editorMin)
        // A window too narrow for anything more keeps the panel where it can be.
        #expect(L.sideDragLimit(available: 900, showsStatement: true, sideLowest: L.interviewerFullMin) == L.interviewerFullMin)
    }

    @Test func readWidensTheStatementAndGivesItBack() {
        let reading = L.resolve(available: 1480, statement: 420, interviewer: 316, reading: true)
        // Half the room would be 740; the editor keeps its minimum.
        #expect(reading.statement == 1480 - 316 - L.editorMin)
        #expect(reading.editor == L.editorMin)
        // In a wider window Read takes half.
        #expect(L.resolve(available: 1880, statement: 420, interviewer: 316, reading: true).statement == 860)
        // Never narrows a statement already wider than the reading width.
        #expect(L.resolve(available: 1880, statement: 760, interviewer: 316, reading: true).statement == 860)
        #expect(L.resolve(available: 1480, statement: 600, interviewer: 316, reading: true).statement == 684)
        #expect(L.resolve(available: 1480, statement: 420, interviewer: 316, reading: false).statement == 420)
    }

    @Test func theEditorKeepsItsMinimumInTheSmallestWindow() {
        // The window's minimum is 1100 wide.
        let widths = L.resolve(available: 1100 - 32, statement: 760, interviewer: 440, reading: false)
        #expect(widths.editor == L.editorMin)
        #expect(widths.statement + widths.interviewer + widths.editor == 1068)
        let reading = L.resolve(available: 1068, statement: 420, interviewer: 316, reading: true)
        #expect(reading.editor == L.editorMin)
    }

    @Test func hiddenColumnsTakeNothing() {
        let widths = L.resolve(available: 1000, statement: nil, interviewer: nil, reading: true)
        #expect(widths == .init(statement: 0, editor: 1000, interviewer: 0))
    }

    @Test func theInterviewerSettlesOnTheStripOrTheFullPanel() {
        #expect(L.settleInterviewer(90) == L.stripWidth)
        #expect(L.settleInterviewer(150) == L.stripWidth)
        #expect(L.settleInterviewer(200) == L.interviewerFullMin)
        #expect(L.settleInterviewer(300) == 300)
        #expect(L.settleInterviewer(900) == L.interviewerMax)
        #expect(L.isStrip(L.stripWidth) && !L.isStrip(L.interviewerFullMin))
    }

    // The Codebase room's designs (21 Nov): the brief 380 on the left in With AI, the assistant on the right.

    @Test func aWithAIRoomSplitsAsTheDesignsDo() {
        let lowest = L.squeezeLowest(wanted: L.interviewerDefault, canBeStrip: true)
        // F1 at 1512: 1512 − 2 × 8 outer − 2 × 8 between = 1480.
        let wide = L.resolve(available: 1480, statement: L.codebaseStatementDefault, interviewer: L.interviewerDefault, reading: false,
                             interviewerLowest: lowest)
        #expect(wide == .init(statement: 380, editor: 784, interviewer: 316))
        // The smallest window, 1100: 1068 for the columns.
        let narrow = L.resolve(available: 1068, statement: L.codebaseStatementDefault, interviewer: L.interviewerDefault, reading: false,
                               interviewerLowest: lowest)
        #expect(narrow == .init(statement: 280, editor: 480, interviewer: 308))
    }

    @Test func onlyADragBelow176MakesTheAssistantAStrip() {
        #expect(L.settleInterviewer(175) == L.stripWidth)
        #expect(L.settleInterviewer(176) == L.interviewerFullMin)
        // A narrow window squeezes a full panel to the full panel's minimum and no further.
        let squeezed = L.resolve(available: 1000, statement: L.codebaseStatementDefault, interviewer: L.interviewerDefault, reading: false,
                                 interviewerLowest: L.squeezeLowest(wanted: L.interviewerDefault, canBeStrip: true))
        #expect(squeezed == .init(statement: 280, editor: 480, interviewer: L.interviewerFullMin))
        #expect(!L.isStrip(squeezed.interviewer))
        // A panel without a strip never gets one.
        #expect(L.squeezeLowest(wanted: L.stripWidth, canBeStrip: false) == L.interviewerFullMin)
    }

    @Test func theEditorTakesTheRoomBesideTheStripOrWithoutTheAssistant() {
        // F3: the brief hidden, the strip: 1512 − 2 × 8 outer − 8 between = 1488.
        let strip = L.resolve(available: 1488, statement: nil, interviewer: L.stripWidth, reading: false,
                              interviewerLowest: L.squeezeLowest(wanted: L.stripWidth, canBeStrip: true))
        #expect(strip == .init(statement: 0, editor: 1376, interviewer: L.stripWidth))
        #expect(L.isStrip(strip.interviewer))
        // F2: the assistant hidden, the brief shown.
        #expect(L.resolve(available: 1488, statement: L.codebaseStatementDefault, interviewer: nil, reading: false).editor == 1108)
    }

    @Test func theFileTreeStepsAsideBeforeTheCodeDropsBelow560() {
        #expect(!L.hidesFileTree(paneWidth: 784), "F1: 607 of code beside the tree")
        #expect(L.hidesFileTree(paneWidth: 480), "the smallest window")
        #expect(!L.hidesFileTree(paneWidth: 737) && L.hidesFileTree(paneWidth: 736))
        #expect(!L.hidesFileTree(paneWidth: 0), "not measured yet")
        #expect(!L.hidesFileTree(paneWidth: 777, treeWidth: L.appFileTreeWidth) && L.hidesFileTree(paneWidth: 776, treeWidth: L.appFileTreeWidth),
                "an app task's wider tree")
    }

    @Test func theFileTreeKeepsTheWidthItWasDraggedToWithinWhatThePaneAllows() {
        // Never dragged: the tree's own width, a project's or an app task's, whatever the pane.
        #expect(L.fileTreeWidthWanted(stored: nil, isApp: false, paneWidth: 900) == L.fileTreeWidth)
        #expect(L.fileTreeWidthWanted(stored: 0, isApp: true, paneWidth: 0) == L.appFileTreeWidth)
        // Dragged: kept, between the tree's least and most.
        #expect(L.fileTreeWidthWanted(stored: 250, isApp: false, paneWidth: 1200) == 250)
        #expect(L.fileTreeWidthWanted(stored: 50, isApp: false, paneWidth: 1200) == L.fileTreeMin)
        #expect(L.fileTreeWidthWanted(stored: 900, isApp: true, paneWidth: 1200) == L.fileTreeMax)
        // The code keeps its 560 beside it: a pane of 900 lets the tree be 339, so the tree doesn't step aside because of the drag.
        #expect(L.fileTreeDragLimit(paneWidth: 900) == 339)
        #expect(L.fileTreeWidthWanted(stored: 400, isApp: false, paneWidth: 900) == 339)
        #expect(!L.hidesFileTree(paneWidth: 900, treeWidth: L.fileTreeDragLimit(paneWidth: 900)))
        // A pane too narrow for any tree beside the code still gives the least; one not measured yet gives the most.
        #expect(L.fileTreeDragLimit(paneWidth: 600) == L.fileTreeMin)
        #expect(L.fileTreeDragLimit(paneWidth: 0) == L.fileTreeMax)
        #expect(PracticeDefaults.fileTreeWidthKey != PracticeDefaults.appFileTreeWidthKey)
    }

    @Test func aStripRemembersTheWidthToOpenAt() {
        #expect(RoomDefaults.openWidthKey(for: RoomDefaults.assistantWidthKey) == "room.assistantWidth.open")
        #expect(RoomDefaults.codebasePanelWidthKey != RoomDefaults.assistantWidthKey, "a stored strip never squeezes On your own's panels")
    }
}

@Suite struct SQLStatementTests {
    static let schema = "CREATE TABLE orders (\n  id INTEGER PRIMARY KEY,\n  note TEXT -- free <text>\n);"
    static let task = SQLTask(schema: schema, columns: ["id"], ordered: false, tables: [
        SQLSchemaTable(name: "orders", columns: [
            .init(name: "id", type: "INTEGER", constraints: "PRIMARY KEY"), .init(name: "note", type: "TEXT", note: "free <text>"),
        ]),
    ])

    static func content(markdown: String = "Prose.\n\n" + SQLTask.tablesBlock(schema: schema) + "\n\n## Output\n\nOne column.", examples: [Example] = []) -> StatementContent {
        StatementContent(markdown: markdown, examples: examples, sql: task)
    }

    @Test func theSchemaIsDrawnAsTablesInItsPlaceWithTheDefinitionsBehindAClick() {
        let body = StatementHTML.body(Self.content())
        #expect(body.contains("<div class=\"sql-name\">orders</div>"))
        #expect(body.contains("<th>Constraints</th>") && body.contains("<td class=\"dim\">PRIMARY KEY</td>"))
        #expect(body.contains("<th>Notes</th>") && body.contains("free &lt;text&gt;"))
        #expect(body.contains("<details class=\"definitions\"><summary>Show as SQL</summary>"))
        // In the statement's order: the prose, the tables, the output.
        let at = { (s: String) in body.range(of: s)!.lowerBound }
        #expect(at("Prose.") < at("sql-name") && at("sql-name") < at("One column."))
        #expect(body.components(separatedBy: "CREATE").count == 2, "the definitions appear once")
    }

    @Test func aColumnNoTableNeedsIsLeftOut() {
        var task = Self.task
        task.tables = [SQLSchemaTable(name: "orders", columns: [.init(name: "id", type: "INTEGER")])]
        let body = StatementHTML.body(StatementContent(markdown: SQLTask.tablesBlock(schema: Self.schema), sql: task))
        #expect(!body.contains("Constraints") && !body.contains("Notes"))
    }

    @Test func withoutTablesTheDefinitionsStayInColour() {
        var task = Self.task
        task.tables = nil
        let body = StatementHTML.body(StatementContent(markdown: SQLTask.tablesBlock(schema: Self.schema), sql: task))
        #expect(body.contains("<code class=\"language-sql\"><span class=\"tok-k\">CREATE</span>"))
        #expect(!body.contains("sql-name"))
    }

    @Test func anExampleIsDrawnAsTables() {
        let input = SQLRows(name: "orders", columns: ["id", "note"], rows: [[.int(1), .null], [.int(20), .string("<b>")]])
        let result = SQLRows(columns: ["total"], rows: [[.double(2)]])
        let body = StatementHTML.body(Self.content(examples: [Example(input: "text", output: "text", explanation: "Because `x`.", inputTables: [input], outputTable: result)]))
        #expect(body.contains("<div class=\"io-head\">Input</div>") && body.contains("<div class=\"io-head\">Output</div>"))
        #expect(body.contains("<th class=\"right\">id</th>") && body.contains("<td class=\"right\">20</td>"))
        #expect(body.contains("<td class=\"null\">NULL</td>"))
        #expect(body.contains("&lt;b&gt;") && !body.contains("<b>"))
        #expect(body.contains("sql-table result") && body.contains("<td class=\"right\">2.0</td>"))
        #expect(body.contains("<code>x</code>"))
        #expect(!body.contains("class=\"io\""), "not the text form")
    }

    @Test func anEmptyResultSaysSo() {
        let html = SQLStatementHTML.rows(SQLRows(columns: ["a", "b"], rows: []), kind: " result")
        #expect(html.contains("<td class=\"none\" colspan=\"2\">no rows</td>"))
    }

    @Test func aDSAExampleIsUnchanged() {
        let body = StatementHTML.body(StatementContent(markdown: "x", examples: [Example(input: "nums = [1]", output: "1")]))
        #expect(body.contains("class=\"io\"") && !body.contains("sql-table"))
    }

    @Test func sqlIsColouredAndEscaped() {
        let html = SQLStatementHTML.highlighted("select a, 'it''s <b>', \"order\", 2.5 from t -- why <not>\nwhere a is null")
        #expect(html.contains("<span class=\"tok-k\">select</span>"))
        #expect(html.contains("<span class=\"tok-s\">'it''s &lt;b&gt;'</span>"))
        #expect(html.contains("\"order\"") && !html.contains("<span class=\"tok-k\">order"))
        #expect(html.contains("<span class=\"tok-n\">2.5</span>"))
        #expect(html.contains("<span class=\"tok-c\">-- why &lt;not&gt;</span>"))
        #expect(html.contains("<span class=\"tok-k\">null</span>"))
        #expect(html.contains("<span class=\"tok-t\">INTEGER</span>") == false)
        #expect(SQLStatementHTML.highlighted("a INTEGER").contains("<span class=\"tok-t\">INTEGER</span>"))
        // An unclosed string ends with the text, and nothing is lost.
        #expect(SQLStatementHTML.highlighted("'open").contains("'open"))
    }

    @Test func aSQLCodeBlockInMarkdownIsColouredAndOthersArent() {
        #expect(MarkdownHTML.render("```sql\nSELECT 1\n```").contains("<span class=\"tok-k\">SELECT</span>"))
        #expect(!MarkdownHTML.render("```python\nSELECT 1\n```").contains("tok-k"))
    }
}
