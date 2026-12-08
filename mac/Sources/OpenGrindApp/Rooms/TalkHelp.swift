import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Help on a card or a story: the page joins through the same seam as a practice room, but makes no
/// attempt. Talk only: no code, no board, no tests, no hints. The help room shows the card or the story's fields in place of the
/// editor; Back, Turn off help and Finish all just show the page again, and the help session is kept for next time.
enum TalkPlace {
    case card(CardHelp)
    case story(StoryHelp)
}

/// A card under help: its question, its answer hidden until Reveal, and its marks as they were. The help room's Reveal is the card's
/// own: it is told to the teacher as the solution shown, and the panel opens revealed when help leaves. Help never marks the card.
@MainActor @Observable
final class CardHelp: HelpedAttempt {
    let card: Card
    private(set) var isRevealed: Bool
    @ObservationIgnored private weak var app: AppModel?
    @ObservationIgnored private var link: HelpLink?
    private var isHelpOn = false

    init(card: Card, revealed: Bool, app: AppModel) {
        self.card = card
        isRevealed = revealed
        self.app = app
    }

    var helpQuestionID: String { card.id }
    var helpIsRandom: Bool { false }
    var helpDossier: ProblemDossier? { .card(card, topics: app?.entry(card.id)?.topics ?? []) }
    var helpLanguage: CodeLanguage { app?.settings.interview.language ?? .python }
    var acceptsHelp: Bool { !isHelpOn }

    func helpSeed(earlier: [HelpSeed.EarlierHelp], past: [HelpSeed.PastAttempt]) async -> HelpSeed {
        let mark = app?.rooms.marks[card.id]
        return HelpSeed(code: "", solutionShownAt: isRevealed ? 0 : nil, earlier: earlier, past: past,
                        talk: .init(lastMark: mark?.mark.title, timesMarked: mark?.seen ?? 0, markedAt: mark?.at))
    }

    var helpHandover: HelpHandover { HelpHandover(talk: .card(self)) }

    func helpJoined(_ link: HelpLink) {
        isHelpOn = true
        self.link = link
    }

    func hintGiven(level: Int) {}
    func helpRun(code: String, result: RunResult) {}

    func helpEnded(_ back: HelpHandback) async {
        isHelpOn = false
        link = nil
        // The panel is drawn afresh under the room: it opens this card as help left it.
        if isRevealed { app?.cardRevealedInHelp = card.id }
    }

    func helpSessionSaved(_ id: String?) {}

    /// Reveal in the help room: the answer shows, and the teacher may go over it.
    func reveal() {
        guard !isRevealed else { return }
        isRevealed = true
        app?.cardRevealedInHelp = card.id
        link?.solutionShown()
    }

    /// What heads the card in the room: its subject and its sub-topic, as the catalog names them.
    var eyebrow: String? {
        guard let app, let entry = app.entry(card.id) else { return nil }
        var names: [String] = []
        for name in [app.cardEyebrow(entry, .subject), app.cardEyebrow(entry, .topic)].compactMap({ $0 }) where !names.contains(name) {
            names.append(name)
        }
        return names.isEmpty ? nil : names.joined(separator: " · ")
    }

    /// The mark the card has now, ringed on its button as the panel rings it.
    var lastMark: CardMark? { app?.rooms.marks[card.id]?.mark }

    /// A mark is being saved and help is ending: the buttons wait.
    private(set) var isMarking = false

    /// A mark in the help room, the person's own as on the panel: it is saved, help ends, and the list steps on to the next card
    /// as a mark in the panel does. Only once the answer has been seen.
    func mark(_ mark: CardMark) {
        guard isRevealed, !isMarking, let app else { return }
        isMarking = true
        Task { [card] in
            await app.markCardInHelp(mark, card: card.id)
            isMarking = false
        }
    }
}

/// A story question under help: the story's own fields, written in the help room as on the page. A story already on the question is
/// edited (its unsaved changes, as the page keeps them); otherwise the question's draft is. Every change goes to the teacher, as code
/// does in a coding room, and back to the page's own keeping, so leaving help loses nothing.
@MainActor @Observable
final class StoryHelp: HelpedAttempt {
    let question: StoryQuestion
    /// The saved story being edited; nil while the fields are the question's draft.
    private(set) var saved: Story?
    var title: String { didSet { changed() } }
    var situation: String { didSet { changed() } }
    var action: String { didSet { changed() } }
    var result: String { didSet { changed() } }
    @ObservationIgnored private weak var app: AppModel?
    /// The help room's feed to the session: each change, as `TalkNotes.storyText` writes the fields. Nil while help is off.
    @ObservationIgnored var fed: ((String) -> Void)?
    private var isHelpOn = false

