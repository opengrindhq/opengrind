import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// One thing the right-click menu on a question offers. The rules are written once; AppKit tables and SwiftUI rows each draw them.
enum QuestionMenuItem {
    case action(_ title: String, checked: Bool = false, enabled: Bool = true, destructive: Bool = false, run: () -> Void)
    case submenu(_ title: String, [QuestionMenuItem])
    case separator

    var title: String? {
        switch self {
        case .action(let title, _, _, _, _), .submenu(let title, _): title
        case .separator: nil
        }
    }
}

extension AppModel {
    /// Only what can be done for that question. `beforeSession` runs before a session starts, so a row can say which list it is
    /// worked from. `onRemove` is how a list of yours takes the question out.
    func questionMenu(id: String, entry: CatalogEntry, open: @escaping () -> Void,
                      beforeSession: (() -> Void)? = nil, onRemove: (() -> Void)? = nil) -> [QuestionMenuItem] {
        var items: [QuestionMenuItem] = [.action("Open", run: open)]
        let work = workKind(id)

        // A card or a story has no room: Practice could only do what Open does, and from a list it would leave the list.
        let sessions: [(String, SessionKind)] = work == .fundamentals || work == .behavioural ? [] : [("Learn", .learn), ("Practice", .practice), ("Interview", .interview)]
        let offered = sessions.filter { entry.supports($0.1) }
        if !offered.isEmpty {
            items.append(.separator)
            for (title, kind) in offered {
                items.append(.action(title, enabled: canStartSomethingNew) { [self] in
                    beforeSession?()
                    startSession(on: id, kind: kind)
                })
            }
        }

        // A mark is a coding or SQL question's status; a story, a card and a design have their own ways of being done.
        let marks = entry.isPlayable && (work == .coding || work == .sql)
        let lists = !progressIsReadOnly
        if marks || lists { items.append(.separator) }
        if marks {
            let current = progress.marks[id]?.status
            var statuses: [QuestionMenuItem] = QuestionStatus.allCases.map { status in
                .action(status.title, checked: current == status) { [self] in setMark(status, on: id) }
            }
            if current != nil {
                statuses.append(.separator)
                statuses.append(.action("Clear my mark") { [self] in setMark(nil, on: id) })
            }
            items.append(.submenu("Mark as", statuses))
        }
        if lists {
            var mine: [QuestionMenuItem] = progress.myLists.map { list in
                let has = list.allItems.contains { $0.id == id }
                return .action(list.name, checked: has, enabled: !has) { [self] in addToMyList(list.id, question: id) }
            }
            if !mine.isEmpty { mine.append(.separator) }
            mine.append(.action("New list…") { [self] in listSheet = .newList(adding: id) })
            items.append(.submenu("Add to list", mine))
        }
        if let onRemove {
            items.append(.separator)
            items.append(.action("Remove from list", destructive: true, run: onRemove))
        }
        return items
    }
}

/// The right-click menu of a question in a SwiftUI row. A view of its own so its items are only worked out when the menu shows,
/// which matters on a list of hundreds of rows.
struct QuestionContextMenu: View {
    let app: AppModel
    let id: String
    let entry: CatalogEntry
    let open: () -> Void
    var beforeSession: (() -> Void)?
    var onRemove: (() -> Void)?

    var body: some View {
        QuestionMenuItems(items: app.questionMenu(id: id, entry: entry, open: open, beforeSession: beforeSession, onRemove: onRemove))
    }
}

private struct QuestionMenuItems: View {
    let items: [QuestionMenuItem]

    var body: some View {
        ForEach(Array(items.enumerated()), id: \.offset) { _, item in
            switch item {
            case .separator:
                Divider()
            case .submenu(let title, let inner):
                Menu(title) { QuestionMenuItems(items: inner) }
            case .action(let title, let checked, let enabled, let destructive, let run):
                if checked {
                    Toggle(title, isOn: Binding(get: { true }, set: { _ in run() })).disabled(!enabled)
                } else {
                    Button(title, role: destructive ? .destructive : nil, action: run).disabled(!enabled)
                }
            }
        }
    }
}
