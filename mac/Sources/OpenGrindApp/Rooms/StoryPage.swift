import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A Behavioural question's page (it lives in Explore), laid out as a question's: the prompt across the top,
/// then your story for it in three parts, stories written for other questions on the same theme, and the follow-ups and what a strong
/// answer shows, with where you stand and its lists beside them. It opens from anywhere a question is listed, inside the section it was
/// opened in, and Back returns there.
struct StoryPage: View {
    @Bindable var app: AppModel
    let id: String
    @State private var askedAt: AskedAtRead?
    /// Help on this question, made when Ask Sam is pressed and kept while its sheet is up.
    @State private var help: StoryHelp?
    /// Where the story's column is scrolled to, and where it was once its card had come: scrolling on from there dismisses the card.
    @State private var scrolled: CGFloat = 0
    @State private var writtenAt: CGFloat?
    @Environment(\.accessibilityReduceMotion) private var reduceMotion

    var body: some View {
        let model: RoomsModel = app.rooms
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) { DeckBar(app: app, id: id) }
                .background { if model.written?.questionID == id { SolveGlow(animates: !reduceMotion && !model.writtenDrawn) } }
            if let story = model.story, story.id == id {
                let entry = app.entry(id)
                header(story, entry: entry)
                    .padding(.horizontal, 26)
                    .padding(.top, 6)
                    .padding(.bottom, 16)
                Hairline().padding(.horizontal, Metrics.pageMargin)
                ResizableSplit(width: .questionSideOfReading, name: "the side panel") {
                    ScrollViewReader { proxy in
                        ScrollView {
                            StoryWorkspace(model: model, story: story, isReadOnly: app.progressIsReadOnly,
                                           stuck: AskTeacherButton(offered: app.offersHelp(on: story.id)) {
                                               let help = StoryHelp(question: story, rooms: model, app: app)
                                               self.help = help
                                               app.askForHelp(help)
                                           },
                                           moment: writtenMoment(model))
                                .id(story.id)
                                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                                .padding(.horizontal, Metrics.pageMargin)
                                .padding(.top, 22)
                                .padding(.bottom, 32)
                                .frame(maxWidth: .infinity, alignment: .topLeading)
                        }
                        .scrollEdgeEffectStyle(.soft, for: .top)
                        .onScrollGeometryChange(for: CGFloat.self, of: { $0.contentOffset.y }) { _, offset in
                            scrolled = offset
                            if let writtenAt, abs(offset - writtenAt) > 40 { model.dismissWritten() }
                        }
                        .onChange(of: model.written) { _, written in
                            writtenAt = nil
                            guard written != nil else { return }
                            // The card is where the form was, at the top: it comes into sight, and only scrolling on from there dismisses it.
                            withAnimation(reduceMotion ? nil : .easeOut(duration: 0.25)) { proxy.scrollTo(story.id, anchor: .top) }
                            Task { @MainActor in
                                try? await Task.sleep(for: .milliseconds(500))
                                if model.written != nil { writtenAt = scrolled }
                            }
                        }
                    }
                } side: {
                    ScrollView {
                        side(entry)
                            .padding(.horizontal, 20)
                            .padding(.vertical, 22)
                            .frame(maxWidth: .infinity, alignment: .topLeading)
                    }
                }
            } else if model.missingStory == id {
                EmptyNote(systemImage: "questionmark.square.dashed", title: "This question isn't here",
                          message: "It may have been renamed or removed since this page was opened.")
                    .padding(.top, 60)
                    .frame(maxWidth: .infinity)
                Spacer(minLength: 0)
            } else {
                LoadingSkeleton(shape: .page)
                Spacer(minLength: 0)
            }
        }
        .task(id: id) { await model.openStory(id) }
        // The card is for the save just made: leaving the page dismisses it.
        .onDisappear { if model.written?.questionID == id { model.dismissWritten() } }
        .task(id: id) {
            let read = await app.askedAt(id)
            if !Task.isCancelled { askedAt = read }
        }
    }

    /// The card for the first story saved on this question, with where the question is in its list and the way on.
    private func writtenMoment(_ model: RoomsModel) -> StoryWrittenMoment? {
        guard let written = model.written, written.questionID == id else { return nil }
        let place = SolveMoment.storyPlace(app.deck(for: id), id: id)
        var fromList = false
        if case .list? = app.path.dropLast().last { fromList = true }
        return StoryWrittenMoment(
            written: written, place: place, animates: !reduceMotion && !model.writtenDrawn,
            backLabel: fromList ? "Back to list" : "Back to \(app.backTitle)",
            drawn: { model.writtenDrawn = true },
            goNext: place?.next.map { next in { app.stepDeck(to: next) } },
            back: { app.back() })
    }

    private func header(_ story: StoryQuestion, entry: CatalogEntry?) -> some View {
        let flag = app.flagSubject(id)
        // "Putting users first": the question's topic, as Explore's column shows it.
        let topic = entry?.topics.first.map(app.topicName)
        return VStack(alignment: .leading, spacing: 7) {
            HStack {
                SectionLabel(["Behavioural", topic].compactMap { $0 }.joined(separator: " · "))
                Spacer()
                if let flag { QuestionFlagButton(app: app, subject: flag, flush: .trailing) }
            }
            VStack(alignment: .leading, spacing: 7) {
                Text(story.title)
                    .display(30, .bold)
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
                CardTextView(source: story.statement, font: .ui(15), spacing: 8, lineSpacing: 2)
                if let flag { QuestionFlagLine(app: app, subject: flag) }
            }
            .frame(maxWidth: 720, alignment: .leading)
        }
    }

    @ViewBuilder private func side(_ entry: CatalogEntry?) -> some View {
        if let entry {
            let state = RoomState.story(written: app.rooms.questionsWithStory.contains(id))
            PageMasonry(minimum: 260, spacing: 32) {
                VStack(alignment: .leading, spacing: 8) {
                    SectionLabel("Your status")
                    HStack(spacing: 8) {
                        QuestionGlyph(app: app, id: id, domain: entry.domain)
                        Text(state.title).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    }
                }
                QuestionListsSection(app: app, entry: entry)
                AskedAtSection(app: app, id: id, read: askedAt)
            }
        }
    }
}

