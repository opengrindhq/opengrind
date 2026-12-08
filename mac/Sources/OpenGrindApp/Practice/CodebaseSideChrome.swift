import OpenGrindAudio
import OpenGrindCore
import SwiftUI

// A With AI Codebase room's right column when it isn't the full panel (the Codebase room's designs, 21 Nov): hidden, a tile in the
// editor's tab row brings it back; dragged or narrowed to the strip, the strip shows the assistant's mark, its state and the newest
// reply's first words. Both look like the Interview room's own (`MiniInterviewerTile`, `SamStrip`). In an Interview both keep the call
// (2 Dec): the orb, the name, the time, what the interviewer is doing and a mute button, the strip the caption too.

/// What the hidden or narrowed column says about itself: whether a reply (or an interviewer's line) is unread, and what is happening.
@MainActor
struct CodebaseSideState {
    let model: PracticeModel
    let codebase: CodebaseRoom

    /// The interviewer's lines so far, in an Interview; nought otherwise.
    static func said(_ model: PracticeModel) -> Int {
        model.codebaseInterview?.lines.filter { $0.speaker == .interviewer }.count ?? 0
    }

    var isWriting: Bool { codebase.session.isAsking }
    var hasUnread: Bool { codebase.hasUnread(said: Self.said(model)) }

    /// "writing…" while a reply comes, "New reply" for one not seen yet, else nothing (the tile) or "Ready" (the strip).
    var news: String? {
        if isWriting { return "writing…" }
        return hasUnread ? "New reply" : nil
    }

    /// The Interview's time left, for the tile.
    var clock: String? { model.codebaseInterview.map { Format.clock($0.remaining) + " left" } }

    /// The newest reply's first words, prose only: a code block's text isn't a summary.
    var excerpt: String? {
        guard let turn = codebase.session.chat.last else { return nil }
        for segment in CodebaseReplySegments.split(turn.reply.text) {
            if case .text(let text) = segment {
                let words = text.split(whereSeparator: \.isWhitespace).joined(separator: " ")
                return words.isEmpty ? nil : words
            }
        }
        return nil
    }
}

/// The column hidden: the With AI sparkles, the assistant's name, and a dot with "New reply" or "writing…", at the right of the
/// editor's tab row, where the Interview room keeps its interviewer's tile (never over the code). A click brings the column back at
/// its last width.
struct MiniAssistantTile: View {
    let model: PracticeModel
    let codebase: CodebaseRoom
    let show: () -> Void
    @State private var hovering = false

