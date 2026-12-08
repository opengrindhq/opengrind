import AppKit
import OpenGrindCore
import SwiftUI

/// The editor panel's state for one session: which pane is shown (tabs) or has focus (a split),
/// and a tab being dragged to the other half. The layout itself is a remembered setting
/// (`EditorPanelDefaults`), read where it is drawn.
@MainActor @Observable
final class EditorPanelState {
    var shown: PanelPane = .code
    /// System design: there is no code pane to go to.
    var boardOnly = false
    /// While a tab is dragged in a split: the pane being dragged and whether it would land in the
    /// other half (the swap is made when it is let go there).
    var dragging: PanelPane?
    var dropSwaps = false
    /// Whether the board is on screen: its tab is shown, or the panel is split. Set by the panel
    /// as it lays out, since side by side may be drawn stacked or the board hidden in tabs.
    var boardVisible = false
    /// The interviewer drew while the board wasn't on screen: the Board tab has a
    /// dot and the caption mentions it until the board is shown.
    var boardNews = false
    /// The news waits for the candidate to stop typing (`BoardSwitchPolicy`): the mention is
    /// drawn stronger until the board is shown.
    var boardNewsWaits = false
    /// The board was shown for the interviewer's drawing: "Back to code ⌘1" at its foot until
    /// the code is shown again (or `BoardSwitchPolicy.backToCodeFor` passes).
    var backToCode = false

    /// The interviewer drew something: news if the board isn't on screen.
    func interviewerDrew() {
        if !boardVisible { boardNews = true }
    }

    /// Shows the board for the interviewer's drawing, without giving it the keyboard (that's
    /// ⌘2's job): a candidate who starts typing again shouldn't be drawing on it.
    func showBoardForDrawing() {
        shown = .board
        boardNews = false
        boardNewsWaits = false
        backToCode = true
    }

    func setBoardVisible(_ visible: Bool) {
        boardVisible = visible
        if visible {
            boardNews = false
            boardNewsWaits = false
        } else {
            backToCode = false
        }
    }
}

/// A room with an editor and a board in one panel: the interview room and practice.
@MainActor
protocol EditorPanelHost: AnyObject {
    var editor: EditorController { get }
    var board: BoardController { get }
    var panel: EditorPanelState { get }
}

extension EditorPanelHost {
    /// ⌘1, ⌘2 and the tabs: shows the pane (tabs) or moves focus to it (a split), and gives it
    /// the keyboard. Focus waits for SwiftUI to unhide the pane first: a hidden view can't
    /// become first responder.
    func showPane(_ pane: PanelPane) {
        let pane = panel.boardOnly ? PanelPane.board : pane
        panel.shown = pane
        Task { @MainActor [weak self] in
            try? await Task.sleep(for: .milliseconds(30))
            guard let self else { return }
            if pane == .code { editor.focus() } else { board.focus() }
        }
    }

    /// ⌃Tab and ⇧⌘].
    func showNextPane() { showPane(PanelArrangement.next(after: panel.shown)) }

    /// ⌃⇧Tab and ⇧⌘[.
    func showPreviousPane() { showPane(PanelArrangement.previous(before: panel.shown)) }

    /// The remembered layout, for menus and the tour.
    static var layoutSetting: PanelLayout {
        PanelLayout(rawValue: UserDefaults.standard.string(forKey: EditorPanelDefaults.layoutKey) ?? "") ?? .tabs
    }
}

/// The panel's panes, placed for the layout: both web views always in the window, the hidden
/// one hidden rather than removed, so switching tabs or layouts never reloads either page. A
/// split has a draggable divider; its position is remembered per layout.
struct EditorPanelBody<Code: View>: View {
    let panel: EditorPanelState
    let board: BoardController
    /// The layout as drawn (side by side already fallen back to stacked when narrow).
    let layout: PanelLayout
    /// Room for what floats over the panel's bottom edge, when the board's pane reaches it: the
    /// interview's dock (`PanelArrangement.dockInset`, more when lifted over the results strip);
    /// 0 in practice, which has no dock.
    let dockInset: Double
    /// Whether the panes reach the panel's bottom edge, with nothing under them.
    let reachesBottom: Bool
    /// The code pane, told whether it is hidden and which of the panel's corners it meets.
    @ViewBuilder let code: (_ isHidden: Bool, _ corners: PanelCorners) -> Code

