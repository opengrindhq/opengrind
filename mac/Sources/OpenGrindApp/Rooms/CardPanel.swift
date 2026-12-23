import AppKit
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The card in the panel: read once when it opens, with its answer hidden until revealed.
@MainActor @Observable
final class CardPanelModel {
    private(set) var card: Card?
    /// The card asked for isn't in the catalog.
    private(set) var isMissing = false
    private(set) var isRevealed = false
    /// What the person typed as their own answer before revealing, to compare with the real one. Kept while this card is open and
    /// never saved: another card, or leaving, forgets it.
    var answer = ""
    /// The answer box has the keyboard.
    var isTyping = false
    /// Help on the open card, made when Ask Sam is pressed and kept while its sheet is up.
    @ObservationIgnored private(set) var help: CardHelp?
    /// The marks given since the panel opened on this set, for the set's card at its end.
    private(set) var pass = CardPass()
    /// "Knew it · 8 of 20 known in this set" over the next card, for a moment after Knew it. Partly and Didn't know show none.
    private(set) var knewStrip: KnewStrip?
    /// The set's last card was marked: its card when every card is known, else the plain count, in place of the card.
    private(set) var ending: CardSetEnd?
    /// The set's card has drawn its moment, so coming back to it doesn't play it again.
    var endingDrawn = false

    /// The strip's count, and which Knew it it is for, so a later one starts its own few seconds.
    struct KnewStrip: Equatable {
        var count: CardSetCount
        var id: Int
    }

    /// `revealed`: the card comes back from a help room where its answer was revealed. With no card the panel has closed, and the
    /// pass through its set ends.
    func show(_ id: String?, rooms: RoomsModel, revealed: Bool = false) {
        isRevealed = revealed
        answer = ""
        isTyping = false
        help = nil
        ending = nil
        guard let id else {
            card = nil
            isMissing = false
            startPass()
            return
        }
        card = rooms.card(id)
        isMissing = card == nil
    }

    /// Reveal and the marks share a spot, so the second click of a double-click would land on what the first put there. `click` is the
    /// event being handled.
    func toggleReveal(click: NSEvent? = nil) {
        let click = click ?? NSApplication.shared.currentEvent
        if card != nil, !RowClick.isSecond(of: click) {
            isRevealed.toggle()
            if isRevealed { isTyping = false }
        }
    }

    /// ⌘↩: shows the answer, from the answer box or anywhere else. It only ever shows, so pressing it again leaves the answer up.
    func reveal() {
        guard card != nil, !isRevealed else { return }
        isRevealed = true
        isTyping = false
    }

    /// Whether the bare keys (arrows, Space, Return, Esc, and 1 2 3 for the marks) do anything. While an answer is being typed they
    /// are letters, not commands.
    var bareKeysAct: Bool { !isTyping }

    /// Ask Sam on the open card: help joins it with the answer as the panel shows it.
    func askForHelp(app: AppModel) {
        guard let card else { return }
        let help = CardHelp(card: card, revealed: isRevealed, app: app)
        self.help = help
        app.askForHelp(help)
    }

    /// A mark needs the answer seen, and a set that has ended takes none. True when it was saved; the pass notes it.
    func mark(_ mark: CardMark, card id: String, rooms: RoomsModel) -> Bool {
        guard isRevealed, ending == nil, card?.id == id, rooms.mark(mark, card: id) else { return false }
        pass.note(mark, card: id)
        return true
    }

    /// After a mark with a card still to come: Knew it puts up the set's count, anything else takes it down.
    func noteStep(_ mark: CardMark, count: CardSetCount) {
        knewStrip = mark == .knew ? KnewStrip(count: count, id: (knewStrip?.id ?? 0) + 1) : nil
    }

    /// The strip folds away. `id` is the one that asked, so an older one's few seconds don't take down a newer strip.
    func foldStrip(_ id: Int) {
        if knewStrip?.id == id { knewStrip = nil }
    }

    /// The set's last card was marked. The answer hides, so no mark key acts on it again.
    func end(_ end: CardSetEnd) {
        ending = end
        endingDrawn = false
        knewStrip = nil
        isRevealed = false
        isTyping = false
    }