private struct StoryWorkspace: View {
    @Bindable var model: RoomsModel
    let story: StoryQuestion
    let isReadOnly: Bool
    let stuck: AskTeacherButton
    /// The first story was just saved: its card is where the form was, and the story under it is faded until it is dismissed.
    var moment: StoryWrittenMoment?
    @State private var showsGuide = false

    var body: some View {
        VStack(alignment: .leading, spacing: 22) {
            if let moment { StoryWrittenCard(moment: moment) }
            VStack(alignment: .leading, spacing: 10) {
                HStack {
                    Text("Your story").font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                    Spacer()
                    stuck
                }
                if model.attached.isEmpty {
                    NewStoryForm(model: model, questionID: story.id, isReadOnly: isReadOnly)
                } else {
                    // Only the first story takes the keyboard on opening: with several, the others would fight it for the focus. Not
                    // under the card: the story is faded there, and a click on it dismisses the card first.
                    ForEach(Array(model.attached.enumerated()), id: \.element.id) { index, mine in
                        StoryEditor(model: model, saved: mine, isReadOnly: isReadOnly, takesFocus: index == 0 && moment == nil)
                            .id(mine.id)
                    }
                }
            }
            .opacity(moment == nil ? 1 : 0.45)
            .overlay {
                if moment != nil {
                    Color.clear.contentShape(Rectangle())
                        .onTapGesture { model.dismissWritten() }
                        .accessibilityHidden(true)
                }
            }

            if !model.suggestions.isEmpty {
                VStack(alignment: .leading, spacing: 8) {
                    Text("Stories you could use here").font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                    Text("Written for other questions on the same theme.").font(.ui(12)).foregroundStyle(Palette.label3)
                    VStack(spacing: 0) {
                        ForEach(Array(model.suggestions.enumerated()), id: \.element.id) { index, mine in
                            if index > 0 { Hairline() }
                            HStack(spacing: 12) {
                                Text(mine.title.isEmpty ? "Untitled story" : mine.title).font(.ui(13, .medium)).foregroundStyle(Palette.label)
                                Spacer()
                                Button("Use here") { model.attach(mine) }
                                    .buttonStyle(.opengrind(.secondary, .small))
                                    .disabled(isReadOnly)
                            }
                            .padding(.horizontal, 14)
                            .frame(height: 44)
                        }
                    }
                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                }
            }

            if !story.followUps.isEmpty || !story.rubric.isEmpty {
                VStack(alignment: .leading, spacing: 10) {
                    Button {
                        withAnimation(.easeOut(duration: 0.18)) { showsGuide.toggle() }
                    } label: {
                        HStack(spacing: 6) {
                            Image(systemName: "chevron.right").font(.ui(10, .bold)).rotationEffect(.degrees(showsGuide ? 90 : 0))
                            Text("Follow-ups and what a strong answer shows").font(.ui(13, .semibold))
                        }
                        .foregroundStyle(Palette.label2)
                        .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    if showsGuide {
                        ViewThatFits(in: .horizontal) {
                            HStack(alignment: .top, spacing: 14) { followUps; rubric }
                            VStack(alignment: .leading, spacing: 14) { followUps; rubric }
                        }
                        .transition(.opacity)
                    }
                }
            }
            if let problem = model.problem {
                NoticeBar(tone: .warning, text: problem) { EmptyView() }
            }
        }
    }

    private var followUps: some View {
        RailCard(eyebrow: "They may ask next") {
            ForEach(Array(story.followUps.enumerated()), id: \.offset) { _, followUp in
                VStack(alignment: .leading, spacing: 2) {
                    Text(followUp.ask).font(.ui(13)).foregroundStyle(Palette.label)
                    Text("Listen for: \(followUp.listenFor)").font(.ui(12)).foregroundStyle(Palette.label3)
                }
                .fixedSize(horizontal: false, vertical: true)
            }
        }
        .frame(minWidth: 300)
    }

    private var rubric: some View {
        RailCard(eyebrow: "What a strong answer shows") {
            ForEach(Array(story.rubric.enumerated()), id: \.offset) { _, row in
                VStack(alignment: .leading, spacing: 3) {
                    Text(row.skill).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    Text("Strong: \(row.strong)").font(.ui(12)).foregroundStyle(Palette.label2)
                    Text("Weak: \(row.weak)").font(.ui(12)).foregroundStyle(Palette.label3)
                }
                .fixedSize(horizontal: false, vertical: true)
            }
        }
        .frame(minWidth: 300)
    }
}

/// A story's four fields, in the order they are written in.
enum StoryField: CaseIterable, Hashable {
    case title, situation, action, result

