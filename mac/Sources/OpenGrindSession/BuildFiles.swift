import Foundation
import OpenGrindCore

/// A file operation the path rules refused, in plain words for the file tree.
public struct BuildFileProblem: Error, Equatable, Sendable {
    public var message: String
    public init(_ message: String) { self.message = message }
}

/// One row of the file tree.
public struct BuildTreeNode: Identifiable, Equatable, Sendable {
    public var path: String
    public var name: String
    public var isFolder: Bool
    public var children: [BuildTreeNode]
    public var id: String { path }

    public init(path: String, name: String, isFolder: Bool, children: [BuildTreeNode]) {
        self.path = path; self.name = name; self.isFolder = isFolder; self.children = children
    }
}

/// One language's working files: the project, the tabs, the file on screen and any folder that has nothing in it yet.
/// Plain values and the path rules, so every file operation is tested without an editor.
public struct BuildFiles: Equatable, Sendable {
    public private(set) var project: BuildProject
    public private(set) var openFiles: [String]
    public private(set) var activeFile: String
    /// Folders the person made that hold no file yet. A project is only files, so these live here.
    public private(set) var folders: [String]

    public init(project: BuildProject, openFiles: [String]? = nil, activeFile: String? = nil, folders: [String] = []) {
        self.project = project
        let known = (openFiles ?? [project.entry]).filter { project.files[$0] != nil }
        self.openFiles = known.isEmpty ? [project.entry] : known
        let active = activeFile.flatMap { project.files[$0] == nil ? nil : $0 } ?? self.openFiles[0]
        self.activeFile = active
        if !self.openFiles.contains(active) { self.openFiles.append(active) }
        self.folders = folders.sorted()
    }

    public var entry: String { project.entry }
    public var language: CodeLanguage { project.language }
    /// Java files all sit directly in the folder, so a Java project has no folders.
    public var allowsFolders: Bool { language != .java }

    public mutating func setText(_ text: String, for path: String) {
        guard project.files[path] != nil else { return }
        project.files[path] = text
    }

    /// Shows a file, opening a tab for it if it has none.
    public mutating func open(_ path: String) {
        guard project.files[path] != nil else { return }
        if !openFiles.contains(path) { openFiles.append(path) }
        activeFile = path
    }

    /// Closes a tab. The last tab stays: the editor always shows a file.
    public mutating func close(_ path: String) {
        guard openFiles.count > 1, let index = openFiles.firstIndex(of: path) else { return }
        openFiles.remove(at: index)
        if activeFile == path { activeFile = openFiles[min(index, openFiles.count - 1)] }
    }

    /// The path a name typed into the tree means: inside `folder`, with the language's extension if it has none.
    public func newPath(name: String, in folder: String?) -> String {
        let trimmed = name.trimmingCharacters(in: .whitespacesAndNewlines)
        let last = trimmed.split(separator: "/").last.map(String.init) ?? trimmed
        let file = last.contains(".") ? trimmed : trimmed + Self.defaultExtension(language)
        return Self.join(folder, file)
    }

    /// Makes an empty file with a sensible first line and shows it. Returns its path.
    @discardableResult
    public mutating func createFile(name: String, in folder: String? = nil) throws(BuildFileProblem) -> String {
        guard !name.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty else { throw BuildFileProblem("Type a name.") }
        let path = newPath(name: name, in: folder)
        if let problem = BuildProject.problem(forNewFile: path, in: project) { throw BuildFileProblem(Self.sentence(problem)) }
        project.files[path] = Self.firstLines(for: path, language: language)
        open(path)
        forgetFilledFolders()
        return path
    }

    @discardableResult
    public mutating func createFolder(name: String, in parent: String? = nil) throws(BuildFileProblem) -> String {
        guard allowsFolders else { throw BuildFileProblem("Java files sit directly in the folder.") }
        let trimmed = name.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !trimmed.isEmpty else { throw BuildFileProblem("Type a name.") }
        let path = Self.join(parent, trimmed)
        if allFolders.contains(path) { throw BuildFileProblem("\(path) already exists.") }
        // A folder is fine when a file could live in it.
        let probe = path + "/probe" + Self.defaultExtension(language)
        if let problem = BuildProject.problem(forNewFile: probe, in: project) {
            throw BuildFileProblem(Self.sentence(problem.replacingOccurrences(of: probe, with: path)))
        }
        folders.append(path)
        folders.sort()
        return path
    }

