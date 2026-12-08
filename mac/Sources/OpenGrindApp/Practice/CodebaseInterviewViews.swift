import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The Codebase room's right column: the assistant in a With AI format; in an Interview the interviewer's call (the call's designs,
/// 2 Dec), which shares the column with the assistant With AI: the call open with the assistant folded to its header (the default), both
/// open with a grip between them, or the assistant open with the call folded to a bar. The call never goes away. On your own's
/// interviewer and help's teacher take the column whole. While it is on screen it marks what it shows as seen, so the hidden column's
/// tile and the strip know what is new.
struct CodebaseSidePanel: View {
    let model: PracticeModel
    @Bindable var codebase: CodebaseRoom
    /// Both open: the call's share of the column's height, as the grip left it.
    @AppStorage(CodebaseSidePanel.callShareKey) private var callShare = CodebaseColumnState.defaultCallShare

    static let callShareKey = "room.codebaseCallShare"

    /// An Interview With AI: the call and the assistant in one column.
    private var twoSections: Bool { model.codebaseInterview != nil && model.codebaseHelp == nil && codebase.format.withAI }

    var body: some View {
        VStack(spacing: 0) {
            if let link = model.codebaseHelp {
                CodebaseInterviewerPane(link: link, isFinished: model.isFinished) {
                    Task { await AppModel.current?.turnOffCodebaseHelp(model) }
                }
            } else if let link = model.codebaseInterview, twoSections {
                sections(link)
            } else if let link = model.codebaseInterview {
                CodebaseInterviewerPane(link: link, isFinished: model.isFinished)
            } else if codebase.format.withAI {
                CodebaseAssistantPanel(model: model, codebase: codebase)
            }
        }
        .animation(.spring(duration: 0.3, bounce: 0.05), value: model.codebaseInterview?.column)
        .onAppear(perform: markSeen)
        .onChange(of: codebase.finishedReplies) { markSeen() }
        .onChange(of: CodebaseSideState.said(model)) { markSeen() }
        .onChange(of: model.codebaseInterview?.column) { markSeen() }
    }

    @ViewBuilder private func sections(_ link: CodebaseInterviewLink) -> some View {
        // The assistant's own fold (its chevron, its field asked for) moves the column: opening it folds the call to its bar.
        let assistantFolded = Binding<Bool>(
            get: { link.column.assistantFolded },
            set: { folded in link.column = folded ? link.column.foldingAssistant : link.column.openingAssistant })
        switch link.column {
        case .call:
            CodebaseInterviewerPane(link: link, isFinished: model.isFinished)
            Hairline()
            CodebaseAssistantPanel(model: model, codebase: codebase, folded: assistantFolded)
        case .assistant:
            CodebaseCallBar(link: link, isFinished: model.isFinished)
            CodebaseAssistantPanel(model: model, codebase: codebase, folded: assistantFolded)
        case .both:
            GeometryReader { proxy in
                VStack(spacing: 0) {
                    CodebaseInterviewerPane(link: link, isFinished: model.isFinished, beside: true)
                        .frame(height: max(0, proxy.size.height * CGFloat(CodebaseColumnState.callShare(callShare))))
                    CodebaseSplitGrip(share: $callShare, height: proxy.size.height)
                    CodebaseAssistantPanel(model: model, codebase: codebase, folded: assistantFolded)
                }
            }
        }
    }

    /// What the open sections show is seen. The call is always on screen, as a bar at least, so its lines are.
    private func markSeen() {
        let column = model.codebaseInterview?.column ?? .call
        if !(twoSections && column.assistantFolded) { codebase.repliesSeen() }
        codebase.saidSeen(CodebaseSideState.said(model))
    }
}

/// Both open: the grip between the call and the assistant shares the column's height, and the split is remembered.
private struct CodebaseSplitGrip: View {
    @Binding var share: Double
    let height: CGFloat
    @State private var from: Double?
    @State private var hovering = false

    var body: some View {
        ZStack(alignment: .top) {
            Hairline()
            Capsule()
                .fill(hovering || from != nil ? Palette.label3 : Palette.line2)
                .frame(width: 32, height: 4)
                .padding(.top, 4)
        }
        .frame(maxWidth: .infinity)
        .frame(height: 10)
        .contentShape(Rectangle())
        .onHover { hovering = $0 }
        .pointerStyle(.rowResize)
        .gesture(DragGesture(minimumDistance: 1)
            .onChanged { value in
                let start = from ?? CodebaseColumnState.callShare(share)
                if from == nil { from = start }
                guard height > 0 else { return }
                share = CodebaseColumnState.callShare(start + Double(value.translation.height / height))
            }
            .onEnded { _ in from = nil })
        .help("Drag to share the column between the call and the assistant")
        .accessibilityLabel("Drag to share the column")
    }
}

/// The interviewer's call in a Codebase room (2 Dec), the interview room's pieces in the narrow column: the time left with the round's
/// plan, the orb with the name from settings and what they are doing, the live caption, the dock (the microphone, its level, mute with
/// ⌘M, hold to talk, captions and the typed line; the reply field in its place in the text modes), and the transcript below, folded
/// with ⌘T. Help's teacher has the same call with Turn off help where the time is, and its failure card.
struct CodebaseInterviewerPane: View {
    @Bindable var link: CodebaseInterviewLink
    let isFinished: Bool
    /// Help's Turn off help, where an Interview has its time left; nil in an Interview.
    var turnOff: (() -> Void)?
    /// Both open (With AI): the orb beside the caption and no transcript, with a chevron that folds the call to its bar.
    var beside = false
    /// The typed line under a spoken round's dock, opened with its keyboard button.
    @State private var typing = false
    @State private var route = OutputRouteWatcher()
    @State private var talkMonitor: TalkKeyMonitor?

    private var mood: SamOrb.Mood { SamOrb.Mood(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking) }

    /// Voice on speakers: the microphone can hear the interviewer.
    private var showsSpeakersHint: Bool {
        link.previewMode == nil && link.isLive && link.usesMicrophone && link.interviewerSpeaks && route.route != .headphones
    }

    var body: some View {
        VStack(spacing: 0) {
            top
                .padding(.horizontal, 16)
                .padding(.top, 14)
            if beside {
                HStack(alignment: .center, spacing: 12) {
                    SamOrb(mood: mood, size: 46, level: link.microphoneLevel, voice: link.interview.voiceLevel)
                    CodebaseCaption(link: link, size: 13, maxHeight: 90, alignment: .leading)
                }
                .padding(.horizontal, 16)
                .padding(.top, 14)
            } else {
                InterviewerTile(
                    name: link.name, strictness: link.interview.setup.strictness, state: link.interviewer,
                    candidateSpeaking: link.snapshot.candidateSpeaking, level: link.microphoneLevel, voice: link.interview.voiceLevel,
                    isMentor: link.isHelp, orbSize: 72, status: CodebaseInterviewerPane.capitalised(stateWords), muted: mutedState)
                    .padding(.top, link.showTranscript ? 20 : 40)
                CodebaseCaption(link: link, size: 14, maxHeight: link.showTranscript ? 130 : 320)
                    .padding(.horizontal, 18)
                    .padding(.top, 12)
                    .layoutPriority(1)
            }
            paused
            if link.usesMicrophone, link.isMuted {
                Label(CodebaseCallWords.mutedLine(name: link.name), systemImage: "mic.slash")
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.end)
                    .padding(.horizontal, 10)
                    .frame(maxWidth: .infinity, minHeight: 30)
                    .background(Palette.endFill, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                    .padding(.horizontal, 12)
                    .padding(.top, 12)
                    .accessibilityAddTraits(.isStaticText)
            }
            CodebaseCallDock(link: link, isFinished: isFinished, typing: $typing)
                .padding(.horizontal, 12)
                .padding(.top, 12)
            if link.usesMicrophone, let key = link.talkKey {
                HoldToTalkControl(key: key, name: link.name, isHeld: link.isTalkHeld, isMuted: link.isMuted, isLive: link.isLive) { held in
                    link.setTalkHeld(held)
                }
                .padding(.top, 8)
            }
            if link.usesMicrophone, typing {
                CodebaseReplyField(link: link, focusOnAppear: true)
                    .padding(.horizontal, 12)
                    .padding(.top, 8)
                    .disabled(isFinished)
            }
            if showsSpeakersHint {
                SpeakersHint()
                    .padding(.horizontal, 20)
                    .padding(.top, 8)
            }
            if beside {
                Spacer(minLength: 8)
            } else {
                if !link.showTranscript { Spacer(minLength: 0) }
                Hairline()
                    .padding(.top, 14)
                TranscriptHeader(expanded: Binding(get: { link.showTranscript }, set: { _ in link.toggleTranscript() }))
                    .padding(.horizontal, 16)
                if link.showTranscript {
                    TranscriptView(items: Captions.transcript(link.lines, caption: link.caption).map { TranscriptItem.line($0) },
                                   interviewerName: link.name)
                        .transition(.opacity)
                }
            }
        }
        .animation(.easeInOut(duration: 0.25), value: link.showTranscript)
        .animation(.easeOut(duration: 0.2), value: link.isMuted)
        .onAppear {
            if link.usesMicrophone { route.start() }
            installTalkKey()
        }
        .onDisappear {
            route.stop()
            talkMonitor?.stop()
            talkMonitor = nil
        }
        .onChange(of: link.talkKey) { installTalkKey() }
    }

    /// Push-to-talk's key for this call while it is on screen, as the interview room's.
    private func installTalkKey() {
        guard talkMonitor == nil, link.previewMode == nil, let key = link.talkKey else { return }
        talkMonitor = TalkKeyMonitor(key: key, onChange: { [link] held in link.setTalkHeld(held) })
    }

    /// The interviewer's state under the name.
    private var stateWords: String {
        CodebaseCallWords.state(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking,
                                muted: link.usesMicrophone && link.isMuted, ended: link.ended)
    }

    private var mutedState: Bool {
        link.usesMicrophone && link.isMuted && link.interviewer != .speaking && link.interviewer != .thinking && !link.ended
    }

    static func capitalised(_ words: String) -> String { words.prefix(1).uppercased() + words.dropFirst() }

    /// The time left with the plan in an Interview; help's Turn off help where the time is.
    @ViewBuilder private var top: some View {
        if let turnOff {
            HStack(spacing: 8) {
                Image(systemName: "sparkles").font(.ui(12, .semibold)).foregroundStyle(Palette.accentText)
                Text("Help").font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                Spacer(minLength: 8)
                Button("Turn off help", action: turnOff)
                    .buttonStyle(.opengrind(.ghost, .small))
                    .help("The teacher leaves; the practice goes on as yours")
            }
        } else {
            HStack(alignment: .top, spacing: 4) {
                CodebaseCallClock(link: link)
                if beside {
                    IconButton(systemImage: "chevron.up", label: "Fold the call", help: "Fold the call to a bar", size: 24, iconSize: 10) {
                        link.column = link.column.foldingCall
                    }
                    .padding(.top, -3)
                }
            }
        }
    }

    /// Help paused: the voice's model failed. Try again, or go back to the practice, which is still theirs.
    @ViewBuilder private var paused: some View {
        if link.isHelp, let failure = link.talkerFailure, let turnOff {
            VStack(alignment: .leading, spacing: 8) {
                Text("Help paused").font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                Text("The teacher's model didn't answer (\(failure.providerName)). Your work is untouched.").font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                HStack(spacing: 8) {
                    Button("Try again") { link.retryTalker() }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .disabled(link.isRetrying)
                    Button("Back to practice", action: turnOff)
                        .buttonStyle(.opengrind(.ghost, .small))
                }
            }
            .padding(14)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .padding(.horizontal, 12)
            .padding(.top, 12)
        }
    }
}

/// "52:10 left of 60 min" in mono with the step's line at the right ("Explain · 4 of 10 min"), and under it the plan's bar. The last five
/// minutes are in the warning colour, as the Codebase Interview's clock always was; a step past its plan says so in it too. Never red.
struct CodebaseCallClock: View {
    let link: CodebaseInterviewLink

    var body: some View {
        let plan = link.plan
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Text(Format.clock(link.remaining))
                    .font(.mono(15, .semibold))
                    .foregroundStyle(link.remaining < 5 * 60 ? Palette.warning : Palette.label)
                    .contentTransition(.numericText(countsDown: true))
                Text("left of \(Int(link.interview.setup.durationMinutes)) min")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                Spacer(minLength: 6)
                if let line = plan?.stepLine {
                    Text(line)
                        .font(.ui(11.5, plan?.isOver == true ? .medium : .regular))
                        .foregroundStyle(plan?.isOver == true ? Palette.warning : Palette.label2)
                        .lineLimit(1)
                        .layoutPriority(1)
                }
            }
            if let plan {
                CodebasePlanBar(plan: plan, height: 4)
                    .padding(.top, 8)
            }
        }
        .accessibilityElement(children: .combine)
        .help("The interview runs \(Int(link.interview.setup.durationMinutes)) minutes; the bar is its plan")
    }
}

