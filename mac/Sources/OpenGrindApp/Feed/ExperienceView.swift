import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// One interview experience as its own page (`.experience(id)`, opened from a question page, a
/// company or the feed). The feed's right column shows the same `ExperienceDetail`.
struct ExperienceView: View {
    @Bindable var app: AppModel
    let id: Int

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app)
            if let experience = app.experience(id) {
                ScrollView {
                    ExperienceDetail(app: app, experience: experience)
                        .pageMargins()
                        .padding(.top, 14)
                        .padding(.bottom, 40)
                }
                .scrollIndicators(.automatic)
            } else {
                Spacer()
                EmptyNote(systemImage: "text.bubble", title: "This post isn't here",
                          message: "It may have been removed, or the feed hasn't caught up with it yet.")
                Spacer()
            }
        }
    }
}

/// The post: who, where and when, one card per round with its questions linked to the catalog,
/// the notes, and Helpful, Save, Report (or Delete, for your own).
struct ExperienceDetail: View {
    @Bindable var app: AppModel
    let experience: Experience
    /// Whether you had marked it helpful when it opened: the published count already holds
    /// that vote, so only a change made here moves the number.
    @State private var helpfulAtOpen: Bool?
    @State private var pendingReport: String?
    /// Editing a post that wasn't published would replace a draft already started, so that is asked first.
    @State private var confirmsReopen = false
    @State private var confirmingDelete = false
    @State private var isSending = false

    private var isHelpful: Bool { app.progress.helpfulExperiences.contains(experience.id) }
    private var isSaved: Bool { app.progress.savedExperiences.contains(experience.id) }
    private var isReported: Bool { app.progress.reportedExperiences.contains(experience.id) }
    private var myPost: LocalProgress.MyPost? { app.progress.myPosts.first { $0.experience.id == experience.id } }

    static let reportReasons = [
        "Not a real interview", "Spam or advertising", "Names or details about a person", "Rude or abusive", "Something else",
    ]

