import OpenGrindAudio
import OpenGrindCore
import SwiftUI

/// The interviewer's panel, like a call tile with the camera off: time left at the top, Sam's
/// orb, the live caption, then the transcript (collapsible, ⌘T).
struct SamPane: View {
    @Bindable var model: InterviewModel
    @AppStorage(RoomDefaults.showTranscriptKey) private var showTranscript = true

    var body: some View {
        VStack(spacing: 0) {
            // Help on a card or a story has no stage, no clock and nothing to turn off here: the top row's Back and Done do that.
            if model.talk == nil {
                Group {
                    if model.isLearn {
                        LearnProgressView(model: model)
                    } else {
                        ClockView(snapshot: model.snapshot, tone: model.clockTone, plannedMinutes: model.setup.durationMinutes)
                    }
                }
                .padding(.horizontal, 20)
                .padding(.top, 18)
            }
            InterviewerTile(
                name: model.setup.interviewerName, strictness: model.setup.strictness,
                state: model.snapshot.interviewer, candidateSpeaking: model.snapshot.candidateSpeaking,
                level: model.microphoneLevel, voice: model.voiceLevel, isDemo: model.isDemo, isMentor: model.isLearn)
                .padding(.top, model.talk != nil ? 40 : showTranscript ? 26 : 52)
            // Room for about seven lines above the transcript, the whole panel without it.
            // While Sam speaks, about seven lines above the transcript (the whole panel without
            // it); once he stops, room for a long line (the intro is ~9) to be read whole.
            CaptionView(
                line: model.caption, heard: model.snapshot.heardOfLine, enabled: model.captionsShown,
                finished: model.snapshot.interviewer != .speaking,
                maxHeight: showTranscript ? 170 : 420, finishedMaxHeight: showTranscript ? 280 : 420,
                // Over the transcript the place is kept whether a line is up or not, so its header doesn't jump every time a line ends.
                keptHeight: showTranscript ? 170 : 48)
                .padding(.horizontal, 22)
                .padding(.top, 14)
                // Served before the transcript, so a long line has its height and never runs over the transcript's header.
                .layoutPriority(1)
            if let mention = model.drawingMention {
                BoardMention(text: mention, prominent: model.panel.boardNewsWaits) { model.showPane(.board) }
                    .padding(.top, 8)
                    .transition(.opacity.combined(with: .scale(scale: 0.96)))
            }
            if let notice = model.notice {
                NoticeCard(notice: notice) { model.dismiss(notice) }
                    .padding(.horizontal, 14)
                    .padding(.top, 10)
            }
            if model.showsSpeakersHint {
                SpeakersHint()
                    .padding(.horizontal, 22)
                    .padding(.top, 8)
            }
            if !showTranscript { Spacer(minLength: 0) }
            Hairline()
                .padding(.top, showTranscript ? 14 : 0)
            TranscriptHeader(expanded: $showTranscript)
                .padding(.horizontal, 16)
            if showTranscript {
                TranscriptView(items: model.transcriptItems, interviewerName: model.setup.interviewerName, learn: model.isLearn, format: model.format,
                               round: model.designRound)
                    .transition(.opacity)
            }
        }
        .animation(.easeInOut(duration: 0.25), value: showTranscript)
        .animation(.easeOut(duration: 0.2), value: model.showsSpeakersHint)
        .animation(.easeOut(duration: 0.2), value: model.drawingMention)
        .animation(.easeOut(duration: 0.2), value: model.panel.boardNewsWaits)
        .onAppear { if model.usesMicrophone { model.route.start() } }
        .onDisappear { model.route.stop() }
    }
}

/// Voice mode on speakers: one quiet line, since an echo of the interviewer can be taken for
/// the candidate. Gone as soon as headphones go in.
struct SpeakersHint: View {
    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 6) {
            Image(systemName: "headphones").font(.ui(11))
            Text(OutputRouteWatcher.roomHint).font(.ui(11))
        }
        .foregroundStyle(Palette.label3)
        .frame(maxWidth: .infinity, alignment: .center)
        .multilineTextAlignment(.center)
        .help(OutputRouteWatcher.advice(for: .speakers))
    }
}

