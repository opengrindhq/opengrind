import Foundation
import OpenGrindCore
import OpenGrindSession
import SwiftUI

// The Accepted moment in Practice: what the solve card says, from what the app keeps, and how it draws. Only true facts: a fact the app
// doesn't keep is left out, never guessed.

/// The run that solved the question in an attempt (from 1) and when, seconds into it.
struct SolvedAt: Equatable {
    var run: Int
    var at: TimeInterval
}

extension CodebaseSession {
    /// Finish's verdict passed every phase with tests, and every phase is open and done: all the project's tasks.
    var isJudgedDone: Bool {
        let tested = progress.phases.filter(\.kind.hasTests).map(\.id)
        let passed = Set(phasesPassed)
        return progress.isComplete && !tested.isEmpty && tested.allSatisfy(passed.contains)
    }
}

/// One earlier solve of the question: when, and how long it took when that is known.
struct PastSolve: Equatable {
    var date: Date
    /// Seconds into that attempt when every test first passed; nil when the attempt doesn't say (an interview, a hand mark).
    var seconds: TimeInterval?
}

/// The card's title line and its facts.
struct SolveFacts: Equatable {
    enum Mark: Equatable {
        /// A plain tick: no hints, without the solution.
        case clean
        /// Help that was used: hints, the solution, Sam.
        case helped
        /// First time solving this.
        case first
        /// Faster than the last solve.
        case faster
    }

    struct Fact: Equatable {
        var mark: Mark
        var text: String
        /// Said in the positive colour: the first solve, a faster one.
        var stands: Bool { mark == .first || mark == .faster }
    }

    var title: String
    var facts: [Fact]
}

/// Where the question's list stands, as the list's page counts it.
struct SolveListProgress: Equatable {
    var name: String
    var done: Int
    var total: Int
    /// "solved" for a list of questions you solve; "done" when it also holds stories or cards, which are never solved.
    var word: String

    var line: String { "\(done) of \(total) \(word)" }
    var fraction: Double { total == 0 ? 0 : min(1, Double(done) / Double(total)) }
}

/// Everything the card shows. The room's model and the app fill it (`AppModel.solveCard(for:)`).
struct SolveCard: Equatable {
    /// "Accepted", or "All tasks done" for a Codebase project.
    var headline: String
    var facts: SolveFacts
    var progress: SolveListProgress?
    /// The topics, revealed only now.
    var topic: String?
    /// "Next in Blind 75: Contains Duplicate", when there is a next question in the list or round.
    var next: String?
    /// "Compare with the solution", where a solution exists.
    var compares: Bool
    /// The quiet last button: "Back to list" (the attempt saved itself), else "Finish practice".
    var quiet: String
    /// The quiet button is a way back, not Finish.
    var quietGoesBack: Bool
    /// The quiet button's tip, where the room's words differ from a practice's that saves an attempt.
    var quietHelp: String?
    /// Compare's tip.
    var compareHelp = "Open the solution beside your code"
}

enum SolveMoment {
    /// "1st", "2nd", "3rd", "4th", "11th", "22nd".
    static func ordinal(_ n: Int) -> String {
        let tens = n % 100
        if (11...13).contains(tens) { return "\(n)th" }
        switch n % 10 {
        case 1: return "\(n)st"
        case 2: return "\(n)nd"
        case 3: return "\(n)rd"
        default: return "\(n)th"
        }
    }

    /// A question's card: the run that solved it, the time, the help used, and how it compares with the last solve.
    static func facts(run: Int, seconds: TimeInterval, hints: Int, solutionShown: Bool, helped: Bool, past: [PastSolve]) -> SolveFacts {
        var facts: [SolveFacts.Fact] = []
        facts.append(hints == 0 ? .init(mark: .clean, text: "No hints") : .init(mark: .helped, text: Format.count(hints, "hint")))
        facts.append(solutionShown ? .init(mark: .helped, text: "Solution opened") : .init(mark: .clean, text: "Without the solution"))
        if helped { facts.append(.init(mark: .helped, text: "With Sam's help")) }
        if let line = comparison(seconds: seconds, past: past, first: "First time solving this") { facts.append(line) }
        let title = run > 0 ? "Solved on your \(ordinal(run)) run · \(Format.duration(seconds))" : "Solved in \(Format.duration(seconds))"
        return SolveFacts(title: title, facts: facts)
    }

