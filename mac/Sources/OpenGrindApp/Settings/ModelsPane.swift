import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import SwiftUI

/// Settings → Models: a preset for the whole interview, then each role's provider, model and
/// effort, with what the model is, what it costs, and the recommended pick for that role on
/// that provider. Why it is recommended, and servers' addresses, are in Advanced.
///
/// Built from the shared pieces in Support/Components.swift (`Chip`, `StatusDot`, `SectionLabel`,
/// `middotted`), so the app's look carries over.
struct ModelsPane: View {
    @Bindable var app: AppModel
    @State private var servers = ServerModelsStore()

    /// Where the models come from, when there is a plan to choose: the plan, or the person's own keys.
    private enum Source: Hashable { case plan, keys }

    private var source: Binding<Source> {
        Binding(get: { app.usesPlan ? .plan : .keys }, set: { app.choosePlan($0 == .plan) })
    }

    var body: some View {
        if app.offersPlan {
            Section {
                LabeledContent {
                    ChoiceTrack(options: [Source.plan, .keys], selection: source, title: { $0 == .plan ? "OpenGrind plan" : "My own API keys" })
                } label: {
                    Text("Learn and Interview run on")
                }
                // On the plan: one line of where it stands, and the way to Account, where the plan lives.
                if app.usesPlan {
                    HStack(spacing: 12) {
                        Text(PlanWords.modelsLine(app.plan, signedIn: app.account != nil, checking: app.isPlanBusy))
                            .font(.ui(13))
                            .foregroundStyle(Palette.label)
                        Spacer(minLength: 8)
                        Button("Plan details ›") { app.showSettings(.account) }
                            .buttonStyle(.plain)
                            .font(.ui(12.5, .medium))
                            .foregroundStyle(Palette.accentText)
                            .fixedSize()
                    }
                    .task(id: app.account?.session) { await app.refreshPlan() }
                }
            } footer: {
                if app.usesPlan {
                    Text("Models are chosen for you on the plan.")
                } else if app.planGlance != nil {
                    Text("Your plan stays active. Switch back any time.")
                }
            }
        }
        if !app.usesPlan {
            ownKeysBody
        }
    }

    @ViewBuilder private var ownKeysBody: some View {
        Section {
            PresetRow(app: app)
                .task {
                    // Whether each provider's key is there decides the warnings below; a key
                    // field not yet shown hasn't read the Keychain.
                    for account in APIKeyAccount.allCases {
                        let controller = app.keyController(account)
                        if controller.status == .unknown { controller.refresh() }
                    }
                }
        } header: {
            Text("Presets")
        }
        ForEach(ModelRole.allCases) { role in
            RoleSection(app: app, role: role, servers: servers)
        }
    }
}

// MARK: - Presets

private struct PresetRow: View {
    @Bindable var app: AppModel

    var body: some View {
        HStack(alignment: .top, spacing: 10) {
            ForEach(ModelCatalog.presets) { preset in
                PresetTile(app: app, preset: preset)
            }
        }
        .padding(.vertical, 4)
    }
}

struct PresetTile: View {
    @Bindable var app: AppModel
    let preset: ModelPreset

    private var selected: Bool { preset.matches(app.settings.models) }
    private var missingKeys: [APIKeyAccount] { preset.keyAccounts.filter { app.keyController($0).status == .missing } }
    @State private var hovering = false

