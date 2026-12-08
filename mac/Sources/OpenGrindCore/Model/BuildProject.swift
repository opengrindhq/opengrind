import Foundation

/// The candidate's or the reference's code: a set of relative paths and which one the harness loads.
///
/// The rules in `problem()` are the only ones: the runner's workspace, the draft store, the editor's file
/// operations and the session writer all call them. `jobs/verify/runner.py` has the Python twin.
public struct BuildProject: Codable, Sendable, Hashable {
    public var language: CodeLanguage
    /// Relative path -> text.
    public var files: [String: String]
    /// The harness's file. Always a key of `files`. An app's is its README.md, the file the room opens first.
    public var entry: String
    /// The rules the project follows; nil is `.standard`.
    public var rules: Rules?

    public init(language: CodeLanguage, files: [String: String], entry: String, rules: Rules? = nil) {
        self.language = language; self.files = files; self.entry = entry; self.rules = rules
    }

    /// Which project rules hold. An app (a Codebase app task's backend) has packages 7 folders deep, 50-odd files and files
    /// that are not code (its README, settings, seed data), so it has rules of its own. `jobs/verify/apps.py` has the Python twin.
    public enum Rules: String, Codable, Sendable, Hashable {
        case standard, app
    }

    public static let maxFiles = 20
    public static let maxFileBytes = 256 * 1024
    public static let maxProjectBytes = 1024 * 1024
    public static let maxCppFiles = 8
    public static let maxDepth = 4
    public static let appMaxFiles = 150
    public static let appMaxProjectBytes = 2 * 1024 * 1024
    public static let appMaxDepth = 12
    /// What an app has beside its code.
    public static let appDataExtensions = [".md", ".properties", ".yml", ".yaml", ".json", ".sql", ".txt", ".html", ".xml", ".csv", ".cfg", ".toml", ".ini"]

    /// Whether the app rules hold.
    public var isApp: Bool { rules == .app }

    /// The file the harness loads.
    public static func entryFile(for language: CodeLanguage, signature: Signature) -> String {
        switch language {
        case .python: "solution.py"
        case .javascript: "solution.js"
        case .cpp: "solution.cpp"
        case .sql: "solution.sql"
        case .java:
            // A public class must live in a file of the same name, so the file is named after the class the
            // tests use; then `public class LRUCache` compiles too.
            switch signature {
            case .function: "Solution.java"
            case .design(let design): "\(design.className).java"
            }
        }
    }

    /// The first thing wrong with the project, in plain words; nil when it is fine.
    public func problem() -> String? {
        let most = isApp ? Self.appMaxFiles : Self.maxFiles
        let largest = isApp ? Self.appMaxProjectBytes : Self.maxProjectBytes
        if files.count > most { return "a project has at most \(most) files" }
        if files[entry] == nil { return "the entry file \(entry) is missing" }
        var total = 0
        for path in files.keys.sorted() {
            if let problem = Self.pathProblem(path, language: language, entry: entry, rules: rules) { return problem }
            let text = files[path] ?? ""
            if text.utf8.contains(0) { return "\(path): holds a NUL character" }
            let size = text.utf8.count
            if size > Self.maxFileBytes { return "\(path): larger than \(Self.maxFileBytes / 1024) KB" }
            total += size
        }
        if total > largest { return "a project is at most \(largest / (1024 * 1024)) MB" }

        // macOS volumes are usually case-insensitive, so these would be one file.
        var folded: [String: String] = [:]
        for path in files.keys.sorted() { folded[Self.fold(path)] = path }
        if folded.count != files.count { return "two files differ only in capital letters" }
        for (key, path) in folded.sorted(by: { $0.key < $1.key }) {
            let parts = key.split(separator: "/", omittingEmptySubsequences: false)
            for depth in 1..<max(parts.count, 1) {
                let prefix = parts[..<depth].joined(separator: "/")
                if let file = folded[prefix] { return "\(path): \(file) is a file, so it cannot also be a folder" }
            }
        }
        // For the same reason a folder has one spelling: Models/a.py and models/b.py would be one folder.
        var spelled: [String: String] = [:]
        for path in files.keys.sorted() {
            let parts = path.split(separator: "/", omittingEmptySubsequences: false)
            for depth in 1..<max(parts.count, 1) {
                let folder = parts[..<depth].joined(separator: "/")
                if let seen = spelled[Self.fold(folder)], seen != folder { return "\(path): the folder \(seen) already exists with other capitals" }
                spelled[Self.fold(folder)] = folder
            }
        }

        if language == .cpp, files.keys.filter({ $0.hasSuffix(".cpp") }).count > Self.maxCppFiles {
            return "a project has at most \(Self.maxCppFiles) .cpp files"
        }
        if language == .java, !isApp {
            for path in files.keys.sorted() {
                let text = files[path] ?? ""
                if JavaSource.declaresPackage(in: text) { return "\(path): Java files must not declare a package" }
                if JavaSource.declaresClass("OpenGrindHarness", in: text) { return "\(path): the class name OpenGrindHarness is used by the runner" }
            }
        }
        return nil
    }