    var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            header
            if myPost?.status == "held" {
                note("clock", Palette.warning, Palette.warningFill,
                     "Being checked before it goes live. Only you can see it until then.")
            } else if myPost?.status == "unsent" {
                unsentNote
            } else if let myPost, myPost.status == "hidden" {
                note("exclamationmark.circle", Palette.negative, Palette.negativeFill,
                     "Not published. \(myPost.reason ?? "It didn't pass the review.") Your other posts aren't affected.") {
                    Button("Edit and share again") {
                        if app.progress.draft?.isEmpty == false { confirmsReopen = true } else { app.reopenAsDraft(experience) }
                    }
                    .buttonStyle(.opengrind(.secondary, .small))
                }
            }
            PageMasonry(minimum: 420, spacing: 10, maxColumns: 3, columnMaximum: Metrics.readingWidth) {
                ForEach(experience.rounds, id: \.position) { round in
                    RoundCard(app: app, round: round)
                }
            }
            if let notes = experience.notes?.trimmingCharacters(in: .whitespacesAndNewlines), !notes.isEmpty {
                VStack(alignment: .leading, spacing: 8) {
                    SectionLabel("For the next person")
                    Text(notes)
                        .font(.ui(13))
                        .foregroundStyle(Palette.label)
                        .lineSpacing(2)
                        .fixedSize(horizontal: false, vertical: true)
                        .textSelection(.enabled)
                }
                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                .padding(.top, 4)
            }
            Hairline().padding(.top, 2)
            actions
        }
        .onAppear { if helpfulAtOpen == nil { helpfulAtOpen = isHelpful } }
        .confirmationDialog("Replace your draft?", isPresented: $confirmsReopen, titleVisibility: .visible) {
            Button("Replace draft", role: .destructive) { app.reopenAsDraft(experience) }
            Button("Keep draft", role: .cancel) {}
        } message: {
            Text("You've started another post. Editing this one takes its place.")
        }
        .confirmationDialog("Report this post?", isPresented: isReporting, titleVisibility: .visible) {
            Button("Report", role: .destructive) {
                if let reason = pendingReport { Task { await app.report(experience.id, reason: reason) } }
            }
            Button("Cancel", role: .cancel) {}
        } message: {
            Text("Reason: \(pendingReport ?? "")")
        }
        .confirmationDialog("Delete your post?", isPresented: $confirmingDelete, titleVisibility: .visible) {
            Button("Delete post", role: .destructive) { Task { await app.deletePost(experience.id) } }
            Button("Cancel", role: .cancel) {}
        } message: {
            Text(experience.id < 0 ? "It was never sent, so nobody has seen it. This can't be undone." : "It leaves the feed for everyone. This can't be undone.")
        }
    }

    private var isReporting: Binding<Bool> {
        Binding(get: { pendingReport != nil }, set: { if !$0 { pendingReport = nil } })
    }

    // MARK: - Header

    private var header: some View {
        HStack(alignment: .top, spacing: 14) {
            CompanyTile(name: app.companyName(experience.company), size: 40)
            VStack(alignment: .leading, spacing: 6) {
                headline
                MiddotFlow(parts: experience.metaParts)
                    .help(Ago.dated(experience.date, precision: experience.precision))
                    .font(.ui(12.5))
            }
            Spacer(minLength: 16)
            VStack(alignment: .trailing, spacing: 5) {
                HStack(spacing: 6) {
                    if myPost != nil { Tag("Yours") }
                    Text(experience.name ?? "Anonymous")
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.label2)
                }
                Text("Posted \(Ago.day(experience.postedAt).lowercased())")
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .help(Format.dateTime(experience.postedAt))
            }
            .padding(.top, 3)
        }
    }

    /// "Amazon · SDE II". The company's name opens its page when the catalog has one for the post's company id.
    @ViewBuilder private var headline: some View {
        let name = app.companyName(experience.company)
        let full = experience.headline(name)
        if app.hasCompanyPage(experience.company) {
            HStack(alignment: .firstTextBaseline, spacing: 0) {
                PostCompanyLink(name: name) { app.open(.company(experience.company)) }
                Text(String(full.dropFirst(name.count)))
                    .display(22, .bold).foregroundStyle(Palette.label).lineLimit(2).help(full)
            }
        } else {
            Text(full).display(22, .bold).foregroundStyle(Palette.label).lineLimit(2).help(full)
        }
    }

    /// Your post is on this Mac and nobody else has seen it: say so, and offer what would send it.
    private var unsentNote: some View {
        note("tray.and.arrow.up", Palette.accentText, Palette.accentTint,
             app.account == nil
                ? "Saved on this Mac, not sent yet. Sign in and it goes out."
                : "Saved on this Mac, not sent yet. It goes out by itself when OpenGrind can be reached.") {
            if app.account == nil {
                Button("Sign in") { app.requestSignIn("to send your post") }
                    .buttonStyle(.opengrind(.secondary, .small))
            } else {
                Button(isSending ? "Sending…" : "Send now") {
                    isSending = true
                    Task {
                        await app.flushOutbox()
                        isSending = false
                    }
                }
                .buttonStyle(.opengrind(.secondary, .small))
                .disabled(isSending)
            }
        }
    }

    private func note<Action: View>(_ symbol: String, _ tint: Color, _ fill: Color, _ text: String, @ViewBuilder action: () -> Action = { EmptyView() }) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Image(systemName: symbol)
                .font(.ui(12, .semibold))
                .foregroundStyle(tint)
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
            action()
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 9)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(fill, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
    }

    // MARK: - Actions

    private var helpfulCount: Int {
        let delta = (isHelpful ? 1 : 0) - ((helpfulAtOpen ?? isHelpful) ? 1 : 0)
        return max(0, experience.helpful + delta)
    }

    private var actions: some View {
        HStack(spacing: 8) {
            Button {
                Task { await app.setHelpful(experience.id, !isHelpful) }
            } label: {
                HStack(spacing: 6) {
                    Image(systemName: isHelpful ? "arrowtriangle.up.fill" : "arrowtriangle.up")
                        .font(.ui(9, .bold))
                    Text("Helpful")
                    Text("·").foregroundStyle(Palette.glyph3)
                    Text("\(helpfulCount)").font(.mono(11.5, .medium)).monospacedDigit()
                }
            }
            .buttonStyle(VoteButtonStyle(on: isHelpful))
            .help(isHelpful ? "You found this helpful" : "Mark as helpful")

            Button {
                app.toggleSaved(experience.id)
            } label: {
                HStack(spacing: 6) {
                    Image(systemName: isSaved ? "bookmark.fill" : "bookmark").font(.ui(10.5, .semibold))
                    Text(isSaved ? "Saved" : "Save")
                }
            }
            .buttonStyle(VoteButtonStyle(on: isSaved))
            .help(isSaved ? "Saved on this Mac" : "Keep it to read again")

            Spacer(minLength: 12)

            if myPost != nil {
                DeleteButton {
                    if app.deleteNeedsAccount(experience.id) { app.requestSignIn("to delete your post") } else { confirmingDelete = true }
                }
            } else if isReported {
                HStack(spacing: 5) {
                    Image(systemName: "flag.fill").font(.ui(10))
                    Text("Reported")
                }
                .font(.ui(12, .medium))
                .foregroundStyle(Palette.label3)
                .help("Thanks. You reported this post.")
            } else {
                Dropdown(
                    title: "Report", items: Self.reportReasons.map { DropdownItem(id: $0, title: $0) }, selection: nil,
                    listWidth: 240, filterable: false, identifier: "Report post", chrome: false,
                    // Signed out too: `report` saves the reason first, then asks for sign-in.
                    onChoose: { pendingReport = $0 }
                ) {
                    ReportFace()
                }
                .help("Report this post")
                // The words end on the column's edge, as Reported and Delete do; the hover band reaches past it.
                .padding(.trailing, -ReportFace.inset)
            }
        }
    }
}