    @AppStorage(EditorPanelDefaults.stackedBoardFirstKey) private var stackedBoardFirst = EditorPanelDefaults.stackedBoardFirstDefault
    @AppStorage(EditorPanelDefaults.sideBoardFirstKey) private var sideBoardFirst = EditorPanelDefaults.sideBoardFirstDefault
    @AppStorage(EditorPanelDefaults.stackedSplitKey) private var stackedSplit = EditorPanelDefaults.splitDefault
    @AppStorage(EditorPanelDefaults.sideSplitKey) private var sideSplit = EditorPanelDefaults.splitDefault
    /// The split while the divider is held; stored when it is let go.
    @State private var liveSplit: Double?
    @State private var dragStart: CGFloat?

    var body: some View {
        GeometryReader { proxy in
            let boardFirst = layout == .stacked ? stackedBoardFirst : sideBoardFirst
            let stored = layout == .stacked ? stackedSplit : sideSplit
            let placement = PanelArrangement.place(
                layout, shown: panel.shown, boardFirst: boardFirst, split: liveSplit ?? stored, in: proxy.size)
            ZStack(alignment: .topLeading) {
                BoardWebView(controller: board, isHidden: !placement.boardVisible,
                             corners: PanelArrangement.corners(of: placement.board, in: proxy.size, reachesBottom: reachesBottom))
                    .overlay(alignment: .topTrailing) {
                        if let problem = board.loadProblem, placement.boardVisible {
                            Label(problem, systemImage: "exclamationmark.triangle.fill")
                                .font(.ui(12))
                                .foregroundStyle(Palette.negative)
                                .padding(12)
                        }
                    }
                    .frame(width: placement.board.width, height: placement.board.height)
                    .position(x: placement.board.midX, y: placement.board.midY)
                    .zIndex(placement.boardVisible ? 1 : 0)
                code(!placement.codeVisible, PanelArrangement.corners(of: placement.code, in: proxy.size, reachesBottom: reachesBottom))
                    .frame(width: placement.code.width, height: placement.code.height)
                    .position(x: placement.code.midX, y: placement.code.midY)
                    .zIndex(placement.codeVisible ? 1 : 0)
                if let divider = placement.divider {
                    PaneDivider(axis: layout == .stacked ? .vertical : .horizontal) { translation in
                        let length = layout == .stacked ? proxy.size.height : proxy.size.width
                        let firstStart = dragStart ?? (layout == .stacked ? divider.minY : divider.minX)
                        dragStart = firstStart
                        let (firstMin, secondMin) = PanelArrangement.minimums(layout, boardFirst: boardFirst)
                        liveSplit = PanelArrangement.split(forFirstLength: firstStart + translation, length: length,
                                                           firstMin: firstMin, secondMin: secondMin)
                    } ended: {
                        if let liveSplit {
                            if layout == .stacked { stackedSplit = liveSplit } else { sideSplit = liveSplit }
                        }
                        liveSplit = nil
                        dragStart = nil
                    } reset: {
                        if layout == .stacked { stackedSplit = EditorPanelDefaults.splitDefault } else { sideSplit = EditorPanelDefaults.splitDefault }
                    }
                    .frame(width: divider.width, height: divider.height)
                    .position(x: divider.midX, y: divider.midY)
                    .zIndex(2)
                }
                if let dragging = panel.dragging, panel.dropSwaps {
                    // Where the dragged tab's pane will go: the other half.
                    let target = dragging == .code ? placement.board : placement.code
                    RoundedRectangle(cornerRadius: 8, style: .continuous)
                        .fill(Palette.accentTint)
                        .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.accentRing, lineWidth: 1.5))
                        .padding(6)
                        .frame(width: target.width, height: target.height)
                        .position(x: target.midX, y: target.midY)
                        .allowsHitTesting(false)
                        .zIndex(3)
                }
            }
            .onChange(of: placement.boardAtBottom ? dockInset : 0, initial: true) { _, inset in
                board.setBottomInset(inset)
            }
            .onChange(of: placement.boardVisible, initial: true) { _, visible in
                panel.setBoardVisible(visible)
            }
        }
    }
}

/// The band between the panes as a handle: a hairline, a grip that brightens under the pointer
/// and while held, the resize cursor, a double-click to reset to half and half. The room's
/// column handles, turned for either direction.
private struct PaneDivider: View {
    /// `.vertical`: panes above and below, dragged up and down.
    let axis: Axis
    let changed: (CGFloat) -> Void
    let ended: () -> Void
    let reset: () -> Void
    @State private var hovering = false
    @State private var dragging = false

