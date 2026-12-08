import Foundation
import OpenGrindCore

/// What the library list shows without loading whole dossiers.
public struct ProblemSummary: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var difficulty: Difficulty
    public var topics: [String]

    public init(id: String, title: String, difficulty: Difficulty, topics: [String]) {
        self.id = id
        self.title = title
        self.difficulty = difficulty
        self.topics = topics
    }
}

public enum ProblemLibraryError: Error, Sendable, Hashable, LocalizedError {
    case notFound(id: String)
    /// In the catalog's listing, but its file isn't on this Mac (questions download when first
    /// opened; `CatalogStore`).
    case notDownloaded(id: String)
    case invalidID(String)
    case unreadable(file: String, reason: String)

    public var errorDescription: String? {
        switch self {
        case .notFound(let id): "No problem with the id \"\(id)\"."
        case .notDownloaded: "This question hasn't been downloaded yet. Connect to the internet to open it."
        case .invalidID(let id): "\"\(id)\" can't be used as a problem id; ids are lowercase words joined by hyphens."
        case .unreadable(let file, let reason): "\(file) couldn't be read: \(reason)"
        }
    }
}

/// Catalog questions, read from built catalog folders.
///
/// Catalog questions are the catalog's built files (`index.json`, `q/<id>.json`, schema 2),
/// read from each of `catalogDirectories` in turn: the download cache first, then the files
/// bundled with the app. The bundle lists every question but holds none, so a question is
/// listed before its file is on disk (`notDownloaded` until `CatalogStore` fetches it). They're
/// converted to dossiers on load (`CatalogQuestion.dossier()`).
///
/// Stateless: every call reads the directories, so files added by hand or by another
/// process show up without a reload.
public struct ProblemLibrary: Sendable {
    /// Newest first: a question is read from the first directory that has it.
    public let catalogDirectories: [URL]

    public init(catalogDirectories: [URL] = [ProblemLibrary.bundledCatalogDirectory].compactMap { $0 }) {
        self.catalogDirectories = catalogDirectories
    }

    /// The catalog's small files inside this module's resource bundle: the manifest, the
    /// listing, topics, companies and lists, no questions (`scripts/bundle-catalog.sh` fills it
    /// from `jobs/build`). Nil when it holds no `index.json`.
    public static var bundledCatalogDirectory: URL? {
        guard let url = Bundle.module.url(forResource: "Catalog", withExtension: nil),
              FileManager.default.fileExists(atPath: url.appending(path: "index.json").path)
        else { return nil }
        return url
    }

    /// The catalog's listing: from the first directory with an `index.json`.
    ///
    /// The SQL questions are listed in `sql.json`, kept out of `index.json` as System Design is; they join
    /// it here, so every screen that lists questions lists them, each marked with its `domain`.
    public func catalogIndex() -> CatalogIndex? {
        guard var index = catalogIndexFile(named: "index.json") else { return nil }
        if let sql = catalogIndexFile(named: "sql.json") {
            let known = Set(index.questions.map(\.id))
            index.questions += sql.questions.filter { !known.contains($0.id) }
        }
        return index
    }

    private func catalogIndexFile(named name: String) -> CatalogIndex? {
        for directory in catalogDirectories {
            if let data = try? Data(contentsOf: directory.appending(path: name)),
               let index = try? JSONDecoder().decode(CatalogIndex.self, from: data)
            {
                return index
            }
        }
        return nil
    }

    /// A catalog question's file, from the first directory that has it.
    public func catalogFile(id: String) -> URL? {
        catalogDirectories.map { $0.appending(path: "q/\(id).json") }.first { FileManager.default.fileExists(atPath: $0.path) }
    }

    /// Whether the catalog's listing has the question, whether or not its file is on disk.
    public func isListed(id: String) -> Bool {
        catalogIndex()?.questions.contains { $0.id == id } ?? false
    }

    /// A catalog question as published, for the question page (statement, editorial, solutions). `hiddenTests: false` leaves its
    /// hidden tests out (`CatalogQuestion.decode`).
    public func catalogQuestion(id: String, hiddenTests: Bool = true) throws -> CatalogQuestion {
        guard DossierInvariants.isSlug(id) else { throw ProblemLibraryError.invalidID(id) }
        guard let file = catalogFile(id: id) else {
            throw isListed(id: id) ? ProblemLibraryError.notDownloaded(id: id) : ProblemLibraryError.notFound(id: id)
        }
        do {
            return try CatalogQuestion.decode(Data(contentsOf: file), hiddenTests: hiddenTests)
        } catch {
            throw ProblemLibraryError.unreadable(file: file.lastPathComponent, reason: Self.describe(error))
        }
    }

    public struct Listing: Sendable, Hashable {
        /// Sorted by difficulty, then title.
        public var problems: [ProblemSummary]
    }

    // MARK: - Reading

    public func list() -> Listing {
        let problems = (catalogIndex()?.questions ?? []).map {
            ProblemSummary(id: $0.id, title: $0.title, difficulty: $0.difficulty, topics: $0.topics.all)
        }
        let order = Dictionary(uniqueKeysWithValues: Difficulty.allCases.enumerated().map { ($1, $0) })
        return Listing(
            problems: problems.sorted {
                (order[$0.difficulty] ?? 0, $0.title.lowercased(), $0.id) < (order[$1.difficulty] ?? 0, $1.title.lowercased(), $1.id)
            }
        )
    }

    /// The catalog question as a dossier; with `hiddenTests: false`, only its examples among its tests.
    public func load(id: String, hiddenTests: Bool = true) throws -> ProblemDossier {
        guard DossierInvariants.isSlug(id) else { throw ProblemLibraryError.invalidID(id) }
        // A system design question sits in the same folder, in its own format.
        if let file = catalogFile(id: id), isSystemDesignFile(file) {
            let question = try systemDesignQuestion(id: id)
            guard let dossier = question.interviewDossier(trackName: systemDesignIndex()?.trackName(question.track)) else {
                throw ProblemLibraryError.notFound(id: id)
            }
            return dossier
        }
        let question = try catalogQuestion(id: id, hiddenTests: hiddenTests)
        do {
            return try question.dossier()
        } catch {
            throw ProblemLibraryError.unreadable(file: "q/\(id).json", reason: error.localizedDescription)
        }
    }

    /// Lowercase ASCII letters and digits joined by single hyphens: "Two Sum II" → "two-sum-ii".
    public static func slug(_ text: String) -> String {
        let folded = text.folding(options: [.diacriticInsensitive, .caseInsensitive], locale: Locale(identifier: "en_US_POSIX"))
        var words: [String] = []
        var current = ""
        for scalar in folded.unicodeScalars {
            if scalar.isASCII, CharacterSet.alphanumerics.contains(scalar) {
                current.unicodeScalars.append(scalar)
            } else if !current.isEmpty {
                words.append(current)
                current = ""
            }
        }
        if !current.isEmpty { words.append(current) }
        return words.joined(separator: "-").lowercased()
    }

    // MARK: - Helpers

    private static func describe(_ error: Error) -> String {
        guard let decoding = error as? DecodingError else { return error.localizedDescription }
        switch decoding {
        case .keyNotFound(let key, let context):
            return "missing \((context.codingPath + [key]).map(\.stringValue).joined(separator: "."))"
        case .typeMismatch(_, let context), .valueNotFound(_, let context), .dataCorrupted(let context):
            let path = context.codingPath.map(\.stringValue).joined(separator: ".")
            return path.isEmpty ? context.debugDescription : "\(path): \(context.debugDescription)"
        @unknown default:
            return String(describing: decoding)
        }
    }
}
