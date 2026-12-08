import OpenGrindSession
import SwiftUI

/// The line under a question's summary: where a flag not sent yet stands, or what came of one.
/// Nothing here depends on hovering. Both question pages use it.
struct QuestionFlagLine: View {
    let app: AppModel
    let subject: QuestionFlagSubject

    var body: some View {
        let state = app.flagState(of: subject)
        // While a flush is going, "when it can be reached" isn't known yet.
        if let line = state.line, !(state == .unsent(.unreachable) && app.isSendingFlags) {
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Image(systemName: state.isNotSent ? "exclamationmark.circle" : "info.circle")
                    .foregroundStyle(state.isNotSent ? Palette.warning : Palette.label3)
                Text(line)
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
                if state == .unsent(.signedOut) {
                    Button("Sign in") { app.requestSignIn("to send your flag") }
                        .buttonStyle(.opengrind(.secondary, .small))
                }
                if case .refused(_, let clientID) = state {
                    Button("Discard") { app.discardFlag(clientID) }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .help("Delete this flag and what you wrote")
                }
            }
            .font(.ui(12))
            .padding(.top, 2)
        }
    }
}

/// Flag, Not sent or Flagged, in a page's top row. Flagged does nothing: the line under the
/// summary says when something comes of it.
struct QuestionFlagButton: View {
    let app: AppModel
    let subject: QuestionFlagSubject
    /// Told when the sheet opens and closes, for a page whose bare keys must leave its text alone.
    var presented: ((Bool) -> Void)?
    /// At the end of a row on the page's column: the words stop on it. A bordered Not sent keeps its edge there instead.
    var flush: Edge.Set = []
    @State private var isPresented = false

    var body: some View {
        let state = app.flagState(of: subject)
        Group {
            if state == .open {
                label(state)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.label3)
                    .padding(.horizontal, 9)
                    .frame(height: 26)
                    .padding(flush, -OpenGrindButtonStyle.Size.small.inset)
                    .help(QuestionFlagState.openHelp)
                    .accessibilityElement(children: .combine)
            } else {
                Button { isPresented = true } label: { label(state) }
                    .buttonStyle(.opengrind(state.isNotSent ? .secondary : .ghost, .small, flush: state.isNotSent ? Edge.Set() : flush))
                    .help(state.isNotSent ? "Change it, send it or discard it" : "Say this question is wrong")
            }
        }
        // The tour opens the sheet; otherwise the button does.
        .onChange(of: QuestionTabRequest.shared.showsFlagSheet) { _, shows in isPresented = shows }
        .onChange(of: isPresented) { _, shown in presented?(shown) }
        .sheet(isPresented: $isPresented, onDismiss: { QuestionTabRequest.shared.showsFlagSheet = false }) {
            QuestionFlagSheet(app: app, subject: subject)
        }
    }

    private func label(_ state: QuestionFlagState) -> some View {
        HStack(spacing: 5) {
            QuestionFlagGlyph(state: state, size: 11)
            Text(state.buttonTitle)
        }
    }
}

/// The flag, filled once the server has it, with a badge while one waits on this Mac.
struct QuestionFlagGlyph: View {
    let state: QuestionFlagState
    let size: CGFloat

    var body: some View {
        Image(systemName: state == .open ? "flag.fill" : "flag")
            .font(.ui(size))
            .overlay(alignment: .topTrailing) {
                if state.isNotSent {
                    Circle()
                        .fill(Palette.warning)
                        .frame(width: size * 0.55, height: size * 0.55)
                        .offset(x: size * 0.22, y: -size * 0.15)
                }
            }
    }
}

/// The room's small flag beside Read. A room has no line under a summary, so the icon carries it.
struct QuestionFlagRoomIcon: View {
    let state: QuestionFlagState
    let open: () -> Void

    var body: some View {
        if state == .open {
            QuestionFlagGlyph(state: state, size: 11)
                .frame(width: 22, height: 22)
                .help(QuestionFlagState.openHelp)
                .accessibilityElement()
                .accessibilityLabel("Flagged")
        } else {
            Button(action: open) {
                QuestionFlagGlyph(state: state, size: 11)
                    .frame(width: 22, height: 22)
                    .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .help(state.isNotSent ? "Not sent. Change it, send it or discard it" : "Flag this question")
            .accessibilityLabel(state.isNotSent ? "Flag not sent" : "Flag this question")
        }
    }
}

/// How the statement pane, which has no `app`, reaches flagging: the screens set this.
struct RoomFlagging {
    let state: (QuestionFlagSubject) -> QuestionFlagState
    let open: (QuestionFlagSubject) -> Void
}

extension EnvironmentValues {
    @Entry var roomFlagging: RoomFlagging?
}

extension View {
    /// Flag in this room: the sheet, and `changed` as it opens and closes.
    func roomFlagging(app: AppModel, subject: @escaping () -> QuestionFlagSubject?, changed: @escaping (Bool) -> Void) -> some View {
        modifier(RoomFlaggingModifier(app: app, subject: subject, changed: changed))
    }
}

private struct RoomFlaggingModifier: ViewModifier {
    let app: AppModel
    let subject: () -> QuestionFlagSubject?
    let changed: (Bool) -> Void
    @State private var open: QuestionFlagSubject?

    func body(content: Content) -> some View {
        content
            .environment(\.roomFlagging, RoomFlagging(state: { app.flagState(of: $0) }, open: { open = $0 }))
            .onChange(of: open != nil) { _, isOpen in changed(isOpen) }
            // The tour opens the sheet; otherwise the pane's icon does.
            .onChange(of: QuestionTabRequest.shared.showsFlagSheet) { _, shows in open = shows ? subject() : nil }
            .sheet(item: $open, onDismiss: { QuestionTabRequest.shared.showsFlagSheet = false }) {
                QuestionFlagSheet(app: app, subject: $0, inRoom: true)
            }
    }
}
