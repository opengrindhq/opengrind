import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Where you stand on a question that is never solved: a Behavioural question's story, a Fundamentals card's mark. A row shows
/// this in place of the solved circle and the difficulty, which mean nothing for them.
enum RoomState: Equatable {
    case story(written: Bool)
    case card(CardMark?)

    /// What a row says.
    var title: String {
        switch self {
        case .story(let written): written ? "Written" : "Not written"
        case .card(let mark): mark?.title ?? "Not seen"
        }
    }

    /// The same, standing on its own in a tooltip or for VoiceOver.
    var description: String {
        switch self {
        case .story(let written): written ? "Story written" : "No story yet"
        case .card(let mark): mark.map { "Marked \($0.title)" } ?? "Not seen"
        }
    }

    var ink: Color {
        switch self {
        case .story(let written): written ? Palette.positive : Palette.label3
        case .card(let mark): mark?.ink ?? Palette.label3
        }
    }
}

extension CardMark {
    var ink: Color {
        switch self {
        case .knew: Palette.positive
        case .partly: Palette.warning
        case .not: Palette.negative
        }
    }

    var fill: Color {
        switch self {
        case .knew: Palette.positiveFill
        case .partly: Palette.warningFill
        case .not: Palette.negativeFill
        }
    }
}

extension AppModel {
    /// A story's or a card's own state; nil for a question you solve. `domain` is the question's (`CatalogEntry.domain`).
    func roomState(of id: String, domain: String?) -> RoomState? {
        switch domain {
        case "behavioural": .story(written: rooms.questionsWithStory.contains(id))
        case "fundamentals": .card(rooms.marks[id]?.mark)
        default: nil
        }
    }

    /// Whether a question counts as done in a list's count: solved, a story written for it, or a card you knew.
    func isDone(_ id: String) -> Bool { workFacts.isDone(id) }
}

/// A question's circle in a row: your status, or for a story or a card its own state, drawn as Explore draws it.
struct QuestionGlyph: View {
    let app: AppModel
    let id: String
    let domain: String?
    /// The status the row already read; else asked for here.
    var status: QuestionStatus?
    var reported = false
    var size: CGFloat = 16

    var body: some View {
        switch app.roomState(of: id, domain: domain) {
        case .story(let written)?:
            StatusGlyph(status: written ? .solved : .none, size: size, label: RoomState.story(written: written).description)
        case .card(.not)?:
            ZStack {
                Circle().strokeBorder(Palette.negative, lineWidth: 1.5)
                Circle().fill(Palette.negative).padding(size * 0.31)
            }
            .frame(width: size, height: size)
            .help(RoomState.card(.not).description)
            .accessibilityElement(children: .ignore)
            .accessibilityLabel(RoomState.card(.not).description)
        case .card(let mark)?:
            StatusGlyph(status: mark == .knew ? .solved : mark == .partly ? .attempted : .none, size: size, label: RoomState.card(mark).description)
        case nil:
            StatusGlyph(status: status ?? app.status(of: id), reported: reported, size: size)
        }
    }
}

/// A story's or a card's state as a word, where a question's difficulty would be.
struct RoomStateLabel: View {
    let state: RoomState

    var body: some View {
        Text(state.title)
            .font(.ui(11.5, .medium))
            .foregroundStyle(state.ink)
            .lineLimit(1)
            .fixedSize()
            .help(state.description)
    }
}