/// Under the caption while the interviewer's drawing waits on a board that isn't on screen: what
/// happened and the key that shows it. A click shows the board. Prominent (filled with the
/// accent) while the board waits for the candidate to stop typing.
struct BoardMention: View {
    let text: String
    var prominent = false
    let show: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: show) {
            HStack(spacing: 7) {
                Image(systemName: "pencil.and.scribble")
                    .font(.ui(11, .semibold))
                Text(text)
                    .font(.ui(12, prominent ? .semibold : .medium))
                Text("⌘2")
                    .font(.mono(10.5, .medium))
                    .padding(.horizontal, 5)
                    .frame(height: 17)
                    .background(prominent ? Palette.onAccent.opacity(0.18) : Palette.accentTint,
                                in: RoundedRectangle(cornerRadius: 4, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 4, style: .continuous)
                        .strokeBorder(prominent ? Palette.onAccent.opacity(0.35) : Palette.accentRing, lineWidth: 1))
            }
            .foregroundStyle(prominent ? Palette.onAccent : Palette.accentText)
            .padding(.leading, 10)
            .padding(.trailing, 6)
            .frame(height: 26)
            .background {
                if prominent {
                    Capsule()
                        .fill(Palette.accentGradient)
                        .brightness(hovering ? 0.06 : 0)
                        .shadow(color: Palette.accent.opacity(0.35), radius: 6, y: 2)
                } else {
                    Capsule().fill(hovering ? Palette.accentTint.opacity(1.6) : Palette.accentTint)
                }
            }
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help(prominent ? "Show the board (⌘2); it opens when you stop typing" : "Show the board (⌘2)")
        .accessibilityLabel("\(text). Show the board")
    }
}

/// "44:37 left of 45 min" in mono, and under it a thin bar of the time used: the brand
/// gradient, amber at 10 minutes and red at 5, never blinking.
struct ClockView: View {
    let snapshot: EngineSnapshot
    let tone: ClockTone
    let plannedMinutes: Double

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(Format.clock(snapshot.remaining))
                .font(.mono(30, .regular))
                .tracking(-0.8)
                .foregroundStyle(Self.color(tone))
                .contentTransition(.numericText(countsDown: true))
                .animation(.easeInOut(duration: 0.6), value: tone)
            Text(caption)
                .font(.ui(11.5, .medium))
                .foregroundStyle(tone == .critical ? Palette.negative : Palette.label3)
                .padding(.top, 4)
            GeometryReader { proxy in
                ZStack(alignment: .leading) {
                    Capsule().fill(Palette.fill)
                    Capsule()
                        .fill(barStyle)
                        .frame(width: max(3, proxy.size.width * used))
                }
            }
            .frame(height: 3)
            .padding(.top, 12)
            .animation(.easeInOut(duration: 0.6), value: tone)
        }
        .accessibilityElement(children: .combine)
        .accessibilityLabel("\(Format.clock(snapshot.remaining)) left")
    }

    /// The share of the booked time already spent, 0…1.
    private var used: CGFloat {
        let total = plannedMinutes * 60
        guard total > 0 else { return 0 }
        return CGFloat(min(max(1 - snapshot.remaining / total, 0), 1))
    }

    private var barStyle: AnyShapeStyle {
        switch tone {
        case .normal: AnyShapeStyle(Palette.brandGradient)
        case .warning: AnyShapeStyle(Palette.warning)
        case .critical: AnyShapeStyle(Palette.negative)
        }
    }

    private var caption: String {
        if snapshot.isPaused { return "paused" }
        return tone == .critical ? "left · start wrapping up" : "left of \(Int(plannedMinutes)) min"
    }

    static func color(_ tone: ClockTone) -> Color {
        switch tone {
        case .normal: Palette.label
        case .warning: Palette.warning
        case .critical: Palette.negative
        }
    }
}