    var body: some View {
        Button {
            withAnimation(.spring(duration: 0.3, bounce: 0.1)) { preset.apply(to: &app.settings.models) }
        } label: {
            let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
            VStack(alignment: .leading, spacing: 6) {
                Text(preset.name)
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                Text(preset.summary)
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                    .multilineTextAlignment(.leading)
                Spacer(minLength: 0)
                HStack(alignment: .firstTextBaseline, spacing: 5) {
                    StatusDot(color: missingKeys.isEmpty ? Palette.positive : Palette.warning, size: 6)
                    Text(Self.keyLine(providers: preset.keyAccounts.map(\.provider.displayName), missing: missingKeys.map(\.provider.displayName)))
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                }
            }
            .padding(10)
            .frame(maxWidth: .infinity, minHeight: 112, alignment: .topLeading)
            .background(Palette.panel, in: shape)
            .overlay(shape.strokeBorder(selected ? Palette.accent : hovering ? Palette.glyph3 : Palette.line2, lineWidth: selected ? 1.5 : 1))
            .background(shape.inset(by: -4).fill(selected ? Palette.accentTint : .clear))
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityAddTraits(selected ? .isSelected : [])
        .help(selected ? "In use" : "Use \(preset.name) for every role")
    }

    /// A preset uses one provider or two. Short enough for one line on the narrowest tile, so the three dots stay level.
    static func keyLine(providers: [String], missing: [String]) -> String {
        if let only = missing.first, missing.count == 1 { return "Needs \(only) key" }
        if !missing.isEmpty { return "Needs both keys" }
        return providers.count == 1 ? "\(providers[0]) key ready" : "Both keys ready"
    }
}

// MARK: - A role

private struct RoleSection: View {
    @Bindable var app: AppModel
    let role: ModelRole
    let servers: ServerModelsStore
    /// "Custom model id…" was chosen: the id field shows until a listed model is picked.
    @State private var typingID = false

    private var choice: RoleModel { app.settings.models[role] }
    private var known: CatalogModel? { ModelCatalog.model(choice.model, provider: choice.provider) }
    private var recommendation: ModelRecommendation { ModelCatalog.recommendation(for: role, on: choice.provider) }

    /// The id field shows for a model no list names, an empty one, or after "Custom model id…".
    /// A server's own list isn't known until it is opened, so a server's model shows it only
    /// when empty or asked for.
    private var showsIDField: Bool {
        let empty = choice.model.trimmingCharacters(in: .whitespaces).isEmpty
        return typingID || empty || (!choice.provider.usesConfiguredServer && known == nil)
    }

    var body: some View {
        Section {
            LabeledContent("Provider") {
                ProviderDropdown(app: app, role: role)
            }
            .onChange(of: choice.provider) { typingID = false }
            LabeledContent("Model") {
                ModelDropdown(app: app, role: role, servers: servers, typeID: { typingID = true })
            }
            if showsIDField {
                LabeledContent {
                    ModelIDField(app: app, role: role, focusOnAppear: typingID) { typingID = false }
                        .id(choice.provider)  // a field being edited mustn't carry text across providers
                } label: {
                    Text("Model id")
                    Text(choice.provider.usesConfiguredServer ? "The name the server serves it under." : "Any model \(choice.provider.displayName) serves.")
                }
            }
            EffortRow(app: app, role: role)
            ModelFacts(choice: choice, known: known, isRecommended: recommendation.hasModel && recommendation.isChosen(by: choice)) {
                ModelReadiness(app: app, role: role)
            }
            if recommendation.hasModel, !recommendation.isChosen(by: choice) {
                RecommendationLine(app: app, role: role, recommendation: recommendation)
            }
        } header: {
            Text(role.displayName)
        } footer: {
            Text(caption)
        }
    }

    private var caption: String {
        switch role {
        case .talker: TalkerCaption.text(for: app.settings)
        case .thinker: "Follows the interview in the background: what you understand, your approach, bugs, when to hint or step in."
        case .report: "Writes the report after the interview, and Learn's summary."
        case .teacher: "Speaks in Learn: every line the mentor says."
        case .assistant: "Answers in AI-assisted rounds' With AI formats. Strong on request uses the thinker's model."
        }
    }
}

/// The provider list: each provider with what it is and whether its key (or server) is there.
private struct ProviderDropdown: View {
    @Bindable var app: AppModel
    let role: ModelRole

    var body: some View {
        Dropdown(
            title: "\(role.displayName) provider", items: ModelProvider.allCases.map(item), selection: app.settings.models[role].provider,
            listWidth: 420, identifier: "models.\(role.rawValue).provider",
            onChoose: { app.settings.models.switchProvider(of: role, to: $0) })
    }

    private func item(_ provider: ModelProvider) -> DropdownItem<ModelProvider> {
        var item = DropdownItem(id: provider, title: provider.displayName, subtitle: provider.detail,
                                group: provider.usesConfiguredServer ? "Servers you run" : "With an API key")
        if provider.usesConfiguredServer {
            item.detail = app.settings.provider.baseURL(for: provider).map(ServerModelLister.hostAndPort) ?? "no address"
            item.detailMono = true
            if provider == .custom, keyStatus(.custom)?.tone == .positive {
                item.subtitle = "Any OpenAI-compatible server, with the key you saved"
            }
        } else if let account = provider.keyAccount, let status = keyStatus(account) {
            item.detail = status.text
            item.detailTone = status.tone
        }
        return item
    }

