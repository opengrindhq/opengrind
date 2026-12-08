import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession

/// A Codebase Interview in the Codebase room: the room's `CodebaseSession` keeps the project, the phases,
/// the assistant and the work log, as in Practice; an `InterviewSession` on the question's `codebase` format runs the interviewer.
/// This keeps the two in step: every work log line and every Run goes to the interviewer, in order, and every line said goes
/// into the work log, so the report cites one record.
///
/// Help in an On your own room is the same link to a help session: the teacher hears the work and the runs the same
/// way, but what is said stays in the help session's own transcript, never the attempt's work log, and its end saves that session.
@MainActor @Observable
final class CodebaseInterviewLink {
    let interview: InterviewSession
    @ObservationIgnored let codebase: CodebaseSession
    /// A help session, not an Interview.
    let isHelp: Bool
    /// What was said, as the engine's newest snapshot has it.
    private(set) var transcript: [TranscriptEntry] = []
    private(set) var remaining: TimeInterval = 60 * 60
    private(set) var interviewer: InterviewerState = .idle
    private(set) var phase: Phase = .notStarted
    /// The voice's model failed: help is paused until it is tried again or turned off.
    private(set) var talkerFailure: ModelFailure?
    private(set) var isRetrying = false
    private(set) var ended = false
    /// What is typed to the interviewer and not sent yet.
    var draft = ""
    /// The engine's newest snapshot, for the call: the caption, the levels, who is speaking, the time spent.
    private(set) var snapshot = EngineSnapshot()
    /// The session's state, for the call's microphone: whether it is muted, the talk key and whether that is held.
    private(set) var state: SessionState?
    /// The live caption, as the interview room's: ⇧⌘C and the dock's button switch it (talk and read keeps it).
    var showCaptions: Bool
    /// The transcript under the call, folded with ⌘T; remembered with the interview room's.
    private(set) var showTranscript: Bool
    /// Where an Interview With AI's right column is: the call open, both open, or the assistant open with the call as a bar.
    var column: CodebaseColumnState = .call
    /// Tours only: draw the call as another mode would look. The session's own mode never changes, so nothing opens the microphone
    /// or plays audio.
    var previewMode: IOMode?
    /// The round's steps from its dossier's minutes for this format (intro, each phase, wrap-up); empty for help, which has no clock.
    let steps: [CodebaseCallPlan.Step]
    /// When each step of the plan was first reached, in interview seconds.
    private(set) var stepStarts: [TimeInterval] = []

    @ObservationIgnored private var chain: Task<Void, Never>?
    @ObservationIgnored private var snapshots: Task<Void, Never>?
    @ObservationIgnored private var states: Task<Void, Never>?
    /// Hold to talk's presses, in order: a quick press and release can't overtake each other.
    @ObservationIgnored private var talkQueue: AsyncStream<Bool>.Continuation?
    @ObservationIgnored private var talks: Task<Void, Never>?
    /// How much of the transcript is already in the work log.
    @ObservationIgnored private var said = 0

    init(interview: InterviewSession, codebase: CodebaseSession, isHelp: Bool = false) {
        self.interview = interview
        self.codebase = codebase
        self.isHelp = isHelp
        showCaptions = interview.settings.showCaptions
        showTranscript = UserDefaults.standard.object(forKey: RoomDefaults.showTranscriptKey) as? Bool ?? true
        if !isHelp, let round = interview.setup.problem.codebaseRound {
            steps = CodebaseCallPlan.steps(phases: round.phases, minutes: round.minutes)
        } else {
            steps = []
        }
        codebase.onLine = { [weak self] line in self?.tell(line) }
        let updates = interview.snapshotUpdates()
        snapshots = Task { [weak self] in
            for await snapshot in updates {
                guard let self else { return }
                self.take(snapshot)
            }
            self?.ended = true
        }
        let changes = interview.stateUpdates()
        states = Task { [weak self] in
            for await state in changes {
                guard let self else { return }
                self.state = state
            }
        }
        let (presses, continuation) = AsyncStream.makeStream(of: Bool.self)
        talkQueue = continuation
        talks = Task { [interview] in
            for await held in presses { await interview.setTalkHeld(held) }
        }
    }

