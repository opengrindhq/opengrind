import OpenGrindAudio
import OpenGrindSession
import SwiftUI
import UniformTypeIdentifiers

/// Add a voice: record or upload a clip, name it, clone it, hear a sample, save.
struct AddVoiceSheet: View {
    let app: AppModel
    @Bindable var model: AddVoiceModel

    var body: some View {
        VStack(spacing: 0) {
            VStack(alignment: .leading, spacing: 4) {
                Text("Add a voice")
                    .display(24, .bold)
                    .foregroundStyle(Palette.label)
                Text("The interviewer can speak in a voice cloned from 5 to 10 seconds of clear speech. PocketTTS makes it on this Mac; nothing is uploaded.")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .padding(.horizontal, 32)
            .padding(.top, 26)
            .padding(.bottom, 16)

            Group {
                switch model.stage {
                case .choosing:
                    ChoosingView(model: model)
                case .cloning(let step):
                    CloningView(step: step, name: model.trimmedName)
                case .preview(let voice):
                    PreviewView(app: app, voice: voice) { Task { await model.back() } }
                case .failed(let message):
                    FailedView(message: message) { Task { await model.back() } }
                }
            }
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)

            Hairline()
            footer
        }
        .background(Palette.panel)
        .frame(width: 620, height: 680)
        .onDisappear {
            // Closed any way but Save: let go of the microphone and of a voice made but not kept.
            Task { await model.cancel() }
        }
    }

    private var footer: some View {
        HStack(spacing: 10) {
            Label("Only use a voice you have permission to use.", systemImage: "hand.raised")
                .font(.ui(12))
                .foregroundStyle(Palette.label2)
            Spacer()
            Button("Cancel") {
                Task { await model.cancel() }
                app.closeAddVoice(saving: nil)
            }
            .buttonStyle(.secondary)
            .keyboardShortcut(.cancelAction)
            switch model.stage {
            case .preview:
                Button("Save voice") { app.closeAddVoice(saving: model.finish()) }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.defaultAction)
            case .cloning:
                Button("Cloning…") {}
                    .buttonStyle(.primary)
                    .disabled(true)
            default:
                Button("Clone voice") { Task { await model.clone() } }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.defaultAction)
                    .disabled(!model.canClone)
            }
        }
        .padding(.horizontal, 20)
        .padding(.vertical, 14)
        .background(Palette.sunken)
    }
}

// MARK: - Choosing a clip

private struct ChoosingView: View {
    @Bindable var model: AddVoiceModel

    var body: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 16) {
                ChoiceTrack(options: AddVoiceModel.Source.allCases, selection: $model.source, title: \.title)
                SheetCard {
                    switch model.source {
                    case .record: RecordPane(model: model, recorder: model.recorder)
                    case .upload: UploadPane(model: model)
                    }
                }
                Label {
                    Text("Best: one speaker in a quiet room, at a steady, natural pace, 5 to 10 seconds. No music, no echo, no other voices.")
                        .fixedSize(horizontal: false, vertical: true)
                } icon: {
                    Image(systemName: "lightbulb")
                }
                .font(.ui(12))
                .foregroundStyle(Palette.label3)
                SheetCard {
                    HStack(spacing: 16) {
                        Text("Name")
                            .font(.ui(13, .medium))
                            .foregroundStyle(Palette.label)
                        Spacer(minLength: 16)
                        PromptedField("Name", text: $model.name, prompt: "Name")
                            .labelsHidden()
                            .frame(width: 260)
                    }
                }
            }
            .padding(.horizontal, 32)
            .padding(.bottom, 20)
        }
    }
}