    var body: some View {
        let state = CodebaseSideState(model: model, codebase: codebase)
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        HStack(spacing: 4) {
            Button(action: show) {
                HStack(spacing: 7) {
                    if let link = model.codebaseInterview {
                        // The call keeps its place: the orb, the name, the time and what the interviewer is doing.
                        SamOrb(mood: SamOrb.Mood(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking), size: 18,
                               level: link.microphoneLevel, voice: link.interview.voiceLevel, showsAura: false)
                        Text(link.name)
                            .font(.ui(12, .semibold))
                            .foregroundStyle(Palette.label)
                        Text(Format.clock(link.remaining))
                            .font(.mono(11.5, .medium))
                            .foregroundStyle(link.remaining < 5 * 60 ? Palette.warning : Palette.label3)
                        Text(CodebaseCallWords.state(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking,
                                                     muted: link.usesMicrophone && link.isMuted, ended: link.ended))
                            .font(.ui(11.5))
                            .foregroundStyle(link.usesMicrophone && link.isMuted ? Palette.end : Palette.label3)
                        if let news = state.news {
                            Image(systemName: "sparkles")
                                .font(.ui(11, .semibold))
                                .foregroundStyle(Palette.violet)
                            Circle().fill(Palette.violet).frame(width: 6, height: 6)
                            Text(news)
                                .font(.ui(11.5, .medium))
                                .foregroundStyle(Palette.violet)
                        }
                    } else {
                        Image(systemName: "sparkles")
                            .font(.ui(11.5, .semibold))
                            .foregroundStyle(Palette.violet)
                        Text("Assistant")
                            .font(.ui(12, .semibold))
                            .foregroundStyle(Palette.label)
                        if let news = state.news {
                            Circle().fill(Palette.violet).frame(width: 6, height: 6)
                            Text(news)
                                .font(.ui(11.5, .medium))
                                .foregroundStyle(Palette.violet)
                        }
                    }
                    Image(systemName: "sidebar.right")
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .help(model.codebaseInterview == nil ? "Show the assistant (⌥⌘I)" : "Show the call and the assistant (⌥⌘I)")
            .accessibilityLabel(state.news.map { "Show the assistant, \($0)" } ?? "Show the assistant")
            if let link = model.codebaseInterview, link.usesMicrophone {
                CodebaseMuteButton(link: link, size: 22, iconSize: 10.5, isFinished: model.isFinished)
            }
        }
        .lineLimit(1)
        .padding(.horizontal, 9)
        .frame(height: 28)
        .background(hovering ? Palette.raised2 : Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        .fixedSize()
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

/// The column dragged (or narrowed with the header's button) to the 112 pt strip: the assistant's mark with the new-reply dot, its
/// name, its state and the newest reply's first words, and Ask. A click anywhere, or Ask, opens it to its last full width with the
/// field focused.
struct CodebaseSideStrip: View {
    let model: PracticeModel
    let codebase: CodebaseRoom
    @AppStorage(RoomDefaults.assistantWidthKey) private var width = Double(RoomColumnLayout.interviewerDefault)
    @AppStorage(RoomDefaults.openWidthKey(for: RoomDefaults.assistantWidthKey)) private var openWidth = Double(RoomColumnLayout.interviewerDefault)

    var body: some View {
        let state = CodebaseSideState(model: model, codebase: codebase)
        Group {
            if let link = model.codebaseInterview {
                call(link, state: state)
            } else {
                assistant(state)
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .contentShape(Rectangle())
        .onTapGesture(perform: open)
        .help("Open the assistant · drag the divider to set its width")
        .accessibilityElement(children: .combine)
        .accessibilityLabel(state.news.map { "Assistant, \($0)" } ?? "Assistant")
        .accessibilityAddTraits(.isButton)
        .accessibilityAction { open() }
    }

    /// An Interview's strip: the call first (the time, the orb, the name, what the interviewer is doing, the caption and mute), then
    /// the assistant's mark with its dot and Ask.
    private func call(_ link: CodebaseInterviewLink, state: CodebaseSideState) -> some View {
        VStack(spacing: 0) {
            Text(Format.clock(link.remaining))
                .font(.mono(13, .medium))
                .foregroundStyle(link.remaining < 5 * 60 ? Palette.warning : Palette.label)
                .contentTransition(.numericText(countsDown: true))
                .padding(.top, 16)
            SamOrb(mood: SamOrb.Mood(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking), size: 48,
                   level: link.microphoneLevel, voice: link.interview.voiceLevel)
                .padding(.top, 18)
            Text(link.name)
                .font(.ui(12, .semibold))
                .foregroundStyle(Palette.label)
                .padding(.top, 12)
            Text(CodebaseCallWords.state(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking,
                                         muted: link.usesMicrophone && link.isMuted, ended: link.ended))
                .font(.ui(10.5, .semibold))
                .foregroundStyle(link.usesMicrophone && link.isMuted ? Palette.end : Palette.accentText)
                .padding(.top, 2)
            if let line = link.caption {
                // The whole line, scrolling with it once it's taller than the strip has room for.
                FollowingCaption(
                    text: line.text, font: .ui(12, .medium), lineSpacing: 3, maxHeight: nil,
                    finished: link.interviewer != .speaking, heard: link.snapshot.heardOfLine)
                    .padding(.horizontal, 10)
                    .padding(.top, 12)
                    .accessibilityLabel("Caption: \(line.text)")
            } else {
                Spacer(minLength: 0)
            }
            if link.usesMicrophone {
                CodebaseMuteButton(link: link, isFinished: model.isFinished)
                    .padding(.top, 10)
            }
            Hairline()
                .padding(.top, 12)
            RoundedRectangle(cornerRadius: 9, style: .continuous)
                .fill(Palette.violetFill)
                .frame(width: 30, height: 30)
                .overlay {
                    Image(systemName: "sparkles")
                        .font(.ui(12.5, .semibold))
                        .foregroundStyle(Palette.violet)
                }
                .overlay(alignment: .topTrailing) {
                    if state.hasUnread {
                        Circle()
                            .fill(Palette.violet)
                            .frame(width: 7, height: 7)
                            .overlay(Circle().strokeBorder(Palette.panel, lineWidth: 1.5))
                            .offset(x: 3, y: -3)
                    }
                }
                .padding(.top, 12)
            Button(action: open) {
                Label("Ask", systemImage: "text.bubble").font(.ui(12, .medium))
            }
            .buttonStyle(.opengrind(.secondary, .small))
            .disabled(model.isFinished)
            .padding(.top, 8)
            .padding(.bottom, 14)
        }
        .animation(.easeInOut(duration: 0.2), value: link.caption?.id)
    }

    /// Practice With AI's strip: the assistant alone.
    private func assistant(_ state: CodebaseSideState) -> some View {
        VStack(spacing: 0) {
            RoundedRectangle(cornerRadius: 11, style: .continuous)
                .fill(Palette.violetFill)
                .frame(width: 40, height: 40)
                .overlay {
                    Image(systemName: "sparkles")
                        .font(.ui(16, .semibold))
                        .foregroundStyle(Palette.violet)
                }
                .overlay(alignment: .topTrailing) {
                    if state.hasUnread {
                        Circle()
                            .fill(Palette.violet)
                            .frame(width: 8, height: 8)
                            .overlay(Circle().strokeBorder(Palette.panel, lineWidth: 1.5))
                            .offset(x: 3, y: -3)
                    }
                }
                .padding(.top, 20)
            Text("Assistant")
                .font(.ui(12, .semibold))
                .foregroundStyle(Palette.label)
                .padding(.top, 12)
            Text(state.news ?? "Ready")
                .font(.ui(10.5, .semibold))
                .foregroundStyle(state.news == nil ? Palette.label3 : Palette.violet)
                .padding(.top, 2)
            if let excerpt = state.excerpt {
                Text(excerpt)
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label2)
                    .multilineTextAlignment(.center)
                    .lineLimit(3)
                    .truncationMode(.tail)
                    .padding(.horizontal, 10)
                    .padding(.top, 14)
            }
            Spacer(minLength: 12)
            Button(action: open) {
                Label("Ask", systemImage: "text.bubble").font(.ui(12, .medium))
            }
            .buttonStyle(.opengrind(.secondary, .small))
            .disabled(model.isFinished)
            KeyHint("⌥⌘I")
                .padding(.top, 8)
                .padding(.bottom, 14)
        }
    }

    /// Back to the width it had before it became the strip, the field ready to type in.
    private func open() {
        codebase.wantsPromptFocus = true
        withAnimation(.spring(duration: 0.3, bounce: 0.05)) {
            width = max(openWidth, Double(RoomColumnLayout.interviewerFullMin))
        }
    }
}
