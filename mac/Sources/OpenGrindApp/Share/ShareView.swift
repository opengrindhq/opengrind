import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Share your interview, in three short steps: the interview, what they asked, review. Signed out, the sign-in sheet comes first; an
/// account that can't share yet says so before anything is typed. The draft is `progress.draft`, saved as you go, step included.
/// After Share, the done screen says what the post adds.
struct ShareView: View {
    @Bindable var app: AppModel
    /// Step 2's box, kept here so the footer knows whether something is being typed.
    @State private var matcher: ShareMatcher?
    /// Why Continue or Share didn't go on, in the footer, until the draft changes.
    @State private var message: String?
    @State private var confirmsStartOver = false

    /// Steps lay out at this width at most, at the page's left margin, as every library page does.
    static let width: CGFloat = 640

    private var draft: ShareDraft {
        get { app.progress.draft ?? ShareDraft() }
        nonmutating set { app.progress.draft = newValue }
    }

    private var binding: Binding<ShareDraft> { Binding(get: { draft }, set: { draft = $0 }) }

    private var step: ShareStep { ShareStep.of(draft) }

    var body: some View {
        Group {
            if let done = app.shareDone {
                ShareDoneView(app: app, post: done)
            } else if app.account == nil {
                ShareGate(app: app, waitReason: nil)
            } else if let account = app.account, !account.canPost {
                ShareGate(app: app, waitReason: account.shareWaitReason ?? "This account can't share yet.")
            } else {
                form
            }
        }
        .onAppear(perform: appear)
        .onDisappear { app.shareDone = nil }
        .onChange(of: app.progress.draft) { message = nil }
        .onChange(of: ShareSearchRequest.shared.text) { applySearchRequest() }
        .onChange(of: app.account?.session) { matcher?.ask = app.matcherCall }
    }

    private func appear() {
        if app.shareDone == nil, app.account == nil, !app.isSignInPresented { app.requestSignIn(AppModel.shareSignInReason) }
        if app.progress.draft == nil { app.startBlankDraft() }
        if var draft = app.progress.draft, draft.step == nil {
            ShareFlow.migrate(&draft)
            app.progress.draft = draft
        }
        if matcher == nil {
            let repo = app.repo
            matcher = ShareMatcher(
                search: { repo?.matchCandidates($0, limit: 12) ?? [] },
                shortlist: { repo?.matchCandidates($0, limit: CommunityClient.MatchRequest.shortlistLimit, everyWordOptional: true) ?? [] },
                ask: app.matcherCall)
        }
        applySearchRequest()
    }

    /// The screens tour opens step 2 with words in its box, to photograph what they find.
    private func applySearchRequest() {
        guard let text = ShareSearchRequest.shared.text else { return }
        matcher?.type(text)
    }

    // MARK: - The form

    private var form: some View {
        VStack(alignment: .leading, spacing: 0) {
            ScrollView {
                VStack(alignment: .leading, spacing: 0) {
                    HStack(alignment: .firstTextBaseline) {
                        ScreenTitle(title: "Share your interview")
                        Spacer(minLength: 12)
                        if !draft.isEmpty { startOver }
                    }
                    ShareStepBar(current: step) { go(to: $0) }
                        .padding(.top, 18)
                        .padding(.bottom, 22)
                    switch step {
                    case .interview:
                        ShareInterviewStep(app: app, draft: binding)
                    case .asked:
                        if let matcher { ShareAskedStep(app: app, draft: binding, matcher: matcher) }
                    case .review:
                        ShareReviewStep(app: app, draft: binding)
                    }
                }
                .frame(maxWidth: Self.width, alignment: .leading)
                .padding(.horizontal, Metrics.pageMargin)
                .padding(.top, Metrics.pageTop)
                .padding(.bottom, 28)
                .frame(maxWidth: .infinity, alignment: .leading)
                .pageTopAsTitleBar()
            }
            // Outside the scroll, so Continue and Share are always in reach.
            Hairline()
            footer
                .frame(maxWidth: Self.width, alignment: .leading)
                .padding(.horizontal, Metrics.pageMargin)
                .padding(.vertical, 12)
                .frame(maxWidth: .infinity, alignment: .leading)
        }
    }

    private var startOver: some View {
        Button("Start over") { confirmsStartOver = true }
            .buttonStyle(.opengrind(.ghost, .small))
            .confirmationDialog("Start over?", isPresented: $confirmsStartOver, titleVisibility: .visible) {
                Button("Start over", role: .destructive) {
                    matcher?.clear()
                    app.startBlankDraft()
                }
                Button("Keep draft", role: .cancel) {}
            } message: {
                Text("Everything in this post goes. This can't be undone.")
            }
    }

    // MARK: - The footer

    /// Typing in step 2's box: ⏎ belongs to the box, so Continue waits until it's empty.
    private var isTyping: Bool { step == .asked && !(matcher?.text.trimmingCharacters(in: .whitespaces).isEmpty ?? true) }