/// Read the script aloud: Record → level and countdown → the take, to play or redo.
private struct RecordPane: View {
    let model: AddVoiceModel
    let recorder: VoiceRecorder

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            SectionLabel("Read this aloud")
            Text(AddVoiceModel.script)
                .font(.ui(15))
                .foregroundStyle(Palette.label)
                .lineSpacing(4)
                .fixedSize(horizontal: false, vertical: true)
                .textSelection(.enabled)
            Hairline()
            controls
                .frame(minHeight: 34)
            if recorder.phase == .recording || recorder.recording != nil {
                ProgressBar(fraction: recorder.elapsed / recorder.limit, tint: recorder.phase == .recording ? Palette.end : Palette.accent)
            }
            if let problem = recorder.problem {
                ProblemLine(text: problem)
            }
        }
    }

    @ViewBuilder private var controls: some View {
        HStack(spacing: 12) {
            switch recorder.phase {
            case .idle:
                Button { Task { await recorder.record() } } label: {
                    Label("Record", systemImage: "record.circle")
                }
                .buttonStyle(.primary)
                Text("Up to 10 seconds; it stops by itself. The microphone is on only while recording.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
            case .asking:
                ProgressView().controlSize(.small)
                Text("Asking for the microphone…")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
            case .recording:
                RecordingDot()
                Text("Recording")
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                LevelMeterBars(level: recorder.level, color: Palette.accentText)
                Spacer(minLength: 8)
                Text("\(Int(recorder.remaining.rounded(.up))) s left")
                    .font(.mono(12))
                    .foregroundStyle(Palette.label2)
                    .contentTransition(.numericText(countsDown: true))
                Button("Stop") { recorder.stop() }
                    .buttonStyle(.opengrind(.secondary, .small))
            case .recorded, .failed:
                if recorder.recording != nil {
                    PlayButton(isPlaying: model.playing == .record) { model.togglePlayback() }
                    Text(String(format: "%.1f s recorded", recorder.elapsed))
                        .font(.mono(12))
                        .foregroundStyle(Palette.label2)
                    if recorder.isUsable {
                        Image(systemName: "checkmark.circle.fill").foregroundStyle(Palette.positive)
                    }
                }
                Spacer(minLength: 8)
                Button {
                    model.stopPlayback()
                    Task { await recorder.record() }
                } label: {
                    Label(recorder.recording == nil ? "Try again" : "Record again", systemImage: "arrow.counterclockwise")
                }
                .buttonStyle(.opengrind(.secondary, .small))
            }
        }
    }
}

/// Drop or choose a file; a long one gets a 10 s window to pick, with its waveform.
private struct UploadPane: View {
    @Bindable var model: AddVoiceModel
    @State private var choosing = false
    @State private var targeted = false

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            if let upload = model.upload {
                chosen(upload)
            } else {
                dropZone
            }
            if let problem = model.clipProblem {
                ProblemLine(text: problem)
            }
        }
        .dropDestination(for: URL.self) { urls, _ in
            guard let url = urls.first else { return false }
            Task { await model.choose(url) }
            return true
        } isTargeted: { targeted = $0 }
        .fileImporter(isPresented: $choosing, allowedContentTypes: AddVoiceModel.fileTypes) { result in
            if case .success(let url) = result { Task { await model.choose(url) } }
        }
    }

    private var dropZone: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        return VStack(spacing: 10) {
            if model.isReadingFile {
                ProgressView().controlSize(.small)
                Text("Reading the file…").font(.ui(12.5)).foregroundStyle(Palette.label2)
            } else {
                Image(systemName: "waveform.badge.plus")
                    .font(.ui(26))
                    .foregroundStyle(targeted ? Palette.accentText : Palette.label3)
                Text("Drop a recording here")
                    .font(.ui(14, .medium))
                    .foregroundStyle(Palette.label)
                Text("WAV, M4A, MP3 or AIFF")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                Button("Choose file…") { choosing = true }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .padding(.top, 2)
            }
        }
        .frame(maxWidth: .infinity, minHeight: 170)
        .background(targeted ? Palette.accentTint : Palette.sunken, in: shape)
        .overlay(shape.strokeBorder(targeted ? Palette.accent : Palette.line2, style: StrokeStyle(lineWidth: 1.2, dash: [5, 4])))
    }

    @ViewBuilder private func chosen(_ upload: AddVoiceModel.Upload) -> some View {
        HStack(spacing: 10) {
            Image(systemName: "doc.richtext")
                .foregroundStyle(Palette.label2)
            Text(upload.fileName)
                .font(.ui(13, .medium))
                .foregroundStyle(Palette.label)
                .lineLimit(1)
                .truncationMode(.middle)
            Text(Format.clipLength(upload.duration))
                .font(.mono(12))
                .foregroundStyle(Palette.label3)
            Spacer(minLength: 8)
            Button("Choose another…") { choosing = true }
                .buttonStyle(.opengrind(.ghost, .small))
            Button {
                model.clearUpload()
            } label: {
                Image(systemName: "xmark")
            }
            .buttonStyle(.opengrind(.ghost, .small))
            .help("Remove the file")
        }
        let window = model.window ?? 0...upload.duration
        ClipWaveform(peaks: upload.peaks, duration: upload.duration, window: window)
            .frame(height: 64)
        if upload.isLong {
            Text("The voice encoder hears 10 seconds at most, so pick the clearest 10: one voice speaking, no music or applause.")
                .font(.ui(12))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
            HStack(spacing: 12) {
                Text("Start")
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(Palette.label)
                Slider(value: $model.start, in: 0...VoiceClip.latestStart(duration: upload.duration))
                    .tint(Palette.accent)
                Text(String(format: "%.1f–%.1f s", window.lowerBound, window.upperBound))
                    .font(.mono(12))
                    .foregroundStyle(Palette.label2)
                    .frame(width: 92, alignment: .trailing)
            }
        }
        HStack(spacing: 10) {
            PlayButton(isPlaying: model.playing == .upload, title: upload.isLong ? "Preview these 10 s" : "Play") { model.togglePlayback() }
            if model.clipProblem == nil {
                Image(systemName: "checkmark.circle.fill").foregroundStyle(Palette.positive)
                Text("Ready to clone")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
            }
        }
    }
}

