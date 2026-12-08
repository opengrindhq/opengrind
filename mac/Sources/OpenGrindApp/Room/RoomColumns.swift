import OpenGrindCore
import SwiftUI

extension RoomDefaults {
    static let statementWidthKey = "room.statementWidth"
    static let designStatementWidthKey = "room.designStatementWidth"
    static let interviewerWidthKey = "room.interviewerWidth"
    /// A Codebase room's assistant panel, which can be the strip.
    static let assistantWidthKey = "room.assistantWidth"
    /// A With AI room's brief, narrower than other problems (the Codebase room's designs, 21 Nov).
    static let codebaseStatementWidthKey = "room.codebaseStatementWidth"
    /// An On your own Codebase room's teacher or interviewer, never a strip: a strip width stored for the assistant never squeezes it.
    static let codebasePanelWidthKey = "room.codebasePanelWidth"
    /// The results panel under the code: how tall the person dragged it, and whether it is folded to its header. One for every room.
    static let outputHeightKey = "room.outputHeight"
    static let outputCollapsedKey = "room.outputCollapsed"

    /// The width a side panel had before a drag made it the strip, to open it at again.
    static func openWidthKey(for sideWidthKey: String) -> String { sideWidthKey + ".open" }
}

/// The room's column widths, as rules: what a drag may set, what the window leaves room for,
/// and what Read borrows from the editor. Pure, so the rules are tested without a window.
enum RoomColumnLayout {
    static let statementDefault: CGFloat = 420
    /// System design: the board is the work, so the question starts narrower.
    static let designStatementDefault: CGFloat = 320
    /// A With AI Codebase room's brief: the assistant takes the right, so the brief gives a little (the designs' F1).
    static let codebaseStatementDefault: CGFloat = 380
    static let statementMin: CGFloat = 280
    static let statementMax: CGFloat = 760
    /// Read widens the statement to this share of the room, within these bounds, and never
    /// narrows it.
    static let readingShare: CGFloat = 0.5
    static let readingMin: CGFloat = 560
    static let readingMax: CGFloat = 860

    static let interviewerDefault: CGFloat = 316
    static let interviewerMax: CGFloat = 440
    /// The narrowest the full interviewer panel (clock, orb, transcript) is drawn at.
    static let interviewerFullMin: CGFloat = 240
    /// The thin strip: the orb and the caption.
    static let stripWidth: CGFloat = 112
    /// Below this width the interviewer is drawn as the strip.
    static let stripBelow: CGFloat = 200

    /// The editor keeps at least this much: the control dock with its reply field at its
    /// narrowest (about 460) and some margin, and about 50 columns of code at 15 pt.
    static let editorMin: CGFloat = 480

    struct Widths: Equatable {
        var statement: CGFloat
        var editor: CGFloat
        var interviewer: CGFloat
    }

    /// The widths for `available` points of columns (gutters already taken off), the
    /// statement and interviewer at their wanted widths (nil when hidden).
    static func resolve(available: CGFloat, statement: CGFloat?, interviewer: CGFloat?, reading: Bool,
                        interviewerLowest: CGFloat = stripWidth) -> Widths {
        var s = statement.map { clamp($0, statementMin, statementMax) } ?? 0
        if reading, statement != nil {
            s = max(s, clamp(available * readingShare, readingMin, readingMax))
        }
        var i = interviewer.map { clamp($0, interviewerLowest, interviewerMax) } ?? 0
        var overflow = s + i + editorMin - available
        if overflow > 0, statement != nil {
            let give = min(overflow, max(0, s - statementMin))
            s -= give
            overflow -= give
        }
        if overflow > 0, interviewer != nil {
            let give = min(overflow, max(0, i - interviewerLowest))
            i -= give
        }
        return Widths(statement: s, editor: max(0, available - s - i), interviewer: i)
    }

    /// Where a dragged interviewer width settles when the drag ends: between the strip and the
    /// full panel's minimum there is no good layout, so it goes to whichever is nearer.
    static func settleInterviewer(_ width: CGFloat) -> CGFloat {
        let w = clamp(width, stripWidth, interviewerMax)
        guard w < interviewerFullMin else { return w }
        return w < (stripWidth + interviewerFullMin) / 2 ? stripWidth : interviewerFullMin
    }

    static func isStrip(_ width: CGFloat) -> Bool { width < stripBelow }