    /// A Codebase project's card: its tasks, the time and the runs, help when the format has none of its own, and the first time through.
    /// `helped` is nil where the format has an assistant by design, so "no help" would say nothing.
    static func projectFacts(tasks: Int, seconds: TimeInterval, runs: Int, helped: Bool?, past: [PastSolve]) -> SolveFacts {
        var facts: [SolveFacts.Fact] = []
        if let helped { facts.append(helped ? .init(mark: .helped, text: "With Sam's help") : .init(mark: .clean, text: "No help asked")) }
        if let line = comparison(seconds: seconds, past: past, first: "First time through this project") { facts.append(line) }
        var title = (tasks > 1 ? "All \(tasks) tasks done" : "Task done") + " in \(Format.duration(seconds))"
        if runs > 0 { title += " · \(Format.count(runs, "run"))" }
        return SolveFacts(title: title, facts: facts)
    }

    /// "First time…" with no earlier solve; "Faster than your last solve (14 min → 6 min)" when the last one's time is known and this is
    /// quicker by the clock's words; else nothing.
    static func comparison(seconds: TimeInterval, past: [PastSolve], first: String) -> SolveFacts.Fact? {
        guard let last = past.max(by: { $0.date < $1.date }) else { return .init(mark: .first, text: first) }
        guard let before = last.seconds, seconds < before else { return nil }
        let then = Format.duration(before), now = Format.duration(seconds)
        guard then != now else { return nil }
        return .init(mark: .faster, text: "Faster than your last solve (\(then) → \(now))")
    }

    /// This solve's time against the last solve's, signed: negative when quicker. Nil with no earlier solve, or when the last one's time
    /// isn't known: the same last solve `comparison` reads.
    static func delta(seconds: TimeInterval, past: [PastSolve]) -> TimeInterval? {
        guard let last = past.max(by: { $0.date < $1.date }), let before = last.seconds else { return nil }
        return seconds - before
    }

    /// The question's earlier solves in History (this attempt left out) and a hand mark that says solved, by the rule the question's
    /// status uses (`QuestionStatus.of`). A help session is no attempt of its own.
    static func pastSolves(_ history: [SessionHistoryEntry], question id: String, excluding current: String?, mark: LocalProgress.Mark?) -> [PastSolve] {
        var solves = history
            .filter { $0.problem.id == id && $0.id != current && $0.isComplete && !$0.isHelp && QuestionStatus.of($0).isSolved }
            .map { PastSolve(date: $0.practice?.endedAt ?? $0.outcome?.endedAt ?? $0.date, seconds: $0.practice.flatMap(solveSeconds)) }
        if let mark, mark.status.isSolved { solves.append(PastSolve(date: mark.at, seconds: nil)) }
        return solves
    }

    /// When a solved practice attempt first passed every test: its first such run, else (an attempt saved before runs were kept, or a
    /// Codebase attempt judged at Finish) the attempt's time. Nil for a Build attempt: its log has the stage runs too, and a run that
    /// passed one stage's tests can't be told from the one that passed the last, so no comparison is made with it.
    static func solveSeconds(_ practice: PracticeOutcome) -> TimeInterval? {
        if practice.buildFormat != nil { return nil }
        if let first = practice.runLog?.first(where: \.passedEveryTest) { return first.at }
        return practice.timeTaken > 0 ? practice.timeTaken : nil
    }