/// Learn's top of the panel, where the interview's countdown is: the stage you're at in large
/// type with what it's for, and a bar of the six stages. No clock unless asked for: the timer
/// button shows the time spent beside the stage, never coloured, never counting down. The interview's amber and red have no meaning here.
struct LearnProgressView: View {
    @Bindable var model: InterviewModel

    private var stage: LearnStage { LearnStage(model.snapshot.phase) }
    private var designStage: DesignStage? { model.isDesign ? DesignStage(model.snapshot.phase) : nil }
    private var title: String {
        if let lesson = model.lesson { return LessonStepList.heading(lesson) }
        return designStage?.title(model.designRound) ?? stage.title
    }
    private var detail: String { designStage.map { $0.detail(model.designRound) } ?? stage.detail }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .firstTextBaseline, spacing: 8) {
                Text(title)
                    .display(26, .bold)
                    .foregroundStyle(Palette.label)
                    .contentTransition(.opacity)
                Spacer(minLength: 8)
                if model.isHelp {
                    // Help's way back to the practice, with the code as it is. The practice has its own timer.
                    Button("Turn off help") { model.helpActions?.turnOff() }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .help(model.helpBackTip)
                } else {
                Button {
                    withAnimation(.easeInOut(duration: 0.2)) { model.showsLearnTimer.toggle() }
                } label: {
                    HStack(spacing: 5) {
                        Image(systemName: "timer").font(.ui(11, .semibold))
                        if let time = model.clockText {
                            Text(time)
                                .font(.mono(12, .medium))
                                .contentTransition(.numericText())
                        }
                    }
                    .foregroundStyle(model.showsLearnTimer ? Palette.label : Palette.label3)
                    .padding(.horizontal, 7)
                    .frame(height: 22)
                    .background(model.showsLearnTimer ? Palette.raised : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                    .contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help(model.showsLearnTimer ? "Hide the timer" : "Show how long you've been at it (there's no time limit)")
                .accessibilityLabel(model.showsLearnTimer ? "Hide the timer" : "Show the timer")
                }
            }
            // A walkthrough's steps say what each is for, so only a pause has a line here.
            if model.lesson == nil || model.snapshot.isPaused {
                Text(model.snapshot.isPaused ? "paused" : detail)
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                    .padding(.top, 4)
            }
            if let lesson = model.lesson {
                // A walkthrough: its steps in place of the stages, each one a way to go there.
                LessonStepList(lesson: lesson, enabled: model.isLive && model.stepsNow) { model.pickStep($0) }
                    .padding(.top, 10)
            } else {
                HStack(spacing: 3) {
                    ForEach(0..<(model.isDesign ? DesignStage.allCases.count : LearnStage.allCases.count), id: \.self) { step in
                        let current = designStage?.rawValue ?? stage.index
                        Capsule()
                            .fill(step <= current ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(Palette.fill))
                            .opacity(step == current ? 1 : step < current ? 0.55 : 1)
                    }
                }
                .frame(height: 3)
                .padding(.top, 12)
                .animation(.easeInOut(duration: 0.6), value: stage)
            }
        }
        .accessibilityElement(children: .contain)
        .accessibilityLabel(model.lesson == nil ? "Stage: \(title)" : title)
    }
}

/// A walkthrough's lesson plan beside the board: every step on one line, the one being taught on the accent's tint, the ones
/// taught with the green dot the stage track gives a done stage. A click on a step takes the lesson there. A long plan
/// scrolls within a few rows, kept on the step being taught.
struct LessonStepList: View {
    let lesson: LessonProgress
    var enabled = true
    let pick: (Int) -> Void
    @State private var hovered: Int?

    static let rowHeight: CGFloat = 24
    static let visibleRows: CGFloat = 6

