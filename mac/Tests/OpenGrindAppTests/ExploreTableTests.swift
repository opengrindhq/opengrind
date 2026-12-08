import AppKit
import Foundation
import Testing
@testable import OpenGrindApp
@testable import OpenGrindSession

/// Explore keeps only ids for the whole list and rows near the screen, so memory stays flat
/// however far it scrolls.
@MainActor
@Suite("Explore table")
struct ExploreTableTests {
    static func row(_ rid: Int) -> CatalogRepository.ExploreRow {
        CatalogRepository.ExploreRow(
            id: "q-\(rid)", title: "Question \(rid)", difficulty: .medium, category: "dsa", topic: "arrays/x", answer: "code",
            status: .none, companies: "", lastOn: nil, modes: [.practice], catalogStatus: "verified", rid: rid, level: 2)
    }

    @Test func scrollingTenThousandRowsHoldsAFewBlocksAndReadsEachRowOnce() {
        let controller = ExploreTableController()
        var read = 0
        controller.load = { rids in
            read += rids.count
            return rids.map(Self.row)
        }
        controller.show(ids: Array(1...10_000), resetScroll: true)
        var most = 0
        for top in stride(from: 0, to: 10_000, by: 18) {
            let screen = top..<min(10_000, top + 18)
            for index in screen { #expect(controller.row(at: index)?.rid == index + 1) }
            controller.keepBlocks(around: screen)
            most = max(most, controller.blocksHeld)
        }
        #expect(most <= 5, "at most the block on screen and two either side")
        #expect(read == 10_000, "each row read once on the way down")
    }

    @Test func aNewListDropsTheOldRows() {
        let controller = ExploreTableController()
        controller.load = { $0.map(Self.row) }
        controller.show(ids: Array(1...500), resetScroll: true)
        _ = controller.row(at: 250)
        #expect(controller.blocksHeld == 1)
        controller.show(ids: [7, 3], resetScroll: false)
        #expect(controller.blocksHeld == 0)
        #expect(controller.row(at: 1)?.rid == 3)
        #expect(controller.row(at: 2) == nil)
    }

    @Test func monthsReadAsPeopleSayThem() throws {
        let now = try #require(Calendar(identifier: .gregorian).date(from: DateComponents(year: 2026, month: 11, day: 8)))
        #expect(ExploreText.month("2026-11", now: now) == "This month")
        #expect(ExploreText.month("2026-10", now: now) == "Last month")
        #expect(ExploreText.month("2026-05", now: now) == "6 months ago")
        #expect(ExploreText.month("2025-03", now: now) == "20 months ago", "in the one way the app says it")
        #expect(ExploreText.month(nil, now: now) == nil)
    }

    @Test func aRowsTooltipIsOnlyWhatWasCut() {
        let room: ClosedRange<CGFloat> = 10...110
        #expect(ExploreLayout.tooltip([(text: "Short", width: 40, room: room)]) == nil)
        #expect(ExploreLayout.tooltip([(text: "A long title", width: 140, room: room), (text: "Acme", width: 30, room: room)]) == "A long title")
        #expect(ExploreLayout.tooltip([(text: "A long title", width: 140, room: room), (text: "Many companies", width: 130, room: room)]) == "A long title\nMany companies")
    }

    @Test func aCutSubjectOrTopicReadsWholeInTheTooltip() {
        let review = ExploreLayout(width: 575, kind: .cards, mixesSubjects: true)
        #expect(review.showsSubject)
        #expect(review.tooltip(title: "Short", companies: "", subject: "Statistics and Probability", topic: "") == "Statistics and Probability")
        #expect(review.tooltip(title: "Short", companies: "", subject: "Go", topic: "") == nil)
        #expect(ExploreLayout(width: 575, kind: .cards).tooltip(title: "Short", companies: "", subject: "Statistics and Probability", topic: "") == nil,
                "a subject that isn't drawn isn't in the tooltip")
        let stories = ExploreLayout(width: 540, kind: .stories)
        let topic = "Handling conflict with a senior colleague over a long-running project"
        #expect(stories.tooltip(title: "Short", companies: "", subject: "", topic: topic) == topic)
    }

