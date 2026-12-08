import AppKit
import Observation
import OpenGrindCore
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

struct PageColumnsTests {
    @Test("Content width decides the columns of rows")
    func rowColumns() {
        let columns = { PageColumns.count(width: $0, minimum: Metrics.rowColumnMinimum, spacing: Metrics.rowColumnGap) }
        #expect(columns(812) == 1 && columns(1224) == 2 && columns(1712) == 2 && columns(2272) == 3)
        #expect(columns(0) == 1)
    }

    @Test("A width that isn't a number of points is one column")
    func infiniteWidth() {
        #expect(PageColumns.count(width: .infinity, minimum: 300, spacing: 20) == 1)
        #expect(PageColumns.count(width: .nan, minimum: 300, spacing: 20) == 1)
    }

    @Test("Companies is one column at every width")
    func companiesAreOneList() {
        for width: CGFloat in [812, 1224, 1712, 2272] {
            #expect(PageColumns.count(width: width, minimum: Metrics.rowColumnMinimum, spacing: Metrics.rowColumnGap, maxColumns: 1) == 1, "\(width)")
        }
        #expect(PageColumns.count(width: 2272, minimum: Metrics.rowColumnMinimum, spacing: Metrics.rowColumnGap) == 3, "other grids still add columns")
    }

    @Test("A question's second column comes when the page has room for the statement and a table beside it")
    func askedAtBesideTheStatement() {
        // A window's main column, inside its margins, with the rail at its own width.
        #expect(!QuestionColumns.showsAskedAtBeside(width: 944), "the default window")
        #expect(QuestionColumns.showsAskedAtBeside(width: 1432), "2000 wide")
    }

    @Test func aColumnLimitHolds() {
        #expect(PageColumns.count(width: 4000, minimum: 520, spacing: 26, maxColumns: 3) == 3)
        #expect(PageColumns.count(width: 300, minimum: 520, spacing: 26, maxColumns: 3) == 1)
    }

    @Test("Past a comfortable row a list's extra width goes mostly to the companies, so a name stays near its difficulty")
    func tableColumns() {
        #expect(TableColumns.listCompanies(rowWidth: 800) == 220)
        #expect(TableColumns.listCompanies(rowWidth: 1000) == 220)
        #expect(abs(TableColumns.listCompanies(rowWidth: 2000) - 1070) < 0.01)
    }

    @Test("A list keeps one question to a line across the page's whole width")
    func listsKeepOneToALine() {
        for width in [1224, 1712, 2272, 3000] as [CGFloat] {
            #expect(TableColumns.columns(rowWidth: width) == 1)
            #expect(TableColumns.cell(rowWidth: width) == width)
        }
    }
}

@MainActor @Observable private final class ColumnsFlag { var two = false }

@MainActor
struct PageLayoutTests {
    /// Measures each block's frame in the layout, offered `width`.
    private func frames(width: CGFloat, _ masonry: PageMasonry, heights: [CGFloat]) -> [CGRect] {
        final class Seen: @unchecked Sendable { var frames: [Int: CGRect] = [:] }
        let seen = Seen()
        let root = masonry {
            ForEach(heights.indices, id: \.self) { index in
                Color.clear.frame(height: heights[index])
                    .onGeometryChange(for: CGRect.self) { $0.frame(in: .global) } action: { seen.frames[index] = $0 }
            }
        }
        let hosted = Hosted(root.frame(width: width, alignment: .topLeading), width: width, height: 800)
        _ = hosted
        return heights.indices.compactMap { seen.frames[$0] }
    }

    @Test("Blocks keep their order across and down however tall they are, and a narrow width is one column")
    func masonryKeepsTheOrder() {
        let wide = frames(width: 1000, PageMasonry(minimum: 300, spacing: 20), heights: [100, 40, 300, 30, 20])
        #expect(wide.count == 5)
        #expect(Set(wide.map(\.minX)).count == 3, "three columns")
        // The fourth is under the first and the fifth under the second, whichever column is shortest.
        #expect(wide[3].minX == wide[0].minX && wide[3].minY == wide[0].maxY + 20)
        #expect(wide[4].minX == wide[1].minX && wide[4].minY == wide[1].maxY + 20)

        let narrow = frames(width: 400, PageMasonry(minimum: 300, spacing: 20), heights: [100, 40])
        #expect(Set(narrow.map(\.minX)).count == 1)
    }

