import AppKit
import OpenGrindData
import OpenGrindSession
import SwiftUI

/// Shown after three launches in a row stopped before the first screen (rule 7). It opens no database and loads
/// nothing, so a broken catalog or progress file can't keep it from appearing.
struct RecoveryView: View {
    let app: AppModel
    @State private var sendState = SendState.idle

    enum SendState: Equatable { case idle, sending, sent, failed(String) }

    var body: some View {
        BlockCard(eyebrow: "OpenGrind recovery", title: "OpenGrind couldn't start") {
            Text("It stopped three times in a row while starting, so it hasn't opened your data. Nothing was changed or deleted. Updating usually fixes it.")
                .blockText()
            FactSheet(rows: [("Version", StartUp.appVersion), ("Stopped at", step)])
        } actions: {
            Button("Update") { app.updater.checkNow() }
                .buttonStyle(OpenGrindButtonStyle(kind: .primary, size: .medium))
                .disabled(!app.updater.canUpdate)
            Button(sendTitle) { send() }
                .buttonStyle(OpenGrindButtonStyle(kind: .secondary, size: .medium))
                .disabled(sendState == .sending || sendState == .sent)
            Button("Try again") { tryAgain() }
                .buttonStyle(OpenGrindButtonStyle(kind: .ghost, size: .medium))
        } footnote: {
            VStack(alignment: .leading, spacing: 4) {
                if !app.updater.canUpdate {
                    Text("Updates arrive with the first release.")
                }
                Text(sendCaption)
                    .foregroundStyle(sendFailed ? Palette.negative : Palette.label3)
                    .animation(.easeOut(duration: 0.2), value: sendState)
            }
        }
    }

    private var step: String { app.previousLaunchStep.isEmpty ? "unknown" : app.previousLaunchStep }

    private var sendTitle: String {
        switch sendState {
        case .sending: "Sending…"
        case .sent: "Sent"
        default: "Send report"
        }
    }

    private var sendFailed: Bool { if case .failed = sendState { true } else { false } }

    private var sendCaption: String {
        switch sendState {
        case .sent: "Thank you. That's all that was sent."
        case .failed(let why): "The report didn't go through: \(why)"
        default: "Send report sends the version of OpenGrind and the step it stopped at (\(step)). Nothing else."
        }
    }

    private func send() {
        sendState = .sending
        let report = RecoveryReport(apiBase: app.recoveryAPIBase, version: StartUp.appVersion, session: app.communitySession)
        let step = step
        Task {
            do {
                try await report.send(step: step)
                sendState = .sent
            } catch {
                sendState = .failed(error.localizedDescription)
            }
        }
    }

    /// Forgets the crashes and starts the app again.
    private func tryAgain() {
        app.launchGuard?.reachedFirstScreen()
        let path = Bundle.main.bundlePath
        if path.hasSuffix(".app") {
            let task = Process()
            task.executableURL = URL(fileURLWithPath: "/usr/bin/open")
            task.arguments = ["-n", path]
            try? task.run()
        }
        NSApp.terminate(nil)
    }
}