    /// Renames a file, or a folder and everything in it. Returns each file that moved. The entry file can't be renamed.
    @discardableResult
    public mutating func rename(_ path: String, to name: String) throws(BuildFileProblem) -> [(from: String, to: String)] {
        let trimmed = name.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !trimmed.isEmpty else { throw BuildFileProblem("Type a name.") }
        if path == entry { throw BuildFileProblem("The tests load \(entry), so it keeps its name.") }
        let parent = Self.parent(of: path)
        if project.files[path] != nil {
            let target = newPath(name: trimmed, in: parent)
            if target == path { return [] }
            return try apply(moves: [(path, target)], folderMove: nil)
        }
        guard allFolders.contains(path) else { throw BuildFileProblem("\(path) doesn't exist.") }
        let target = Self.join(parent, trimmed)
        if target == path { return [] }
        if allFolders.contains(target) { throw BuildFileProblem("\(target) already exists.") }
        if project.entry.hasPrefix(path + "/") { throw BuildFileProblem("The tests load \(entry), so its folder keeps its name.") }
        let moves = project.files.keys.filter { $0.hasPrefix(path + "/") }.sorted().map { ($0, target + $0.dropFirst(path.count)) }
        return try apply(moves: moves, folderMove: (path, target))
    }

    /// Deletes a file, or a folder and everything in it. Returns the files that went. The entry file stays.
    @discardableResult
    public mutating func delete(_ path: String) throws(BuildFileProblem) -> [String] {
        if path == entry { throw BuildFileProblem("The tests load \(entry), so it can't be deleted.") }
        var gone: [String] = []
        if project.files[path] != nil {
            gone = [path]
        } else {
            guard allFolders.contains(path) else { throw BuildFileProblem("\(path) doesn't exist.") }
            if entry.hasPrefix(path + "/") { throw BuildFileProblem("The tests load \(entry), so its folder can't be deleted.") }
            gone = project.files.keys.filter { $0.hasPrefix(path + "/") }.sorted()
            folders.removeAll { $0 == path || $0.hasPrefix(path + "/") }
        }
        for file in gone {
            project.files[file] = nil
            if let tab = openFiles.firstIndex(of: file) {
                openFiles.remove(at: tab)
                if activeFile == file { activeFile = openFiles.isEmpty ? entry : openFiles[min(tab, openFiles.count - 1)] }
            }
        }
        if openFiles.isEmpty { openFiles = [entry] }
        return gone
    }

    /// Puts a deleted file back as it started, and shows it: Revert on a deleted file. The project's rules still hold: a file made
    /// since may take its place in another spelling (`Utils/` and `utils/`), or the project may be full.
    public mutating func restore(_ path: String, text: String) throws(BuildFileProblem) {
        if project.files[path] != nil { throw BuildFileProblem("\(path) already exists.") }
        var changed = project
        changed.files[path] = text
        if let problem = changed.problem() { throw BuildFileProblem(Self.sentence(problem)) }
        project = changed
        open(path)
        forgetFilledFolders()
    }

    /// Every folder: the ones files sit in and the empty ones.
    public var allFolders: Set<String> {
        var out = Set(folders)
        for path in project.files.keys {
            var parts = path.split(separator: "/").dropLast().map(String.init)
            while !parts.isEmpty {
                out.insert(parts.joined(separator: "/"))
                parts.removeLast()
            }
        }
        return out
    }

    /// The tree: folders first, the entry file first among the top-level files, the rest by name.
    public var tree: [BuildTreeNode] { children(of: nil) }

    private func children(of parent: String?) -> [BuildTreeNode] {
        let prefix = parent.map { $0 + "/" } ?? ""
        func isDirectChild(_ path: String) -> Bool { path.hasPrefix(prefix) && !path.dropFirst(prefix.count).contains("/") }
        let folderRows = allFolders.filter(isDirectChild).sorted().map {
            BuildTreeNode(path: $0, name: String($0.dropFirst(prefix.count)), isFolder: true, children: children(of: $0))
        }
        let fileRows = project.files.keys.filter(isDirectChild).sorted { a, b in
            a == entry ? true : b == entry ? false : a < b
        }.map { BuildTreeNode(path: $0, name: String($0.dropFirst(prefix.count)), isFolder: false, children: []) }
        return folderRows + fileRows
    }

