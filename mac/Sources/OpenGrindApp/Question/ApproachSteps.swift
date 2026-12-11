import Foundation

/// A DSA or SQL solution read a step at a time, as a system design one is: the question, the hints, each approach from the first idea
/// to the best, the best one's code in every language it has, and the mistakes to avoid. Pure, so it is tested without a window.
enum ApproachSteps {
    enum Kind: Equatable {
        case question
        case hints
        /// The approach at this index.
        case approach(Int)
        /// An editorial with no approaches to read it with.
        case writeUp
        case code
        case mistakes
    }

    struct Step: Equatable {
        var number: Int
        var kind: Kind
        var title: String
        /// Under the title in the reader's list: "3 hints", "O(n) time · best", "4 languages".
        var detail: String?
        /// What the Solutions tab's card calls it, the approach's name left out: "First approach", "Better approach".
        var cardTitle: String
    }

    /// The steps in order, the question first (step 0) when there is one to show.
    static func steps(_ solution: ApproachSolution, hints: Int, hasQuestion: Bool = true) -> [Step] {
        var steps: [Step] = []
        func add(_ kind: Kind, _ title: String, detail: String? = nil, card: String? = nil) {
            let number = steps.isEmpty && !hasQuestion ? 1 : (steps.last.map { $0.number + 1 } ?? 0)
            steps.append(Step(number: number, kind: kind, title: title, detail: detail, cardTitle: card ?? title))
        }
        if hasQuestion { add(.question, "The question") }
        if hints > 0 { add(.hints, "Hints", detail: hints == 1 ? "1 hint" : "\(hints) hints") }
        let best = best(solution)
        for (index, approach) in solution.approaches.enumerated() {
            var detail = approach.time.isEmpty ? nil : "\(time(approach.time)) time"
            if index == best, solution.approaches.count > 1 { detail = detail.map { "\($0) · best" } ?? "best" }
            add(.approach(index), approach.name, detail: detail, card: cardName(index, best: best, count: solution.approaches.count))
        }
        if solution.approaches.isEmpty, solution.editorial != nil { add(.writeUp, "The solution") }
        if let best, !ApproachSolution.languages(solution.approaches[best]).isEmpty {
            let languages = ApproachSolution.languages(solution.approaches[best])
            add(.code, "The code", detail: languages.count == 1 ? ApproachSolution.title(languages[0]) : "\(languages.count) languages")
        }
        if hasMistakes(solution) { add(.mistakes, "Mistakes to avoid") }
        return steps
    }

    /// The approach that counts as best: the one marked optimal, else the last.
    static func best(_ solution: ApproachSolution) -> Int? {
        solution.approaches.firstIndex(where: \.optimal) ?? (solution.approaches.isEmpty ? nil : solution.approaches.count - 1)
    }

    /// The card's name for an approach, which doesn't give it away.
    static func cardName(_ index: Int, best: Int?, count: Int) -> String {
        if count == 1 { return "The approach" }
        if index == 0 { return "First approach" }
        if index == best { return "Better approach" }
        return "Approach \(index + 1)"
    }

    /// "O(n^2)" as "O(n²)".
    static func time(_ text: String) -> String {
        Format.constraint(text)
    }

    /// The best approach's bugs, each once.
    static func bugs(_ solution: ApproachSolution) -> [String] {
        guard let best = best(solution) else { return [] }
        var bugs: [String] = []
        for bug in solution.approaches[best].commonBugs where !bugs.contains(bug) { bugs.append(bug) }
        return bugs
    }

    static func hasMistakes(_ solution: ApproachSolution) -> Bool {
        !solution.wrongIdeas.isEmpty || !bugs(solution).isEmpty
    }

    /// The step a number names, if any.
    static func step(_ number: Int, in steps: [Step]) -> Step? {
        steps.first { $0.number == number }
    }
}
