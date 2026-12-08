import Foundation
import Testing
@testable import OpenGrindApp

/// The dropdown's list without its window: rows, groups, the keyboard and the filter.
@Suite("Dropdown")
@MainActor
struct DropdownTests {
    enum Row: Hashable { case a, b, c, note, refresh, custom }

    static func controller(_ items: [DropdownItem<Row>], selection: Row? = nil, filterable: Bool = false) -> (DropdownController<Row>, Box) {
        let controller = DropdownController<Row>()
        let box = Box()
        controller.selection = selection
        controller.filterable = filterable
        controller.onChoose = { box.chosen.append($0) }
        controller.setItems(items)
        return (controller, box)
    }

    final class Box { var chosen: [Row] = [] }

    static let models: [DropdownItem<Row>] = [
        DropdownItem(id: .a, title: "Haiku 5.5", subtitle: "The talker", keywords: "claude-haiku-5-5"),
        DropdownItem(id: .b, title: "Sonnet 5.5", subtitle: "The thinker", isEnabled: false),
        DropdownItem(id: .c, title: "Opus 5.5", subtitle: "Dossiers and reports"),
        DropdownItem(id: .note, kind: .note, title: "Server not reachable", group: "Server"),
        DropdownItem(id: .refresh, kind: .action, title: "Refresh", group: "", keepsOpen: true),
        DropdownItem(id: .custom, title: "Custom model id…", group: "", pinned: true),
    ]

    @Test func arrowsSkipWhatCantBeChosen() {
        let (list, box) = Self.controller(Self.models, selection: .a)
        #expect(list.highlighted == .a, "opens on the selection")
        list.handle(.down)
        #expect(list.highlighted == .c, "Sonnet is disabled")
        list.handle(.down)
        #expect(list.highlighted == .refresh, "the note is skipped")
        list.handle(.end)
        #expect(list.highlighted == .custom)
        list.handle(.down)
        #expect(list.highlighted == .custom, "no wrapping")
        list.handle(.home)
        #expect(list.highlighted == .a)
        list.handle(.down)
        list.handle(.choose)
        #expect(box.chosen == [.c])
    }

    @Test func aDisabledRowOrANoteCantBeChosen() {
        let (list, box) = Self.controller(Self.models)
        list.choose(.b)
        list.choose(.note)
        #expect(box.chosen.isEmpty)
        list.choose(.refresh)
        #expect(box.chosen == [.refresh])
    }

