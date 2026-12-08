import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Ask Sam's start sheet, over the practice room each time: how to talk, the last choice picked; what that mode
/// still needs, each with its fix in place; the plan's estimate for help. The rows, Start and the Connecting card are Learn's own
/// (`StartArea`), driven by a `SetupModel` made for help, so a missing key or plan shows the same rows and sheets.
struct HelpStartSheet: View {
    @Bindable var model: SetupModel
    @Bindable var app: AppModel

    var body: some View {
        // Read here so every key, download and setting it depends on is observed.
        let readiness = app.sessionReadiness(kind: .help, mode: model.mode, voice: model.voice, speaksWithTeacher: true)
        VStack(alignment: .leading, spacing: 0) {
            SheetHeader(title: "Get help", subtitle: model.helpSubtitle) {
                Button("Cancel") { Task { await app.closeHelpStart() } }
                    .buttonStyle(.secondary)
                    .keyboardShortcut(.cancelAction)
                    .disabled(model.isBusy)
            }
            Hairline()
            VStack(alignment: .leading, spacing: 22) {
                VStack(alignment: .leading, spacing: 0) {
                    ChoiceRow("How to talk", alignment: .top) {
                        // Talk and listen, type and listen, type and read, and talk and read: help's alone.
                        ModeTiles(options: model.offeredModes, available: model.availableModes, needsDownload: needsDownload,
                                  selection: $model.mode, interviewer: model.interviewerName)
                    }
                }
                .disabled(model.isBusy)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                StartArea(model: model, app: app, readiness: readiness)
            }
            .padding(22)
        }
        .frame(width: 640, alignment: .leading)
        .background(Palette.panel)
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.mode)
        .onChange(of: readiness) { old, new in
            Task { await model.readinessChanged(from: old, to: new) }
        }
    }

    private var needsDownload: Set<IOMode> {
        guard !app.options.demo else { return [] }
        return Set([IOMode.voice, .textInVoiceOut, .voiceInTextOut].filter { !(app.missingVoiceModelsIfKnown(mode: $0, voice: model.voice) ?? []).isEmpty })
    }
}
