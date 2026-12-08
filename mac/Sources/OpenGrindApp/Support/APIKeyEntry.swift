import OpenGrindSession
import SwiftUI

/// Pasting one API key where a screen asks for it (the welcome sheet, the start screen): a
/// secure field, Save, and a line under it saying where the key stands in plain words. Saving
/// stores it in the Keychain and checks it with one free request. A check that couldn't tell
/// reads as a warning, not a success. Settings → Keys has its own fuller row (`APIKeyField`).
struct APIKeyEntry: View {
    @Bindable var controller: APIKeyController
    /// The field's prompt; "Paste your Claude API key" by default.
    var prompt: String?
    /// Called once a save has left a key in place: the start sheet switches to the person's own key with it.
    var onSaved: (() -> Void)?

    private var placeholder: String { prompt ?? "Paste your \(controller.account.displayName)" }
    private var canSave: Bool {
        !controller.draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty && controller.status != .verifying
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack(spacing: 10) {
                PromptedField(placeholder, text: $controller.draft, prompt: placeholder, secure: true)
                    .accessibilityLabel(controller.account.displayName)
                    .onSubmit { save() }
                Button("Save") { save() }
                    .buttonStyle(.secondary)
                    .disabled(!canSave)
            }
            StatusLineView(line: controller.statusLine, busy: controller.status == .verifying)
        }
        .task { if controller.status == .unknown { controller.refresh() } }
    }

    private func save() {
        guard canSave else { return }
        Task {
            await controller.save()
            if controller.hasKey { onSaved?() }
        }
    }
}

/// The line under the field: a mark for how it reads, the words, the system's words on hover.
private struct StatusLineView: View {
    let line: APIKeyController.StatusLine
    let busy: Bool

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 6) {
            if busy {
                ProgressView().controlSize(.mini)
            } else if let symbol {
                Image(systemName: symbol).font(.ui(11.5, .semibold))
            }
            Text(line.text)
                .font(.ui(12.5))
                .fixedSize(horizontal: false, vertical: true)
        }
        .foregroundStyle(color)
        .help(line.detail ?? "")
        .accessibilityElement(children: .combine)
    }

    private var symbol: String? {
        switch line.tone {
        case .neutral: nil
        case .positive: "checkmark.circle.fill"
        case .warning: "exclamationmark.triangle.fill"
        case .negative: "xmark.octagon.fill"
        }
    }

    private var color: Color {
        switch line.tone {
        case .neutral: Palette.label2
        case .positive: Palette.positive
        case .warning: Palette.warning
        case .negative: Palette.negative
        }
    }
}