    /// Whether help was on before the solve: help joined at `firstHelpAt` (seconds into the attempt; nil when none joined) counts only
    /// when it came no later than the solve.
    static func helpedBefore(solveAt: TimeInterval, firstHelpAt: TimeInterval?) -> Bool {
        firstHelpAt.map { $0 <= solveAt } ?? false
    }

    /// Whether the moment plays now. The card plays once per room, for the first solve, never for a later pass after a failing run;
    /// a Build stage's line plays once for each new stage passed.
    static func animates(card: Bool, solveCelebrated: Bool, celebratedRun: Int, runs: Int) -> Bool {
        card ? !solveCelebrated : celebratedRun < runs
    }

    /// The list's count, in the card's words.
    static func listProgress(name: String, tally: WorkTally) -> SolveListProgress? {
        guard tally.total > 0 else { return nil }
        let solvable = tally.kinds.allSatisfy { $0.kind != .behavioural && $0.kind != .fundamentals }
        return SolveListProgress(name: name, done: tally.done, total: tally.total, word: solvable ? "solved" : "done")
    }

    /// The topics as one line, at most two: they were hidden until now.
    static func topicLine(_ names: [String]) -> String? {
        let shown = names.filter { !$0.isEmpty }.prefix(2)
        return shown.isEmpty ? nil : shown.joined(separator: " · ")
    }
}

/// A Build stage that passed with more to come: the small moment, with no card.
struct StageDone: Equatable {
    /// 1-based: the stage just passed.
    var passed: Int
    var total: Int
    /// "Stage 2 · Charge for the stay".
    var next: String
    var nextNumber: Int

    var headline: String { "Stage \(passed) of \(total) done" }
}

// MARK: - Rooms without Run

// The same moment, smaller, where nothing runs: a Fundamentals card known, a set of them finished, a story's first save, a system design
// practice finished. The same rule: only what the app keeps.

/// How many cards of a set you know now, by each card's latest mark: "8 of 20 known in this set".
struct CardSetCount: Equatable {
    var known: Int
    var total: Int

    init(known: Int, total: Int) {
        self.known = known
        self.total = total
    }

    /// `ids` are the set's cards; a card listed twice counts once.
    init(ids: [String], marks: [String: CardMark]) {
        let cards = Set(ids)
        self.init(known: cards.filter { marks[$0] == .knew }.count, total: cards.count)
    }

    var line: String { "\(known) of \(total) known in this set" }
    var fraction: Double { total == 0 ? 0 : min(1, Double(known) / Double(total)) }
    var isComplete: Bool { total > 0 && known == total }
}

/// The marks given in one pass through a set, while its panel stays open: each card's first mark in the pass.
struct CardPass: Equatable {
    private(set) var firstMarks: [String: CardMark] = [:]

    mutating func note(_ mark: CardMark, card id: String) {
        if firstMarks[id] == nil { firstMarks[id] = mark }
    }

    /// Cards marked Partly or Didn't know earlier in this pass that you know now.
    func secondLooks(among ids: [String], marks: [String: CardMark]) -> Int {
        Set(ids).filter { marks[$0] == .knew && firstMarks[$0].map { $0 != .knew } == true }.count
    }

    /// Cards whose first mark in this pass was Knew it.
    func firstTime(among ids: [String]) -> Int {
        Set(ids).filter { firstMarks[$0] == .knew }.count
    }
}

/// The card when a set ends with every card known.
struct SetDone: Equatable {
    /// What the set is called where it was opened: Explore's subject, the list's name. Nil when it has none.
    var name: String?
    var count: CardSetCount
    var secondLooks: Int
    var firstTime: Int
    /// The next set's name, when there is one.
    var next: String?

    var headline: String { "Set done" }
    var known: String { "\(count.known) of \(count.total) known" }
    /// "3 needed a second look", "17 knew it first time": only what this pass saw, and nothing that would say 0.
    var facts: [String] {
        var lines: [String] = []
        if secondLooks > 0 { lines.append("\(secondLooks) needed a second look") }
        if firstTime > 0 { lines.append("\(firstTime) knew it first time") }
        return lines
    }
}