    private var footer: some View {
        HStack(alignment: .center, spacing: 10) {
            caption.frame(maxWidth: .infinity, alignment: .leading)
            if step > .interview {
                Button("Back") { go(to: ShareStep(rawValue: step.rawValue - 1) ?? .interview) }
                    .buttonStyle(.opengrind(.ghost, .medium))
            }
            switch step {
            case .interview:
                continueButton
            case .asked:
                if isTyping {
                    Button("Done adding") { matcher?.clear() }
                        .buttonStyle(.opengrind(.secondary, .medium))
                } else {
                    continueButton
                }
            case .review:
                Button(action: post) {
                    HStack(spacing: 8) {
                        Text("Share")
                        KeyHint("⌘↩", style: .onAccent)
                    }
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .keyboardShortcut(.return, modifiers: .command)
            }
        }
        .frame(minHeight: 32)
    }

    private var continueButton: some View {
        Button { go(to: ShareStep(rawValue: step.rawValue + 1) ?? .review) } label: {
            HStack(spacing: 8) {
                Text("Continue")
                KeyHint("↩", style: .onAccent)
            }
        }
        .buttonStyle(.opengrind(.primary, .medium))
        .keyboardShortcut(.return, modifiers: [])
    }

    @ViewBuilder private var caption: some View {
        if let message {
            Label { Text(message) } icon: { Image(systemName: "exclamationmark.circle.fill").foregroundStyle(Palette.negative) }
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
        } else {
            Text(captionText)
                .font(.ui(12))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
        }
    }

    private var captionText: String {
        switch step {
        case .interview: "Everything is saved as you go"
        case .asked:
            ShareFlow.rows(draft).isEmpty ? (isTyping ? "" : "Add each question you remember, one at a time") : ShareFlow.tally(draft)
        case .review: "Only your own interview, nothing you agreed to keep private. Once checked, it shows in the app and on opengrind.dev"
        }
    }

    // MARK: - Moving between steps

    /// Back is always open. Forward checks each step on the way, and stops at the first that isn't ready, saying why.
    private func go(to target: ShareStep) {
        message = nil
        var landing = step
        while landing < target {
            if let problem = ShareFlow.problem(at: landing, in: draft) {
                message = problem
                break
            }
            landing = ShareStep(rawValue: landing.rawValue + 1) ?? .review
        }
        if target < step { landing = target }
        if landing != step {
            if step == .asked { matcher?.clear() }
            draft.step = landing.rawValue
        }
    }

    // MARK: - Sharing

    private func post() {
        message = nil
        if let problem = ShareFlow.problem(at: .review, in: draft) {
            message = problem
            return
        }
        if let account = app.account, !account.canPost {
            message = account.shareWaitReason ?? "This account can't share yet. Your draft is kept."
            return
        }
        // Saved first, with its client id, then sent from the outbox: with no connection it waits, and it is never sent twice.
        let clientID = UUID().uuidString.lowercased()
        var local = ShareFlow.experience(from: draft, id: OutboxQueue.localID(for: clientID))
        local.postedAt = Date()
        do { try app.savePost(local, clientID: clientID) } catch UserProgressError.savingPaused {
            message = "Your progress file can't be written right now, so the post can't be saved. Your draft is kept."
            return
        } catch {
            message = "The post couldn't be saved on this Mac, so nothing was lost: your draft is kept. Try again."
            return
        }
        matcher?.clear()
        app.shareDone = local
        Task { await app.flushOutbox() }
    }
}

extension ShareFlow {
    /// The post as it will be sent and shown: text trimmed, empty rounds dropped, no lengths, Rather not say as no outcome. The
    /// location and the exact day are only what More details set.
    static func experience(from draft: ShareDraft, id: Int, postedAt: Date = Date()) -> Experience {
        let trim: (String) -> String? = { $0.trimmingCharacters(in: .whitespacesAndNewlines).nilIfEmpty }
        let rounds = draft.rounds.compactMap { round -> ShareDraft.DraftRound? in
            var round = round
            round.notes = round.notes.trimmingCharacters(in: .whitespacesAndNewlines)
            round.questions = round.questions.compactMap { ref in
                var ref = ref
                ref.variant = ref.variant.flatMap(trim)
                if ref.id == nil {
                    ref.title = ref.title.flatMap(trim)
                    ref.description = ref.description.flatMap(trim)
                    if ref.title == nil && ref.description == nil { return nil }
                }
                return ref
            }
            return round.hasContent ? round : nil
        }
        var made = Experience(
            id: id, company: draft.company, role: trim(draft.role), level: trim(draft.level), location: trim(draft.location),
            date: draft.date, precision: draft.precision == "day" ? "day" : "month", outcome: sentOutcome(draft.outcome),
            notes: trim(draft.notes), name: draft.anonymous ? nil : trim(draft.shownName), helpful: 0, postedAt: postedAt,
            rounds: rounds.enumerated().map { index, round in
                Experience.Round(
                    position: index + 1, kind: RoundWords.importWord(stage: round.roundStage, kind: RoundWords.kind(forCategory: round.roundCategory)),
                    minutes: nil, notes: round.notes.nilIfEmpty, questions: round.questions, stage: round.roundStage, category: round.roundCategory)
            })
        made.family = draft.family
        made.band = draft.family == nil ? nil : draft.band
        return made
    }
}

// MARK: - Pieces the steps share

/// "1 The interview  2 What they asked  3 Review": a line over each, green once done, the accent on the one you're on. A step done
/// opens again with a click.
struct ShareStepBar: View {
    let current: ShareStep
    let go: (ShareStep) -> Void

