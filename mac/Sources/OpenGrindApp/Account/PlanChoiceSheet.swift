import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// "This month's plan is used up" (or the packs', no plan at all, a payment on hold): said once, with the ways on. It comes up over
/// whatever found the plan empty: a session's start, a model call that answered 402, a report. Setup's own row says it there instead.
/// Only dates and words: no amount, no count. Laid out as the app's other sheets are (`SignInSheet`): a glyph, the title, one line.
struct PlanChoiceSheetView: View {
    @Bindable var app: AppModel
    let request: PlanSheetRequest

    private var words: PlanChoiceSheet { PlanChoiceSheet.make(request.kind, plan: app.plan, inSession: request.inSession) }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .top, spacing: 12) {
                Image(systemName: glyph)
                    .font(.ui(18))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 40, height: 40)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                VStack(alignment: .leading, spacing: 4) {
                    Text(words.title)
                        .display(20, .bold)
                        .foregroundStyle(Palette.label)
                    Text(words.message)
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            if let problem = app.planProblem {
                Text(problem)
                    .font(.ui(12))
                    .foregroundStyle(Palette.warning)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.top, 12)
                    .padding(.leading, 52)
            }
            HStack(spacing: 8) {
                // As macOS lays out a sheet: the way out on the left, the main choice last on the right.
                Button("Not now") { app.planSheet = nil }
                    .buttonStyle(.opengrind(.ghost, .medium))
                    .keyboardShortcut(.cancelAction)
                    .fixedSize()
                Spacer(minLength: 12)
                ForEach(Array(words.choices.enumerated()).reversed(), id: \.offset) { index, choice in
                    if choice == .useOwnKey {
                        Button(PlanChoiceSheet.label(choice, inSession: request.inSession)) { app.choose(choice) }
                            .buttonStyle(.opengrind(index == 0 ? .primary : .secondary, .medium))
                            .fixedSize()
                    } else {
                        PlanPageButton(app: app, title: PlanChoiceSheet.label(choice), kind: index == 0 ? .primary : .secondary, size: .medium,
                                       page: choice) { app.choose(choice) }
                    }
                }
            }
            .padding(.top, 22)
        }
        .padding(26)
        .frame(width: 580, alignment: .leading)
        .background(Palette.panel)
        // A pack bought in the browser is seen as the app comes back to the front, and the sheet goes: there is something to run on.
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            Task {
                await app.refreshPlan()
                if app.plan?.hasUse() == true { app.planSheet = nil }
            }
        }
    }

    private var glyph: String {
        switch words.kind {
        case .usedUp: request.inSession ? "clock" : "gauge.with.dots.needle.100percent"
        case .noPlan: "sparkles"
        case .onHold: "creditcard"
        }
    }
}

/// One of the plan's fixes on Setup's row: its words, its weight, the page it opens (for its busy state), and what it does.
struct PlanFixButton {
    var title: String
    var kind: OpenGrindButtonStyle.Kind
    var page: PlanChoiceSheet.Choice?
    var action: () -> Void
}

/// A button that opens one of the plan's pages in the browser (a checkout, a pack, manage). While its page is being asked for it
/// says so with a spinner, and every such button waits.
struct PlanPageButton: View {
    let app: AppModel
    let title: String
    let kind: OpenGrindButtonStyle.Kind
    let size: OpenGrindButtonStyle.Size
    var page: PlanChoiceSheet.Choice?
    /// The page opens in the browser from this button: it carries the external-link arrow.
    var external = false
    let action: () -> Void

    private var isOpening: Bool { page != nil && app.planPageOpening == page }

    var body: some View {
        Button(action: action) {
            // The title keeps its room while the spinner shows, so nothing beside it moves.
            HStack(spacing: 5) {
                Text(title)
                if external { ExternalArrow() }
            }
                .opacity(isOpening ? 0 : 1)
                .overlay {
                    if isOpening {
                        HStack(spacing: 6) {
                            ProgressView().controlSize(.mini).tint(kind == .primary ? Palette.onAccent : nil)
                            Text("Opening…").fixedSize()
                        }
                    }
                }
        }
        .buttonStyle(.opengrind(kind, size))
        .fixedSize()
        // The others wait; this one stays lit while it says what it is doing.
        .disabled(page != nil && app.planPageOpening != nil && !isOpening)
    }
}