    private func keyStatus(_ account: APIKeyAccount) -> (text: String, tone: DropdownTone)? {
        switch app.keyController(account).status {
        case .present, .valid, .inconclusive, .verifying: ("Key saved", .positive)
        case .missing: ("No key", .warning)
        case .rejected: ("Key rejected", .negative)
        case .failed: ("Keychain error", .negative)
        case .unknown: nil
        }
    }
}

/// The model list: the catalogue's models for a provider with what each suits, its price and
/// badges, or the models a server says it serves; and "Custom model id…" for anything else.
private struct ModelDropdown: View {
    @Bindable var app: AppModel
    let role: ModelRole
    let servers: ServerModelsStore
    let typeID: () -> Void

    enum Pick: Hashable { case model(String), custom, refresh, note(Int) }

    private var choice: RoleModel { app.settings.models[role] }
    private var model: String { choice.model.trimmingCharacters(in: .whitespaces) }

    var body: some View {
        let provider = choice.provider
        Dropdown(
            title: "\(role.displayName) model", items: items, selection: selection, listWidth: provider.usesConfiguredServer ? 400 : 460,
            identifier: "models.\(role.rawValue).model",
            onOpen: { if provider.usesConfiguredServer { servers.refresh(provider, app: app) } },
            onChoose: choose
        ) {
            face
        }
    }

    @ViewBuilder private var face: some View {
        if let known = ModelCatalog.model(model, provider: choice.provider) {
            Text(known.name)
        } else if model.isEmpty {
            Text("Choose a model").foregroundStyle(Palette.label3)
        } else {
            Text(model)
                .font(.mono(12, .medium))
                .truncationMode(.middle)
                .frame(maxWidth: 260)
        }
    }

    private var listed: [String] {
        choice.provider.usesConfiguredServer
            ? servers.models(choice.provider)?.map(\.id) ?? []
            : ModelCatalog.models(for: choice.provider).map(\.model)
    }

    private var selection: Pick? {
        if model.isEmpty { return nil }
        return listed.contains(model) ? .model(model) : .custom
    }

    private var items: [DropdownItem<Pick>] {
        var items = choice.provider.usesConfiguredServer ? serverItems : catalogueItems
        if choice.provider.usesConfiguredServer {
            items.append(DropdownItem(id: .refresh, kind: .action, title: "Refresh", systemImage: "arrow.clockwise",
                                      group: "", isEnabled: !servers.isLoading(choice.provider), keepsOpen: true))
        }
        let inUse = selection == .custom ? "In use: \(model)" : nil
        items.append(DropdownItem(
            id: .custom, title: "Custom model id…",
            subtitle: inUse ?? (choice.provider.usesConfiguredServer ? "Type a name the server serves" : "Any id \(choice.provider.displayName) serves"),
            systemImage: "keyboard", group: "", pinned: true))
        return items
    }

    private var catalogueItems: [DropdownItem<Pick>] {
        let recommended = ModelCatalog.recommendation(for: role, on: choice.provider).choice.model
        return ModelCatalog.models(for: choice.provider).map { model in
            var badges: [DropdownBadge] = []
            var name = model.name
            switch model.status {
            case .preview:
                badges.append(DropdownBadge(text: "Preview", tone: .warning))
                name = name.replacingOccurrences(of: " (preview)", with: "")
            case .legacy:
                badges.append(DropdownBadge(text: "Legacy"))
            case .stable:
                break
            }
            if model.model == recommended {
                badges.append(DropdownBadge(text: "Recommended for the \(role.displayName.lowercased())", tone: .accent))
            }
            return DropdownItem(
                id: .model(model.model), title: name, subtitle: model.goodFor,
                detail: model.pricing == nil ? "no price" : PriceText.short(model.pricing), detailMono: true,
                badges: badges, keywords: model.model)
        }
    }

