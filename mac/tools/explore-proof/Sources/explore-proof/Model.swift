import Foundation
import SwiftUI

/// Rows plus the filter and sort that produced them. Both lists read this.
final class ExploreModel: ObservableObject {
    let catalog: Catalog
    @Published var rows: [Row] = []
    var filter: Filter = .all
    var sort = Sort(key: .title, ascending: true)
    var generation = 0
    var queryMS: [Double] = []
    /// Set when the first row of the newest result has been drawn (SwiftUI reports it from the cell).
    var expectedFirst = -1
    var firstDrawn = false

    init(catalog: Catalog) { self.catalog = catalog }

    func reload() {
        let t = CACurrentMediaTime()
        let r = catalog.rows(filter: filter, sort: sort)
        queryMS.append((CACurrentMediaTime() - t) * 1000)
        // The same first row stays on screen untouched, so there is no new cell to wait for.
        firstDrawn = r.first?.id == rows.first?.id
        expectedFirst = r.first?.id ?? -1
        generation += 1
        rows = r
    }
}
