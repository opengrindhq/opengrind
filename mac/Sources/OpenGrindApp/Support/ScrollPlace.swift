import SwiftUI

extension View {
    /// For a page's main scroll view. A page is built anew each time it comes back (`PageSwap`), so without this Back lands at its top. `key` is
    /// the page's own, so one page leaving can't write where the next one reads.
    func keepsScrollPlace(_ app: AppModel, key: String) -> some View {
        modifier(ScrollPlace(app: app, key: key))
    }
}

/// Keeps how far a page is scrolled with its place on the trail.
private struct ScrollPlace: ViewModifier {
    let app: AppModel
    let key: String
    /// Where the page was left, read once as it comes up: the scroll view reports the page's own top first.
    @State private var left: Double?
    @State private var position = ScrollPosition(edge: .top)

    init(app: AppModel, key: String) {
        self.app = app
        self.key = key
        _left = State(initialValue: app.memo(key).flatMap(Double.init))
    }

    func body(content: Content) -> some View {
        content
            .scrollPosition($position)
            .onScrollGeometryChange(for: Int.self) { Int($0.contentOffset.y + $0.contentInsets.top) } action: { _, offset in
                app.setMemo(key, offset > 0 ? String(offset) : nil)
            }
            .task {
                guard let offset = left else { return }
                left = nil
                try? await Task.sleep(for: .milliseconds(80))      // the page's rows are drawn by then
                position.scrollTo(y: offset)
            }
    }
}