// MARK: - Cloning, preview, failure

private struct CloningView: View {
    let step: VoiceCloneStep
    let name: String

    var body: some View {
        VStack(spacing: 14) {
            Spacer(minLength: 40)
            switch step {
            case .downloadingEncoder(let fraction):
                if let fraction {
                    ProgressBar(fraction: fraction, tint: Palette.accent).frame(width: 280)
                } else {
                    ProgressView().controlSize(.regular)
                }
                Text("Downloading the voice encoder")
                    .font(.ui(15, .semibold))
                    .foregroundStyle(Palette.label)
                Text("\(SpeechDownloads.size(of: .voiceEncoder)), once. Later voices skip this.\(fraction.map { "  \(Int($0 * 100))%" } ?? "")")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
            case .encoding:
                ProgressView().controlSize(.regular)
                Text("Making “\(name)”")
                    .font(.ui(15, .semibold))
                    .foregroundStyle(Palette.label)
                Text("PocketTTS listens to the clip and warms the new voice up: a few seconds.")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
            }
            Spacer(minLength: 40)
        }
        .frame(maxWidth: .infinity)
        .padding(.horizontal, 32)
    }
}

private struct PreviewView: View {
    let app: AppModel
    let voice: ClonedVoice
    let back: () -> Void

    var body: some View {
        let settings = VoiceSettings.clone(voice.id)
        VStack(alignment: .leading, spacing: 16) {
            SheetCard {
                VStack(alignment: .leading, spacing: 14) {
                    HStack(spacing: 10) {
                        Image(systemName: "checkmark.seal.fill")
                            .font(.ui(18))
                            .foregroundStyle(Palette.positive)
                        VStack(alignment: .leading, spacing: 2) {
                            Text("“\(voice.name)” is ready")
                                .font(.ui(15, .semibold))
                                .foregroundStyle(Palette.label)
                            Text(String(format: "Cloned from %.1f s of speech. Hear how the interviewer opens in it before you save.", voice.seconds ?? 0))
                                .font(.ui(12))
                                .foregroundStyle(Palette.label2)
                                .fixedSize(horizontal: false, vertical: true)
                        }
                    }
                    HStack(spacing: 12) {
                        VoiceSampleButton(
                            player: app.voiceSample, voice: settings, interviewer: app.settings.interview.interviewerName,
                            enabled: app.canPlayVoiceSample, disabledReason: "Not during an interview")
                        Text("“\(VoiceSamplePlayer.sentences(interviewer: app.settings.interview.interviewerName)[0])”")
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                    }
                    VoiceSampleNotes(player: app.voiceSample, downloads: nil, voice: settings)
                }
            }
            HStack(spacing: 10) {
                Text("Not quite right? A cleaner take or another 10 seconds often helps.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                Spacer()
                Button("Back", action: back)
                    .buttonStyle(.opengrind(.secondary, .small))
            }
            Text("Saving makes it the interviewer's voice. Change it any time in Settings → Voice or on the setup screen.")
                .font(.ui(12))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
        }
        .padding(.horizontal, 32)
    }
}

private struct FailedView: View {
    let message: String
    let back: () -> Void