    /// A new pass: the panel closed, or the next set opened.
    func startPass() {
        pass = CardPass()
        knewStrip = nil
        ending = nil
    }
}

/// What the set a card panel steps through is called where it was opened, and the set after it, for the set's card. A list's name comes
/// from its deck; Explore names its subject.
struct CardSetNaming {
    var name: String?
    var next: CardNextSet?
}

/// The set after this one, and how to open it.
struct CardNextSet {
    var name: String
    var open: () -> Void
}

/// A list and, beside it, the card opened from it. The list stays where it is. Opens with no animation: moving the column frame by
/// frame would lay the table out again on every one. ↑ ↓ step, Space shows or hides the answer, 1 2 3 mark, Return and
/// Esc close.
struct CardPanelSplit<Main: View>: View {
    @Bindable var app: AppModel
    /// Off while a field on the page has the keyboard: the bare keys are for typing.
    var keysEnabled: Bool
    /// Told which card is open, when the page comes up and whenever that changes.
    var changed: ((String?) -> Void)?
    /// A rule across the top of the card. Off where the panel starts at the page's own top, with nothing above it to rule off.
    var ruleAboveCard: Bool
    /// What heads the open card: the page's own word for where it sits.
    var eyebrow: CardEyebrow
    /// The set's name and the next set, asked for when a set ends.
    var cardSet: () -> CardSetNaming
    /// Built once by the page, so a step redraws the panel and not every row beside it.
    let main: Main
    @State private var panel = CardPanelModel()
    @State private var flagSheetUp = false
    @State private var pageWidth: CGFloat = 0
    @Environment(\.panelTopIsTitleBar) private var panelTopIsTitleBar

    init(app: AppModel, keysEnabled: Bool = true, ruleAboveCard: Bool = true, eyebrow: CardEyebrow = .topic,
         cardSet: @escaping () -> CardSetNaming = { CardSetNaming() }, changed: ((String?) -> Void)? = nil, @ViewBuilder main: () -> Main) {
        self.app = app
        self.eyebrow = eyebrow
        self.cardSet = cardSet
        self.keysEnabled = keysEnabled
        self.ruleAboveCard = ruleAboveCard
        self.changed = changed
        self.main = main()
    }

    var body: some View {
        let open = app.openCardID
        ResizableSplit(width: .cardPanel, showsSide: open != nil, name: "the card") {
            main
                .environment(\.widthBesidePanel, open == nil ? 0 : pageWidth)
                .environment(\.listPageWidth, pageWidth)
        } side: {
            if let open {
                VStack(spacing: 0) {
                    if ruleAboveCard { Hairline() }
                    CardPanel(app: app, id: open, model: panel, eyebrow: eyebrow, topIsTitleBar: !ruleAboveCard && panelTopIsTitleBar,
                              flagSheet: { flagSheetUp = $0 }, mark: { app.markCard($0, in: panel, set: cardSet()) },
                              nextSet: {
                                  guard let next = cardSet().next else { return }
                                  panel.startPass()
                                  next.open()
                              })
                }
                .background(Palette.panel)
            }
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { pageWidth = $0 }
        .background { if open != nil, keysEnabled, panel.bareKeysAct, !flagSheetUp, !app.isSheetUp, app.searchBox == nil { keys } }
        .onChange(of: open, initial: true) { _, card in
            let revealed = app.takeCardRevealedInHelp(opening: card, exists: card.map { app.rooms.card($0) != nil } ?? false)
            panel.show(card, rooms: app.rooms, revealed: revealed)
            changed?(card)
        }
        .onChange(of: CardTourRequest.shared.reveals) { _, reveals in
            if reveals, !panel.isRevealed { panel.toggleReveal() }
        }
    }

    /// The bare keys, away from the pointer and the accessibility tree. They run before the first responder sees the key.
    private var keys: some View {
        ZStack {
            key(.upArrow) { app.stepCard(by: -1) }
            key(.downArrow) { app.stepCard(by: 1) }
            key(.space) { panel.toggleReveal() }
            key(.return) { app.closeCard() }
            key(.escape) { app.closeCard() }
            if panel.isRevealed {
                ForEach(Array(CardMark.allCases.enumerated()), id: \.element) { index, mark in
                    key(KeyEquivalent(Character("\(index + 1)"))) { app.markCard(mark, in: panel, set: cardSet()) }
                }
            }
        }
        .frame(width: 0, height: 0)
        .opacity(0)
        .allowsHitTesting(false)
        .accessibilityHidden(true)
    }

    private func key(_ key: KeyEquivalent, _ action: @escaping () -> Void) -> some View {
        Button(action: action) { Color.clear.frame(width: 0, height: 0) }
            .buttonStyle(.plain)
            .keyboardShortcut(key, modifiers: [])
    }
}

/// What heads an open card.
enum CardEyebrow {
    /// Its subject, as Explore's column of subjects names it, so the panel is tied to the row lit there. Explore shows the sub-topic
    /// nowhere else.
    case subject
    /// Its sub-topic. A list's own title already says the subject, and the list doesn't say the sub-topic.
    case topic
}

extension AppModel {
    /// The name that heads a card, or nil when the catalog doesn't name it: a raw id is never shown.
    func cardEyebrow(_ entry: CatalogEntry?, _ eyebrow: CardEyebrow) -> String? {
        guard let topic = entry?.topics.first, let repo else { return nil }
        switch eyebrow {
        case .subject: return repo.topicGroupName(topic)
        case .topic: return repo.topicName(topic)
        }
    }
}

extension EnvironmentValues {
    /// The whole page's width while a panel has taken part of it; 0 with no panel open.
    @Entry var widthBesidePanel: CGFloat = 0
    /// The width a list's page has, set above the list so a live resize redraws only the rows on screen.
    @Entry var listPageWidth: CGFloat = 0
}

/// What sits above a list's rows in a `CardPanelSplit`. It stays as tall as it is with the panel shut, so opening a card moves no row
/// under the pointer. In the narrower column its text gives up lines instead.
struct KeepsHeightBesidePanel<Content: View>: View {
    @Environment(\.widthBesidePanel) private var page
    @ViewBuilder let content: Content