/// The round's plan as a thin bar: a segment per step, as wide as its minutes, filled with the brand gradient as time passes, with a
/// pale amber end on a step past its plan.
struct CodebasePlanBar: View {
    let plan: CodebaseCallPlan
    var height: CGFloat = 4

    var body: some View {
        GeometryReader { proxy in
            let segments = plan.segments
            let total = max(segments.reduce(0) { $0 + $1.weight }, 1)
            let room = max(0, proxy.size.width - CGFloat(max(segments.count - 1, 0)) * 3)
            HStack(spacing: 3) {
                ForEach(Array(segments.enumerated()), id: \.offset) { _, segment in
                    PlanSegment(segment: segment, width: room * CGFloat(segment.weight / total), height: height)
                }
            }
        }
        .frame(height: height)
        .accessibilityHidden(true)
    }
}

private struct PlanSegment: View {
    let segment: CodebaseCallPlan.Segment
    let width: CGFloat
    let height: CGFloat

    var body: some View {
        ZStack(alignment: .leading) {
            Rectangle().fill(Palette.fill)
            Rectangle().fill(Palette.brandGradient).frame(width: width * CGFloat(segment.filled))
            if segment.over > 0 {
                Rectangle()
                    .fill(Palette.warning.opacity(0.35))
                    .frame(width: width * CGFloat(segment.over))
                    .frame(maxWidth: .infinity, alignment: .trailing)
            }
        }
        .frame(width: width, height: height)
        .clipShape(Capsule())
    }
}

