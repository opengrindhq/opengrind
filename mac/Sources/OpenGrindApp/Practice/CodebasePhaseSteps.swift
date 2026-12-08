import OpenGrindCore
import OpenGrindSession
import SwiftUI

// The Codebase room's top row and the row that says a step opened (the Codebase room's designs, 2 Dec). What each says is
// `CodebaseProgress` (the steps, what opens each, Run's wording, the next action); these views only draw it.

// MARK: - The room's step state

extension CodebaseRoom {
    /// The phases as the step bar draws them.
    var steps: [CodebaseStep] {
        session.progress.steps(answered: answeredCount, testsWord: question.isApp ? "tests" : "examples") { phase in
            CodebaseProgress.examples(of: phase, in: session.question, run: session.lastRun)
        }
    }
}

// MARK: - Top row

/// The phase steps beside Run (and Submit in an assessment). A done step has a check, the current one the accent pill with its number
/// and progress, a locked one a lock, its number and name, with what opens it as its tooltip. A quiet Plan at the start brings the
/// kickoff back. Run says beside it why it is off; it is filled while a test step is the next thing to do.
struct CodebasePhaseSteps: View {
    let model: PracticeModel
    let codebase: CodebaseRoom

    var body: some View {
        let progress = codebase.session.progress
        let steps = codebase.steps
        // In a narrow window the phases you aren't on shrink to their numbers, so Back, the phases, Run, Submit and Finish never
        // collide (the Codebase room's designs, 21 Nov). The current step keeps its count ("1/3 answered") longest, since it says
        // what the gate is waiting for. The line saying why Run is off goes first when there is no room for it, and Run's tooltip
        // says it still; then the count; Plan goes last.
        ViewThatFits(in: .horizontal) {
            controls(progress, steps, compact: false, counts: true, plan: true, why: progress.runLockedNote)
            controls(progress, steps, compact: true, counts: true, plan: true, why: progress.runLockedNote)
            controls(progress, steps, compact: true, counts: true, plan: true, why: nil)
            controls(progress, steps, compact: true, counts: false, plan: true, why: nil)
            controls(progress, steps, compact: true, counts: false, plan: false, why: nil)
        }
    }

    private func controls(_ progress: CodebaseProgress, _ steps: [CodebaseStep], compact: Bool, counts: Bool, plan: Bool, why: String?) -> some View {
        HStack(spacing: 14) {
            if plan { planButton }
            phases(steps, compact: compact, counts: counts)
            RunButton(isRunning: model.isRunningCode && !codebase.isSubmitting,
                      help: progress.runLockedReason ?? "Run the open phases' examples, and a scale phase's large tests (⌘↩)",
                      filled: progress.nextAction.fillsRun) { model.run() }
                .disabled(model.isRunningCode || model.isFinished || progress.openTestPhases.isEmpty)
            if let why, !model.isFinished {
                Text(why)
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .fixedSize()
            }
            if codebase.format.submits {
                Button {
                    model.submitCodebase()
                } label: {
                    HStack(spacing: 6) {
                        if codebase.isSubmitting { ProgressView().controlSize(.mini) } else { Image(systemName: "paperplane").font(.ui(10.5)) }
                        Text("Submit")
                    }
                    .fixedSize()
                }
                .buttonStyle(.opengrind(.secondary, .regular))
                .disabled(model.isRunningCode || model.isFinished)
                .help("Judge every hidden test, as the assessment does at the end")
            }
        }
    }