    var body: some View {
        SheetCard {
            VStack(alignment: .leading, spacing: 12) {
                ProblemLine(text: message)
                    .textSelection(.enabled)
                Button("Back", action: back)
                    .buttonStyle(.opengrind(.secondary, .small))
            }
        }
        .padding(.horizontal, 32)
    }
}

// MARK: - Pieces

/// A card as Settings draws its sections.
private struct SheetCard<Content: View>: View {
    @ViewBuilder var content: Content

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 12, style: .continuous)
        content
            .frame(maxWidth: .infinity, alignment: .leading)
            .padding(16)
            .background(Palette.card, in: shape)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
            .shadow(color: Palette.panelShadow.opacity(0.5), radius: 2, y: 1)
    }
}

private struct ProblemLine: View {
    let text: String

    var body: some View {
        Label {
            Text(text).fixedSize(horizontal: false, vertical: true)
        } icon: {
            Image(systemName: "exclamationmark.triangle.fill")
        }
        .font(.ui(12.5))
        .foregroundStyle(Palette.negative)
    }
}

private struct PlayButton: View {
    let isPlaying: Bool
    var title = "Play"
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Label(isPlaying ? "Stop" : title, systemImage: isPlaying ? "stop.fill" : "play.fill")
        }
        .buttonStyle(.opengrind(.secondary, .small))
    }
}

/// A thin bar, filled to `fraction`.
private struct ProgressBar: View {
    let fraction: Double
    let tint: Color

    var body: some View {
        GeometryReader { geometry in
            ZStack(alignment: .leading) {
                Capsule().fill(Palette.fillStrong)
                Capsule().fill(tint).frame(width: geometry.size.width * min(1, max(0, fraction)))
            }
        }
        .frame(height: 4)
        .animation(.linear(duration: 0.1), value: fraction)
    }
}

/// The red dot of a recording, breathing.
private struct RecordingDot: View {
    @State private var dim = false

    var body: some View {
        Circle()
            .fill(Palette.end)
            .frame(width: 9, height: 9)
            .opacity(dim ? 0.35 : 1)
            .onAppear {
                withAnimation(.easeInOut(duration: 0.7).repeatForever()) { dim = true }
            }
    }
}

/// A clip's loudness as bars, the part in `window` (seconds) in the accent and the rest faint.
struct ClipWaveform: View {
    /// `peaks(_:bars:)` of the clip.
    let peaks: [Float]
    let duration: Double
    let window: ClosedRange<Double>

    /// Each bar's loudest sample, scaled so the loudest bar is 1.
    nonisolated static func peaks(_ samples: [Float], bars: Int = 120) -> [Float] {
        guard !samples.isEmpty, bars > 0 else { return [] }
        let size = max(1, samples.count / bars)
        var peaks: [Float] = []
        var index = 0
        while index < samples.count, peaks.count < bars {
            let end = min(samples.count, index + size)
            var peak: Float = 0
            for i in index..<end { peak = max(peak, abs(samples[i])) }
            peaks.append(peak)
            index = end
        }
        let loudest = peaks.max() ?? 0
        return loudest > 0 ? peaks.map { $0 / loudest } : peaks
    }

    var body: some View {
        // The drawing reads the accent outside this body; reading the theme here makes it follow a change.
        let _ = ColorTheme.current
        Canvas { context, size in
            guard !peaks.isEmpty, duration > 0 else { return }
            let step = size.width / CGFloat(peaks.count)
            let barWidth = max(1.5, step * 0.6)
            for (index, peak) in peaks.enumerated() {
                let time = (Double(index) + 0.5) / Double(peaks.count) * duration
                let height = max(2, CGFloat(peak) * size.height)
                let rect = CGRect(x: CGFloat(index) * step + (step - barWidth) / 2, y: (size.height - height) / 2, width: barWidth, height: height)
                let inside = window.contains(time)
                context.fill(Path(roundedRect: rect, cornerRadius: barWidth / 2), with: .color(inside ? Palette.accent : Palette.glyph3))
            }
        }
        .background(alignment: .leading) {
            GeometryReader { geometry in
                let x = geometry.size.width * CGFloat(window.lowerBound / max(duration, 0.001))
                let width = geometry.size.width * CGFloat((window.upperBound - window.lowerBound) / max(duration, 0.001))
                RoundedRectangle(cornerRadius: 6, style: .continuous)
                    .fill(Palette.accentTint)
                    .frame(width: width)
                    .offset(x: x)
            }
        }
        .accessibilityLabel(String(format: "Waveform; %.1f to %.1f seconds chosen", window.lowerBound, window.upperBound))
    }
}
