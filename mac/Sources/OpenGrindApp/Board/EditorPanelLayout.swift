import AppKit
import Foundation

/// How the editor panel shows the code and the whiteboard (docs/mac/ui.md § The whiteboard).
enum PanelLayout: String, CaseIterable, Identifiable {
    /// One at a time, picked from the tab row. The default.
    case tabs
    /// One above the other.
    case stacked
    /// Next to each other, when the panel is wide enough.
    case sideBySide

    var id: String { rawValue }

    var title: String {
        switch self {
        case .tabs: "Tabs"
        case .stacked: "Stacked"
        case .sideBySide: "Side by side"
        }
    }

    var systemImage: String {
        switch self {
        case .tabs: "rectangle.topthird.inset.filled"
        case .stacked: "rectangle.split.1x2"
        case .sideBySide: "rectangle.split.2x1"
        }
    }

    /// The one after this, for ⌘\.
    var next: PanelLayout {
        let all = Self.allCases
        return all[(all.firstIndex(of: self)! + 1) % all.count]
    }
}

/// The two things the editor panel holds.
enum PanelPane: String, CaseIterable {
    case code, board

    var title: String { self == .code ? "Code" : "Board" }
    var shortcut: String { self == .code ? "⌘1" : "⌘2" }
}

/// The editor panel's layout choices, remembered between sessions (shared by the interview room
/// and practice). The snapshot tour sets them and puts them back, as it does the column widths.
enum EditorPanelDefaults {
    static let layoutKey = "editorPanel.layout"
    /// Stacked: the board above the code (the default), or below it.
    static let stackedBoardFirstKey = "editorPanel.stackedBoardFirst"
    /// Side by side: the board on the left, or on the right (the default).
    static let sideBoardFirstKey = "editorPanel.sideBoardFirst"
    /// The first pane's share of the panel (top or left), per split layout.
    static let stackedSplitKey = "editorPanel.stackedSplit"
    static let sideSplitKey = "editorPanel.sideSplit"

    static let allKeys = [layoutKey, stackedBoardFirstKey, sideBoardFirstKey, stackedSplitKey, sideSplitKey]

    static let stackedBoardFirstDefault = true
    static let sideBoardFirstDefault = false
    static let splitDefault = 0.5

    static func boardFirstKey(for layout: PanelLayout) -> String {
        layout == .stacked ? stackedBoardFirstKey : sideBoardFirstKey
    }

    static func splitKey(for layout: PanelLayout) -> String {
        layout == .stacked ? stackedSplitKey : sideSplitKey
    }
}

/// Where the code and the board go in the panel, as rules: which layout a width allows, the
/// panes' frames, what a divider drag may set. Pure, so it is tested without a window.
///
/// The minimums were measured (docs/mac/modules/board.md § Minimum sizes): Excalidraw's tool bar
/// fits from 380 pt with the compact tool bar and needs about 620 for its full one; the editor
/// at 15 pt shows about 41 columns of code in 440.
/// The corners of a panel a web view reaches.
struct PanelCorners: OptionSet, Equatable {
    let rawValue: Int
    static let topLeading = PanelCorners(rawValue: 1)
    static let topTrailing = PanelCorners(rawValue: 2)
    static let bottomLeading = PanelCorners(rawValue: 4)
    static let bottomTrailing = PanelCorners(rawValue: 8)
    static let all: PanelCorners = [.topLeading, .topTrailing, .bottomLeading, .bottomTrailing]
}

extension NSView {
    /// SwiftUI's clip stops at an AppKit view, so a web view that meets a panel's corner rounds itself to the panel's shape. A corner it
    /// doesn't meet stays square: a results strip or a drawer under it would otherwise show a notch.
    func round(_ corners: PanelCorners) {
        wantsLayer = true
        guard let layer else { return }
        // In a flipped view, as a web view is, y grows downward.
        let top: (leading: CACornerMask, trailing: CACornerMask) = isFlipped ? (.layerMinXMinYCorner, .layerMaxXMinYCorner) : (.layerMinXMaxYCorner, .layerMaxXMaxYCorner)
        let bottom: (leading: CACornerMask, trailing: CACornerMask) = isFlipped ? (.layerMinXMaxYCorner, .layerMaxXMaxYCorner) : (.layerMinXMinYCorner, .layerMaxXMinYCorner)
        var mask: CACornerMask = []
        if corners.contains(.topLeading) { mask.insert(top.leading) }
        if corners.contains(.topTrailing) { mask.insert(top.trailing) }
        if corners.contains(.bottomLeading) { mask.insert(bottom.leading) }
        if corners.contains(.bottomTrailing) { mask.insert(bottom.trailing) }
        layer.cornerCurve = .continuous
        layer.cornerRadius = corners.isEmpty ? 0 : Metrics.panelRadius
        layer.maskedCorners = mask
        layer.masksToBounds = !corners.isEmpty
    }
}

enum PanelArrangement {
    /// Side by side only from this panel width; narrower, it is drawn stacked, and the setting is
    /// kept for when there is room again. With both side panels shown in the 1512 pt window the
    /// panel is 744 wide, so side by side needs a side panel hidden (or a wider window).
    static let sideBySideMinWidth: CGFloat = 900
    /// The code pane in a split: about 41 columns of code at 15 pt.
    static let codeMinWidth: CGFloat = 440
    /// The board pane: its compact tool bar with room to draw beside the properties panel.
    static let boardMinWidth: CGFloat = 420
    /// Either pane, stacked: the board's tool bar and a few lines of drawing; six lines of code.
    static let paneMinHeight: CGFloat = 180
    /// The interview's dock (52) with its 16 pt margin and a little air: the board's zoom and undo
    /// buttons sit above it.
    static let dockInset: Double = 84
    /// The divider between the panes: its hairline and the grip's hit area.
    static let dividerThickness: CGFloat = 8