    /// The panel's large line: "Step 4 of 12", or how many steps there are before the first.
    static func heading(_ lesson: LessonProgress) -> String { heading(steps: lesson.titles.count, current: lesson.current) }

    static func heading(steps: Int, current: Int?) -> String {
        guard let current else { return "\(steps) steps" }
        return "Step \(current + 1) of \(steps)"
    }

    enum Place { case done, current, ahead }

    static func place(_ index: Int, current: Int?) -> Place {
        guard let current else { return .ahead }
        return index < current ? .done : index == current ? .current : .ahead
    }

    var body: some View {
        ScrollViewReader { reader in
            ScrollView(.vertical) {
                VStack(spacing: 1) {
                    ForEach(Array(lesson.titles.enumerated()), id: \.offset) { index, title in
                        row(index, title).id(index)
                    }
                }
            }
            .scrollIndicators(.automatic)
            .frame(maxHeight: Self.rowHeight * Self.visibleRows + 5)
            .fixedSize(horizontal: false, vertical: true)
            .onAppear { if let current = lesson.current { reader.scrollTo(current, anchor: .center) } }
            .onChange(of: lesson.current) { _, current in
                guard let current else { return }
                withAnimation(.easeInOut(duration: 0.3)) { reader.scrollTo(current, anchor: .center) }
            }
        }
        .animation(.easeInOut(duration: 0.3), value: lesson.current)
    }

    private func row(_ index: Int, _ title: String) -> some View {
        let place = Self.place(index, current: lesson.current)
        let shape = RoundedRectangle(cornerRadius: 6, style: .continuous)
        return Button { pick(index) } label: {
            HStack(spacing: 8) {
                ZStack {
                    if place == .done {
                        Circle().fill(Palette.positive).frame(width: 5, height: 5)
                    } else {
                        Text("\(index + 1)")
                            .font(.mono(10.5, place == .current ? .semibold : .medium))
                            .foregroundStyle(place == .current ? Palette.accentText : Palette.label3)
                    }
                }
                .frame(width: 16)
                Text(title)
                    .font(.ui(12, place == .current ? .semibold : .medium))
                    .foregroundStyle(place == .current ? Palette.label : place == .done ? Palette.label2 : Palette.label3)
                    .lineLimit(1)
                    .truncationMode(.tail)
                Spacer(minLength: 0)
            }
            .padding(.horizontal, 6)
            .frame(height: Self.rowHeight)
            .background {
                if place == .current {
                    shape.fill(Palette.accentTint)
                } else if hovered == index, enabled {
                    shape.fill(Palette.fill)
                }
            }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .disabled(!enabled)
        .onHover { hovered = $0 ? index : (hovered == index ? nil : hovered) }
        .help(title)
        .accessibilityLabel("Step \(index + 1): \(title)")
        .accessibilityAddTraits(place == .current ? .isSelected : [])
    }
}

/// Sam's orb with the name, the role and what Sam is doing now.
struct InterviewerTile: View {
    let name: String
    let strictness: Strictness
    let state: InterviewerState
    var candidateSpeaking = false
    var level: Double = 0
    var voice: VoiceLevelMeter?
    var isDemo = false
    /// Learn: "Mentor", with no strictness (Learn has none).
    var isMentor = false
    /// The orb's size: the interview room's 120, or a Codebase room's smaller call, whose name is set smaller with it.
    var orbSize: CGFloat = 120
    /// What the pill says in place of the mood's word (a Codebase call's "can't hear you" while muted).
    var status: String? = nil
    /// Muted: the pill in the end colour, as the dock's microphone button is.
    var muted = false

