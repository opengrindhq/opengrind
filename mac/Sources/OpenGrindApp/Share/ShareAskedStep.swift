import OpenGrindCore
import OpenGrindSession
import SwiftUI
import UniformTypeIdentifiers

/// Step 2: one box for what you remember, "Is it this one?" under it, and the list of questions it fills: each a row with its round,
/// its name, its category and a twist. A row dragged onto another joins that round; the round's tag changes its stage.
struct ShareAskedStep: View {
    @Bindable var app: AppModel
    @Binding var draft: ShareDraft
    @Bindable var matcher: ShareMatcher
    @FocusState private var boxFocused: Bool
    /// The suggestion ⏎ adds: 0 is the best, the last one "Add it as a new question".
    @State private var highlighted = 0
    /// Rows whose twist field is open.
    @State private var twisting: Set<String> = []
    @State private var dropTarget: String?
    @State private var endTargeted = false

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("What did they ask?")
                .font(.ui(17, .semibold))
                .foregroundStyle(Palette.label)
            Text("The name if you know it, or whatever you remember about it.")
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
                .padding(.top, 4)
            box.padding(.top, 14)
            if showsSuggestions {
                suggestions.padding(.top, 8)
            }
            if !rows.isEmpty {
                list.padding(.top, 18)
            }
        }
        .onAppear { boxFocused = true }
        .onChange(of: matcher.text) { highlighted = 0 }
        .onChange(of: matcher.suggestions) { highlighted = 0 }
    }

    private var rows: [ShareFlow.Row] { ShareFlow.rows(draft) }
    private var typed: String { matcher.text.trimmingCharacters(in: .whitespacesAndNewlines) }
    private var showsSuggestions: Bool { !typed.isEmpty }

    // MARK: The box

    private var box: some View {
        FieldChrome(height: 38) {
            HStack(spacing: 8) {
                Image(systemName: "magnifyingglass")
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.label3)
                PromptedField(prompt, text: Binding(get: { matcher.text }, set: { matcher.type($0) }), prompt: prompt, well: false)
                    .focused($boxFocused)
                    .onSubmit(submit)
                    .onKeyPress(.downArrow) {
                        guard showsSuggestions else { return .ignored }
                        highlighted = min(highlighted + 1, matcher.suggestions.count)
                        return .handled
                    }
                    .onKeyPress(.upArrow) {
                        guard showsSuggestions else { return .ignored }
                        highlighted = max(highlighted - 1, 0)
                        return .handled
                    }
                    .onKeyPress(.escape) {
                        guard showsSuggestions else { return .ignored }
                        matcher.clear()
                        return .handled
                    }
                if matcher.isAsking {
                    ProgressView().controlSize(.small).scaleEffect(0.8)
                } else if showsSuggestions {
                    KeyHint("esc")
                }
            }
            .font(.ui(13.5))
        }
    }

    private var prompt: String { rows.isEmpty ? "Two Sum, or “the cache one that evicts the oldest”" : "Another question…" }

    /// ⏎: ask the matcher when it may help; otherwise add what's highlighted.
    private func submit() {
        guard !typed.isEmpty else { return }
        Task {
            if await matcher.submit() { return }
            if highlighted < matcher.suggestions.count { add(matcher.suggestions[highlighted]) } else { addNew() }
        }
    }

    // MARK: Is it this one?

    private var suggestions: some View {
        VStack(alignment: .leading, spacing: 6) {
            if let best = matcher.suggestions.first {
                HStack(spacing: 7) {
                    Image(systemName: "sparkles").font(.ui(12, .semibold)).foregroundStyle(Palette.accentText)
                    Text("Is it this one?").font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    Spacer()
                    if matcher.isAsking { Text("Looking a bit further…").font(.ui(11.5)).foregroundStyle(Palette.label3) }
                }
                .padding(.horizontal, 4)
                .padding(.bottom, 2)
                bestRow(best)
                ForEach(Array(matcher.suggestions.dropFirst().enumerated()), id: \.element.id) { offset, candidate in
                    otherRow(candidate, highlighted: highlighted == offset + 1)
                }
                HStack(spacing: 4) {
                    Text("None of these?").foregroundStyle(Palette.label3)
                    addNewLink("Add it as a new question")
                }
                .font(.ui(12.5))
                .padding(.horizontal, 4)
                .padding(.top, 2)
                unsureRows
            } else if matcher.isAsking {
                HStack(spacing: 8) {
                    ProgressView().controlSize(.small).scaleEffect(0.8)
                    Text("Looking through the catalog…").font(.ui(12.5)).foregroundStyle(Palette.label2)
                }
                .padding(.horizontal, 4)
                .frame(height: 30)
            } else {
                VStack(alignment: .leading, spacing: 4) {
                    Text(noMatchWords).font(.ui(12.5)).foregroundStyle(Palette.label2)
                    HStack(spacing: 4) {
                        addNewLink("Add “\(Self.newTitle(typed))” as a new question")
                            .lineLimit(1)
                    }
                    .font(.ui(12.5))
                }
                .padding(.horizontal, 4)
                unsureRows
            }
        }
        .padding(10)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// The matcher's low-confidence picks: plain rows, under the way to add it as new.
    @ViewBuilder private var unsureRows: some View {
        ForEach(matcher.unsure) { candidate in otherRow(candidate, highlighted: false) }
    }

    /// Why nothing is offered: a few words aren't enough to describe it, or the catalog has nothing like it.
    private var noMatchWords: String {
        if matcher.settled { return matcher.unsure.isEmpty ? "Nothing in the catalog looks like it." : "Nothing in the catalog is a sure match." }
        return ShareMatcher.words(typed).count < ShareMatcher.minimumWords ? "No question by that name. A few more words help find it." : "No question by that name."
    }

    private func bestRow(_ candidate: ShareMatcher.Candidate) -> some View {
        HStack(alignment: .center, spacing: 12) {
            VStack(alignment: .leading, spacing: 3) {
                HStack(spacing: 7) {
                    Text(candidate.title).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                    DifficultyPill(difficulty: candidate.difficulty)
                    if let category = ShareFlow.categoryName(candidate.category) { Tag(category) }
                }
                if !candidate.summary.isEmpty {
                    Text(candidate.summary)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            Button("Yes, add it") { add(candidate) }
                .buttonStyle(.opengrind(.primary, .small))
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous)
            .strokeBorder(highlighted == 0 ? Palette.accentRing : Palette.line2, lineWidth: highlighted == 0 ? 1.5 : 1))
    }

    private func otherRow(_ candidate: ShareMatcher.Candidate, highlighted: Bool) -> some View {
        HStack(spacing: 7) {
            Text(candidate.title).font(.ui(13, .medium)).foregroundStyle(Palette.label).lineLimit(1)
            DifficultyPill(difficulty: candidate.difficulty)
            Spacer(minLength: 8)
            Button("This one") { add(candidate) }
                .buttonStyle(.opengrind(.secondary, .small))
        }
        .padding(.leading, 12)
        .padding(.trailing, 10)
        .frame(height: 38)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous)
            .strokeBorder(highlighted ? Palette.accentRing : Palette.line2, lineWidth: highlighted ? 1.5 : 1))
    }

    private func addNewLink(_ title: String) -> some View {
        Button(action: addNew) {
            Text(title)
                .foregroundStyle(Palette.accentText)
                .underline(highlighted >= matcher.suggestions.count && !matcher.suggestions.isEmpty)
        }
        .buttonStyle(.plain)
    }

    // MARK: Adding

    private func add(_ candidate: ShareMatcher.Candidate) {
        ShareFlow.add(.init(id: candidate.id), category: candidate.category, to: &draft)
        matcher.clear()
        boxFocused = true
    }

    private func addNew() {
        guard !typed.isEmpty else { return }
        ShareFlow.add(Self.newQuestion(typed), category: nil, to: &draft)
        matcher.clear()
        boxFocused = true
    }

    /// The API takes a new question's name in 90 characters: a longer description keeps its whole text as the description.
    static let titleLimit = 90

    static func newTitle(_ text: String) -> String {
        let clean = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard clean.count > titleLimit else { return clean }
        let cut = clean.prefix(titleLimit - 1)
        let atWord = cut.lastIndex(of: " ").map { cut[..<$0] } ?? cut
        return atWord.trimmingCharacters(in: .whitespaces) + "…"
    }

    static func newQuestion(_ text: String) -> Experience.QuestionRef {
        let clean = text.trimmingCharacters(in: .whitespacesAndNewlines)
        let title = newTitle(clean)
        return .init(title: title, description: title == clean ? "" : String(clean.prefix(400)))
    }

    // MARK: The list

    private var list: some View {
        VStack(alignment: .leading, spacing: 6) {
            ForEach(rows) { row in
                ShareQuestionRow(
                    app: app, row: row, draft: $draft, twisting: twisting.contains(row.id), dropTarget: dropTarget == row.id,
                    toggleTwist: { if twisting.contains(row.id) { twisting.remove(row.id) } else { twisting.insert(row.id) } },
                    remove: {
                        twisting = []
                        ShareFlow.remove(row.id, from: &draft)
                    })
                    .draggable(row.id) {
                        Text(title(of: row))
                            .font(.ui(13, .medium))
                            .padding(.horizontal, 12)
                            .padding(.vertical, 8)
                            .background(Palette.panel, in: RoundedRectangle(cornerRadius: 8))
                    }
                    .dropDestination(for: String.self) { items, _ in
                        guard let moving = items.first else { return false }
                        twisting = []
                        ShareFlow.move(moving, onto: row.id, in: &draft)
                        return true
                    } isTargeted: { dropTarget = $0 ? row.id : (dropTarget == row.id ? nil : dropTarget) }
            }
            Text(rows.count > 1 ? "Drag a question onto another to put them in one round · Drop here for a round of its own" : "Each question you add starts the next round")
                .font(.ui(11.5))
                .foregroundStyle(endTargeted ? Palette.accentText : Palette.label3)
                .frame(maxWidth: .infinity, minHeight: 28, alignment: .leading)
                .padding(.horizontal, 4)
                .background(endTargeted ? Palette.accentTint : .clear, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                .dropDestination(for: String.self) { items, _ in
                    guard let moving = items.first else { return false }
                    twisting = []
                    ShareFlow.move(moving, onto: nil, in: &draft)
                    return true
                } isTargeted: { endTargeted = $0 }
        }
    }

    private func title(of row: ShareFlow.Row) -> String {
        row.question.id.map { app.entry($0)?.title ?? $0 } ?? row.question.title ?? "New question"
    }
}