    /// The layout in force: the one the person chose, else tabs. Never having chosen one, a lesson's code step shows the code
    /// and the board side by side when the panel is wide enough, so the teacher's drawings stay in view beside the code; the
    /// step over, it is tabs again. A choice made in the code step is a choice like any other, and kept.
    static func inForce(chosen: PanelLayout?, codeStep: Bool, width: CGFloat) -> PanelLayout {
        if let chosen { return chosen }
        return codeStep && width >= sideBySideMinWidth ? .sideBySide : .tabs
    }

    /// The layout drawn for `layout` in a panel `width` wide.
    static func effective(_ layout: PanelLayout, width: CGFloat) -> PanelLayout {
        layout == .sideBySide && width < sideBySideMinWidth ? .stacked : layout
    }

    struct Placement: Equatable {
        var code: CGRect
        var board: CGRect
        var codeVisible: Bool
        var boardVisible: Bool
        /// The divider's band; nil in tabs.
        var divider: CGRect?
        /// Whether the board's pane reaches the panel's bottom edge (where the dock floats).
        var boardAtBottom: Bool
    }

    /// The panel's bottom corners a pane meets, in a body `size` big. None when something (`reachesBottom` false) sits between the body and the panel's edge.
    static func corners(of pane: CGRect, in size: CGSize, reachesBottom: Bool) -> PanelCorners {
        guard reachesBottom, pane.maxY >= size.height - 0.5 else { return [] }
        var corners: PanelCorners = []
        if pane.minX <= 0.5 { corners.insert(.bottomLeading) }
        if pane.maxX >= size.width - 0.5 { corners.insert(.bottomTrailing) }
        return corners
    }

    /// The panes' frames for an effective layout. In tabs both fill the panel and only `shown` is
    /// visible; a split shows both, `boardFirst` saying which is on top or on the left.
    static func place(_ layout: PanelLayout, shown: PanelPane, boardFirst: Bool, split: Double, in size: CGSize) -> Placement {
        let all = CGRect(origin: .zero, size: size)
        switch layout {
        case .tabs:
            return Placement(code: all, board: all, codeVisible: shown == .code, boardVisible: shown == .board,
                             divider: nil, boardAtBottom: true)
        case .stacked, .sideBySide:
            let vertical = layout == .stacked
            let length = vertical ? size.height : size.width
            let (firstMin, secondMin) = minimums(layout, boardFirst: boardFirst)
            let first = firstLength(split: split, length: length, firstMin: firstMin, secondMin: secondMin)
            let second = max(0, length - first - dividerThickness)
            let firstRect: CGRect
            let dividerRect: CGRect
            let secondRect: CGRect
            if vertical {
                firstRect = CGRect(x: 0, y: 0, width: size.width, height: first)
                dividerRect = CGRect(x: 0, y: first, width: size.width, height: dividerThickness)
                secondRect = CGRect(x: 0, y: first + dividerThickness, width: size.width, height: second)
            } else {
                firstRect = CGRect(x: 0, y: 0, width: first, height: size.height)
                dividerRect = CGRect(x: first, y: 0, width: dividerThickness, height: size.height)
                secondRect = CGRect(x: first + dividerThickness, y: 0, width: second, height: size.height)
            }
            return Placement(code: boardFirst ? secondRect : firstRect, board: boardFirst ? firstRect : secondRect,
                             codeVisible: true, boardVisible: true, divider: dividerRect,
                             boardAtBottom: !vertical || !boardFirst)
        }
    }

    /// The minimum lengths of the first and second pane along the split.
    static func minimums(_ layout: PanelLayout, boardFirst: Bool) -> (first: CGFloat, second: CGFloat) {
        guard layout == .sideBySide else { return (paneMinHeight, paneMinHeight) }
        return boardFirst ? (boardMinWidth, codeMinWidth) : (codeMinWidth, boardMinWidth)
    }

    /// The first pane's length for a split share, kept within both panes' minimums; when the panel
    /// is too short for both, it is shared in proportion to them.
    static func firstLength(split: Double, length: CGFloat, firstMin: CGFloat, secondMin: CGFloat) -> CGFloat {
        let available = max(0, length - dividerThickness)
        guard available >= firstMin + secondMin else {
            return (available * firstMin / max(1, firstMin + secondMin)).rounded()
        }
        let wanted = CGFloat(min(max(split, 0), 1)) * available
        return min(max(wanted, firstMin), available - secondMin).rounded()
    }

    /// The share a divider dragged to put the first pane at `firstLength` stores.
    static func split(forFirstLength first: CGFloat, length: CGFloat, firstMin: CGFloat, secondMin: CGFloat) -> Double {
        let available = max(1, length - dividerThickness)
        let clamped = firstLength(split: Double(first / available), length: length, firstMin: firstMin, secondMin: secondMin)
        return Double(clamped / available)
    }

    /// The pane after `pane` (⌃Tab, ⇧⌘]).
    static func next(after pane: PanelPane) -> PanelPane { step(from: pane, by: 1) }

    /// The pane before `pane` (⌃⇧Tab, ⇧⌘[).
    static func previous(before pane: PanelPane) -> PanelPane { step(from: pane, by: -1) }

    private static func step(from pane: PanelPane, by offset: Int) -> PanelPane {
        let all = PanelPane.allCases
        let index = all.firstIndex(of: pane) ?? 0
        return all[(index + offset + all.count) % all.count]
    }
}
