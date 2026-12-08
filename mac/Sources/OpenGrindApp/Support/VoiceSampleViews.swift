import OpenGrindAudio
import OpenGrindSession
import SwiftUI

/// "▶ Play sample" → "Loading voice…" → "■ Stop": the interviewer's opening line in `voice`.
/// Stops by itself when its voice changes or it goes off screen.
struct VoiceSampleButton: View {
    let player: VoiceSamplePlayer
    let voice: VoiceSettings
    let interviewer: String
    var enabled = true
    /// Why it is disabled, for the tooltip.
    var disabledReason: String?

    var body: some View {
        let phase = player.phase(for: voice)
        Button {
            player.toggle(voice, interviewer: interviewer)
        } label: {
            HStack(spacing: 6) {
                switch phase {
                case .idle:
                    Image(systemName: "play.fill").font(.ui(9.5, .bold))
                    Text("Play sample")
                case .loading:
                    ProgressView().controlSize(.mini)
                    Text("Loading voice…")
                case .playing:
                    Image(systemName: "speaker.wave.2.fill")
                        .font(.ui(11, .semibold))
                        .symbolEffect(.variableColor.iterative, isActive: true)
                        .foregroundStyle(Palette.accentText)
                    Text("Stop")
                }
            }
            .frame(minWidth: 108)
            .contentTransition(.opacity)
        }
        .buttonStyle(.opengrind(.secondary, .small))
        .disabled(!enabled)
        .help(enabled ? help(phase) : disabledReason ?? "")
        .accessibilityLabel(phase == .idle ? "Play a sample of the interviewer's voice" : "Stop the sample")
        .onChange(of: voice) { old, _ in
            if player.isBusy(with: old) { player.stop() }
        }
        .onChange(of: enabled) { _, enabled in
            if !enabled, player.isBusy(with: voice) { player.stop() }
        }
        .onDisappear {
            if player.isBusy(with: voice) { player.stop() }
        }
    }

    private func help(_ phase: VoicePhase) -> String {
        switch phase {
        case .idle: "Hear how \(interviewer.isEmpty ? "the interviewer" : interviewer) opens an interview in this voice"
        case .loading: "Loading the voice; press to cancel"
        case .playing: "Stop the sample"
        }
    }

    typealias VoicePhase = VoiceSamplePlayer.Phase
}

/// What to know about a voice before trusting its sample: its model isn't downloaded (with a
/// Download button), the latest sample fell back or failed, the demo's silence.
struct VoiceSampleNotes: View {
    let player: VoiceSamplePlayer
    let downloads: SpeechDownloads?
    let voice: VoiceSettings
    /// False where the same download is offered elsewhere on screen: the note stays, its button goes.
    var offersDownload = true

    private var missingModel: ModelManager.Model? {
        guard let downloads, let model = SpeechStack.ttsModel(for: voice.engine), !downloads.isDownloaded(model) else { return nil }
        return model
    }

    var body: some View {
        let note = player.note(for: voice)
        let notice = player.isBusy(with: voice) ? player.notice : nil
        if missingModel != nil || note != nil || notice != nil {
            VStack(alignment: .leading, spacing: 6) {
                if let model = missingModel, let downloads {
                    HStack(alignment: .firstTextBaseline, spacing: 10) {
                        Text("\(voice.engine.displayName) isn't downloaded yet; samples use the built-in system voice, which sounds flat and robotic, until it is.")
                            .fixedSize(horizontal: false, vertical: true)
                        Spacer(minLength: 4)
                        if offersDownload { ModelDownloadControl(downloads: downloads, model: model) }
                    }
                } else if let note {
                    Text(note).fixedSize(horizontal: false, vertical: true)
                }
                if let notice { Text(notice) }
            }
            .font(.ui(11.5))
            .foregroundStyle(Palette.label3)
        }
    }
}

/// A model's download: a Download button with the size, its progress, or why it failed.
struct ModelDownloadControl: View {
    let downloads: SpeechDownloads
    let model: ModelManager.Model

    var body: some View {
        switch downloads.status(of: model) {
        case .downloading(let progress):
            HStack(spacing: 8) {
                if let progress {
                    ProgressView(value: progress).frame(width: 70)
                    Text("\(Int(progress * 100))%").font(.mono(11)).foregroundStyle(Palette.label3)
                } else {
                    ProgressView().controlSize(.mini)
                    Text("Downloading…").font(.ui(11.5)).foregroundStyle(Palette.label3)
                }
            }
        case .loading:
            HStack(spacing: 6) {
                ProgressView().controlSize(.mini)
                Text("Preparing…").font(.ui(11.5)).foregroundStyle(Palette.label3)
            }
        case .failed(let message) where !downloads.isDownloaded(model):
            Button("Retry") { downloads.download(model) }
                .buttonStyle(.opengrind(.secondary, .small))
                .help("The download failed: \(message)")
        default:
            if downloads.isDownloaded(model) {
                Label("Downloaded", systemImage: "checkmark")
                    .labelStyle(.titleAndIcon)
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(Palette.label3)
            } else {
                Button("Download · \(SpeechDownloads.size(of: model))") { downloads.download(model) }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .fixedSize()
            }
        }
    }
}
