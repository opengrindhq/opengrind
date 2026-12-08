import SwiftUI

/// A side panel's width: where it is kept, where it starts, and how far a drag may take it.
/// Pure, so the rules are tested without a window.
struct SidePanelWidth: Equatable {
    /// The UserDefaults key the width is kept under.
    let key: String
    /// The width before anyone drags, and after a double-click.
    let ideal: CGFloat
    let min: CGFloat
    let max: CGFloat
    /// What the other column keeps however wide the panel is dragged.
    let othersMin: CGFloat
    /// Past this the other column stops growing, and the panel takes the rest: a page of reading text with a rail beside it.
    var mainStopsAt: CGFloat? = nil

    /// The app's sidebar, on the window's base beside the panel.
    static let sidebar = SidePanelWidth(key: "layout.sidebarWidth", ideal: Metrics.sidebarWidth, min: 196, max: 340, othersMin: 640)
    /// Settings' pane list in the library's panel.
    static let settingsList = SidePanelWidth(key: "layout.settingsListWidth", ideal: 220, min: 184, max: 320, othersMin: 520)
    /// A question page's side panel (your status, its lists, variants, related). It has little to show, so it keeps its own width and the page beside it takes the window.
    static let questionSide = SidePanelWidth(key: "layout.questionSideWidth", ideal: 280, min: 220, max: 460, othersMin: 480)
    /// The same panel beside a page that is only reading text and has nothing else to put in the width. The main column stops at the reading width with its
    /// margins and the room the page has always kept beside the text, which is what it is at the default window, so that window is unchanged.
    static let questionSideOfReading = SidePanelWidth(key: questionSide.key, ideal: questionSide.ideal, min: questionSide.min, max: questionSide.max, othersMin: questionSide.othersMin,
                                                      mainStopsAt: Metrics.readingWidth + 2 * Metrics.pageMargin + 124)
    /// The interview feed's list of posts.
    static let feedList = SidePanelWidth(key: "layout.feedListWidth", ideal: 380, min: 300, max: 560, othersMin: 440)
    /// The share form's column of what is ready and what is missing.
    static let shareSide = SidePanelWidth(key: "layout.shareSideWidth", ideal: 360, min: 300, max: 520, othersMin: 520)
    /// A Fundamentals card beside the list it was opened from.
    static let cardPanel = SidePanelWidth(key: "layout.cardPanelWidth", ideal: 440, min: 360, max: 720, othersMin: 500)

    /// The same panel that may not go narrower than `content` (rounded up), so what it holds stays on one line. Never below the
    /// panel's own minimum floor of `floor`, never above its maximum; the width it starts at is at least that.
    func fitting(content: CGFloat, floor: CGFloat = 160) -> SidePanelWidth {
        let narrowest = Swift.min(max, Swift.max(floor, content.rounded(.up)))
        return SidePanelWidth(key: key, ideal: Swift.max(ideal, narrowest), min: narrowest, max: max, othersMin: othersMin, mainStopsAt: mainStopsAt)
    }

    /// The width to draw for `wanted` when both columns share `available` points: within the
    /// panel's bounds, and never so wide the other column drops below its own minimum. A window
    /// too narrow for both minimums keeps the panel's. Before the split is measured
    /// (`available` nil) only the panel's own bounds apply, so the first frame doesn't jump.
    func resolve(_ wanted: CGFloat, available: CGFloat?) -> CGFloat {
        let upper = available.map { Swift.max(min, Swift.min(max, $0 - othersMin)) } ?? max
        let clamped = Swift.min(Swift.max(wanted, min), upper)
        guard let mainStopsAt, let available else { return clamped }
        return Swift.max(clamped, available - mainStopsAt)
    }

    /// Whether what the main column stopped short of already takes the panel to its widest, so a drag would have nothing to change.
    func isFilling(available: CGFloat?) -> Bool {
        guard let mainStopsAt, let available else { return false }
        return available - mainStopsAt >= Swift.max(min, Swift.min(max, available - othersMin))
    }

