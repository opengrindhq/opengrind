import AppKit
import SwiftUI

/// What a double-click on a window's title bar does, by the person's setting in System Settings.
/// Fill and Zoom are one action here: this window has no maximum size, so its zoomed frame is the screen's visible frame, which is what Fill gives.
enum TitleBarAction: Equatable {
    case zoom, minimize, nothing

    /// `action` is the system's current setting, unset on a Mac where nobody chose; `legacyMinimize` the older one it replaced.
    static func chosen(action: String?, legacyMinimize: Bool) -> TitleBarAction {
        switch action {
        case "Minimize": .minimize
        case "None": .nothing
        case nil: legacyMinimize ? .minimize : .zoom
        default: .zoom
        }
    }

    /// As set now: nothing is kept, so a change in System Settings counts from the next double-click.
    static var current: TitleBarAction {
        let defaults = UserDefaults.standard
        return chosen(action: defaults.string(forKey: "AppleActionOnDoubleClick"), legacyMinimize: defaults.bool(forKey: "AppleMiniaturizeOnDoubleClick"))
    }

    /// A full-screen window has no title bar to double-click.
    func applies(to styleMask: NSWindow.StyleMask) -> TitleBarAction {
        styleMask.contains(.fullScreen) ? .nothing : self
    }

    /// While `TitleBarCheck` runs, told of each action in place of doing it, so the check doesn't zoom the window at every point.
    @MainActor static var standIn: ((NSWindow) -> Void)?

    @MainActor func perform(on window: NSWindow) {
        if let standIn = Self.standIn { return standIn(window) }
        switch applies(to: window.styleMask) {
        case .zoom: window.performZoom(nil)
        case .minimize: window.performMiniaturize(nil)
        case .nothing: break
        }
    }
}

extension EnvironmentValues {
    /// In full screen the traffic lights are gone, so nothing keeps room for them.
    @Entry var windowIsFullScreen = false
    /// The library's panel starts in the window's top row, as it does with the sidebar shown. With the sidebar hidden it starts
    /// under the row, and its top must never move the window.
    @Entry var panelTopIsTitleBar = true
}

extension Metrics {
    /// Where a room's top row starts. Windowed that is past the traffic lights and the toolbar's item. In full screen the toolbar is
    /// hidden, so Back starts near the edge, its arrow over the problem's text.
    static func topRowLeading(fullScreen: Bool) -> CGFloat { fullScreen ? 24 : 120 }
    /// How far a control drawn in the top row in full screen sits from the window's edge, where the toolbar would put it.
    static let fullScreenRowInset: CGFloat = 16
    /// Where a room's top row ends: room for the panel toggles the toolbar has at the window's trailing edge (each 28, 4 between),
    /// their inset and a gap; 12 where there are none.
    static func roomTrailingReserve(toggles: Int) -> CGFloat {
        toggles == 0 ? 12 : CGFloat(toggles) * 28 + CGFloat(toggles - 1) * 4 + 28
    }
    /// Where Back starts when the problem's toggle is before it: far enough past the toggle that the two read as
    /// two controls. Windowed the toolbar draws the toggle just short of the usual start; in full screen the row draws it at its
    /// inset.
    static func topRowLeadingPastToggle(fullScreen: Bool) -> CGFloat {
        fullScreen ? fullScreenRowInset + 28 + 16 : topRowLeading(fullScreen: false) + 16
    }
}

/// Follows the window in and out of full screen, for the rows that keep room for the traffic lights. On the root of the window.
struct WindowTopRow: ViewModifier {
    /// A room's top row gives up the lights' room, and takes it back, by sliding.
    private static let rowMoves = Animation.easeInOut(duration: 0.25)

    @State private var window: NSWindow?
    @State private var isFullScreen = false

    /// When the window joined, to tell a full screen macOS restores at launch from one the person asks for.
    @State private var joinedAt: Date?

