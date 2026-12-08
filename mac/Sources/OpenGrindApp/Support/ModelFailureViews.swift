import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A failed model call as a card: what failed, why, and what to do, with the person's ways out
/// (Retry, Switch model, and whatever the screen adds) and the server's own words behind
/// "Details". Used by the paused room, the report and History.
///
/// Nothing here switches model by itself: the app never does. The card
/// says what failed and offers the choice.
struct ModelFailureCard<Extra: View>: View {
    let failure: ModelFailure
    let settings: OpenGrindSettings
    /// "Step 2 of 3: repairing…" or similar, above the reason.
    var context: String?
    var isRetrying = false
    var retry: (() -> Void)?
    /// The role's model switcher, placed beside Retry; nil hides it.
    var switcher: ModelSwitchDropdown?
    var problem: String?
    /// The plan as last seen, for the date a used-up month resets.
    var plan: PlanState?
    @ViewBuilder var extra: () -> Extra

    @State private var showsDetails = false

    private var text: ModelFailureText { ModelFailureText(failure, settings: settings.provider, plan: plan) }

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            HStack(alignment: .top, spacing: 14) {
                ModelFailureGlyph(kind: failure.kind, size: 38, symbol: text.symbol)
                VStack(alignment: .leading, spacing: 6) {
                    if let context {
                        SectionLabel(context)
                    }
                    Text(text.title)
                        .display(19, .bold)
                        .foregroundStyle(Palette.label)
                    Text(text.reason)
                        .font(.ui(13.5))
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                    Text(text.advice)
                        .font(.ui(13))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                .textSelection(.enabled)
            }
            HStack(spacing: 8) {
                if let retry, text.offersRetry {
                    // Retry leads only when a moment fixes it; otherwise the failure's own fix beside it does.
                    Button(action: retry) {
                        HStack(spacing: 7) {
                            if isRetrying { ProgressView().controlSize(.mini).tint(text.retryLeads && !text.isCalm ? Palette.onAccent : nil) }
                            Text(isRetrying ? "Retrying…" : text.retryTitle ?? "Retry")
                        }
                    }
                    .buttonStyle(.opengrind(text.retryLeads && !text.isCalm ? .primary : .secondary, .medium))
                    .disabled(isRetrying)
                }
                if let switcher { switcher }
                extra()
                Spacer(minLength: 0)
            }
            .padding(.leading, 52)
            if let problem {
                Label(problem, systemImage: "exclamationmark.circle")
                    .font(.ui(12))
                    .foregroundStyle(Palette.negative)
                    .padding(.leading, 52)
                    .textSelection(.enabled)
            }
            details
                .padding(.leading, 52)
        }
        .padding(20)
    }

    private var details: some View {
        VStack(alignment: .leading, spacing: 6) {
            Button {
                withAnimation(.easeOut(duration: 0.2)) { showsDetails.toggle() }
            } label: {
                HStack(spacing: 5) {
                    Image(systemName: "chevron.right")
                        .font(.ui(9, .bold))
                        .rotationEffect(.degrees(showsDetails ? 90 : 0))
                    Text("Details")
                        .font(.ui(12, .medium))
                }
                .foregroundStyle(Palette.label3)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .accessibilityLabel(showsDetails ? "Hide details" : "Show details")
            if showsDetails {
                VStack(alignment: .leading, spacing: 3) {
                    Text("\(failure.providerName) · \(failure.model)")
                    Text(failure.detail)
                }
                .font(.mono(11))
                .foregroundStyle(Palette.label2)
                .textSelection(.enabled)
                .fixedSize(horizontal: false, vertical: true)
                .padding(10)
                .frame(maxWidth: .infinity, alignment: .leading)
                .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            }
        }
    }
}

extension ModelFailureCard where Extra == EmptyView {
    init(failure: ModelFailure, settings: OpenGrindSettings, context: String? = nil, isRetrying: Bool = false,
         retry: (() -> Void)?, switcher: ModelSwitchDropdown?, problem: String? = nil, plan: PlanState? = nil) {
        self.init(failure: failure, settings: settings, context: context, isRetrying: isRetrying, retry: retry,
                  switcher: switcher, problem: problem, plan: plan) { EmptyView() }
    }
}

/// The kind's symbol in a soft ring of the warning tint: the card's one spot of colour.
struct ModelFailureGlyph: View {
    let kind: ModelFailureKind
    var size: CGFloat = 38
    /// The cause's own symbol, when it says more than the kind's (a clock for the daily limit).
    var symbol: String?

