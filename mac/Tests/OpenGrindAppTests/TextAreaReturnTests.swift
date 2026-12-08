import AppKit
import Observation
import SwiftUI
import Testing
@testable import OpenGrindApp

/// Return in a text area (the Explain answers, a post's notes). AppKit's own handling of Return in a vertical field ends the edit and
/// selects all its words, so the next key replaced them; it showed in the Explain box. These put a real field in a real
/// window and press the keys.
@MainActor
@Suite("Text areas: Return", .serialized)
struct TextAreaReturnTests {
    @Observable final class Box {
        var text = "ab"
        var committed = 0
        var submitted = 0
    }

    struct Host: View {
        let box: Box
        let newline: Bool
        /// A chat bar: Return sends through `onSubmit`, and ⌘↩ is the window's.
        var bar = false
        @FocusState private var focused: Bool

        var body: some View {
            PromptedField("Notes", text: Binding(get: { box.text }, set: { box.text = $0 }), prompt: "Notes", axis: .vertical,
                          newlineOnReturn: newline, onCommandReturn: bar ? nil : { box.committed += 1 })
                .onSubmit { box.submitted += 1 }
                .focused($focused)
                .onAppear { focused = true }
                .padding(20)
                .frame(width: 420, height: 220)
        }
    }

    private func open(_ box: Box, newline: Bool, bar: Bool = false) async throws -> NSWindow {
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 420, height: 220), styleMask: [.titled], backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: Host(box: box, newline: newline, bar: bar))
        window.makeKeyAndOrderFront(nil)
        // The field takes the keyboard (SwiftUI's focus, or given here as a click would: in a whole run the focus came and went).
        // Each press puts the cursor at the end again, as a click after the words does.
        try await eventually("the field has the keyboard") {
            if !(window.firstResponder is NSTextView), let input = Self.textField(in: window.contentView) { window.makeFirstResponder(input) }
            return window.firstResponder is NSTextView
        }
        return window
    }

    /// The text area's own view: SwiftUI draws a vertical field as a text view of its own, a single-line one as a text field.
    private static func textField(in view: NSView?) -> NSView? {
        guard let view else { return nil }
        if let field = view as? NSTextField, field.isEditable { return field }
        if let text = view as? NSTextView, text.isEditable { return text }
        for child in view.subviews { if let field = textField(in: child) { return field } }
        return nil
    }

    /// Presses Return, then waits until `done` holds: what the key should have done. With no `done`, the press should do nothing,
    /// and a moment is left for anything it would have done.
    private func press(_ window: NSWindow, modifiers: NSEvent.ModifierFlags = [], until done: (() -> Bool)? = nil) async throws {
        // The cursor at the end again, just before the key: SwiftUI's focus can land late on a busy main thread, and a field that
        // takes focus selects all its words, so Return would replace them (seen in whole runs, 28 Nov). Not while composing.
        // And the field holding the keyboard: in a whole run its window lost its first responder now and then (28 Nov), and the
        // press then went nowhere. Given back here as a click into the field would.
        if !(window.firstResponder is NSTextView), let input = Self.textField(in: window.contentView) {
            window.makeFirstResponder(input)
        }
        if let field = window.firstResponder as? NSTextView, !field.hasMarkedText() {
            field.setSelectedRange(NSRange(location: (field.string as NSString).length, length: 0))
        }
        for type in [NSEvent.EventType.keyDown, .keyUp] {
            let event = NSEvent.keyEvent(
                with: type, location: .zero, modifierFlags: modifiers, timestamp: ProcessInfo.processInfo.systemUptime,
                windowNumber: window.windowNumber, context: nil, characters: "\r", charactersIgnoringModifiers: "\r", isARepeat: false,
                keyCode: 36)
            PromptedField.windowReceivingKeys = window
            defer { PromptedField.windowReceivingKeys = nil }
            window.sendEvent(try #require(event))
        }
        if let done {
            try await eventually({
                let field = window.firstResponder as? NSTextView
                return "the key did its work: the field holds \((field?.string ?? "no field").debugDescription), selected \(field.map { NSStringFromRange($0.selectedRange()) } ?? "-")"
            }()) { done() }
        } else {
            try await Task.sleep(for: .milliseconds(120))  // quiet: the key does nothing to the field
        }
    }

    @Test func returnAddsALineAtTheCursorAndKeepsTheWords() async throws {
        let box = Box()
        let window = try await open(box, newline: true)
        defer { window.close() }
        // Return is a new line, not select all: the line came and nothing was selected after it. That is read at the moment Return's
        // work shows, not later: SwiftUI's own focus, applied late on a busy main thread, selects the words when it lands.
        try await press(window) { box.text == "ab\n" && (window.firstResponder as? NSTextView)?.selectedRange().length == 0 }
        try await press(window) { box.text == "ab\n\n" }
        #expect(box.text == "ab\n\n")
        #expect(box.committed == 0)
    }

    /// Every PromptedField has the Return handler now, so a chat bar must still be left alone: no line added, ⌘↩ not taken.
    @Test func aChatBarKeepsReturnForSendingAndLeavesCommandReturnToTheWindow() async throws {
        let box = Box()
        let window = try await open(box, newline: false, bar: true)
        defer { window.close() }
        try await press(window) { box.submitted == 1 }
        #expect(!box.text.contains("\n"), "no line was added: \(box.text.debugDescription)")
        #expect(box.submitted == 1, "Return reached onSubmit")
        try await press(window, modifiers: .command)
        #expect(box.committed == 0 && !box.text.contains("\n"), "⌘↩ was not taken by the field")
    }

    /// Return that commits an input method's composition belongs to the field.
    @Test func returnWhileAnInputMethodComposesAddsNoLine() async throws {
        let box = Box()
        let window = try await open(box, newline: true)
        defer { window.close() }
        let field = try #require(window.firstResponder as? NSTextView)
        field.setMarkedText("に", selectedRange: NSRange(location: 1, length: 0), replacementRange: field.selectedRange())
        #expect(field.hasMarkedText())
        try await press(window)
        #expect(!box.text.contains("\n"), "Return committed the composition and added nothing: \(box.text.debugDescription)")
    }

    /// Two windows each holding a text area: Return goes to the field of the window that got the key, not the first window found.
    @Test func returnEditsTheFieldOfTheWindowThatGotTheKey() async throws {
        let other = Box(), box = Box()
        let first = try await open(other, newline: true)
        defer { first.close() }
        let window = try await open(box, newline: true)
        defer { window.close() }
        try await press(window) { box.text == "ab\n" }
        #expect(other.text == "ab", "the other window's words are as they were")
    }

    @Test func commandReturnDoesTheFieldsOwnActionAndAddsNoLine() async throws {
        let box = Box()
        let window = try await open(box, newline: true)
        defer { window.close() }
        try await press(window, modifiers: .command) { box.committed == 1 }
        #expect(box.committed == 1 && box.text == "ab", "\(box.text.debugDescription)")
    }
}