    /// The interviewer's lines, and the candidate's typed ones, as the pane shows them.
    var lines: [TranscriptEntry] { transcript.filter { $0.speaker != .event && !$0.text.isEmpty } }

    // MARK: - The call

    /// The interviewer's name from settings (the teacher's in help).
    var name: String { interview.setup.interviewerName }
    var presentedMode: IOMode { previewMode ?? interview.setup.mode }
    var usesMicrophone: Bool { presentedMode.hearsSpeech }
    var usesTypedInput: Bool { !presentedMode.hearsSpeech }
    var interviewerSpeaks: Bool { presentedMode.speaksAloud }
    /// Talk and read: the replies are only text, so the caption is how they arrive and the captions switch doesn't hide it.
    var readsReplies: Bool { presentedMode == .voiceInTextOut }
    var captionsShown: Bool { showCaptions || readsReplies }

    var isLive: Bool {
        guard !ended, let state, case .running = state.status else { return false }
        return true
    }

    var isMuted: Bool { state?.isMicrophoneMuted ?? false }
    /// The key held to talk, when this round listens only while it is held.
    var talkKey: TalkKey? { usesMicrophone ? state?.talkKey : nil }
    var isTalkHeld: Bool { state?.isTalkHeld ?? false }

    /// The dock's meter: the microphone's level as the engine last reported it, nought when muted or when the microphone isn't the input.
    var microphoneLevel: Double {
        guard usesMicrophone, !isMuted else { return 0 }
        return Double(min(1, max(0, snapshot.inputLevel)))
    }

    /// The interviewer line to caption now, as the interview room's.
    var caption: TranscriptEntry? {
        guard captionsShown else { return nil }
        return Captions.current(transcript: transcript, interviewer: interviewer, elapsed: snapshot.elapsed, lingers: !readsReplies)
    }

    /// The interviewer's last line, for the bar's one line.
    var lastSaid: TranscriptEntry? { lines.last { $0.speaker == .interviewer } }

    /// The clock's plan; nil for help, which has no clock.
    var plan: CodebaseCallPlan? {
        steps.isEmpty ? nil : CodebaseCallPlan(steps: steps, starts: stepStarts, elapsed: snapshot.elapsed)
    }

    /// ⌘M and the dock's microphone button.
    func toggleMute() {
        guard isLive, usesMicrophone else { return }
        let muted = !isMuted
        let interview = interview
        Task { await interview.setMicrophoneMuted(muted) }
    }

    /// The talk key or the dock's hold button went down or up. Ignored without push-to-talk; while muted the session ignores it too.
    func setTalkHeld(_ held: Bool) {
        guard isLive, talkKey != nil else { return }
        talkQueue?.yield(held)
    }

    /// The transcript's own fold (its header), remembered.
    func toggleTranscript() {
        showTranscript.toggle()
        UserDefaults.standard.set(showTranscript, forKey: RoomDefaults.showTranscriptKey)
    }

    /// ⌘T: on the bar it opens the call; with both open the assistant folds, so the transcript has the room; with the call open the
    /// transcript folds or opens.
    func transcriptKey() {
        switch column {
        case .call:
            toggleTranscript()
        case .both:
            column = column.onTranscriptKey
            if !showTranscript { toggleTranscript() }
        case .assistant:
            column = column.onTranscriptKey
        }
    }