    var body: some View {
        ZStack {
            Circle().fill(Palette.warningFill)
            Circle().strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1)
            Image(systemName: symbol ?? Self.symbol(kind))
                .font(.ui(size * 0.42, .semibold))
                .foregroundStyle(Palette.warning)
        }
        .frame(width: size, height: size)
        .accessibilityHidden(true)
    }

    static func symbol(_ kind: ModelFailureKind) -> String {
        switch kind {
        case .temporary: "clock.arrow.circlepath"
        case .outOfCredit: "creditcard"
        case .modelUnavailable: "questionmark.square.dashed"
        case .keyRejected: "key"
        case .tooLarge: "arrow.up.left.and.arrow.down.right"
        case .blocked: "hand.raised"
        case .localServerDown: "server.rack"
        case .unknown: "exclamationmark.triangle"
        }
    }
}

/// "Switch model ⌄": a role's models from every provider this Mac can reach (a key saved, or a
/// server you run), grouped by provider, the one in use ticked. Choosing one saves it as the
/// role's model in Settings and hands it to `onChoose`, which puts it to work.
struct ModelSwitchDropdown: View {
    let app: AppModel
    let role: ModelRole
    /// The model in use for the role (the session's, which may differ from Settings).
    let current: RoleModel
    var title = "Switch model"
    let onChoose: (RoleModel) -> Void
    @State private var servers = ServerModelsStore()

    var body: some View {
        Dropdown(
            title: "\(role.displayName) model", items: items, selection: "\(current.provider.rawValue)/\(current.model)",
            listWidth: 380, identifier: "failure.switch.\(role.rawValue)",
            onOpen: refreshServers, onChoose: choose
        ) {
            HStack(spacing: 6) {
                Image(systemName: "arrow.left.arrow.right").font(.ui(11, .semibold))
                Text(title)
            }
        }
        .task { refreshKeys() }
    }

    /// Providers worth offering: a key saved, or a server you run (its list is asked for as the
    /// list opens). The demo has no keys and offers Claude, whose models it scripts.
    private var providers: [ModelProvider] {
        ModelProvider.allCases.filter { provider in
            if provider == current.provider { return true }
            if provider.usesConfiguredServer { return provider != .custom || !(app.settings.provider.localBaseURL.isEmpty) }
            if app.options.demo { return provider == .anthropic || provider == .gemini }
            guard let account = provider.keyAccount else { return false }
            switch app.keyController(account).status {
            case .present, .valid, .inconclusive, .verifying: return true
            default: return false
            }
        }
    }

    private var items: [DropdownItem<String>] {
        providers.flatMap { provider -> [DropdownItem<String>] in
            let ids: [(id: String, name: String, detail: String?)]
            if provider.usesConfiguredServer {
                var served = servers.models(provider)?.map { ($0.id, $0.id, $0.detail) } ?? []
                if provider == current.provider, !served.contains(where: { $0.0 == current.model }) {
                    served.insert((current.model, current.model, nil), at: 0)
                }
                ids = served
            } else {
                ids = ModelCatalog.models(for: provider).filter { $0.status != .legacy || $0.model == current.model }
                    .map { ($0.model, $0.name, PriceText.short($0.pricing)) }
            }
            let recommended = ModelCatalog.recommendation(for: role, on: provider).choice.model
            return ids.map { entry in
                DropdownItem(
                    id: "\(provider.rawValue)/\(entry.id)", title: entry.name,
                    subtitle: entry.id == current.model && provider == current.provider ? "In use now" : nil,
                    detail: entry.detail, detailMono: true,
                    badges: entry.id == recommended && !provider.usesConfiguredServer
                        ? [DropdownBadge(text: "Recommended", tone: .accent)] : [],
                    titleMono: provider.usesConfiguredServer, group: provider.displayName, keywords: entry.id)
            }
        }
    }

    private func choose(_ id: String) {
        let parts = id.split(separator: "/", maxSplits: 1).map(String.init)
        guard parts.count == 2, let provider = ModelProvider(rawValue: parts[0]) else { return }
        guard provider != current.provider || parts[1] != current.model else { return }
        var models = app.settings.models
        models.choose(RoleModel(provider: provider, model: parts[1], effort: current.effort), for: role)
        let choice = models[role]
        app.settings.models = models
        onChoose(choice)
    }