    @Test func theColumnsRunTheTablesWidthAndWholeRowsFit() {
        let wide = ExploreLayout(width: 1900)
        #expect(wide.lastAsked.upperBound == 1900 - ExploreLayout.trailing - ExploreLayout.contentInset)
        #expect(ExploreLayout.wholeRows(in: 500) == 484)
        #expect(ExploreLayout.wholeRows(in: 10) == ExploreLayout.rowHeight)
    }

    @Test func extraWidthGoesToTheNameAndCompaniesAndShortColumnsKeepTheirs() {
        // A row no wider than a comfortable one is laid out as it always was.
        let ordinary = ExploreLayout(width: 1000)
        #expect(ordinary.companies.upperBound - ordinary.companies.lowerBound == 220)
        let wide = ExploreLayout(width: 2300)
        #expect(wide.level.upperBound - wide.level.lowerBound == ordinary.level.upperBound - ordinary.level.lowerBound)
        #expect(wide.lastAsked.upperBound - wide.lastAsked.lowerBound == 104)
        let span = wide.companies.upperBound - wide.companies.lowerBound
        #expect(span > 260)
        let name = wide.title.upperBound - wide.title.lowerBound
        #expect(name < 0.4 * wide.width && name > 500, "a name has room and doesn't end far from its details")
    }

    @Test func oneQuestionToALineAtEveryWidth() {
        for width in [900, 1266, 1754, 1950] as [CGFloat] {
            let grid = ExploreGrid(width: width)
            #expect(grid.columns == 1)
            #expect(grid.cell == ExploreLayout(width: width), "the row is the table's width at \(width)")
            #expect(grid.origin(of: 0) == 0)
        }
    }

    @Test func aSubjectsExtrasArriveOneAtATimeAsTheRowWidens() {
        let coding = ExploreLayout.Wide(category: "dsa")
        func shown(_ wide: ExploreLayout.Wide, _ width: CGFloat, kind: ExploreLayout.Kind = .questions) -> [ExploreLayout.Extra] {
            let layout = ExploreLayout(width: width, kind: kind, wide: wide)
            return [.topic, .asked, .trend].filter(layout.shows)
        }
        #expect(shown(coding, 1000).isEmpty)
        #expect(shown(coding, 1040) == [.topic])
        #expect(shown(coding, 1340) == [.topic, .asked])
        #expect(shown(coding, 1640) == [.topic, .asked, .trend])
        #expect(shown(ExploreLayout.Wide(category: "sql"), 1880) == [.topic], "SQL has almost no reports")
        #expect(shown(ExploreLayout.Wide(category: "build"), 1880) == [.asked], "nearly every Build question has every format")
        #expect(shown(ExploreLayout.Wide(category: "behavioural"), 1040, kind: .stories) == [.asked])
    }