    var body: some View {
        let vertical = axis == .vertical
        ZStack {
            Palette.panel
            Rectangle()
                .fill(Palette.line)
                .frame(width: vertical ? nil : 1, height: vertical ? 1 : nil)
            Capsule()
                .fill(dragging ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(hovering ? Palette.label3 : Palette.line2))
                .frame(width: vertical ? (dragging ? 44 : 30) : (dragging || hovering ? 3 : 2),
                       height: vertical ? (dragging || hovering ? 3 : 2) : (dragging ? 44 : 30))
                .animation(.easeOut(duration: 0.15), value: hovering)
                .animation(.easeOut(duration: 0.15), value: dragging)
        }
        .contentShape(Rectangle())
        .pointerStyle(vertical ? .rowResize : .columnResize)
        .onHover { hovering = $0 }
        .onTapGesture(count: 2, perform: reset)
        .gesture(
            DragGesture(minimumDistance: 1, coordinateSpace: .global)
                .onChanged { value in
                    dragging = true
                    var transaction = Transaction()
                    transaction.disablesAnimations = true
                    withTransaction(transaction) { changed(vertical ? value.translation.height : value.translation.width) }
                }
                .onEnded { _ in
                    dragging = false
                    ended()
                }
        )
        .help("Drag to resize the code and the board · double-click to share it evenly")
        .accessibilityElement()
        .accessibilityLabel("Divider between the code and the board")
        .accessibilityHint("Double-click to share the panel evenly")
    }
}

// MARK: - The tab row

/// The row above the editor, with as much as its width holds: the layout buttons go first, so a narrow pane never cuts off the tabs
/// or Run. The cursor's line and column and the Autocomplete switch are in the line under the code (`EditorStatus`).
struct EditorTabRow<Row: View>: View {
    @ViewBuilder let row: (_ showsLayout: Bool) -> Row

    var body: some View {
        ViewThatFits(in: .horizontal) {
            row(true)
            row(false)
        }
    }
}

/// Run, at the end of the tab row in every room that runs code. The tab row never gives it up, and nothing floats over the code.
struct RunButton: View {
    let isRunning: Bool
    let help: String
    /// The room's one filled button, the next thing to do. A Codebase room's Run is secondary while the explain step is the one to
    /// work on, and once every step is done and Finish is the next thing.
    var filled = true
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 7) {
                if isRunning {
                    ProgressView().controlSize(.mini).tint(filled ? Palette.onAccent : Palette.label2)
                } else {
                    Image(systemName: "play.fill").font(.ui(9.5))
                }
                Text("Run")
                KeyHint("⌘↩", style: filled ? .onAccent : .cap)
            }
        }
        .buttonStyle(.opengrind(filled ? .primary : .secondary, .regular))
        .help(help)
    }
}

/// The tab row's left side: the code's tab (the language picker) and the board's. In tabs the
/// shown one has the accent underline and a click on the other switches; in a split both are
/// visible, and a tab dragged into the other half swaps the panes.
struct PanelTabs<Model: LanguageSwitching & EditorPanelHost>: View {
    let model: Model
    let layout: PanelLayout
    @Namespace private var namespace

