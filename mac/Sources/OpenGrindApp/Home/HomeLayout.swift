import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The numbers and words Home and the Goal page work out. Pure, so they are tested without a window.
enum HomeProgress {
    static func fraction(_ done: Int, of total: Int) -> Double { total <= 0 ? 0 : min(1, Double(done) / Double(total)) }

    /// What a card says about how far along you are. Nothing until something is done: the words would say nothing and change nothing.
    static func doneWords(_ done: Int) -> String? { done > 0 ? "\(done.formatted()) done" : nil }

    /// The quiet link beside the goal's name: "Software engineer at Amazon", or the company alone when the goal has no role.
    static func companyLink(role: String?, company: String) -> String {
        let role = role?.trimmingCharacters(in: .whitespacesAndNewlines) ?? ""
        return role.isEmpty ? company : "\(role) at \(company)"
    }

    /// One kind of work has nothing to compare: its tile would be the header's number again.
    static func showsKindTiles(_ tally: WorkTally) -> Bool { tally.kinds.count > 1 }

    /// How many tiles go side by side in a row `width` wide: all of them whenever they fit, and every kind of work does at the smallest window.
    /// Short of that, two even rows, so no tile sits alone on one.
    static func tileColumns(tiles: Int, width: CGFloat, minimum: CGFloat = 104, spacing: CGFloat = 10) -> Int {
        let fit = max(1, Int((width + spacing) / (minimum + spacing)))
        return fit >= tiles ? tiles : max(1, min(fit, (tiles + 1) / 2))
    }

    /// Tiles too narrow for a name and a count on one line. They take the same decision together, so a row keeps one height.
    static func tilesAreCompact(tiles: Int, width: CGFloat, spacing: CGFloat = 10) -> Bool {
        tilesAreCompact(columns: tileColumns(tiles: tiles, width: width, spacing: spacing), width: width, spacing: spacing)
    }

    /// The same for `columns` tiles to a row: beside an open card the rows stay as the page set them, in less width.
    static func tilesAreCompact(columns: Int, width: CGFloat, spacing: CGFloat = 10) -> Bool {
        let columns = CGFloat(max(1, columns))
        return (width - spacing * (columns - 1)) / columns < 190
    }
}

/// How Home fills the page. Pure, so it is tested without a window.
enum HomeLayout {
    static let gap: CGFloat = 14
    /// The least height the short lists' tiles share: a small tile keeps its words and a drawing. Past it the page scrolls.
    static let tilesFloor: CGFloat = 300
    /// The most: on a very tall window the drawings would look blown up.
    static let tilesCeiling: CGFloat = 760
    /// The page width from which the first list is one tall tile beside the others. Narrower, the three small tiles' drawings get too small to read.
    static let featuredWidth: CGFloat = 960
    /// The page width from which an even grid has three columns rather than two.
    static let threeColumns: CGFloat = 760
    /// The page width from which the company band is one row.
    static let wideCompanyBand: CGFloat = 1180

    /// Beside the tall first tile, how many tiles go on the top row and the bottom one: two over three as the design has six, three over
    /// three once Codebase's is the seventh. Nil for any other number, which gets an even grid.
    static func featuredRows(_ tiles: Int) -> (top: Int, bottom: Int)? {
        guard tiles == 6 || tiles == 7 else { return nil }
        let top = (tiles - 1) / 2
        return (top, tiles - 1 - top)
    }

    /// Columns of the even grid. From `threeColumns` up the tiles fit two rows: three columns for six, four for seven, since a third row
    /// overflows the height the tiles share. Narrower, two columns.
    static func gridColumns(tiles: Int, width: CGFloat) -> Int {
        width >= threeColumns ? max(3, (tiles + 1) / 2) : 2
    }

    /// The tiles take what the page leaves, in whole points, between the floor and the ceiling. `above` and `below` are what sits over and
    /// under them; the page's top and bottom margins and the space between parts are counted here.
    static func tilesHeight(page height: CGFloat, above: CGFloat, below: CGFloat) -> CGFloat {
        let left = height - Metrics.pageTop - Metrics.pageMargin - above - below - 14
        return min(tilesCeiling, max(tilesFloor, left.rounded(.down)))
    }
}