    @Test("A block kept with the one before it goes under it in its column and takes no turn")
    func masonryKeepsWithPrevious() {
        final class Seen: @unchecked Sendable { var frames: [Int: CGRect] = [:] }
        let seen = Seen()
        let kept: Set<Int> = [1, 2]
        let root = PageMasonry(minimum: 300, spacing: 20) {
            ForEach(0..<5, id: \.self) { index in
                Color.clear.frame(height: 40)
                    .onGeometryChange(for: CGRect.self) { $0.frame(in: .global) } action: { seen.frames[index] = $0 }
                    .keepsWithPrevious(kept.contains(index))
            }
        }
        _ = Hosted(root.frame(width: 1000, alignment: .topLeading), width: 1000, height: 800)
        let frames = (0..<5).compactMap { seen.frames[$0] }
        #expect(frames.count == 5)
        // 0, 1 and 2 are one column; 3 and 4 take the next turns, and three blocks that take turns make three columns.
        #expect(frames[1].minX == frames[0].minX && frames[1].minY == frames[0].maxY + 20)
        #expect(frames[2].minX == frames[0].minX && frames[2].minY == frames[1].maxY + 20)
        #expect(frames[3].minY == frames[0].minY && frames[3].minX > frames[0].maxX)
        #expect(frames[4].minY == frames[0].minY && frames[4].minX > frames[3].maxX)
    }

    @Test("A column stops at its maximum, and more columns than blocks aren't kept")
    func masonryLimits() {
        let lone = frames(width: 1000, PageMasonry(minimum: 600, spacing: 20, columnMaximum: 820), heights: [50])
        #expect(lone.first?.width == 820)
        let both = frames(width: 2400, PageMasonry(minimum: 300, spacing: 20, maxColumns: 2, columnMaximum: 820), heights: [50, 50])
        #expect(both.map(\.width) == [820, 820])
        let capped = frames(width: 2000, PageMasonry(minimum: 300, spacing: 10, maxColumns: 2), heights: [50, 50])
        #expect(capped.map(\.width) == [995, 995])
        // Two blocks never leave a third column empty, however much room there is.
        let fewer = frames(width: 2000, PageMasonry(minimum: 300, spacing: 10), heights: [50, 50])
        #expect(fewer.map(\.width) == [995, 995])
    }