/// One question in step 2's list: its round's tag (whose menu is the round's stage), its name, its category, a twist, and remove.
/// A question the catalog doesn't have has a dashed edge and says what happens to it.
private struct ShareQuestionRow: View {
    @Bindable var app: AppModel
    let row: ShareFlow.Row
    @Binding var draft: ShareDraft
    let twisting: Bool
    let dropTarget: Bool
    let toggleTwist: () -> Void
    let remove: () -> Void
    @State private var hovering = false

    private var round: ShareDraft.DraftRound? { draft.rounds.first { $0.id == row.round } }
    private var entry: CatalogEntry? { row.question.id.flatMap { app.entry($0) } }
    private var isNew: Bool { row.question.id == nil }

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack(alignment: isNew ? .top : .center, spacing: 10) {
                roundTag
                VStack(alignment: .leading, spacing: 2) {
                    Text(entry?.title ?? row.question.id ?? row.question.title ?? "New question")
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                        .lineLimit(isNew ? 2 : 1)
                        .help(entry?.title ?? row.question.title ?? "")
                    if isNew {
                        Text("New to us. We'll look at adding it to the catalog.")
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                    } else if let variant = row.question.variant, !variant.isEmpty, !twisting {
                        Text("Twist: \(variant)").font(.ui(12)).foregroundStyle(Palette.label2).lineLimit(1)
                    }
                }
                .frame(maxWidth: .infinity, alignment: .leading)
                .layoutPriority(1)
                category
                if !isNew {
                    Button(action: toggleTwist) {
                        Text(row.question.variant?.isEmpty == false ? "Edit twist" : "+ twist")
                            .font(.ui(12, .medium))
                            .foregroundStyle(twisting ? Palette.accentText : Palette.label3)
                            .lineLimit(1)
                            .fixedSize()
                    }
                    .buttonStyle(.plain)
                    .help("How it differed from the usual question, if it did")
                }
                IconButton(systemImage: "xmark", label: "Remove the question", size: 22, iconSize: 10, action: remove)
            }
            if twisting {
                PromptedField("How it differed from the usual question", text: variant, prompt: "How it differed from the usual question")
                    .padding(.leading, 74)
            }
        }
        .padding(.leading, 10)
        .padding(.trailing, 6)
        .padding(.vertical, 8)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
        .overlay(
            RoundedRectangle(cornerRadius: 9, style: .continuous)
                .strokeBorder(dropTarget ? Palette.accentRing : hovering ? Palette.line2 : Palette.line,
                              style: StrokeStyle(lineWidth: dropTarget ? 1.5 : 1, dash: isNew && !dropTarget ? [4, 3] : [])))
        .contentShape(Rectangle())
        .onHover { hovering = $0 }
    }

    private var variant: Binding<String> {
        Binding(
            get: { row.question.variant ?? "" },
            set: { value in
                guard let r = draft.rounds.firstIndex(where: { $0.id == row.round }), row.index < draft.rounds[r].questions.count else { return }
                draft.rounds[r].questions[row.index].variant = value
            })
    }

    /// "Round 1": its menu sets the round's stage, which otherwise follows the parts ticked in step 1.
    private var roundTag: some View {
        let stage = round?.roundStage ?? "loop"
        return Dropdown(
            title: "Round \(row.roundNumber) stage",
            items: RoundWords.stages.map { DropdownItem(id: $0.id, title: $0.name) }, selection: stage, listWidth: 200, filterable: false,
            identifier: "Round \(row.roundNumber) stage", chrome: false,
            onChoose: { ShareFlow.setStage($0, round: row.round, in: &draft) }
        ) {
            HStack(spacing: 4) {
                Text("Round \(row.roundNumber)")
                Image(systemName: "chevron.down").font(.ui(7.5, .bold)).opacity(hovering ? 0.9 : 0.45)
            }
            .font(.ui(11, .semibold))
            .foregroundStyle(Palette.label2)
            .padding(.horizontal, 7)
            .frame(height: 22)
            .background(Palette.fill, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
            .fixedSize()
        }
        .help("Round \(row.roundNumber) · \(RoundWords.title(ofStage: stage)). Click to change the stage.")
        .padding(.top, isNew ? 1 : 0)
    }

    /// The question's own category; a new question's is its round's, picked here.
    @ViewBuilder private var category: some View {
        if let entry {
            if let name = ShareFlow.categoryName(entry.category) { Tag(name, tone: .accent) }
        } else {
            let current = round?.roundCategory ?? "dsa"
            Dropdown(
                title: "Category", items: RoundWords.categories.map { DropdownItem(id: $0.id, title: ShareFlow.categoryName($0.id) ?? $0.name) },
                selection: current, listWidth: 180, filterable: false, identifier: "New question category \(row.roundNumber)", chrome: false,
                onChoose: { category in
                    guard let r = draft.rounds.firstIndex(where: { $0.id == row.round }) else { return }
                    let stage = draft.rounds[r].roundStage
                    draft.rounds[r].stage = stage
                    draft.rounds[r].category = category
                }
            ) {
                HStack(spacing: 3) {
                    Text(ShareFlow.categoryName(current) ?? "Other")
                    Image(systemName: "chevron.down").font(.ui(7, .bold))
                }
                .font(.ui(10.5, .semibold))
                .foregroundStyle(Palette.accentText)
                .padding(.horizontal, 6)
                .frame(height: 18)
                .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
                .fixedSize()
            }
            .help("Which kind of question it was")
        }
    }
}