    /// For the editor's New file: the problem the project would have with an empty file at `path`.
    public static func problem(forNewFile path: String, in project: BuildProject) -> String? {
        if project.files[path] != nil { return "\(path) already exists" }
        var changed = project
        changed.files[path] = ""
        return changed.problem()
    }

    /// What is wrong with one path on its own, whatever else is in the project. Checked again each time a path
    /// is written, because it may have come from a file on disk. Under the app rules a path may be 12 deep in any language, an
    /// app's data files are allowed, a Python file needn't import by name (a migration), and the entry's name isn't kept for it.
    public static func pathProblem(_ path: String, language: CodeLanguage, entry: String, rules: Rules? = nil) -> String? {
        let app = rules == .app
        guard let ownExtensions = extensions[language] else { return "\(language.displayName) code isn't a project" }
        let extensions = app ? ownExtensions + (appSourceExtensions[language] ?? []) + appDataExtensions : ownExtensions
        let segments = path.split(separator: "/", omittingEmptySubsequences: false).map(String.init)
        if path.hasPrefix("/") { return "\(path): a path is relative to the project, so it can't start with /" }
        if segments.contains(".") || segments.contains("..") { return "\(path): a path can't use . or .. folders" }
        let limit = app ? appMaxDepth : language == .java ? 1 : maxDepth
        if segments.count > limit {
            return language == .java && !app ? "\(path): Java files sit directly in the folder" : "\(path): more than \(limit) levels of folders and file"
        }
        if !segments.allSatisfy(isSegment) { return "\(path): a name is letters, digits, _ . and -, and starts with a letter, digit or _" }
        guard let last = segments.last, extensions.contains(where: last.hasSuffix) else {
            return app ? "\(path): not a \(language.displayName) file or one of an app's data files" : "\(path): not a \(language.displayName) file"
        }
        if language == .python, !app {
            let importable = segments.enumerated().allSatisfy { index, segment in
                isIdentifier(index == segments.count - 1 ? String(segment.dropLast(3)) : segment)
            }
            if !importable { return "\(path): a Python file or folder name must be importable" }
        }

        if !app, path != entry, last.lowercased() == entry.lowercased() { return "\(path): only the entry file may be called \(entry)" }
        let first = segments[0].lowercased()
        if reservedNames.contains(first) || reservedStarts.contains(where: first.hasPrefix) || (reservedByLanguage[language] ?? []).contains(first) {
            return "\(path): the name \(segments[0]) is used by the runner"
        }
        if language == .python {
            // The workspace comes first on sys.path, so a project's json.py would replace the harness's own import.
            let module = segments.count == 1 ? String(first.dropLast(3)) : first
            if pythonStandardLibrary.contains(module) { return "\(path): would replace the standard library module of that name" }
        }
        return nil
    }

    private static func fold(_ path: String) -> String { path.precomposedStringWithCanonicalMapping.lowercased() }

    private static func isSegment(_ segment: String) -> Bool {
        let scalars = Array(segment.unicodeScalars)
        guard (1...64).contains(scalars.count) else { return false }
        func wordCharacter(_ c: Unicode.Scalar) -> Bool {
            ("a"..."z").contains(c) || ("A"..."Z").contains(c) || ("0"..."9").contains(c) || c == "_"
        }
        return wordCharacter(scalars[0]) && scalars.dropFirst().allSatisfy { wordCharacter($0) || $0 == "." || $0 == "-" }
    }

