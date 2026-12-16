import AppKit
import SwiftUI
import Testing
@testable import OpenGrindApp

/// A question's page shows its loading bars until the statement says its page has drawn (`StatementView.onDrawn`).
@MainActor @Suite("A statement says when its page has drawn", .serialized)
struct StatementDrawnTests {
    @Observable final class Shown {
        var content: StatementContent
        var drawn: StatementContent?
        init(_ content: StatementContent) { self.content = content }
    }

    struct Host: View {
        let shown: Shown
        var body: some View {
            let content = shown.content
            StatementView(content: content, onDrawn: { shown.drawn = content })
        }
    }

    /// The question is read in two steps. When the second brings the same words with a line's end fewer, the page is the same and isn't
    /// loaded again, and the new statement still has to count as drawn.
    @Test(arguments: ["Park a car.", "Park a car and charge for it."])
    func aSecondStatementIsDrawnToo(second: String) async throws {
        let shown = Shown(StatementContent(markdown: "Park a car.\n"))
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 600, height: 400), styleMask: .titled, backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: Host(shown: shown))
        window.layoutIfNeeded()
        defer { window.close() }
        try await wait { shown.drawn == shown.content }
        #expect(shown.drawn == shown.content, "the first page")
        shown.content = StatementContent(markdown: second)
        try await wait { shown.drawn == shown.content }
        #expect(shown.drawn == shown.content, "the second")
    }

    private func wait(until done: () -> Bool) async throws {
        for _ in 0 ..< 250 where !done() { try await Task.sleep(for: .milliseconds(20)) }
    }
}