    var body: some View {
        let large = orbSize >= 120
        VStack(spacing: 0) {
            SamOrb(mood: mood, size: orbSize, level: level, voice: voice)
            Text(name)
                .font(.ui(large ? 17 : 15, .semibold))
                .tracking(-0.3)
                .foregroundStyle(Palette.label)
                .padding(.top, large ? 24 : 16)
            Text((isMentor ? "Mentor" : "Interviewer · \(Format.strictness(strictness))") + (isDemo ? " · scripted demo" : ""))
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .padding(.top, 3)
            HStack(spacing: 6) {
                Circle().fill(muted ? Palette.end : Palette.accentText).frame(width: 6, height: 6)
                Text(words)
            }
            .font(.ui(11, .semibold))
            .foregroundStyle(muted ? Palette.end : Palette.accentText)
            .padding(.horizontal, 9)
            .frame(height: 22)
            .background(muted ? Palette.endFill : Palette.accentTint, in: Capsule())
            .padding(.top, large ? 10 : 8)
            .contentTransition(.opacity)
            .animation(.easeOut(duration: 0.25), value: mood)
        }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("\(name), \(words.lowercased())")
    }

    private var mood: SamOrb.Mood { SamOrb.Mood(state, candidateSpeaking: candidateSpeaking) }
    private var words: String { status ?? Self.describe(mood) }

    static func describe(_ mood: SamOrb.Mood) -> String {
        switch mood {
        case .speaking: "Speaking"
        case .thinking: "Thinking"
        case .hearing: "Hears you"
        case .listening, .idle: "Listening"
        }
    }
}

/// The interviewer's current line as text, centred, in full. Not a bubble. It used to stop at
/// three lines and cut the start off, so a long line lost its beginning ("…wn words"); now it
/// grows to `maxHeight` and then scrolls, following the newest words as they arrive.
private struct CaptionView: View {
    let line: TranscriptEntry?
    let heard: String?
    let enabled: Bool
    let finished: Bool
    let maxHeight: CGFloat
    let finishedMaxHeight: CGFloat
    let keptHeight: CGFloat

    var body: some View {
        FollowingCaption(
            text: line?.text ?? " ", font: .ui(16, .medium), lineSpacing: 4, maxHeight: maxHeight,
            finished: finished, finishedMaxHeight: finishedMaxHeight, heard: heard)
            .tracking(-0.15)
            .frame(maxWidth: .infinity, minHeight: keptHeight, alignment: .top)
            .opacity(line == nil ? 0 : 1)
            .animation(.easeInOut(duration: 0.2), value: line?.id)
            .accessibilityLabel(line.map { "Caption: \($0.text)" } ?? "")
            .accessibilityHidden(!enabled)
    }
}

/// A caption shown whole: as tall as its text up to `maxHeight` (nil: whatever the parent
/// offers), then scrolling.
///
/// While the line is spoken it follows the voice, not the text: each sentence arrives as it is
/// sent to the voice, seconds before it is said, so following the newest text left Sam's first
/// sentence faded under the top edge while he was still saying it. `heard`
/// is the playback's estimate of the words said so far; they are drawn at full strength, the
/// rest dimmed, and the scroll keeps the spoken position about two thirds of the way down.
/// Without `heard` (no voice), it follows the newest text.
///
/// Once the line is `finished` (Sam stopped speaking) it may grow to `finishedMaxHeight`, and if
/// it still doesn't fit it goes back to its start, so a long line can be read from the beginning.
///
/// No fade at the edges: it made the line leaving the
/// top look blurred rather than scrolled away.
struct FollowingCaption: View {
    let text: String
    let font: Font
    let lineSpacing: CGFloat
    let maxHeight: CGFloat?
    var finished = false
    var finishedMaxHeight: CGFloat? = nil
    var heard: String? = nil
    /// Centred under the orb; a Codebase call's bar and its orb-beside layout set it leading.
    var alignment: TextAlignment = .center
    @State private var textHeight: CGFloat = 0
    @State private var heardHeight: CGFloat = 0
    /// One line's height in this font, measured, so scrolling moves by whole lines.
    @State private var lineHeight: CGFloat = 0
    /// `finished` as the layout uses it, changed in the same animation as the scroll back to
    /// the start. Growing and scrolling on separate animations (one deferred a frame) stuttered
    /// when Sam stopped.
    @State private var expanded = false
    @State private var position = ScrollPosition(edge: .top)

