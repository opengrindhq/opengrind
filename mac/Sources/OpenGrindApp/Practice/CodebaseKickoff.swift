import OpenGrindCore
import OpenGrindSession
import SwiftUI

// The card that opens a Codebase round (the Codebase room's designs, 2 Dec): the steps, what opens each one, what this room has and
// doesn't. It takes the editor's place, so nothing is drawn over the web view. What it says is `CodebaseKickoffPlan`, outside any view,
// so it is tested; the view only draws it.

/// What the kickoff card says for one room: its eyebrow and title, a row per phase, the last row, and the fact tiles that are true of
/// this room only.
struct CodebaseKickoffPlan: Equatable {
    struct Row: Equatable, Identifiable {
        var number: Int
        var title: String
        /// The first sentence of the phase's brief.
        var sentence: String
        /// "10 min", when the phase's pacing is known for the format.
        var minutes: String?
        /// The line under the step. A fresh card: what opens the next step (nil on the last step). A card drawn from progress: a
        /// locked step says what opens it, and any other step has none.
        var opens: String?
        /// Where the person is in this step. A fresh card draws step 1 as current and the rest as open; a card drawn from progress
        /// takes each state from the step bar.
        var state: CodebaseStep.State = .open
        /// The current step's count, as the step bar says it ("1/3 answered"). Nil for any other step.
        var progress: String?

        var id: Int { number }
    }

    struct Fact: Equatable {
        var label: String
        var text: String
    }

    /// Where the card is: a practice, an Interview, or an online assessment's card between the parts.
    enum Setting: Equatable { case practice, interview, assessment }

    /// How the person talks to an interviewer: aloud, or by typing.
    enum Talk: Equatable { case voice, typed }

    var eyebrow: String
    var title: String
    var rows: [Row]
    /// The last row: what Finish (or Submit) does.
    var finish: String
    var finishMinutes: String?
    var facts: [Fact]
    /// A quiet line by the button: where the plan comes back from.
    var note: String?
    /// The button's words.
    var start: String

    /// `steps` are the step bar's states (`CodebaseRoom.steps`) and `started` is whether the round is under way. A card that has
    /// started is drawn from them, and its button takes the person back to where they were. A fresh card, and an assessment's card
    /// between the parts, ignore both.
    ///
    /// `minutes` is the round's length; `roundMinutes` an Interview's own plan (intro, each phase by id, "wrap-up"), which wins over
    /// the phase's pacing. `holdKey` is the talk key's name when hold to talk is on; `muteKey` is how the room names its mute key.
    static func make(
        question: CodebaseQuestion, format: CodebaseFormat, setting: Setting, minutes: Int, roundMinutes: [String: Double] = [:],
        interviewerName: String = "Sam", talk: Talk = .voice, holdKey: String? = nil, muteKey: String = "⌘M",
        steps: [CodebaseStep] = [], started: Bool = false
    ) -> CodebaseKickoffPlan {
        let phases = question.phases(for: format)
        let drawn = started && setting != .assessment && steps.count == phases.count ? steps : []
        let rows = phases.enumerated().map { index, phase in
            var row = Row(
                number: index + 1, title: phase.title, sentence: CodebaseProgress.firstSentence(phase.brief),
                minutes: Self.minutesText(roundMinutes[phase.id] ?? phase.minutes?[format.rawValue]),
                opens: index + 1 < phases.count ? Self.opens(phase, next: index + 2, questions: question.explainQuestions(in: phase.id).count) : nil,
                state: index == 0 ? .current : .open)
            if drawn.indices.contains(index) {
                let step = drawn[index]
                row.state = step.state
                row.progress = step.progress
                row.opens = step.state == .locked ? step.opensWhen : nil
            }
            return row
        }
        var facts: [Fact] = []
        if setting == .interview {
            switch talk {
            case .voice:
                facts.append(Fact(label: "Talking", text: holdKey.map { "Hold \($0) to talk. Mute with \(muteKey)" } ?? "Open mic. Mute with \(muteKey)"))
            case .typed:
                facts.append(Fact(label: "Talking", text: "Type to the interviewer"))
            }
        }
        if format.withAI {
            facts.append(Fact(label: "Assistant", text: format == .assessment ? "Hints only" : "Reads the files. Can't edit them."))
        }
        if setting == .interview {
            facts.append(Fact(label: "\(interviewerName) sees", text: format.withAI ? "Your edits, runs and prompts" : "Your edits and runs"))
        }
        let eyebrow: String
        let finish: String
        let note: String?
        switch setting {
        case .practice:
            eyebrow = "Your project"
            finish = "Finish runs the hidden tests."
            note = drawn.isEmpty ? "Plan, in the top row, shows this again." : "Your files are as you left them."
        case .interview:
            eyebrow = "Your round · \(minutes) minutes"
            finish = "Finish runs the hidden tests, and \(interviewerName) writes your report."
            note = "The clock is running. Plan, in the top row, shows this again."
        case .assessment:
            eyebrow = "Assessment · \(minutes) minutes"
            finish = "Submit runs the hidden tests."
            note = nil
        }
        return CodebaseKickoffPlan(
            eyebrow: eyebrow, title: Self.titleFor(steps: phases.count), rows: rows, finish: finish,
            finishMinutes: setting == .interview ? Self.minutesText(roundMinutes["wrap-up"]) : nil, facts: facts, note: note,
            start: setting == .assessment ? "Start part 2" : Self.startWords(drawn))
    }