    @Test("A masonry beside something in a stack is offered infinity and comes through it")
    func masonryOfferedInfinity() {
        let root = HStack(alignment: .top, spacing: 10) {
            Color.clear.frame(width: 100, height: 20)
            PageMasonry(minimum: 300, spacing: 20) {
                Color.clear.frame(height: 40)
                Color.clear.frame(height: 40)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        }
        _ = Hosted(root, width: 1000, height: 200)
    }

    @Test("Equal columns line up however few places a row fills")
    func equalColumns() {
        final class Seen: @unchecked Sendable { var frames: [Int: CGRect] = [:] }
        let seen = Seen()
        let root = EqualColumns(count: 3, spacing: 20) {
            ForEach(0..<2, id: \.self) { index in
                Color.clear.frame(height: 30).onGeometryChange(for: CGRect.self) { $0.frame(in: .global) } action: { seen.frames[index] = $0 }
            }
        }
        _ = Hosted(root.frame(maxHeight: .infinity, alignment: .top), width: 640, height: 60)
        #expect(seen.frames[0]?.width == 200 && seen.frames[1]?.width == 200)
        #expect(seen.frames[1]?.minX == 220, "the third place stays empty, so the second is where it is on a full row")
    }

    @Test("A choice's name is whole however tight its row is")
    func choiceTrackIsNeverCut() {
        let roomy = ChoiceTrackProbe.measured(offered: 600)
        #expect(roomy > 120)
        #expect(ChoiceTrackProbe.measured(offered: 90) == roomy, "offered less than it needs, it stays the width it needs")
    }

    @Test("A Learn session's summary can be shown")
    func learnSummaryLaysOut() {
        let summary = LearnSummary(
            headline: "A headline.", pattern: .init(name: "Two pointers", explanation: "One from each end."), keyInsight: "The key.", howItWorks: "How it works.",
            mistakes: [], connections: ["Another problem."], nextSteps: [.init(kind: .practise, text: "Solve it again.", inDays: nil)], solutionCode: nil)
        let actions = ReportActions(backTitle: "History", back: {})
        _ = Hosted(LearnSummaryTop(summary: summary, actions: actions), width: 1400, height: 400)
        _ = Hosted(LearnSummaryBlocks(summary: summary, actions: actions, pins: []) { _ in }, width: 1400, height: 800)
    }

    @Test("Two columns put the marked views on the right, and one keeps the order they were written in")
    func oneOrTwoColumns() {
        func frames(two: Bool) -> [CGRect] {
            final class Seen: @unchecked Sendable { var frames: [Int: CGRect] = [:] }
            let seen = Seen()
            func block(_ index: Int, _ height: CGFloat) -> some View {
                Color.clear.frame(height: height).onGeometryChange(for: CGRect.self) { $0.frame(in: .global) } action: { seen.frames[index] = $0 }
            }
            let root = OneOrTwoColumns(isTwoColumns: two, gap: 40, spacing: 20) {
                block(0, 50)
                block(1, 200).inSecondColumn()
                block(2, 30)
            }
            let hosted = Hosted(root.frame(width: 1040, alignment: .topLeading), width: 1040, height: 500)
            _ = hosted
            return (0..<3).compactMap { seen.frames[$0] }
        }
        let two = frames(two: true)
        #expect(two.count == 3)
        #expect(two[0].width == 500 && two[1].minX == two[0].minX + 540 && two[1].minY == two[0].minY)
        #expect(two[2].minX == two[0].minX && two[2].minY == two[0].maxY + 20, "the third goes on down the left")
        let one = frames(two: false)
        #expect(one[0].width == 1040 && one[1].minY == one[0].maxY + 20 && one[2].minY == one[1].maxY + 20)
    }

    @Test("Crossing into two columns keeps the same views")
    func twoColumnsKeepIdentity() {
        final class Seen: @unchecked Sendable { var tokens = Set<UUID>() }
        struct Holder: View {
            let seen: Seen
            @State private var token = UUID()
            var body: some View {
                seen.tokens.insert(token)
                return Color.clear.frame(height: 20)
            }
        }
        struct Page: View {
            let flag: ColumnsFlag
            let seen: Seen
            var body: some View {
                OneOrTwoColumns(isTwoColumns: flag.two, gap: 40) {
                    Color.clear.frame(height: 20)
                    Holder(seen: seen).inSecondColumn()
                }
            }
        }
        let flag = ColumnsFlag()
        let seen = Seen()
        let hosted = Hosted(Page(flag: flag, seen: seen), width: 1000, height: 300)
        flag.two = true
        hosted.settle()
        flag.two = false
        hosted.settle()
        #expect(seen.tokens.count == 1, "a view made again would have lost what it held")
    }

    @Test("A rail block's control stays near its heading however wide the block is, and at the end of an ordinary rail")
    func railHeading() {
        final class Seen: @unchecked Sendable { var frame: CGRect? }
        func controlFrame(width: CGFloat) -> CGRect? {
            let seen = Seen()
            let root = RailHeading(title: "Your status") {
                Color.clear.frame(width: 40, height: 12).onGeometryChange(for: CGRect.self) { $0.frame(in: .global) } action: { seen.frame = $0 }
            }
            let hosted = Hosted(root.frame(maxWidth: .infinity, alignment: .leading), width: width, height: 60)
            _ = hosted
            return seen.frame
        }
        #expect((controlFrame(width: 200)?.maxX ?? 0) == 200, "at the far end of a narrow rail")
        #expect((controlFrame(width: 700)?.minX ?? .infinity) < 280, "beside its heading in a wide block")
    }

    @Test("A Settings card with the width to itself lays its rows across")
    func settingsRowsGoAcross() {
        final class Seen: @unchecked Sendable { var xs: [Int: CGFloat] = [:] }
        func columns(width: CGFloat) -> Int {
            let seen = Seen()
            let form = Form {
                Section("One") {
                    ForEach(0..<4, id: \.self) { index in
                        Text("Row \(index)").onGeometryChange(for: CGFloat.self) { $0.frame(in: .global).minX } action: { seen.xs[index] = $0 }
                    }
                }
            }
            .formStyle(OpenGrindFormStyle())
            let hosted = Hosted(form, width: width, height: 500)
            hosted.settle()
            return Set(seen.xs.values).count
        }
        #expect(columns(width: 700) == 1)
        #expect(columns(width: 1200) == 2)
    }

    @Test("A Settings card's rows laid across have a line between them")
    func settingsColumnsAreRuled() {
        struct Item: Identifiable { let id: Int }
        func hasLine(columnRule: Bool) -> Bool {
            let grid = RowGrid(items: [Item(id: 0), Item(id: 1)], id: \.id, rule: .none, minimum: 300, spacing: 0, columnRule: columnRule, fillsWidth: true) { _ in
                Color.clear.frame(height: 50)
            }
            let hosted = Hosted(grid.onPanel(), width: 800, height: 50)
            hosted.settle()
            guard let rep = hosted.view.bitmapImageRepForCachingDisplay(in: hosted.view.bounds) else { return false }
            hosted.view.cacheDisplay(in: hosted.view.bounds, to: rep)
            let scale = rep.pixelsWide / 800
            let colour = { (x: Int) in rep.colorAt(x: x * scale, y: rep.pixelsHigh / 2)?.usingColorSpace(.sRGB) }
            guard let page = colour(300), let middle = colour(400) else { return false }
            return abs(page.redComponent - middle.redComponent) + abs(page.greenComponent - middle.greenComponent) + abs(page.blueComponent - middle.blueComponent) > 0.02
        }
        #expect(hasLine(columnRule: true))
        #expect(!hasLine(columnRule: false))
    }

    @Test("A Settings card's rows never leave a column empty")
    func settingsRowsFillTheCard() {
        final class Seen: @unchecked Sendable { var width: CGFloat = 0 }
        let seen = Seen()
        let form = Form {
            Section("One") {
                Color.clear.frame(height: 20).onGeometryChange(for: CGFloat.self) { $0.size.width } action: { seen.width = $0 }
            }
        }
        .formStyle(OpenGrindFormStyle())
        let hosted = Hosted(form, width: 1500, height: 300)
        hosted.settle()
        #expect(seen.width == 1500 - 2 * Metrics.pageMargin - 32, "one row has the card to itself")
    }

    @Test("A long explanation in a report keeps its line length on a wide window")
    func optimalSolutionIsCapped() {
        let long = String(repeating: "A long explanation of how the solution works and why. ", count: 40)
        let solution = Report.OptimalSolution(name: "Set", idea: long, timeComplexity: "O(n)", spaceComplexity: "O(n)", explanation: long, code: "", comparedToCandidate: long)
        let hosted = Hosted(OptimalSolutionView(solution: solution).onPanel(), width: 2000, height: 800)
        #expect(hosted.linesDrawn(rightOf: Metrics.readingWidth + 4, stoppingShortBy: 0) == 0)
    }

    @Test("Rows take as many columns as the width holds")
    func rowGridColumns() {
        final class Seen: @unchecked Sendable { var xs: [Int: CGFloat] = [:] }
        struct Item: Identifiable { let id: Int }
        for (width, columns) in [(812.0, 1), (1224.0, 2), (1712.0, 2), (2272.0, 3)] as [(CGFloat, Int)] {
            let seen = Seen()
            let grid = RowGrid(items: (0..<6).map(Item.init), id: \.id) { item in
                Color.clear.frame(height: 30)
                    .onGeometryChange(for: CGFloat.self) { $0.frame(in: .global).minX } action: { seen.xs[item.id] = $0 }
            }
            let hosted = Hosted(grid, width: width, height: 400)
            hosted.settle()
            #expect(Set(seen.xs.values).count == columns, "\(width) wide")
        }
    }
}

/// A track on its own, for what it measures at a width.
@MainActor private struct ChoiceTrackProbe: View {
    @State private var choice = "Match the app"
    var body: some View { ChoiceTrack(options: ["Match the app", "Light", "Dark"], selection: $choice, title: { $0 }, compact: true) }

