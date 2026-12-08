import Foundation
import OpenGrindCore
import OpenGrindSession

/// The three steps of Share your interview, and the rules each one keeps: what it needs before Continue, how the rounds' stages
/// follow from the parts ticked, and how the list of questions in step 2 maps onto the draft's rounds. No view here.
enum ShareStep: Int, CaseIterable, Comparable {
    case interview, asked, review

    var title: String {
        switch self {
        case .interview: "The interview"
        case .asked: "What they asked"
        case .review: "Review"
        }
    }

    static func < (a: ShareStep, b: ShareStep) -> Bool { a.rawValue < b.rawValue }

    /// The step a draft opens on. One saved before the steps opens on the first, with what it holds.
    static func of(_ draft: ShareDraft) -> ShareStep { draft.step.flatMap(ShareStep.init(rawValue:)) ?? .interview }
}

enum ShareFlow {
    // MARK: Step 1

    /// The parts of the process step 1 offers, earliest first: the stage each sets, and its name there.
    static let parts: [(id: String, name: String)] = [("oa", "Online assessment"), ("phone", "Phone screen"), ("loop", "Onsite")]

    /// How it went: the API's outcomes, and Rather not say, which sends none.
    static let outcomes: [(id: String, title: String)] = [
        ("offer", "Offer"), ("rejected", "No offer"), ("waiting", "Still waiting"), ("unsaid", "Rather not say"),
    ]

    /// The outcome as the API takes it: Rather not say is no outcome.
    static func sentOutcome(_ raw: String?) -> String? { raw == "unsaid" ? nil : raw }

    enum When: CaseIterable, Hashable {
        case thisMonth, lastMonth, earlier

        var title: String {
            switch self {
            case .thisMonth: "This month"
            case .lastMonth: "Last month"
            case .earlier: "Earlier…"
            }
        }
    }

    static var utc: Calendar {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        return calendar
    }

    /// Whole months from `date` back to `now`, in UTC, as the post's month is.
    static func monthsBack(_ date: Date, now: Date) -> Int {
        let a = utc.dateComponents([.year, .month], from: date), b = utc.dateComponents([.year, .month], from: now)
        return ((b.year ?? 0) - (a.year ?? 0)) * 12 + (b.month ?? 0) - (a.month ?? 0)
    }

    static func when(of date: Date, now: Date = Date()) -> When {
        switch monthsBack(date, now: now) {
        case ...0: .thisMonth
        case 1: .lastMonth
        default: .earlier
        }
    }

    /// The date a chip sets: today, a month ago, or two months ago for Earlier, whose month and year are then picked.
    static func date(for when: When, now: Date = Date()) -> Date {
        let back = when == .thisMonth ? 0 : when == .lastMonth ? 1 : 2
        return utc.date(byAdding: .month, value: -back, to: now) ?? now
    }

    /// What step 1 needs before Continue: only the company.
    static func interviewProblem(_ draft: ShareDraft) -> String? {
        draft.company.isEmpty ? "Choose the company first." : nil
    }

    // MARK: Stages from the parts

    /// Each round's stage from the parts ticked: the first round gets the earliest part, the last the latest, and a round between them
    /// the part at its place, never past the latest. Nil when no part is ticked: the rounds keep the stages they have.
    static func stages(rounds count: Int, parts: [String]) -> [String]? {
        let ordered = Self.parts.map(\.id).filter(parts.contains)
        guard let first = ordered.first, let last = ordered.last, count > 0 else { return nil }
        return (0..<count).map { index in
            if index == 0 { return first }
            if index == count - 1 { return last }
            return ordered[min(index, ordered.count - 1)]
        }
    }

    /// A draft from the older form, which had no steps: a round whose stage isn't the default was chosen there, so ticking parts in
    /// step 1 leaves it alone. Run once, as the draft opens; it then has a step.
    static func migrate(_ draft: inout ShareDraft) {
        guard draft.step == nil else { return }
        let standard = ShareDraft.DraftRound().roundStage
        for index in draft.rounds.indices where draft.rounds[index].stageChosen == nil {
            draft.rounds[index].stageChosen = draft.rounds[index].roundStage != standard
        }
        draft.step = ShareStep.interview.rawValue
    }

    /// Sets the stage of every round whose stage wasn't picked from its own menu.
    static func applyStages(_ draft: inout ShareDraft) {
        guard let stages = stages(rounds: draft.rounds.count, parts: draft.parts ?? []) else { return }
        for index in draft.rounds.indices where draft.rounds[index].stageChosen != true {
            let category = draft.rounds[index].roundCategory
            if draft.rounds[index].stage != stages[index] || draft.rounds[index].category != category {
                draft.rounds[index].stage = stages[index]
                draft.rounds[index].category = category
            }
        }
    }

    // MARK: Step 2: the list

    /// One question in step 2's list: where it is in the draft, and the round it's in.
    struct Row: Identifiable, Hashable {
        var round: UUID
        var index: Int
        /// 1-based.
        var roundNumber: Int
        var question: Experience.QuestionRef

        /// What a drag carries.
        var id: String { "\(round.uuidString)/\(index)" }

        static func parse(_ id: String) -> (round: UUID, index: Int)? {
            let parts = id.split(separator: "/")
            guard parts.count == 2, let round = UUID(uuidString: String(parts[0])), let index = Int(parts[1]) else { return nil }
            return (round, index)
        }
    }

    static func rows(_ draft: ShareDraft) -> [Row] {
        draft.rounds.enumerated().flatMap { number, round in
            round.questions.enumerated().map { Row(round: round.id, index: $0.offset, roundNumber: number + 1, question: $0.element) }
        }
    }