    private func take(_ snapshot: EngineSnapshot) {
        self.snapshot = snapshot
        if !steps.isEmpty {
            let step = CodebaseCallPlan.step(enginePhase: snapshot.phase, openPhases: codebase.progress.openCount, phaseCount: steps.count - 2)
            let starts = CodebaseCallPlan.noting(stepStarts, step: step, at: snapshot.elapsed)
            if starts != stepStarts { stepStarts = starts }
        }
        transcript = snapshot.transcript
        remaining = snapshot.remaining
        interviewer = snapshot.interviewer
        phase = snapshot.phase
        if snapshot.talkerFailure != talkerFailure { isRetrying = false }
        talkerFailure = snapshot.talkerFailure
        if snapshot.phase == .ended { ended = true }
        // Each finished line once, into the work log as a say line. Help's lines are its own session's.
        while !isHelp, said < transcript.count {
            let e = transcript[said]
            if e.speaker == .interviewer && e.end == nil { break }
            if e.speaker != .event, !e.text.isEmpty { codebase.say(e.speaker == .candidate ? .candidate : .interviewer, e.text) }
            said += 1
        }
    }

    /// One more step for the interviewer, after every step before it.
    private func then(_ step: @escaping @Sendable (InterviewSession) async -> Void) {
        let before = chain
        let interview = interview
        chain = Task { await before?.value; await step(interview) }
    }

    /// A work log line: to the interviewer, with the prompt's words for a prompt and the project as it is now. A run line waits
    /// for its result (`ran`), and a say line is the interviewer's own news.
    private func tell(_ line: CodebaseWorkLogLine) {
        switch line.action {
        case .say, .run: return
        default: break
        }
        var prompt: String?
        if case .prompt = line.action { prompt = codebase.chat.first { $0.id == line.id }?.prompt }
        let project = BuildProjectText.text(codebase.project)
        then { session in
            await session.codebaseWork(line, prompt: prompt)
            await session.codeChanged(project)
        }
    }

    /// The room's Run, once it has its result.
    func ran(_ run: CodebaseRun) {
        let passed = codebase.progress.passed
        let project = BuildProjectText.text(codebase.project)
        let line = codebase.log.lines.last { if case .run = $0.action { true } else { false } }
        then { session in
            if let line { await session.codebaseWork(line) }
            await session.codebaseRan(run.result, dossier: run.dossier, passedPhases: passed, project: project)
        }
    }

    /// Sends what is typed.
    func send() {
        let text = draft.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !text.isEmpty, !ended else { return }
        draft = ""
        then { await $0.send(text) }
    }

    func draftChanged() {
        then { await $0.draftActivity() }
    }

    /// Finish: the interview ends with no report of its own; the room writes the Codebase report from the work log.
    func end() async {
        _ = await finish()
    }

    /// Help's end: the session ends with no summary and is saved as kind help. Returns its History id, nil if it wasn't saved.
    func endHelp() async -> String? {
        await finish()
    }

    private func finish() async -> String? {
        await chain?.value
        var saved: String?
        do {
            saved = try await interview.end(generateReport: false).directory?.id
        } catch {
            Log.error("Ending the \(isHelp ? "help session" : "interview") failed: \(error.localizedDescription)", Log.interview)
        }
        // As the other rooms do: a session that ended badly is still where it was saving to.
        if saved == nil { saved = await interview.state.directory?.lastPathComponent }
        // The last lines land before the record is taken: the snapshot stream finishes once the interview has ended. A stream that
        // doesn't is given up on after a few seconds.
        if let snapshots {
            let waiter = Task { await snapshots.value }
            let timeout = Task { try? await Task.sleep(for: .seconds(3)); snapshots.cancel() }
            await waiter.value
            timeout.cancel()
        }
        ended = true
        codebase.onLine = nil
        talkQueue?.finish()
        states?.cancel()
        return saved
    }

    /// The failure card's Try again.
    func retryTalker() {
        guard talkerFailure != nil, !isRetrying else { return }
        isRetrying = true
        let interview = interview
        Task { await interview.retryTalker() }
    }
}

// MARK: - The call's rules