    /// The width a drag reaches: `start` moved by `translation` (the pointer moves right for a
    /// leading panel to grow, left for a trailing one).
    func dragged(from start: CGFloat, by translation: CGFloat, edge: HorizontalEdge, available: CGFloat?) -> CGFloat {
        resolve(start + (edge == .leading ? translation : -translation), available: available)
    }
}

/// What lies between the two columns.
enum SplitDivider: Equatable {
    /// A hairline, inside a panel.
    case hairline
    /// Nothing: the side panel sits on the window's base and the panel's own edge divides them.
    case panelEdge
    /// Empty space this wide, as between a page's main column and its cards.
    case gap(CGFloat)

    /// How far the strip reaches into the side panel and into the main column from the edge
    /// between them (for a gap, from the side panel's edge across the gap). Over a hairline it
    /// is centred on the line and thin, so a scroll bar beside it keeps its lane; at a panel's
    /// edge it lies mostly over the empty base.
    var reach: (side: CGFloat, main: CGFloat) {
        switch self {
        case .hairline: (3, 4)
        case .panelEdge: (8, 2)
        case .gap(let width): (0, width)
        }
    }
}

/// A main column and a side panel the person can widen or narrow by dragging the edge between
/// them. The edge is a thin strip with the column-resize pointer; it lights up under the pointer
/// and while held, and a double-click puts the panel back to its own width. The width is kept
/// per panel (`SidePanelWidth.key`), follows the pointer frame by frame with no animation, and
/// is stored when the drag ends. Works as a full-height split and inside scrolling content.
struct ResizableSplit<Main: View, Side: View>: View {
    let width: SidePanelWidth
    /// Which side the panel is on.
    var edge: HorizontalEdge
    var divider: SplitDivider
    /// Off, the side panel and its edge are gone and the main column takes the width.
    var showsSide: Bool
    /// Off, the columns keep their places with nothing between them to see or drag: the page is showing one thing for now.
    var showsEdge: Bool
    /// The strip runs from this far below the split's top (the sidebar's starts under the
    /// window's toolbar row, where the traffic lights are).
    var stripTop: CGFloat
    var alignment: VerticalAlignment
    /// What the side panel is, for the strip's help: "the sidebar".
    let name: String
    @ViewBuilder let main: () -> Main
    @ViewBuilder let side: () -> Side

    @AppStorage private var stored: Double
    /// The width while the strip is held; stored when it is let go.
    @State private var live: CGFloat?
    @State private var dragStart: CGFloat?
    @State private var available: CGFloat?

    init(width: SidePanelWidth, edge: HorizontalEdge = .trailing, divider: SplitDivider = .hairline, showsSide: Bool = true, showsEdge: Bool = true,
         stripTop: CGFloat = 0, alignment: VerticalAlignment = .center, name: String,
         @ViewBuilder main: @escaping () -> Main, @ViewBuilder side: @escaping () -> Side) {
        self.width = width
        self.edge = edge
        self.divider = divider
        self.showsSide = showsSide
        self.showsEdge = showsEdge
        self.stripTop = stripTop
        self.alignment = alignment
        self.name = name
        self.main = main
        self.side = side
        _stored = AppStorage(wrappedValue: Double(width.ideal), width.key)
    }