    private static func isIdentifier(_ name: String) -> Bool {
        guard let first = name.unicodeScalars.first, !("0"..."9").contains(first) else { return false }
        return name.unicodeScalars.allSatisfy { ("a"..."z").contains($0) || ("A"..."Z").contains($0) || ("0"..."9").contains($0) || $0 == "_" }
    }

    private static let extensions: [CodeLanguage: [String]] = [
        .python: [".py"], .javascript: [".js"], .java: [".java"], .cpp: [".cpp", ".hpp", ".h"],
    ]
    /// More code files an app may have: an Express app's modules.
    private static let appSourceExtensions: [CodeLanguage: [String]] = [.javascript: [".mjs", ".cjs"]]

    /// Names the runner itself uses at the top of a run directory, compared in lower case.
    private static let reservedNames: Set<String> = ["spec.json", "results.jsonl", "compile.log", "case_out.txt", "classes"]
    private static let reservedStarts = ["stdout-", "stderr-", "ubsan."]
    private static let reservedByLanguage: [CodeLanguage: Set<String>] = [
        .python: ["harness.py"],
        .javascript: ["harness.js"],
        .java: ["opengrindharness.java"],
        .cpp: ["main.cpp", "opengrind_runtime.cpp", "opengrind_runtime.hpp", "opengrind_hardening.hpp", "opengrind_kinds.hpp"],
    ]

    /// `sys.stdlib_module_names` of Python 3.14, in lower case. `jobs/verify/runner.py` checks the live set.
    private static let pythonStandardLibrary: Set<String> = Set([
        "__future__", "_abc", "_aix_support", "_android_support", "_apple_support", "_ast", "_ast_unparse", "_asyncio",
        "_bisect", "_blake2", "_bz2", "_codecs", "_codecs_cn", "_codecs_hk", "_codecs_iso2022", "_codecs_jp", "_codecs_kr",
        "_codecs_tw", "_collections", "_collections_abc", "_colorize", "_compat_pickle", "_contextvars", "_csv", "_ctypes",
        "_curses", "_curses_panel", "_datetime", "_dbm", "_decimal", "_elementtree", "_frozen_importlib",
        "_frozen_importlib_external", "_functools", "_gdbm", "_hashlib", "_heapq", "_hmac", "_imp", "_interpchannels",
        "_interpqueues", "_interpreters", "_io", "_ios_support", "_json", "_locale", "_lsprof", "_lzma", "_markupbase",
        "_md5", "_multibytecodec", "_multiprocessing", "_opcode", "_opcode_metadata", "_operator", "_osx_support",
        "_overlapped", "_pickle", "_posixshmem", "_posixsubprocess", "_py_abc", "_py_warnings", "_pydatetime",
        "_pydecimal", "_pyio", "_pylong", "_pyrepl", "_queue", "_random", "_remote_debugging", "_scproxy", "_sha1",
        "_sha2", "_sha3", "_signal", "_sitebuiltins", "_socket", "_sqlite3", "_sre", "_ssl", "_stat", "_statistics",
        "_string", "_strptime", "_struct", "_suggestions", "_symtable", "_sysconfig", "_thread", "_threading_local",
        "_tkinter", "_tokenize", "_tracemalloc", "_types", "_typing", "_uuid", "_warnings", "_weakref", "_weakrefset",
        "_winapi", "_wmi", "_zoneinfo", "_zstd", "abc", "annotationlib", "antigravity", "argparse", "array", "ast",
        "asyncio", "atexit", "base64", "bdb", "binascii", "bisect", "builtins", "bz2", "cprofile", "calendar", "cmath",
        "cmd", "code", "codecs", "codeop", "collections", "colorsys", "compileall", "compression", "concurrent",
        "configparser", "contextlib", "contextvars", "copy", "copyreg", "csv", "ctypes", "curses", "dataclasses",
        "datetime", "dbm", "decimal", "difflib", "dis", "doctest", "email", "encodings", "ensurepip", "enum", "errno",
        "faulthandler", "fcntl", "filecmp", "fileinput", "fnmatch", "fractions", "ftplib", "functools", "gc",
        "genericpath", "getopt", "getpass", "gettext", "glob", "graphlib", "grp", "gzip", "hashlib", "heapq", "hmac",
        "html", "http", "idlelib", "imaplib", "importlib", "inspect", "io", "ipaddress", "itertools", "json", "keyword",
        "linecache", "locale", "logging", "lzma", "mailbox", "marshal", "math", "mimetypes", "mmap", "modulefinder",
        "msvcrt", "multiprocessing", "netrc", "nt", "ntpath", "nturl2path", "numbers", "opcode", "operator", "optparse",
        "os", "pathlib", "pdb", "pickle", "pickletools", "pkgutil", "platform", "plistlib", "poplib", "posix", "posixpath",
        "pprint", "profile", "pstats", "pty", "pwd", "py_compile", "pyclbr", "pydoc", "pydoc_data", "pyexpat", "queue",
        "quopri", "random", "re", "readline", "reprlib", "resource", "rlcompleter", "runpy", "sched", "secrets", "select",
        "selectors", "shelve", "shlex", "shutil", "signal", "site", "smtplib", "socket", "socketserver", "sqlite3",
        "sre_compile", "sre_constants", "sre_parse", "ssl", "stat", "statistics", "string", "stringprep", "struct",
        "subprocess", "symtable", "sys", "sysconfig", "syslog", "tabnanny", "tarfile", "tempfile", "termios", "textwrap",
        "this", "threading", "time", "timeit", "tkinter", "token", "tokenize", "tomllib", "trace", "traceback",
        "tracemalloc", "tty", "turtle", "turtledemo", "types", "typing", "unicodedata", "unittest", "urllib", "uuid",
        "venv", "warnings", "wave", "weakref", "webbrowser", "winreg", "winsound", "wsgiref", "xml", "xmlrpc", "zipapp",
        "zipfile", "zipimport", "zlib", "zoneinfo",
    ])
}

