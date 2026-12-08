import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// An online assessment as it goes: part 1's clock, the card between the parts, part 2's clock, the end. Each part is handed in once,
/// whoever asks first, the button or the clock at 0:00. The rooms do the work (`handInPart1`, `endPart2`); this keeps the time and
/// the order. Part 2's clock starts on the between card's button, not before.
@MainActor @Observable
final class AssessmentRun {
    enum Stage: Equatable {
        case part1, between, part2, ended
    }

    let id: UUID
    /// The coding language part 1 is written in.
    let language: CodeLanguage
    private(set) var stage = Stage.part1
    /// A hand-in or the end is under way: the buttons wait, and the clock's own hand-in doesn't come too.
    private(set) var isHandingIn = false
    /// Submit part 1's question is up.
    var isConfirmingHandIn = false
    /// Part 2's session, made at Start with everything it needs, opened by Start part 2.
    @ObservationIgnored var part2: CodebaseSession?
    /// Hands part 1 in: judges every test and saves the attempt; false when the save failed. Set by the app as the room opens.
    @ObservationIgnored var handInPart1: @MainActor () async -> Bool = { true }
    /// Ends part 2: Submit if it never was, then the save, and the room goes; false when the save failed.
    @ObservationIgnored var endPart2: @MainActor () async -> Bool = { true }
    /// The clock's wait for 0:00, while a part runs. Tests await it after moving their clock.
    @ObservationIgnored private(set) var timer: Task<Void, Never>?
    @ObservationIgnored let clock: any InterviewClock
    @ObservationIgnored private var partStartedAt: TimeInterval = 0

    init(id: UUID = UUID(), language: CodeLanguage, clock: any InterviewClock = SystemClock()) {
        self.id = id
        self.language = language
        self.clock = clock
    }

    /// The part on screen: 1 until part 1 is handed in, then 2.
    var part: Int { stage == .part1 ? 1 : 2 }

    nonisolated static func minutes(part: Int) -> Double { part == 1 ? AssessmentRunPick.codingMinutes : AssessmentRunPick.appMinutes }

    /// What each part's record carries.
    func mark(part: Int) -> AssessmentRunMark { AssessmentRunMark(id: id, part: part, minutes: Self.minutes(part: part)) }

    /// The part's time left: all of part 2's on the between card, none once it has ended.
    var remaining: TimeInterval {
        switch stage {
        case .part1, .part2: max(0, Self.minutes(part: part) * 60 - (clock.now - partStartedAt))
        case .between: Self.minutes(part: 2) * 60
        case .ended: 0
        }
    }

    /// Part 1's clock starts, as the room opens.
    func begin() {
        guard stage == .part1 else { return }
        startClock()
    }

    /// Submit part 1, or its clock at 0:00: judged and saved once, then the between card. A failed save keeps the room, its reason on
    /// screen and Submit there to try again; the clock, already stopped, doesn't hand in again.
    func submitPart1() async {
        guard stage == .part1, !isHandingIn else { return }
        isHandingIn = true
        isConfirmingHandIn = false
        stopClock()
        let saved = await handInPart1()
        isHandingIn = false
        // Left or quit meanwhile: the run has ended, and stays so.
        if saved, stage == .part1 { stage = .between }
    }

    /// The between card's Start part 2: its clock starts now.
    func startPart2() {
        guard stage == .between else { return }
        stage = .part2
        startClock()
    }

    /// End assessment, or part 2's clock at 0:00: ended once.
    func endAssessment() async {
        guard stage == .part2, !isHandingIn else { return }
        isHandingIn = true
        stopClock()
        let saved = await endPart2()
        isHandingIn = false
        if saved { stage = .ended }
    }

    /// The run is left or the app quits: no clock acts on it any more.
    func stop() {
        stopClock()
        stage = .ended
    }

    private func startClock() {
        stopClock()
        partStartedAt = clock.now
        let deadline = partStartedAt + Self.minutes(part: part) * 60
        let clock = clock
        let part = part
        timer = Task { [weak self] in
            do { try await clock.sleep(until: deadline) } catch { return }
            guard let self, !Task.isCancelled else { return }
            // The hand-in runs in this task: it is no longer the clock to stop, so nothing it awaits is cancelled.
            self.timer = nil
            if part == 1 { await self.submitPart1() } else { await self.endAssessment() }
        }
    }

