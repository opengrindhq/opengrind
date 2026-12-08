import AppKit
import OpenGrindSession
import SwiftUI

/// What "I was asked this too" sends. Kept by the page, so a form filled before signing in is
/// still there after.
struct TapDraft: Equatable {
    var company: String?
    var month = EvidenceDate.month(Date())
    /// A stage of the taxonomy, the word the catalog keeps.
    var round = "loop"
    var level = ""
    var location = ""
    var variant = ""
}

/// "I was asked this too": a company, a month and a round, and optionally the level, the place
/// and what was different. Signing in is asked for only when it's sent.
struct QuestionTapSheet: View {
    @Bindable var app: AppModel
    let questionID: String
    @Binding var draft: TapDraft
    @Environment(\.dismiss) private var dismiss
    @State private var isSending = false
    @State private var problem: String?
    @State private var isDone = false

    /// This month and the eleven before it, newest first.
    private static var months: [String] { EvidenceDate.recentMonths(12).reversed() }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 12) {
                Image(systemName: "plus.bubble")
                    .font(.ui(17))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 40, height: 40)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                VStack(alignment: .leading, spacing: 3) {
                    Text("I was asked this too").display(20, .bold).foregroundStyle(Palette.label)
                    Text("\(app.entry(questionID)?.title ?? "This question"): one time a company asked it, added to its counts.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            VStack(spacing: 0) {
                row("Company") {
                    Dropdown(
                        title: "Company",
                        items: app.companyDirectory.map {
                            DropdownItem(id: $0.id, title: $0.name, keywords: ($0.aliases ?? []).joined(separator: " "))
                        },
                        selection: draft.company, placeholder: "Choose a company", listWidth: 240, filterable: true, searchesNames: true,
                        identifier: "tap-company"
                    ) { draft.company = $0 }
                }
                Hairline()
                row("Month") {
                    Dropdown(
                        title: "Month", items: Self.months.map { DropdownItem(id: $0, title: MonthName.title($0)) },
                        selection: draft.month, filterable: false
                    ) { draft.month = $0 }
                }
                Hairline()
                row("Round") {
                    Dropdown(
                        title: "Round", items: RoundWords.stages.map { DropdownItem(id: $0.id, title: $0.name) },
                        selection: draft.round, filterable: false
                    ) { draft.round = $0 }
                }
                Hairline()
                row("Level") { field("Optional, e.g. SDE II", text: $draft.level) }
                Hairline()
                row("Location") { field("Optional, e.g. Bengaluru", text: $draft.location) }
                Hairline()
                row("Variant") { field("Optional: what was different", text: $draft.variant) }
            }
            .padding(.horizontal, 14)
            .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            .padding(.top, 20)
            .disabled(isSending || isDone)
            status
                .padding(.top, 14)
            Spacer(minLength: 16)
            HStack(spacing: 10) {
                if app.account == nil {
                    Text("Adding needs a sign-in with Google or GitHub. Reading and practicing never do.")
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                } else if draft.company == nil, !isDone {
                    Text("Choose a company first.")
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                }
                Spacer(minLength: 12)
                if !isDone {
                    Button("Cancel") { dismiss() }
                        .buttonStyle(.secondary)
                        .keyboardShortcut(.cancelAction)
                }
                Button {
                    primaryAction()
                } label: {
                    HStack(spacing: 6) {
                        if isSending { ProgressView().controlSize(.mini).tint(Palette.onAccent) }
                        Text(isDone ? "Done" : app.account == nil ? "Sign in to add" : "Add")
                    }
                }
                .buttonStyle(.primary)
                .keyboardShortcut(.defaultAction)
                // Signed out it only asks to sign in, and the form waits here for the company.
                .disabled(!isDone && (isSending || (app.account != nil && draft.company == nil)))
            }
        }
        .padding(26)
        .frame(width: 520, height: 490)
        .background(Palette.panel)
        // The company is the one thing to answer; the optional fields below it don't take the keyboard as the sheet opens.
        .background(NoInitialTextFocus())
    }

    @ViewBuilder private var status: some View {
        if isDone {
            HStack(alignment: .firstTextBaseline, spacing: 7) {
                Image(systemName: "checkmark.circle.fill").foregroundStyle(Palette.positive)
                Text("Added. Thank you.")
                    .foregroundStyle(Palette.label)
            }
            .font(.ui(12.5))
        } else if let problem {
            HStack(alignment: .firstTextBaseline, spacing: 7) {
                Image(systemName: "exclamationmark.triangle.fill").foregroundStyle(Palette.negative)
                Text(problem).foregroundStyle(Palette.label).textSelection(.enabled).fixedSize(horizontal: false, vertical: true)
            }
            .font(.ui(12.5))
        }
    }

    private func row<Control: View>(_ label: String, @ViewBuilder control: () -> Control) -> some View {
        HStack(spacing: 14) {
            Text(label)
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label2)
                .frame(width: 76, alignment: .leading)
            control()
            Spacer(minLength: 0)
        }
        .frame(minHeight: 46)
    }

    private func field(_ prompt: String, text: Binding<String>) -> some View {
        PromptedField(prompt, text: text, prompt: prompt)
            .frame(maxWidth: .infinity)
    }

    private func primaryAction() {
        if isDone {
            dismiss()
            return
        }
        guard app.account != nil else {
            dismiss()
            // After the sheet has gone: one sheet at a time.
            Task {
                try? await Task.sleep(for: .milliseconds(350))
                app.requestSignIn("to add that you were asked this")
            }
            return
        }
        guard let company = draft.company else { return }
        isSending = true
        problem = nil
        Task {
            defer { isSending = false }
            func optional(_ text: String) -> String? {
                let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
                return trimmed.isEmpty ? nil : trimmed
            }
            do {
                try await app.tap(
                    question: questionID, company: company, month: draft.month, round: draft.round,
                    level: optional(draft.level), location: optional(draft.location), variant: optional(draft.variant))
                isDone = true
                draft = TapDraft()
            } catch {
                problem = error.localizedDescription
            }
        }
    }
}

/// Keeps a sheet from opening with its first text field active: the window starts on this empty view instead. Tab still moves to the
/// fields, and a click on one still takes it.
private struct NoInitialTextFocus: NSViewRepresentable {
    final class Holder: NSView {
        override var acceptsFirstResponder: Bool { true }

        override func viewDidMoveToWindow() {
            super.viewDidMoveToWindow()
            guard let window else { return }
            window.initialFirstResponder = self
            window.makeFirstResponder(self)
        }
    }

    func makeNSView(context: Context) -> NSView { Holder() }
    func updateNSView(_ view: NSView, context: Context) {}
}