    var body: some View {
        HStack(spacing: 6) {
            tab(.code) { LanguagePicker(model: model) }
            tab(.board) { BoardTabFace(selected: layout == .tabs && model.panel.shown == .board, news: model.panel.boardNews) }
        }
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.panel.shown)
    }

    private func tab<Face: View>(_ pane: PanelPane, @ViewBuilder face: () -> Face) -> some View {
        let isTabs = layout == .tabs
        let selected = isTabs && model.panel.shown == pane
        return face()
            .opacity(isTabs && !selected ? 0.72 : 1)
            // An unselected code tab is a tab first: the first click shows the code, the next
            // opens the language list.
            .overlay {
                if isTabs && !selected || pane == .board {
                    Color.clear
                        .contentShape(Rectangle())
                        .onTapGesture { model.showPane(pane) }
                        .help("\(pane.title) (\(pane.shortcut))")
                }
            }
            .frame(maxHeight: .infinity)
            .overlay(alignment: .bottom) {
                if selected {
                    Capsule()
                        .fill(Palette.accent)
                        .frame(height: 2)
                        .padding(.horizontal, 6)
                        .matchedGeometryEffect(id: "tab-underline", in: namespace)
                }
            }
            .simultaneousGesture(swapDrag(pane), including: isTabs ? .subviews : .all)
            .accessibilityAddTraits(selected ? .isSelected : [])
    }

    /// In a split, dragging a tab into the other half swaps the panes. The halves are judged in
    /// the panel's own coordinates (`EditorPanelSpace`).
    private func swapDrag(_ pane: PanelPane) -> some Gesture {
        DragGesture(minimumDistance: 12, coordinateSpace: .named(EditorPanelSpace.name))
            .onChanged { value in
                guard layout != .tabs else { return }
                model.panel.dragging = pane
                model.panel.dropSwaps = EditorPanelSpace.crossesToOtherHalf(
                    pane: pane, at: value.location, layout: layout, boardFirst: boardFirst, size: EditorPanelSpace.size)
            }
            .onEnded { _ in
                defer {
                    model.panel.dragging = nil
                    model.panel.dropSwaps = false
                }
                guard layout != .tabs, model.panel.dropSwaps else { return }
                let key = EditorPanelDefaults.boardFirstKey(for: layout)
                UserDefaults.standard.set(!boardFirst, forKey: key)
            }
    }

    private var boardFirst: Bool {
        let key = EditorPanelDefaults.boardFirstKey(for: layout)
        let fallback = layout == .stacked ? EditorPanelDefaults.stackedBoardFirstDefault : EditorPanelDefaults.sideBoardFirstDefault
        return UserDefaults.standard.object(forKey: key) as? Bool ?? fallback
    }
}

/// The panel's coordinate space, for judging which half a dragged tab is over.
enum EditorPanelSpace {
    static let name = "editorPanel"
    /// The panel's size, as last laid out.
    @MainActor static var size: CGSize = .zero

    /// Whether a tab dragged to `point` (panel coordinates; the body starts under the tab row,
    /// so halves are judged over the whole panel) is over the half its pane isn't in.
    static func crossesToOtherHalf(pane: PanelPane, at point: CGPoint, layout: PanelLayout, boardFirst: Bool, size: CGSize) -> Bool {
        let inFirstHalf = layout == .stacked ? point.y < size.height / 2 : point.x < size.width / 2
        let paneIsFirst = (pane == .board) == boardFirst
        return inFirstHalf != paneIsFirst
    }
}

/// The board's tab: a chip like the code's file chip, a pen mark and "Board", and a dot in the
/// accent when the interviewer drew on a board that wasn't on screen.
private struct BoardTabFace: View {
    let selected: Bool
    var news = false
    @State private var hovering = false

    var body: some View {
        HStack(spacing: 7) {
            Image(systemName: "pencil.and.scribble")
                .font(.ui(11, .semibold))
                .foregroundStyle(selected ? Palette.accentText : Palette.label2)
            Text("Board")
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label)
        }
        .padding(.horizontal, 10)
        .frame(height: 28)
        .background(hovering ? Palette.raised2 : Palette.raised, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 7, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .overlay(alignment: .topTrailing) {
            if news {
                Circle()
                    .fill(Palette.accent)
                    .frame(width: 9, height: 9)
                    .overlay(Circle().strokeBorder(Palette.panel, lineWidth: 2))
                    .offset(x: 3, y: -3)
                    .transition(.scale.combined(with: .opacity))
            }
        }
        .padding(2)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .animation(.spring(duration: 0.3, bounce: 0.3), value: news)
        .fixedSize()
        .accessibilityElement(children: .combine)
        .accessibilityLabel(news ? "Board, the interviewer drew on it" : "Board")
    }
}

/// The layout control at the right of the tab row: tabs, stacked, side by side in a small track,
/// and in a split a swap button. Side by side stays chosen when the panel is too narrow for it;
/// the panel is drawn stacked until there is room.
struct PanelLayoutControl: View {
    /// The layout as drawn, which differs from the setting when side by side has fallen back.
    let effective: PanelLayout
    /// The layout in force when it isn't the setting (a lesson's code step, `PanelArrangement.inForce`); nil for the setting.
    var inForce: PanelLayout? = nil
    @AppStorage(EditorPanelDefaults.layoutKey) private var setting = PanelLayout.tabs
    @Namespace private var namespace