    /// The first field with nothing in it, the one to start typing in; nil when every field has something.
    static func firstEmpty(title: String, situation: String, action: String, result: String) -> StoryField? {
        zip(allCases, [title, situation, action, result]).first { $0.1.isEmpty }?.0
    }
}

/// What each part of a story is for: its heading, what it holds, and what the empty field says.
enum StoryPartWords {
    /// A part is this many lines tall at least, and grows with what is typed.
    static let leastLines = 3
    static let situation = (label: "What was happening", hint: "The team, the goal, what was at stake.",
                            prompt: "Set the scene: who was involved, what you were trying to do, and what made it hard.")
    static let action = (label: "What you did", hint: "Your own part, in the order it happened.",
                         prompt: "Your own steps, one after another. Say \"I\" for what you did, and why you chose it.")
    static let result = (label: "What came of it", hint: "What changed, and what you'd do again.",
                         prompt: "What happened because of it, with a number if you have one, and what you would change next time.")
}

/// Situation, what you did, what came of it: the three parts of a story, on its page and in a help room. Each field is a few lines
/// tall and grows with what is typed, so none of it is out of sight.
struct StoryParts: View {
    @Binding var situation: String
    @Binding var action: String
    @Binding var result: String
    /// Which field has the keyboard, when the page above wants to say (it moves to the first empty one on opening).
    var focus: FocusState<StoryField?>.Binding?

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            part(.situation, StoryPartWords.situation, $situation)
            part(.action, StoryPartWords.action, $action)
            part(.result, StoryPartWords.result, $result)
        }
    }

    private func part(_ field: StoryField, _ words: (label: String, hint: String, prompt: String), _ text: Binding<String>) -> some View {
        VStack(alignment: .leading, spacing: 5) {
            HStack(spacing: 8) {
                Text(words.label).font(.ui(12, .semibold)).foregroundStyle(Palette.label2)
                Text(words.hint).font(.ui(11.5)).foregroundStyle(Palette.label3)
            }
            if let focus {
                area(words, text).focused(focus, equals: field)
            } else {
                area(words, text)
            }
        }
    }

    private func area(_ words: (label: String, hint: String, prompt: String), _ text: Binding<String>) -> some View {
        PromptedField(words.label, text: text, prompt: words.prompt, axis: .vertical, newlineOnReturn: true)
            .lineLimit(StoryPartWords.leastLines...)
    }
}

/// A story not written yet. What is typed is kept as a draft for the question, so leaving the page loses nothing.
private struct NewStoryForm: View {
    @Bindable var model: RoomsModel
    let questionID: String
    let isReadOnly: Bool
    @State private var draft: StoryDraft
    @FocusState private var focused: StoryField?

