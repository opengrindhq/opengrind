import AppKit
import WebKit

/// `--snapshots=<dir>`: the app draws its own windows into PNG files, so an unattended
/// `--demo --autoplay` run can be reviewed screen by screen without screen-recording permission
/// or anyone's desktop being captured. Only this process's views are drawn.
@MainActor
enum WindowSnapshot {
    /// Where each web view's own picture went in the last window drawn, for the `.views.txt`.
    @MainActor private static var webViewNotes: [String] = []

    private static var counter = 0

    /// Saves every visible window of the app as `<dir>/<nn>-<name>[-<k>].png`.
    /// With `exact`, the file is `<name>.png` with no counter, and a second window (a sheet's) is `<name>-2.png`: the shared tour's names.
    static func saveAll(_ name: String, into directory: URL, exact: Bool = false) async {
        counter += 1
        try? FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        // An open dropdown's list is a child window, drawn into its parent's picture instead. A short sheet (the buy sheet's wait) still counts.
        let windows = NSApp.windows.filter { $0.isVisible && $0.frame.width > 200 && $0.frame.height > 100 && !($0 is DropdownPanel) }
        for (index, window) in windows.enumerated() {
            let suffix = windows.count > 1 ? "-\(index + 1)" : ""
            let url = exact
                ? directory.appending(path: index == 0 ? "\(name).png" : "\(name)-\(index + 1).png")
                : directory.appending(path: String(format: "%02d-%@%@.png", counter, name, suffix))
            guard let data = await png(of: window) else {
                Log.error("Snapshot: couldn't draw window \(window.title.debugDescription)")
                continue
            }
            do {
                try data.write(to: url)
                if let root = window.contentView?.superview {
                    let tree = (Self.tree(root, depth: 0) + webViewNotes).joined(separator: "\n")
                    try? tree.write(to: url.deletingPathExtension().appendingPathExtension("views.txt"), atomically: true, encoding: .utf8)
                }
                Log.notice("Snapshot: \(url.lastPathComponent) (\(window.title.isEmpty ? "untitled" : window.title))")
            } catch {
                Log.error("Snapshot: couldn't write \(url.path): \(error.localizedDescription)")
            }
        }
    }