/// What can be told about Java source without parsing it.
public enum JavaSource {
    /// Only a top-level class counts: a nested one (an LRU cache's inner `ListNode`) is `LRUCache.ListNode`.
    /// Comments don't count either: the starter code shows `class ListNode` in one.
    public static func declaresClass(_ name: String, in code: String) -> Bool {
        topLevelText(of: code).range(of: #"\bclass\s+\#(name)\b"#, options: .regularExpression) != nil
    }

    public static func declaresPackage(in code: String) -> Bool {
        topLevelText(of: code).range(of: #"(?m)^\s*package\s+[\w.]+\s*;"#, options: .regularExpression) != nil
    }

    /// The code outside every pair of braces, with comments and string, character and
    /// text-block literals blanked out (a `"{"` mustn't count as a brace).
    public static func topLevelText(of code: String) -> String {
        let chars = Array(code.unicodeScalars)
        var out = String.UnicodeScalarView()
        var depth = 0
        var i = 0
        func at(_ j: Int) -> Unicode.Scalar? { j < chars.count ? chars[j] : nil }
        /// Index just past the literal or comment starting at `i`.
        func skipQuoted(from start: Int, quote: Unicode.Scalar) -> Int {
            var j = start
            while j < chars.count, chars[j] != quote, chars[j] != "\n" {
                j += chars[j] == "\\" ? 2 : 1
            }
            return min(j + 1, chars.count)
        }
        while i < chars.count {
            let c = chars[i]
            if c == "/", at(i + 1) == "/" {
                while i < chars.count, chars[i] != "\n" { i += 1 }
                continue
            }
            if c == "/", at(i + 1) == "*" {
                i += 2
                while i < chars.count, !(chars[i] == "*" && at(i + 1) == "/") { i += 1 }
                i = min(i + 2, chars.count)
                out.append(" ")
                continue
            }
            if c == "\"", at(i + 1) == "\"", at(i + 2) == "\"" {
                i += 3
                while i < chars.count, !(chars[i] == "\"" && at(i + 1) == "\"" && at(i + 2) == "\"") {
                    i += chars[i] == "\\" ? 2 : 1
                }
                i = min(i + 3, chars.count)
                out.append(" ")
                continue
            }
            if c == "\"" || c == "'" {
                i = skipQuoted(from: i + 1, quote: c)
                out.append(" ")
                continue
            }
            if c == "{" {
                depth += 1
            } else if c == "}" {
                depth = max(0, depth - 1)
                out.append(" ")
            } else if depth == 0 {
                out.append(c)
            }
            i += 1
        }
        return String(out)
    }
}
