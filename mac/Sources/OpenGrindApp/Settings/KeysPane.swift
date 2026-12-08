import OpenGrindSession
import SwiftUI

/// Settings → Keys: one official API key per provider, in the login Keychain. There is no
/// sign-in with a Google, ChatGPT or Claude account.
struct KeysPane: View {
    let app: AppModel

    /// The model providers' keys, those the current roles need first.
    private var providerAccounts: [APIKeyAccount] {
        let needed = app.settings.requiredKeys
        let rest = APIKeyAccount.allCases.filter { $0 != .custom && !needed.contains($0) }
        return needed + rest
    }

    var body: some View {
        // On the plan no key is used; the keys wait for your own roles. Signed out, the plan is chosen but can't run: said as a
        // warning, never as being on the plan.
        if app.usesPlan {
            if app.account == nil {
                Section {
                    HStack(alignment: .firstTextBaseline, spacing: 10) {
                        Image(systemName: "exclamationmark.triangle.fill")
                            .font(.ui(12))
                            .foregroundStyle(Palette.warning)
                        Text("Learn and Interview are set to the OpenGrind plan. Sign in to use it, or set Models to your own keys.")
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                    .padding(.horizontal, 14)
                    .padding(.vertical, 11)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .background(Palette.warningFill, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1))
                }
                .settingsBare()
            } else {
                Section {
                    HStack(alignment: .firstTextBaseline, spacing: 10) {
                        Image(systemName: "sparkles")
                            .font(.ui(12))
                            .foregroundStyle(Palette.accentText)
                        Text("Learn and Interview run on your plan now, with no key. These keys are used only when Models is set to your own API keys.")
                            .foregroundStyle(Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                }
            }
        }
        ForEach(providerAccounts, id: \.self) { account in
            Section {
                APIKeyField(controller: app.keyController(account))
            } header: {
                HStack(spacing: 6) {
                    Text(account.provider.displayName)
                    if !app.usesPlan, app.settings.requiredKeys.contains(account), app.keyController(account).status == .missing {
                        StatusDot(color: Palette.warning, size: 6)
                        Text("Needed")
                    }
                }
            } footer: {
                footer(for: account)
            }
        }
    }

    @ViewBuilder
    private func footer(for account: APIKeyAccount) -> some View {
        let roles = ModelRole.allCases.filter { app.settings.models[$0].provider == account.provider }
        VStack(alignment: .leading, spacing: 4) {
            Text(usage(account, roles: roles))
            if let hint = account.provider.whereToGetAKey { Text(hint) }
        }
    }

    private func usage(_ account: APIKeyAccount, roles: [ModelRole]) -> String {
        let note = switch account {
        case .gemini: " An AI Studio key; its free tier covers the Flash models, not Gemini 4 Argon."
        default: ""
        }
        guard !roles.isEmpty else { return "No role uses it now." + note }
        return "Used by the \(roles.map { $0.displayName.lowercased() }.formatted(.list(type: .and)))." + note
    }
}

/// Status, then one row like the custom server's key: the field, Save and verify, Verify, Remove.
struct APIKeyField: View {
    @Bindable var controller: APIKeyController

    var body: some View {
        LabeledContent(controller.account.displayName) {
            Text(controller.summary)
                .foregroundStyle(color)
                .textSelection(.enabled)
                .multilineTextAlignment(.trailing)
        }
        HStack(spacing: 10) {
            PromptedField("Paste a key", text: $controller.draft, prompt: "Paste a key", secure: true)
                .labelsHidden()
                .accessibilityLabel(controller.account.displayName)
                .onSubmit { Task { await controller.save() } }
            Button(controller.canVerify ? "Save and verify" : "Save") { Task { await controller.save() } }
                .disabled(controller.draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty)
            if controller.canVerify, controller.hasKey {
                Button("Verify") { Task { await controller.verify() } }
                    .disabled(controller.status == .verifying)
            }
            if controller.hasKey {
                Button("Remove", role: .destructive) { controller.remove() }
                    .disabled(controller.isEnvironmentOverride)
                    .help(controller.isEnvironmentOverride ? "This key comes from the environment; unset the variable instead." : "Delete the key from the Keychain")
            }
            if controller.status == .verifying { ProgressView().controlSize(.small) }
        }
        .task { if controller.status == .unknown { controller.refresh() } }
    }

    private var color: Color {
        switch controller.status {
        case .valid: Palette.positive
        case .rejected, .failed: Palette.negative
        case .inconclusive: Palette.warning
        default: .secondary
        }
    }
}