    init(question: StoryQuestion, rooms: RoomsModel, app: AppModel?) {
        self.question = question
        self.app = app
        // With several stories on the question, the one with unsaved changes (they would otherwise be hidden here and unseen by the
        // teacher), else the first.
        let saved = Self.edited(in: rooms)
        self.saved = saved
        othersAttached = rooms.attached.count - (saved == nil ? 0 : 1)
        if let saved {
            let story = rooms.edits[saved.id] ?? saved
            title = story.title; situation = story.situation; action = story.action; result = story.result
        } else {
            let draft = rooms.drafts[question.id] ?? StoryDraft()
            title = draft.title; situation = draft.situation; action = draft.action; result = draft.result
        }
    }

    /// The story help edits: the attached one with unsaved changes, else the first; nil when none is attached.
    static func edited(in rooms: RoomsModel) -> Story? {
        rooms.attached.first { rooms.edits[$0.id] != nil } ?? rooms.attached.first
    }

    /// How many other stories the question has, which help leaves alone.
    let othersAttached: Int

    /// What the room says it is editing: the question's draft, the one story, or which of several.
    var heading: String {
        guard let saved else { return "Your story" }
        return othersAttached > 0 ? "Editing \"\(saved.title)\", one of \(othersAttached + 1) stories on this question" : "Your story"
    }

    /// The fields as the engine reads them.
    var text: String { TalkNotes.storyText(title: title, situation: situation, action: action, result: result) }

    var helpQuestionID: String { question.id }
    var helpIsRandom: Bool { false }
    var helpDossier: ProblemDossier? { .story(question, topics: app?.entry(question.id)?.topics ?? []) }
    var helpLanguage: CodeLanguage { app?.settings.interview.language ?? .python }
    var acceptsHelp: Bool { !isHelpOn }

    func helpSeed(earlier: [HelpSeed.EarlierHelp], past: [HelpSeed.PastAttempt]) async -> HelpSeed {
        HelpSeed(code: text, earlier: earlier, past: past, talk: .init(storyAttached: saved != nil))
    }

    var helpHandover: HelpHandover { HelpHandover(code: text, talk: .story(self)) }

    func helpJoined(_ link: HelpLink) { isHelpOn = true }
    func hintGiven(level: Int) {}
    func helpRun(code: String, result: RunResult) {}

    func helpEnded(_ back: HelpHandback) async {
        isHelpOn = false
        fed = nil
    }

    func helpSessionSaved(_ id: String?) {}

    /// Whether the fields differ from what is saved: a draft with anything in it, or a saved story changed.
    var hasChanges: Bool {
        guard let saved else { return !StoryDraft(title: title, situation: situation, action: action, result: result).isEmpty }
        return [title, situation, action, result] != [saved.title, saved.situation, saved.action, saved.result]
    }

    /// Save in the help room, as the page's own Save does. True when it was saved.
    @discardableResult
    func save() -> Bool {
        guard let rooms = app?.rooms else { return false }
        if var story = saved {
            story.title = title; story.situation = situation; story.action = action; story.result = result
            guard rooms.update(story) else { return false }
            saved = rooms.attached.first { $0.id == story.id } ?? story
            return true
        }
        guard rooms.saveNewStory(title: title, situation: situation, action: action, result: result) else { return false }
        // Saved, it is on the question now: from here the fields edit it.
        saved = rooms.attached.first
        // An empty name is saved as the question's.
        if let name = saved?.title, name != title { title = name }
        return true
    }

    private func changed() {
        if let rooms = app?.rooms {
            if var story = saved {
                story.title = title; story.situation = situation; story.action = action; story.result = result
                rooms.edits[story.id] = hasChanges ? story : nil
            } else {
                let draft = StoryDraft(title: title, situation: situation, action: action, result: result)
                rooms.drafts[question.id] = draft.isEmpty && draft.title.isEmpty ? nil : draft
            }
            rooms.keepDraftsSoon()
        }
        fed?(text)
    }
}

extension SetupModel {
    /// The help sheet's line under its title: a practice room's attempt, or a card or a story, which have no code, or a drawing.
    var helpSubtitle: String {
        switch helpFor {
        case is CardHelp, is StoryHelp: "\(interviewerName) looks at your work and asks questions to get you moving."
        default: helpFor?.helpDesign != nil
            ? "\(interviewerName) looks at your work and asks questions to get you moving."
            : "\(interviewerName) looks at your code and runs and asks questions to get you moving."
        }
    }
}

extension AppModel {
    /// The panel opens `card`: whether it comes back revealed from help. Read once a card that exists has opened. Opening nothing, or
    /// a card that isn't there, leaves it for the card help returns to.
    func takeCardRevealedInHelp(opening card: String?, exists: Bool) -> Bool {
        guard let card, exists else { return false }
        defer { cardRevealedInHelp = nil }
        return cardRevealedInHelp == card
    }

    /// Whether Ask Sam is offered on a card or a story question: it is in the catalog, and no help is starting or on.
    func offersHelp(on question: String) -> Bool {
        entry(question) != nil && helpStart == nil && interview == nil && !progressIsReadOnly
    }
}

/// The help button, the same in every place that offers it: "Ask <teacher>", the app's AI mark in its accent
/// colour on a secondary button, and one tooltip.
struct AskTeacherButton: View {
    var offered = true
    /// Medium everywhere but on a revealed card, where it sits on a line of small text above the marks.
    var size: OpenGrindButtonStyle.Size = .medium
    let action: () -> Void