/// The live caption, as the interview room's: the whole line, the words already said strong and the rest dimmed.
private struct CodebaseCaption: View {
    let link: CodebaseInterviewLink
    var size: CGFloat = 14
    var maxHeight: CGFloat? = nil
    var alignment: TextAlignment = .center

    var body: some View {
        let line = link.caption
        FollowingCaption(
            text: line?.text ?? " ", font: .ui(size, .medium), lineSpacing: 3, maxHeight: maxHeight,
            finished: link.interviewer != .speaking, heard: link.snapshot.heardOfLine, alignment: alignment)
            .frame(maxWidth: .infinity, alignment: .top)
            .opacity(line == nil ? 0 : 1)
            .animation(.easeInOut(duration: 0.2), value: line?.id)
            .accessibilityLabel(line.map { "Caption: \($0.text)" } ?? "")
            .accessibilityHidden(!link.captionsShown)
    }
}

/// The call's dock: in a spoken round the microphone (mute, red while muted), its level and what the interviewer is doing with "Mute ⌘M";
/// captions; and a keyboard button that opens the typed line. In the text modes the reply field is in the microphone's place.
private struct CodebaseCallDock: View {
    @Bindable var link: CodebaseInterviewLink
    let isFinished: Bool
    @Binding var typing: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 13, style: .continuous)
        HStack(spacing: 6) {
            if link.usesTypedInput {
                CodebaseReplyField(link: link, focusOnAppear: false)
                    .disabled(isFinished)
            } else {
                microphone
            }
            // Without a voice the captions are the replies, so there is nothing to switch off.
            if !link.readsReplies {
                Rectangle().fill(Palette.line2).frame(width: 1, height: 22).padding(.horizontal, 2)
                IconButton(systemImage: "captions.bubble", label: "Captions", help: link.showCaptions ? "Hide captions (⇧⌘C)" : "Show captions (⇧⌘C)",
                           isOn: link.showCaptions, size: 34, iconSize: 15) {
                    link.showCaptions.toggle()
                }
                .accessibilityAddTraits(link.showCaptions ? .isSelected : [])
            }
            if link.usesMicrophone {
                IconButton(systemImage: "keyboard", label: typing ? "Hide the typed line" : "Type to \(link.name)", help: "Type instead",
                           isOn: typing, size: 34, iconSize: 15) {
                    typing.toggle()
                }
            }
        }
        .padding(6)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
    }

    private var microphone: some View {
        HStack(spacing: 8) {
            let muted = link.isMuted
            CodebaseMuteButton(link: link, size: 34, iconSize: 14, isFinished: isFinished)
            LevelMeterBars(level: link.microphoneLevel, color: Palette.accentText, count: 5)
            VStack(alignment: .leading, spacing: 1) {
                Text(CodebaseCallWords.dockLine(name: link.name, link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking, muted: muted))
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(muted ? Palette.end : Palette.label)
                HStack(spacing: 5) {
                    Text(muted ? "Unmute" : "Mute")
                    KeyHint("⌘M", style: .plain, color: muted ? Palette.end : Palette.label3)
                }
                .font(.ui(11))
                .foregroundStyle(muted ? Palette.end : Palette.label3)
            }
            .lineLimit(1)
            .padding(.leading, 2)
            Spacer(minLength: 0)
        }
    }
}

