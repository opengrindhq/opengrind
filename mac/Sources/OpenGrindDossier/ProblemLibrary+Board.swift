import Foundation
import OpenGrindCore

extension ProblemLibrary {
    /// The `board` key of a question's page, for the command line, or nil when it has none.
    public func boardData(id: String) -> BoardData? {
        guard DossierInvariants.isSlug(id), let file = catalogFile(id: id), let page = try? Data(contentsOf: file) else {
            return nil
        }
        return try? JSONValue.decode(LibraryBoardPage.self, from: page).board
    }
}

/// A question's page with every key but `board` skipped.
private struct LibraryBoardPage: Decodable {
    var board: BoardData?
}