    var body: some View {
        HeightAtWidth(width: page) { content }
    }
}

/// Takes the width it is offered and the height its content has at `width`. At 0, just its content's size.
struct HeightAtWidth: Layout {
    let width: CGFloat

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout Void) -> CGSize {
        guard let view = subviews.first else { return .zero }
        var size = view.sizeThatFits(proposal)
        if width > 0 { size.height = view.sizeThatFits(ProposedViewSize(width: width, height: proposal.height)).height }
        return size
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout Void) {
        subviews.first?.place(at: bounds.origin, anchor: .topLeading, proposal: ProposedViewSize(bounds.size))
    }
}

/// A card: where it is in the list, Flag and Add to list, the question, and once revealed the answer. Reveal and the marks sit
/// below the text in a fixed place, so a long answer never pushes them off the window.
private struct CardPanel: View {
    @Bindable var app: AppModel
    let id: String
    @Bindable var model: CardPanelModel
    let eyebrow: CardEyebrow
    /// The panel starts at the window's top row (Explore with the sidebar shown), so its own top row is part of the title bar.
    let topIsTitleBar: Bool
    let flagSheet: (Bool) -> Void
    let mark: (CardMark) -> Void
    /// The set's card's Next set.
    let nextSet: () -> Void
    @State private var askedAt: AskedAtRead?
    @FocusState private var answerFocused: Bool
    @Environment(\.reducesMotion) private var reduceMotion