/// Where an Interview With AI's right column is (the call's designs, 2 Dec). The call never goes away:
/// - `call`: the call open, the assistant folded to its header at the foot (the default);
/// - `both`: both open, the call above without its transcript, a grip sharing the height;
/// - `assistant`: the assistant open, the call folded to a bar at the top.
enum CodebaseColumnState: Equatable {
    case call, both, assistant

    /// The call is drawn as its bar.
    var callIsBar: Bool { self == .assistant }
    /// The assistant is only its header.
    var assistantFolded: Bool { self == .call }

    /// The assistant's chevron, its field asked for, or the strip's Ask: the assistant takes the column and the call folds to its bar.
    var openingAssistant: CodebaseColumnState { self == .call ? .assistant : self }
    /// The assistant folds to its header: the call has the column again.
    var foldingAssistant: CodebaseColumnState { .call }
    /// The bar's chevron: the call opens above the assistant.
    var openingCall: CodebaseColumnState { self == .assistant ? .both : self }
    /// The call's chevron while both are open: it folds to its bar.
    var foldingCall: CodebaseColumnState { self == .both ? .assistant : self }
    /// ⌘T: the bar opens the call; with both open the assistant folds, so the transcript has the room; with the call open it stays (the
    /// transcript folds instead).
    var onTranscriptKey: CodebaseColumnState {
        switch self {
        case .assistant: .both
        case .both, .call: .call
        }
    }

    /// Both open: the call's share of the column's height, as the grip leaves it, kept between a quarter and two thirds.
    static func callShare(_ share: Double) -> Double { min(max(share, 0.25), 0.66) }
    static let defaultCallShare = 0.42
}

/// The call's clock with the round's plan (2 Dec): the minutes of this format's round as steps (intro, each phase, wrap-up), a thin bar
/// of them under the time, and the line for the step the round is on. A step past its plan gets a pale amber end and its line says so;
/// never red, never blinking.
struct CodebaseCallPlan: Equatable {
    struct Step: Equatable {
        let title: String
        let minutes: Double
    }

    struct Segment: Equatable {
        /// The step's planned minutes: its share of the bar's width.
        let weight: Double
        /// How much of it is used, 0…1, drawn in the brand gradient.
        let filled: Double
        /// The share at its end drawn pale amber, for the time past its plan; nought while on plan.
        let over: Double
    }

    let steps: [Step]
    /// When each step reached so far began, in interview seconds: one for each step up to the current one.
    let starts: [TimeInterval]
    let elapsed: TimeInterval

    /// The round's steps in its format: the intro, each phase it runs and the wrap-up, with the minutes the dossier gives them (the
    /// engine's time plan reads the same numbers, with the same floors).
    static func steps(phases: [CodebasePhase], minutes: [String: Double]) -> [Step] {
        let intro = Step(title: "Intro", minutes: max(minutes["intro"] ?? 5, 2))
        let wrap = Step(title: "Wrap-up", minutes: max(minutes["wrap-up"] ?? 5, 3))
        return [intro] + phases.map { Step(title: title(of: $0.kind), minutes: minutes[$0.id] ?? 10) } + [wrap]
    }

    /// A phase's word on the call's line: what kind of step it is, short enough for the narrow column.
    static func title(of kind: CodebasePhaseKind) -> String {
        switch kind {
        case .explain: "Explain"
        case .fix: "Fix"
        case .build: "Build"
        case .scale: "Scale"
        case .speedUp: "Speed up"
        }
    }

    /// The step the round is on: the intro until the engine leaves it (or a second phase opens), the newest open phase through the
    /// work, and the wrap-up once the engine is there.
    static func step(enginePhase: Phase, openPhases: Int, phaseCount: Int) -> Int {
        if enginePhase >= .followUps { return phaseCount + 1 }
        if enginePhase <= .clarify && openPhases <= 1 { return 0 }
        return max(1, min(openPhases, phaseCount))
    }