    private var planButton: some View {
        Button {
            codebase.showsKickoff = true
        } label: {
            HStack(spacing: 5) {
                Image(systemName: "list.bullet.rectangle").font(.ui(10.5))
                Text("Plan")
            }
            .fixedSize()
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .help("Show the plan for this round again")
    }

    private func phases(_ steps: [CodebaseStep], compact: Bool, counts: Bool) -> some View {
        HStack(spacing: 6) {
            ForEach(Array(steps.enumerated()), id: \.element.id) { index, step in
                if index > 0 {
                    Rectangle().fill(Palette.line2).frame(width: compact ? 8 : 14, height: 1)
                }
                stepView(step, titled: !compact || step.state == .current, counts: counts)
            }
        }
        .fixedSize()
    }

    @ViewBuilder private func stepView(_ step: CodebaseStep, titled: Bool, counts: Bool) -> some View {
        Group {
            switch step.state {
            case .done:
                HStack(spacing: 6) {
                    ZStack {
                        Circle().fill(Palette.positiveFill)
                        Image(systemName: "checkmark").font(.ui(9, .bold)).foregroundStyle(Palette.positive)
                    }
                    .frame(width: 20, height: 20)
                    if titled { title(step, Palette.label2) }
                }
            case .current:
                HStack(spacing: 7) {
                    ZStack {
                        Circle().fill(Palette.accent)
                        Text("\(step.number)").font(.mono(10.5, .semibold)).foregroundStyle(Palette.onAccent)
                    }
                    .frame(width: 20, height: 20)
                    if titled {
                        title(step, Palette.label, weight: .semibold)
                        if counts, let progress = step.progress {
                            Text(progress).font(.mono(11)).foregroundStyle(Palette.accentText).lineLimit(1).fixedSize()
                        }
                    }
                }
                .padding(.leading, 4)
                .padding(.trailing, titled ? 10 : 4)
                .frame(height: 28)
                .background(Capsule().fill(Palette.accentTint))
                .overlay(Capsule().strokeBorder(Palette.accentRing, lineWidth: 1))
            case .open:
                HStack(spacing: 6) {
                    ZStack {
                        Circle().fill(Palette.raised)
                        Text("\(step.number)").font(.mono(10.5, .semibold)).foregroundStyle(Palette.label3)
                    }
                    .frame(width: 20, height: 20)
                    .overlay(Circle().strokeBorder(Palette.line, lineWidth: 1))
                    if titled { title(step, Palette.label2) }
                }
            case .locked:
                HStack(spacing: 5) {
                    Image(systemName: "lock").font(.ui(10.5)).foregroundStyle(Palette.label3)
                    Text(titled ? "\(step.number) \(step.title)" : "\(step.number)")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(1)
                }
            }
        }
        .help(step.opensWhen ?? step.title)
        .accessibilityElement(children: .combine)
        .accessibilityLabel(Self.words(for: step))
    }

    private func title(_ step: CodebaseStep, _ color: Color, weight: Font.Weight = .regular) -> some View {
        Text(step.title).font(.ui(12, weight)).foregroundStyle(color).lineLimit(1)
    }

    /// What VoiceOver reads for a step.
    static func words(for step: CodebaseStep) -> String {
        let state: String
        switch step.state {
        case .done: state = "done"
        case .current: state = step.progress.map { "current, \($0)" } ?? "current"
        case .open: state = "open"
        case .locked: state = step.opensWhen.map { "locked. \($0)" } ?? "locked"
        }
        return "Step \(step.number), \(step.title), \(state)"
    }
}

// MARK: - A step just opened

/// The row at the top of the code pane when a step opens, by Submit or by a Run: a lock-open mark, "Step 2 is open: Fix the answers",
/// the first sentence of its brief, and Run where the step has tests. It is a row above the editor, never over it, takes no focus, and
/// goes by itself after about 8 seconds, on ×, or when a Run starts.
struct CodebaseStepNotice: View {
    let model: PracticeModel
    let codebase: CodebaseRoom

    var body: some View {
        VStack(spacing: 0) {
            if let phase = codebase.openedStep {
                row(phase)
                    .transition(.opacity.combined(with: .move(edge: .top)))
            }
        }
        .onChange(of: codebase.session.progress.openCount) { old, new in
            if new > old, let current = codebase.session.progress.current { codebase.openedStep = current }
        }
        .onChange(of: model.isRunningCode) { _, running in
            if running { codebase.openedStep = nil }
        }
        .task(id: codebase.openedStep?.id) {
            guard codebase.openedStep != nil else { return }
            try? await Task.sleep(for: .seconds(8))
            if !Task.isCancelled { codebase.openedStep = nil }
        }
        .animation(.easeOut(duration: 0.2), value: codebase.openedStep?.id)
    }

    private func row(_ phase: CodebasePhase) -> some View {
        let number = (codebase.session.progress.phases.firstIndex { $0.id == phase.id } ?? 0) + 1
        return VStack(spacing: 0) {
            HStack(spacing: 12) {
                Image(systemName: "lock.open")
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 30, height: 30)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                VStack(alignment: .leading, spacing: 2) {
                    Text(CodebaseStepNotice.title(number: number, phase: phase)).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                    Text(CodebaseProgress.firstSentence(phase.brief)).font(.ui(12.5)).foregroundStyle(Palette.label2).lineLimit(2)
                }
                Spacer(minLength: 8)
                if phase.kind.hasTests {
                    RunButton(isRunning: false, help: "Run the open phases' examples (⌘↩)") { model.run() }
                        .disabled(model.isRunningCode || model.isFinished)
                }
                IconButton(systemImage: "xmark", label: "Close", help: "Close", size: 24, iconSize: 10) { codebase.openedStep = nil }
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 9)
            Hairline()
        }
        .background(Palette.accentTint.opacity(0.5))
        .accessibilityElement(children: .contain)
    }

    /// "Step 2 is open: Fix the answers"
    static func title(number: Int, phase: CodebasePhase) -> String { "Step \(number) is open: \(phase.title)" }
}