    private mutating func apply(
        moves: [(String, String)], folderMove: (from: String, to: String)?
    ) throws(BuildFileProblem) -> [(from: String, to: String)] {
        var changed = project
        for (from, _) in moves { changed.files[from] = nil }
        for (from, to) in moves { changed.files[to] = project.files[from] }
        // Named by what the person typed, not the whole list of moves.
        let moving = Set(moves.map(\.0))
        if let (_, to) = moves.first(where: { project.files[$0.1] != nil && !moving.contains($0.1) }) {
            throw BuildFileProblem("\(to) already exists.")
        }
        if let problem = changed.problem() { throw BuildFileProblem(Self.sentence(problem)) }
        project = changed
        for (from, to) in moves {
            if let tab = openFiles.firstIndex(of: from) { openFiles[tab] = to }
            if activeFile == from { activeFile = to }
        }
        if let folderMove {
            folders = folders.map { $0 == folderMove.from ? folderMove.to : $0.hasPrefix(folderMove.from + "/") ? folderMove.to + $0.dropFirst(folderMove.from.count) : $0 }.sorted()
        }
        forgetFilledFolders()
        return moves.map { (from: $0.0, to: $0.1) }
    }

    private mutating func forgetFilledFolders() {
        let filled = Set(project.files.keys.flatMap { path -> [String] in
            var parts = path.split(separator: "/").dropLast().map(String.init)
            var out: [String] = []
            while !parts.isEmpty {
                out.append(parts.joined(separator: "/"))
                parts.removeLast()
            }
            return out
        })
        folders.removeAll { filled.contains($0) }
    }

    private static func parent(of path: String) -> String? {
        let parts = path.split(separator: "/").dropLast()
        return parts.isEmpty ? nil : parts.joined(separator: "/")
    }

    private static func join(_ folder: String?, _ name: String) -> String {
        folder.map { "\($0)/\(name)" } ?? name
    }

    /// The path rules speak in fragments; the tree shows a sentence.
    private static func sentence(_ text: String) -> String {
        guard let first = text.first else { return text }
        let capitalised = text.first?.isLowercase == true && !text.contains(":") ? first.uppercased() + text.dropFirst() : text
        return capitalised.hasSuffix(".") ? capitalised : capitalised + "."
    }

    public static func defaultExtension(_ language: CodeLanguage) -> String {
        switch language {
        case .python: ".py"
        case .java: ".java"
        case .javascript: ".js"
        case .cpp, .sql: ".hpp"
        }
    }

    /// An empty file's first lines, so what is on screen already compiles and says how the file is used.
    public static func firstLines(for path: String, language: CodeLanguage) -> String {
        let name = path.split(separator: "/").last.map(String.init) ?? path
        let stem = name.split(separator: ".").first.map(String.init) ?? name
        switch language {
        case .python: return "from typing import Dict, List, Optional\n\n"
        case .java: return "class \(stem) {\n\n}\n"
        case .javascript: return "\n\nmodule.exports = {};\n"
        case .cpp: return name.hasSuffix(".cpp") ? "" : "#pragma once\n\n"
        case .sql: return ""
        }
    }
}

/// What Revert does to one file of a project: back to its text at the start, back from being deleted, or gone when it is new.
public enum ProjectRevert: Equatable, Sendable {
    case setText(String)
    case restore(String)
    case delete

    /// The plan for `path`, nil when there is nothing to revert or it may not be: a file as it started, one of an app task's
    /// read-only tests, or a new file that is the entry file the tests load.
    public static func plan(path: String, start: [String: String], now: [String: String], entry: String, readOnly: Set<String> = []) -> ProjectRevert? {
        guard !readOnly.contains(path), start[path] != now[path] else { return nil }
        guard let text = start[path] else { return path == entry ? nil : .delete }
        return now[path] == nil ? .restore(text) : .setText(text)
    }
}