    /// The narrowest a narrow window squeezes a side panel: a full panel stays full, so only a drag (`settleInterviewer`) makes the
    /// strip, and a panel already dragged to the strip stays the strip.
    static func squeezeLowest(wanted: CGFloat, canBeStrip: Bool) -> CGFloat {
        canBeStrip && isStrip(wanted) ? stripWidth : interviewerFullMin
    }

    /// A Codebase room's file tree, and the least the code keeps beside it: under that the tree steps aside on its own.
    static let fileTreeWidth: CGFloat = 176
    /// An app task's tree: a framework's packages and class names are longer than a project's.
    static let appFileTreeWidth: CGFloat = 216
    static let codeBesideTreeMin: CGFloat = 560

    /// How narrow and how wide a drag may make the tree.
    static let fileTreeMin: CGFloat = 140
    static let fileTreeMax: CGFloat = 420

    /// How wide a drag may take the tree in a code pane this wide: the code keeps what it needs beside the tree (so the tree doesn't step
    /// aside because of the drag), and the tree its own range. A pane not measured yet allows the most.
    static func fileTreeDragLimit(paneWidth: CGFloat) -> CGFloat {
        guard paneWidth > 0 else { return fileTreeMax }
        return clamp(paneWidth - 1 - codeBesideTreeMin, fileTreeMin, fileTreeMax)
    }

    /// The tree's width: the one the person dragged it to (`stored`, nil or 0 for never) within what the pane has room for, else the
    /// default for an app task or a project.
    static func fileTreeWidthWanted(stored: CGFloat?, isApp: Bool, paneWidth: CGFloat) -> CGFloat {
        guard let stored, stored > 0 else { return isApp ? appFileTreeWidth : fileTreeWidth }
        return clamp(stored, fileTreeMin, fileTreeDragLimit(paneWidth: paneWidth))
    }

    /// The tree hides in a code pane this wide: the tree, its rule and the least code don't fit.
    static func hidesFileTree(paneWidth: CGFloat, treeWidth: CGFloat = fileTreeWidth) -> Bool {
        paneWidth > 0 && paneWidth - treeWidth - 1 < codeBesideTreeMin
    }

    /// How wide a drag may take the side panel. The statement gives way down to its own minimum (`resolve` takes the room from
    /// it first), so a wide statement, or one widened to read, never leaves the side panel stuck where it is.
    static func sideDragLimit(available: CGFloat, showsStatement: Bool, sideLowest: CGFloat) -> CGFloat {
        let limit = available - (showsStatement ? statementMin : 0) - editorMin
        return min(interviewerMax, max(sideLowest, limit))
    }

    static func clamp(_ value: CGFloat, _ low: CGFloat, _ high: CGFloat) -> CGFloat { min(max(value, low), high) }
}

/// What the room's panels share about the layout: whether the statement is being read wide.
/// The statement panel's Read button flips it; a panel used outside the room finds no state
/// in its environment and shows no button.
@MainActor @Observable
final class RoomLayoutState {
    var reading = false
    /// The statement fills the room and the editor and side panel step aside, as a system design room's board does while
    /// its solution is read. They stay loaded, so the code and the panel are as they were when they come back.
    var alone = false
    /// The room on screen, for the snapshot tour's Read step.
    static weak var shown: RoomLayoutState?
}

/// The panels with drag handles between them: the problem, the editor, and in an interview the interviewer. Practice has no side
/// panel. Widths are remembered (the statement's in `room.statementWidth` for every room, the interviewer's under
/// its own key); a double-click on a handle resets its column. While a handle is dragged the width changes with no animation,
/// frame by frame. The interviewer's panel can shrink to its strip.
struct RoomColumns<Editor: View, Side: View>: View {
    let statementSource: any StatementSource
    let showStatement: Bool
    @Binding var showSide: Bool
    /// Who or what the side panel is, for the handle's help: "Sam", "the practice panel".
    let sideName: String
    /// The side panel can be dragged down to the interviewer's strip.
    let sideCanBeStrip: Bool
    @ViewBuilder let editor: () -> Editor
    /// The side panel; `true` when it is drawn as the strip.
    @ViewBuilder let side: (_ isStrip: Bool) -> Side
    @State private var layout = RoomLayoutState()
    @AppStorage private var statementWidth: Double
    @AppStorage private var sideWidth: Double
    /// The side panel's width before a drag took it to the strip.
    @AppStorage private var sideOpenWidth: Double
    /// Widths while a handle is held; stored when it is let go.
    @State private var liveStatement: CGFloat?
    @State private var liveSide: CGFloat?
    @State private var dragStart: CGFloat?