    var body: some View {
        // A catalog read, so once for each drawing.
        let entry = app.entry(id)
        let subject = app.flagSubject(id)
        VStack(alignment: .leading, spacing: 0) {
            CardPanelTopRow(app: app, id: id, subject: subject, flagSheet: flagSheet)
                .background { glow }
                // Over the panel's fill. Lower in the window, as on a list's page, the row never moves the window.
                .background { if topIsTitleBar { Color.clear.titleBarRow(height: CardPanelTopRow.height) } }
            Hairline()
            if model.isMissing {
                EmptyNote(systemImage: "questionmark.square.dashed", title: "This card isn't here",
                          message: "It may have been renamed or removed since this page was opened.")
                    .padding(.top, 40)
                    .frame(maxWidth: .infinity)
                Spacer(minLength: 0)
            } else if let ending = model.ending {
                let animates = !reduceMotion && !model.endingDrawn
                ScrollView {
                    CardSetEndView(end: ending, animates: animates, nextSet: nextSet, back: { app.closeCard() })
                        .onAppear { model.endingDrawn = true }
                }
            } else if let card = model.card, card.id == id {
                if let strip = model.knewStrip {
                    KnewStripView(count: strip.count, animates: !reduceMotion)
                        .id(strip.id)
                        .transition(reduceMotion ? .identity : .opacity.combined(with: .offset(y: -4)))
                        .task(id: strip.id) {
                            try? await Task.sleep(for: .seconds(3))
                            guard !Task.isCancelled else { return }
                            withAnimation(reduceMotion ? nil : .easeOut(duration: 0.25)) { model.foldStrip(strip.id) }
                        }
                }
                ScrollView { question(card, entry: entry, subject: subject) }
                    .id(id)
                if let problem = app.rooms.problem {
                    NoticeBar(tone: .warning, text: problem) { EmptyView() }
                        .padding(.horizontal, 16)
                        .padding(.vertical, 8)
                }
                Hairline()
                footer(card)
            } else {
                Spacer(minLength: 0)
            }
        }
        .task(id: id) {
            let read = await app.askedAt(id)
            if !Task.isCancelled { askedAt = read }
        }
    }

    /// The top row's soft green while a moment shows: the strip after Knew it, or the set's card.
    @ViewBuilder private var glow: some View {
        if let strip = model.knewStrip {
            SolveGlow(animates: !reduceMotion).id(strip.id)
        } else if case .done? = model.ending {
            SolveGlow(animates: !reduceMotion && !model.endingDrawn)
        }
    }

    // MARK: The question

    private func question(_ card: Card, entry: CatalogEntry?, subject: QuestionFlagSubject?) -> some View {
        VStack(alignment: .leading, spacing: 14) {
            if let name = app.cardEyebrow(entry, eyebrow) {
                SectionLabel(name)
                    .lineLimit(1)
            }
            CardTextView(source: card.statement, font: .ui(20, .bold), spacing: 8, lineSpacing: 2)
                .tracking(-0.4)
            if let subject { QuestionFlagLine(app: app, subject: subject) }
            if model.isRevealed {
                // The person's own words stay above the real answer, to compare with it.
                if !model.answer.isEmpty {
                    VStack(alignment: .leading, spacing: 6) {
                        SectionLabel("Your answer")
                        Text(model.answer)
                            .font(.ui(13.5))
                            .foregroundStyle(Palette.label2)
                            .textSelection(.enabled)
                            .fixedSize(horizontal: false, vertical: true)
                            .padding(10)
                            .frame(maxWidth: .infinity, alignment: .leading)
                            .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
                        SectionLabel("The answer").padding(.top, 6)
                    }
                }
                CardTextView(source: card.answer)
                CardKeyPoints(points: card.points)
            } else {
                VStack(alignment: .leading, spacing: 6) {
                    Text("Answer it in your own words first, out loud or in your head. Then reveal and check.")
                    if let last = app.rooms.marks[card.id] { CardLastMark(record: last) }
                }
                .font(.ui(13))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
                // Typing it is optional: it comes up beside the real answer once revealed, and is not kept.
                PromptedField("Your answer", text: $model.answer, prompt: "Or type it here, then reveal to compare (⌘↩). It isn't saved.",
                              axis: .vertical, newlineOnReturn: true)
                    .lineLimit(3...)
                    .focused($answerFocused)
                    .onChange(of: answerFocused) { _, typing in model.isTyping = typing }
                    // A card switched while the box has the keyboard keeps the box (and the keyboard): `show` rested the flag, so it follows the focus again.
                    .onChange(of: id) { _, _ in model.isTyping = answerFocused }
                    .onChange(of: model.card?.id) { _, _ in model.isTyping = answerFocused }
            }
            AskedAtSection(app: app, id: id, read: askedAt, place: .card)
                .padding(.top, 4)
        }
        .padding(16)
        .frame(maxWidth: .infinity, alignment: .topLeading)
    }

    // MARK: Footer