    /// The starts with `step` reached at `elapsed`: a step is noted once, when it is first seen, and a jump notes each step it passed.
    static func noting(_ starts: [TimeInterval], step: Int, at elapsed: TimeInterval) -> [TimeInterval] {
        var out = starts
        while out.count <= step { out.append(elapsed) }
        return out
    }

    /// The step the round is on.
    var current: Int { max(0, min(starts.count, steps.count) - 1) }

    /// Seconds spent in a step: up to the next one's start, or to now for the current one; nought for one not reached.
    func spent(_ index: Int) -> TimeInterval {
        guard index >= 0, index < starts.count, index < steps.count else { return 0 }
        let end = index + 1 < starts.count ? starts[index + 1] : elapsed
        return max(0, end - starts[index])
    }

    /// Whole minutes spent in a step, and its planned minutes.
    private func minutes(_ index: Int) -> (spent: Int, planned: Int) {
        (Int((spent(index) / 60).rounded(.down)), Int(steps[index].minutes.rounded()))
    }

    /// A step is past its plan once a whole minute more than planned is spent in it.
    func isOver(_ index: Int) -> Bool {
        guard index >= 0, index < steps.count, index < starts.count else { return false }
        let m = minutes(index)
        return m.spent > m.planned
    }

    var segments: [Segment] {
        steps.indices.map { index -> Segment in
            let planned = steps[index].minutes * 60
            let used = spent(index)
            let reached = index < starts.count
            let filled: Double = !reached ? 0 : index < current || planned <= 0 ? 1 : min(1, used / planned)
            let over: Double = isOver(index) ? min(0.5, (used - planned) / used) : 0
            return Segment(weight: steps[index].minutes, filled: filled, over: over)
        }
    }

    /// The current step is past its plan.
    var isOver: Bool { isOver(current) }

    /// "Explain · 4 of 10 min", or past its plan "Explain · 3 min past its 10".
    var stepLine: String? {
        guard current < steps.count else { return nil }
        let m = minutes(current)
        let title = steps[current].title
        return isOver ? "\(title) · \(m.spent - m.planned) min past its \(m.planned)" : "\(title) · \(m.spent) of \(m.planned) min"
    }

    /// The bar's shorter line: "Explain · 4/10", or past its plan "Explain · +3".
    var shortStepLine: String? {
        guard current < steps.count else { return nil }
        let m = minutes(current)
        let title = steps[current].title
        return isOver ? "\(title) · +\(m.spent - m.planned)" : "\(title) · \(m.spent)/\(m.planned)"
    }
}

/// What the call says about who is doing what (2 Dec).
enum CodebaseCallWords {
    /// Under the interviewer's name: "speaking", "thinking", "listening", "hears you", or "can't hear you" while muted (speaking and
    /// thinking still say so: they are true whatever the microphone does).
    static func state(_ interviewer: InterviewerState, candidateSpeaking: Bool, muted: Bool, ended: Bool) -> String {
        if ended { return "ended" }
        switch interviewer {
        case .speaking: return "speaking"
        case .thinking: return "thinking"
        case .listening, .idle: break
        }
        if muted { return "can't hear you" }
        return candidateSpeaking ? "hears you" : "listening"
    }

    /// The dock's line beside the microphone: "Sam is listening", "Sam hears you", "Sam is speaking"; "Muted" while muted.
    static func dockLine(name: String, _ interviewer: InterviewerState, candidateSpeaking: Bool, muted: Bool) -> String {
        if muted { return "Muted" }
        if candidateSpeaking { return "\(name) hears you" }
        switch interviewer {
        case .speaking: return "\(name) is speaking"
        case .thinking: return "\(name) is thinking"
        case .listening, .idle: return "\(name) is listening"
        }
    }

    /// The red status line over the dock while the microphone is muted.
    static func mutedLine(name: String) -> String { "You're muted. \(name) can't hear you." }
}
