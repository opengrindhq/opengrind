import SwiftUI

final class UIState: ObservableObject {
    @Published var filter: Filter = .all
    @Published var sortOrder: [KeyPathComparator<Row>] = [KeyPathComparator(\Row.title)]
}

struct ExploreView: View {
    @ObservedObject var model: ExploreModel
    @ObservedObject var state: UIState

    var body: some View {
        VStack(spacing: 0) {
            Picker("", selection: $state.filter) {
                ForEach(Filter.allCases, id: \.self) { Text($0.label).tag($0) }
            }.pickerStyle(.segmented).padding(6)
            Table(model.rows, sortOrder: $state.sortOrder) {
                TableColumn("") { r in
                    Image(systemName: statusSymbols[r.status]).foregroundStyle(r.status == 2 ? Color.green : Color.secondary)
                }.width(24)
                TableColumn("Title", value: \.title) { r in
                    Text(r.title).onAppear { if r.id == model.expectedFirst { model.firstDrawn = true } }
                }
                TableColumn("Difficulty", value: \.difficulty) { r in Text(difficultyNames[r.difficulty]) }.width(80)
                TableColumn("Companies") { r in Text(r.companies).foregroundStyle(.secondary) }
                TableColumn("Last asked", value: \.lastAsked) { r in Text(r.lastAsked) }.width(90)
                TableColumn("6 mo", value: \.times) { r in Text("\(r.times)") }.width(50)
            }
        }
        .onChange(of: state.filter) { _, f in model.filter = f; model.reload() }
        .onChange(of: state.sortOrder) { _, o in
            guard let c = o.first else { return }
            let key: SortKey = c.keyPath == \Row.title ? .title : c.keyPath == \Row.difficulty ? .difficulty
                : c.keyPath == \Row.lastAsked ? .lastAsked : .times
            model.sort = Sort(key: key, ascending: c.order == .forward); model.reload()
        }
    }
}

final class SwiftUIHost: Host {
    let model: ExploreModel
    let state = UIState()
    let window: NSWindow
    var name: String { "SwiftUI Table" }

    init(model: ExploreModel) {
        self.model = model
        window = makeWindow(NSHostingView(rootView: ExploreView(model: model, state: state)))
    }
    func open() { model.reload() }
    func apply(_ step: Step) {
        switch step {
        case .filter(let f): state.filter = f
        case .sort(let k, let asc):
            let c: KeyPathComparator<Row>
            let o: SortOrder = asc ? .forward : .reverse
            switch k {
            case .title: c = KeyPathComparator(\Row.title, order: o)
            case .difficulty: c = KeyPathComparator(\Row.difficulty, order: o)
            case .lastAsked: c = KeyPathComparator(\Row.lastAsked, order: o)
            case .times: c = KeyPathComparator(\Row.times, order: o)
            }
            state.sortOrder = [c]
        }
    }
    func ready(after gen: Int) -> Bool { model.generation > gen && model.firstDrawn }
    var scrollView: NSScrollView? { findScrollView(window.contentView!) }
}

func findScrollView(_ v: NSView) -> NSScrollView? {
    if let s = v as? NSScrollView, s.documentView is NSTableView { return s }
    for c in v.subviews { if let s = findScrollView(c) { return s } }
    return nil
}