    /// A window macOS reopens straight into full screen (after a restart, or a quit that didn't finish) keeps its toolbar
    /// down for good: `windowToolbarFullScreenVisibility(.onHover)` is applied only on a way in the person takes, and the
    /// pinned toolbar is opaque over the room's row, Back and End included. Neither the app's presentation options nor any
    /// public toolbar setting changes it (found 19 Nov). So that window goes back to windowed, as after an ordinary quit.
    private static let restoreWindow: TimeInterval = 3

    func body(content: Content) -> some View {
        content
            .environment(\.windowIsFullScreen, isFullScreen)
            .background(WindowReporter { joined in
                window = joined
                isFullScreen = joined?.styleMask.contains(.fullScreen) ?? false
                if joined != nil, joinedAt == nil { joinedAt = .now }
            })
            // After the lights have gone, and before they come back, so nothing overlaps either way.
            .onReceive(NotificationCenter.default.publisher(for: NSWindow.didEnterFullScreenNotification)) { note in
                if note.object as? NSWindow === window {
                    withAnimation(Self.rowMoves) { isFullScreen = true }
                    if let joinedAt, Date.now.timeIntervalSince(joinedAt) < Self.restoreWindow {
                        DispatchQueue.main.async { window?.toggleFullScreen(nil) }
                    }
                }
            }
            .onReceive(NotificationCenter.default.publisher(for: NSWindow.willExitFullScreenNotification)) { note in
                if note.object as? NSWindow === window { isFullScreen = false }
            }
    }
}

extension View {
    /// A toolbar control drawn in the page's own top row in full screen. There the toolbar hides with the menu bar and comes down only
    /// when the pointer reaches the top, so a control that lives only in the toolbar would be gone. Windowed, the toolbar has it.
    func fullScreenRowItem<Item: View>(_ edge: HorizontalEdge, @ViewBuilder item: () -> Item) -> some View {
        modifier(FullScreenRowItem(edge: edge, item: item()))
    }

    /// The window's top row, `height` tall, with title-bar space behind everything in it. Every top row is drawn with this
    /// (`WindowTitleBarTests` fails a `toolbarHeight` frame anywhere else). Because the space is behind the row's content,
    /// SwiftUI's own hit test decides: a button, field or menu in front takes its click at once and never waits on a
    /// double-click, and only what is left empty falls through to the space. A row that paints its own fill passes it as
    /// `fill`, since space behind an opaque colour never gets a click.
    func titleBarRow(height: CGFloat = Metrics.toolbarHeight, fill: Color? = nil) -> some View {
        frame(height: height)
            .background { (fill ?? .clear).actsAsTitleBar() }
    }

    /// A library page's own top: the row's space behind the page's content, for a page whose scroll view starts at the panel's
    /// top. There the scroll view is in front of the panel's row and takes its clicks, so the space goes inside it. It is kept
    /// at the scroll view's visible top however far the page has scrolled, and stays behind the page, so rows scrolled under
    /// the row keep their clicks. On the scroll view's content, after the page's margins, so it spans the panel.
    func pageTopAsTitleBar() -> some View {
        modifier(PageTopTitleBar())
    }

    /// Over a dim that covers the whole window, the room's row included: the row stays the window's title bar, in front of
    /// the dim, while the dim keeps the room's own controls from clicks.
    func titleBarOverDim() -> some View {
        overlay(alignment: .top) { Color.clear.titleBarRow().ignoresSafeArea() }
    }

    /// Space that behaves as a title bar: a drag moves the window and a double-click does what System Settings says.
    /// Put it behind content, never over it: in front it would take the clicks of the controls under it.
    func actsAsTitleBar() -> some View {
        overlay {
            TitleBarSpace()
                // A real title bar moves and zooms a window that isn't active: its first click isn't only the activation.
                .allowsWindowActivationEvents(true)
                // Nothing to read or press: stacked spaces would otherwise show as empty groups.
                .accessibilityHidden(true)
        }
    }
}

/// `pageTopAsTitleBar`: how far the content has scrolled is read from its own frame in the scroll view, so the space moves
/// by an offset and nothing else of the page is laid out again.
private struct PageTopTitleBar: ViewModifier {
    @Environment(\.panelTopIsTitleBar) private var isTitleBar
    @State private var scrolled: CGFloat = 0