    private let gutter = Metrics.gutter

    private let statementResetWidth: CGFloat

    init(statementSource: any StatementSource, showStatement: Bool, showSide: Binding<Bool>, sideName: String,
         sideWidthKey: String, sideCanBeStrip: Bool, statementWidthKey: String = RoomDefaults.statementWidthKey,
         statementDefault: CGFloat = RoomColumnLayout.statementDefault,
         @ViewBuilder editor: @escaping () -> Editor, @ViewBuilder side: @escaping (_ isStrip: Bool) -> Side) {
        self.statementSource = statementSource
        self.showStatement = showStatement
        _showSide = showSide
        self.sideName = sideName
        self.sideCanBeStrip = sideCanBeStrip
        self.editor = editor
        self.side = side
        statementResetWidth = statementDefault
        _statementWidth = AppStorage(wrappedValue: Double(statementDefault), statementWidthKey)
        _sideWidth = AppStorage(wrappedValue: Double(RoomColumnLayout.interviewerDefault), sideWidthKey)
        _sideOpenWidth = AppStorage(wrappedValue: Double(RoomColumnLayout.interviewerDefault), RoomDefaults.openWidthKey(for: sideWidthKey))
    }

    private var sideLowest: CGFloat { sideCanBeStrip ? RoomColumnLayout.stripWidth : RoomColumnLayout.interviewerFullMin }

    var body: some View {
        GeometryReader { proxy in
            let gutters = gutter * CGFloat((showStatement ? 1 : 0) + (showSide ? 1 : 0))
            let available = max(0, proxy.size.width - gutters)
            let wantedSide = liveSide ?? CGFloat(sideWidth)
            let widths = RoomColumnLayout.resolve(
                available: available,
                statement: showStatement ? (liveStatement ?? CGFloat(statementWidth)) : nil,
                interviewer: showSide ? wantedSide : nil,
                reading: layout.reading && liveStatement == nil,
                // While the handle is held the panel follows it down to the strip; otherwise the window never makes the strip.
                interviewerLowest: liveSide == nil && sideCanBeStrip ? RoomColumnLayout.squeezeLowest(wanted: wantedSide, canBeStrip: true) : sideLowest)
            let alone = layout.alone && showStatement
            HStack(spacing: 0) {
                if showStatement {
                    // The statement is drawn over this place, so it can fill the room without the editor laying out again.
                    Color.clear
                        .frame(width: widths.statement)
                        .transition(.move(edge: .leading).combined(with: .opacity))
                    ColumnHandle(help: "Drag to resize the problem · double-click to reset") { translation in
                        let start = dragStart ?? widths.statement
                        dragStart = start
                        if layout.reading { layout.reading = false }
                        let limit = available - (showSide ? widths.interviewer : 0) - RoomColumnLayout.editorMin
                        liveStatement = RoomColumnLayout.clamp(start + translation, RoomColumnLayout.statementMin,
                                                               min(RoomColumnLayout.statementMax, max(RoomColumnLayout.statementMin, limit)))
                    } ended: {
                        if let liveStatement { statementWidth = Double(liveStatement) }
                        liveStatement = nil
                        dragStart = nil
                    } reset: {
                        withAnimation(.spring(duration: 0.35, bounce: 0.08)) {
                            layout.reading = false
                            statementWidth = Double(statementResetWidth)
                        }
                    }
                }
                editor()
                    .frame(width: widths.editor)
                    .panel()
                    .opacity(alone ? 0 : 1)
                    .allowsHitTesting(!alone)
                    .accessibilityHidden(alone)
                if showSide {
                    ColumnHandle(help: "Drag to resize \(sideName) · double-click to reset") { translation in
                        let start = dragStart ?? widths.interviewer
                        dragStart = start
                        let limit = RoomColumnLayout.sideDragLimit(available: available, showsStatement: showStatement, sideLowest: sideLowest)
                        liveSide = RoomColumnLayout.clamp(start - translation, sideLowest, limit)
                    } ended: {
                        if let liveSide {
                            let settled = sideCanBeStrip ? RoomColumnLayout.settleInterviewer(liveSide) : liveSide
                            // Dragged from a full panel to the strip: a click on the strip opens it to this width again.
                            if sideCanBeStrip, RoomColumnLayout.isStrip(settled), let start = dragStart, !RoomColumnLayout.isStrip(start) {
                                sideOpenWidth = Double(start)
                            }
                            withAnimation(.spring(duration: 0.3, bounce: 0.05)) {
                                sideWidth = Double(settled)
                                self.liveSide = nil
                            }
                        }
                        dragStart = nil
                    } reset: {
                        withAnimation(.spring(duration: 0.35, bounce: 0.08)) {
                            sideWidth = Double(RoomColumnLayout.interviewerDefault)
                        }
                    }
                    side(sideCanBeStrip && RoomColumnLayout.isStrip(widths.interviewer))
                        .frame(width: widths.interviewer)
                        .panel()
                        .opacity(alone ? 0 : 1)
                        .allowsHitTesting(!alone)
                        .accessibilityHidden(alone)
                        .transition(.move(edge: .trailing).combined(with: .opacity))
                }
            }
            .overlay(alignment: .leading) {
                if showStatement {
                    StatementPane(model: statementSource)
                        .frame(width: alone ? proxy.size.width : widths.statement)
                        .panel()
                        .transition(.move(edge: .leading).combined(with: .opacity))
                }
            }
            .animation(.spring(duration: 0.4, bounce: 0.08), value: alone)
        }
        .environment(layout)
        .onAppear { RoomLayoutState.shown = layout }
    }
}