    static func measured(offered: CGFloat) -> CGFloat {
        NSHostingController(rootView: ChoiceTrackProbe()).sizeThatFits(in: CGSize(width: offered, height: 100)).width
    }
}

/// A post needs the app; these open its catalog.
@MainActor
@Suite("A post on a wide window", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct PostWidthTests {
    @Test("A one-round post's card stops at a reading width")
    func oneRoundIsCapped() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let long = String(repeating: "What they asked, how it went and what to do about it next time. ", count: 40)
        let post = Experience(id: 1, company: "acme", date: Date(), precision: "month", postedAt: Date(), rounds: [Experience.Round(position: 1, kind: "other", notes: long)])
        let hosted = Hosted(ExperienceDetail(app: app, experience: post).onPanel(), width: 2000, height: 700)
        #expect(hosted.linesDrawn(rightOf: Metrics.readingWidth + 8, stoppingShortBy: 0) < 100, "the rule and the actions, not a card")
    }
}

extension View {
    /// From the window's top left on a plain page, as a page sits.
    func onPanel() -> some View {
        frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading).background(Palette.panel)
    }
}

extension Hosted {
    /// How many lines of pixels hold anything but the page's background, from `x` to a little before the right edge.
    func linesDrawn(rightOf x: CGFloat, stoppingShortBy inset: CGFloat) -> Int {
        guard let rep = view.bitmapImageRepForCachingDisplay(in: view.bounds) else { return .max }
        view.cacheDisplay(in: view.bounds, to: rep)
        let scale = CGFloat(rep.pixelsWide) / view.bounds.width
        let (from, to) = (Int(x * scale), Int((view.bounds.width - inset) * scale))
        guard let background = rep.colorAt(x: from, y: rep.pixelsHigh - 4)?.usingColorSpace(.sRGB) else { return .max }
        func differs(_ a: NSColor, _ b: NSColor) -> Bool {
            abs(a.redComponent - b.redComponent) + abs(a.greenComponent - b.greenComponent) + abs(a.blueComponent - b.blueComponent) > 0.02
        }
        return (0..<rep.pixelsHigh).filter { y in
            stride(from: from, to: to, by: 7).contains { x in rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB).map { differs($0, background) } ?? false }
        }.count
    }
}