    private var layout: PanelLayout { inForce ?? setting }

    var body: some View {
        HStack(spacing: 4) {
            if effective != .tabs {
                IconButton(systemImage: effective == .stacked ? "arrow.up.arrow.down" : "arrow.left.arrow.right", label: "Swap the code and the board", size: 26, iconSize: 11.5) {
                    EditorPanelCommands.swapSides(effective)
                }
            }
            HStack(spacing: 1) {
                ForEach(PanelLayout.allCases) { option in
                    segment(option)
                }
            }
            .padding(2)
            .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
        .fixedSize()
    }

    private func segment(_ option: PanelLayout) -> some View {
        let selected = option == layout
        let fallen = option == .sideBySide && selected && effective != .sideBySide
        return Button {
            withAnimation(.spring(duration: 0.3, bounce: 0.12)) { setting = option }
        } label: {
            Image(systemName: option.systemImage)
                .font(.ui(11.5, selected ? .semibold : .regular))
                .foregroundStyle(selected ? (fallen ? Palette.label3 : Palette.label) : Palette.label3)
                .frame(width: 28, height: 22)
                .background {
                    if selected {
                        ThumbShape(shape: RoundedRectangle(cornerRadius: 6, style: .continuous))
                            .matchedGeometryEffect(id: "layout-thumb", in: namespace)
                    }
                }
                .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .help(fallen
              ? "Side by side needs a wider panel (\(Int(PanelArrangement.sideBySideMinWidth)) pt); stacked until there's room (⌘\\)"
              : "\(option.title) (⌘\\ cycles)")
        .accessibilityLabel(option.title)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}

/// The layout commands, shared by the menu and the control.
@MainActor
enum EditorPanelCommands {
    static func setLayout(_ layout: PanelLayout) {
        UserDefaults.standard.set(layout.rawValue, forKey: EditorPanelDefaults.layoutKey)
    }

    /// ⌘\: tabs → stacked → side by side → tabs.
    static func cycleLayout() {
        let current = PanelLayout(rawValue: UserDefaults.standard.string(forKey: EditorPanelDefaults.layoutKey) ?? "") ?? .tabs
        setLayout(current.next)
    }

    /// Flips which side the board is on in `layout` (the layout as drawn).
    static func swapSides(_ layout: PanelLayout) {
        guard layout != .tabs else { return }
        let key = EditorPanelDefaults.boardFirstKey(for: layout)
        let fallback = layout == .stacked ? EditorPanelDefaults.stackedBoardFirstDefault : EditorPanelDefaults.sideBoardFirstDefault
        let current = UserDefaults.standard.object(forKey: key) as? Bool ?? fallback
        withAnimation(.spring(duration: 0.3, bounce: 0.08)) { UserDefaults.standard.set(!current, forKey: key) }
    }
}

// MARK: - ⌃Tab

/// ⌃Tab and ⌃⇧Tab, browser style, while a room with a board is on screen. A local monitor rather
/// than a menu item: a menu item has one key equivalent, and the Interview menu's Next and
/// Previous Tab carry ⇧⌘] and ⇧⌘[. The monitor sees the key before the web views do (WebKit
/// would otherwise take Tab), and consumes only these two.
extension View {
    func panelTabKeys(_ host: any EditorPanelHost) -> some View {
        modifier(PanelTabKeysModifier(host: host))
    }
}

private struct PanelTabKeysModifier: ViewModifier {
    let host: any EditorPanelHost
    @State private var monitor: Any?

    func body(content: Content) -> some View {
        content
            .onAppear {
                guard monitor == nil else { return }
                monitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { [weak host] event in
                    let flags = event.modifierFlags.intersection(.deviceIndependentFlagsMask)
                    // Tab is key code 48; ⌃Tab and ⌃⇧Tab only, never with ⌘ or ⌥.
                    guard event.keyCode == 48, flags.contains(.control), flags.isDisjoint(with: [.command, .option]),
                          let host, event.window?.attachedSheet == nil else { return event }
                    let backwards = flags.contains(.shift)
                    MainActor.assumeIsolated { if backwards { host.showPreviousPane() } else { host.showNextPane() } }
                    return nil
                }
            }
            .onDisappear {
                if let monitor { NSEvent.removeMonitor(monitor) }
                monitor = nil
            }
    }
}