    private func refreshServers() {
        for provider in providers where provider.usesConfiguredServer { servers.refresh(provider, app: app) }
    }

    private func refreshKeys() {
        for account in APIKeyAccount.allCases {
            let controller = app.keyController(account)
            if controller.status == .unknown { controller.refresh() }
        }
    }
}

extension SettingsPane {
    /// The pane that holds the key a failure asks you to fix; nil when the fix isn't a key.
    static func holdingKey(for failure: ModelFailure) -> SettingsPane? {
        switch failure.kind {
        // A plan failure is never fixed in Keys: it has its own fix (`PlanFailureFix`).
        case .keyRejected, .outOfCredit:
            ModelFailureText.isPlan(failure) ? nil : ModelFailureText.provider(of: failure) == .custom ? .advanced : .keys
        default: nil
        }
    }
}

/// "Open Keys" on a room's failure. A room covers Settings, and Switch model offers only providers with a saved key, so with one key this is the only
/// way to fix it. The pane opens over the room, which stays as it was. A key that changed there is put to work as the pane closes. Where the interview would
/// carry on behind it, `covers` tells the room it is covered.
struct OpenKeyPaneButton: View {
    let app: AppModel
    let failure: ModelFailure
    let kind: OpenGrindButtonStyle.Kind
    let size: OpenGrindButtonStyle.Size
    var covers: (Bool) -> Void = { _ in }
    let keyChanged: (ModelProvider) -> Void
    @State private var isOpen = false
    @State private var keyWhenOpened = ""

    private var provider: ModelProvider? { ModelFailureText.provider(of: failure) }
    private var keyNow: String { provider?.keyAccount.map { app.keyController($0).summary } ?? "" }

    var body: some View {
        if let pane = SettingsPane.holdingKey(for: failure) {
            Button("Open \(pane.title)") {
                keyWhenOpened = keyNow
                isOpen = true
            }
                .buttonStyle(.opengrind(kind, size))
                .onChange(of: isOpen) { covers(isOpen) }
                // The banner can go while the pane is up, when the analysis recovers: the room mustn't stay covered.
                .onDisappear { covers(false) }
                .sheet(isPresented: $isOpen, onDismiss: {
                    if keyNow != keyWhenOpened, let provider { keyChanged(provider) }
                }) {
                    VStack(spacing: 0) {
                        SettingsPaneView(app: app, pane: pane)
                        Hairline()
                        HStack {
                            Spacer()
                            Button("Done") { isOpen = false }
                                .buttonStyle(.opengrind(.primary, .medium))
                                .keyboardShortcut(.cancelAction)
                        }
                        .padding(14)
                    }
                    .frame(width: 720, height: 600)
                    .background(Palette.panel)
                }
        }
    }
}

/// A slim note across the top of the room: the background analysis stopped, why, and Retry
/// and Switch model. The interview carries on under it.
struct ModelFailureBanner: View {
    let failure: ModelFailure
    let settings: OpenGrindSettings
    var isRetrying = false
    let retry: () -> Void
    let switcher: ModelSwitchDropdown?
    var keys: OpenKeyPaneButton?
    /// On a plan session, the plan's one fix in place of the switcher and Keys.
    var options: PlanFailureFix?
    var plan: PlanState?
    let dismiss: () -> Void

    var body: some View {
        let text = ModelFailureText(failure, settings: settings.provider, plan: plan)
        HStack(alignment: .center, spacing: 12) {
            ModelFailureGlyph(kind: failure.kind, size: 26, symbol: text.symbol)
            VStack(alignment: .leading, spacing: 2) {
                Text("\(text.title); the interview goes on")
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(Palette.label)
                Text(text.reason)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(2)
            }
            .help(failure.detail)
            Spacer(minLength: 8)
            if text.offersRetry {
                Button(isRetrying ? "Retrying…" : text.retryTitle ?? "Retry", action: retry)
                    .buttonStyle(.opengrind(.secondary, .small))
                    .disabled(isRetrying)
            }
            if let switcher { switcher }
            if let keys { keys }
            if let options { options }
            Button(action: dismiss) {
                Image(systemName: "xmark").font(.ui(10.5, .semibold)).foregroundStyle(Palette.label3)
            }
            .buttonStyle(.plain)
            .help("Hide; the analysis stays off until you retry")
            .accessibilityLabel("Hide")
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 10)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1))
        .shadow(color: Palette.dropShadow, radius: 14, y: 5)
    }
}