    var body: some View {
        HStack(alignment: .top, spacing: 8) {
            ForEach(ShareStep.allCases, id: \.self) { step in
                StepTab(step: step, current: current) { go(step) }
            }
        }
    }

    private struct StepTab: View {
        let step: ShareStep
        let current: ShareStep
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let done = step < current, here = step == current
            Button(action: action) {
                VStack(alignment: .leading, spacing: 7) {
                    Capsule()
                        .fill(done ? Palette.positive : here ? Palette.accent : Palette.line2)
                        .frame(height: 2.5)
                    HStack(spacing: 5) {
                        if done {
                            Image(systemName: "checkmark").font(.ui(9.5, .bold))
                        } else {
                            Text("\(step.rawValue + 1)").font(.mono(11, .semibold))
                        }
                        Text(step.title)
                            .underline(done && hovering)
                    }
                    .font(.ui(12, here ? .semibold : .medium))
                    .foregroundStyle(done ? Palette.positive : here ? Palette.accentText : Palette.label3)
                }
                .frame(maxWidth: .infinity, alignment: .leading)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .disabled(!done)
            .onHover { hovering = $0 }
            .accessibilityAddTraits(here ? .isSelected : [])
        }
    }
}

/// A question's label: what it asks, "optional" after it when it is.
struct ShareLabel: View {
    let text: String
    var optional = false

    init(_ text: String, optional: Bool = false) {
        self.text = text
        self.optional = optional
    }

    var body: some View {
        Text("\(Text(text).foregroundStyle(Palette.label2))\(Text(optional ? "  optional" : "").foregroundStyle(Palette.label3).fontWeight(.regular))")
            .font(.ui(12, .semibold))
    }
}

/// One tap of an answer: a pill, tinted when it's the one chosen.
struct ShareChip: View {
    let title: String
    let isOn: Bool
    var systemImage: String?
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 5) {
                if let systemImage { Image(systemName: systemImage).font(.ui(10, .semibold)) }
                Text(title)
            }
            .font(.ui(12.5, isOn ? .semibold : .medium))
            .foregroundStyle(isOn ? Palette.accentText : Palette.label2)
            .padding(.horizontal, 12)
            .frame(height: 28)
            .background(isOn ? Palette.accentTint : .clear, in: Capsule())
            .overlay(Capsule().strokeBorder(isOn ? Palette.accentRing : Palette.line2, lineWidth: 1))
            .contentShape(Capsule())
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(isOn ? .isSelected : [])
    }
}

/// Signed out, or an account that can't share yet: what to do, before any of the form.
private struct ShareGate: View {
    @Bindable var app: AppModel
    let waitReason: String?

    var body: some View {
        VStack(spacing: 0) {
            Spacer()
            VStack(spacing: 10) {
                Image(systemName: waitReason == nil ? "person.badge.shield.checkmark" : "clock")
                    .font(.ui(22, .regular))
                    .foregroundStyle(Palette.label2)
                    .frame(width: 48, height: 48)
                    .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                Text(waitReason == nil ? "Sign in to share" : "You can't share yet")
                    .font(.ui(17, .semibold))
                    .foregroundStyle(Palette.label)
                    .padding(.top, 4)
                Text(waitReason ?? ShareFlow.signInWords)
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .multilineTextAlignment(.center)
                    .frame(maxWidth: 380)
                    .fixedSize(horizontal: false, vertical: true)
                if waitReason == nil {
                    Button("Sign in…") { app.requestSignIn(AppModel.shareSignInReason) }
                        .buttonStyle(.opengrind(.primary, .medium))
                        .padding(.top, 8)
                } else {
                    Text("Your draft is kept.").font(.ui(12)).foregroundStyle(Palette.label3).padding(.top, 2)
                }
            }
            .frame(maxWidth: .infinity)
            Spacer()
            Spacer()
        }
        .padding(.horizontal, Metrics.pageMargin)
    }

}

/// Set by the screens tour to put words in step 2's box.
@MainActor @Observable
final class ShareSearchRequest {
    static let shared = ShareSearchRequest()
    var text: String?
}

extension String {
    var nilIfEmpty: String? { isEmpty ? nil : self }
}
