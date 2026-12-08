import Foundation
import OpenGrindCore

public enum BuildDraftError: Error, LocalizedError, Sendable, Equatable {
    case badProject(String)
    case badKey

    public var errorDescription: String? {
        switch self {
        case .badProject(let what): "The project can't be saved: \(what)."
        case .badKey: "The draft's question, format or language isn't one the app writes."
        }
    }
}

/// `state.json` of a draft: everything about it that isn't a file's text.
public struct BuildDraftState: Codable, Sendable, Equatable {
    public var entry: String
    public var files: [String]
    public var openFiles: [String]
    public var activeFile: String
    /// The stage open now, or the live change once it is. Nil when neither applies.
    public var stage: String?
    public var skippedStages: [String]
    public var elapsed: TimeInterval
    public var updatedAt: Date
    public var folders: [String]?
    /// Classic: how many requirements and twists have been shown.
    public var revealed: Int?
    /// How many hints have been shown, in order. Nil for none.
    public var hints: Int?
    /// True once the solution has been shown: it can't be unseen, and Finish records it.
    public var solutionShown: Bool?

    public init(
        entry: String, files: [String], openFiles: [String], activeFile: String, stage: String?, skippedStages: [String], elapsed: TimeInterval,
        updatedAt: Date, folders: [String]? = nil, revealed: Int? = nil, hints: Int? = nil, solutionShown: Bool? = nil
    ) {
        self.entry = entry; self.files = files; self.openFiles = openFiles; self.activeFile = activeFile; self.stage = stage
        self.skippedStages = skippedStages; self.elapsed = elapsed; self.updatedAt = updatedAt; self.folders = folders; self.revealed = revealed
        self.hints = hints; self.solutionShown = solutionShown
    }
}

/// A Build question's unfinished work, per question, format and language: files on disk, not rows in user.db (a project is
/// many files changing every few seconds, and a lost draft costs one attempt at most).
///
/// `<root>/build-drafts/<question>/<format>/<language>/` holds `files/<relative path>`, `state.json` and, once something is
/// drawn, `board.excalidraw`. Files are written first and `state.json` last, and loading reads only what `state.json` lists, so a
/// crash leaves something loadable.
public final class BuildDraftStore: @unchecked Sendable {
    public let root: URL
    private let lock = NSLock()
    /// The newest save of each draft: a save that was overtaken does nothing.
    private var newest: [String: UInt64] = [:]
    private var counter: UInt64 = 0

    public init(root: URL) { self.root = root }

    public convenience init(paths: OpenGrindPaths) { self.init(root: paths.buildDrafts) }

    /// A number for a save about to be made, taken on the main actor before the work moves to the background.
    public func nextGeneration() -> UInt64 {
        lock.lock()
        defer { lock.unlock() }
        counter += 1
        return counter
    }

    public func exists(question: String, format: BuildFormat, language: CodeLanguage) -> Bool {
        guard let directory = directory(question: question, format: format, language: language) else { return false }
        return FileManager.default.fileExists(atPath: directory.appending(path: "state.json").path)
    }

    /// The draft, or nil when there is none or it can't be trusted: a listed file missing, a symbolic link, a path the rules
    /// refuse. A draft like that is ignored whole, and the starter opens.
    public func load(question: String, format: BuildFormat, language: CodeLanguage, entry: String) -> (files: BuildFiles, state: BuildDraftState)? {
        guard let directory = directory(question: question, format: format, language: language) else { return nil }
        let stateURL = directory.appending(path: "state.json", directoryHint: .notDirectory)
        guard Self.isPlainFile(stateURL, under: root),
              let data = try? Data(contentsOf: stateURL),
              let state = try? Self.decoder.decode(BuildDraftState.self, from: data),
              state.entry == entry
        else { return nil }
        let base = directory.appending(path: "files", directoryHint: .isDirectory)
        var texts: [String: String] = [:]
        for path in state.files {
            // Refused paths must not reach the file system at all.
            guard BuildProject.pathProblem(path, language: language, entry: entry) == nil else { return nil }
            let file = base.appending(path: path, directoryHint: .notDirectory)
            guard Self.isPlainFile(file, under: root),
                  let bytes = try? Data(contentsOf: file),
                  let text = String(bytes: bytes, encoding: .utf8)
            else { return nil }
            texts[path] = text
        }
        let project = BuildProject(language: language, files: texts, entry: entry)
        guard project.problem() == nil else { return nil }
        let folders = (state.folders ?? []).filter { Self.isFolderName($0, language: language, entry: entry) }
        return (BuildFiles(project: project, openFiles: state.openFiles, activeFile: state.activeFile, folders: folders), state)
    }

