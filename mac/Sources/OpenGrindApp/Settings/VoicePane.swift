import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Settings → Voice & turn-taking: the interviewer's voice (with a sample), cloned voices,
/// which recogniser transcribes your turns, turn-taking, and your words.
struct VoiceSettingsView: View {
    @Bindable var app: AppModel
    /// This pane's claim on Add a voice: Settings can be on screen in two windows at once.
    @State private var hostID = UUID()

    var body: some View {
        let downloads = app.speechDownloads
        Section {
            LabeledContent("Engine") {
                MenuPicker(title: "Engine", selection: $app.settings.voice.engine, options: VoiceEngine.allCases, name: \.displayName)
            }
            .onChange(of: app.settings.voice.engine) {
                app.settings.voice = VoiceCatalog.keepingVoice(app.settings.voice, clones: app.settings.clonedVoices)
            }
            LabeledContent("Voice") {
                VoiceDropdown(voice: $app.settings.voice, clones: app.settings.clonedVoices) {
                    app.presentAddVoice(host: hostID)
                }
            }
            LabeledContent("Interview speaking speed") {
                MenuPicker(title: "Interview speaking speed", selection: $app.settings.speakingSpeed, options: SpeakingSpeed.allCases, name: \.displayName)
            }
            LabeledContent {
                VoiceSampleButton(
                    player: app.voiceSample, voice: app.settings.voice, interviewer: app.settings.interview.interviewerName,
                    enabled: app.canPlayVoiceSample, disabledReason: "Not during an interview")
            } label: {
                Text("Sample")
                Text("“\(VoiceSamplePlayer.sentences(interviewer: app.settings.interview.interviewerName)[0].dropLast())…”")
            }
            VoiceSampleNotes(player: app.voiceSample, downloads: downloads, voice: app.settings.voice)
        } header: {
            Text("Interviewer voice")
        } footer: {
            Text("PocketTTS starts speaking soonest and can speak in your own voices. The speaking speed is for interviews; a lesson has its own speed control in the room.")
        }
        ClonedVoicesSection(app: app, hostID: hostID)
        RecognizerSection(app: app, downloads: downloads)
        Section {
            Slider(
                value: Binding(
                    get: { Double(TurnTakingSensitivity.allCases.firstIndex(of: app.settings.turnTaking) ?? 2) },
                    set: { app.settings.turnTaking = TurnTakingSensitivity.allCases[Int($0.rounded())] }),
                in: 0...Double(TurnTakingSensitivity.allCases.count - 1), step: 1
            ) {
                Text("Sensitivity")
            } minimumValueLabel: {
                Text("Patient")
            } maximumValueLabel: {
                Text("Snappy")
            }
        } header: {
            Text("Turn-taking")
        } footer: {
            Text("\(app.settings.turnTaking.displayName): \(app.settings.turnTaking.plainDescription)")
        }
        HearingSection(hearing: $app.settings.hearing, interviewer: app.settings.interview.interviewerName)
        Section {
            SpeechDictionaryEditor(words: $app.settings.recognition.dictionary)
        } header: {
            Text("Your words")
        } footer: {
            Text("Names, libraries or terms speech recognition gets wrong, one per line. The interviewer is told them, so it reads a near miss as the word you meant. \(app.settings.recognition.dictionary.count) of \(SpeechVocabulary.maximumDictionaryCount).")
        }
    }
}

// MARK: - Cloned voices

/// "Your voices": each cloned voice with Use, Rename and Delete, and Add a voice, whose sheet
/// this section presents.
private struct ClonedVoicesSection: View {
    @Bindable var app: AppModel
    let hostID: UUID
    @State private var renaming: ClonedVoice?
    @State private var newName = ""
    @State private var deleting: ClonedVoice?

    var body: some View {
        Section {
            ForEach(app.settings.clonedVoices) { voice in
                ClonedVoiceRow(
                    voice: voice, inUse: app.settings.voice.cloneID == voice.id,
                    clipExists: app.clonedVoiceFiles.clipExists(for: voice),
                    use: { app.settings.voice = .clone(voice.id) },
                    rename: {
                        newName = voice.name
                        renaming = voice
                    },
                    delete: { deleting = voice })
            }
            HStack {
                if app.settings.clonedVoices.isEmpty {
                    Text("None yet").font(.ui(12.5)).foregroundStyle(Palette.label3)
                }
                Spacer()
                Button {
                    app.presentAddVoice(host: hostID)
                } label: {
                    Label("Add a voice…", systemImage: "plus")
                }
                .disabled(app.addVoice != nil)
            }
            .sheet(item: sheet) { model in
                AddVoiceSheet(app: app, model: model)
            }
            .alert("Rename voice", isPresented: isRenaming) {
                TextField("Name", text: $newName)
                Button("Rename") {
                    if let renaming { app.renameClonedVoice(renaming.id, to: newName) }
                    renaming = nil
                }
                Button("Cancel", role: .cancel) { renaming = nil }
            }
            .alert(deleting.map { "Delete “\($0.name)”?" } ?? "Delete voice?", isPresented: isDeleting) {
                Button("Delete", role: .destructive) {
                    if let deleting { app.deleteClonedVoice(deleting.id) }
                    deleting = nil
                }
                Button("Cancel", role: .cancel) { deleting = nil }
            } message: {
                Text(deleting.map { app.settings.voice.cloneID == $0.id } == true
                     ? "Its recording is deleted from this Mac. The interviewer goes back to Alba, the default voice."
                     : "Its recording is deleted from this Mac.")
            }
        } header: {
            Text("Your voices")
        } footer: {
            Text("The interviewer can talk in a voice made from 5 to 10 seconds of someone speaking. It is made on this Mac and nothing is uploaded. Only use a voice you have permission to use.")
        }
    }