    private func stopClock() {
        timer?.cancel()
        timer = nil
    }
}

/// A part's time left, as the Codebase Interview shows its own: "38:12 left", grey, in the warning colour under five minutes, with
/// no blinking.
struct AssessmentCountdown: View {
    let run: AssessmentRun

    var body: some View {
        TimelineView(.periodic(from: .now, by: 1)) { _ in
            let left = run.remaining
            Text(Format.clock(left) + " left")
                .font(.mono(11.5))
                .monospacedDigit()
                .foregroundStyle(left < 5 * 60 ? Palette.warning : Palette.label3)
                .help(run.part == 1 ? "Part 1 has 45 minutes" : "Part 2 has 60 minutes")
                .fixedSize()
        }
    }
}

/// Between the parts, where the editor was: part 1 is handed in, with no result (the real round shows none), and part 2 starts
/// when the person is ready. With part 2's session made, the card is its plan: the steps, what opens each, the hints-only assistant
/// (`CodebaseKickoffView`, whose button isn't the default action: a Return typed as part 1's clock ends mustn't start part 2's).
struct AssessmentBetweenCard: View {
    let run: AssessmentRun
    let start: () -> Void

    static let title = "Part 1 handed in."
    static let next = "Part 2: App task · 60 minutes · Hints-only assistant"

    var body: some View {
        if let part2 = run.part2 {
            CodebaseKickoffView(
                plan: .make(question: part2.question, format: .assessment, setting: .assessment, minutes: Int(AssessmentRun.minutes(part: 2))),
                returnStarts: false, lead: Self.title, start: start)
        } else {
            fallback
        }
    }

    private var fallback: some View {
        VStack(spacing: 14) {
            Image(systemName: "checkmark.circle")
                .font(.ui(28))
                .foregroundStyle(Palette.label3)
            Text(Self.title)
                .display(19, .bold)
                .foregroundStyle(Palette.label)
            Text(Self.next)
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
            Button(action: start) {
                Text("Start part 2").fixedSize()
            }
            // Not the default action: a Return typed as part 1's clock ends would start part 2's.
            .buttonStyle(.opengrind(.primary, .medium))
            .padding(.top, 6)
        }
        .padding(32)
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background(Palette.panel)
    }
}

/// The top row's right in a run: the part's time left, then Submit part 1 (asked once) or End assessment.
struct AssessmentRunControls: View {
    @Bindable var run: AssessmentRun
    let model: PracticeModel
    let app: AppModel

    var body: some View {
        HStack(spacing: 14) {
            if run.stage == .part1 || run.stage == .part2 { AssessmentCountdown(run: run) }
            if run.stage == .part1 {
                Button {
                    run.isConfirmingHandIn = true
                } label: {
                    HStack(spacing: 7) {
                        if run.isHandingIn { ProgressView().controlSize(.mini) } else { Image(systemName: "paperplane").font(.ui(11.5)) }
                        Text("Submit part 1")
                        KeyHint("⌘.", style: .onAccent)
                    }
                    .fixedSize()
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(run.isHandingIn || model.isRunningCode || model.isFlagSheetOpen || app.holdsRoomActions)
                .help("Hand in part 1: every test is judged, and part 2 comes next (⌘.)")
            } else if run.stage == .part2 {
                Button {
                    Task { await run.endAssessment() }
                } label: {
                    HStack(spacing: 7) {
                        if run.isHandingIn { ProgressView().controlSize(.mini) } else { Image(systemName: "flag.checkered").font(.ui(11.5)) }
                        Text("End assessment")
                        KeyHint("⌘.", style: .onAccent)
                    }
                    .fixedSize()
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(run.isHandingIn || model.isRunningCode || model.isFlagSheetOpen || app.holdsRoomActions)
                .help("Hand in part 2 and end the assessment (⌘.)")
            }
        }
        .confirmationDialog(AssessmentRunControls.handInQuestion, isPresented: $run.isConfirmingHandIn) {
            Button("Hand in part 1") { Task { await run.submitPart1() } }
            Button("Keep working", role: .cancel) {}
        }
    }

    static let handInQuestion = "Hand in part 1? You can't come back to it."
}