    /// The button: "Start step 1" on a fresh card, else the way back to where the person was.
    static func startWords(_ steps: [CodebaseStep]) -> String {
        guard !steps.isEmpty else { return "Start step 1" }
        if steps.allSatisfy({ $0.state == .done }) { return "Back to the round" }
        let there = steps.first { $0.state == .current } ?? steps.first { $0.state == .open } ?? steps.first { $0.state != .done }
        return "Back to step \(there?.number ?? 1)"
    }

    /// "Three steps. Each one opens the next."
    static func titleFor(steps: Int) -> String {
        if steps <= 1 { return "One step, then you finish." }
        return "\(Self.word(steps).capitalized) steps. Each one opens the next."
    }

    private static func word(_ count: Int) -> String {
        let words = ["two", "three", "four", "five", "six", "seven", "eight", "nine"]
        return (2...9).contains(count) ? words[count - 2] : "\(count)"
    }

    private static func opens(_ phase: CodebasePhase, next: Int, questions: Int) -> String {
        switch phase.kind {
        case .explain:
            let all = questions == 1 ? "your answer" : questions == 2 ? "both" : "all \(word(questions))"
            return "Opens step \(next) when you submit \(all)"
        case .fix, .build:
            return "Opens step \(next) when one Run passes every example"
        case .scale, .speedUp:
            return "Opens step \(next) when one Run passes every test a Run judges"
        }
    }

    private static func minutesText(_ minutes: Double?) -> String? {
        guard let minutes, minutes > 0 else { return nil }
        return minutes == minutes.rounded() ? "\(Int(minutes)) min" : "\(minutes) min"
    }
}

/// The card, in the editor's place. Return and the button close it (an online assessment's own card keeps its button apart from Return,
/// so a Return typed as part 1's clock ends doesn't start part 2).
struct CodebaseKickoffView: View {
    let plan: CodebaseKickoffPlan
    /// Return starts too: the room's card. The between card's button is never the default action.
    var returnStarts = true
    /// A line above the eyebrow, for the between card ("Part 1 handed in.").
    var lead: String? = nil
    let start: () -> Void

    var body: some View {
        ScrollView {
            VStack(spacing: 0) {
                card
                    .frame(maxWidth: 620)
                    .padding(24)
            }
            .frame(maxWidth: .infinity)
        }
        .background(Palette.panel)
    }

    private var card: some View {
        let shape = RoundedRectangle(cornerRadius: 16, style: .continuous)
        return VStack(alignment: .leading, spacing: 16) {
            VStack(alignment: .leading, spacing: 6) {
                if let lead {
                    Label(lead, systemImage: "checkmark.circle").font(.ui(12.5)).foregroundStyle(Palette.label3)
                }
                SectionLabel(plan.eyebrow, color: Palette.accentText)
                Text(plan.title).display(22, .bold).foregroundStyle(Palette.label).fixedSize(horizontal: false, vertical: true)
            }
            VStack(spacing: 0) {
                ForEach(plan.rows) { row in
                    stepRow(row)
                    Hairline()
                }
                finishRow
            }
            if !plan.facts.isEmpty {
                HStack(alignment: .top, spacing: 8) {
                    ForEach(plan.facts, id: \.label) { fact in tile(fact) }
                }
            }
            HStack(spacing: 10) {
                if let note = plan.note {
                    Text(note).font(.ui(12)).foregroundStyle(Palette.label3).fixedSize(horizontal: false, vertical: true)
                }
                Spacer(minLength: 8)
                startButton
            }
        }
        .padding(.horizontal, 26)
        .padding(.top, 24)
        .padding(.bottom, 20)
        .background(shape.fill(Palette.card))
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
    }

