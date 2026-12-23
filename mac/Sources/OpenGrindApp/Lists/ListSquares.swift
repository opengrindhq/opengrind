import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// One question of a list as a small square: how hard it is, in the accent's three strengths, or green once it is done.
struct SquareMark: Hashable {
    enum Strength: Int, CaseIterable { case easy, medium, hard }

    var strength: Strength
    var isDone: Bool
}

/// A square as it is drawn. In a very long list one stands for several questions, and its green covers the share of them that is done.
struct ListSquare: Hashable {
    var strength: SquareMark.Strength
    var done: Double
}

/// Where a list's squares go. Pure, so the lines are tested without a window.
struct SquareGrid: Equatable {
    var size: CGFloat = 9
    var gap: CGFloat = 3
    /// Past this many lines a square stands for more than one question. Nil lets them run on.
    var maxLines: Int?

    /// How many squares fit side by side.
    func perLine(width: CGFloat) -> Int { max(1, Int((width + gap) / (size + gap))) }

    /// How many questions one square stands for.
    func questionsPerSquare(count: Int, width: CGFloat) -> Int {
        guard let maxLines else { return 1 }
        let room = perLine(width: width) * maxLines
        return max(1, (count + room - 1) / room)
    }

    func lines(count: Int, width: CGFloat) -> Int {
        let share = questionsPerSquare(count: count, width: width)
        let squares = (count + share - 1) / share
        let line = perLine(width: width)
        return (squares + line - 1) / line
    }

    func height(count: Int, width: CGFloat) -> CGFloat {
        let lines = lines(count: count, width: width)
        return lines == 0 ? 0 : CGFloat(lines) * (size + gap) - gap
    }

    /// The squares to draw at this width. One that stands for several has the strength most of them have, the harder on a tie.
    func squares(_ marks: [SquareMark], width: CGFloat) -> [ListSquare] {
        let share = questionsPerSquare(count: marks.count, width: width)
        guard share > 1 else { return marks.map { ListSquare(strength: $0.strength, done: $0.isDone ? 1 : 0) } }
        return stride(from: 0, to: marks.count, by: share).map { start in
            let part = marks[start..<min(start + share, marks.count)]
            let counts = SquareMark.Strength.allCases.map { strength in part.count { $0.strength == strength } }
            let most = counts.max() ?? 0
            let strength = SquareMark.Strength.allCases.last { counts[$0.rawValue] == most } ?? .easy
            return ListSquare(strength: strength, done: Double(part.count(where: \.isDone)) / Double(part.count))
        }
    }
}

/// A list's questions as squares, in the list's order. One drawing, however many there are.
struct ListSquares: View {
    let marks: [SquareMark]
    var grid = SquareGrid()

    var body: some View {
        // Read here, so the drawing follows the colour theme.
        let accent = Palette.accentStroke
        SquaresHeight(grid: grid, count: marks.count) {
            Canvas { context, size in
                let perLine = grid.perLine(width: size.width)
                let isDark = context.environment.colorScheme == .dark
                for (index, square) in grid.squares(marks, width: size.width).enumerated() {
                    let step = grid.size + grid.gap
                    let box = CGRect(x: CGFloat(index % perLine) * step, y: CGFloat(index / perLine) * step, width: grid.size, height: grid.size)
                    let shape = Path(roundedRect: box, cornerRadius: SquareInk.radius(grid.size), style: .continuous)
                    if square.done < 1 { context.fill(shape, with: .color(accent.opacity(SquareInk.opacity(square.strength, isDark: isDark)))) }
                    if square.done > 0 {
                        var green = context
                        green.clip(to: Path(CGRect(x: box.minX, y: box.minY, width: box.width * square.done, height: box.height)))
                        green.fill(shape, with: .color(Palette.positive))
                    }
                }
            }
        }
        .accessibilityHidden(true)
    }
}

enum SquareInk {
    static func radius(_ size: CGFloat) -> CGFloat { size < 11 ? 2.5 : size < 15 ? 3.5 : 4 }

    static func opacity(_ strength: SquareMark.Strength, isDark: Bool) -> Double {
        switch strength {
        case .easy: isDark ? 0.17 : 0.13
        case .medium: isDark ? 0.31 : 0.24
        case .hard: isDark ? 0.5 : 0.42
        }
    }
}

/// As wide as it is offered and as tall as the squares need at that width, so nothing is measured first and nothing moves after.
private struct SquaresHeight: Layout {
    let grid: SquareGrid
    let count: Int

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.finiteWidth ?? 200
        return CGSize(width: width, height: grid.height(count: count, width: width))
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        for view in subviews { view.place(at: bounds.origin, proposal: ProposedViewSize(bounds.size)) }
    }
}

extension AppModel {
    /// A question's square. A story and a card have no difficulty, so theirs is the lightest.
    func squareMark(_ id: String) -> SquareMark {
        let shows = workKind(id).map { ListDetailView.rowShowsDifficulty($0) } ?? false
        let strength: SquareMark.Strength = switch shows ? rowDifficulty(id) : nil {
        case .medium?: .medium
        case .hard?: .hard
        default: .easy
        }
        return SquareMark(strength: strength, isDone: isDone(id))
    }

    /// A list's squares in its page's order, a question listed twice once.
    func squares(of list: ListView) -> [SquareMark] {
        var seen = Set<String>()
        return placements(in: list).map(\.item.id).filter { seen.insert($0).inserted }.map(squareMark)
    }
}