    /// The whole window drawn by AppKit, in four layers:
    ///
    /// 1. The frame view (`contentView.superview`), not just the content view: with full-size
    ///    content the toolbar, its items and the traffic lights live in the title-bar container,
    ///    a sibling of the content view, and the design puts real content in that row.
    /// 2. Every `NSGlassEffectView` (the system sidebar, toolbar platters) as a flat stand-in,
    ///    then its content drawn again, scroll views from their document views: `cacheDisplay`
    ///    skips what a glass view hosts. SwiftUI's own `.glassEffect` isn't an AppKit view and
    ///    comes out with no fill at all.
    /// 3. Each web view's own `takeSnapshot` over its frame (a `WKWebView` renders in another
    ///    process, and `cacheDisplay` leaves it blank), then the views SwiftUI floats over it.
    /// 4. Each orb from its own picture: a Metal layer, which `cacheDisplay` leaves empty.
    /// 5. An open dropdown's list, a child window, where it sits over this one.
    private static func png(of window: NSWindow) async -> Data? {
        guard let root = window.contentView?.superview ?? window.contentView else { return nil }
        root.layoutSubtreeIfNeeded()
        let bounds = root.bounds
        guard let rep = root.bitmapImageRepForCachingDisplay(in: bounds) else { return nil }
        root.cacheDisplay(in: bounds, to: rep)

        let dark = window.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua
        let glasses = descendants(of: root).compactMap { $0 as? NSGlassEffectView }
            .filter { !$0.isHiddenOrHasHiddenAncestor && $0.bounds.width > 4 && $0.bounds.height > 4 }
        for glass in glasses {
            // A glass view that is the whole window (a popover's background) was drawn well
            // enough by the first pass; a stand-in would only cover its text.
            let coversWindow = glass.bounds.width * glass.bounds.height > 0.8 * root.bounds.width * root.bounds.height
            if coversWindow { continue }
            standIn(for: glass, in: root, on: rep, dark: dark)
            guard let content = glass.contentView else { continue }
            draw(content, in: root, on: rep)
            // Scroll views inside glass (the sidebar's list, a pane's ScrollView) draw nothing
            // through their container; their document views do.
            for scroll in descendants(of: content).compactMap({ $0 as? NSScrollView }) where !scroll.isHiddenOrHasHiddenAncestor {
                guard let document = scroll.documentView else { continue }
                let visible = scroll.documentVisibleRect
                guard visible.width > 1, visible.height > 1, let docRep = document.bitmapImageRepForCachingDisplay(in: visible) else { continue }
                document.cacheDisplay(in: visible, to: docRep)
                let image = NSImage(size: visible.size)
                image.addRepresentation(docRep)
                draw(image, in: rect(of: scroll.contentView, in: root), on: rep)
            }
        }

        let webViews = descendants(of: root).compactMap { $0 as? WKWebView }.filter { !$0.isHiddenOrHasHiddenAncestor && !isClear($0) }
        webViewNotes = []
        for webView in webViews {
            // Only the part on screen: a statement page sized to its content inside a scroll
            // view (the setup's peek, the dossier sheet) is often taller than what shows.
            // `WKWebView.visibleRect` can reach outside its bounds (the editor's said y −45,
            // 885 tall, for a view 793 tall) and the picture then covered the tab row above.
            let visible = webView.visibleRect.intersection(webView.bounds)
            guard visible.width > 1, visible.height > 1 else { continue }
            let configuration = WKSnapshotConfiguration()
            configuration.rect = visible
            guard let image = try? await webView.takeSnapshot(configuration: configuration) else { continue }
            var target = root.convert(visible, from: webView)
            if root.isFlipped { target.origin.y = root.bounds.height - target.maxY }
            webViewNotes.append("web view \(webView.accessibilityLabel() ?? "?"): bounds \(webView.bounds), visible \(visible), picture \(image.size), drawn at \(target)")
            draw(image, in: target, on: rep)
            // The views above it that its picture covered (the editor's results strip, which its
            // frame reaches under), drawn again...
            var node: NSView = webView
            while let parent = node.superview, node !== root {
                let index = parent.subviews.firstIndex { $0 === node } ?? parent.subviews.count
                let frame = parent.convert(webView.bounds, from: webView)
                for sibling in parent.subviews[(index + 1)...]
                where !sibling.isHidden && sibling.frame.intersects(frame) && !(sibling is NSGlassEffectView) {
                    draw(sibling, in: root, on: rep)
                }
                node = parent
            }
            // ...then what SwiftUI floats over it that isn't a view of its own (the control dock,
            // an overlay's dimming and cards): layers above it in the layer tree, in order.
            drawLayersAbove(webView, visible: target, in: root, on: rep)
        }

        // 4. Orbs: the shader's current frame (or, in a window that isn't drawing, the settled
        //    look for the orb's state), rendered offscreen at the view's size.
        for orb in descendants(of: root).compactMap({ $0 as? SamOrbLayerView }) where !orb.isHiddenOrHasHiddenAncestor {
            guard let image = orb.snapshotImage() else { continue }
            draw(image, in: rect(of: orb, in: root), on: rep)
        }

        // 5. An open dropdown's list: a window of its own, attached to this one, drawn where it
        //    is on screen.
        for child in window.childWindows ?? [] where child is DropdownPanel && child.isVisible {
            guard let content = child.contentView, let childRep = content.bitmapImageRepForCachingDisplay(in: content.bounds) else { continue }
            content.cacheDisplay(in: content.bounds, to: childRep)
            let image = NSImage(size: content.bounds.size)
            image.addRepresentation(childRep)
            let frame = child.frame.offsetBy(dx: -window.frame.minX, dy: -window.frame.minY)
            draw(image, in: frame, on: rep)
        }
        return rep.representation(using: .png, properties: [:])
    }

    /// A flat stand-in for a glass surface, which is a live backdrop effect `cacheDisplay` can't
    /// draw: its tint (a prominent button's accent) or a neutral frost, in its own shape. Only
    /// so a picture shows where the glass is; on screen the real material is drawn.
    private static func standIn(for glass: NSGlassEffectView, in root: NSView, on rep: NSBitmapImageRep, dark: Bool) {
        guard let context = NSGraphicsContext(bitmapImageRep: rep) else { return }
        var frame = rect(of: glass, in: root)
        // A pane (the sidebar) reports no radius; the system floats it 8 pt in from the window
        // edge, concentric with the window's corners.
        let isPane = frame.height > 120
        if isPane { frame = frame.insetBy(dx: 8, dy: 8) }
        let fallback = isPane ? 18 : frame.height / 2
        let radius = min(glass.cornerRadius > 0 ? glass.cornerRadius : fallback, frame.height / 2, frame.width / 2)
        let path = NSBezierPath(roundedRect: frame, xRadius: radius, yRadius: radius)
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = context
        (glass.tintColor ?? (dark ? NSColor(white: 0.24, alpha: 0.85) : NSColor(white: 0.97, alpha: 0.9))).setFill()
        path.fill()
        (dark ? NSColor(white: 1, alpha: 0.10) : NSColor(white: 0, alpha: 0.08)).setStroke()
        path.lineWidth = 1
        path.stroke()
        NSGraphicsContext.restoreGraphicsState()
    }