/// The call's mute button wherever the call is: red while muted, as the interview room's dock's.
struct CodebaseMuteButton: View {
    let link: CodebaseInterviewLink
    var size: CGFloat = 30
    var iconSize: CGFloat = 13
    var isFinished = false

    var body: some View {
        let muted = link.isMuted
        let shape = RoundedRectangle(cornerRadius: size * 0.27, style: .continuous)
        Button {
            link.toggleMute()
        } label: {
            Image(systemName: muted ? "mic.slash.fill" : "mic.fill")
                .font(.ui(iconSize, .medium))
                .foregroundStyle(muted ? Palette.end : Palette.label)
                .frame(width: size, height: size)
                .background(muted ? Palette.endFill : Palette.panel, in: shape)
                .overlay(shape.strokeBorder(muted ? Palette.end.opacity(0.25) : Palette.line, lineWidth: 1))
        }
        .buttonStyle(.plain)
        .disabled(!link.isLive || isFinished)
        .help(muted ? "Unmute (⌘M)" : "Mute (⌘M)")
        .accessibilityLabel(muted ? "Unmute microphone" : "Mute microphone")
    }
}

/// The line typed to the interviewer: Return sends, up to four lines before it scrolls.
private struct CodebaseReplyField: View {
    @Bindable var link: CodebaseInterviewLink
    let focusOnAppear: Bool
    @FocusState private var focused: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        let prompt = "Reply to \(link.name)…"
        HStack(spacing: 8) {
            PromptedField(prompt, text: $link.draft, prompt: prompt, axis: .vertical, well: false)
                .font(.ui(13))
                .lineLimit(1...4)
                .focused($focused)
                .onSubmit { link.send() }
                .onChange(of: link.draft) { link.draftChanged() }
            KeyHint("↩")
        }
        .padding(.leading, 12)
        .padding(.trailing, 8)
        .padding(.vertical, 8)
        .frame(maxWidth: .infinity, minHeight: 34)
        .background(Palette.panel, in: shape)
        .overlay(shape.strokeBorder(focused ? Palette.accent : Palette.line, lineWidth: focused ? 1.5 : 1))
        .animation(.easeOut(duration: 0.15), value: focused)
        .disabled(!link.isLive)
        .onAppear { if focusOnAppear { focused = true } }
    }
}