    @Test func aWideRowsColumnsNeverOverlap() {
        func ordered(_ spans: [ClosedRange<CGFloat>], _ what: String) {
            for (left, right) in zip(spans, spans.dropFirst()) { #expect(left.upperBound <= right.lowerBound, "\(what): \(left) before \(right)") }
        }
        for width in [1040, 1340, 1640, 1950] as [CGFloat] {
            let code = ExploreLayout(width: width, wide: .init(category: "dsa"))
            ordered([code.title, code.lead, code.level, code.asked, code.trend, code.companies, code.lastAsked], "coding at \(width)")
            let build = ExploreLayout(width: width, wide: .init(category: "build"))
            ordered([build.title, build.level, build.asked, build.companies, build.lastAsked], "build at \(width)")
            let cards = ExploreLayout(width: width, kind: .cards, mixesSubjects: true, wide: .init(category: "fundamentals"))
            ordered([cards.title, cards.lead, cards.subject, cards.level, cards.asked, cards.progress], "cards at \(width)")
            let stories = ExploreLayout(width: width, kind: .stories, wide: .init(category: "behavioural"))
            ordered([stories.title, stories.topic, stories.asked, stories.progress], "stories at \(width)")
            #expect(code.title.upperBound - code.title.lowerBound > 200, "the name keeps room at \(width)")
        }
    }

    @Test func aWideRowsWordsAndMonths() {
        #expect(ExploreText.asked(times: 146, companies: 67) == "146× · 67 companies")
        #expect(ExploreText.asked(times: 1, companies: 1) == "1× · 1 company")
        #expect(ExploreText.asked(times: 0, companies: 0) == "—")
        let now = DateComponents(calendar: Calendar(identifier: .gregorian), timeZone: TimeZone(identifier: "UTC"), year: 2026, month: 11, day: 11).date!
        let counts = ExploreText.lastTwelve("2025-11:9,2025-12:4,2026-06:15,2026-11:2", now: now)
        #expect(counts == [4, 0, 0, 0, 0, 0, 15, 0, 0, 0, 0, 2], "December to November; a month 13 back is left out")
    }

    @Test func aLinesQuestionSitsInItsPlaceAtTheLinesHeight() {
        // A table makes a row view at no size and sizes it after it is configured.
        let view = ExploreRowView(frame: .zero)
        let grid = ExploreGrid(width: 1950)
        view.configure(rows: [Self.row(1)], grid: grid, hovered: nil, current: nil)
        view.frame = NSRect(x: 0, y: 0, width: 1950, height: ExploreLayout.rowHeight)
        let cells = view.subviews.compactMap { $0 as? ExploreCellView }.filter { !$0.isHidden }
        #expect(cells.map(\.frame.height) == [ExploreLayout.rowHeight])
        #expect(cells.map(\.frame.minX) == [grid.origin(of: 0)])
    }

    @Test @MainActor func aWideTableIsStillOneQuestionToALine() {
        let controller = ExploreTableController()
        controller.scroll.frame = NSRect(x: 0, y: 0, width: 2314, height: 400)
        controller.table.frame = NSRect(x: 0, y: 0, width: 2314, height: 400)
        var opened: [Int] = []
        controller.load = { $0.map { var row = ExploreTableTests.row($0); row.title = "Q\($0)"; return row } }
        controller.open = { opened.append($0.rid) }
        controller.show(ids: [1, 2, 3, 4, 5], resetScroll: true)
        #expect(controller.numberOfRows(in: controller.table) == 5)
        controller.rowClicked(3, event: nil)
        #expect(opened == [4])
    }

    @Test func aListRowNamesCompaniesAsExploreDoesAndAsManyAsFit() {
        let names = "Amazon, Google, Oracle"
        let widest = (names as NSString).size(withAttributes: [.font: NSFont.systemFont(ofSize: 11.5)]).width
        // The smallest window's list row has 220 pt for them: all three fit.
        #expect(TableColumns.listCompanies(rowWidth: 800) >= widest)
        #expect(ListItemRow.companies(names, room: TableColumns.listCompanies(rowWidth: 800)) == names, "the room is used: three names")
        #expect(ListItemRow.companies(names, room: widest - 4) == "Amazon, Google", "a narrower one keeps two, both whole")
    }

    @Test func aRowUnderASectionLeavesOutTheTopicItsHeadingSays() {
        #expect(!ListItemRow.showsTopic("Conflict with a colleague", under: ["Conflict with a colleague"]))
        #expect(!ListItemRow.showsTopic("Leadership", under: ["Behavioural", "leadership"]), "a heading above the section says it too")
        #expect(ListItemRow.showsTopic("Memory and pointers", under: ["C and C++"]), "a heading that names something else leaves the topic its say")
        #expect(ListItemRow.showsTopic("Memory and pointers", under: []), "a list with no sections keeps it: there it says something")
    }

    @Test func narrowWidthsDropTheLeastNeededColumnsFirst() {
        #expect(ExploreLayout(width: 1100).showsCompanies && ExploreLayout(width: 1100).showsLastAsked)
        #expect(ExploreLayout(width: 700).showsCompanies && !ExploreLayout(width: 700).showsLastAsked, "who asks it outlasts when it was last asked")
        #expect(!ExploreLayout(width: 520).showsCompanies && !ExploreLayout(width: 520).showsLastAsked)
        for width: CGFloat in [520, 700, 1100, 1600] {
            let layout = ExploreLayout(width: width)
            #expect(layout.title.upperBound <= layout.level.lowerBound, "the title never runs into the difficulty at \(width)")
            let last = layout.showsLastAsked ? layout.lastAsked : layout.showsCompanies ? layout.companies : layout.level
            #expect(last.upperBound == width - ExploreLayout.trailing - ExploreLayout.contentInset, "the last column is at the edge, with nothing after it, at \(width)")
            if layout.showsCompanies { #expect(layout.level.upperBound <= layout.companies.lowerBound) }
            #expect(layout.highlight.upperBound <= width - ExploreLayout.lane, "a lit row stops short of the scroll bar's lane at \(width)")
        }
    }

    @Test func aLitRowSpansItsRuleAndItsContentSitsInsideAsOnAList() {
        for width: CGFloat in [700, 1100, 1600] {
            let layout = ExploreLayout(width: width)
            #expect(layout.highlight == ExploreLayout.inset...(width - ExploreLayout.trailing), "the tint ends where the rule does at \(width)")
            #expect(layout.status.lowerBound - layout.highlight.lowerBound == 10, "the content is 10 pt inside, as a list row's")
        }
    }

    @Test func storiesShowTheirTopicAndCardsTheirDifficultyBesideWhereYouStand() {
        #expect(ExploreLayout.Kind(category: "behavioural") == .stories)
        #expect(ExploreLayout.Kind(category: "fundamentals") == .cards)
        #expect(ExploreLayout.Kind(category: "sql") == .questions)
        for width: CGFloat in [520, 700, 1100, 1600] {
            let layout = ExploreLayout(width: width, kind: .stories)
            #expect(!layout.showsCompanies && !layout.showsLastAsked)
            #expect(layout.showsTopic)
            #expect(layout.title.upperBound <= layout.topic.lowerBound, "the title never runs into the topic at \(width)")
            #expect(layout.topic.upperBound <= layout.progress.lowerBound)
            #expect(layout.progress.upperBound == width - ExploreLayout.trailing - ExploreLayout.contentInset)
        }
        #expect(!ExploreLayout(width: 480, kind: .stories).showsTopic, "narrow, the topic gives way first")
        // The column beside the cards names their subject, so a row of one subject's list has the difficulty and the mark instead.
        for width: CGFloat in [440, 520, 700, 1100, 1600] {
            let layout = ExploreLayout(width: width, kind: .cards)
            #expect(!layout.showsCompanies && !layout.showsLastAsked && !layout.showsTopic && !layout.showsSubject)
            #expect(layout.title.upperBound <= layout.level.lowerBound, "the title never runs into the difficulty at \(width)")
            #expect(layout.level.upperBound <= layout.progress.lowerBound)
            #expect(layout.progress.upperBound == width - ExploreLayout.trailing - ExploreLayout.contentInset)
        }
        #expect(!ExploreLayout(width: 1100).showsTopic, "code has a difficulty, not a topic column")
        #expect(ExploreText.statusFilters(.cards).map(ExploreText.statusFilter) == ["Any", "Not seen", "Didn't know", "Partly", "Knew it"])
        #expect(ExploreText.statusFilters(.stories).map(ExploreText.statusFilter) == ["Any", "Not written", "Written"])
    }

    @Test func theTableShowsWholeRowsAndKeepsItsLastRuleOffTheEdge() {
        let row = ExploreLayout.rowHeight
        #expect(ExploreLayout.tableHeight(in: row * 10 + ExploreLayout.footRoom) == row * 10)
        #expect(ExploreLayout.tableHeight(in: row * 10) == row * 9, "the last rule stays off the page's edge")
    }

    @Test @MainActor func leavingTheWindowEndsTheHover() {
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 600, height: 400), styleMask: [.titled], backing: .buffered, defer: false)
        let table = ExploreNSTable(frame: NSRect(x: 0, y: 0, width: 600, height: 400))
        window.contentView?.addSubview(table)
        table.hovered = 3
        NSCursor.pointingHand.set()
        table.removeFromSuperview()
        #expect(table.hovered == -1, "the row isn't lit when the table comes back")
        #expect(NSCursor.current == NSCursor.arrow, "no pointing hand is left over the page that opened")
    }

    @Test @MainActor func theScrollBarsLaneTakesNoClicks() {
        let table = ExploreNSTable(frame: NSRect(x: 0, y: 0, width: 600, height: 400))
        #expect(table.hitTest(NSPoint(x: 300, y: 20)) === table)
        #expect(table.hitTest(NSPoint(x: 600 - ExploreLayout.lane / 2, y: 20)) == nil, "a click beside the scroll bar opens no question")
    }
}