    init(model: RoomsModel, questionID: String, isReadOnly: Bool) {
        self.model = model
        self.questionID = questionID
        self.isReadOnly = isReadOnly
        _draft = State(initialValue: model.drafts[questionID] ?? StoryDraft())
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            PromptedField("A name you'll know it by", text: $draft.title, prompt: "A name you'll know it by")
                .focused($focused, equals: .title)
            StoryParts(situation: $draft.situation, action: $draft.action, result: $draft.result, focus: $focused)
            HStack {
                Spacer()
                Button("Save story") { save() }
                    .buttonStyle(.opengrind(.primary, .small))
                    .disabled(!canSave)
                    .help("Save story (⌘S)")
            }
        }
        .background { if focused != nil { SaveKey(enabled: canSave, action: save) } }
        .onAppear { takeFocus() }
        .padding(16)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .onChange(of: draft) {
            model.drafts[questionID] = draft.isEmpty && draft.title.isEmpty ? nil : draft
            model.keepDraftsSoon()
        }
        .onDisappear { model.keepDraftsNow() }
    }

    private var canSave: Bool { !draft.isEmpty && !isReadOnly }

    private func save() {
        guard canSave else { return }
        if model.saveNewStory(title: draft.title, situation: draft.situation, action: draft.action, result: draft.result) {
            draft = StoryDraft()
        }
    }

    /// The keyboard goes to the first field with nothing in it, so a person opening the page can start writing.
    private func takeFocus() {
        let field = StoryField.firstEmpty(title: draft.title, situation: draft.situation, action: draft.action, result: draft.result)
        Task { @MainActor in
            await Task.yield()
            focused = field
        }
    }
}

/// ⌘S for the story being written, while one of its fields has the keyboard.
private struct SaveKey: View {
    let enabled: Bool
    let action: () -> Void

    var body: some View {
        Button(action: action) { Color.clear.frame(width: 0, height: 0) }
            .buttonStyle(.plain)
            .keyboardShortcut("s", modifiers: .command)
            .disabled(!enabled)
            .frame(width: 0, height: 0)
            .opacity(0)
            .allowsHitTesting(false)
            .accessibilityHidden(true)
    }
}

/// A story you wrote. What is changed and not saved stays with the story while the app runs; Save changes is there only for a change.
private struct StoryEditor: View {
    @Bindable var model: RoomsModel
    let saved: Story
    let isReadOnly: Bool
    /// The first story on the page: its first empty field takes the keyboard on opening.
    let takesFocus: Bool
    @State private var story: Story
    @State private var justSaved = false
    @State private var confirmsDelete = false
    @FocusState private var focused: StoryField?

    init(model: RoomsModel, saved: Story, isReadOnly: Bool, takesFocus: Bool = false) {
        self.model = model
        self.saved = saved
        self.isReadOnly = isReadOnly
        self.takesFocus = takesFocus
        _story = State(initialValue: model.edits[saved.id] ?? saved)
    }

    private var isChanged: Bool {
        [story.title, story.situation, story.action, story.result] != [saved.title, saved.situation, saved.action, saved.result]
    }

    private var canSave: Bool { isChanged && !isReadOnly }

    private func save() {
        guard canSave else { return }
        if model.update(story) { withAnimation(.easeOut(duration: 0.15)) { justSaved = true } }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            PromptedField("A name you'll know it by", text: $story.title, prompt: "A name you'll know it by")
                .focused($focused, equals: .title)
            StoryParts(situation: $story.situation, action: $story.action, result: $story.result, focus: $focused)
            HStack(spacing: 10) {
                Button("Remove from this question") { model.detach(saved) }
                    .buttonStyle(.opengrind(.ghost, .small))
                    .disabled(isReadOnly)
                    .help("Takes this story off this question. It stays saved, and questions on the same theme can still use it.")
                DeleteButton { confirmsDelete = true }
                    .disabled(isReadOnly)
                Spacer()
                if justSaved {
                    Label("Saved", systemImage: "checkmark")
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.positive)
                        .transition(.opacity)
                }
                Button("Save changes") { save() }
                    .buttonStyle(.opengrind(.primary, .small))
                    .disabled(!canSave)
                    .help("Save changes (⌘S)")
            }
        }
        .background { if focused != nil { SaveKey(enabled: canSave, action: save) } }
        .onAppear {
            guard takesFocus else { return }
            let field = StoryField.firstEmpty(title: story.title, situation: story.situation, action: story.action, result: story.result)
            Task { @MainActor in
                await Task.yield()
                focused = field
            }
        }
        .onDisappear { model.keepDraftsNow() }
        .padding(16)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .onChange(of: story) {
            justSaved = false
            model.edits[saved.id] = isChanged ? story : nil
            model.keepDraftsSoon()
        }
        .confirmationDialog("Delete \(saved.title.isEmpty ? "this story" : saved.title)?", isPresented: $confirmsDelete, titleVisibility: .visible) {
            Button("Delete", role: .destructive) { model.delete(saved) }
            Button("Cancel", role: .cancel) {}
        } message: {
            Text(StoryDeleteWords.message(uses: confirmsDelete ? model.uses(of: saved) : 0))
        }
    }
}

