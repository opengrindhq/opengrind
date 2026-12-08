import OpenGrindSession
import SwiftUI

/// Settings → Advanced: what most people never need and a few look for. Servers you run, why each model is recommended,
/// the models' fine print, what has been measured, and the debug drawer. Nothing that has to be chosen before an interview lives only here.
struct AdvancedPane: View {
    @Bindable var app: AppModel

    var body: some View {
        Section("Servers you run") {
            ForEach(ModelProvider.allCases.filter(\.usesConfiguredServer)) { ServerRow(app: app, provider: $0) }
            ServerKeyRow(controller: app.keyController(.custom))
        }
        Section("Your own OpenGrind server") {
            ServerFieldRow(label: "Server", note: "Where questions, counts and the feed are read from and posts are sent. Leave empty for OpenGrind's own.") {
                PromptedField("Server", text: $app.settings.community.serverURL, prompt: ServerFile.defaultBaseURL.absoluteString)
                    .labelsHidden()
                    .font(.mono(12.5))
            }
            if !app.settings.community.serverURLIsUsable {
                Text("Enter an http or https address. Until then OpenGrind's own server is used.")
                    .font(.caption)
                    .foregroundStyle(Palette.negative)
                    .padding(.leading, ServerLabel.width + 10)
            }
            ServerFieldRow(label: "GitHub client id", note: "Its GitHub OAuth app's client id, with device flow enabled.") {
                PromptedField("GitHub client id", text: $app.settings.community.githubClientID, prompt: app.githubClientID.isEmpty ? "None set" : "OpenGrind's own")
                    .labelsHidden()
                    .font(.mono(12.5))
            }
        }
        // On the plan these are your own roles, for when you go back to your keys: the plan chooses what runs now.
        Section {
            ForEach(ModelRole.allCases) { role in
                note(role.displayName, ModelCatalog.recommendation(for: role, on: app.settings.models[role].provider).reason)
            }
        } header: {
            Text(app.usesPlan ? "Your own models: why each is recommended" : "Why each model is recommended")
        } footer: {
            if app.usesPlan, app.account != nil { Text("Learn and Interview run on your plan now, which chooses its own models. These are for your own keys.") }
        }
        if !chosenModels.isEmpty {
            Section(app.usesPlan ? "Your own models' fine print" : "Your models' fine print") {
                ForEach(chosenModels) { note($0.name, ModelSpecs.fineprint($0)) }
            }
        }
        Section {
            ForEach(TurnRecognizer.allCases) { recognizer in
                // Under the name, so the figures start at one edge, row after row, and a line breaks between them and never inside one.
                VStack(alignment: .leading, spacing: 3) {
                    Text(recognizer.displayName)
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                    MiddotFlow(parts: Self.figures(recognizer), color: Palette.label3)
                        .font(.mono(10.5))
                }
            }
        } header: {
            Text("Speech recognition, measured")
        } footer: {
            Text("When you pause, the whole turn is transcribed again by the model chosen in Voice, and that text is what the interviewer reads. From the interview bench: 114 things candidates say, read by seven synthetic voices, three of them Indian English. Key terms are complexities, techniques, identifiers and numbers.")
        }
        Section("Speech models") {
            ForEach(SpeechCredits.all) { note($0.name, $0.text) }
        }
        Section("Debug") {
            Toggle("Open the debug drawer in new interviews", isOn: $app.settings.debug.showDrawer)
            Text("Notebook, playbook, latency and cost. Toggle it any time with ⇧⌘D.")
                .font(.caption).foregroundStyle(.secondary)
            // Hidden, not disabled, until something records: a switch that can't do anything is
            // noise, and a file saved with it on would show a dimmed "on" that reads as "recording".
            if DebugSettings.recordingIsImplemented {
                Toggle("Keep audio recordings of sessions", isOn: $app.settings.debug.keepRecordings)
            }
        }
        Section("Files") {
            LabeledContent("Data folder") {
                Button(app.paths.root.path(percentEncoded: false)) {
                    NSWorkspace.shared.activateFileViewerSelecting([app.paths.root])
                }
                .buttonStyle(TextLinkStyle())
            }
        }
    }

    /// The catalogue models the roles use, each once, in the roles' order.
    private var chosenModels: [CatalogModel] {
        var seen = Set<String>()
        return ModelRole.allCases
            .compactMap { ModelCatalog.model(app.settings.models[$0].model, provider: app.settings.models[$0].provider) }
            .filter { seen.insert($0.id).inserted }
    }

