import SwiftUI

extension Metrics {
    /// A column of rows is at least this wide: a name, what it says and room between them. Low enough that the default window, with
    /// 1,224 points of content, has two.
    static let rowColumnMinimum: CGFloat = 590
    static let rowColumnGap: CGFloat = 24
    /// From this much content a form or a document has room for two columns side by side. The default window has it.
    static let twoColumnWidth: CGFloat = 1200
}

extension ProposedViewSize {
    /// The width offered, when there is a real one. To see how flexible a child is, a stack offers it infinity.
    var finiteWidth: CGFloat? { width.flatMap { $0.isFinite ? $0 : nil } }
}

/// How many columns a width holds. Pure, so the rule is tested without a window.
enum PageColumns {
    static func count(width: CGFloat, minimum: CGFloat, spacing: CGFloat, maxColumns: Int? = nil) -> Int {
        guard width.isFinite else { return 1 }
        let fits = Swift.max(1, Int((width + spacing) / (minimum + spacing)))
        return maxColumns.map { Swift.min(fits, Swift.max(1, $0)) } ?? fits
    }

    /// Each column's width when `count` of them share `width`.
    static func columnWidth(width: CGFloat, count: Int, spacing: CGFloat) -> CGFloat {
        Swift.max(0, (width - spacing * CGFloat(count - 1)) / CGFloat(count))
    }
}

/// What a table does with width past what it needs. Short columns (difficulty, last asked, a row's state) keep theirs. A name is short
/// next to a wide window and a row can name only three companies, so no column can fill a wide row, and whichever took the width would be a hole.
/// Up to a point the blank is shared out, most of it to the companies. Past it the questions go side by side.
enum TableColumns {
    /// A question side by side with another has at least this: a whole name, a difficulty, companies and a date.
    static let columnMinimum: CGFloat = 720
    static let columnGap: CGFloat = 32

    /// How many questions go side by side in a row this wide: always one, across the page's whole width, since 11 Nov.
    static func columns(rowWidth: CGFloat) -> Int { 1 }

    /// The width of one question's place in a row this wide: all of it.
    static func cell(rowWidth: CGFloat) -> CGFloat { rowWidth }

    /// The row width up to which a table's columns are as they always were.
    static let comfortable: CGFloat = 1000
    /// Of the width past that, what the companies take in a table with a column after them. The name takes the rest.
    static let companiesShare: CGFloat = 0.7
    /// The same in a list, whose rows end in the companies: blank there has nothing after it, so they can take more.
    static let listCompaniesShare: CGFloat = 0.85

    static func companies(base: CGFloat, rowWidth: CGFloat) -> CGFloat {
        base + Swift.max(0, rowWidth - comfortable) * companiesShare
    }

    /// A list's rows, which have no room to give below a comfortable width.
    static func listCompanies(rowWidth: CGFloat) -> CGFloat {
        220 + Swift.max(0, rowWidth - comfortable) * listCompaniesShare
    }
}

/// Rows in as many columns as the width holds, keeping the look of one list. Lazy, so a long list costs what it shows.
/// Never inside a lazy stack: a lazy grid there can take its whole height and draw none of its rows.
struct RowGrid<Item, ID: Hashable, Row: View>: View {
    enum Rule {
        /// A hairline over each row after the first line of them, in by this much, and at its right end by `trailing` if that is given.
        case between(inset: CGFloat, trailing: CGFloat? = nil)
        /// A hairline under every row.
        case below
        case none
    }

    let items: [Item]
    let id: KeyPath<Item, ID>
    var rule: Rule = .between(inset: 14)
    var rowSpacing: CGFloat = 0
    var minimum: CGFloat = Metrics.rowColumnMinimum
    var spacing: CGFloat = Metrics.rowColumnGap
    /// A line down the middle of the gap between columns, for a grid with no gap, whose rows would otherwise read across into the next column's.
    var columnRule = false
    /// Off, columns line up with those of the grids around it however few rows this one has. On, what there is fills the width.
    var fillsWidth = false
    /// At most this many columns, however wide the page. One makes a single list at every width.
    var maxColumns: Int?
    @ViewBuilder let row: (Item) -> Row
    @State private var width: CGFloat = 0