    /// The sheet shows in the pane that opened it (or any, when none claimed it).
    private var sheet: Binding<AddVoiceModel?> {
        Binding(
            get: { app.addVoice.flatMap { $0.host == nil || $0.host == hostID ? $0 : nil } },
            set: { model in
                if model == nil, app.addVoice != nil { app.closeAddVoice(saving: nil) }
            })
    }

    private var isRenaming: Binding<Bool> {
        Binding(get: { renaming != nil }, set: { if !$0 { renaming = nil } })
    }

    private var isDeleting: Binding<Bool> {
        Binding(get: { deleting != nil }, set: { if !$0 { deleting = nil } })
    }
}

private struct ClonedVoiceRow: View {
    let voice: ClonedVoice
    let inUse: Bool
    let clipExists: Bool
    let use: () -> Void
    let rename: () -> Void
    let delete: () -> Void

    var body: some View {
        HStack(spacing: 12) {
            Image(systemName: "waveform")
                .font(.ui(13, .semibold))
                .foregroundStyle(Palette.accentText)
                .frame(width: 30, height: 30)
                .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            VStack(alignment: .leading, spacing: 2) {
                HStack(spacing: 7) {
                    Text(voice.name)
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                    if inUse {
                        Text("In use")
                            .font(.ui(10, .semibold))
                            .foregroundStyle(Palette.accentText)
                            .padding(.horizontal, 7)
                            .frame(height: 18)
                            .background(Palette.accentTint, in: Capsule())
                    }
                }
                if clipExists {
                    middotted(details, color: Palette.label3)
                        .font(.ui(11.5))
                } else {
                    Text("Its recording is missing, so interviews use Alba instead. Delete it and add it again.")
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.warning)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            Spacer(minLength: 8)
            if !inUse, clipExists {
                Button("Use", action: use)
                    .buttonStyle(.opengrind(.secondary, .small))
                    .help("Make \(voice.name) the interviewer's voice")
            }
            IconButton(systemImage: "pencil", label: "Rename \(voice.name)", help: "Rename", size: 26, iconSize: 12, action: rename)
            IconButton(systemImage: "trash", label: "Delete \(voice.name)", help: "Delete", size: 26, iconSize: 12, action: delete)
        }
    }

    private var details: [String] {
        var parts = ["Cloned \(Ago.day(voice.created).lowercased())"]
        if let seconds = voice.seconds { parts.append("\(Format.clipLength(seconds)) of speech") }
        return parts
    }
}

// MARK: - Speech recognition

/// Which recogniser transcribes each finished turn: a row per choice with its download size
/// and state. The streaming model that gives live partials isn't a choice, so it shows only until it is downloaded.
private struct RecognizerSection: View {
    @Bindable var app: AppModel
    let downloads: SpeechDownloads

    var body: some View {
        let choice = downloads.expectedRecognizer(for: app.settings.recognition)
        Section {
            ForEach(TurnRecognizer.allCases) { recognizer in
                RecognizerRow(
                    recognizer: recognizer, downloads: downloads,
                    selected: app.settings.recognition.model == recognizer
                ) {
                    withAnimation(.easeOut(duration: 0.15)) { app.settings.recognition.model = recognizer }
                }
            }
            if let reason = choice.fallbackReason, downloads.apple != nil || choice.requested != .apple {
                Label {
                    Text(reason).fixedSize(horizontal: false, vertical: true)
                } icon: {
                    Image(systemName: "exclamationmark.triangle.fill").foregroundStyle(Palette.warning)
                }
                .font(.ui(12))
                .foregroundStyle(Palette.label2)
            }
        } header: {
            Text("Speech recognition")
        }
        .task { await downloads.refresh() }
        if !downloads.isDownloaded(.streamingASR) {
            Section("Live transcript") {
                LabeledContent("Your words as you speak") {
                    ModelDownloadControl(downloads: downloads, model: .streamingASR)
                        .fixedSize()
                }
            }
        }
    }
}

private struct RecognizerRow: View {
    let recognizer: TurnRecognizer
    let downloads: SpeechDownloads
    let selected: Bool
    let select: () -> Void
    @State private var hovering = false