/// The gutter between two panels, as a handle: a short grip that brightens under the pointer
/// and while held, the column-resize cursor, a double-click to reset.
struct ColumnHandle: View {
    let help: String
    /// A thin handle laid over the edge of a panel, drawn only while it is under the pointer or held: for a rule inside a panel,
    /// where the gutter's grip would take room.
    var thin = false
    let changed: (CGFloat) -> Void
    let ended: () -> Void
    let reset: () -> Void
    @State private var hovering = false
    @State private var dragging = false
    private static let thinWidth: CGFloat = 6

    var body: some View {
        Rectangle()
            .fill(Color.clear)
            .frame(width: thin ? Self.thinWidth : Metrics.gutter)
            .frame(maxHeight: .infinity)
            .overlay(alignment: thin ? .trailing : .center) {
                if thin {
                    Rectangle()
                        .fill(dragging ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(hovering ? Palette.label3 : Color.clear))
                        .frame(width: 2)
                        .animation(.easeOut(duration: 0.15), value: hovering)
                        .animation(.easeOut(duration: 0.15), value: dragging)
                } else {
                    Capsule()
                        .fill(dragging ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(hovering ? Palette.label3 : Palette.line2))
                        .frame(width: dragging || hovering ? 3 : 2, height: dragging ? 44 : 30)
                        .animation(.easeOut(duration: 0.15), value: hovering)
                        .animation(.easeOut(duration: 0.15), value: dragging)
                }
            }
            .contentShape(Rectangle())
            .pointerStyle(.columnResize)
            .onHover { hovering = $0 }
            .onTapGesture(count: 2, perform: reset)
            .gesture(
                DragGesture(minimumDistance: 1, coordinateSpace: .global)
                    .onChanged { value in
                        dragging = true
                        var transaction = Transaction()
                        transaction.disablesAnimations = true
                        withTransaction(transaction) { changed(value.translation.width) }
                    }
                    .onEnded { _ in
                        dragging = false
                        ended()
                    }
            )
            .help(help)
            .accessibilityElement()
            .accessibilityLabel("Column divider")
            .accessibilityHint("Double-click to reset the width")
    }
}

extension RoomColumns where Side == EmptyView {
    /// The problem and the editor, nothing on the right: practice.
    init(statementSource: any StatementSource, showStatement: Bool, @ViewBuilder editor: @escaping () -> Editor) {
        // No side panel is drawn, so its width key is never read or written.
        self.init(statementSource: statementSource, showStatement: showStatement, showSide: .constant(false), sideName: "",
                  sideWidthKey: RoomDefaults.interviewerWidthKey, sideCanBeStrip: false, editor: editor, side: { _ in EmptyView() })
    }
}