    private var serverItems: [DropdownItem<Pick>] {
        let provider = choice.provider
        let address = app.settings.provider.baseURL(for: provider).map(ServerModelLister.hostAndPort)
        let group = address.map { "\(provider.displayName) at \($0)" } ?? provider.displayName
        func note(_ index: Int, _ title: String, _ subtitle: String, icon: String, warning: Bool = false) -> DropdownItem<Pick> {
            DropdownItem(id: .note(index), kind: .note, title: title, subtitle: subtitle, detailTone: warning ? .warning : nil,
                         systemImage: icon, group: group)
        }
        switch servers.state(provider) {
        case .unknown, .loading(nil):
            return [note(0, "Asking the server for its models…", address.map { "GET \($0)" } ?? "", icon: "hourglass")]
        case .loading(.some(let models)), .loaded(let models):
            guard !models.isEmpty else {
                return [note(1, "The server lists no models", "Pull or load one there, then refresh.", icon: "tray")]
            }
            return models.map { served in
                DropdownItem(id: .model(served.id), title: served.id, subtitle: served.detail, titleMono: true, group: group)
            }
        case .unreachable(let why):
            return [note(2, "Server not reachable", "\(why) Start it, then refresh.", icon: "exclamationmark.triangle", warning: true)]
        case .failed(let why):
            return [note(3, "Couldn't read the server's models", why, icon: "exclamationmark.triangle", warning: true)]
        }
    }

    private func choose(_ pick: Pick) {
        switch pick {
        case .model(let id): app.settings.models.setModel(id, for: role)
        case .custom: typeID()
        case .refresh: servers.refresh(choice.provider, app: app)
        case .note: break
        }
    }
}

/// The id typed for a model no list names. Each keystroke is saved; the effort is settled on
/// Return, so a half-typed id never changes it.
private struct ModelIDField: View {
    @Bindable var app: AppModel
    let role: ModelRole
    var focusOnAppear = false
    let done: () -> Void
    @FocusState private var focused: Bool

    var body: some View {
        let provider = app.settings.models[role].provider
        PromptedField("Model id", text: $app.settings.models[role].model,
                  prompt: provider.usesConfiguredServer ? "the name the server serves" : "model id")
            .labelsHidden()
            .font(.mono(12.5))
            .multilineTextAlignment(.trailing)
            .frame(width: 300)
            .focused($focused)
            .onSubmit {
                let typed = app.settings.models[role].model.trimmingCharacters(in: .whitespaces)
                app.settings.models.setModel(typed, for: role)
                if !typed.isEmpty { done() }
            }
            .onAppear { if focusOnAppear { focused = true } }
    }
}

/// Effort, thinking level or reasoning effort, in the provider's words: only the levels that
/// change what the model is sent in this role. The talker's reasoning is off or at its lowest
/// on every model with named levels, so there it is a fixed line, not a choice.
private struct EffortRow: View {
    @Bindable var app: AppModel
    let role: ModelRole

    enum Pick: Hashable { case level(Effort), note }

    private var choice: RoleModel { app.settings.models[role] }

    var body: some View {
        let setting = ModelCatalog.effortSetting(for: role, provider: choice.provider, model: choice.model)
        switch setting {
        case .none:
            EmptyView()
        case .fixed(let wireValue, let isOff):
            LabeledContent {
                HStack(spacing: 6) {
                    Text(isOff ? "Off" : wireValue.map(EffortText.title) ?? "The model's own")
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.label)
                    if let wireValue, EffortText.differs(wireValue, isOff: isOff) {
                        Text(wireValue).font(.mono(11)).foregroundStyle(Palette.label3)
                    }
                }
            } label: {
                Text(EffortText.term(choice.provider))
                Text(isOff
                     ? "The talker always runs with it off, for the fastest first word."
                     : "The talker runs at the lowest \(TalkerCaption.modelName(choice)) allows; it can't be turned off.")
            }
        case .levels(let levels):
            LabeledContent(EffortText.term(choice.provider)) {
                Dropdown(
                    title: EffortText.term(choice.provider), items: items(levels), selection: selection,
                    listWidth: 330, identifier: "models.\(role.rawValue).effort", onChoose: choose
                ) {
                    Text(selection.flatMap { pick -> String? in
                        if case .level(let effort) = pick { return EffortText.title(effort.rawValue) }
                        return nil
                    } ?? "Default")
                }
            }
        }
    }

    private var selection: Pick? { ModelCatalog.effectiveEffort(choice, in: role).map(Pick.level) }