    /// Saves in the order that survives a crash: changed files, then `state.json`, then files it no longer lists.
    /// `generation` comes from `nextGeneration()`; a save older than one already made does nothing.
    public func save(
        _ files: BuildFiles, question: String, format: BuildFormat, stage: String?, skippedStages: [String], elapsed: TimeInterval,
        revealed: Int? = nil, hints: Int? = nil, solutionShown: Bool? = nil, board: String? = nil, generation: UInt64? = nil, now: Date = Date()
    ) throws {
        let language = files.language
        guard let directory = directory(question: question, format: format, language: language) else { throw BuildDraftError.badKey }
        if let problem = files.project.problem() { throw BuildDraftError.badProject(problem) }
        let key = directory.path
        lock.lock()
        defer { lock.unlock() }
        if let generation {
            if let seen = newest[key], seen > generation { return }
            newest[key] = generation
        }
        let manager = FileManager.default
        let base = directory.appending(path: "files", directoryHint: .isDirectory)
        // A link planted on the way down is replaced, not followed: the same rule `load` holds to.
        try Self.removeLinks(onAndAbove: base, under: root)
        try manager.createDirectory(at: base, withIntermediateDirectories: true)
        for (path, text) in files.project.files {
            let file = base.appending(path: path, directoryHint: .notDirectory)
            let bytes = Data(text.utf8)
            try Self.removeLinks(onAndAbove: file.deletingLastPathComponent(), under: root)
            // On a volume that ignores case, the old spelling of a renamed file reads back the same bytes and would be kept.
            Self.respell(path, under: base)
            if (try? Data(contentsOf: file)) == bytes, Self.isPlainFile(file, under: root) { continue }
            try manager.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
            try Self.removeIfLink(file)
            try bytes.write(to: file, options: .atomic)
        }
        // The board, when one is given: nil leaves the one saved before.
        if let board {
            let file = directory.appending(path: Self.boardName, directoryHint: .notDirectory)
            try Self.removeIfLink(file)
            try Data(board.utf8).write(to: file, options: .atomic)
        }
        let listed = files.project.files.keys.sorted()
        let state = BuildDraftState(
            entry: files.entry, files: listed, openFiles: files.openFiles, activeFile: files.activeFile, stage: stage, skippedStages: skippedStages,
            elapsed: elapsed, updatedAt: now, folders: files.folders.isEmpty ? nil : files.folders, revealed: revealed,
            hints: hints, solutionShown: solutionShown)
        try Self.encoder.encode(state).write(to: directory.appending(path: "state.json", directoryHint: .notDirectory), options: .atomic)
        Self.removeEverything(under: base, except: Set(listed))
    }

    /// The drawing kept with the draft (`.excalidraw` JSON), if one was saved and can be trusted.
    public func board(question: String, format: BuildFormat, language: CodeLanguage) -> String? {
        guard exists(question: question, format: format, language: language),
              let directory = directory(question: question, format: format, language: language) else { return nil }
        let file = directory.appending(path: Self.boardName, directoryHint: .notDirectory)
        guard Self.isPlainFile(file, under: root), let bytes = try? Data(contentsOf: file) else { return nil }
        return String(bytes: bytes, encoding: .utf8)
    }

    private static let boardName = "board.excalidraw"

    /// "Start over": this draft only. Other formats and languages keep theirs.
    public func clear(question: String, format: BuildFormat, language: CodeLanguage) {
        guard let directory = directory(question: question, format: format, language: language) else { return }
        lock.lock()
        defer { lock.unlock() }
        // Any save still on its way belongs to the draft being cleared.
        counter += 1
        newest[directory.path] = counter
        try? FileManager.default.removeItem(at: directory)
    }

    // MARK: Paths

    private func directory(question: String, format: BuildFormat, language: CodeLanguage) -> URL? {
        guard Self.isSlug(question), language != .sql else { return nil }
        return root.appending(path: question, directoryHint: .isDirectory)
            .appending(path: format.rawValue, directoryHint: .isDirectory)
            .appending(path: language.rawValue, directoryHint: .isDirectory)
    }