    var body: some View {
        let wanted = live ?? CGFloat(stored)
        let shown = width.resolve(wanted, available: available)
        // Past where the main column stops there is nothing to drag, and the line stays between them.
        let draggable = showsEdge && !width.isFilling(available: available)
        HStack(alignment: alignment, spacing: 0) {
            if edge == .leading, showsSide {
                side()
                    .frame(width: shown)
                    .transition(.move(edge: .leading).combined(with: .opacity))
                if showsEdge { between }
            }
            // `minWidth: 0`: a page that can't get as narrow as it would like is cut by its panel
            // rather than pushing the split, and the sidebar with it, off the window.
            main()
                .frame(minWidth: 0, maxWidth: .infinity, maxHeight: .infinity, alignment: Alignment(horizontal: .center, vertical: alignment))
            if edge == .trailing, showsSide {
                if showsEdge { between }
                side()
                    .frame(width: shown)
                    .transition(.move(edge: .trailing).combined(with: .opacity))
            }
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { available = $0 }
        .overlay(alignment: edge == .leading ? .topLeading : .topTrailing) {
            if showsSide, draggable {
                SplitHandle(style: divider, help: "Drag to resize \(name) · double-click to reset") { translation in
                    let start = dragStart ?? shown
                    dragStart = start
                    live = width.dragged(from: start, by: translation, edge: edge, available: available)
                } ended: {
                    // A drag that moved nothing keeps what was there, not the width the window happens to give the panel now.
                    if let live, live != dragStart { stored = Double(live) }
                    live = nil
                    dragStart = nil
                } reset: {
                    withAnimation(.spring(duration: 0.35, bounce: 0.08)) { stored = Double(width.ideal) }
                }
                .padding(.top, stripTop)
                .offset(x: (edge == .leading ? 1 : -1) * (shown - divider.reach.side))
            }
        }
    }

    @ViewBuilder private var between: some View {
        switch divider {
        case .hairline: Hairline(vertical: true)
        case .panelEdge: EmptyView()
        case .gap(let gap): Color.clear.frame(width: gap, height: 1)
        }
    }
}

/// The strip on a divider: the column-resize pointer, a line that lights up under the pointer
/// and while held, a double-click to reset.
struct SplitHandle: View {
    let style: SplitDivider
    let help: String
    let changed: (CGFloat) -> Void
    let ended: () -> Void
    let reset: () -> Void
    @State private var hovering = false
    @State private var dragging = false

    var body: some View {
        Color.clear
            .frame(width: style.reach.side + style.reach.main)
            .frame(maxHeight: .infinity)
            .overlay {
                mark
                    .animation(.easeOut(duration: 0.15), value: hovering)
                    .animation(.easeOut(duration: 0.15), value: dragging)
            }
            .contentShape(Rectangle())
            .pointerStyle(.columnResize)
            .onHover { hovering = $0 }
            .onTapGesture(count: 2, perform: reset)
            .gesture(
                DragGesture(minimumDistance: 1, coordinateSpace: .global)
                    .onChanged { value in
                        if !dragging { dragging = true }
                        var transaction = Transaction()
                        transaction.disablesAnimations = true
                        withTransaction(transaction) { changed(value.translation.width) }
                    }
                    .onEnded { _ in
                        dragging = false
                        var transaction = Transaction()
                        transaction.disablesAnimations = true
                        withTransaction(transaction) { ended() }
                    }
            )
            .help(help)
            .accessibilityElement()
            .accessibilityLabel("Column divider")
            .accessibilityHint("Drag to resize. Double-click to reset the width.")
    }

    /// Inside a panel the hairline itself lights up; at a panel's edge or in a gap a short grip
    /// shows, as between the room's panels.
    @ViewBuilder private var mark: some View {
        let ink: AnyShapeStyle = dragging ? AnyShapeStyle(Palette.accent) : AnyShapeStyle(hovering ? Palette.label3 : .clear)
        switch style {
        case .hairline:
            Rectangle()
                .fill(ink)
                .frame(width: dragging ? 2 : 1.5)
                .frame(maxHeight: .infinity)
        case .panelEdge, .gap:
            Capsule()
                .fill(dragging ? AnyShapeStyle(Palette.brandGradient) : ink)
                .frame(width: dragging ? 3 : 2, height: dragging ? 44 : 30)
                .offset(x: style == .panelEdge ? -2 : 0)
        }
    }
}