    private func items(_ levels: [EffortLevel]) -> [DropdownItem<Pick>] {
        let recommended = ModelCatalog.recommendation(for: role, on: choice.provider).choice
        var items = levels.map { level in
            DropdownItem(
                id: Pick.level(level.effort), title: EffortText.title(level.wireValue),
                subtitle: EffortText.subtitle(level.wireValue),
                detail: EffortText.differs(level.wireValue, isOff: false) ? level.wireValue : nil, detailMono: true,
                badges: recommended.model == choice.model && recommended.effort == level.effort
                    ? [DropdownBadge(text: "Recommended", tone: .accent)] : [])
        }
        // Haiku's and Sonnet's talker stops at high: say why the list is short.
        if role == .talker, choice.provider == .anthropic, levels.count < ModelCatalog.effortLadder.count,
           let top = levels.last {
            items.append(DropdownItem(
                id: .note, kind: .note, title: "Nothing above \(EffortText.title(top.wireValue).lowercased()) for the talker",
                subtitle: "It runs with thinking off, which \(TalkerCaption.modelName(choice)) takes up to \(top.wireValue).",
                systemImage: "info.circle", group: ""))
        }
        return items
    }

    private func choose(_ pick: Pick) {
        if case .level(let effort) = pick { app.settings.models[role].effort = effort }
    }
}

/// Reasoning levels in the providers' words.
enum EffortText {
    /// What the provider calls the setting.
    static func term(_ provider: ModelProvider) -> String {
        switch provider {
        case .anthropic: "Effort"
        case .gemini: "Thinking level"
        case .openai, .openrouter, .groq: "Reasoning effort"
        case .ollama, .lmStudio, .custom: "Effort"
        }
    }

    /// The setting as a noun after a level: "medium effort", "high thinking".
    static func noun(_ provider: ModelProvider) -> String {
        switch provider {
        case .gemini: "thinking"
        case .openai, .openrouter, .groq: "reasoning"
        case .anthropic, .ollama, .lmStudio, .custom: "effort"
        }
    }

    static func title(_ wireValue: String) -> String {
        switch wireValue {
        case "none": "Off"
        case "minimal": "Minimal"
        case "low": "Low"
        case "medium": "Medium"
        case "high": "High"
        case "xhigh": "Extra high"
        case "max": "Max"
        default: wireValue.prefix(1).uppercased() + wireValue.dropFirst()
        }
    }

    /// What choosing it means, in a few words.
    static func subtitle(_ wireValue: String) -> String {
        switch wireValue {
        case "none": "Fastest first word; no reasoning"
        case "minimal": "Barely thinks; as fast as it goes"
        case "low": "Quick, with a little reasoning"
        case "medium": "Balanced speed and care"
        case "high": "Slower, more careful"
        case "xhigh": "Much slower; for the hardest work"
        case "max": "Slowest; as careful as it gets"
        default: ""
        }
    }

    /// Whether the provider's own word is worth showing beside the title ("xhigh", "none").
    static func differs(_ wireValue: String, isOff: Bool) -> Bool {
        let shown = isOff ? "off" : title(wireValue).lowercased()
        return shown != wireValue
    }
}

/// What the chosen model is and what it costs, and whether it is the one we recommend. The rest of its specification is in Advanced.
/// One layout at every width: the description alone on its line, wrapping freely; under it the price with the Recommended pill, and whether
/// the model is ready to use at the right, or on a line of its own when the two don't fit side by side.
private struct ModelFacts<Readiness: View>: View {
    let choice: RoleModel
    let known: CatalogModel?
    let isRecommended: Bool
    @ViewBuilder let readiness: Readiness

    var body: some View {
        VStack(alignment: .leading, spacing: 3) {
            if let known {
                Text(known.summary)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                ViewThatFits(in: .horizontal) {
                    HStack(alignment: .center, spacing: 16) {
                        price(known).fixedSize()
                        Spacer(minLength: 0)
                        readiness.fixedSize()
                    }
                    VStack(alignment: .leading, spacing: 8) {
                        price(known)
                        readiness
                    }
                }
            } else {
                if choice.provider.usesConfiguredServer {
                    note("A model on a server you run.")
                } else if !choice.model.trimmingCharacters(in: .whitespaces).isEmpty {
                    note(Pricing.pricing(for: choice.model).map { "Not a model we list. " + PriceText.long($0) }
                         ?? "Not a model we list, so no price is known.")
                }
                readiness.padding(.top, 5)
            }
        }
        .fixedSize(horizontal: false, vertical: true)
    }