    /// A question id as the catalog writes them: lower-case words and digits, joined by single hyphens.
    public static func isSlug(_ text: String) -> Bool {
        text.range(of: #"^[a-z0-9]+(-[a-z0-9]+)*$"#, options: .regularExpression) != nil
    }

    private static func isFolderName(_ path: String, language: CodeLanguage, entry: String) -> Bool {
        BuildProject.pathProblem(path + "/probe" + BuildFiles.defaultExtension(language), language: language, entry: entry) == nil
    }

    /// A regular file, with no symbolic link anywhere on the way down from `root`.
    private static func isPlainFile(_ file: URL, under root: URL) -> Bool {
        let keys: Set<URLResourceKey> = [.isRegularFileKey, .isSymbolicLinkKey]
        guard let values = try? file.resourceValues(forKeys: keys), values.isRegularFile == true, values.isSymbolicLink != true else { return false }
        var parent = file.deletingLastPathComponent().standardizedFileURL
        let stop = root.standardizedFileURL.path
        while parent.path.count > stop.count {
            guard let link = try? parent.resourceValues(forKeys: [.isSymbolicLinkKey]), link.isSymbolicLink != true else { return false }
            parent = parent.deletingLastPathComponent().standardizedFileURL
        }
        return true
    }

    /// Gives each entry on the way down `path` the spelling `path` wants (`spot.java` when `Spot.java` is wanted, or a folder that
    /// only changed case), so the name on disk is the name `state.json` lists. A rename and not a removal, so a crash before
    /// `state.json` is written still leaves the files the old `state.json` lists.
    private static func respell(_ path: String, under base: URL) {
        let manager = FileManager.default
        var directory = base
        for part in path.split(separator: "/").map(String.init) {
            guard let names = try? manager.contentsOfDirectory(atPath: directory.path) else { return }
            if !names.contains(part) {
                guard let other = names.first(where: { $0.caseInsensitiveCompare(part) == .orderedSame }) else { return }
                _ = rename(directory.appending(path: other).path, directory.appending(path: part).path)
            }
            directory = directory.appending(path: part, directoryHint: .isDirectory)
        }
    }

    /// A symbolic link at `directory` or in any folder above it, down from `root`, is removed (the link only, never what it points at).
    private static func removeLinks(onAndAbove directory: URL, under root: URL) throws {
        let stop = root.standardizedFileURL.path
        var chain: [URL] = []
        var current = directory.standardizedFileURL
        while current.path.count > stop.count {
            chain.append(current)
            current = current.deletingLastPathComponent().standardizedFileURL
        }
        for url in chain.reversed() { try removeIfLink(url) }
    }

    private static func removeIfLink(_ file: URL) throws {
        if (try? file.resourceValues(forKeys: [.isSymbolicLinkKey]))?.isSymbolicLink == true {
            try FileManager.default.removeItem(at: file)
        }
    }

    /// Takes away what a save left behind: files no longer listed, and folders left empty.
    private static func removeEverything(under base: URL, except kept: Set<String>) {
        let manager = FileManager.default
        guard let walker = manager.enumerator(at: base, includingPropertiesForKeys: [.isDirectoryKey, .isSymbolicLinkKey]) else { return }
        var folders: [URL] = []
        let prefix = base.standardizedFileURL.path + "/"
        for case let item as URL in walker {
            let values = try? item.resourceValues(forKeys: [.isDirectoryKey, .isSymbolicLinkKey])
            if values?.isDirectory == true, values?.isSymbolicLink != true {
                folders.append(item)
                continue
            }
            let path = item.standardizedFileURL.path
            let relative = path.hasPrefix(prefix) ? String(path.dropFirst(prefix.count)) : path
            if !kept.contains(relative) { try? manager.removeItem(at: item) }
        }
        for folder in folders.sorted(by: { $0.path.count > $1.path.count }) {
            if (try? manager.contentsOfDirectory(atPath: folder.path))?.isEmpty == true { try? manager.removeItem(at: folder) }
        }
    }

    private static let encoder: JSONEncoder = {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        return encoder
    }()

    private static let decoder: JSONDecoder = {
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return decoder
    }()
}
