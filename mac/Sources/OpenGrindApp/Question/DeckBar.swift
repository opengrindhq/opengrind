import SwiftUI

/// Where a page is in the round it steps through, in the header row: "Question 2 of 7 · Phone screen" with Previous and Next.
/// Nothing with no round. Back leaves the round wherever it was opened, however many steps were taken.
struct DeckBar: View {
    @Bindable var app: AppModel
    let id: String

    var body: some View {
        let deck = app.deck(for: id)
        if deck.ids.count > 1, deck.showsBar, let title = deck.title {
            // On a numbered list, the number the row shows, out of the list's count.
            let counter = deck.counter(of: id) ?? (1, deck.ids.count)
            HStack(spacing: 4) {
                Text(Self.line(position: counter.place, of: counter.count, title: title, backTitle: app.backTitle))
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.label2)
                    .monospacedDigit()
                    .lineLimit(1)
                    // Words only: a double-click on them goes to the title bar behind.
                    .allowsHitTesting(false)
                    .padding(.trailing, 8)
                previous(deck)
                next(deck)
            }
            .fixedSize()
        }
    }

    /// "Question 2 of 7 · Phone screen", without the name when Back beside it already says it.
    static func line(position: Int, of count: Int, title: String, backTitle: String) -> String {
        let place = "Question \(position) of \(count)"
        return title == backTitle ? place : "\(place) · \(title)"
    }

    private func isLast(_ deck: QuestionDeck) -> Bool { deck.after(id) == nil }

    private func previous(_ deck: QuestionDeck) -> some View {
        Button {
            if let target = deck.before(id) { app.stepDeck(to: target) }
        } label: { Label("Previous", systemImage: "chevron.left") }
            .buttonStyle(.opengrind(.ghost, .small))
            .disabled(deck.before(id) == nil)
            .keyboardShortcut(.leftArrow, modifiers: [.command, .option])
            .help("Previous question (⌥⌘←)")
            .accessibilityLabel("Previous question")
    }

    private func next(_ deck: QuestionDeck) -> some View {
        let done = isLast(deck)
        return Button {
            if let target = deck.after(id) { app.stepDeck(to: target) } else { app.back() }
        } label: {
            Label { Text(done ? "Done" : "Next") } icon: { Image(systemName: "chevron.right") }
                .labelStyle(TrailingIcon())
        }
            .buttonStyle(.opengrind(.ghost, .small, flush: .trailing))
            .keyboardShortcut(.rightArrow, modifiers: [.command, .option])
            .help(done ? "Back to \(app.backTitle)" : "Next question (⌥⌘→)")
            .accessibilityLabel(done ? "Done, back to \(app.backTitle)" : "Next question")
    }

    /// "Next ›": the arrow after the word, the way it points.
    private struct TrailingIcon: LabelStyle {
        func makeBody(configuration: Configuration) -> some View {
            HStack(spacing: 5) {
                configuration.title
                configuration.icon
            }
        }
    }
}