    /// A question goes in a round of its own after the last; its category is the question's, or for a new one the last round's.
    static func add(_ question: Experience.QuestionRef, category: String?, to draft: inout ShareDraft) {
        if let id = question.id, draft.rounds.contains(where: { $0.questions.contains { $0.id == id } }) { return }
        // The blank round a new draft starts with takes the first question.
        if draft.rounds.count == 1, !draft.rounds[0].hasContent, draft.rounds[0].stageChosen != true {
            draft.rounds[0].questions = [question]
            draft.rounds[0].category = category ?? draft.rounds[0].category
            draft.rounds[0].stage = draft.rounds[0].roundStage
        } else {
            var round = ShareDraft.DraftRound()
            round.minutes = nil
            round.category = category ?? draft.rounds.last?.roundCategory ?? "dsa"
            round.questions = [question]
            draft.rounds.append(round)
        }
        applyStages(&draft)
    }

    static func remove(_ row: String, from draft: inout ShareDraft) {
        guard let place = Row.parse(row), let r = draft.rounds.firstIndex(where: { $0.id == place.round }),
              place.index < draft.rounds[r].questions.count else { return }
        draft.rounds[r].questions.remove(at: place.index)
        dropEmptyRounds(&draft)
        applyStages(&draft)
    }

    /// A row dragged onto another joins that round, after it. Dragged to the end (`onto` nil), it gets a round of its own after the last.
    static func move(_ row: String, onto target: String?, in draft: inout ShareDraft) {
        guard let from = Row.parse(row), let r = draft.rounds.firstIndex(where: { $0.id == from.round }),
              from.index < draft.rounds[r].questions.count, row != target else { return }
        let moving = draft.rounds[r].questions[from.index]
        let category = draft.rounds[r].roundCategory
        if let target, let to = Row.parse(target), draft.rounds.contains(where: { $0.id == to.round }) {
            draft.rounds[r].questions.remove(at: from.index)
            guard let t = draft.rounds.firstIndex(where: { $0.id == to.round }) else { return }
            var at = to.index + 1
            if t == r, from.index < to.index { at -= 1 }
            draft.rounds[t].questions.insert(moving, at: min(max(at, 0), draft.rounds[t].questions.count))
        } else {
            // Already alone in the last round: nothing to do.
            if r == draft.rounds.count - 1, draft.rounds[r].questions.count == 1 { return }
            draft.rounds[r].questions.remove(at: from.index)
            var round = ShareDraft.DraftRound()
            round.minutes = nil
            round.category = category
            round.questions = [moving]
            draft.rounds.append(round)
        }
        dropEmptyRounds(&draft)
        applyStages(&draft)
    }

    /// A round left with nothing in it goes, unless it's the only one.
    static func dropEmptyRounds(_ draft: inout ShareDraft) {
        draft.rounds.removeAll { !$0.hasContent }
        if draft.rounds.isEmpty { draft.rounds = [ShareDraft.DraftRound()] }
    }

    /// The round's stage, picked from its tag's menu: the parts ticked no longer set it.
    static func setStage(_ stage: String, round id: UUID, in draft: inout ShareDraft) {
        guard let index = draft.rounds.firstIndex(where: { $0.id == id }) else { return }
        let category = draft.rounds[index].roundCategory
        draft.rounds[index].stage = stage
        draft.rounds[index].category = category
        draft.rounds[index].stageChosen = true
    }

    /// Questions the catalog doesn't have yet, which the API takes at most three of in a post.
    static let newQuestionLimit = 3

    static func newCount(_ draft: ShareDraft) -> Int { draft.rounds.flatMap(\.questions).filter { $0.id == nil }.count }

    /// What step 2 needs before Continue: a question, and no more new ones than a post can carry. An older draft's round notes count.
    static func askedProblem(_ draft: ShareDraft) -> String? {
        let hasQuestion = draft.rounds.contains { !$0.questions.isEmpty }
        let hasNote = draft.rounds.contains { !$0.notes.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
        if !hasQuestion && !hasNote { return "Add a question they asked." }
        if newCount(draft) > newQuestionLimit {
            return "A post can have \(newQuestionLimit) new questions at most. Remove one, or pick it from the catalog."
        }
        return nil
    }

    /// What stops the step from going on, nil when nothing does. Review checks the steps before it too.
    static func problem(at step: ShareStep, in draft: ShareDraft) -> String? {
        switch step {
        case .interview: interviewProblem(draft)
        case .asked: askedProblem(draft)
        case .review: interviewProblem(draft) ?? askedProblem(draft)
        }
    }

    /// "5 questions · 3 rounds" under step 2's list.
    static func tally(_ draft: ShareDraft) -> String {
        let questions = draft.rounds.flatMap(\.questions).count
        let rounds = draft.rounds.filter(\.hasContent).count
        return "\(Format.count(questions, "question")) · \(Format.count(rounds, "round"))"
    }

    // MARK: The words

    /// Under "Sign in to share", on the page and on the sign-in sheet.
    static let signInWords = "You can edit or delete your post later. It's anonymous unless you choose to show a name."

    /// A category as a question's tag says it.
    static func categoryName(_ id: String?) -> String? {
        switch id {
        case "dsa": "Coding"
        case "system-design": "System design"
        case "behavioural": "Behavioural"
        case "build": "Build"
        case "sql": "SQL"
        case "fundamentals": "Fundamentals"
        case "debug-review": "Codebase"
        default: nil
        }
    }

    /// What the done screen says the post adds: questions asked there that count once it's live, and new ones that go for review.
    struct Adds: Equatable {
        var asked: Int
        var new: Int
    }

    static func adds(_ post: Experience) -> Adds {
        Adds(asked: Set(post.questionIDs).count, new: post.newQuestionCount)
    }
}