/// "Report" in quiet text with a flag, darker on hover.
private struct ReportFace: View {
    /// The hover band's reach past the words.
    static let inset: CGFloat = 8

    @State private var hovering = false

    var body: some View {
        HStack(spacing: 5) {
            Image(systemName: "flag").font(.ui(10.5, .medium))
            Text("Report")
        }
        .font(.ui(12, .medium))
        .foregroundStyle(hovering ? Palette.label : Palette.label3)
        .padding(.horizontal, Self.inset)
        .frame(height: 26)
        .background(hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
        .onHover { hovering = $0 }
    }
}

/// Helpful and Save: outlined, tinted with the accent once on.
struct VoteButtonStyle: ButtonStyle {
    var on: Bool

    func makeBody(configuration: Configuration) -> some View {
        Face(configuration: configuration, on: on)
    }

    private struct Face: View {
        let configuration: Configuration
        let on: Bool
        @State private var hovering = false

        var body: some View {
            let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
            configuration.label
                .font(.ui(12, .medium))
                .foregroundStyle(on ? Palette.accentText : hovering ? Palette.label : Palette.label2)
                .padding(.horizontal, 10)
                .frame(height: 26)
                .background(on ? Palette.accentTint : hovering ? Palette.raised2 : Palette.raised, in: shape)
                .overlay(shape.strokeBorder(on ? Palette.accentRing : Palette.line2, lineWidth: 1))
                .contentShape(shape)
                .scaleEffect(configuration.isPressed ? 0.97 : 1)
                .onHover { hovering = $0 }
                .animation(.easeOut(duration: 0.12), value: hovering)
                .animation(.easeOut(duration: 0.15), value: on)
        }
    }
}

// MARK: - Rounds

/// "R2": a round's number on an accent tint.
struct RoundBadge: View {
    let position: Int

    var body: some View {
        Text("R\(position)")
            .font(.mono(10.5, .semibold))
            .foregroundStyle(Palette.accentText)
            .padding(.horizontal, 6)
            .frame(height: 19)
            .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
    }
}

/// A round: its kind and length, the questions as pills, a line for each new one, its notes.
struct RoundCard: View {
    @Bindable var app: AppModel
    let round: Experience.Round

