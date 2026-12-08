import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The Settings sections.
enum SettingsPane: String, CaseIterable, Identifiable, Hashable {
    case account, appearance, keys, models, voice, interview, editor, languages, advanced
    var id: String { rawValue }

    var title: String {
        switch self {
        case .account: "Account & data"
        case .appearance: "Appearance"
        case .keys: "Keys"
        case .models: "Models"
        case .voice: "Voice & turn-taking"
        case .interview: "Interview"
        case .editor: "Editor"
        case .languages: "Languages"
        case .advanced: "Advanced"
        }
    }

    var systemImage: String {
        switch self {
        case .account: "person.crop.circle"
        case .appearance: "circle.lefthalf.filled"
        case .keys: "key"
        case .models: "cpu"
        case .voice: "waveform"
        case .interview: "person.2"
        case .editor: "curlybraces"
        case .languages: "hammer"
        case .advanced: "slider.horizontal.3"
        }
    }
}

/// The pane list, beside the pane.
struct SettingsPaneList: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("Settings")
                .display(20, .bold)
                .foregroundStyle(Palette.label)
                .padding(.horizontal, 20)
                .padding(.top, 30)
                .padding(.bottom, 14)
            VStack(alignment: .leading, spacing: 2) {
                ForEach(SettingsPane.allCases) { pane in
                    SidebarRow(title: pane.title, systemImage: pane.systemImage, count: nil,
                               selected: app.settingsPane == pane, onBase: false) {
                        withAnimation(.easeOut(duration: 0.15)) { app.settingsPane = pane }
                    }
                }
            }
            .padding(.horizontal, 10)
            Spacer()
        }
        .onMoveCommand { direction in
            let all = SettingsPane.allCases
            guard let index = all.firstIndex(of: app.settingsPane) else { return }
            switch direction {
            case .up: app.settingsPane = all[max(index - 1, 0)]
            case .down: app.settingsPane = all[min(index + 1, all.count - 1)]
            default: break
            }
        }
    }
}

/// One pane: its title and a line about it, then its form, drawn as OpenGrind's cards and
/// controls by `OpenGrindFormStyle` and `settingsControls()` (SettingsStyle.swift). A pane is
/// written as plain `Form` content and gets the look from here.
struct SettingsPaneView: View {
    @Bindable var app: AppModel
    let pane: SettingsPane

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            ScreenTitle(title: pane.title, subtitle: pane.subtitle(offersPlan: app.offersPlan))
                .readingColumn()
                .padding(.top, Metrics.pageTop)
            Form {
                switch pane {
                case .account: AccountPane(app: app)
                case .appearance: AppearanceSettingsView(app: app)
                case .keys: KeysPane(app: app)
                case .models: ModelsPane(app: app)
                case .voice: VoiceSettingsView(app: app)
                case .interview: InterviewSettingsView(app: app)
                case .editor: EditorSettingsView(settings: $app.settings.editor)
                case .languages: LanguagesSettingsView(app: app)
                case .advanced: AdvancedPane(app: app)
                }
            }
            .formStyle(OpenGrindFormStyle())
            .settingsControls()
            .id(pane)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .navigationTitle(pane.title)
    }
}

extension SettingsPane {
    /// One line under the pane's title: what lives here. Account & data has none: its header says who you are.
    func subtitle(offersPlan: Bool = false) -> String? {
        switch self {
        case .account: nil
        case .appearance: "How OpenGrind looks. Changes apply at once, to every window and the editor."
        case .keys: "Official API keys, one per provider, kept in your login Keychain."
        case .models: "Whether the plan or your own keys run the models, then which provider and model plays each part."
        case .voice: "How the interviewer sounds, how it hears you, and when it decides you've finished."
        case .interview: "Defaults for new interviews, names, captions, and the report."
        case .editor: "The shared editor's look. No autocomplete, as in a real interview."
        case .languages: "The languages your code can run in on this Mac."
        case .advanced: "Servers you run, measured speeds and the debug drawer."
        }
    }
}

// Keys, Models, Voice and Advanced live in KeysPane.swift, ModelsPane.swift, VoicePane.swift and AdvancedPane.swift.

// MARK: - Interview defaults

private struct InterviewSettingsView: View {
    @Bindable var app: AppModel