    private static func draw(_ view: NSView, in root: NSView, on rep: NSBitmapImageRep) {
        guard let viewRep = view.bitmapImageRepForCachingDisplay(in: view.bounds) else { return }
        view.cacheDisplay(in: view.bounds, to: viewRep)
        let image = NSImage(size: view.bounds.size)
        image.addRepresentation(viewRep)
        draw(image, in: rect(of: view, in: root), on: rep)
    }

    /// The layers composited above a web view that aren't views of their own: SwiftUI draws an
    /// overlay's dimming and fills as sublayers of its hosting view's layer, after the web view's
    /// in the layer tree, and `cacheDisplay` of any view leaves them out.
    ///
    /// Drawn only inside `visible` (the web view's part on screen, in the bitmap's coordinates):
    /// a layer above it can be as big as the whole panel, and re-rendering all of it painted its
    /// background over the editor's results strip below the web view.
    private static func drawLayersAbove(_ webView: NSView, visible: NSRect, in root: NSView, on rep: NSBitmapImageRep) {
        // Over the board, one of SwiftUI's panel-sized layers paints a 41 pt band across the
        // board's foot in a split (light and dark, room and practice; the board's own snapshot is
        // clean). What floats over the board is a view of its own (the dock), drawn again from
        // the sibling pass, so its layers are left out; the paused room's dimming over the board
        // is the one thing its pictures lose.
        if webView.accessibilityIdentifier() == BoardController.accessibilityIdentifier { return }
        guard let rootLayer = root.layer, let context = NSGraphicsContext(bitmapImageRep: rep) else { return }
        let target = visible
        var node = webView.layer
        while let current = node, let parent = current.superlayer, current !== rootLayer {
            let sublayers = parent.sublayers ?? []
            let index = sublayers.firstIndex { $0 === current } ?? sublayers.count
            for later in sublayers.dropFirst(index + 1) where !later.isHidden && later.opacity > 0 {
                var frame = rootLayer.convert(later.bounds, from: later)
                if root.isFlipped { frame.origin.y = root.bounds.height - frame.maxY }
                guard frame.intersects(target) else { continue }
                let cg = context.cgContext
                cg.saveGState()
                // The context is already in points: a bitmap made by
                // `bitmapImageRepForCachingDisplay` has its size in points and its pixels at the
                // screen's scale. Scaling again drew these layers twice as big on a Retina screen.
                cg.clip(to: target)
                cg.translateBy(x: frame.minX, y: frame.maxY)
                cg.scaleBy(x: 1, y: -1)
                // `render(in:)` draws in the layer's own space, where its top-left is its bounds' origin. SwiftUI shifts that
                // origin to place what a layer holds (the Codebase room's results strip is in a panel-sized layer whose bounds
                // start at y −717); left out, the strip was drawn again at the panel's top, over the editor's first lines.
                cg.translateBy(x: -later.bounds.minX, y: -later.bounds.minY)
                later.render(in: cg)
                cg.restoreGState()
            }
            node = parent
        }
    }

    /// `view`'s bounds in `root`'s bitmap coordinates (bottom-left origin).
    private static func rect(of view: NSView, in root: NSView) -> NSRect {
        var rect = root.convert(view.bounds, from: view)
        if root.isFlipped { rect.origin.y = root.bounds.height - rect.maxY }
        return rect
    }

    private static func draw(_ image: NSImage, in rect: NSRect, on rep: NSBitmapImageRep) {
        guard let context = NSGraphicsContext(bitmapImageRep: rep) else { return }
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = context
        image.draw(in: rect)
        NSGraphicsContext.restoreGraphicsState()
    }

    /// The view hierarchy as indented lines, saved beside each picture: what a snapshot can't
    /// show (a glass view's frame, a hidden scroll pocket) is often answered by it.
    private static func tree(_ view: NSView, depth: Int) -> [String] {
        guard depth < 40 else { return [] }
        let frame = view.frame
        let line = String(repeating: " ", count: depth) + "\(type(of: view)) "
            + "(\(Int(frame.minX)), \(Int(frame.minY)), \(Int(frame.width))×\(Int(frame.height)))"
            + (view.isHidden ? " hidden" : "")
        return [line] + view.subviews.flatMap { tree($0, depth: depth + 1) }
    }

    /// Drawn at no opacity, by itself or an ancestor: a question page's tab kept out of sight under the one shown.
    private static func isClear(_ view: NSView) -> Bool {
        sequence(first: view, next: \.superview).contains { $0.alphaValue == 0 }
            || sequence(first: view.layer, next: { $0?.superlayer }).contains { $0?.opacity == 0 }
    }

    private static func descendants(of view: NSView) -> [NSView] {
        view.subviews + view.subviews.flatMap(descendants(of:))
    }
}