enum StoryDeleteWords {
    /// Deleting takes the story off every question it is on, so the question says how many.
    static func message(uses: Int) -> String {
        uses > 1 ? "It's used on \(uses) questions and goes from all of them. This can't be undone." : "This can't be undone."
    }
}

/// What the page hands the story's card: the facts, and the way on.
struct StoryWrittenMoment {
    var written: StoryWritten
    var place: StoryPlace?
    var animates: Bool
    var backLabel: String
    var drawn: () -> Void
    /// Next prompt, when the list has a question after this one.
    var goNext: (() -> Void)?
    var back: () -> Void
}

/// "Story written": the parts written, with their words, how many stories you have and where the question is in its list, then Next
/// prompt and the way back. The same card as a solve's, smaller.
private struct StoryWrittenCard: View {
    let moment: StoryWrittenMoment
    @State private var width: CGFloat = 800

    var body: some View {
        Group {
            if width >= 620 {
                HStack(alignment: .center, spacing: 22) {
                    facts.frame(maxWidth: .infinity, alignment: .leading)
                    Palette.line.frame(width: 1).padding(.vertical, -2)
                    actions.frame(width: 180)
                }
            } else {
                VStack(alignment: .leading, spacing: 16) {
                    facts
                    actions
                }
            }
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        .padding(.horizontal, 20)
        .padding(.top, 18)
        .padding(.bottom, 16)
        .frame(maxWidth: .infinity, alignment: .leading)
        .momentCard(animates: moment.animates)
        .onAppear { moment.drawn() }
    }

    private var facts: some View {
        let written = moment.written
        return VStack(alignment: .leading, spacing: 12) {
            SolveHeadline(word: written.headline, quiet: nil, animates: moment.animates)
            Text(written.saved).font(.ui(13.5)).foregroundStyle(Palette.label2).padding(.top, -4).fixedSize(horizontal: false, vertical: true)
            if !written.parts.isEmpty {
                HStack(alignment: .top, spacing: 14) {
                    ForEach(written.parts, id: \.name) { part in
                        VStack(alignment: .leading, spacing: 5) {
                            HStack(alignment: .firstTextBaseline, spacing: 6) {
                                Image(systemName: "checkmark").font(.ui(10.5, .semibold)).foregroundStyle(Palette.positive)
                                Text(part.name).font(.ui(12.5, .medium)).foregroundStyle(Palette.label).lineLimit(2)
                                    .fixedSize(horizontal: false, vertical: true)
                            }
                            MomentBar(fraction: 1, height: 3)
                            Text(Format.count(part.words, "word")).font(.ui(11.5)).foregroundStyle(Palette.label3).monospacedDigit()
                        }
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .accessibilityElement(children: .combine)
                    }
                }
                .padding(.top, 2)
            }
            ChipFlow(spacing: 18) {
                Text(written.storiesLine).font(.ui(13, .semibold)).foregroundStyle(Palette.positive).fixedSize()
                Text(written.usesLine).font(.ui(13)).foregroundStyle(Palette.label2).fixedSize()
                if let place = moment.place { Text(place.line).font(.ui(13)).foregroundStyle(Palette.label2).fixedSize() }
            }
        }
    }

    private var actions: some View {
        VStack(spacing: 8) {
            if let goNext = moment.goNext {
                Button(action: goNext) { Text("Next prompt").lineLimit(1).frame(maxWidth: .infinity) }
                    .buttonStyle(.opengrind(.primary, .medium))
                    .help("The next question in \(moment.place?.list ?? "the list")")
            }
            Button(action: moment.back) { Text(moment.backLabel).lineLimit(1).frame(maxWidth: .infinity) }
                .buttonStyle(.opengrind(moment.goNext == nil ? .primary : .secondary, .medium))
        }
    }
}