/// How a pass ends at a set's last card: the card when every card is known, else the plain count.
enum CardSetEnd: Equatable {
    case done(SetDone)
    case partly(CardSetCount)
}

/// A story's first save on a question: its parts, and where you stand.
struct StoryWritten: Equatable {
    struct Part: Equatable {
        var name: String
        var words: Int
    }

    var questionID: String
    var title: String
    /// The parts with something in them, by their names on the form.
    var parts: [Part]
    /// Every story you have written.
    var stories: Int
    /// The questions this story is on.
    var uses: Int

    var headline: String { "Story written" }
    var saved: String { title.isEmpty ? "Your story is saved for this question." : "\u{201C}\(title)\u{201D} is saved for this question." }
    var storiesLine: String { Format.count(stories, "story written", "stories written") }
    var usesLine: String { "Used on \(Format.count(uses, "question"))" }
}

/// Where a story's question is in the list it was opened from, and what comes after it.
struct StoryPlace: Equatable {
    var place: Int
    var count: Int
    var list: String
    /// The next question in the list; nil at its end.
    var next: String?

    var line: String { "Question \(place) of \(count) in \(list)" }
}

/// What a system design practice keeps for its Finish: this visit's time on the board and whether its solution was opened.
struct DesignFinish: Equatable {
    var seconds: TimeInterval
    var solutionOpened: Bool
}

extension SolveMoment {
    /// How a pass through a set ends at its last card. `marks` are each card's latest, the mark just given included.
    static func cardSetEnd(ids: [String], marks: [String: CardMark], pass: CardPass, name: String?, next: String?) -> CardSetEnd {
        let count = CardSetCount(ids: ids, marks: marks)
        guard count.isComplete else { return .partly(count) }
        return .done(SetDone(name: name, count: count, secondLooks: pass.secondLooks(among: ids, marks: marks),
                             firstTime: pass.firstTime(among: ids), next: next))
    }

    /// Words in a part, as a person counts them.
    static func words(_ text: String) -> Int {
        text.split(whereSeparator: { $0.isWhitespace || $0.isNewline }).count
    }

    /// The card for a story's first save. `parts` are the form's three, in order.
    static func storyWritten(question id: String, title: String, situation: String, action: String, result: String, stories: Int, uses: Int) -> StoryWritten {
        let named = [(StoryPartWords.situation.label, situation), (StoryPartWords.action.label, action), (StoryPartWords.result.label, result)]
        let parts = named.compactMap { name, text in words(text) > 0 ? StoryWritten.Part(name: name, words: words(text)) : nil }
        return StoryWritten(questionID: id, title: title, parts: parts, stories: stories, uses: uses)
    }

    /// The question's place in a list of questions it was opened from; nil with no list, or the question alone.
    static func storyPlace(_ deck: QuestionDeck, id: String) -> StoryPlace? {
        guard deck.ids.count > 1, let list = deck.title, let counter = deck.counter(of: id) else { return nil }
        return StoryPlace(place: counter.place, count: counter.count, list: list, next: deck.after(id))
    }

    /// A finished design practice's line and facts: the time on the board, and the solution opened or not.
    static func designFacts(_ finish: DesignFinish) -> SolveFacts {
        SolveFacts(title: "\(Format.duration(finish.seconds)) on the board",
                   facts: [finish.solutionOpened ? .init(mark: .helped, text: "Solution opened") : .init(mark: .clean, text: "Without the solution")])
    }
}

// MARK: - Views

/// The tick in a circle that draws itself once.
struct DrawnCheck: View {
    var size: CGFloat = 22
    let animates: Bool
    @State private var drawn: CGFloat = 1

