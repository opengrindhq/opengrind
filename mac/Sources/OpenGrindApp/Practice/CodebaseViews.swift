import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

// The Codebase room's own views. The room is Practice's, with Build's files and tabs; what is new is here: the
// tests view, the task, the explain answers, the output and, in a With AI format, the assistant. The phase steps are in
// `CodebasePhaseSteps.swift`.

// MARK: - Tests view

/// The open phases' example tests, read-only, where the editor is. Hidden and large tests never appear.
struct CodebaseTestsView: View {
    let codebase: CodebaseRoom

    var body: some View {
        let phases = codebase.session.progress.open.filter(\.kind.hasTests).map(\.title).joined(separator: ", ")
        StatementView(content: StatementContent(
            markdown: "Example tests of \(phases.isEmpty ? "the open phases" : phases). Read-only: they are what Run checks, with a "
                + "scale phase's large tests. Finish also judges the hidden tests.",
            examples: codebase.visibleExamples), style: .pane)
            .background(Palette.panel)
    }
}

// MARK: - The task

/// The task column. While the question has explain questions it has two tabs, The brief and the questions, and the chosen one has
/// the whole height under them, in Read mode too. Without explain questions it is the brief alone.
struct CodebaseTaskContent: View {
    let model: PracticeModel
    let codebase: CodebaseRoom

    var body: some View {
        if codebase.session.openQuestions.isEmpty {
            StatementView(content: StatementContent(overview: model.overview, markdown: Self.markdown(codebase)), style: .pane)
        } else {
            VStack(spacing: 0) {
                ChoiceTrack(options: CodebaseTaskTab.allCases, selection: Binding(get: { codebase.taskTab }, set: { codebase.chooseTab($0) }),
                            title: { Self.tabTitle($0, codebase) })
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .padding(.horizontal, 20)
                    .padding(.bottom, 10)
                Hairline()
                switch codebase.taskTab {
                case .brief:
                    VStack(spacing: 0) {
                        StatementView(content: StatementContent(overview: model.overview, markdown: Self.markdown(codebase)), style: .pane)
                        if let card = Self.nextCard(codebase) {
                            Hairline()
                            nextCardRow(card)
                        }
                    }
                case .questions:
                    CodebaseExplainAnswers(model: model, codebase: codebase)
                }
            }
        }
    }

    /// "The brief", or "Questions 1/3" (after the explain step, "Your answers 3/3").
    static func tabTitle(_ tab: CodebaseTaskTab, _ codebase: CodebaseRoom) -> String {
        CodebaseExplain.tabTitle(tab, answered: codebase.answeredCount, total: codebase.questionCount, due: codebase.answersDue)
    }

    /// A brief's first sentence or line.
    static func firstLine(_ brief: String) -> String {
        let line = brief.split(whereSeparator: \.isNewline).first.map(String.init) ?? brief
        return line.trimmingCharacters(in: .whitespaces)
    }

    /// The card at the brief's end while the answers are due: what comes next, the files the brief names, and the way there.
    static func nextCard(_ codebase: CodebaseRoom) -> (title: String, line: String)? {
        guard codebase.answersDue, let step = CodebaseExplain.step(codebase.session.progress), let current = codebase.session.progress.current
        else { return nil }
        let files = CodebaseExplain.filesNamed(in: current.brief, files: Array(codebase.session.project.files.keys))
        return CodebaseExplain.nextCard(step, questions: codebase.questionCount, files: files)
    }

    private func nextCardRow(_ card: (title: String, line: String)) -> some View {
        HStack(spacing: 12) {
            VStack(alignment: .leading, spacing: 3) {
                Text(card.title).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                Text(card.line).font(.ui(12)).foregroundStyle(Palette.label3)
            }
            .fixedSize(horizontal: false, vertical: true)
            Spacer(minLength: 8)
            Button {
                withAnimation(.easeOut(duration: 0.15)) { codebase.chooseTab(.questions) }
            } label: {
                HStack(spacing: 6) {
                    Text("Go to the questions")
                    Image(systemName: "arrow.right").font(.ui(10.5, .semibold))
                }
                .fixedSize()
            }
            .buttonStyle(.opengrind(.primary, .small))
        }
        .padding(.horizontal, 20)
        .padding(.vertical, 12)
        .background(Palette.raised)
    }

    /// What the room has told the person: the brief, the phase open now with its brief, and the earlier ones under it. Nothing of
    /// a locked phase.
    static func markdown(_ codebase: CodebaseRoom) -> String {
        let progress = codebase.session.progress
        var parts: [String] = []
        if let current = progress.current {
            parts.append("## \(current.title)\n\n\(current.brief)")
        }
        for earlier in progress.open.dropLast().reversed() {
            parts.append("### Earlier: \(earlier.title)\n\n\(earlier.brief)")
        }
        parts.append("### The project\n\n" + codebase.question.statement)
        return parts.joined(separator: "\n\n")
    }
}

/// The explain questions as numbered cards, one open at a time, under a banner while the answers are due and over a footer with
/// Submit. Typed answers are drafts in the room until Submit saves them all, which opens the next phase. After it an edited answer
/// has Save changes; On your own offers Reveal per question, as a card's Reveal does, and With AI keeps the key for the review.
struct CodebaseExplainAnswers: View {
    let model: PracticeModel
    @Bindable var codebase: CodebaseRoom
    @FocusState private var focused: String?