    @Test func groupsGetRulesAndNamedHeaders() {
        let (list, _) = Self.controller(Self.models)
        let shape = list.lines.map { line -> String in
            switch line {
            case .header(let name, _): "header \(name)"
            case .rule: "rule"
            case .item(let item): item.title
            case .noMatch: "no match"
            }
        }
        #expect(shape == ["Haiku 5.5", "Sonnet 5.5", "Opus 5.5", "rule", "header Server", "Server not reachable", "rule",
                          "Refresh", "Custom model id…"])
        let rows = 3 * DropdownMetrics.richRowHeight + 3 * DropdownMetrics.rowHeight
        #expect(list.contentHeight == 2 * DropdownMetrics.inset + rows + 2 * DropdownMetrics.ruleHeight + DropdownMetrics.headerHeight)
    }

    /// A long list filters as you type: options by title, subtitle or id; actions stay; notes go.
    @Test func typingFiltersALongList() {
        let (list, box) = Self.controller(Self.models, filterable: true)
        for character in "haiku-5" { list.handle(.character(String(character))) }
        #expect(list.filter == "haiku-5")
        #expect(list.visibleItems.map(\.id) == [.a, .refresh, .custom], "matched by its id")
        #expect(list.highlighted == .a)
        list.handle(.character("x"))
        #expect(list.visibleItems.map(\.id) == [.refresh, .custom])
        #expect(list.lines.contains { if case .noMatch = $0 { true } else { false } })
        list.handle(.backspace)
        list.handle(.escape)
        #expect(list.filter.isEmpty, "escape clears the filter before it closes")
        #expect(list.visibleItems.count == Self.models.count)
        for character in "thin" { list.handle(.character(String(character))) }
        #expect(list.visibleItems.map(\.id) == [.b, .refresh, .custom], "Sonnet's subtitle matches")
        #expect(list.choosableIDs == [.refresh, .custom], "but it is disabled")
        #expect(box.chosen.isEmpty)
    }

    /// A short list jumps to the row starting with what was typed, as a menu does.
    @Test func aSearchForNamesFindsWordsNotPiecesOfWords() {
        let rows: [DropdownItem<Row>] = [
            DropdownItem(id: .note, title: "Any company", leavesWhenSearched: true),
            DropdownItem(id: .a, title: "Acme Networks"),
            DropdownItem(id: .b, title: "Round Two Labs"),
            DropdownItem(id: .c, title: "Two Sigma"),
            DropdownItem(id: .refresh, title: "Bytedance", keywords: "Two Bytes"),
        ]
        let (controller, box) = Self.controller(rows, selection: .note, filterable: true)
        controller.searchesNames = true
        "two".forEach { controller.handle(.character(String($0))) }
        #expect(controller.visibleItems.map(\.id) == [.b, .c, .refresh], "whole words in the given order, then another name; never Networks")
        controller.handle(.backspace)
        controller.handle(.backspace)
        #expect(controller.visibleItems.map(\.id) == [.b, .c, .refresh])
        controller.handle(.backspace)
        #expect(controller.visibleItems.map(\.id) == rows.map(\.id), "nothing typed, everything back in its order")

        "any".forEach { controller.handle(.character(String($0))) }
        #expect(controller.visibleItems.isEmpty, "\"Any company\" isn't a company")
        (0..<3).forEach { _ in controller.handle(.backspace) }

        "sigma".forEach { controller.handle(.character(String($0))) }
        #expect(controller.highlighted == .c)
        controller.handle(.choose)
        #expect(box.chosen == [.c], "Return takes the best match")
    }

    @Test func aSearchForNamesPutsTheClosestFirst() {
        let rows: [DropdownItem<Row>] = [DropdownItem(id: .a, title: "Twofold"), DropdownItem(id: .b, title: "Round Two"), DropdownItem(id: .c, title: "Two")]
        let (controller, _) = Self.controller(rows, filterable: true)
        controller.searchesNames = true
        "two".forEach { controller.handle(.character(String($0))) }
        #expect(controller.visibleItems.map(\.id) == [.c, .b, .a])
        #expect(controller.highlighted == .c)
        controller.setItems(Array(rows.prefix(2)))
        #expect(controller.visibleItems.map(\.id) == [.b, .a], "new rows aren't answered from the last search")
    }

    @Test func modelListsStillMatchAnywhere() {
        let (controller, _) = Self.controller(Self.models, filterable: true)
        "aiku".forEach { controller.handle(.character(String($0))) }
        #expect(controller.visibleItems.map(\.id).contains(.a))
    }

    @Test func typingSelectsInAShortList() {
        let (list, box) = Self.controller(Self.models, selection: .a)
        let start = Date()
        list.handle(.character("o"), now: start)
        #expect(list.highlighted == .c)
        list.handle(.character("c"), now: start.addingTimeInterval(0.3))
        #expect(list.highlighted == .c, "nothing starts with “oc”: the highlight stays")
        list.handle(.character("c"), now: start.addingTimeInterval(1.5))
        #expect(list.highlighted == .custom, "after a pause typing starts again")
        list.handle(.character(" "), now: start.addingTimeInterval(3))
        #expect(box.chosen == [.custom], "space chooses once typing has paused")
        #expect(list.filter.isEmpty)
    }

    @Test func widthFitsTheWidestRow() {
        let short = DropdownItem(id: Row.a, title: "Low")
        let long = DropdownItem(id: Row.b, title: "Gemini 3.1 Flash-Lite", subtitle: "The cheapest calls; older and weaker",
                                detail: "$0.25 / $1.50 per 1M", detailMono: true,
                                badges: [DropdownBadge(text: "Recommended for the talker", tone: .accent)])
        #expect(DropdownMetrics.width(of: long) > DropdownMetrics.width(of: short) + 200)
        let (list, _) = Self.controller([short, long])
        #expect(list.fittingWidth == DropdownMetrics.width(of: long) + 2 * DropdownMetrics.inset)
    }
}