    var body: some View {
        if offered {
            Button(action: action) {
                Label {
                    Text("Ask \(AppModel.current?.settings.interview.interviewerName ?? "Sam")")
                } icon: {
                    Image(systemName: "sparkles").foregroundStyle(Palette.accentText)
                }
            }
            .buttonStyle(.opengrind(.secondary, size))
            .fixedSize()
            .help("An AI teacher looks at your work and helps you find the next step. It won't give you the solution.")
        }
    }
}

/// The help room's middle on a card or a story, where a coding room has its editor: the card or the story at reading width, and
/// the room's dock (the microphone and Mute, or the reply field) over its foot, as the editor and the board have it.
struct TalkHelpArea: View {
    let place: TalkPlace
    @Bindable var model: InterviewModel

    /// Room under the text for the dock floating over its foot.
    static let dockReserve: CGFloat = 96

    var body: some View {
        ZStack(alignment: .bottom) {
            ScrollView {
                Group {
                    switch place {
                    case .card(let card): CardHelpView(card: card, teacher: model.setup.interviewerName)
                    case .story(let story): StoryHelpView(story: story)
                    }
                }
                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                .padding(.horizontal, 24)
                .padding(.top, model.isCardHelp ? 56 : 24)
                .padding(.bottom, Self.dockReserve)
                .frame(maxWidth: .infinity, alignment: .top)
            }
            ControlDock(model: model)
                .padding(.bottom, 16)
        }
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
    }
}

/// The help room's centre on a card or a story, where another room has its stages: what help is on.
struct TalkHelpCapsule: View {
    let place: TalkPlace

    var body: some View {
        HStack(spacing: 7) {
            Image(systemName: "sparkles").font(.ui(11, .semibold)).foregroundStyle(Palette.accentText)
            Text("Help").font(.ui(12.5, .semibold)).foregroundStyle(Palette.label)
            Text(on).font(.ui(12.5)).foregroundStyle(Palette.label2)
        }
        .padding(.horizontal, 12)
        .frame(height: 28)
        .background(Palette.panel, in: Capsule())
        .overlay(Capsule().strokeBorder(Palette.line, lineWidth: 1))
        .fixedSize()
        // Words only: a double-click on it goes to the title bar behind.
        .allowsHitTesting(false)
    }

    private var on: String {
        switch place {
        case .card: "on this card"
        case .story: "on your story"
        }
    }
}

/// The card in the help room: the question, the answer behind its own Reveal, and once it is seen the marks.
private struct CardHelpView: View {
    let card: CardHelp
    let teacher: String

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            if let eyebrow = card.eyebrow {
                SectionLabel(eyebrow).lineLimit(1)
            }
            CardTextView(source: card.card.statement, font: .ui(card.isRevealed ? 22 : 26, .bold), spacing: 8, lineSpacing: 2)
                .tracking(-0.5)
            if card.isRevealed {
                Hairline()
                CardTextView(source: card.card.answer)
                CardKeyPoints(points: card.card.points)
                CardHelpMarks(card: card)
                    .padding(.top, 8)
            } else {
                Text("Talk it through with \(teacher). Reveal the answer when you want to check yourself.")
                    .font(.ui(13.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
                HStack(spacing: 12) {
                    Button { card.reveal() } label: {
                        Label("Reveal the answer", systemImage: "eye")
                    }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .fixedSize()
                    Text("\(teacher) will know you've seen it.")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                }
                .padding(.top, 10)
            }
        }
    }
}

/// The marks under a revealed card in the help room. A mark here ends help, as a mark in the panel moves on.
private struct CardHelpMarks: View {
    let card: CardHelp

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            Text("How well did you know it?")
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
            CardMarkRow(last: card.lastMark, showsKeys: false) { card.mark($0) }
                .disabled(card.isMarking)
            Text("Marking saves it, ends help and goes on to the next card.")
                .font(.ui(12))
                .foregroundStyle(Palette.label3)
        }
        .padding(14)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// The story's own fields, as its page has them.
private struct StoryHelpView: View {
    @Bindable var story: StoryHelp
    @State private var justSaved = false

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text(story.heading).font(.ui(14, .semibold)).foregroundStyle(Palette.label)
            PromptedField("A name you'll know it by", text: $story.title, prompt: "A name you'll know it by")
            StoryParts(situation: $story.situation, action: $story.action, result: $story.result)
            HStack(spacing: 10) {
                Spacer()
                if justSaved {
                    Label("Saved", systemImage: "checkmark").font(.ui(12, .medium)).foregroundStyle(Palette.positive)
                }
                Button(story.saved == nil ? "Save story" : "Save changes") {
                    justSaved = story.save()
                }
                .buttonStyle(.opengrind(.primary, .small))
                .disabled(!story.hasChanges)
            }
        }
        .onChange(of: story.text) { justSaved = false }
    }
}