    func body(content: Content) -> some View {
        if isTitleBar {
            content
                .onGeometryChange(for: CGFloat.self) { -$0.frame(in: .scrollView).minY } action: { scrolled = $0 }
                .background(alignment: .top) {
                    Color.clear.titleBarRow(height: Metrics.toolbarHeight - Metrics.gutter)
                        .offset(y: scrolled)
                }
        } else {
            content
        }
    }
}

/// The title bar's space as an AppKit view, so the mouse's own events decide, as on a real title bar: the second press of a
/// double-click zooms (or minimizes), a first press hands the drag to the window. It takes the first click of an inactive
/// window, as a title bar does. SwiftUI still decides whether a click reaches it: the view is behind the row's content, so
/// SwiftUI's hit test gives the view the click only where nothing in front takes it.
///
/// An AppKit view rather than a SwiftUI gesture (a double tap before `WindowDragGesture`) in the same places: the view reads
/// the click count AppKit already gives every press and starts AppKit's own window drag, so nothing in SwiftUI decides
/// between a tap and a drag, and it finds its window itself.
private struct TitleBarSpace: NSViewRepresentable {
    func makeNSView(context: Context) -> Space {
        let space = Space()
        space.setAccessibilityElement(false)
        return space
    }
    func updateNSView(_ view: Space, context: Context) {}

    final class Space: NSView {
        override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }
        /// AppKit moves and zooms a window by itself from a clear view in the title bar's area that says it can. This view does
        /// both itself, from the row's whole height, so it says no: one double-click is one zoom, never a zoom and straight back.
        override var mouseDownCanMoveWindow: Bool { false }

        override func mouseDown(with event: NSEvent) {
            // Full screen has no title bar: nothing to zoom, and the window must not move.
            guard let window, !window.styleMask.contains(.fullScreen) else { return }
            if Self.appKitHandles(event, in: window) {
                if event.clickCount == 2 { Self.actUnlessAppKitDid(on: window) }
                return
            }
            switch event.clickCount {
            // Posted clicks can't drive a window drag (the window server waits for the real mouse), so the check leaves it out.
            case 1: if TitleBarAction.standIn == nil { window.performDrag(with: event) }
            case 2: TitleBarAction.current.perform(on: window)
            default: break
            }
        }

        /// Under AppKit's toolbar a double-click may or may not zoom by itself: posted clicks mostly did, a real mouse on 19 Nov
        /// never did. So the app waits a moment and acts only if the window hasn't started to change, which is one action
        /// either way.
        @MainActor static func actUnlessAppKitDid(on window: NSWindow) {
            let (frame, miniaturized) = (window.frame, window.isMiniaturized)
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.25) { [weak window] in
                guard let window, window.frame == frame, window.isMiniaturized == miniaturized,
                      !window.styleMask.contains(.fullScreen) else { return }
                TitleBarAction.current.perform(on: window)
            }
        }

        /// AppKit's own toolbar is over the row here (the interview room's spacer). It moves the window by itself and still
        /// passes the press on to the content under it, so a drag is left to it; a double-click goes to `actUnlessAppKitDid`.
        static func appKitHandles(_ event: NSEvent, in window: NSWindow) -> Bool {
            guard let content = window.contentView, let frame = content.superview,
                  let hit = frame.hitTest(frame.convert(event.locationInWindow, from: nil)) else { return false }
            return !(hit === content || hit.isDescendant(of: content))
        }
    }
}

private struct FullScreenRowItem<Item: View>: ViewModifier {
    let edge: HorizontalEdge
    let item: Item
    @Environment(\.windowIsFullScreen) private var isFullScreen

    func body(content: Content) -> some View {
        content.overlay {
            if isFullScreen {
                item
                    .frame(height: Metrics.toolbarHeight)
                    .padding(edge == .leading ? .leading : .trailing, Metrics.fullScreenRowInset)
                    .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: edge == .leading ? .topLeading : .topTrailing)
                    .ignoresSafeArea()
                    .transition(.opacity)
            }
        }
    }
}