    var body: some View {
        Section("Defaults for new interviews") {
            LabeledContent("Language") {
                ChoiceTrack(options: CodeLanguage.programming, selection: $app.settings.interview.language, title: \.displayName, compact: true)
            }
            LabeledContent("Length") {
                ChoiceTrack(options: SetupModel.durations, selection: $app.settings.interview.durationMinutes, title: { "\(Int($0)) min" }, compact: true)
            }
            LabeledContent("Interviewer") {
                ChoiceTrack(options: Strictness.allCases, selection: $app.settings.interview.strictness, title: Format.strictness, compact: true)
            }
            LabeledContent("Mode") {
                // Talk and read is help's alone; if it was the last choice there, these defaults show voice, which they'd open with.
                ChoiceTrack(options: IOMode.offered, selection: Binding(
                    get: { app.settings.interview.mode.offeredOrNearest }, set: { app.settings.interview.mode = $0 }),
                            title: Format.mode, compact: true)
            }
        }
        Section("People") {
            LabeledContent("Interviewer's name") {
                PromptedField("Interviewer's name", text: $app.settings.interview.interviewerName, prompt: "Interviewer's name")
                    .labelsHidden()
                    .frame(width: 220)
            }
            LabeledContent("Your name") {
                PromptedField("Optional", text: Binding(
                    get: { app.settings.interview.candidateName ?? "" },
                    set: { app.settings.interview.candidateName = $0.trimmingCharacters(in: .whitespaces).isEmpty ? nil : $0 }), prompt: "Optional")
                    .labelsHidden()
                    .frame(width: 220)
            }
        }
        Section("Interview room") {
            Toggle(isOn: $app.settings.showCaptions) {
                Text("Captions")
                Text("Show the interviewer's line as it is spoken.")
            }
        }
        ReportPolicySection(policy: $app.settings.reportAfterInterview, reportModel: app.settings.models.report, usesPlan: app.usesPlan)
    }
}

// MARK: - Editor

private struct EditorSettingsView: View {
    @Binding var settings: EditorSettings

    var body: some View {
        Section("Typing") {
            LabeledContent("Font size") {
                HStack(spacing: 10) {
                    Text("\(settings.clampedFontSize) pt").monospacedDigit()
                    // Its own style and ideal width: under the Settings row style a stepper stretches and leaves the value behind.
                    Stepper(value: $settings.fontSize, in: EditorSettings.fontSizeRange) { EmptyView() }
                        .labeledContentStyle(.automatic)
                        .fixedSize()
                        .accessibilityLabel("Font size")
                }
            }
            LabeledContent("Indent") {
                MenuPicker(title: "Indent", selection: Binding(get: { settings.clampedIndentSize }, set: { settings.indentSize = $0 }),
                           options: [2, 4], name: { "\($0) spaces" })
            }
            Toggle("Vim keybindings", isOn: $settings.vimMode)
            Toggle("Autocomplete", isOn: $settings.autocomplete)
        }
    }
}

// MARK: - Languages

private struct LanguagesSettingsView: View {
    let app: AppModel

    var body: some View {
        Section {
            if let report = app.toolchains {
                ToolchainRows(report: report, checking: app.isCheckingToolchains)
            } else {
                HStack { ProgressView().controlSize(.small); Text("Looking for languages…") }
            }
        } header: {
            Text("Languages for running code")
        } footer: {
            // Under the card: it is about all the rows, and in with them it would take a language's place.
            HStack(spacing: 16) {
                Text("Your code runs in a sandbox. Install a missing language, then press Check again.")
                ToolchainCheck(app: app)
            }
        }
    }
}

/// Check again, saying it is looking and when it last looked. At the end of a Settings row, or first under Onboarding's list.
struct ToolchainCheck: View {
    let app: AppModel
    var buttonFirst = false

    var body: some View {
        HStack(spacing: 10) {
            if buttonFirst {
                button
                checkedAt
            } else {
                Spacer(minLength: 0)
                checkedAt
                button
            }
        }
    }

    private var button: some View {
        Button(app.isCheckingToolchains ? "Checking…" : "Check again") { Task { await app.detectToolchains() } }
            .disabled(app.isCheckingToolchains)
    }

    @ViewBuilder private var checkedAt: some View {
        if let checked = app.toolchainsCheckedAt, !app.isCheckingToolchains {
            Text(Self.checkedLine(checked))
                .font(.ui(12))
                .foregroundStyle(Palette.label3)
        }
    }
}

extension ToolchainCheck {
    static func checkedLine(_ date: Date) -> String { "Checked at \(date.formatted(date: .omitted, time: .shortened))" }
}

/// Installed version or the install command, per language; for one this Mac didn't answer about, that it is checking or couldn't.
struct ToolchainRows: View {
    let report: ToolchainReport
    var checking = false

    var body: some View {
        ForEach(report.rows) { row in
            LabeledContent {
                if let command = row.installCommand {
                    HStack(spacing: 6) {
                        Text(command)
                            .font(.callout.monospaced())
                            .textSelection(.enabled)
                        Button {
                            NSPasteboard.general.clearContents()
                            NSPasteboard.general.setString(command, forType: .string)
                        } label: {
                            Image(systemName: "doc.on.doc")
                        }
                        .buttonStyle(.borderless)
                        .help("Copy the command")
                        .accessibilityLabel("Copy the command")
                    }
                } else {
                    Text(row.unchecked && checking ? "Checking…" : row.detail).foregroundStyle(.secondary)
                }
            } label: {
                Label {
                    Text(row.language.displayName).foregroundStyle(row.isInstalled ? Color.primary : Color.secondary)
                } icon: {
                    Image(systemName: row.isInstalled ? "checkmark.circle.fill" : row.unchecked ? "questionmark.circle" : "xmark.circle")
                        .foregroundStyle(row.isInstalled ? Palette.positive : Color.secondary)
                }
            }
        }
    }
}