    /// From one line's top to the next one's.
    private var pitch: CGFloat { lineHeight + lineSpacing }

    /// The box's height cap, rounded down to whole lines so the bottom line is never sliced.
    private func cap(_ height: CGFloat) -> CGFloat {
        guard pitch > 0 else { return height }
        let rows = max(1, ((height + lineSpacing) / pitch).rounded(.down))
        return rows * pitch - lineSpacing
    }

    private var limit: CGFloat? { (expanded ? (finishedMaxHeight ?? maxHeight) : maxHeight).map(cap) }

    /// The part already said, when it is a real prefix of the line.
    private var spoken: String? {
        guard !finished, let heard, text.hasPrefix(heard) else { return nil }
        return heard
    }

    private var styled: AttributedString {
        guard let spoken else { return AttributedString(text) }
        var said = AttributedString(spoken)
        said.foregroundColor = Palette.label
        var rest = AttributedString(String(text.dropFirst(spoken.count)))
        rest.foregroundColor = Palette.label3
        return said + rest
    }

    var body: some View {
        GeometryReader { outer in
            let visible = limit ?? cap(outer.size.height)
            ScrollView(.vertical) {
                lines(styled)
                    .background(GeometryReader { inner in
                        Color.clear.preference(key: CaptionHeightKey.self, value: inner.size.height)
                    })
                    // The heard part laid out the same way, invisible, to know how far down the
                    // voice is; and one line, to know how far a line is.
                    .overlay(alignment: .top) {
                        ZStack(alignment: .top) {
                            if let spoken {
                                lines(AttributedString(spoken.isEmpty ? " " : spoken))
                                    .background(GeometryReader { inner in
                                        Color.clear.preference(key: HeardHeightKey.self, value: inner.size.height)
                                    })
                            }
                            lines(AttributedString(" "))
                                .background(GeometryReader { inner in
                                    Color.clear.preference(key: CaptionLineHeightKey.self, value: inner.size.height)
                                })
                        }
                        .hidden()
                    }
            }
            .scrollPosition($position)
            .scrollIndicators(.never)
            .scrollBounceBehavior(.basedOnSize)
            .onChange(of: heardHeight) { follow(visible: visible, animated: true) }
            .onChange(of: text) { old, new in
                // A new line starts at its top; a growing one keeps following.
                if !new.hasPrefix(old) { position.scrollTo(edge: .top) } else { follow(visible: visible, animated: true) }
            }
            .onChange(of: finished) {
                withAnimation(.easeInOut(duration: 0.3)) {
                    expanded = finished
                    if finished { position.scrollTo(edge: .top) } else { follow(visible: visible, animated: false) }
                }
            }
        }
        .frame(height: limit.map { min(textHeight, $0) })
        .onPreferenceChange(CaptionHeightKey.self) { textHeight = $0 }
        .onPreferenceChange(HeardHeightKey.self) { heardHeight = $0 }
        .onPreferenceChange(CaptionLineHeightKey.self) { lineHeight = $0 }
        .onAppear { expanded = finished }
    }

    private func lines(_ content: AttributedString) -> some View {
        Text(content)
            .font(font)
            .lineSpacing(lineSpacing)
            .foregroundStyle(Palette.label)
            .multilineTextAlignment(alignment)
            .fixedSize(horizontal: false, vertical: true)
            .frame(maxWidth: .infinity, alignment: alignment == .center ? .center : .leading)
    }

