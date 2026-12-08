import OpenGrindDossier

/// The catalog's lists as read for this catalog, read once when the catalog changes. Loop plans and company lists are left
/// out: a company's questions are on its page, and a published catalog may still hold them.
struct CatalogListCache {
    private var revision: Int?
    private var byID: [String: ListView] = [:]
    private var shown: [ListView] = []

    /// Whether a list is one every screen shows. Plans and company lists are not.
    static func isShown(_ kind: CatalogLists.Kind) -> Bool { kind != .plan && kind != .company }

    /// The lists to show, in the catalog's order. `read` is called once per list and catalog.
    mutating func views(revision: Int, heads: () -> [CatalogLists.List], read: (CatalogLists.List) -> ListView?) -> [ListView] {
        if self.revision != revision {
            self.revision = revision
            byID = [:]
            shown = []
            for head in heads() where Self.isShown(head.kind) {
                guard let view = read(head) else { continue }
                byID[head.id] = view
                shown.append(view)
            }
        }
        return shown
    }

    func view(_ id: String, revision: Int) -> ListView? {
        self.revision == revision ? byID[id] : nil
    }
}