    /// Reveal the answer before, with Ask Sam at the row's end; after, the three marks across the whole row under a line that asks
    /// how it went, with Ask Sam at that line's end.
    private func footer(_ card: Card) -> some View {
        Group {
            if model.isRevealed {
                VStack(alignment: .leading, spacing: 10) {
                    HStack(spacing: 8) {
                        Text("How well did you know it?")
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label3)
                        Spacer(minLength: 8)
                        AskTeacherButton(offered: app.offersHelp(on: card.id), size: .small) {
                            model.askForHelp(app: app)
                        }
                    }
                    .frame(minHeight: 28)
                    CardMarkRow(last: app.rooms.marks[card.id]?.mark) { mark($0) }
                }
            } else {
                HStack(spacing: 8) {
                    RevealRow(onCommandReturn: { model.reveal() }) { model.toggleReveal() }
                    AskTeacherButton(offered: app.offersHelp(on: card.id)) {
                        model.askForHelp(app: app)
                    }
                }
                .frame(minHeight: 36)
            }
        }
        .padding(.horizontal, 16)
        .padding(.top, model.isRevealed ? 12 : 16)
        .padding(.bottom, 16)
    }
}

/// "Knew it · 8 of 20 known in this set" over the next card, with the set's bar. It sits above the card's text, so Reveal stays where it is.
private struct KnewStripView: View {
    let count: CardSetCount
    let animates: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: 7) {
            HStack(spacing: 8) {
                DrawnCheck(size: 16, animates: animates)
                Text("Knew it").font(.ui(12.5, .semibold)).foregroundStyle(Palette.label)
                Text(count.line).font(.ui(12.5)).foregroundStyle(Palette.label2).monospacedDigit().lineLimit(1)
                Spacer(minLength: 0)
            }
            MomentBar(fraction: count.fraction)
        }
        .padding(.horizontal, 12)
        .padding(.top, 9)
        .padding(.bottom, 10)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.positive.opacity(0.2), lineWidth: 1))
        .shadow(color: .black.opacity(0.08), radius: 10, y: 4)
        .padding(.horizontal, 12)
        .padding(.top, 8)
        .accessibilityElement(children: .combine)
    }
}

/// Where the card was, once a set's last card is marked: "Set done" when every card is known, else the plain count.
private struct CardSetEndView: View {
    let end: CardSetEnd
    let animates: Bool
    let nextSet: () -> Void
    let back: () -> Void

    var body: some View {
        switch end {
        case .partly(let count):
            Text(count.line)
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
                .monospacedDigit()
                .padding(16)
                .frame(maxWidth: .infinity, alignment: .leading)
        case .done(let done):
            VStack(alignment: .leading, spacing: 14) {
                SolveHeadline(word: done.headline, quiet: nil, animates: animates)
                Text(done.known).font(.ui(15, .semibold)).foregroundStyle(Palette.label).monospacedDigit().padding(.top, -4)
                MomentBar(fraction: done.count.fraction, height: 5)
                VStack(alignment: .leading, spacing: 7) {
                    ForEach(done.facts, id: \.self) { line in
                        HStack(spacing: 7) {
                            Image(systemName: "checkmark").font(.ui(10.5, .semibold)).foregroundStyle(Palette.positive)
                            Text(line).font(.ui(13)).foregroundStyle(Palette.label2)
                        }
                    }
                    if let name = done.name { Text(name).font(.ui(13)).foregroundStyle(Palette.label3).lineLimit(1) }
                }
                VStack(spacing: 8) {
                    if let next = done.next {
                        Button(action: nextSet) {
                            HStack(spacing: 10) {
                                Text("Next set: \(next)").lineLimit(1)
                                Spacer(minLength: 4)
                                KeyHint("⌘→", style: .onAccent)
                            }
                            .frame(maxWidth: .infinity)
                        }
                        .buttonStyle(.opengrind(.primary, .medium))
                        .keyboardShortcut(.rightArrow, modifiers: .command)
                        .help("Next set: \(next) (⌘→)")
                    }
                    Button(action: back) { Text("Back to list").lineLimit(1).frame(maxWidth: .infinity) }
                        .buttonStyle(.opengrind(done.next == nil ? .primary : .secondary, .medium))
                        .help("Close the card (esc)")
                }
                .padding(.top, 4)
            }
            .padding(.horizontal, 20)
            .padding(.top, 20)
            .padding(.bottom, 18)
            .frame(maxWidth: .infinity, alignment: .leading)
            .momentCard(animates: animates)
            .padding(16)
        }
    }
}

