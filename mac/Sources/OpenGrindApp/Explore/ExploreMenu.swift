import AppKit
import OpenGrindCore
import OpenGrindSession

/// A menu item that runs a closure. The item keeps its action alive (a menu item's target is weak).
final class ActionItem: NSMenuItem {
    private let run: () -> Void

    init(_ title: String, symbol: String? = nil, checked: Bool = false, enabled: Bool = true, run: @escaping () -> Void) {
        self.run = run
        super.init(title: title, action: #selector(fire), keyEquivalent: "")
        target = self
        state = checked ? .on : .off
        isEnabled = enabled
        if let symbol { image = NSImage(systemSymbolName: symbol, accessibilityDescription: nil) }
    }

    @available(*, unavailable) required init(coder: NSCoder) { fatalError() }

    @objc private func fire() { run() }
}

extension NSMenuItem {
    /// An item with a submenu.
    static func submenu(_ title: String, _ items: [NSMenuItem]) -> NSMenuItem {
        let item = NSMenuItem(title: title, action: nil, keyEquivalent: "")
        let menu = NSMenu(title: title)
        items.forEach(menu.addItem)
        item.submenu = menu
        return item
    }
}

extension NSMenuItem {
    /// One item of a question's menu, as AppKit draws it.
    @MainActor static func from(_ item: QuestionMenuItem) -> NSMenuItem {
        switch item {
        case .separator: .separator()
        case .submenu(let title, let inner): .submenu(title, inner.map(from))
        case .action(let title, let checked, let enabled, _, let run): ActionItem(title, checked: checked, enabled: enabled, run: run)
        }
    }
}

/// What the right-click menu on an Explore row offers.
extension ExploreModel {
    func menu(for row: CatalogRepository.ExploreRow) -> NSMenu? {
        guard let app else { return nil }
        let menu = NSMenu(title: row.title)
        menu.autoenablesItems = false
        for item in app.questionMenu(id: row.id, entry: CatalogEntry(row: row), open: { [weak self] in self?.open(row, toggles: false) }) {
            menu.addItem(.from(item))
        }
        return menu
    }
}
