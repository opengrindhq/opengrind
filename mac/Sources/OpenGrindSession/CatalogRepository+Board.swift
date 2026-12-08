import Foundation
import OpenGrindCore
import OpenGrindDossier

extension CatalogRepository {
    /// The `board` key of a question's page, read again and decoded alone, or nil when the page has none or holds
    /// board data newer than this app reads. The rest of the page is skipped, so the board never rides on `ProblemDossier`.
    public func boardData(id: String) -> BoardData? {
        guard let page = page(id: id) else { return nil }
        return try? JSONValue.decode(CatalogBoardPage.self, from: page).board
    }
}

/// A question's page with every key but `board` skipped.
private struct CatalogBoardPage: Decodable {
    var board: BoardData?
}
