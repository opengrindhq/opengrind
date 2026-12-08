import OpenGrindSession
import SwiftUI

/// "Flag this question": a reason, a line about what's wrong, and what sending means. Send always
/// stores the flag first, so nothing typed here is lost to an error, and a flag not sent yet
/// reopens here with what it said, plus Discard. It shows no topics or tags, and only the words
/// `subject` has for the question's name: a hidden question's are "Today's problem".
struct QuestionFlagSheet: View {
    let app: AppModel
    /// The flag not sent yet that this reopens.
    private let waiting: LocalQuestionFlag?
    private let subject: QuestionFlagSubject
    private let inRoom: Bool
    @Environment(\.dismiss) private var dismiss
    @State private var kind: QuestionFlagKind
    @State private var note: String
    @FocusState private var noteHasFocus: Bool

    init(app: AppModel, subject: QuestionFlagSubject, inRoom: Bool = false) {
        self.app = app
        self.inRoom = inRoom
        let waiting = app.flagWaiting(on: subject)
        self.waiting = waiting
        var subject = subject
        subject.lastFailedTest = subject.lastFailedTest ?? waiting?.testID
        self.subject = subject
        let saved = waiting.flatMap { QuestionFlagKind(rawValue: $0.kind) }
        _kind = State(initialValue: saved.flatMap { subject.reasons.contains($0) ? $0 : nil } ?? subject.reasons.first ?? .other)
        _note = State(initialValue: waiting?.note ?? "")
    }

    /// The flag can go out or arrive behind the sheet, so this reads what's true now.
    private var stage: QuestionFlagSheetStage { app.flagSheetStage(of: subject, reopening: waiting?.clientID) }

    var body: some View {
        let stage = self.stage
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 12) {
                Image(systemName: "flag")
                    .font(.ui(17))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 40, height: 40)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                VStack(alignment: .leading, spacing: 3) {
                    Text("Flag this question").display(20, .bold).foregroundStyle(Palette.label)
                    Text("\(subject.title). What looks wrong?")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            if let line = stage.line ?? app.flagWaiting(on: subject)?.reason {
                HStack(alignment: .firstTextBaseline, spacing: 7) {
                    Image(systemName: stage == .editing ? "exclamationmark.triangle.fill" : "info.circle")
                        .foregroundStyle(stage == .editing ? Palette.warning : Palette.label3)
                    Text(line).foregroundStyle(Palette.label).textSelection(.enabled).fixedSize(horizontal: false, vertical: true)
                }
                .font(.ui(12.5))
                .padding(.top, 14)
            }
            VStack(spacing: 6) {
                ForEach(subject.reasons) { reasonRow($0) }
            }
            .padding(.top, 18)
            .disabled(stage != .editing)
            noteField
                .padding(.top, 16)
                .disabled(stage == .sending)
            if stage == .editing || stage == .sending {
                Text(QuestionFlagWords.smallPrint(kind: kind, failedTest: subject.lastFailedTest, account: app.account))
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.top, 12)
            }
            HStack(spacing: 10) {
                if stage == .alreadyThere || stage == .keptHere {
                    if stage == .keptHere, let waiting {
                        Button("Discard") {
                            app.discardFlag(waiting.clientID)
                            dismiss()
                        }
                        .buttonStyle(.opengrind(.ghost))
                        .help("Delete what you changed. OpenGrind keeps the flag as first sent")
                    }
                    Spacer(minLength: 12)
                    Button("Close") { dismiss() }
                        .buttonStyle(.primary)
                        .keyboardShortcut(.cancelAction)
                } else {
                    if let waiting {
                        Button("Discard") {
                            app.discardFlag(waiting.clientID)
                            dismiss()
                        }
                        .buttonStyle(.opengrind(.ghost))
                        .help("Delete this flag and what you wrote")
                        .disabled(stage == .sending)
                    }
                    Spacer(minLength: 12)
                    Button("Cancel") { dismiss() }
                        .buttonStyle(.secondary)
                        .keyboardShortcut(.cancelAction)
                    Button {
                        if app.flag(subject, kind: kind, note: note, replacing: waiting?.clientID, inRoom: inRoom) { dismiss() }
                    } label: {
                        HStack(spacing: 7) {
                            Text("Send")
                            KeyHint("⌘↩", style: .onAccent)
                        }
                    }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.return, modifiers: .command)
                    .disabled(stage != .editing || !QuestionFlagWords.canSend(kind: kind, note: note, failedTest: subject.lastFailedTest))
                }
            }
            .padding(.top, 18)
        }
        .padding(26)
        .frame(width: 520)
        .background(Palette.panel)
        .onAppear {
            noteHasFocus = true
            if let waiting { app.holdFlag(waiting.clientID) }
        }
        .onDisappear {
            if let waiting { app.releaseFlag(waiting.clientID) }
        }
    }

    private func reasonRow(_ reason: QuestionFlagKind) -> some View {
        let on = reason == kind
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        return Button { kind = reason } label: {
            HStack(spacing: 9) {
                Image(systemName: on ? "largecircle.fill.circle" : "circle")
                    .font(.ui(12.5))
                    .foregroundStyle(on ? Palette.accentText : Palette.label3)
                Text(reason.title)
                    .font(.ui(12.5, on ? .semibold : .regular))
                    .foregroundStyle(on ? Palette.accentText : Palette.label)
                Spacer(minLength: 0)
            }
            .padding(.horizontal, 11)
            .frame(height: 32)
            .background(on ? Palette.accentTint : .clear, in: shape)
            .overlay(shape.strokeBorder(on ? Palette.accentRing : Palette.line, lineWidth: 1))
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(on ? .isSelected : [])
    }

    private var noteField: some View {
        let label = QuestionFlagWords.noteLabel(kind: kind, failedTest: subject.lastFailedTest)
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        return VStack(alignment: .leading, spacing: 6) {
            HStack(alignment: .firstTextBaseline) {
                Text(label).font(.ui(12.5, .medium)).foregroundStyle(Palette.label2)
                Spacer(minLength: 8)
                if let counter = QuestionFlagWords.counter(note: note) {
                    Text(counter)
                        .font(.mono(11))
                        .foregroundStyle(QuestionFlagWords.isOverLimit(note: note) ? Palette.negative : Palette.label3)
                        .monospacedDigit()
                }
            }
            TextEditor(text: $note)
                .font(.ui(13))
                .scrollContentBackground(.hidden)
                .padding(.horizontal, 5)
                .padding(.vertical, 7)
                .frame(height: 84)
                .background(Palette.sunken, in: shape)
                .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
                .focused($noteHasFocus)
                .accessibilityLabel(label)
        }
    }
}