    private func note(_ name: String, _ text: String) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            Text(name)
                .font(.ui(13, .medium))
                .foregroundStyle(Palette.label)
            Text(text)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
        }
    }

    private static func figures(_ recognizer: TurnRecognizer) -> [String] {
        let bench = recognizer.bench
        return [
            String(format: "%.1f%% word errors", bench.wordErrors * 100),
            String(format: "%.1f%% of key terms", bench.keyTerms * 100),
            "\(Int((bench.fiveSecondTurn / .milliseconds(1)).rounded())) ms a 5 s turn",
        ]
    }
}

/// The name at the head of a row in "Servers you run": one column wide, so the fields under each other start at one edge.
private struct ServerLabel: View {
    static let width: CGFloat = 124
    let text: String

    var body: some View {
        Text(text)
            .font(.ui(13, .medium))
            .foregroundStyle(Palette.label)
            .lineLimit(1)
            .frame(width: Self.width, alignment: .leading)
    }
}

/// A field in the servers' column, with what it is for under it.
private struct ServerFieldRow<Field: View>: View {
    let label: String
    let note: String
    @ViewBuilder var field: Field

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack(spacing: 10) {
                ServerLabel(text: label)
                field
            }
            Text(note)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.leading, ServerLabel.width + 10)
        }
    }
}

/// A server's address and a Test connection button (one free `GET /models`) on one row, and a second row only when there is something to say.
private struct ServerRow: View {
    @Bindable var app: AppModel
    let provider: ModelProvider
    @State private var result: String?
    @State private var ok: Bool?
    @State private var testing = false

    var body: some View {
        HStack(spacing: 10) {
            ServerLabel(text: provider.displayName)
            PromptedField("URL", text: Binding(
                get: { app.settings.provider.baseURLText(for: provider) ?? "" },
                set: { app.settings.provider.setBaseURLText($0, for: provider) }
            ), prompt: "http://127.0.0.1:8080/v1")
            .labelsHidden()
            .font(.mono(12.5))
            Button("Test connection") { Task { await test() } }
                .disabled(testing || url == nil)
        }
        // What was tested was the address before this edit.
        .onChange(of: app.settings.provider.baseURLText(for: provider)) {
            result = nil
            ok = nil
        }
        if testing {
            HStack(spacing: 8) {
                ProgressView().controlSize(.small)
                Text("Asking the server…").font(.caption).foregroundStyle(.secondary)
            }
            .padding(.leading, ServerLabel.width + 10)
        } else if url == nil {
            // Every server is listed here whether or not it is in use, so an empty field isn't a mistake.
            if !address.isEmpty {
                Text("Enter an http(s) URL including /v1.")
                    .font(.caption)
                    .foregroundStyle(Palette.negative)
                    .padding(.leading, ServerLabel.width + 10)
            }
        } else if let result {
            HStack(spacing: 8) {
                StatusDot(color: ok == true ? Palette.positive : Palette.warning, size: 6)
                Text(result).font(.caption).foregroundStyle(.secondary).lineLimit(2)
            }
            .padding(.leading, ServerLabel.width + 10)
        }
    }

    private var url: URL? { app.settings.provider.baseURL(for: provider) }

    private var address: String { (app.settings.provider.baseURLText(for: provider) ?? "").trimmingCharacters(in: .whitespaces) }

    private func test() async {
        guard let url else { return }
        testing = true
        defer { testing = false }
        let key = provider == .custom ? (try? app.keys.key(for: .custom)) ?? nil : nil
        switch await APIKeyVerifier().checkServer(url, key: key) {
        case .valid: ok = true; result = "The server answered."
        case .rejected(let status, let message): ok = false; result = "Refused (HTTP \(status)): \(message)"
        case .inconclusive(let why): ok = false; result = why
        }
    }
}

/// The custom server's optional key on one row: what is stored shows in the field until another is pasted over it.
private struct ServerKeyRow: View {
    @Bindable var controller: APIKeyController

    var body: some View {
        HStack(spacing: 10) {
            ServerLabel(text: controller.account.displayName)
            PromptedField("Key", text: $controller.draft, prompt: controller.status == .missing || controller.failure != nil ? "Paste a key" : controller.summary, secure: true)
                .labelsHidden()
                .accessibilityLabel(controller.account.displayName)
                .onSubmit { Task { await controller.save() } }
            Button("Save") { Task { await controller.save() } }
                .disabled(controller.draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty)
            if controller.hasKey {
                Button("Remove", role: .destructive) { controller.remove() }
                    .disabled(controller.isEnvironmentOverride)
                    .help(controller.isEnvironmentOverride ? "This key comes from the environment; unset the variable instead." : "Delete the key from the Keychain")
            }
        }
        .task { if controller.status == .unknown { controller.refresh() } }
        // On its own line: the field's prompt is hidden while the field holds what was pasted.
        if let failure = controller.failure {
            Text(failure)
                .font(.caption)
                .foregroundStyle(Palette.negative)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.leading, ServerLabel.width + 10)
        }
    }
}