/// The one fix a plan failure has, beside Retry: sign in again, the sheet of choices for use that ran out, update the app, or the
/// person's own key. Nothing for a failure that only needs a moment (busy, a short limit, the network): Retry is the way on.
struct PlanFailureFix: View {
    let app: AppModel
    let failure: PlanFailure
    /// Nil: primary, since it fixes the cause (Retry leads only for a moment's trouble, which has no fix here).
    var kind: OpenGrindButtonStyle.Kind?
    let size: OpenGrindButtonStyle.Size
    /// Met in a room whose session is still running on the plan.
    var inSession = false

    enum Fix: Equatable { case signInAgain, options(PlanChoiceSheet.Kind), update, ownKey }

    /// What `failure` offers, nil when Retry is enough.
    static func fix(for failure: PlanFailure) -> Fix? {
        switch failure {
        case .unauthorized: .signInAgain
        case .usedUp: .options(.usedUp)
        case .noPlan: .options(.noPlan)
        case .updateRequired: .update
        case .forbidden, .dailyLimit, .conflict: .ownKey
        case .other(let status, _) where (400..<500).contains(status): .ownKey
        case .wrongModel, .rateLimited, .unavailable, .other, .offline: nil
        }
    }

    private var style: OpenGrindButtonStyle.Kind { kind ?? .primary }

    /// "Use my own key" says what it does: with no key saved yet it is where one is added.
    private var ownKeyTitle: String { Self.ownKeyTitle(app) }

    static func ownKeyTitle(_ app: AppModel) -> String { app.ownKeysCanRun ? "Use my own key" : "Add my own key" }

    /// Whether `failure` is only a moment's trouble (nothing here fixes it, Retry does): a place that leads with Retry still offers the
    /// person's own key beside it.
    static func isTemporary(_ failure: PlanFailure) -> Bool { fix(for: failure) == nil }

    var body: some View {
        switch Self.fix(for: failure) {
        case .signInAgain:
            Button("Sign in again") { app.signInAgainForPlan() }
                .buttonStyle(.opengrind(style, size))
                .fixedSize()
        case .options(let sheet):
            Button("See options") { app.showPlanSheet(sheet, inSession: inSession) }
                .buttonStyle(.opengrind(style, size))
                .fixedSize()
        case .update:
            // A build that can't update itself (a development build) still has a way on.
            if app.updater.canUpdate {
                Button("Update the app") { app.updater.checkNow() }
                    .buttonStyle(.opengrind(style, size))
                    .fixedSize()
            }
            Button(ownKeyTitle) { app.useOwnKey() }
                .buttonStyle(.opengrind(app.updater.canUpdate ? .secondary : style, size))
                .fixedSize()
        case .ownKey:
            Button(ownKeyTitle) { app.useOwnKey() }
                .buttonStyle(.opengrind(style, size))
                .fixedSize()
                .help(inSession ? "Your own keys from the next session; this one stays on the plan" : "Switch Learn and Interview to your own keys")
        case nil:
            EmptyView()
        }
    }
}

extension PlanFailureFix {
    /// For a failed model call, when it went through the plan; nil otherwise.
    init?(app: AppModel, failure: ModelFailure, kind: OpenGrindButtonStyle.Kind? = nil, size: OpenGrindButtonStyle.Size, inSession: Bool = false) {
        guard ModelFailureText.isPlan(failure) else { return nil }
        self.init(app: app, failure: PlanFailure.read(detail: failure.detail), kind: kind, size: size, inSession: inSession)
    }
}

/// "Use the OpenGrind plan" beside a failure of the person's own key (refused, missing, out of credit), where the app offers the plan.
/// It switches Settings → Models to the plan; a room's session stays on its own keys and the plan is used from the next one.
struct UsePlanInsteadButton: View {
    let app: AppModel
    let failure: ModelFailure
    let size: OpenGrindButtonStyle.Size
    var inSession = false

    static func shows(for failure: ModelFailure, offersPlan: Bool, usesPlan: Bool) -> Bool {
        offersPlan && !usesPlan && !ModelFailureText.isPlan(failure) && [.keyRejected, .outOfCredit].contains(failure.kind)
            && ModelFailureText.provider(of: failure) != .custom
    }

    var body: some View {
        if Self.shows(for: failure, offersPlan: app.offersPlan, usesPlan: app.usesPlan) {
            Button("Use the OpenGrind plan") { app.choosePlan(true) }
                .buttonStyle(.opengrind(.secondary, size))
                .fixedSize()
                .help(inSession ? "From the next session: this one stays on your own key" : "Learn and Interview run on your plan, with no key")
        }
    }
}

/// The small arrow on a button that opens the browser.
struct ExternalArrow: View {
    var body: some View {
        Image(systemName: "arrow.up.right")
            .font(.ui(9.5, .bold))
            .accessibilityLabel("Opens in your browser")
    }
}
