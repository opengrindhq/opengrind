import OpenGrindSession
import SwiftUI

/// Beside a role's model in Settings → Models: whether the provider lists it for this key. Shows
/// the answer the start check (or an earlier press) cached; otherwise a button asks, because a
/// key is only used when the person acts (`APIKeyVerifier`), and one free listing per provider
/// covers every role on it.
struct ModelAvailabilityLine: View {
    let app: AppModel
    let role: ModelRole

    @State private var result: ModelCheckResult?
    @State private var isChecking = false
    @State private var unconfirmed: String?

    private var choice: RoleModel { app.settings.models[role] }
    private var checker: ModelAvailabilityChecker { ModelAvailabilityChecker() }

    var body: some View {
        HStack(spacing: 8) {
            switch result {
            case .available?:
                StatusDot(color: Palette.positive)
                Text("In \(choice.provider.displayName)'s list for your key").foregroundStyle(Palette.label2)
            case .missing?:
                StatusDot(color: Palette.warning)
                Text(choice.provider.usesConfiguredServer
                     ? "\(choice.provider.displayName) doesn't have it; interviews won't start with it"
                     : "Not in \(choice.provider.displayName)'s list for your key; interviews won't start with it")
                    .foregroundStyle(Palette.label)
            case .keyRejected?:
                StatusDot(color: Palette.negative)
                Text("\(choice.provider.displayName) rejected the key").foregroundStyle(Palette.label)
            case .unknown?, nil:
                if let unconfirmed {
                    Text(unconfirmed).foregroundStyle(Palette.label3).lineLimit(1).frame(maxWidth: 240, alignment: .trailing).help(unconfirmed)
                }
                Button {
                    Task { await check() }
                } label: {
                    HStack(spacing: 6) {
                        if isChecking { ProgressView().controlSize(.mini) }
                        Text(isChecking ? "Checking…" : "Check this model")
                    }
                }
                .buttonStyle(.opengrind(.secondary, .small))
                .disabled(isChecking || choice.model.trimmingCharacters(in: .whitespaces).isEmpty)
            }
        }
        .font(.ui(12))
        .task(id: choice) { await showCached() }
    }

    /// Only a key this launch has already read: a cached result exists only if it has, and
    /// reading it here would show the Keychain prompt just for opening Settings.
    private var key: String? {
        choice.provider.keyAccount.flatMap { app.keys.keyIfAlreadyRead(for: $0) }
    }

    private func showCached() async {
        unconfirmed = nil
        result = await checker.cached(choice, provider: app.settings.provider, key: key)
    }

    private func check() async {
        isChecking = true
        defer { isChecking = false }
        // Pressing Check is when reading the key (and a possible prompt) is expected.
        let key = choice.provider.keyAccount.flatMap { try? app.keys.key(for: $0) } ?? nil
        let answer = await checker.check(choice, provider: app.settings.provider, key: key)
        result = answer
        if case .unknown(let why) = answer { unconfirmed = "Couldn't tell: \(why)" }
    }
}