    private var newQuestions: [Experience.QuestionRef] {
        round.questions.filter { $0.id == nil && !($0.description ?? "").isEmpty }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack(spacing: 9) {
                RoundBadge(position: round.position)
                Text(RoundWords.title(of: round))
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                if let minutes = round.minutes {
                    Text("\(minutes) min")
                        .font(.mono(11.5))
                        .foregroundStyle(Palette.label3)
                }
                Spacer(minLength: 0)
            }
            if !round.questions.isEmpty {
                WrappingRow(spacing: 8) {
                    ForEach(Array(round.questions.enumerated()), id: \.offset) { _, question in
                        QuestionPill(app: app, question: question)
                    }
                }
            }
            ForEach(Array(newQuestions.enumerated()), id: \.offset) { _, question in
                let name = Text("\(question.title ?? "New question"): ").foregroundStyle(Palette.label).fontWeight(.medium)
                Text("\(name)\(Text(question.description ?? "").foregroundStyle(Palette.label2))")
                    .font(.ui(12.5))
                    .lineSpacing(2)
                    .fixedSize(horizontal: false, vertical: true)
            }
            if let notes = round.notes?.trimmingCharacters(in: .whitespacesAndNewlines), !notes.isEmpty {
                Text(notes)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .lineSpacing(2)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .card(padding: 14)
    }
}

/// A question asked in a round: your status, its title and difficulty, opening its page; a
/// variant as a warning tag. One the catalog doesn't have yet is drawn dashed, as one with no write-up is.
struct QuestionPill: View {
    @Bindable var app: AppModel
    let question: Experience.QuestionRef

    var body: some View {
        if let id = question.id, app.entry(id) != nil {
            Button { app.openQuestion(id) } label: { face }
                .buttonStyle(PillButtonStyle())
                .help(hoverText(app.entry(id)))
        } else {
            face.modifier(PillChrome(hovering: false))
                .help(hoverText(nil))
        }
    }

    private var variant: String? { question.variant?.trimmingCharacters(in: .whitespaces).nilIfEmpty }

    /// One line when it fits. Short of room the variant takes a line of its own, and the name is the only thing that gives up its end.
    @ViewBuilder private var face: some View {
        if let variant {
            ViewThatFits(in: .horizontal) {
                HStack(spacing: 8) {
                    heading
                    Tag("Variant · \(variant)", tone: .outlineWarning)
                }
                VStack(alignment: .leading, spacing: 5) {
                    heading
                    Tag("Variant · \(variant)", tone: .outlineWarning, truncates: true)
                }
            }
        } else {
            heading
        }
    }

    private var heading: some View {
        let entry = question.id.flatMap { app.entry($0) }
        let isNew = question.id == nil
        return HStack(spacing: 8) {
            QuestionGlyph(app: app, id: question.id ?? "", domain: entry?.domain, status: question.id == nil ? QuestionStatus.none : nil, reported: isNew || entry?.isPlayable == false, size: 14)
            Text(title(entry))
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label)
                .lineLimit(1)
            Group {
                if let entry {
                    if let state = app.roomState(of: entry.id, domain: entry.domain) { RoomStateLabel(state: state) } else { DifficultyPill(difficulty: entry.difficulty) }
                }
                if isNew { Tag("New", tone: .outlineAccent) }
            }
            .fixedSize()
        }
    }

    private func title(_ entry: CatalogEntry?) -> String {
        entry?.title ?? question.title ?? question.id.map { app.companyName($0) } ?? "New question"
    }

    /// The whole of what the pill may have had to cut.
    private func hoverText(_ entry: CatalogEntry?) -> String {
        [title(entry), variant.map { "Variant: \($0)" }].compactMap { $0 }.joined(separator: ". ")
    }
}

private struct PillChrome: ViewModifier {
    var hovering: Bool

    func body(content: Content) -> some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        content
            .padding(.horizontal, 10)
            .padding(.vertical, 6)
            .frame(minHeight: 32)
            .background(hovering ? Palette.raised2 : Palette.panel, in: shape)
            .overlay(shape.strokeBorder(hovering ? Palette.accentRing : Palette.line2, lineWidth: 1))
            .contentShape(shape)
    }
}