    private func price(_ known: CatalogModel) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 7) {
            middotted(ModelSpecs.front(known), color: Palette.label2)
                .font(.ui(11.5))
            if isRecommended { RecommendedBadge().fixedSize() }
        }
    }

    private func note(_ text: String) -> some View {
        Text(text)
            .font(.ui(11.5))
            .foregroundStyle(Palette.label2)
            .fixedSize(horizontal: false, vertical: true)
    }
}

/// Whose the speech models are, as their licences ask us to say. Plain text: the app links to no outside site.
enum SpeechCredits {
    struct Credit: Identifiable {
        let name: String
        let text: String
        var id: String { name }
    }

    static let all: [Credit] = [
        Credit(name: "Speech recognition: Parakeet", text: "From NVIDIA. Parakeet TDT is licensed CC BY 4.0; Parakeet Realtime EOU is licensed by NVIDIA Corporation under the NVIDIA Open Model License. Both are converted to run on this computer."),
        Credit(name: "The interviewer's voice: Pocket TTS", text: "From Kyutai, licensed CC BY 4.0, converted to run on this computer. Its built-in voices come from the VCTK corpus (University of Edinburgh, CC BY 4.0), Alba MacKenna's recordings (CC BY 4.0) and LibriVox readers (CC0)."),
        Credit(name: "Voice activity: Silero VAD", text: "Copyright (c) 2020-present Silero Team, MIT licence."),
        Credit(name: "End of turn: Smart Turn", text: "Copyright (c) 2024-2025 Daily, BSD 2-Clause licence."),
    ]
}

/// What is said about a catalogue model, and where: enough to choose in Models, the fine print in Advanced.
enum ModelSpecs {
    /// Under the model in Models: its prices in and out, and a free tier if it has one.
    static func front(_ model: CatalogModel) -> [String] {
        [PriceText.long(model.pricing)] + (model.freeTier == true ? ["Free tier"] : [])
    }

    /// In Advanced, as sentences: the cached price, any price quirk, and how it reasons.
    static func fineprint(_ model: CatalogModel) -> String {
        [PriceText.cached(model.pricing), model.priceNote, model.reasoning.summary].compactMap(\.self).joined(separator: " ")
    }
}

/// The first role on a provider says what the provider is missing, so five cards don't repeat it.
enum ModelNotices {
    static func isShown(for role: ModelRole, in models: ModelSettings) -> Bool {
        ModelRole.allCases.first { models[$0].provider == models[role].provider } == role
    }
}

/// The right of a role's facts: what stops its model being used, "No Gemini key yet" with a way to the Keys pane or "No address for Custom server yet"
/// with a way to Advanced, or else a way to check the model.
private struct ModelReadiness: View {
    @Bindable var app: AppModel
    let role: ModelRole

    private var provider: ModelProvider { app.settings.models[role].provider }
    private var isFirstOnProvider: Bool { ModelNotices.isShown(for: role, in: app.settings.models) }

    var body: some View {
        if provider.usesConfiguredServer, app.settings.provider.baseURL(for: provider) == nil {
            if isFirstOnProvider { line("No address for \(provider.displayName) yet.", link: "Add it in Advanced", to: .advanced) }
        } else if provider.requiresKey, let account = provider.keyAccount, app.keyController(account).status == .missing {
            if isFirstOnProvider { line("No \(account.displayName) yet.", link: "Add it in Keys", to: .keys) }
        } else {
            ModelAvailabilityLine(app: app, role: role)
        }
    }

    private func line(_ text: String, link: String, to pane: SettingsPane) -> some View {
        HStack(spacing: 6) {
            StatusDot(color: Palette.warning, size: 6)
            Text(text)
                .font(.ui(12))
                .foregroundStyle(Palette.label)
            Button(link) { app.settingsPane = pane }
                .buttonStyle(TextLinkStyle())
        }
    }
}

extension ModelRecommendation {
    func isChosen(by current: RoleModel) -> Bool { current.model == choice.model && current.provider == choice.provider }
}