    var body: some View {
        HStack(alignment: .center, spacing: 12) {
            Button(action: select) {
                HStack(alignment: .top, spacing: 11) {
                    RadioMark(selected: selected)
                        .padding(.top, 1)
                    VStack(alignment: .leading, spacing: 3) {
                        HStack(spacing: 7) {
                            Text(recognizer.displayName)
                                .font(.ui(13, .medium))
                                .foregroundStyle(Palette.label)
                            if recognizer == .recommended { RecommendedBadge() }
                        }
                        Text(recognizer.summary)
                            .font(.ui(11.5))
                            .foregroundStyle(recognizer == .apple ? Palette.warning : Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                    Spacer(minLength: 0)
                }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityElement(children: .combine)
            .accessibilityAddTraits(selected ? [.isSelected, .isButton] : .isButton)
            .help(selected ? "In use for new interviews" : "Use \(recognizer.displayName) for new interviews")
            RecognizerStatus(recognizer: recognizer, downloads: downloads)
        }
        .opacity(hovering && !selected ? 0.92 : 1)
    }
}

/// A recogniser's download state on the right of its row.
private struct RecognizerStatus: View {
    let recognizer: TurnRecognizer
    let downloads: SpeechDownloads

    var body: some View {
        Group {
            if let model = recognizer.model {
                ModelDownloadControl(downloads: downloads, model: model)
            } else {
                AppleStatus(downloads: downloads)
            }
        }
        .fixedSize()
    }
}

/// Apple's recogniser: macOS installs its model, so the state comes from the system.
private struct AppleStatus: View {
    let downloads: SpeechDownloads

    var body: some View {
        if let progress = downloads.appleProgress {
            HStack(spacing: 8) {
                ProgressView(value: progress).frame(width: 70)
                Text("\(Int(progress * 100))%").font(.mono(11)).foregroundStyle(Palette.label3)
            }
        } else {
            switch downloads.apple {
            case nil:
                ProgressView().controlSize(.mini)
            case .installed:
                Label("In macOS", systemImage: "checkmark")
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(Palette.label3)
            case .downloadable:
                Button("Install") { downloads.installApple() }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .help(downloads.appleProblem ?? "macOS downloads its speech model for US English")
            case .downloading:
                Text("macOS is installing it").font(.ui(11.5)).foregroundStyle(Palette.label3)
            case .unsupported:
                Text("Not on this Mac").font(.ui(11.5)).foregroundStyle(Palette.label3)
            }
        }
    }
}

/// A radio button's mark: a ring, filled with the accent and a white dot when selected.
private struct RadioMark: View {
    let selected: Bool

    var body: some View {
        ZStack {
            Circle()
                .fill(selected ? AnyShapeStyle(Palette.accentGradient) : AnyShapeStyle(Palette.sunken))
                .overlay(Circle().strokeBorder(selected ? .clear : Palette.line2, lineWidth: 1))
            if selected {
                Circle().fill(Palette.onAccent).frame(width: 6, height: 6)
            }
        }
        .frame(width: 16, height: 16)
        .animation(.spring(duration: 0.2, bounce: 0.3), value: selected)
    }
}

/// "RECOMMENDED": a small accent pill beside a name.
struct RecommendedBadge: View {
    var body: some View {
        Text("Recommended")
            .font(.ui(10, .semibold))
            .foregroundStyle(Palette.accentText)
            .padding(.horizontal, 7)
            .frame(height: 18)
            .background(Palette.accentTint, in: Capsule())
    }
}

// MARK: - Your words

/// The user's dictionary as text, one word or phrase per line (commas work too). The text is
/// kept as typed; the cleaned list (`SpeechVocabulary.parseDictionary`) is what's saved.
private struct SpeechDictionaryEditor: View {
    @Binding var words: [String]
    @State private var text = ""
    @State private var loaded = false

    var body: some View {
        TextEditor(text: $text)
            .font(.body)
            .frame(minHeight: 72, maxHeight: 140)
            .overlay(alignment: .topLeading) {
                if text.isEmpty {
                    Text("Dijkstra\nfunctools\nyour name")
                        .font(.body)
                        .foregroundStyle(.tertiary)
                        .padding(.leading, 5)
                        .allowsHitTesting(false)
                }
            }
            .accessibilityLabel("Your words, one per line")
            .onChange(of: text) {
                let parsed = SpeechVocabulary.parseDictionary(text)
                if parsed != words { words = parsed }
            }
        .onAppear {
            guard !loaded else { return }
            loaded = true
            text = words.joined(separator: "\n")
        }
    }
}