    /// Keeps the voice's position in view: the line being said about two thirds down, never
    /// past the end, moving by whole lines so the top line is never sliced. With no voice to
    /// follow, the newest text.
    private func follow(visible: CGFloat, animated: Bool) {
        guard !finished else { return }
        let bottom = max(0, textHeight - visible)
        var target = spoken == nil ? bottom : min(bottom, max(0, heardHeight - visible * 0.67))
        if pitch > 0 { target = min(bottom, (target / pitch).rounded(.up) * pitch) }
        if animated {
            withAnimation(.easeOut(duration: 0.25)) { position.scrollTo(y: target) }
        } else {
            position.scrollTo(y: target)
        }
    }
}

private struct CaptionLineHeightKey: PreferenceKey {
    static let defaultValue: CGFloat = 0
    static func reduce(value: inout CGFloat, nextValue: () -> CGFloat) { value = max(value, nextValue()) }
}

private struct HeardHeightKey: PreferenceKey {
    static let defaultValue: CGFloat = 0
    static func reduce(value: inout CGFloat, nextValue: () -> CGFloat) { value = max(value, nextValue()) }
}

private struct CaptionHeightKey: PreferenceKey {
    static let defaultValue: CGFloat = 0
    static func reduce(value: inout CGFloat, nextValue: () -> CGFloat) { value = max(value, nextValue()) }
}

/// A message from the engine (a failed model call, the microphone stopped): for the person at
/// the Mac, not interview content, so it isn't hidden in the debug drawer.
private struct NoticeCard: View {
    let notice: EngineNotice
    let dismiss: () -> Void

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Image(systemName: "exclamationmark.triangle.fill").foregroundStyle(Palette.warning)
            Text(notice.message)
                .font(.ui(12))
                .foregroundStyle(Palette.label)
                .frame(maxWidth: .infinity, alignment: .leading)
                .textSelection(.enabled)
            Button(action: dismiss) { Image(systemName: "xmark").font(.ui(10, .semibold)) }
                .buttonStyle(.plain)
                .foregroundStyle(Palette.label2)
        }
        .padding(10)
        .background(Palette.warningFill, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
    }
}

/// "⌄ Transcript        ⌘T".
struct TranscriptHeader: View {
    @Binding var expanded: Bool

    var body: some View {
        Button {
            expanded.toggle()
        } label: {
            HStack(spacing: 8) {
                Image(systemName: "chevron.down")
                    .font(.ui(9.5, .bold))
                    .rotationEffect(.degrees(expanded ? 0 : -90))
                    .foregroundStyle(Palette.label3)
                Text("Transcript")
                    .font(.ui(12, .semibold))
                    .foregroundStyle(Palette.label)
                Spacer()
                KeyHint("⌘T")
            }
            .frame(height: 40)
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .accessibilityLabel(expanded ? "Collapse transcript" : "Expand transcript")
    }
}

/// The conversation so far: from just under its header while it fits, then newest at the bottom with older lines fading out under the top edge.
struct TranscriptView: View {
    let items: [TranscriptItem]
    let interviewerName: String
    /// Learn: dividers name Learn's stages (`LearnStage`).
    var learn = false
    var format = SessionFormat.coding
    var round = DesignRound.hld

    var body: some View {
        ScrollViewReader { proxy in
            ScrollView {
                LazyVStack(alignment: .leading, spacing: 0) {
                    ForEach(items) { item in
                        switch item {
                        case .line(let entry):
                            TranscriptLine(entry: entry, interviewerName: interviewerName)
                                .id(item.id)
                        case .phase(let phase, _):
                            PhaseDivider(phase: phase, learn: learn, format: format, round: round).id(item.id)
                        }
                    }
                }
                .padding(.horizontal, 16)
                .padding(.top, 18)
                .padding(.bottom, 14)
            }
            .defaultScrollAnchor(.bottom, for: .initialOffset)
            .defaultScrollAnchor(.bottom, for: .sizeChanges)
            .defaultScrollAnchor(.top, for: .alignment)
            .mask {
                VStack(spacing: 0) {
                    // No taller than the space above the first line, which is never faded.
                    LinearGradient(colors: [.clear, .black], startPoint: .top, endPoint: .bottom).frame(height: 18)
                    Rectangle()
                }
            }
            .onChange(of: items.last?.id) { _, id in
                guard let id else { return }
                withAnimation(.easeOut(duration: 0.2)) { proxy.scrollTo(id, anchor: .bottom) }
            }
        }
    }
}

/// One spoken line ("Sam  6:12", then the text) or a test-run event.
struct TranscriptLine: View {
    let entry: TranscriptEntry
    let interviewerName: String
    var highlighted = false