    @ViewBuilder private var startButton: some View {
        let button = Button(action: start) {
            HStack(spacing: 8) {
                Text(plan.start)
                if returnStarts { KeyHint("↩", style: .onAccent) }
            }
            .fixedSize()
        }
        .buttonStyle(.opengrind(.primary, .medium))
        if returnStarts { button.keyboardShortcut(.defaultAction) } else { button }
    }

    private func stepRow(_ row: CodebaseKickoffPlan.Row) -> some View {
        let current = row.state == .current
        let done = row.state == .done
        return HStack(alignment: .top, spacing: 12) {
            marker(row)
            VStack(alignment: .leading, spacing: 2) {
                Text(row.title).font(.ui(14, .semibold)).foregroundStyle(done ? Palette.label2 : Palette.label)
                Text(row.sentence).font(.ui(12.5)).foregroundStyle(done ? Palette.label3 : Palette.label2).fixedSize(horizontal: false, vertical: true)
                if let progress = row.progress {
                    Text(progress).font(.mono(11.5)).foregroundStyle(Palette.accentText)
                }
                if let opens = row.opens {
                    Text(opens).font(.ui(12, current ? .semibold : .medium)).foregroundStyle(current ? Palette.accentText : Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            Spacer(minLength: 8)
            if let minutes = row.minutes { Text(minutes).font(.mono(12)).foregroundStyle(done ? Palette.label3 : Palette.label2).fixedSize() }
        }
        .padding(.vertical, 10)
        .accessibilityElement(children: .combine)
    }

    /// The step's circle: a check when done, the accent when current, a lock when locked, else its number in an outline.
    private func marker(_ row: CodebaseKickoffPlan.Row) -> some View {
        ZStack {
            switch row.state {
            case .done:
                Circle().fill(Palette.positiveFill)
                Image(systemName: "checkmark").font(.ui(10, .bold)).foregroundStyle(Palette.positive)
            case .current:
                Circle().fill(Palette.accent)
                Text("\(row.number)").font(.mono(11, .bold)).foregroundStyle(Palette.onAccent)
            case .open:
                Circle().strokeBorder(Palette.line2, lineWidth: 1.5)
                Text("\(row.number)").font(.mono(11, .bold)).foregroundStyle(Palette.label2)
            case .locked:
                Circle().strokeBorder(Palette.line, lineWidth: 1.5)
                Image(systemName: "lock").font(.ui(10)).foregroundStyle(Palette.label3)
            }
        }
        .frame(width: 22, height: 22)
    }

    private var finishRow: some View {
        HStack(alignment: .top, spacing: 12) {
            Image(systemName: "flag.checkered").font(.ui(12)).foregroundStyle(Palette.label2).frame(width: 22, height: 22)
            Text(plan.finish).font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
            Spacer(minLength: 8)
            if let minutes = plan.finishMinutes { Text(minutes).font(.mono(12)).foregroundStyle(Palette.label2).fixedSize() }
        }
        .padding(.vertical, 10)
        .accessibilityElement(children: .combine)
    }

    private func tile(_ fact: CodebaseKickoffPlan.Fact) -> some View {
        VStack(alignment: .leading, spacing: 3) {
            Text(fact.label).font(.ui(11, .semibold)).foregroundStyle(Palette.label3)
            Text(fact.text).font(.ui(12.5, .medium)).foregroundStyle(Palette.label).fixedSize(horizontal: false, vertical: true)
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .frame(maxWidth: .infinity, alignment: .leading)
        // The translucent fill, so a tile shows on the card in both appearances (raised is the card's own colour in dark).
        .background(Palette.fill, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .accessibilityElement(children: .combine)
    }
}

extension PracticeModel {
    /// What the kickoff says for this room, from what the room already has: the format, an Interview's talk mode and round plan, and
    /// whether hold to talk is on. Nil outside a Codebase room.
    func kickoffPlan(settings: OpenGrindSettings) -> CodebaseKickoffPlan? {
        guard let codebase else { return nil }
        let minutes = Int(SessionStore.codebaseMinutes)
        let steps = codebase.steps
        let started = codebase.hasStarted
        guard let link = codebaseInterview else {
            return CodebaseKickoffPlan.make(
                question: codebase.session.question, format: codebase.format, setting: .practice, minutes: minutes, steps: steps, started: started)
        }
        let setup = link.interview.setup
        let hears = setup.mode.hearsSpeech
        return CodebaseKickoffPlan.make(
            question: codebase.session.question, format: codebase.format, setting: .interview, minutes: minutes,
            roundMinutes: setup.problem.codebaseRound?.minutes ?? [:], interviewerName: setup.interviewerName, talk: hears ? .voice : .typed,
            holdKey: hears && settings.hearing.holdToTalk ? settings.hearing.talkKey.symbol : nil,
            steps: steps, started: started)
    }
}
