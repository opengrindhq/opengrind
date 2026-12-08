import AppKit

final class AppKitHost: NSObject, Host, NSTableViewDataSource, NSTableViewDelegate {
    let model: ExploreModel
    let window: NSWindow
    let table = NSTableView()
    let scroll = NSScrollView()
    var name: String { "AppKit NSTableView" }
    private let symbols = statusSymbols.map { NSImage(systemSymbolName: $0, accessibilityDescription: nil)! }

    init(model: ExploreModel) {
        self.model = model
        let cols: [(String, String, CGFloat, SortKey?)] = [
            ("status", "", 24, nil), ("title", "Title", 320, .title), ("difficulty", "Difficulty", 80, .difficulty),
            ("companies", "Companies", 260, nil), ("lastAsked", "Last asked", 90, .lastAsked), ("times", "6 mo", 50, .times)]
        for (id, title, w, key) in cols {
            let c = NSTableColumn(identifier: .init(id)); c.title = title; c.width = w
            if let key { c.sortDescriptorPrototype = NSSortDescriptor(key: key.rawValue, ascending: true) }
            table.addTableColumn(c)
        }
        scroll.documentView = table
        scroll.hasVerticalScroller = true
        window = makeWindow(scroll)
        super.init()
        table.dataSource = self; table.delegate = self
        table.usesAlternatingRowBackgroundColors = true
    }

    func open() { model.reload(); table.reloadData() }
    func apply(_ step: Step) {
        switch step {
        case .filter(let f): model.filter = f; model.reload(); table.reloadData()
        case .sort(let k, let asc): table.sortDescriptors = [NSSortDescriptor(key: k.rawValue, ascending: asc)]
        }
    }
    func ready(after gen: Int) -> Bool { model.generation > gen }
    var scrollView: NSScrollView? { scroll }

    func tableView(_ tv: NSTableView, sortDescriptorsDidChange old: [NSSortDescriptor]) {
        guard let d = tv.sortDescriptors.first, let k = d.key, let key = SortKey(rawValue: k) else { return }
        model.sort = Sort(key: key, ascending: d.ascending); model.reload(); tv.reloadData()
    }
    func numberOfRows(in tv: NSTableView) -> Int { model.rows.count }
    func tableView(_ tv: NSTableView, viewFor col: NSTableColumn?, row: Int) -> NSView? {
        guard let col else { return nil }
        let r = model.rows[row]
        let cell = cell(tv, col.identifier)
        switch col.identifier.rawValue {
        case "status": cell.imageView?.image = symbols[r.status]
        case "title": cell.textField?.stringValue = r.title
        case "difficulty": cell.textField?.stringValue = difficultyNames[r.difficulty]
        case "companies": cell.textField?.stringValue = r.companies; cell.textField?.textColor = .secondaryLabelColor
        case "lastAsked": cell.textField?.stringValue = r.lastAsked
        default: cell.textField?.stringValue = "\(r.times)"
        }
        return cell
    }
    private func cell(_ tv: NSTableView, _ id: NSUserInterfaceItemIdentifier) -> NSTableCellView {
        if let v = tv.makeView(withIdentifier: id, owner: nil) as? NSTableCellView { return v }
        let v = NSTableCellView(); v.identifier = id
        let sub: NSView
        if id.rawValue == "status" { let i = NSImageView(); v.imageView = i; sub = i }
        else { let t = NSTextField(labelWithString: ""); t.lineBreakMode = .byTruncatingTail; v.textField = t; sub = t }
        // Frame-based, not Auto Layout: cells are created on every scroll step.
        sub.frame = NSRect(x: 2, y: 2, width: 100, height: 17); sub.autoresizingMask = [.width]; v.addSubview(sub)
        return v
    }
}