private struct PillButtonStyle: ButtonStyle {
    func makeBody(configuration: Configuration) -> some View {
        Face(configuration: configuration)
    }

    private struct Face: View {
        let configuration: Configuration
        @State private var hovering = false

        var body: some View {
            configuration.label
                .modifier(PillChrome(hovering: hovering))
                .scaleEffect(configuration.isPressed ? 0.98 : 1)
                .onHover { hovering = $0 }
                .animation(.easeOut(duration: 0.12), value: hovering)
        }
    }
}

/// Lays its children out left to right, wrapping onto new rows as the width needs. A child wider than a whole row is held to the row.
struct WrappingRow: Layout {
    var spacing: CGFloat = 8

    private func size(of subview: LayoutSubview, within width: CGFloat) -> CGSize {
        let natural = subview.sizeThatFits(.unspecified)
        return natural.width > width ? subview.sizeThatFits(ProposedViewSize(width: width, height: nil)) : natural
    }

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.width ?? .infinity
        var x: CGFloat = 0, y: CGFloat = 0, rowHeight: CGFloat = 0, widest: CGFloat = 0
        for subview in subviews {
            let size = size(of: subview, within: width)
            if x > 0, x + size.width > width {
                y += rowHeight + spacing
                x = 0
                rowHeight = 0
            }
            x += size.width + spacing
            widest = max(widest, x - spacing)
            rowHeight = max(rowHeight, size.height)
        }
        return CGSize(width: proposal.width ?? widest, height: y + rowHeight)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        var x = bounds.minX, y = bounds.minY, rowHeight: CGFloat = 0
        for subview in subviews {
            let size = size(of: subview, within: bounds.width)
            if x > bounds.minX, x + size.width > bounds.maxX {
                y += rowHeight + spacing
                x = bounds.minX
                rowHeight = 0
            }
            subview.place(at: CGPoint(x: x, y: y), proposal: ProposedViewSize(size))
            x += size.width + spacing
            rowHeight = max(rowHeight, size.height)
        }
    }
}

// MARK: - How a post reads

extension Experience {
    static func outcomeTitle(_ raw: String?) -> String? {
        switch raw {
        case "offer": "Offer"
        case "rejected": "Rejected"
        case "waiting": "Waiting"
        default: nil
        }
    }

    /// The level, or the role when no level was given.
    var rank: String? { [level, role].compactMap { $0?.trimmingCharacters(in: .whitespaces) }.first { !$0.isEmpty } }

    /// "Amazon · SDE II", or the role when no level was given.
    func headline(_ companyName: String) -> String {
        rank.map { "\(companyName) · \($0)" } ?? companyName
    }

    var roundCountText: String { rounds.count == 1 ? "1 round" : "\(rounds.count) rounds" }

    /// "Software engineer", "The loop, 4 rounds" or just "4 rounds", "Bengaluru", "Interviewed last month", "Offer".
    /// Says "Interviewed" because the page also has when it was posted, and the two differ.
    var metaParts: [String] {
        var parts: [String] = []
        if let role, !role.isEmpty, level != nil, !(level ?? "").isEmpty { parts.append(role) }
        parts.append(shape.map { "\($0), \(roundCountText)" } ?? roundCountText)
        if let location, !location.isEmpty { parts.append(location) }
        parts.append("Interviewed \(Ago.at(date, precision: precision).lowercased())")
        if let outcome = Self.outcomeTitle(outcome) { parts.append(outcome) }
        return parts
    }

    /// Questions the catalog doesn't have yet.
    var newQuestionCount: Int { rounds.flatMap(\.questions).filter { $0.id == nil }.count }
}

/// A post's company name, as a link that stays quiet until the pointer is on it.
private struct PostCompanyLink: View {
    let name: String
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            Text(name)
                .display(22, .bold)
                .foregroundStyle(hovering ? Palette.accentText : Palette.label)
                .underline(hovering)
                .lineLimit(1)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help("Open \(name)")
    }
}