/// Knew it, Partly, Didn't know, filling the row. The one chosen last time is ringed. `showsKeys`: their keys 1 2 3, off where
/// the bare keys aren't taken (the help room, where they would type).
struct CardMarkRow: View {
    let last: CardMark?
    var showsKeys = true
    let mark: (CardMark) -> Void

    var body: some View {
        HStack(spacing: 8) {
            ForEach(Array(CardMark.allCases.enumerated()), id: \.element) { index, choice in
                Button { mark(choice) } label: {
                    HStack(spacing: 6) {
                        Text(choice.title).lineLimit(1)
                        if showsKeys { KeyHint("\(index + 1)", style: .plain, color: choice.ink.opacity(0.7)) }
                    }
                    .font(.ui(13, .semibold))
                    .foregroundStyle(choice.ink)
                    .frame(maxWidth: .infinity)
                    .frame(height: 36)
                    .background(choice.fill, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                    .overlay {
                        if last == choice {
                            RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(choice.ink.opacity(0.55), lineWidth: 1.5)
                        }
                    }
                    .contentShape(Rectangle())
                }
                .buttonStyle(HoverLift())
                .help(tip(choice, key: index + 1))
            }
        }
    }

    private func tip(_ choice: CardMark, key: Int) -> String {
        let keyed = showsKeys ? "\(choice.title) (\(key))" : choice.title
        return last == choice ? "\(keyed), as last time" : keyed
    }
}

/// "Last time: Partly, 3 days ago" under a card marked before, while its answer is hidden. Once revealed, the mark's button is
/// ringed instead.
struct CardLastMark: View {
    let record: CardMarkRecord

    var body: some View {
        HStack(spacing: 4) {
            Text("Last time:")
            Text(record.mark.title).foregroundStyle(record.mark.ink).fontWeight(.medium)
            Text(verbatim: ", \(Format.keptAgo(record.at, now: Date()))")
        }
    }
}

/// The panel's top row: where the card is in the list, Flag, Add to list and Close. Flag and Add to list keep their whole width
/// at the narrowest panel; the count beside the arrows is what gives way.
struct CardPanelTopRow: View {
    @Bindable var app: AppModel
    let id: String
    let subject: QuestionFlagSubject?
    var flagSheet: (Bool) -> Void = { _ in }

    static let height: CGFloat = 44

    var body: some View {
        HStack(spacing: 0) {
            position.layoutPriority(1)
            Spacer(minLength: 6)
            HStack(spacing: 6) {
                if let subject { QuestionFlagButton(app: app, subject: subject, presented: flagSheet) }
                AddToListMenu(app: app, id: id, compact: true, opened: flagSheet)
                Button { app.closeCard() } label: {
                    Image(systemName: "xmark").font(.ui(11, .bold)).frame(width: 14)
                }
                .buttonStyle(.opengrind(.ghost, .small))
                .help("Close (esc)")
                .accessibilityLabel("Close")
            }
            .fixedSize()
        }
        .padding(.horizontal, 16)
        .frame(height: Self.height)
    }

    /// "5 of 25" with arrows, when there is somewhere to step to; just "5" when that is all there is room for. On a numbered list, the
    /// number the card's row shows, out of the list's count.
    @ViewBuilder private var position: some View {
        if let deck = app.openCardDeck, deck.ids.count > 1, let counter = deck.counter(of: id) {
            HStack(spacing: 2) {
                stepper("chevron.left", label: "Previous question", enabled: deck.before(id) != nil, step: -1)
                ViewThatFits(in: .horizontal) {
                    counted(Text(verbatim: "\(counter.place) of \(counter.count)"))
                    counted(Text(verbatim: "\(counter.place)"))
                }
                stepper("chevron.right", label: "Next question", enabled: deck.after(id) != nil, step: 1)
            }
        }
    }

    private func counted(_ text: Text) -> some View {
        // Words only: a double-click on them goes to the title bar behind.
        text.font(.mono(11.5, .medium)).foregroundStyle(Palette.label2).monospacedDigit().lineLimit(1)
            .allowsHitTesting(false)
    }

