import AppKit

/// For the tours: whether every control drawn in the window's toolbar row takes its clicks.
///
/// The library's panel starts 8 pt from the top, so each page's top row (the back button, a
/// page's actions) sits in the window's 52 pt toolbar row. On macOS 26 a scroll view laid out
/// under such a row reaches up under the toolbar for its edge effect and, drawn above the row,
/// takes its clicks: the button looks right and does nothing. This finds the controls in that
/// row and asks AppKit's own hit test which view a click at each one's centre goes to. No
/// events are posted.
///
/// SwiftUI draws its buttons inside the hosting view, but gives each control that can take
/// focus an AppKit view of its own for the focus ring, at the control's frame; that, and any
/// AppKit control, is what is looked for. (Its accessibility tree would be the proper source,
/// but SwiftUI builds it only once an assistive app asks.)
@MainActor
enum BandCheck {
    /// One control in the toolbar row and where a click on it goes.
    struct Finding: Equatable {
        var control: String
        var frame: CGRect
        /// What takes a click at the control's centre instead of it; nil when it reaches it.
        var takenBy: String?
        var reaches: Bool { takenBy == nil }
        var center: CGPoint { CGPoint(x: frame.midX, y: frame.midY) }
    }

    /// The controls in the main window's toolbar row, each with what a click on it reaches.
    static func run() -> [Finding] {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
              let frame = window.contentView?.superview, let content = window.contentView else { return [] }
        var findings: [Finding] = []
        for view in descendants(of: content) where isControl(view) && isShown(view) {
            let rect = frame.convert(view.bounds, from: view)
            let center = CGPoint(x: rect.midX, y: rect.midY)
            // The toolbar row: the top 52 pt, right of the traffic lights and the toolbar's item.
            guard rect.width > 2, rect.height > 2, center.y > frame.bounds.height - Metrics.toolbarHeight,
                  center.y < frame.bounds.height, center.x > 140 else { continue }
            let hit = frame.hitTest(center)
            findings.append(Finding(control: String(describing: type(of: view)), frame: rect,
                                    takenBy: takenBy(hit, aiming: view)))
        }
        return findings
    }

    /// Logs what a click on each control in the toolbar row reaches, and adds the same lines to
    /// `band-check.txt` in `directory` (the tour's pictures folder).
    static func log(_ name: String, into directory: URL?) {
        let findings = run()
        let missed = findings.filter { !$0.reaches }
        var lines = missed.map { finding in
            "MISSED \(name): the control at \(Int(finding.frame.minX)), \(Int(finding.frame.minY)) "
                + "(\(Int(finding.frame.width))×\(Int(finding.frame.height))) is taken by \(finding.takenBy ?? "?")"
        }
        lines.append("\(name): \(findings.count - missed.count) of \(findings.count) controls in the toolbar row take clicks")
        for line in lines { if line.hasPrefix("MISSED") { Log.error("Band check: \(line)") } else { Log.notice("Band check: \(line)") } }
        guard let directory else { return }
        let file = directory.appending(path: "band-check.txt")
        let text = Data((lines.joined(separator: "\n") + "\n").utf8)
        if let handle = try? FileHandle(forWritingTo: file) {
            handle.seekToEndOfFile()
            handle.write(text)
            try? handle.close()
        } else {
            try? text.write(to: file)
        }
    }

    /// Nil when a click there reaches the control's layer: the hit lands in the same scroll
    /// view as the control (or in none, when the control is in none), and inside the window's
    /// content rather than AppKit's title bar.
    private static func takenBy(_ hit: NSView?, aiming control: NSView) -> String? {
        guard let hit else { return "nothing" }
        guard let content = control.window?.contentView, hit === content || hit.isDescendant(of: content) else {
            return String(describing: type(of: hit))
        }
        if hit === control || hit.isDescendant(of: control) { return nil }
        let hitScroll = hit.enclosingScrollView ?? (hit as? NSScrollView)
        if hitScroll !== control.enclosingScrollView, let hitScroll { return String(describing: type(of: hitScroll)) }
        return nil
    }

    /// Not hidden and not faded out: a page on its way out of a transition can linger, invisible.
    private static func isShown(_ view: NSView) -> Bool {
        guard !view.isHiddenOrHasHiddenAncestor else { return false }
        var node: NSView? = view
        while let current = node {
            if current.alphaValue < 0.01 || (current.layer?.opacity ?? 1) < 0.01 { return false }
            node = current.superview
        }
        return true
    }

    private static func isControl(_ view: NSView) -> Bool {
        view is NSControl || String(describing: type(of: view)).contains("FocusRingView")
    }

    private static func descendants(of view: NSView) -> [NSView] {
        view.subviews + view.subviews.flatMap(descendants(of:))
    }
}