    var body: some View {
        ZStack {
            Circle()
                .trim(from: 0, to: drawn)
                .stroke(Palette.positive, style: StrokeStyle(lineWidth: 1.8, lineCap: .round))
                .rotationEffect(.degrees(-90))
            CheckShape()
                .trim(from: 0, to: max(0, drawn * 1.6 - 0.6))
                .stroke(Palette.positive, style: StrokeStyle(lineWidth: 1.8, lineCap: .round, lineJoin: .round))
                .padding(size * 0.28)
        }
        .frame(width: size, height: size)
        .onAppear {
            guard animates else { return }
            drawn = 0
            withAnimation(.easeOut(duration: 0.8).delay(0.05)) { drawn = 1 }
        }
        .accessibilityHidden(true)
    }

    private struct CheckShape: Shape {
        func path(in rect: CGRect) -> Path {
            var path = Path()
            path.move(to: CGPoint(x: rect.minX, y: rect.midY + rect.height * 0.05))
            path.addLine(to: CGPoint(x: rect.minX + rect.width * 0.38, y: rect.maxY - rect.height * 0.1))
            path.addLine(to: CGPoint(x: rect.maxX, y: rect.minY + rect.height * 0.1))
            return path
        }
    }
}

/// "Accepted" in green beside the drawn check, then "19 of 19 tests · 58 ms".
struct SolveHeadline: View {
    let word: String
    let quiet: String?
    let animates: Bool

    var body: some View {
        HStack(alignment: .center, spacing: 10) {
            DrawnCheck(animates: animates)
            Text(word)
                .font(.ui(19, .semibold))
                .tracking(-0.3)
                .foregroundStyle(Palette.positive)
                .fixedSize()
            if let quiet {
                Text(quiet).font(.ui(12.5)).foregroundStyle(Palette.label3).lineLimit(1)
            }
        }
        .accessibilityElement(children: .combine)
    }
}

/// The card under the headline: the facts on the left, the next steps on the right. It rises once.
struct SolveCardView: View {
    let card: SolveCard
    let animates: Bool
    let isOpening: Bool
    let goNext: () -> Void
    let compare: () -> Void
    let quiet: () -> Void
    @State private var width: CGFloat = 800

    var body: some View {
        Group {
            if width >= 640 {
                HStack(alignment: .center, spacing: 20) {
                    facts.frame(maxWidth: .infinity, alignment: .leading)
                    Palette.line.frame(width: 1).padding(.vertical, -2)
                    actions.frame(width: 330)
                }
            } else {
                VStack(alignment: .leading, spacing: 14) {
                    facts
                    actions
                }
            }
        }
        .padding(.leading, 18)
        .padding(.trailing, 16)
        .padding(.vertical, 14)
        // The width offered, not the content's: a wide layout that doesn't fit must give way to the stacked one.
        .frame(minWidth: 0, maxWidth: .infinity, alignment: .leading)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        .momentCard(animates: animates)
    }

    private var facts: some View {
        VStack(alignment: .leading, spacing: 9) {
            Text(card.facts.title).font(.ui(14, .semibold)).foregroundStyle(Palette.label).lineLimit(2)
            ChipFlow(spacing: 10) {
                ForEach(Array(card.facts.facts.enumerated()), id: \.offset) { _, fact in
                    HStack(spacing: 6) {
                        Image(systemName: Self.symbol(fact.mark))
                            .font(.ui(10.5, .semibold))
                            .foregroundStyle(fact.mark == .helped ? Palette.label3 : Palette.positive)
                        Text(fact.text)
                            .font(.ui(12.5, fact.stands ? .semibold : .regular))
                            .foregroundStyle(fact.stands ? Palette.positive : Palette.label2)
                    }
                    .fixedSize()
                }
            }
            if card.progress != nil || card.topic != nil {
                ViewThatFits(in: .horizontal) {
                    HStack(spacing: 10) { progress; topic }
                    VStack(alignment: .leading, spacing: 8) { progress; topic }
                }
                .padding(.top, 3)
            }
        }
    }