    private func stepper(_ icon: String, label: String, enabled: Bool, step: Int) -> some View {
        Button { app.stepCard(by: step) } label: {
            Image(systemName: icon).font(.ui(11, .bold)).frame(width: 11)
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .disabled(!enabled)
        .help("\(label) (\(step < 0 ? "↑" : "↓"))")
        .accessibilityLabel(label)
    }
}

/// A card's key points, under its answer.
struct CardKeyPoints: View {
    let points: [String]

    var body: some View {
        if !points.isEmpty {
            VStack(alignment: .leading, spacing: 8) {
                SectionLabel("Key points")
                ForEach(points, id: \.self) { point in
                    HStack(alignment: .firstTextBaseline, spacing: 8) {
                        Circle().fill(Palette.label3).frame(width: 4, height: 4).offset(y: -2)
                        Text(InlineMarkdown.text(point.hasPrefix("- ") ? String(point.dropFirst(2)) : point))
                            .font(.ui(13.5)).foregroundStyle(Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                }
            }
            .textSelection(.enabled)
            .padding(.top, 4)
        }
    }
}

/// The panel's main button and its key, never cut.
struct RevealRow: View {
    /// Off where Space does nothing: the help room's card.
    var showsKey = true
    /// ⌘↩ does this too, from the answer box or anywhere: the card's panel, where a box for your own answer comes before it.
    var onCommandReturn: (() -> Void)?
    let reveal: () -> Void

    var body: some View {
        HStack(spacing: 10) {
            Button(action: reveal) {
                Label("Reveal the answer", systemImage: "eye")
            }
            .buttonStyle(.opengrind(.primary, .medium))
            .fixedSize()
            .background { if let onCommandReturn { RevealKey(action: onCommandReturn) } }
            if showsKey {
                KeyHint("Space")
                    .fixedSize()
            }
            Spacer(minLength: 0)
        }
    }
}

/// ⌘↩ for Reveal. The answer box is a text field, so unlike the bare keys this one has to work while it has the keyboard.
private struct RevealKey: View {
    let action: () -> Void

    var body: some View {
        Button(action: action) { Color.clear.frame(width: 0, height: 0) }
            .buttonStyle(.plain)
            .keyboardShortcut(.return, modifiers: .command)
            .frame(width: 0, height: 0)
            .opacity(0)
            .allowsHitTesting(false)
            .accessibilityHidden(true)
    }
}

/// A row and the panel's footer act on the first click. The second click of a double-click lands on what the first one did: on a card's
/// row, the row that is now open, where a click would shut it again; on Reveal, the marks that replaced it.
enum RowClick {
    /// Only asked of a mouse event: AppKit raises an exception if a key press is asked its click count.
    static func isSecond(of event: NSEvent?) -> Bool {
        guard let event, event.type == .leftMouseUp || event.type == .leftMouseDown else { return false }
        return event.clickCount > 1
    }

    /// Runs a click's action unless the click is a second one. Anything a double-click can reach needs this: a row that picks would unpick, and on a page
    /// the first click just opened, the second lands on whatever sits under the pointer.
    static func onFirst(of event: NSEvent?, _ action: () -> Void) {
        if !isSecond(of: event) { action() }
    }

    /// For a button's action: the click being handled now.
    @MainActor static func onFirst(_ action: () -> Void) { onFirst(of: NSApplication.shared.currentEvent, action) }
}

/// A row's background where a card can be open beside the list. On its own so that a step redraws this and not the row: the open
/// row is lit, and while any card is open it is the only one.
struct CardRowLight: View {
    let app: AppModel
    let id: String
    var isUpNext = false
    /// Under the pointer, the row's own hover colour; nil when it isn't.
    var hover: Color?
    var cornerRadius: CGFloat = 0

    var body: some View {
        let open = app.openCardID
        let tint = open == id || (isUpNext && open == nil) ? Palette.accentTint : hover ?? .clear
        RoundedRectangle(cornerRadius: cornerRadius, style: .continuous).fill(tint)
    }
}

/// The tours' way to show a card's answer for the picture. Nothing else sets it.
@MainActor @Observable
final class CardTourRequest {
    static let shared = CardTourRequest()
    var reveals = false
}