/// The call folded to a bar while the assistant has the column: a small orb, the name and what they are doing, the clock and the step's
/// line, mute, captions and a chevron that opens the call, the plan's bar, and the last line said on one line. While the interviewer
/// speaks the bar grows to show the whole caption, then settles back to one line; it never takes the column or the keyboard.
struct CodebaseCallBar: View {
    @Bindable var link: CodebaseInterviewLink
    let isFinished: Bool

    private var speaking: Bool { link.interviewer == .speaking && link.caption != nil }

    var body: some View {
        let plan = link.plan
        VStack(alignment: .leading, spacing: 7) {
            HStack(spacing: 9) {
                SamOrb(mood: SamOrb.Mood(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking), size: 26,
                       level: link.microphoneLevel, voice: link.interview.voiceLevel, showsAura: false)
                VStack(alignment: .leading, spacing: 0) {
                    Text(link.name)
                        .font(.ui(12.5, .semibold))
                        .foregroundStyle(Palette.label)
                    Text(CodebaseCallWords.state(link.interviewer, candidateSpeaking: link.snapshot.candidateSpeaking,
                                                 muted: link.usesMicrophone && link.isMuted, ended: link.ended))
                        .font(.ui(11, speaking ? .semibold : .regular))
                        .foregroundStyle(speaking ? Palette.accentText : link.usesMicrophone && link.isMuted ? Palette.end : Palette.label3)
                }
                .lineLimit(1)
                Spacer(minLength: 6)
                if let plan {
                    VStack(alignment: .trailing, spacing: 0) {
                        Text(Format.clock(link.remaining))
                            .font(.mono(12.5, .semibold))
                            .foregroundStyle(link.remaining < 5 * 60 ? Palette.warning : Palette.label)
                        if let line = plan.shortStepLine {
                            Text(line)
                                .font(.ui(11))
                                .foregroundStyle(plan.isOver ? Palette.warning : Palette.label3)
                        }
                    }
                    .lineLimit(1)
                }
                if link.usesMicrophone {
                    CodebaseMuteButton(link: link, size: 30, iconSize: 13, isFinished: isFinished)
                }
                if !link.readsReplies {
                    IconButton(systemImage: "captions.bubble", label: "Captions", help: link.showCaptions ? "Hide captions (⇧⌘C)" : "Show captions (⇧⌘C)",
                               isOn: link.showCaptions, size: 30, iconSize: 13) {
                        link.showCaptions.toggle()
                    }
                }
                IconButton(systemImage: "chevron.down", label: "Open the call", help: "Open the call (⌘T)", size: 24, iconSize: 10) {
                    link.column = link.column.openingCall
                }
            }
            if let plan { CodebasePlanBar(plan: plan, height: 3) }
            lastLine
        }
        .padding(.leading, 14)
        .padding(.trailing, 10)
        .padding(.vertical, 9)
        .background(speaking ? Palette.accentTint : Palette.raised)
        .overlay(alignment: .bottom) { Hairline() }
        .animation(.easeInOut(duration: 0.25), value: speaking)
    }

    /// While the interviewer speaks, the whole caption; else the last line said, on one line.
    @ViewBuilder private var lastLine: some View {
        if speaking, let line = link.caption {
            FollowingCaption(
                text: line.text, font: .ui(13), lineSpacing: 3, maxHeight: 120, finished: false, heard: link.snapshot.heardOfLine,
                alignment: .leading)
                .accessibilityLabel("Caption: \(line.text)")
        } else if let said = link.lastSaid {
            (Text("\(link.name): ").fontWeight(.semibold).foregroundStyle(Palette.accentText)
                + Text(said.text).foregroundStyle(Palette.label2))
                .font(.ui(12))
                .lineLimit(1)
                .truncationMode(.tail)
        }
    }
}