    @ViewBuilder private var progress: some View {
        if let progress = card.progress {
            HStack(spacing: 10) {
                Text(progress.name).font(.ui(12.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                ZStack(alignment: .leading) {
                    Capsule().fill(Palette.fillStrong)
                    Capsule().fill(Palette.positive).frame(width: max(3, 120 * progress.fraction))
                }
                .frame(width: 120, height: 4)
                Text(progress.line).font(.ui(12.5)).foregroundStyle(Palette.label2).monospacedDigit().fixedSize()
            }
            .padding(.trailing, 10)
            .accessibilityElement(children: .combine)
        }
    }

    @ViewBuilder private var topic: some View {
        if let topic = card.topic {
            HStack(spacing: 6) {
                Text("Topic").foregroundStyle(Palette.label3)
                Text(topic).foregroundStyle(Palette.label).lineLimit(1)
            }
            .font(.ui(12, .medium))
            .padding(.horizontal, 9)
            .frame(height: 22)
            .background(Palette.raised2, in: Capsule())
            .overlay(Capsule().strokeBorder(Palette.line, lineWidth: 1))
            .fixedSize()
        }
    }

    @ViewBuilder private var actions: some View {
        VStack(alignment: .leading, spacing: 8) {
            if let next = card.next {
                Button(action: goNext) {
                    HStack(spacing: 10) {
                        Text(next).lineLimit(1)
                        Spacer(minLength: 4)
                        if isOpening {
                            ProgressView().controlSize(.mini).tint(Palette.onAccent)
                        } else {
                            KeyHint("⌘→", style: .onAccent)
                        }
                    }
                    .frame(maxWidth: .infinity)
                }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(isOpening)
                .help("\(next) (⌘→)")
                HStack(spacing: 8) {
                    // Compare keeps its whole name; the quiet button takes what is left.
                    if card.compares { compareButton(primary: false).fixedSize(horizontal: true, vertical: false) }
                    quietButton(primary: false)
                }
            } else if card.compares {
                compareButton(primary: true)
                quietButton(primary: false)
            } else {
                quietButton(primary: true)
            }
        }
    }

    private func compareButton(primary: Bool) -> some View {
        Button(action: compare) {
            Text("Compare with the solution").lineLimit(1).frame(maxWidth: .infinity)
        }
        .buttonStyle(.opengrind(primary ? .primary : .secondary, primary ? .medium : .regular))
        .help(card.compareHelp)
    }

    private func quietButton(primary: Bool) -> some View {
        Button(action: quiet) {
            HStack(spacing: 7) {
                if !card.quietGoesBack { Image(systemName: "flag.checkered").font(.ui(11)) }
                Text(card.quiet).lineLimit(1)
            }
            .frame(maxWidth: .infinity)
        }
        .buttonStyle(.opengrind(primary ? .primary : .secondary, primary ? .medium : .regular))
        .help(card.quietHelp ?? (card.quietGoesBack ? "This attempt is saved to History" : "Finish and save this attempt to History"))
    }

    static func symbol(_ mark: SolveFacts.Mark) -> String {
        switch mark {
        case .clean: "checkmark"
        case .helped: "lightbulb"
        case .first: "star.fill"
        case .faster: "bolt"
        }
    }
}

/// A Build stage passed with more to come: the headline, then the stage track, the next stage and Read.
struct StageDoneView: View {
    let stage: StageDone
    let quiet: String?
    let animates: Bool
    let read: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            SolveHeadline(word: stage.headline, quiet: quiet, animates: animates)
            HStack(spacing: 16) {
                HStack(spacing: 4) {
                    ForEach(1...max(1, stage.total), id: \.self) { number in
                        Capsule()
                            .fill(number <= stage.passed ? Palette.positive : number == stage.nextNumber ? Palette.accent : Palette.fillStrong)
                            .frame(width: 34, height: 4)
                    }
                }
                (Text(stage.next).font(.ui(12.5, .semibold)).foregroundColor(Palette.label)
                    + Text(" is open. Its brief is in the left column, and Run now checks stages 1 \(stage.nextNumber == 2 ? "and" : "to") \(stage.nextNumber).")
                    .font(.ui(12.5)).foregroundColor(Palette.label2))
                    .fixedSize(horizontal: false, vertical: true)
                    .frame(maxWidth: .infinity, alignment: .leading)
                Button("Read stage \(stage.nextNumber)", action: read)
                    .buttonStyle(.opengrind(.secondary, .regular))
                    .fixedSize()
            }
            .padding(.leading, 16)
            .padding(.trailing, 14)
            .padding(.vertical, 12)
            .background(Palette.panel, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
    }
}

/// "Solved ✓" beside the difficulty on the statement, once this attempt has solved the question.
struct SolvedPill: View {
    var body: some View {
        HStack(spacing: 4) {
            Text("Solved")
            Image(systemName: "checkmark").font(.ui(9, .bold))
        }
        .font(.ui(11, .semibold))
        .foregroundStyle(Palette.positive)
        .padding(.leading, 7)
        .padding(.trailing, 8)
        .frame(height: 19)
        .background(Palette.panel, in: Capsule())
        .overlay(Capsule().strokeBorder(Palette.positive.opacity(0.3), lineWidth: 1))
        .fixedSize()
        .accessibilityLabel("Solved in this attempt")
    }
}

/// How far along, as a thin green bar that takes the width it is given.
struct MomentBar: View {
    let fraction: Double
    var height: CGFloat = 4

    var body: some View {
        GeometryReader { proxy in
            ZStack(alignment: .leading) {
                Capsule().fill(Palette.fillStrong)
                Capsule().fill(Palette.positive).frame(width: max(height, proxy.size.width * min(1, max(0, fraction))))
            }
        }
        .frame(height: height)
        .accessibilityHidden(true)
    }
}

/// A moment's card: the soft green wash from its leading edge, a green rim, and one rise as it first appears. Every moment's card
/// wears it, so they read as one family.
struct MomentCard: ViewModifier {
    let animates: Bool
    @State private var risen = true

    func body(content: Content) -> some View {
        content
            .background(
                LinearGradient(colors: [Palette.positiveFill.opacity(0.6), Palette.panel], startPoint: .leading, endPoint: UnitPoint(x: 0.46, y: 0.5)),
                in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.positive.opacity(0.2), lineWidth: 1))
            .opacity(risen ? 1 : 0)
            .offset(y: risen ? 0 : 4)
            .onAppear {
                guard animates else { return }
                risen = false
                withAnimation(.easeOut(duration: 0.45).delay(0.55)) { risen = true }
            }
    }
}

extension View {
    func momentCard(animates: Bool) -> some View { modifier(MomentCard(animates: animates)) }
}

/// The results header's soft green while the card shows, with one brighter glow when it first appears.
struct SolveGlow: View {
    let animates: Bool
    @State private var flash: Double = 0

    var body: some View {
        LinearGradient(colors: [Palette.positiveFill.opacity(0.8 + flash), Palette.positiveFill.opacity(0)],
                       startPoint: .leading, endPoint: UnitPoint(x: 0.55, y: 0.5))
            .allowsHitTesting(false)
            .onAppear {
                guard animates else { return }
                withAnimation(.easeOut(duration: 0.4)) { flash = 0.8 }
                withAnimation(.easeOut(duration: 2.0).delay(0.4)) { flash = 0 }
            }
    }
}

/// What a practice room hands its results panel for the moment: the card or a Build stage's line, whether to play it (once, and never
/// with Reduce Motion on), and the buttons' actions.
struct SolveSlot {
    var card: SolveCard?
    var stage: StageDone?
    var animates: Bool
    var isOpening: Bool
    /// Called once the moment is on screen, so it never plays again.
    var drawn: () -> Void
    var goNext: () -> Void
    var compare: () -> Void
    var quiet: () -> Void
    var read: () -> Void
}