    var body: some View {
        let ids = codebase.questionIDs
        let answered = Set(codebase.answeredIDs)
        let due = codebase.answersDue
        let open = codebase.openQuestion
        VStack(spacing: 0) {
            ScrollView {
                VStack(alignment: .leading, spacing: 10) {
                    if due, let step = CodebaseExplain.step(codebase.session.progress) {
                        banner(step, questions: ids.count)
                    }
                    ForEach(Array(codebase.session.openQuestions.enumerated()), id: \.element.id) { index, question in
                        if question.id == open {
                            openCard(question, number: index + 1, due: due, ids: ids, answered: answered)
                        } else {
                            closedCard(question, number: index + 1, answered: answered.contains(question.id))
                        }
                    }
                    if let problem = codebase.keyProblem {
                        Text(problem).font(.ui(12)).foregroundStyle(Palette.negative).fixedSize(horizontal: false, vertical: true)
                    }
                }
                .padding(16)
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            Hairline()
            footer(due: due, ids: ids, answered: answered)
        }
        .onChange(of: open) { _, id in
            // A card opened by Next question, ⌘↩ or ⌘L takes the typing.
            if let id, focused != nil { focused = id }
        }
    }

    /// "Step 1 of 3: answer these to go on." and what Submit opens, in the accent's tint, with the step's pace.
    private func banner(_ step: CodebaseExplain.Step, questions: Int) -> some View {
        let words = CodebaseExplain.banner(step, questions: questions)
        let pace = step.minutes.map { Text("  \($0)").font(.mono(11)).foregroundStyle(Palette.accentText) } ?? Text("")
        return Text("\(Text(words.lead).fontWeight(.semibold)) \(words.body)\(pace)")
            .font(.ui(12.5))
            .foregroundStyle(Palette.label)
            .fixedSize(horizontal: false, vertical: true)
            .padding(.horizontal, 12)
            .padding(.vertical, 10)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
    }

    /// A green check once it has text, the open card's accent number, or a grey number not started.
    private func marker(number: Int, answered: Bool, open: Bool) -> some View {
        ZStack {
            if open {
                Circle().fill(Palette.accent)
                Text("\(number)").font(.mono(10.5, .semibold)).foregroundStyle(Palette.onAccent)
            } else if answered {
                Circle().fill(Palette.positiveFill)
                Image(systemName: "checkmark").font(.ui(9, .bold)).foregroundStyle(Palette.positive)
            } else {
                Circle().strokeBorder(Palette.line2, lineWidth: 1.5)
                Text("\(number)").font(.mono(10, .semibold)).foregroundStyle(Palette.label3)
            }
        }
        .frame(width: 18, height: 18)
        .padding(.top, 1)
        .accessibilityHidden(true)
    }

    /// A closed card: the question, and once it has text the answer's first lines and its citations. A click opens it.
    private func closedCard(_ question: CodebaseExplainQuestion, number: Int, answered: Bool) -> some View {
        let text = (codebase.answerTexts[question.id] ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        let citations = codebase.citations(question.id)
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        return VStack(alignment: .leading, spacing: 6) {
            HStack(alignment: .top, spacing: 9) {
                marker(number: number, answered: answered, open: false)
                Text(question.question)
                    .font(.ui(12.5, answered ? .semibold : .medium))
                    .foregroundStyle(answered ? Palette.label : Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                    .frame(maxWidth: .infinity, alignment: .leading)
                if !answered {
                    Text("Not started").font(.ui(11)).foregroundStyle(Palette.label3).fixedSize()
                }
            }
            if answered {
                Text(text).font(.ui(12.5)).foregroundStyle(Palette.label2).lineLimit(2).padding(.leading, 27)
                if !citations.isEmpty { chips(citations).padding(.leading, 27) }
            }
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(answered ? Palette.raised : Palette.panel, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        .contentShape(shape)
        .onTapGesture { withAnimation(.easeOut(duration: 0.15)) { codebase.openCard(question.id) } }
        .help(answered ? "Open this answer" : "Answer this question")
        .accessibilityElement(children: .contain)
        .accessibilityLabel("Question \(number), \(answered ? "answered" : "not started"): \(question.question)")
        .accessibilityAddTraits(.isButton)
        .accessibilityAction { codebase.openCard(question.id) }
    }

    /// The open card: the question as the field's label, the field (Return adds a line), its citations, Cite and Next question; after
    /// Submit, Save changes, and On your own's Reveal and key.
    private func openCard(_ question: CodebaseExplainQuestion, number: Int, due: Bool, ids: [String], answered: Set<String>) -> some View {
        let saved = codebase.session.progress.answers[question.id]
        let draft = Binding(get: { codebase.answerDrafts[question.id] ?? saved ?? "" }, set: { codebase.setDraft(question.id, $0); model.scheduleCodebaseKeep() })
        let changed = (codebase.answerDrafts[question.id] ?? saved ?? "") != (saved ?? "")
        let citations = codebase.citations(question.id)
        let next = CodebaseExplain.next(after: question.id, ids: ids, answered: answered)
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        return VStack(alignment: .leading, spacing: 9) {
            HStack(alignment: .top, spacing: 9) {
                marker(number: number, answered: false, open: true)
                Text(question.question)
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
            }
            VStack(alignment: .leading, spacing: 9) {
                PromptedField(question.question, text: draft, prompt: "A few sentences in your own words", axis: .vertical, newlineOnReturn: true,
                              onCommandReturn: { model.explainCommandReturn(question.id) })
                    .font(.ui(13))
                    .lineLimit(5...14)
                    .focused($focused, equals: question.id)
                    .disabled(model.isFinished)
                if !citations.isEmpty { chips(citations) }
                // Cite has a row of its own and Next question one under it, at the right: side by side they don't fit the column's
                // usual 380 pt, and Next question was cut off.
                citeButton
                if due, let next {
                    HStack(spacing: 0) {
                        Spacer(minLength: 0)
                        Button {
                            withAnimation(.easeOut(duration: 0.15)) { codebase.openCard(next) }
                        } label: {
                            HStack(spacing: 5) {
                                Text("Next question")
                                Image(systemName: "chevron.right").font(.ui(10, .semibold))
                            }
                        }
                        .buttonStyle(.opengrind(.ghost, .small))
                        .help("Open the next question (⌘↩ in the box goes to the next one with no answer)")
                    }
                }
                if !due {
                    HStack(spacing: 10) {
                        Button(saved == nil ? "Save answer" : "Save changes") { model.saveExplainAnswer(question.id) }
                            .buttonStyle(.opengrind(.secondary, .small))
                            .help("Save this answer (⌘↩ in the box)")
                            .disabled(model.isFinished || !changed && saved != nil
                                      || draft.wrappedValue.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty)
                        if saved != nil, !changed { Label("Saved", systemImage: "checkmark").font(.ui(11.5)).foregroundStyle(Palette.label3) }
                        Spacer(minLength: 0)
                        if codebase.format == .onYourOwn, saved != nil, codebase.session.revealedKeys[question.id] == nil {
                            Button("Reveal") { model.revealExplainKey(question.id) }
                                .buttonStyle(.opengrind(.ghost, .small))
                                .help("Show a good answer, now that you have written yours")
                        }
                    }
                }
                if let key = codebase.session.revealedKeys[question.id] {
                    VStack(alignment: .leading, spacing: 4) {
                        SectionLabel("A good answer")
                        Text(key)
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label)
                            .textSelection(.enabled)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                    .padding(12)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .background(Palette.raised, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                }
            }
            .padding(.leading, 27)
        }
        .padding(12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.panel, in: shape)
        .overlay(shape.strokeBorder(Palette.accentRing, lineWidth: 1.5))
    }

    /// "Cite the selected lines ⌘L": on while the editor has lines selected.
    private var citeButton: some View {
        Button {
            model.citeSelection()
        } label: {
            HStack(spacing: 6) {
                Image(systemName: "plus").font(.ui(10, .semibold))
                Text("Cite the selected lines")
                KeyHint("⌘L")
            }
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .disabled(codebase.selection == nil || model.isFinished)
        .help(codebase.selection.map { "Add \($0.reference) to this answer (⌘L)" } ?? "Select lines in the code, then cite them here (⌘L)")
    }

    /// An answer's citations as chips; a click opens the file with the lines selected.
    private func chips(_ citations: [CodebaseLines]) -> some View {
        ScrollView(.horizontal) {
            HStack(spacing: 6) {
                ForEach(citations, id: \.self) { lines in
                    Button {
                        model.openCitation(lines)
                    } label: {
                        Text(lines.reference)
                            .font(.mono(11, .medium))
                            .foregroundStyle(Palette.accentText)
                            .padding(.horizontal, 7)
                            .frame(height: 20)
                            .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                    }
                    .buttonStyle(.plain)
                    .help("Open \(lines.path) at \(lines.span)")
                }
            }
        }
        .scrollIndicators(.never)
    }

    /// The progress, one segment a question, and while the answers are due the filled Submit with what is left under it.
    private func footer(due: Bool, ids: [String], answered: Set<String>) -> some View {
        let step = CodebaseExplain.step(codebase.session.progress)
        return VStack(spacing: 9) {
            HStack(spacing: 10) {
                HStack(spacing: 4) {
                    ForEach(ids, id: \.self) { id in
                        Capsule()
                            .fill(answered.contains(id) ? (due ? Palette.accent : Palette.positive) : Palette.fillStrong)
                            .frame(height: 5)
                    }
                }
                .accessibilityHidden(true)
                Text(CodebaseExplain.progressLine(answered: answered.count, total: ids.count))
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.label2)
                    .fixedSize()
            }
            if due {
                Button {
                    model.submitExplainAnswers()
                } label: {
                    HStack(spacing: 8) {
                        Text(CodebaseExplain.submitTitle(step, questions: ids.count))
                        KeyHint("⌘↩", style: .onAccent)
                    }
                    .frame(maxWidth: .infinity)
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(answered.count < ids.count || model.isFinished)
                .help("Save every answer and go on (⌘↩ in an answer once each has one)")
            }
            Text(CodebaseExplain.footnote(left: ids.count - answered.count, due: due))
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .multilineTextAlignment(.center)
                .fixedSize(horizontal: false, vertical: true)
        }
        .padding(.horizontal, 16)
        .padding(.top, 12)
        .padding(.bottom, 14)
    }
}

/// Under the code while lines are selected: which lines, "Cite in question 3 ⌘L" while a question's card is open, and With AI "Ask
/// the assistant ⌘K" in violet. A row of its own under the editor, never over it, and only when it offers something.
struct CodebaseSelectionRow: View {
    let model: PracticeModel
    let codebase: CodebaseRoom

    /// Whether the row is there: lines are selected in the editor on screen, and there is a question to cite them in or an assistant.
    static func shows(_ model: PracticeModel, _ codebase: CodebaseRoom) -> Bool {
        codebase.selection != nil && !codebase.showsTests && !model.isFinished && (codebase.canCite || codebase.format.withAI)
    }

    var body: some View {
        if Self.shows(model, codebase), let lines = codebase.selection {
            VStack(spacing: 0) {
                Hairline()
                HStack(spacing: 10) {
                    Image(systemName: "link").font(.ui(11, .semibold)).foregroundStyle(Palette.label3)
                    Text(CodebaseExplain.selectionLine(lines))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(1)
                        .truncationMode(.middle)
                    Spacer(minLength: 8)
                    if codebase.canCite, let number = codebase.openQuestionNumber {
                        Button {
                            model.citeSelection()
                        } label: {
                            HStack(spacing: 6) {
                                Text("Cite in question \(number)")
                                KeyHint("⌘L")
                            }
                            .fixedSize()
                        }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .help("Add \(lines.reference) to your answer to question \(number)")
                    }
                    if codebase.format.withAI {
                        Button {
                            model.askAboutSelection()
                        } label: {
                            HStack(spacing: 6) {
                                Image(systemName: "sparkles").font(.ui(10.5, .semibold))
                                Text("Ask the assistant")
                                KeyHint("⌘K", color: Palette.violet)
                            }
                            .foregroundStyle(Palette.violet)
                            .fixedSize()
                        }
                        .buttonStyle(.opengrind(.ghost, .small))
                        .help("Ask the assistant about \(lines.reference)")
                    }
                }
                .padding(.horizontal, 14)
                .frame(height: 40)
                .background(Palette.sunken)
            }
        }
    }
}

/// On your own's problem panel: the format, then the task.
struct CodebaseTaskPane: View {
    let model: PracticeModel
    let codebase: CodebaseRoom
    @Environment(RoomLayoutState.self) private var layout: RoomLayoutState?

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 8) {
                DifficultyPill(difficulty: codebase.question.difficulty)
                if model.showsSolved { SolvedPill() }
                Text(codebase.format.title).font(.ui(12, .medium)).foregroundStyle(Palette.label3)
                Spacer(minLength: 8)
                if let layout { ReadToggle(layout: layout) }
            }
            .padding(.horizontal, 20)
            .padding(.top, 14)
            .padding(.bottom, 10)
            CodebaseTaskContent(model: model, codebase: codebase)
            // Help when stuck: On your own Practice only, and only when asked for.
            if let app = AppModel.current, app.offersHelp(on: model) {
                Hairline()
                HStack {
                    Text("Stuck? A teacher can look at your work.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(1)
                    Spacer(minLength: 8)
                    AskTeacherButton { app.askForHelp(model) }
                }
                .padding(.horizontal, 20)
                .frame(height: 54)
            }
        }
    }
}

// MARK: - The assistant

/// With AI's right column: the assistant, with a one-line header (the model menu where the format allows one, else what it may
/// do), the chat and the field. The brief is on the left, as in every format. Code blocks have Copy, never Apply: the assistant reads
/// the files and can't edit them. In an Interview it sits under the interviewer and its header's chevron folds it.
struct CodebaseAssistantPanel: View {
    let model: PracticeModel
    @Bindable var codebase: CodebaseRoom
    /// An Interview's section fold; nil where the assistant is the whole column, whose header narrows it to the strip instead.
    var folded: Binding<Bool>? = nil
    @FocusState private var promptFocused: Bool
    @AppStorage(RoomDefaults.assistantWidthKey) private var width = Double(RoomColumnLayout.interviewerDefault)
    @AppStorage(RoomDefaults.openWidthKey(for: RoomDefaults.assistantWidthKey)) private var openWidth = Double(RoomColumnLayout.interviewerDefault)

    private var isFolded: Bool { folded?.wrappedValue == true }

    var body: some View {
        VStack(spacing: 0) {
            header
            if !isFolded {
                Hairline()
                Text(Self.sightLine(interviewer: model.codebaseInterview?.name))
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.horizontal, 16)
                    .padding(.vertical, 7)
                    .frame(maxWidth: .infinity, alignment: .leading)
                Hairline()
                chat
                promptRow
            }
        }
        .onAppear { takeFocusIfAsked() }
        .onChange(of: codebase.wantsPromptFocus) { takeFocusIfAsked() }
    }

    /// The strip's Ask opened the column: the cursor goes to the field once the panel is there.
    private func takeFocusIfAsked() {
        guard codebase.wantsPromptFocus else { return }
        codebase.wantsPromptFocus = false
        if let folded, folded.wrappedValue { folded.wrappedValue = false }
        Task {
            try? await Task.sleep(for: .milliseconds(150))
            promptFocused = true
            try? await Task.sleep(for: .milliseconds(50))
            // Taking the field selects what it holds: the cursor goes after the words (an Ask's question), so typing adds to them.
            if let editor = NSApp.keyWindow?.firstResponder as? NSTextView {
                editor.setSelectedRange(NSRange(location: (editor.string as NSString).length, length: 0))
            }
        }
    }

    private var header: some View {
        HStack(spacing: 8) {
            Image(systemName: "sparkles").font(.ui(12, .semibold)).foregroundStyle(Palette.violet)
            Text("Assistant").font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
            if codebase.format.assistant?.codeBlockLines != nil {
                // An assessment's assistant gives explanations and hints, never the fix, and there is no model to choose.
                Text("Hints only")
                    .font(.ui(10.5, .semibold))
                    .foregroundStyle(Palette.label2)
                    .padding(.horizontal, 6)
                    .padding(.vertical, 2)
                    .background(Palette.fillStrong, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
                    .fixedSize()
            }
            Spacer(minLength: 8)
            if isFolded, codebase.hasUnread() {
                // Folded under the call: a reply waits (the call's designs, 2 Dec).
                HStack(spacing: 5) {
                    Circle().fill(Palette.violet).frame(width: 6, height: 6)
                    Text("New reply").font(.ui(11.5, .medium))
                }
                .foregroundStyle(Palette.violet)
                .fixedSize()
            }
            if codebase.offersStrong {
                // A menu, not a track: the header stays one line and the cost is read where Strong is picked.
                Dropdown(title: "The assistant's model", items: Self.modelItems, selection: codebase.session.model, listWidth: 260,
                         filterable: false, identifier: "Codebase assistant model", onChoose: { model.chooseAssistantModel($0) })
                    .disabled(codebase.session.isAsking || model.isFinished)
            }
            if let folded {
                IconButton(systemImage: folded.wrappedValue ? "chevron.down" : "chevron.up",
                           label: folded.wrappedValue ? "Open the assistant" : "Fold the assistant", size: 24, iconSize: 10) {
                    withAnimation(.spring(duration: 0.3, bounce: 0.05)) { folded.wrappedValue.toggle() }
                }
            } else {
                IconButton(systemImage: "arrow.right.to.line", label: "Narrow the assistant to a strip",
                           help: "Narrow the assistant to a strip (⌥⌘I hides it)", size: 24, iconSize: 11) {
                    openWidth = width
                    withAnimation(.spring(duration: 0.3, bounce: 0.05)) { width = Double(RoomColumnLayout.stripWidth) }
                }
            }
        }
        .padding(.leading, 16)
        .padding(.trailing, 10)
        .frame(height: 44)
    }

    static let modelItems: [DropdownItem<CodebaseAssistantModel>] = [
        DropdownItem(id: .fast, title: "Fast"),
        DropdownItem(id: .strong, title: "Strong", subtitle: "Uses more of the plan, or of your key's spend."),
    ]

    private var chat: some View {
        ScrollViewReader { proxy in
            ScrollView {
                VStack(alignment: .leading, spacing: 14) {
                    Text(Self.rightsLine(codebase.format))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                    ForEach(codebase.session.chat) { turn in
                        CodebaseChatTurnView(model: model, codebase: codebase, turn: turn)
                            .id(turn.id)
                    }
                }
                .padding(16)
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            .onChange(of: codebase.session.chat.last?.reply.text) {
                if let last = codebase.session.chat.last { proxy.scrollTo(last.id, anchor: .bottom) }
            }
            .onChange(of: codebase.session.chat.last?.lookups.count) {
                if let last = codebase.session.chat.last { proxy.scrollTo(last.id, anchor: .bottom) }
            }
        }
        .frame(maxHeight: .infinity)
    }

    /// What the assistant can't see, under its header: it has asked twice for a test result it could never have had. In an Interview it
    /// also says the interviewer sees what is asked of it (2 Dec).
    static func sightLine(interviewer: String?) -> String {
        guard let interviewer else { return "It sees the code and what you attach, not runs or test results unless you attach them." }
        return "Sees the code and what you attach, not runs or test results unless you attach them. \(interviewer) sees what you ask here."
    }

    static func rightsLine(_ format: CodebaseFormat) -> String {
        let base = "The assistant looks things up in the files as they are now and can't edit them. Copy what you want and paste it yourself."
        guard let lines = format.assistant?.codeBlockLines else { return base }
        return base + " In an assessment it explains and gives hints, never the fix, and its code is syntax of at most \(lines) lines."
    }

    /// The field, with Send as a round button inside it at the right, and above the words its chips: ⌘K's lines or the open file, @
    /// files and a failing test. While an @ ends the words, the file picker sits over the field.
    private var promptRow: some View {
        let canSend = !codebase.session.isAsking && !model.isFinished
            && !codebase.prompt.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        return VStack(alignment: .leading, spacing: 6) {
            if let problem = codebase.askProblem {
                Text(problem).font(.ui(12)).foregroundStyle(Palette.negative).fixedSize(horizontal: false, vertical: true)
            }
            if let picks = codebase.mentionPicks, !model.isFinished { mentionPicker(picks) }
            VStack(alignment: .leading, spacing: 0) {
                if showsChips {
                    chips.padding(.top, 8)
                }
                promptField(canSend: canSend)
            }
            .padding(.leading, 10)
            .padding(.trailing, 6)
            .focusRing(shape, fill: Palette.sunken, active: promptFocused)
            .disabled(model.isFinished)
        }
        .padding(12)
    }

    /// The widest a chip's words go before they are cut in the middle: a test's name can run to a sentence.
    static let chipText: CGFloat = 190

    private var showsChips: Bool {
        codebase.promptLines != nil || codebase.openFileChip != nil || !codebase.context.files.isEmpty || codebase.context.failure != nil
            || codebase.context.offersOpenFile(active: codebase.activeFile, in: codebase.session.project)
    }

    /// What goes with the prompt, one chip each, and "+ Current file" once the open file was taken off.
    private var chips: some View {
        ChipFlow(spacing: 6) {
            if let lines = codebase.promptLines { linesChip(lines) }
            if let open = codebase.openFileChip {
                fileChip(open, help: "The open file goes with your question. × leaves it out of this question.") { codebase.context.followsOpenFile = false }
            }
            ForEach(codebase.context.files, id: \.self) { path in
                fileChip(path, help: path) { codebase.context.remove(path) }
            }
            if let failure = codebase.context.failure { failureChip(failure) }
            if codebase.context.offersOpenFile(active: codebase.activeFile, in: codebase.session.project) {
                Button { codebase.context.followsOpenFile = true } label: {
                    Text("+ Current file").font(.ui(11, .medium)).foregroundStyle(Palette.label3).frame(height: 22).contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help("Send the open file with your question again")
            }
        }
    }

    /// A file that goes with the prompt, by its name, with × to take it off.
    private func fileChip(_ path: String, help: String, remove: @escaping () -> Void) -> some View {
        HStack(spacing: 5) {
            Image(systemName: "doc.text").font(.ui(10))
            Text(CodebaseOutput.fileName(path)).font(.mono(11, .medium)).lineLimit(1).truncationMode(.middle).frame(maxWidth: Self.chipText)
            removeButton("Remove \(CodebaseOutput.fileName(path))", action: remove)
        }
        .foregroundStyle(Palette.label2)
        .padding(.horizontal, 7)
        .frame(height: 22)
        .background(Palette.fillStrong, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
        .help(help)
    }

    /// A failing test that goes with the prompt.
    private func failureChip(_ note: CodebaseFailureNote) -> some View {
        HStack(spacing: 5) {
            Image(systemName: "xmark.circle").font(.ui(10, .semibold))
            Text(note.test).font(.mono(11, .medium)).lineLimit(1).truncationMode(.middle).frame(maxWidth: Self.chipText)
            removeButton("Remove the failing test") { codebase.context.failure = nil }
        }
        .foregroundStyle(Palette.negative)
        .padding(.horizontal, 7)
        .frame(height: 22)
        .background(Palette.negativeFill, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
        .help("The failing test goes with your question: its name, what it said\(note.place.map { " and \($0)" } ?? "")")
    }

    private func removeButton(_ label: String, action: @escaping () -> Void) -> some View {
        Button(action: action) {
            Image(systemName: "xmark").font(.ui(8.5, .bold)).frame(width: 12, height: 12).contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .help(label)
        .accessibilityLabel(label)
    }

    /// The @ picker: files ranked as Go to file ranks them, the picked one lit; a click, or Return, attaches it.
    private func mentionPicker(_ picks: [String]) -> some View {
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        let pick = min(codebase.mentionPick, max(picks.count - 1, 0))
        return VStack(alignment: .leading, spacing: 2) {
            Text(codebase.context.canAddFile ? "Attach a file" : "Three files at most. Take one off to add another.")
                .font(.ui(11, .semibold)).foregroundStyle(Palette.label3)
                .padding(.horizontal, 8).padding(.top, 4).padding(.bottom, 2)
            if codebase.context.canAddFile {
                if picks.isEmpty {
                    Text("No file matches").font(.ui(12)).foregroundStyle(Palette.label3).padding(.horizontal, 8).padding(.vertical, 4)
                }
                ForEach(Array(picks.enumerated()), id: \.element) { index, path in
                    Button { model.attachMention(path) } label: {
                        HStack(spacing: 6) {
                            Image(systemName: "doc.text").font(.ui(10.5)).foregroundStyle(Palette.label3)
                            Text(CodebaseOutput.fileName(path)).font(.mono(11.5, .medium)).foregroundStyle(Palette.label).lineLimit(1)
                                .layoutPriority(1)
                            Text(path).font(.ui(11)).foregroundStyle(Palette.label3).lineLimit(1).truncationMode(.head)
                            Spacer(minLength: 0)
                        }
                        .padding(.horizontal, 8)
                        .frame(height: 24)
                        .background(index == pick ? Palette.violetFill : Color.clear, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                        .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                }
            }
        }
        .padding(4)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }

    /// Return while the @ picker is open attaches its lit row; otherwise it sends.
    private func submit() {
        if let picks = codebase.mentionPicks {
            guard codebase.context.canAddFile, !picks.isEmpty else { return }
            model.attachMention(picks[min(codebase.mentionPick, picks.count - 1)])
        } else {
            model.askAssistant()
        }
    }

    /// The lines the prompt is about, with × to take them off. They go in place of the open file.
    private func linesChip(_ lines: CodebaseLines) -> some View {
        HStack(spacing: 5) {
            Text(lines.reference).font(.mono(11, .medium))
            Button {
                codebase.promptLines = nil
            } label: {
                Image(systemName: "xmark").font(.ui(8.5, .bold)).frame(width: 12, height: 12).contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .help("Remove the attached lines")
            .accessibilityLabel("Remove the attached lines")
        }
        .foregroundStyle(Palette.violet)
        .padding(.horizontal, 7)
        .frame(height: 22)
        .background(Palette.violetFill, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
    }

    private func moveMentionPick(_ step: Int) -> KeyPress.Result {
        guard let picks = codebase.mentionPicks, !picks.isEmpty else { return .ignored }
        codebase.mentionPick = (min(codebase.mentionPick, picks.count - 1) + step + picks.count) % picks.count
        return .handled
    }

    /// The words and Send, a round button inside the field at the right.
    private func promptField(canSend: Bool) -> some View {
        HStack(alignment: .bottom, spacing: 6) {
            PromptedField("Ask the assistant", text: $codebase.prompt, prompt: "Ask about the code, @ to attach a file…", axis: .vertical, well: false)
                .font(.ui(13))
                .foregroundStyle(Palette.label)
                .lineLimit(1...6)
                .focused($promptFocused)
                .onSubmit { submit() }
                .onKeyPress(.downArrow) { moveMentionPick(1) }
                .onKeyPress(.upArrow) { moveMentionPick(-1) }
                .onKeyPress(.escape) {
                    guard codebase.mentionPicks != nil else { return .ignored }
                    codebase.prompt = CodebasePromptContext.droppingMention(codebase.prompt)
                    return .handled
                }
                .onChange(of: codebase.prompt) { if codebase.mentionPicks == nil { codebase.mentionPick = 0 } }
                .padding(.vertical, 8)
            Button {
                model.askAssistant()
            } label: {
                Image(systemName: codebase.session.isAsking ? "ellipsis" : "arrow.up")
                    .font(.ui(10.5, .bold))
                    .foregroundStyle(canSend ? Palette.onAccent : Palette.label3)
                    .frame(width: 22, height: 22)
                    .background(canSend ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(Palette.fillStrong), in: Circle())
            }
            .buttonStyle(.plain)
            .disabled(!canSend)
            .padding(.bottom, 6)
            .help("Send (Return)")
            .accessibilityLabel("Send")
        }
    }
}

/// One prompt and its reply. The reply's text as written, the places it cites made links that open the file at those lines; each code
/// block in a box of its own with Copy.
private struct CodebaseChatTurnView: View {
    let model: PracticeModel
    let codebase: CodebaseRoom
    let turn: CodebaseChatTurn

    var body: some View {
        let files = Array(codebase.session.project.files.keys)
        return VStack(alignment: .leading, spacing: 8) {
            HStack {
                Spacer(minLength: 40)
                Text(turn.prompt)
                    .font(.ui(13))
                    .foregroundStyle(Palette.label)
                    .textSelection(.enabled)
                    .padding(.horizontal, 12)
                    .padding(.vertical, 8)
                    .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            }
            // What went with the prompt, under it on the right: a file's lines, or a failing test.
            ForEach(Array(turn.attached.enumerated()), id: \.offset) { _, attached in
                HStack {
                    Spacer(minLength: 40)
                    Label(attached.summary, systemImage: attached.kind == .failure ? "xmark.circle" : "paperclip")
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .help(attached.target)
                }
            }
            if turn.model == .strong {
                Text("Strong").font(.ui(10.5, .semibold)).foregroundStyle(Palette.label3)
            }
            // Each lookup as one quiet line, before the answer: what it looked for, never what came back.
            ForEach(Array(turn.lookups.enumerated()), id: \.offset) { _, lookup in
                Label {
                    Text(Self.inline(CodebaseCitation.linkedSummary(lookup, files: files),
                                     codeLinks: Set(CodebaseCitation.searchLink(of: lookup).map { [$0] } ?? [])))
                        .fixedSize(horizontal: false, vertical: true)
                } icon: {
                    Image(systemName: Self.symbol(lookup))
                }
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
            }
            let segments = CodebaseReplySegments.split(turn.reply.text)
            ForEach(Array(segments.enumerated()), id: \.offset) { _, segment in
                switch segment {
                case .text(let text):
                    Text(Self.inline(CodebaseCitation.linked(text, files: files), codeLinks: Self.codeLinks(text, files: files)))
                        .font(.ui(13))
                        .foregroundStyle(Palette.label)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                case .code(let code, let index):
                    codeBlock(code, index: index)
                }
            }
            if turn.cut != nil, turn.state == .done { cutLine }
            switch turn.state {
            case .streaming where turn.reply.text.isEmpty:
                ProgressView().controlSize(.small)
            case .failed(let reason):
                Label(reason, systemImage: "exclamationmark.triangle.fill").font(.ui(12)).foregroundStyle(Palette.negative)
            default:
                EmptyView()
            }
        }
        .tint(Palette.violet)
        .environment(\.openURL, OpenURLAction { url in
            if let citation = CodebaseCitation(link: url.absoluteString) {
                model.openAssistantCitation(citation)
                return .handled
            }
            if let pattern = CodebaseCitation.searchPattern(link: url.absoluteString) {
                model.showAssistantSearch(pattern)
                return .handled
            }
            return .systemAction
        })
    }

    /// Under a reply that stopped at the output limit, or for any other reason short of finishing: one quiet line, and Continue on
    /// the newest reply only, off while a reply is on its way.
    private var cutLine: some View {
        HStack(spacing: 8) {
            Text(turn.cut?.line ?? "").font(.ui(11.5)).foregroundStyle(Palette.label3)
            if codebase.session.chat.last?.id == turn.id {
                Button("Continue") { model.continueAssistant() }
                    .buttonStyle(.opengrind(.ghost, .small))
                    .disabled(!codebase.offersContinue(turn) || model.isFinished)
                    .help("Ask the assistant to carry on from where it stopped")
            }
        }
    }

    private func codeBlock(_ code: String, index: Int) -> some View {
        let copied = codebase.copied.map { $0.turn == turn.id && $0.block == index } ?? false
        return VStack(alignment: .leading, spacing: 0) {
            HStack {
                Spacer()
                Button {
                    model.copyFromAssistant(turn: turn.id, block: index)
                } label: {
                    Label(copied ? "Copied" : "Copy", systemImage: copied ? "checkmark" : "doc.on.doc").font(.ui(11, .medium))
                }
                .buttonStyle(.opengrind(.ghost, .small))
                .disabled(turn.state != .done)
                .help("Copy this code, then paste it where you want it")
            }
            .padding(.horizontal, 4)
            .padding(.top, 2)
            ScrollView(.horizontal) {
                Text(code)
                    .font(.mono(12))
                    .foregroundStyle(Palette.label)
                    .textSelection(.enabled)
                    .padding(.horizontal, 12)
                    .padding(.bottom, 10)
            }
            .scrollIndicators(.never)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// A search's magnifying glass, or a read's page.
    static func symbol(_ lookup: CodebaseLookup) -> String {
        lookup.request.tool == .read ? "doc.text" : "magnifyingglass"
    }

    /// `codeLinks`: links whose words are a code span. The Markdown parser drops a code span's style inside a link, so those get the
    /// monospace by hand.
    static func inline(_ text: String, codeLinks: Set<String> = []) -> AttributedString {
        var out = (try? AttributedString(markdown: text, options: .init(interpretedSyntax: .inlineOnlyPreservingWhitespace))) ?? AttributedString(text)
        for run in out.runs where run.link.map({ codeLinks.contains($0.absoluteString) }) == true {
            out[run.range].font = .mono(12)
        }
        return out
    }

    /// The links of the citations in `text` written as one code span, `` `path:12` ``.
    static func codeLinks(_ text: String, files: [String]) -> Set<String> {
        Set(CodebaseCitation.find(in: text, files: files).filter { $0.written.hasPrefix("`") && $0.written.hasSuffix("`") }.map(\.link))
    }
}

/// A reply's text cut into prose and code blocks, the blocks numbered as `CodebaseReply.codeBlocks` numbers them.
enum CodebaseReplySegments: Equatable {
    case text(String)
    case code(String, index: Int)

    static func split(_ text: String) -> [CodebaseReplySegments] {
        var out: [CodebaseReplySegments] = []
        var prose: [Substring] = []
        var code: [Substring] = []
        var fence: String?
        var index = 0
        func flushProse() {
            let joined = prose.joined(separator: "\n").trimmingCharacters(in: .newlines)
            if !joined.isEmpty { out.append(.text(joined)) }
            prose = []
        }
        for line in text.split(separator: "\n", omittingEmptySubsequences: false) {
            let trimmed = line.drop { $0 == " " }
            if let open = fence {
                if trimmed.hasPrefix(open) {
                    out.append(.code(code.joined(separator: "\n"), index: index))
                    index += 1
                    code = []
                    fence = nil
                } else {
                    code.append(line)
                }
            } else if trimmed.hasPrefix("```") || trimmed.hasPrefix("~~~") {
                flushProse()
                fence = String(trimmed.prefix(3))
            } else {
                prose.append(line)
            }
        }
        if fence != nil {
            out.append(.code(code.joined(separator: "\n"), index: index))
        } else {
            flushProse()
        }
        return out
    }
}

// MARK: - Output

/// Under the editor, in the room's `ResultsPanel`: a Result tab, the run's headline large in its colour, then each phase's tests, the time a large test
/// took, the examples' printed output, and an assessment's Submit. An example's input and expected value show; a large test is its
/// number, its verdict and its time, never what it held. A run of the round judges no hidden edge test, so none shows here before Finish.
struct CodebaseOutput: View {
    let model: PracticeModel
    let codebase: CodebaseRoom
    /// The height the code's area and the results share, and what that area keeps (`ResultsPanelLayout.clamp`).
    var available: CGFloat = 0
    var kept = ResultsPanelLayout.editorLeast
    /// Finish's verdict passed every task: the Accepted moment in place of the last run's output (`SolveSlot`).
    var solve: SolveSlot? = nil
    @State private var showsPrinted = false
    /// Phases whose passed examples are listed, and whose failures past the first few are.
    @State private var showsPassed: Set<String> = []
    @State private var showsAllFailed: Set<String> = []
    /// The test whose Copy was just pressed, for the tick.
    @State private var copied: String?

    var hasNews: Bool {
        model.isRunningCode || codebase.session.lastRun != nil || codebase.session.submission != nil || codebase.submitProblem != nil
            || solve?.card != nil
    }

    var body: some View {
        ResultsPanel(available: available, kept: kept, hasDetails: hasNews, glow: (solve?.card != nil, solve?.animates ?? false)) {
            head
        } details: {
            VStack(alignment: .leading, spacing: 12) {
                if let solve, let card = solve.card, !model.isRunningCode {
                    solveMoment(solve, card: card)
                } else if model.isRunningCode {
                    HStack(spacing: 8) {
                        ProgressView().controlSize(.small)
                        Text(codebase.isSubmitting ? "Judging every hidden test…" : codebase.isJudging ? "Judging every test…" : runningWords)
                            .font(.ui(12.5, .medium)).foregroundStyle(Palette.label2)
                        if codebase.session.framework != nil { CodebaseRunClock() }
                    }
                } else if let run = codebase.session.lastRun {
                    if let report = run.report {
                        appVerdict(run, report: report)
                        appRunDetails(run, report: report)
                    } else {
                        runVerdict(run)
                        runDetails(run)
                    }
                    if let submission = codebase.session.submission { submissionLine(submission) }
                    if let problem = codebase.submitProblem {
                        Text(problem).font(.ui(12)).foregroundStyle(Palette.negative)
                    }
                } else if let submission = codebase.session.submission {
                    submissionLine(submission)
                } else if let problem = codebase.submitProblem {
                    Text(problem).font(.ui(12)).foregroundStyle(Palette.negative)
                }
            }
            .padding(.horizontal, 16)
            .padding(.top, 14)
            .padding(.bottom, 14)
            .frame(maxWidth: .infinity, alignment: .leading)
        }
    }

    /// The panel's header, as every coding room's: its one tab, Result, with the last run's colour; then where the error points, an
    /// app task's Tests and Console, and the run's time. The project's tests are the Tests file tab over the code, so there is no
    /// Tests tab here.
    private var head: some View {
        HStack(spacing: 10) {
            HStack(spacing: 5) {
                Text("Result").font(.ui(12.5, .semibold)).foregroundStyle(Palette.label)
                if !model.isRunningCode, let run = codebase.session.lastRun {
                    Circle().fill(run.result.status == .passed ? Palette.positive : Palette.negative).frame(width: 5, height: 5)
                    let counts = runCounts(run)
                    if counts.total > 0, run.result.status.ranTests {
                        // "12/12", so a folded panel still says how the run went.
                        let passed = run.result.status == .passed
                        CountBadge(text: "\(counts.passed)/\(counts.total)", passed: passed).padding(.leading, 3)
                    }
                }
            }
            .padding(.horizontal, 2)
            .frame(maxHeight: .infinity)
            .overlay(alignment: .bottom) { Rectangle().fill(Palette.accent).frame(height: 2) }
            Spacer(minLength: 8)
            if !model.isRunningCode, let run = codebase.session.lastRun {
                if let report = run.report {
                    if CodebaseAppRun.console(report, tests: run.dossier.tests) != nil {
                        ChoiceTrack(options: [false, true], selection: Binding(get: { codebase.showsConsole }, set: { codebase.showsConsole = $0 }),
                                    title: { $0 ? "Console" : "Tests" },
                                    help: { $0 ? "Everything the run printed, as a terminal shows it" : "Each test's result" }, compact: true)
                    }
                } else if let location = model.codebaseErrorLocation {
                    Button { model.openLocation(location) } label: {
                        Label("\(location.path):\(location.line)", systemImage: "arrow.up.forward.square").font(.mono(11.5, .medium))
                    }
                    .buttonStyle(.opengrind(.ghost, .small))
                }
                Text(String(format: "%.1f s", run.result.wallTimeMs / 1000))
                    .font(.mono(11)).foregroundStyle(Palette.label3)
            }
        }
        .frame(height: 40)
    }

    /// Every task done: the check, "All tasks done" with the verdict's counts, the card, and the tasks ticked.
    private func solveMoment(_ solve: SolveSlot, card: SolveCard) -> some View {
        let tasks = codebase.session.progress.phases
        let tested = codebase.session.verdict?.result.testedCases ?? []
        var quiet = [tested.isEmpty ? nil : "\(tested.filter(\.passed).count) of \(Format.count(tested.count, "test"))"].compactMap { $0 }
        quiet.append(Format.count(tasks.count, "task"))
        return VStack(alignment: .leading, spacing: 14) {
            SolveHeadline(word: card.headline, quiet: quiet.joined(separator: " · "), animates: solve.animates)
            SolveCardView(card: card, animates: solve.animates, isOpening: solve.isOpening,
                          goNext: solve.goNext, compare: solve.compare, quiet: solve.quiet)
            ChipFlow(spacing: 18) {
                ForEach(tasks, id: \.id) { phase in
                    Label(phase.title, systemImage: "checkmark")
                        .labelStyle(.titleAndIcon)
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.label2)
                        .fixedSize()
                }
            }
            .padding(.leading, 10)
        }
        .onAppear { solve.drawn() }
    }

    /// A run's headline, large, in its colour: the check before it when every test passed, and "3 remain" after it when some didn't.
    private func verdictLine(_ text: String, passed: Bool, remaining: Int = 0) -> some View {
        HStack(alignment: .center, spacing: 10) {
            if passed { DrawnCheck(size: 20, animates: false) }
            Text(text)
                .font(.ui(17, .semibold))
                .tracking(-0.2)
                .foregroundStyle(passed ? Palette.positive : Palette.negative)
                .fixedSize(horizontal: false, vertical: true)
            if !passed, let remain = RunSummary.remainWords(remaining) { RemainPill(text: remain) }
        }
    }

    /// The tests a run judged and how many passed: an app task's visible tests, else each phase's.
    private func runCounts(_ run: CodebaseRun) -> (passed: Int, total: Int) {
        if let report = run.report {
            let visible = run.dossier.tests.filter(\.visible)
            let lines = CodebaseAppRun.output(report, tests: visible, language: codebase.session.language)
            return (lines.filter { $0.kind == .passed }.count, visible.count)
        }
        let rows = CodebaseRoom.rows(of: run, question: codebase.question, language: codebase.session.language)
        return (rows.reduce(0) { $0 + $1.passed }, rows.reduce(0) { $0 + $1.tests.count })
    }

    /// What Run says while it works: an app task's framework takes a while to start.
    private var runningWords: String {
        codebase.session.framework.map { "Starting \($0.title) and running the tests…" } ?? "Running the tests…"
    }

    /// An app task's run: its headline.
    private func appVerdict(_ run: CodebaseRun, report: AppReport) -> some View {
        let lines = CodebaseAppRun.output(report, tests: run.dossier.tests.filter(\.visible), language: codebase.session.language)
        let passed = lines.filter { $0.kind == .passed }.count
        // "2 of 3 tests failed" already says what remains.
        return verdictLine(CodebaseAppRun.headline(run.result.status, passed: passed, of: run.dossier.tests.filter(\.visible).count),
                           passed: run.result.status == .passed)
    }

    /// Under it, the compile errors, what stopped the run, the failing tests with their message and place, and the passing ones
    /// (`CodebaseAppRun.output`), each with what it printed behind a disclosure. Console shows the run's whole output instead, as a
    /// terminal would. The panel scrolls them.
    @ViewBuilder private func appRunDetails(_ run: CodebaseRun, report: AppReport) -> some View {
        let lines = CodebaseAppRun.output(report, tests: run.dossier.tests.filter(\.visible), language: codebase.session.language)
        let console = CodebaseAppRun.console(report, tests: run.dossier.tests)
        if let console, codebase.showsConsole {
            Text(console)
                .font(.mono(11.5)).foregroundStyle(Palette.label).textSelection(.enabled)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
                .padding(10)
                .background(Palette.panel, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        } else {
            VStack(alignment: .leading, spacing: 6) {
                ForEach(Array(lines.enumerated()), id: \.offset) { _, line in appLine(line) }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        }
    }

    /// A test's Output disclosure, and what it printed under it when open.
    @ViewBuilder private func printedOutput(_ line: CodebaseAppRun.Line) -> some View {
        if let output = line.output {
            let open = codebase.openOutputs.contains(line.title)
            Button {
                if open { codebase.openOutputs.remove(line.title) } else { codebase.openOutputs.insert(line.title) }
            } label: {
                HStack(spacing: 4) {
                    Image(systemName: "chevron.right").font(.ui(9, .bold)).rotationEffect(.degrees(open ? 90 : 0))
                    Text(Self.outputLabel(output)).font(.ui(11.5, .medium))
                }
                .foregroundStyle(Palette.label2)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .help(open ? "Hide what this test printed" : "Show what the code printed while this test ran")
            .padding(.leading, 16)
            if open {
                Text(output)
                    .font(.mono(11.5)).foregroundStyle(Palette.label).textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .padding(8)
                    .background(Palette.panel, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 6, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                .padding(.leading, 16)
            }
        }
    }

    /// "Output (3 lines)": a test's disclosure; "Output (200+ lines)" when it was cut.
    static func outputLabel(_ output: String) -> String {
        let lines = output.split(separator: "\n", omittingEmptySubsequences: false)
        let cut = lines.last?.hasPrefix("[… ") == true
        let count = lines.count - (cut ? 1 : 0)
        return "Output (\(count)\(cut ? "+" : "") \(count == 1 && !cut ? "line" : "lines"))"
    }

    @ViewBuilder private func appLine(_ line: CodebaseAppRun.Line) -> some View {
        switch line.kind {
        case .compile, .stopped:
            Text(line.title)
                .font(.mono(11.5)).foregroundStyle(Palette.label).textSelection(.enabled)
                .fixedSize(horizontal: false, vertical: true)
        case .failed:
            VStack(alignment: .leading, spacing: 2) {
                HStack(spacing: 6) {
                    Image(systemName: "xmark").font(.ui(10, .bold)).foregroundStyle(Palette.negative)
                    Text(line.title).font(.mono(12, .medium)).foregroundStyle(Palette.label)
                    if let place = line.place { placeButton(place) }
                    Spacer(minLength: 8)
                    askButton(CodebaseFailureNote(line))
                }
                if let message = line.message {
                    Text(message)
                        .font(.mono(11.5)).foregroundStyle(Palette.label2).textSelection(.enabled)
                        .lineLimit(6)
                        .fixedSize(horizontal: false, vertical: true)
                        .padding(.leading, 16)
                }
                printedOutput(line)
            }
        case .passed:
            VStack(alignment: .leading, spacing: 2) {
                HStack(spacing: 6) {
                    Image(systemName: "checkmark").font(.ui(10, .bold)).foregroundStyle(Palette.positive)
                    Text(line.title).font(.mono(12)).foregroundStyle(Palette.label2)
                }
                printedOutput(line)
            }
        }
    }

    static func fileName(_ path: String) -> String { path.split(separator: "/").last.map(String.init) ?? path }

    /// `file:line`, which opens the file there.
    private func placeButton(_ place: String) -> some View {
        let parts = place.split(separator: ":")
        let line = parts.count > 1 ? Int(parts[parts.count - 1]) : nil
        let path = line == nil ? place : parts.dropLast().joined(separator: ":")
        return Button { if let line { model.openLocation(BuildErrorLocation(path: path, line: line)) } } label: {
            // The file's name and line: a framework's test paths run deep, and the line is what must show. The whole path is its tip.
            Text(line.map { "\(Self.fileName(path)):\($0)" } ?? Self.fileName(path))
                .font(.mono(11.5)).lineLimit(1)
        }
        .help(place)
        .buttonStyle(.opengrind(.ghost, .small))
        .disabled(line == nil || codebase.session.project.files[path] == nil)
    }

    /// A run's headline, then what the room adds on its own line.
    private func runVerdict(_ run: CodebaseRun) -> some View {
        let counts = runCounts(run)
        let parts = headlineParts(run, passed: counts.passed, total: counts.total)
        return VStack(alignment: .leading, spacing: 4) {
            verdictLine(parts.count, passed: run.result.status == .passed,
                        remaining: run.result.status.ranTests ? counts.total - counts.passed : 0)
            if let follow = parts.follow {
                Text(follow).font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
            }
        }
    }

    /// Under it, the whole message of a run that reached no test, and each phase's tests.
    @ViewBuilder private func runDetails(_ run: CodebaseRun) -> some View {
        let rows = CodebaseRoom.rows(of: run, question: codebase.question, language: codebase.session.language)
        let total = rows.reduce(0) { $0 + $1.tests.count }
        if total == 0, let message = run.result.message {
            Text(message).font(.mono(12)).foregroundStyle(Palette.label).textSelection(.enabled)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
        }
        VStack(alignment: .leading, spacing: 8) {
            ForEach(rows) { row in phaseRow(row) }
            let printed = CodebaseRoom.printed(of: run)
            if !printed.isEmpty {
                Button(showsPrinted ? "Hide printed output" : "Show printed output") { showsPrinted.toggle() }
                    .buttonStyle(.opengrind(.ghost, .small))
                if showsPrinted {
                    Text(printed).font(.mono(11.5)).foregroundStyle(Palette.label2).textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                        .frame(maxWidth: .infinity, alignment: .leading)
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    /// Every word the output draws for a run, in order: what a test reads to check that nothing held back is on screen. The body
    /// draws its text from the same functions.
    func drawnText(_ run: CodebaseRun) -> [String] {
        let rows = CodebaseRoom.rows(of: run, question: codebase.question, language: codebase.session.language)
        var text = [headline(run, passed: rows.reduce(0) { $0 + $1.passed }, total: rows.reduce(0) { $0 + $1.tests.count })]
        for row in rows {
            text.append("\(row.title) \(row.passed)/\(row.tests.count)")
            let failing = Self.failing(row)
            for test in failing.prefix(Self.linesPerPhase) { text += test.kind == .large ? [Self.largeLine(test)] : Self.exampleLines(test) }
            if let hidden = Self.hiddenLine(row) { text.append(hidden) }
            text += Self.passedLarge(row).map(Self.largeLine)
        }
        let printed = CodebaseRoom.printed(of: run)
        if !printed.isEmpty { text.append(printed) }
        return text
    }

    /// A phase's failing tests, examples and large ones, in the order they ran: they come first and are open.
    static func failing(_ row: CodebaseOutputRow) -> [CodebaseOutputRow.Test] {
        row.tests.filter { $0.kind != .hidden && !$0.passed }
    }

    /// Large tests that passed: a number, a time against the limit, always on show.
    static func passedLarge(_ row: CodebaseOutputRow) -> [CodebaseOutputRow.Test] {
        row.tests.filter { $0.kind == .large && $0.passed }
    }

    static func passedExamples(_ row: CodebaseOutputRow) -> [CodebaseOutputRow.Test] {
        row.tests.filter { $0.kind == .example && $0.passed }
    }

    static func exampleLines(_ test: CodebaseOutputRow.Test) -> [String] {
        [test.name + (test.failure.map { " · \($0.label)" } ?? "")]
            + (test.example.map { ["input    \($0.input)", "expected \($0.output)"] } ?? []) + (test.actual.map { ["got      \($0)"] } ?? [])
            + (test.error.map { [$0] } ?? [])
    }

    /// The hidden tests of a phase, as a count: their ids name the edges they check.
    static func hiddenLine(_ row: CodebaseOutputRow) -> String? {
        let hidden = row.tests.filter { $0.kind == .hidden }
        return hidden.isEmpty ? nil : "Hidden tests: \(hidden.filter(\.passed).count) of \(hidden.count) passed"
    }

    /// "Large test 2 · 1.4 s of 4.0 s" when it passed, and why when it didn't: "Large test 2 · wrong answer", "Large test 1 · too slow ·
    /// over 4.0 s". What it held is never said; only how it ended.
    static func largeLine(_ test: CodebaseOutputRow.Test) -> String {
        guard !test.passed else { return time(test).map { "\(test.name) · \($0)" } ?? test.name }
        return "\(test.name) · \(reason(test))"
    }

    /// Why a test failed, in a few words: the cause, and for a large test that ran, how long it took against its limit, so a wrong
    /// answer at 3.9 s of 4.0 s still says how near the limit it was. A time of nothing (a runner that didn't measure) is left out.
    static func reason(_ test: CodebaseOutputRow.Test) -> String {
        let why = test.failure ?? (test.timedOut ? .slow : .wrong)
        guard test.kind == .large else { return why.label }
        let limit = test.limitMs.map { seconds(Double($0)) }
        let took = test.timeMs.flatMap { $0 > 0 ? seconds($0) : nil }
        if why == .slow {
            guard let limit else { return why.label }
            // A test stopped at its limit took about as long as the limit; only a longer time is worth saying.
            let over = test.timeMs.map { $0 > Double(test.limitMs ?? 0) } ?? false
            return "\(why.label) · " + (over ? "\(took ?? ""), over \(limit)" : "over \(limit)")
        }
        guard let took else { return why.label }
        return "\(why.label) · \(took)" + (limit.map { " of \($0)" } ?? "")
    }

    private func headline(_ run: CodebaseRun, passed: Int, total: Int) -> String {
        let parts = headlineParts(run, passed: passed, total: total)
        return parts.follow.map { "\(parts.count). \($0)" } ?? parts.count
    }

    /// The headline's count ("All 12 tests passed", "9 of 12 tests passed") and the sentence after it, if the room has one.
    private func headlineParts(_ run: CodebaseRun, passed: Int, total: Int) -> (count: String, follow: String?) {
        switch run.result.status {
        case .compileError: return ("The project didn't compile or load.", nil)
        case .unavailable: return (run.result.message ?? "This language can't run here.", nil)
        case .internalError: return (run.result.message ?? "The run didn't finish.", nil)
        default: break
        }
        let count = run.result.status == .passed && total > 0 && passed == total
            ? (total == 1 ? "The test passed" : "All \(total) tests passed")
            : "\(passed) of \(Format.count(total, "test")) passed"
        if codebase.question.testsMissing {
            // The large tests come with the hidden ones, and Finish can't judge without them.
            return (count, "The hidden and large tests aren't downloaded yet, so Finish can't judge them.")
        } else if let opened = codebase.justOpened {
            return (count, "\(opened.title) is open.")
        } else if codebase.session.progress.isComplete, codebase.format != .assessment {
            // A run of the round judged no hidden test: passing it isn't passing the phases.
            return (count, "Every phase is open. Finish runs the hidden tests.")
        } else if codebase.session.progress.isComplete {
            return (count, "Submit when you're ready.")
        }
        return (count, nil)
    }

    private func phaseRow(_ row: CodebaseOutputRow) -> some View {
        let failing = Self.failing(row)
        let allFailed = showsAllFailed.contains(row.id)
        let passedExamples = Self.passedExamples(row)
        return VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 8) {
                Text(row.title).font(.ui(12, .medium)).foregroundStyle(Palette.label2).lineLimit(1)
                Text("\(row.passed)/\(row.tests.count)").font(.mono(11)).foregroundStyle(Palette.label3)
                HStack(spacing: 2) {
                    ForEach(row.tests) { test in
                        Capsule().fill(test.passed ? Palette.positive : Palette.negative).frame(width: 3, height: 12)
                    }
                }
                .accessibilityHidden(true)
            }
            // Failing tests first, each open: its name and why, then what it was given and what came back, and its own Copy.
            // A hidden test's id names the edge it checks, so it is only ever counted; a large test is never shown what it held.
            // Two columns when there's room for two failures side by side, one under the other otherwise.
            LazyVGrid(columns: [GridItem(.adaptive(minimum: 320), spacing: 24, alignment: .topLeading)], alignment: .leading, spacing: 10) {
                ForEach(allFailed ? failing : Array(failing.prefix(Self.linesPerPhase))) { test in
                    testLine(test, in: row)
                }
            }
            if failing.count > Self.linesPerPhase {
                Button(allFailed ? "Show fewer" : "Show \(failing.count - Self.linesPerPhase) more") {
                    if allFailed { showsAllFailed.remove(row.id) } else { showsAllFailed.insert(row.id) }
                }
                .buttonStyle(.opengrind(.ghost, .small))
            }
            if let hidden = Self.hiddenLine(row) {
                countLine(hidden, passed: row.tests.allSatisfy { $0.kind != .hidden || $0.passed })
            }
            ForEach(Self.passedLarge(row)) { test in
                HStack(spacing: 6) {
                    countLine(Self.largeLine(test), passed: true)
                    Spacer(minLength: 8)
                    copyButton(test, in: row)
                }
            }
            if !passedExamples.isEmpty {
                let open = showsPassed.contains(row.id)
                Button {
                    if open { showsPassed.remove(row.id) } else { showsPassed.insert(row.id) }
                } label: {
                    Label(open ? "Hide the passed examples" : "\(Format.count(passedExamples.count, "example")) passed",
                          systemImage: open ? "chevron.down" : "chevron.right")
                        .font(.ui(11.5))
                }
                .buttonStyle(.opengrind(.ghost, .small))
                if open {
                    ForEach(passedExamples) { test in
                        HStack(spacing: 6) {
                            countLine(test.name, passed: true)
                            Spacer(minLength: 8)
                            copyButton(test, in: row)
                        }
                    }
                }
            }
        }
    }

    private func countLine(_ text: String, passed: Bool) -> some View {
        HStack(spacing: 6) {
            Image(systemName: passed ? "checkmark" : "xmark")
                .font(.ui(9, .bold)).foregroundStyle(passed ? Palette.positive : Palette.negative)
            Text(text).font(.ui(12)).foregroundStyle(Palette.label)
        }
    }

    /// Ask, on a failing test (With AI): the failure goes to the assistant's field as a chip, with a short question to change.
    @ViewBuilder private func askButton(_ note: CodebaseFailureNote) -> some View {
        if codebase.format.withAI, !model.isFinished {
            Button { model.askAboutFailure(note) } label: {
                Label("Ask", systemImage: "sparkles").font(.ui(11, .medium))
            }
            .buttonStyle(.opengrind(.ghost, .small))
            .help("Ask the assistant about this failure: it goes with your question")
            .accessibilityLabel("Ask the assistant about \(note.test)")
        }
    }

    /// One Copy a test: its name, input, expected and actual output as labelled plain text, so one test's input never travels with
    /// another's output.
    private func copyButton(_ test: CodebaseOutputRow.Test, in row: CodebaseOutputRow) -> some View {
        let key = "\(row.id)/\(test.id)"
        let done = copied == key
        return Button {
            NSPasteboard.general.clearContents()
            NSPasteboard.general.setString(test.copyText, forType: .string)
            copied = key
            Task {
                try? await Task.sleep(for: .seconds(1.6))
                if copied == key { copied = nil }
            }
        } label: {
            Label(done ? "Copied" : "Copy", systemImage: done ? "checkmark" : "doc.on.doc").font(.ui(11, .medium))
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .help("Copy this test: its name, input, expected and actual output")
        .accessibilityLabel("Copy \(test.name)")
    }

    private func testLine(_ test: CodebaseOutputRow.Test, in row: CodebaseOutputRow) -> some View {
        VStack(alignment: .leading, spacing: 3) {
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Image(systemName: test.passed ? "checkmark" : "xmark")
                    .font(.ui(9, .bold)).foregroundStyle(test.passed ? Palette.positive : Palette.negative)
                Text(test.name).font(test.kind == .large ? .ui(12) : .mono(11.5, .medium)).foregroundStyle(Palette.label)
                    .lineLimit(2).fixedSize(horizontal: false, vertical: true)
                Spacer(minLength: 8)
                if !test.passed { askButton(CodebaseRoom.failureNote(test)) }
                copyButton(test, in: row)
            }
            if !test.passed {
                Text(Self.reason(test)).font(.ui(11.5, .semibold)).foregroundStyle(Palette.negative).padding(.leading, 15)
            }
            if test.kind == .large, !test.passed {
                Text("What it was given is a large file, kept back.").font(.ui(11.5)).foregroundStyle(Palette.label3).padding(.leading, 15)
            }
            if let example = test.example, !test.passed {
                Group {
                    Text("input    \(example.input)").lineLimit(2)
                    if let expected = test.expectedValue, let actual = test.actualValue {
                        // Printed the same way, the value that differs in bold, so the failure is the value and never the spacing.
                        let comparison = ValueComparison.compare(expected: expected, got: actual)
                        Text(AttributedString("expected ") + ValueComparison.text(comparison.expected, size: 11.5, color: Palette.label2))
                        Text(AttributedString("got      ") + ValueComparison.text(comparison.got, size: 11.5, color: Palette.label2,
                                                                                  differs: Palette.negative))
                    } else {
                        Text("expected \(example.output)")
                        if let actual = test.actual { Text("got      \(actual)") }
                    }
                    if let error = test.error { Text(error).foregroundStyle(Palette.negative) }
                }
                .font(.mono(11.5))
                .foregroundStyle(Palette.label2)
                .textSelection(.enabled)
                .lineLimit(2)
                .padding(.leading, 15)
            }
        }
    }

    static let linesPerPhase = 4

    /// A large test's time against its limit: "1.4 s of 4 s", or that it ran out.
    static func time(_ test: CodebaseOutputRow.Test) -> String? {
        guard let ms = test.timeMs else { return nil }
        let limit = test.limitMs.map { " of \(Self.seconds(Double($0)))" } ?? ""
        return test.timedOut ? "ran out of time\(limit.isEmpty ? "" : " (\(Self.seconds(Double(test.limitMs ?? 0))))")" : "\(Self.seconds(ms))\(limit)"
    }

    static func seconds(_ ms: Double) -> String {
        ms >= 10_000 ? String(format: "%.0f s", ms / 1000) : String(format: "%.1f s", ms / 1000)
    }

    private func submissionLine(_ submission: CodebaseRun) -> some View {
        let hidden = Set(submission.dossier.tests.filter { !$0.visible }.map(\.id))
        let cases = submission.result.testedCases.filter { hidden.contains($0.testID) }
        let passed = cases.filter(\.passed).count
        return HStack(spacing: 8) {
            Image(systemName: "paperplane.fill").font(.ui(11)).foregroundStyle(Palette.label3)
            Text(submission.result.status.ranTests
                 ? "Submitted: \(passed) of \(Format.count(cases.count, "hidden test")) passed."
                 : "Submitted: the project didn't run. \(submission.result.message ?? "")")
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label)
        }
    }
}

extension ValueComparison {
    /// The parts as one line of text: the differing ones in bold, and in `differs` colour where given.
    static func text(_ parts: [Part], size: CGFloat, color: Color, differs: Color? = nil) -> AttributedString {
        var line = AttributedString()
        for part in parts {
            var piece = AttributedString(part.text)
            piece.font = .mono(size, part.differs ? .bold : .regular)
            piece.foregroundColor = part.differs ? (differs ?? color) : color
            line.append(piece)
        }
        return line
    }
}

/// The seconds a run has taken, while an app task's framework starts and runs.
struct CodebaseRunClock: View {
    @State private var started = Date()

    var body: some View {
        TimelineView(.periodic(from: started, by: 1)) { context in
            Text("\(Int(context.date.timeIntervalSince(started))) s")
                .font(.mono(11.5)).foregroundStyle(Palette.label3)
                .monospacedDigit()
        }
    }
}
