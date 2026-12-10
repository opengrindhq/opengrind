import Foundation

extension AppModel {
    /// The reference design of a Design or Build interview's question, as the figure its chapter draws (an SVG), for the report's
    /// "Yours | Reference" toggle. nil when the question has none: the page then shows no toggle, never a guess.
    ///
    /// The question's page comes from a built catalog folder (`--catalog-dir`) when it has one, as `loadDossier` reads it, else from
    /// the catalog. A tour's sample question has its own invented figure.
    func referenceFigure(for document: ReportDocument) async -> String? {
        guard !document.isLearn, ReferenceFigure.boardFigureID(for: document.format) != nil else { return nil }
        let id = document.problem.id
        let format = document.format
        if id.hasPrefix(ReportLookTour.samplePrefix) { return ReportLookTour.sampleReferenceFigure(format: format) }
        let library = paths.problemLibrary()
        await pagesReady()
        let repo = repo
        return await Task.detached {
            let page = library.catalogFile(id: id).flatMap { try? Data(contentsOf: $0) } ?? repo?.page(id: id)
            return page.flatMap { ReferenceFigure.svg(page: $0, format: format) }
        }.value
    }
}