    var body: some View {
        let fits = PageColumns.count(width: width, minimum: minimum, spacing: spacing, maxColumns: maxColumns)
        let count = fillsWidth ? Swift.max(1, Swift.min(fits, items.count)) : fits
        LazyVGrid(columns: Array(repeating: GridItem(.flexible(), spacing: spacing, alignment: .top), count: count), spacing: rowSpacing) {
            ForEach(items.indices, id: \.self) { index in
                VStack(spacing: 0) {
                    if case .between(let inset, let trailing) = rule, index >= count {
                        Hairline().padding(.leading, inset).padding(.trailing, trailing ?? inset)
                    }
                    row(items[index])
                    if case .below = rule { Hairline() }
                }
                .id(items[index][keyPath: id])
            }
        }
        .frame(maxWidth: .infinity)
        .overlay {
            if columnRule, count > 1 {
                HStack(spacing: 0) {
                    ForEach(0..<count, id: \.self) { column in
                        Color.clear.overlay(alignment: .leading) { if column > 0 { Hairline(vertical: true) } }
                    }
                }
                .allowsHitTesting(false)
            }
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
    }
}

/// Views in rows of equal columns, all laid out at once: for a few views inside a lazy stack, where a lazy grid can draw nothing, and for rows
/// of different heights, whose length a lazy grid would have to guess.
/// Fixed, `count` columns; adaptive, as many as fit at `minimum` wide, as `GridItem.adaptive` has.
struct ColumnGrid: Layout {
    enum Columns {
        case fixed(Int)
        case adaptive(minimum: CGFloat)
    }

    var columns: Columns
    var spacing: CGFloat
    var rowSpacing: CGFloat
    /// Where a view sits in its cell when it is smaller than the cell.
    var alignment: Alignment = .topLeading

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.finiteWidth ?? 0
        return CGSize(width: width, height: arrange(width: width, subviews: subviews).height)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        let placed = arrange(width: bounds.width, subviews: subviews)
        for (subview, cell) in zip(subviews, placed.cells) {
            let size = subview.sizeThatFits(ProposedViewSize(width: cell.width, height: nil))
            let x = cell.minX + (cell.width - Swift.min(size.width, cell.width)) * Self.share(alignment.horizontal)
            let y = cell.minY + (cell.height - size.height) * Self.share(alignment.vertical)
            subview.place(at: CGPoint(x: bounds.minX + x, y: bounds.minY + y), proposal: ProposedViewSize(width: cell.width, height: nil))
        }
    }

    private func count(width: CGFloat) -> Int {
        switch columns {
        case .fixed(let count): Swift.max(1, count)
        case .adaptive(let minimum): PageColumns.count(width: width, minimum: minimum, spacing: spacing)
        }
    }

    private func arrange(width: CGFloat, subviews: Subviews) -> (cells: [CGRect], height: CGFloat) {
        let count = count(width: width)
        let column = PageColumns.columnWidth(width: width, count: count, spacing: spacing)
        var cells: [CGRect] = []
        var y: CGFloat = 0
        for start in stride(from: 0, to: subviews.count, by: count) {
            let row = start..<Swift.min(start + count, subviews.count)
            let height = row.map { subviews[$0].sizeThatFits(ProposedViewSize(width: column, height: nil)).height }.max() ?? 0
            for (place, _) in row.enumerated() {
                cells.append(CGRect(x: CGFloat(place) * (column + spacing), y: y, width: column, height: height))
            }
            y += height + rowSpacing
        }
        return (cells, Swift.max(0, y - rowSpacing))
    }

    private static func share(_ alignment: HorizontalAlignment) -> CGFloat {
        alignment == .center ? 0.5 : alignment == .trailing ? 1 : 0
    }

    private static func share(_ alignment: VerticalAlignment) -> CGFloat {
        alignment == .center ? 0.5 : alignment == .bottom ? 1 : 0
    }
}

/// Views side by side, each an equal share of the width whatever it holds, so `count` places line up from one row to the next however few are filled.
struct EqualColumns: Layout {
    var count: Int
    var spacing: CGFloat

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.finiteWidth ?? 0
        let column = PageColumns.columnWidth(width: width, count: count, spacing: spacing)
        return CGSize(width: width, height: subviews.map { $0.sizeThatFits(ProposedViewSize(width: column, height: nil)).height }.max() ?? 0)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        let column = PageColumns.columnWidth(width: bounds.width, count: count, spacing: spacing)
        for (index, subview) in subviews.enumerated() {
            subview.place(at: CGPoint(x: bounds.minX + CGFloat(index) * (column + spacing), y: bounds.minY), proposal: ProposedViewSize(width: column, height: bounds.height))
        }
    }
}

