import OpenGrindCore
import SwiftUI

/// The interviewer's panel dragged down to a thin strip: time left, the orb and the caption,
/// which is what matters while coding. The transcript is a drag (or ⌘T on the full panel) away.
struct SamStrip: View {
    let model: InterviewModel

    var body: some View {
        VStack(spacing: 0) {
            Text(model.clockText ?? LearnStage(model.snapshot.phase).title)
                .font(model.clockText == nil ? .ui(13, .semibold) : .mono(14, .medium))
                .foregroundStyle(ClockView.color(model.clockTone))
                .contentTransition(.numericText(countsDown: !model.isLearn))
                .padding(.top, 18)
            SamOrb(mood: SamOrb.Mood(model.snapshot.interviewer, candidateSpeaking: model.snapshot.candidateSpeaking),
                   size: 56, level: model.microphoneLevel, voice: model.voiceLevel)
                .padding(.top, 22)
            Text(model.setup.interviewerName)
                .font(.ui(12, .semibold))
                .foregroundStyle(Palette.label)
                .padding(.top, 14)
            Text(InterviewerTile.describe(SamOrb.Mood(model.snapshot.interviewer, candidateSpeaking: model.snapshot.candidateSpeaking)))
                .font(.ui(10.5, .semibold))
                .foregroundStyle(Palette.accentText)
                .padding(.top, 2)
            if model.captionsShown, let line = model.caption {
                // The whole line, scrolling with it once it's taller than the strip has room for.
                FollowingCaption(
                    text: line.text, font: .ui(12.5, .medium), lineSpacing: 3, maxHeight: nil,
                    finished: model.snapshot.interviewer != .speaking, heard: model.snapshot.heardOfLine)
                    .padding(.horizontal, 10)
                    .padding(.top, 16)
                    .transition(.opacity)
                    .accessibilityLabel("Caption: \(line.text)")
            } else {
                Spacer(minLength: 0)
            }
        }
        .frame(maxWidth: .infinity)
        .animation(.easeInOut(duration: 0.2), value: model.caption?.id)
        .help("Drag the divider to the left to bring back the transcript")
    }
}
