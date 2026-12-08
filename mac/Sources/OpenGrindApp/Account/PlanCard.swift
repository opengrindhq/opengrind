import AppKit
import OpenGrindSession
import SwiftUI

/// Account → OpenGrind plan: the plan's state in one card, the same layout for every state (`PlanCardWords`): the title and a line,
/// what is left of the month and the pack, and the buttons. The models are the plan's, so no provider or model is asked for. Only
/// percentages and dates. It looks again when the pane opens and when the app comes back to the front, which is where a purchase
/// made in the browser ends up. Signed out, it shows what can be bought and never says a plan is there.
struct PlanCard: View {
    @Bindable var app: AppModel

    var body: some View {
        Group {
            if app.account == nil {
                signedOut
            } else if let plan = app.plan {
                known(plan)
            } else if app.planFailure != nil, !app.isPlanBusy {
                couldntCheck
            } else {
                checking
            }
        }
        .task(id: app.account?.session) { await app.refreshPlan() }
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            Task { await app.refreshPlan() }
        }
    }

    // MARK: - Signed out

    private var signedOut: some View {
        Section {
            Text("Learn and Interview without your own key. Models are chosen for you.")
                .foregroundStyle(Palette.label2)
            PlanChoiceTiles(buttons: .none)
                .padding(.vertical, 4)
        } header: {
            Text("OpenGrind plan")
        } footer: {
            Text("Sign in to buy.")
        }
    }

    // MARK: - Known

    @ViewBuilder private func known(_ plan: PlanState) -> some View {
        // A check that says the plan can't be used now (sign-in expired, this account, an old app) is the state: it heads the card,
        // and its fix leads.
        if let failure = app.planFailure, let blocking = [PlanFailure.unauthorized, .forbidden, .updateRequired].contains(failure) ? failure.headline() : nil {
            Section {
                HStack(alignment: .center, spacing: 12) {
                    titleBlock(title: blocking.title,
                               line: failure == .unauthorized ? "Sign in again to see and use your plan." : blocking.reason)
                    Spacer(minLength: 8)
                    PlanCardFix(app: app, failure: failure)
                }
            } header: {
                Text("OpenGrind plan")
            }
        } else if app.planFailure == .dailyLimit {
            card(PlanCardWords.dailyLimit(plan), icon: "clock")
        } else {
            let words = PlanCardWords.make(plan)
            if words.isWarning {
                warning(words)
            } else if words.showsOffers {
                noPlan(words)
            } else {
                card(words, icon: nil)
            }
        }
    }

    /// S6 and the states like it: title and line, a bar for each of the month and the pack, the buttons in a row of their own.
    private func card(_ words: PlanCardWords, icon: String?) -> some View {
        Section {
            HStack(alignment: .center, spacing: 12) {
                if let icon {
                    Image(systemName: icon)
                        .font(.ui(13))
                        .foregroundStyle(Palette.label2)
                }
                titleBlock(title: words.title, status: words.status, statusIsGood: words.statusIsGood, line: words.line)
                Spacer(minLength: 8)
                if words.actionBesideTitle { actions(words) }
            }
            ForEach(Array(words.bars.enumerated()), id: \.offset) { _, bar in
                PlanBarRow(bar: bar)
            }
            if !words.actionBesideTitle, !words.actions.isEmpty {
                VStack(alignment: .leading, spacing: 8) {
                    HStack(spacing: 8) {
                        actions(words)
                        Spacer(minLength: 0)
                    }
                    problemLine
                }
            }
        } header: {
            Text("OpenGrind plan")
        } footer: {
            if let account = app.account, let name = AccountWords.loginName(account, AccountWords.signedInWith(account)) {
                Text("Works on every computer you sign in on as \(name).")
            }
        }
    }

    /// S7 c: a payment that failed, as a warning that fills the card.
    private func warning(_ words: PlanCardWords) -> some View {
        Section {
            VStack(alignment: .leading, spacing: 12) {
                HStack(alignment: .center, spacing: 12) {
                    Image(systemName: "exclamationmark.triangle.fill")
                        .font(.ui(13))
                        .foregroundStyle(Palette.warning)
                    VStack(alignment: .leading, spacing: 2) {
                        Text(words.title)
                            .font(.ui(13, .semibold))
                            .foregroundStyle(Palette.warning)
                        if let line = words.line {
                            Text(line)
                                .font(.ui(12))
                                .foregroundStyle(Palette.label2)
                        }
                    }
                    Spacer(minLength: 8)
                    actions(words)
                }
                ForEach(Array(words.bars.enumerated()), id: \.offset) { _, bar in
                    PlanBarRow(bar: bar)
                }
                problemLine
            }
            .padding(.horizontal, 16)
            .padding(.vertical, 12)
            .background(Palette.warningFill, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1))
        } header: {
            Text("OpenGrind plan")
        }
        .settingsBare()
    }

    /// S4: nothing bought yet. The two offers, each with Choose, which opens the payment page from the buy sheet.
    private func noPlan(_ words: PlanCardWords) -> some View {
        Section {
            Text(words.title)
                .foregroundStyle(Palette.label)
            PlanChoiceTiles(buttons: .choose) { app.openPlanBuy($0) }
                .padding(.vertical, 4)
        } header: {
            Text("OpenGrind plan")
        } footer: {
            VStack(alignment: .leading, spacing: 12) {
                Text(PlanOffer.pricesLine)
                // A plan bought under the other login is on another account until the two are linked.
                Text("Bought the plan with your other sign-in? Sign out and sign in with that one, then add this one under Sign-ins.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .padding(.horizontal, 12)
                    .padding(.vertical, 9)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .background(Palette.raised, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            }
        }
    }

    // MARK: - Not known yet

    /// S7 h: nothing seen yet and the check failed. Never "no plan" with a buy button, which may not be true.
    private var couldntCheck: some View {
        Section {
            HStack(alignment: .center, spacing: 12) {
                titleBlock(title: PlanCardWords.couldntCheck.title,
                           line: app.planFailure.map { PlanFailureFix.fix(for: $0) == nil ? PlanCardWords.couldntCheck.line : $0.line } ?? nil)
                Spacer(minLength: 8)
                if let failure = app.planFailure { PlanCardFix(app: app, failure: failure) }
            }
        } header: {
            Text("OpenGrind plan")
        }
    }

    /// S7 a: the first check is running.
    private var checking: some View {
        Section {
            HStack(spacing: 8) {
                ProgressView().controlSize(.small)
                Text(PlanCardWords.checking.title).foregroundStyle(Palette.label2)
            }
            ForEach(0..<2, id: \.self) { index in
                VStack(alignment: .leading, spacing: 8) {
                    Capsule().fill(Palette.fill).frame(width: index == 0 ? 150 : 110, height: 9)
                    Capsule().fill(Palette.fill).frame(height: 6)
                }
            }
        } header: {
            Text("OpenGrind plan")
        }
    }

    // MARK: - Parts

    private func titleBlock(title: String, status: String? = nil, statusIsGood: Bool = false, line: String?) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            HStack(spacing: 0) {
                Text(title)
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                if let status {
                    Text(" · ")
                        .font(.ui(13))
                        .foregroundStyle(Palette.label3)
                    Text(status)
                        .font(.ui(13, .medium))
                        .foregroundStyle(statusIsGood ? Palette.positive : Palette.label2)
                }
            }
            if let line {
                Text(line)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
    }

    @ViewBuilder private func actions(_ words: PlanCardWords) -> some View {
        ForEach(Array(words.actions.enumerated()), id: \.offset) { _, action in
            let kind: OpenGrindButtonStyle.Kind = action == words.primary ? .primary : .secondary
            switch action {
            case .manage, .fixPayment:
                PlanPageButton(app: app, title: action.title, kind: kind, size: .regular, page: .fixPayment, external: true) {
                    Task { await app.managePlan() }
                }
            case .buyPack, .buyAnotherPack:
                Button(action.title) { app.openPlanBuy(.pack) }
                    .buttonStyle(.opengrind(kind, .regular))
                    .fixedSize()
            case .getMonthly:
                Button(action.title) { app.openPlanBuy(.monthly) }
                    .buttonStyle(.opengrind(kind, .regular))
                    .fixedSize()
            }
        }
    }

    /// A page that refused to open says why under the buttons.
    @ViewBuilder private var problemLine: some View {
        if let problem = app.planProblem {
            Text(problem)
                .font(.ui(12))
                .foregroundStyle(Palette.warning)
                .fixedSize(horizontal: false, vertical: true)
        }
    }
}

/// "This month  63% left        resets Jan 8", then the bar of what is left, and a note under it when it has one.
struct PlanBarRow: View {
    let bar: PlanCardWords.Bar

    var body: some View {
        VStack(alignment: .leading, spacing: 7) {
            HStack(alignment: .firstTextBaseline, spacing: 8) {
                Text(bar.label)
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(Palette.label)
                Text(bar.left)
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(bar.isLow ? Palette.warning : Palette.label)
                    .monospacedDigit()
                Spacer(minLength: 12)
                if let detail = bar.detail {
                    Text(detail)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .monospacedDigit()
                }
            }
            PlanBar(fraction: bar.fraction, isLow: bar.isLow)
            if let note = bar.note {
                Text(note)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
            }
        }
        .accessibilityElement(children: .combine)
    }
}

/// The way past a failed check: sign in again, update, or look again. A page's own refusal (a conflict) needs none.
struct PlanCardFix: View {
    let app: AppModel
    let failure: PlanFailure

    var body: some View {
        switch failure {
        case .unauthorized:
            Button("Sign in again") { app.signInAgainForPlan() }
                .buttonStyle(.opengrind(.primary, .medium))
                .fixedSize()
        case .updateRequired:
            if app.updater.canUpdate {
                Button("Update the app") { app.updater.checkNow() }
                    .buttonStyle(.opengrind(.primary, .medium))
                    .fixedSize()
            }
            // A build that can't update itself (a development build) still has a way on.
            Button(PlanFailureFix.ownKeyTitle(app)) { app.useOwnKey() }
                .buttonStyle(.opengrind(app.updater.canUpdate ? .secondary : .primary, .medium))
                .fixedSize()
        case .offline, .unavailable, .rateLimited, .other:
            Button("Try again") { Task { await app.refreshPlan() } }
                .buttonStyle(.opengrind(.secondary, .medium))
                .fixedSize()
                .disabled(app.isPlanBusy)
        case .forbidden:
            Button("Use my own key") { app.useOwnKey() }
                .buttonStyle(.opengrind(.primary, .medium))
                .fixedSize()
        case .noPlan, .usedUp, .dailyLimit, .wrongModel, .conflict:
            EmptyView()
        }
    }
}