/// Blocks of different heights in as many columns as the width holds, each in the next column in turn, so blocks keep their order
/// across and down and one that grows sends no other to a different column. Works its columns out from the width it is offered, so
/// there is nothing to measure first and nothing moves after the first frame. A block marked `keepsWithPrevious()` goes under the one
/// before it, in its column, and takes no turn: blocks that are read as one stay in one column.
struct PageMasonry: Layout {
    var minimum: CGFloat
    var spacing: CGFloat = 26
    var maxColumns: Int?
    /// However wide a column could be, it stops here: running text in it keeps a comfortable length.
    var columnMaximum: CGFloat?

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.finiteWidth ?? minimum
        let placed = arrange(width: width, subviews: subviews)
        return CGSize(width: width, height: placed.height)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        let placed = arrange(width: bounds.width, subviews: subviews)
        for (subview, frame) in zip(subviews, placed.frames) {
            subview.place(at: CGPoint(x: bounds.minX + frame.minX, y: bounds.minY + frame.minY), proposal: ProposedViewSize(frame.size))
        }
    }

    private func arrange(width: CGFloat, subviews: Subviews) -> (frames: [CGRect], height: CGFloat) {
        // Never more columns than blocks that take a turn, so what there is fills the width.
        let turns = subviews.filter { !$0[KeepsWithPrevious.self] }.count
        let count = Swift.max(1, Swift.min(turns, PageColumns.count(width: width, minimum: minimum, spacing: spacing, maxColumns: maxColumns)))
        var column = PageColumns.columnWidth(width: width, count: count, spacing: spacing)
        if let columnMaximum { column = Swift.min(column, columnMaximum) }
        var heights = Array(repeating: CGFloat(0), count: count)
        var frames: [CGRect] = []
        var placed = 0
        var last: Int?
        for subview in subviews {
            let size = subview.sizeThatFits(ProposedViewSize(width: column, height: nil))
            // Something with nothing to show doesn't take a place or a gap.
            guard size.height > 0 else {
                frames.append(.zero)
                continue
            }
            let turn: Int
            if subview[KeepsWithPrevious.self], let last {
                turn = last
            } else {
                turn = placed % count
                placed += 1
            }
            last = turn
            let y = heights[turn] > 0 ? heights[turn] + spacing : 0
            frames.append(CGRect(x: CGFloat(turn) * (column + spacing), y: y, width: column, height: size.height))
            heights[turn] = y + size.height
        }
        return (frames, heights.max() ?? 0)
    }
}

/// Views one under the other, or in two columns with those marked `inSecondColumn()` on the right. The same views either way, so
/// crossing the width keeps what they hold: the caret in a field, a row left open, what they have loaded.
struct OneOrTwoColumns: Layout {
    var isTwoColumns: Bool
    var gap: CGFloat
    var spacing: CGFloat = 0

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.finiteWidth ?? Metrics.readingWidth
        return CGSize(width: width, height: arrange(width: width, subviews: subviews).height)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        let placed = arrange(width: bounds.width, subviews: subviews)
        for (subview, frame) in zip(subviews, placed.frames) {
            subview.place(at: CGPoint(x: bounds.minX + frame.minX, y: bounds.minY + frame.minY), proposal: ProposedViewSize(frame.size))
        }
    }

    private func arrange(width: CGFloat, subviews: Subviews) -> (frames: [CGRect], height: CGFloat) {
        let column = isTwoColumns ? PageColumns.columnWidth(width: width, count: 2, spacing: gap) : width
        var heights: [CGFloat] = [0, 0]
        var frames: [CGRect] = []
        for subview in subviews {
            let size = subview.sizeThatFits(ProposedViewSize(width: column, height: nil))
            // Something with nothing to show doesn't take a gap.
            guard size.height > 0 else {
                frames.append(.zero)
                continue
            }
            let side = isTwoColumns && subview[InSecondColumn.self] ? 1 : 0
            let y = heights[side] > 0 ? heights[side] + spacing : 0
            frames.append(CGRect(x: CGFloat(side) * (column + gap), y: y, width: column, height: size.height))
            heights[side] = y + size.height
        }
        return (frames, heights.max() ?? 0)
    }
}

private struct KeepsWithPrevious: LayoutValueKey {
    static let defaultValue = false
}

extension View {
    /// In a `PageMasonry`: under the block before it, in the same column, taking no turn.
    func keepsWithPrevious(_ keeps: Bool = true) -> some View { layoutValue(key: KeepsWithPrevious.self, value: keeps) }
}

private struct InSecondColumn: LayoutValueKey {
    static let defaultValue = false
}

extension View {
    /// In a `OneOrTwoColumns`: on the right when there are two.
    func inSecondColumn() -> some View { layoutValue(key: InSecondColumn.self, value: true) }
}