/// The recommended pick for this role on this provider, while another is chosen, and a button to take it.
private struct RecommendationLine: View {
    @Bindable var app: AppModel
    let role: ModelRole
    let recommendation: ModelRecommendation

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Image(systemName: "lightbulb")
                .font(.ui(11.5))
                .foregroundStyle(Palette.label2)
            Text(title)
                .font(.ui(12, .semibold))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
            Spacer(minLength: 8)
            Button("Use") { app.settings.models.choose(recommendation.choice, for: role) }
                .controlSize(.small)
        }
    }

    private var title: String {
        let pick = recommendation.choice
        let provider = pick.provider.displayName
        let name = TalkerCaption.modelName(pick)
        // The talker's level is fixed on models with named levels: no effort to recommend.
        let offersEffort = !ModelCatalog.effortSetting(for: role, provider: pick.provider, model: pick.model).levels.isEmpty
        let effort = offersEffort ? ", \(EffortText.title(pick.effort.rawValue).lowercased()) \(EffortText.noun(pick.provider))" : ""
        return "Recommended on \(provider): \(name)\(effort)"
    }
}

// MARK: - Prices

/// "$0.75 in · $3.75 out per 1M tokens".
enum PriceText {
    static func long(_ pricing: ModelPricing?) -> String {
        guard let p = pricing else { return "No price known" }
        return "\(usd(p.inputPerMTok)) in · \(usd(p.outputPerMTok)) out per 1M tokens"
    }

    /// "$0.075 cached per 1M tokens."; nil with no price.
    static func cached(_ pricing: ModelPricing?) -> String? {
        pricing.map { "\(usd($0.inputPerMTok * $0.cacheReadMultiplier)) cached per 1M tokens." }
    }

    static func short(_ pricing: ModelPricing?) -> String {
        guard let p = pricing else { return "no price" }
        return "\(usd(p.inputPerMTok)) / \(usd(p.outputPerMTok)) per 1M"
    }

    /// At least two decimals, at most three: $2.00, $0.10, $0.075.
    static func usd(_ value: Double) -> String {
        var text = String(format: "%.3f", value)
        if text.hasSuffix("0") { text.removeLast() }
        return "$" + text
    }
}

// MARK: - Servers' models

/// The models each server you run says it has, fetched when its model list opens (or Refresh is
/// chosen) and kept while the pane is open, so the list shows the last answer while it asks again.
@MainActor @Observable
final class ServerModelsStore {
    enum State: Equatable {
        case unknown
        /// Asking; the previous answer's models, if there was one.
        case loading([ServedModel]?)
        case loaded([ServedModel])
        case unreachable(String)
        case failed(String)
    }

    private(set) var states: [ModelProvider: State] = [:]
    @ObservationIgnored private var tasks: [ModelProvider: Task<Void, Never>] = [:]
    @ObservationIgnored private let lister: ServerModelLister

    init(lister: ServerModelLister = ServerModelLister()) {
        self.lister = lister
    }

    func state(_ provider: ModelProvider) -> State { states[provider] ?? .unknown }

    func models(_ provider: ModelProvider) -> [ServedModel]? {
        switch state(provider) {
        case .loaded(let models), .loading(.some(let models)): models
        default: nil
        }
    }

    func isLoading(_ provider: ModelProvider) -> Bool {
        if case .loading = state(provider) { return true }
        return false
    }

    /// Asks the server at its configured address: one `GET`, nothing started.
    func refresh(_ provider: ModelProvider, app: AppModel) {
        guard let url = app.settings.provider.baseURL(for: provider) else {
            states[provider] = .failed("Its address isn't an http(s) URL; set it in Settings, under Advanced.")
            return
        }
        // The custom server's key is optional; Ollama and LM Studio take none.
        let key = provider == .custom ? ((try? app.keys.key(for: .custom)) ?? nil) : nil
        tasks[provider]?.cancel()
        states[provider] = .loading(models(provider))
        let lister = lister
        tasks[provider] = Task { [weak self] in
            let answer = await lister.list(provider, at: url, key: key)
            guard !Task.isCancelled, let self else { return }
            switch answer {
            case .models(let models): self.states[provider] = .loaded(models)
            case .unreachable(let why): self.states[provider] = .unreachable(why)
            case .failed(let why): self.states[provider] = .failed(why)
            }
        }
    }
}
