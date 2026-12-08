import SwiftUI

/// The voice download at the foot of the sidebar, above the update status: its percentage and a
/// thin bar while it runs, "Voice ready" for a few seconds when it lands, "Voice download
/// stopped" and Retry when it fails, with why in the tooltip. Each fits on one line at the
/// sidebar's narrowest: the sidebar measures the longest (`widest`) while the line shows. The sidebar shows it only while there is something to say
/// (`SpeechDownloads.voice` isn't `idle`). A click opens Settings → Voice, where each model shows
/// on its own.
struct VoiceDownloadLine: View {
    let downloads: SpeechDownloads
    let openSettings: () -> Void

    var body: some View {
        Group {
            switch downloads.voice {
            case .idle:
                EmptyView()
            case .downloading(let progress):
                Button(action: openSettings) {
                    VStack(alignment: .leading, spacing: 5) {
                        Self.label("Voice download \(progress.percentText)", symbol: "arrow.down.circle", color: Palette.label3)
                        FillBar(value: progress.fraction, height: 3)
                            .padding(.leading, 18)
                            .padding(.trailing, 4)
                    }
                    .contentShape(Rectangle())
                }
                .buttonStyle(HoverLift())
                .help("Downloading \(progress.bytesText). Open Settings → Voice.")
                .accessibilityLabel("Voice download, \(progress.percentText), \(progress.bytesText)")
            case .finished:
                Button(action: openSettings) {
                    Self.label("Voice ready", symbol: "checkmark.circle.fill", color: Palette.positive)
                        .contentShape(Rectangle())
                }
                .buttonStyle(HoverLift())
                .help("The voice models are on this Mac. Open Settings → Voice.")
            case .failed(let problem):
                HStack(spacing: 6) {
                    Button(action: openSettings) {
                        Self.label(Self.stoppedText, symbol: "exclamationmark.triangle.fill", color: Palette.warning)
                            .contentShape(Rectangle())
                    }
                    .buttonStyle(HoverLift())
                    .help(problem.detail.isEmpty ? problem.message : "\(problem.message)\n\(problem.detail)")
                    .accessibilityLabel("\(Self.stoppedText). \(problem.message)")
                    Spacer(minLength: 4)
                    Self.retry { downloads.retryVoice() }
                        .accessibilityHint("Tries the voice download again")
                }
            }
        }
        .padding(.horizontal, 2)
        .padding(.top, 10)
        .animation(.easeOut(duration: 0.2), value: downloads.voice)
    }

    private static let stoppedText = "Voice download stopped"

    /// The longest line it shows, for the sidebar to measure (its narrowest width fits it).
    static var widest: some View {
        HStack(spacing: 6) {
            label(stoppedText, symbol: "exclamationmark.triangle.fill", color: Palette.warning)
            Spacer(minLength: 4)
            retry {}
        }
        .padding(.horizontal, 2)
    }

    private static func retry(_ action: @escaping () -> Void) -> some View {
        Button("Retry", action: action)
            .buttonStyle(.plain)
            .font(.ui(11.5, .semibold))
            .foregroundStyle(Palette.accentText)
            .fixedSize()
    }

    private static func label(_ text: String, symbol: String, color: Color) -> some View {
        HStack(spacing: 6) {
            Image(systemName: symbol)
                .font(.ui(11, .semibold))
                .foregroundStyle(color)
                .frame(width: 12)
            Text(text)
                .font(.ui(11.5, .medium))
                .foregroundStyle(Palette.label3)
                .lineLimit(1)
                .truncationMode(.tail)
        }
        .padding(.vertical, 2)
    }
}