    var body: some View {
        Group {
            switch entry.speaker {
            case .event:
                let event = TranscriptEvent(entry.text)
                HStack(alignment: .firstTextBaseline, spacing: 8) {
                    Image(systemName: event.systemImage)
                        .font(.ui(12))
                        .foregroundStyle(event.passed == true ? Palette.positive : event.passed == false ? Palette.negative : Palette.label3)
                    Text(event.text)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                    Spacer(minLength: 6)
                    Text(Format.clock(entry.start))
                        .font(.mono(10.5))
                        .foregroundStyle(Palette.label3)
                }
                .padding(.vertical, 6)
            case .interviewer, .candidate:
                VStack(alignment: .leading, spacing: 3) {
                    HStack(spacing: 7) {
                        Text(entry.speaker == .interviewer ? interviewerName : "You")
                            .font(.ui(11, .semibold))
                            .foregroundStyle(entry.speaker == .interviewer ? Palette.accentText : Palette.label2)
                        Text(Format.clock(entry.start))
                            .font(.mono(10.5))
                            .foregroundStyle(Palette.label3)
                    }
                    Text(entry.text + (entry.interrupted ? "…" : ""))
                        .font(.ui(12.5))
                        .lineSpacing(3)
                        .foregroundStyle(entry.speaker == .interviewer ? Palette.label : Palette.label2)
                        .textSelection(.enabled)
                        .help(entry.interrupted ? "Cut off. Planned: \(entry.plannedText ?? entry.text)" : "")
                }
                .padding(.vertical, 7)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .padding(.horizontal, highlighted ? 8 : 0)
        .background(highlighted ? Palette.accentTint : .clear, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
    }
}

/// "─── Approach ───": where a phase began.
private struct PhaseDivider: View {
    let phase: Phase
    var learn = false
    var format = SessionFormat.coding
    var round = DesignRound.hld

    var body: some View {
        HStack(spacing: 10) {
            Hairline()
            SectionLabel(format == .systemDesign ? DesignStage(phase).title(round) : format == .build ? phase.name(for: .build)
                         : learn ? LearnStage(phase).title : phase == .clarify ? "Clarify" : phase.displayName)
                .fixedSize()
            Hairline()
        }
        .padding(.vertical, 10)
    }
}

/// A transcript event in words: "[ran the tests: 24/24 passed]" → "You ran the tests ·
/// 24 of 24 passed".
struct TranscriptEvent: Equatable {
    var text: String
    var systemImage: String
    /// For test runs: whether everything passed.
    var passed: Bool?

    init(_ raw: String) {
        let body = raw.trimmingCharacters(in: CharacterSet(charactersIn: "[] "))
        let prefix = "ran the tests: "
        if body.hasPrefix(prefix) {
            let result = String(body.dropFirst(prefix.count))
            let numbers = result.split(whereSeparator: { !$0.isNumber }).compactMap { Int($0) }
            text = "You ran the tests · " + result.replacing(#/(\d+)\/(\d+)/#) { "\($0.1) of \($0.2)" }
            passed = result.first?.isNumber == true && numbers.count >= 2 && numbers[0] == numbers[1]
            systemImage = passed == true ? "checkmark.circle.fill" : "xmark.circle.fill"
        } else {
            text = body.prefix(1).uppercased() + body.dropFirst()
            systemImage = "info.circle"
            passed = nil
        }
    }
}
