using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The candidate's or the reference's code: a set of relative paths and which one the harness loads. The rules in `Problem()` are
/// the only ones: the runner's workspace, the draft store, the editor's file operations and the session writer all call them.
/// `jobs/verify/runner.py` has the Python twin.
public sealed record BuildProject
{
    [JsonRequired] public CodeLanguage Language { get; set; }
    /// Relative path -> text.
    [JsonRequired] public Dictionary<string, string> Files { get; set; }
    /// The harness's file. Always a key of `Files`. An app's is its README.md, the file the room opens first.
    [JsonRequired] public string Entry { get; set; }
    /// The rules the project follows; null is `Standard`.
    public RulesType? Rules { get; set; }

    public BuildProject(CodeLanguage language, Dictionary<string, string> files, string entry, RulesType? rules = null)
    {
        Language = language; Files = files; Entry = entry; Rules = rules;
    }

    /// Which project rules hold (`Rules` in Swift). An app (a Codebase app task's backend) has packages 7 folders deep, 50-odd
    /// files and files that are not code (its README, settings, seed data), so it has rules of its own. `jobs/verify/apps.py` has
    /// the Python twin.
    [JsonConverter(typeof(RawEnum<RulesType>))]
    public enum RulesType
    {
        Standard,
        App,
    }

    public const int MaxFiles = 20;
    public const int MaxFileBytes = 256 * 1024;
    public const int MaxProjectBytes = 1024 * 1024;
    public const int MaxCppFiles = 8;
    public const int MaxDepth = 4;
    public const int AppMaxFiles = 150;
    public const int AppMaxProjectBytes = 2 * 1024 * 1024;
    public const int AppMaxDepth = 12;
    /// What an app has beside its code.
    public static readonly string[] AppDataExtensions = [".md", ".properties", ".yml", ".yaml", ".json", ".sql", ".txt", ".html", ".xml", ".csv", ".cfg", ".toml", ".ini"];

    /// Whether the app rules hold.
    [JsonIgnore] public bool IsApp => Rules == RulesType.App;

    /// The file the harness loads.
    public static string EntryFile(CodeLanguage language, Signature signature) => language switch
    {
        CodeLanguage.Python => "solution.py",
        CodeLanguage.JavaScript => "solution.js",
        CodeLanguage.Cpp => "solution.cpp",
        CodeLanguage.Sql => "solution.sql",
        // A public class must live in a file of the same name, so the file is named after the class the tests use.
        CodeLanguage.Java => signature is Signature.Design { Value: var design } ? $"{design.ClassName}.java" : "Solution.java",
        _ => throw new ArgumentOutOfRangeException(nameof(language)),
    };

    private static List<string> Sorted(IEnumerable<string> keys) => keys.Order(StringComparer.Ordinal).ToList();

    /// The first thing wrong with the project, in plain words; null when it is fine.
    public string? Problem()
    {
        var most = IsApp ? AppMaxFiles : MaxFiles;
        var largest = IsApp ? AppMaxProjectBytes : MaxProjectBytes;
        if (Files.Count > most) return $"a project has at most {most} files";
        if (!Files.ContainsKey(Entry)) return $"the entry file {Entry} is missing";
        var total = 0;
        foreach (var path in Sorted(Files.Keys))
        {
            if (PathProblem(path, Language, Entry, Rules) is { } problem) return problem;
            var text = Files.GetValueOrDefault(path) ?? "";
            if (text.Contains('\0')) return $"{path}: holds a NUL character";
            var size = Encoding.UTF8.GetByteCount(text);
            if (size > MaxFileBytes) return $"{path}: larger than {MaxFileBytes / 1024} KB";
            total += size;
        }
        if (total > largest) return $"a project is at most {largest / (1024 * 1024)} MB";

        // Windows and macOS volumes are usually case-insensitive, so these would be one file.
        var folded = new Dictionary<string, string>();
        foreach (var path in Sorted(Files.Keys)) folded[Fold(path)] = path;
        if (folded.Count != Files.Count) return "two files differ only in capital letters";
        foreach (var key in Sorted(folded.Keys))
        {
            var path = folded[key];
            var parts = key.Split('/');
            for (var depth = 1; depth < Math.Max(parts.Length, 1); depth++)
            {
                var prefix = string.Join("/", parts.Take(depth));
                if (folded.TryGetValue(prefix, out var file)) return $"{path}: {file} is a file, so it cannot also be a folder";
            }
        }
        // For the same reason a folder has one spelling: Models/a.py and models/b.py would be one folder.
        var spelled = new Dictionary<string, string>();
        foreach (var path in Sorted(Files.Keys))
        {
            var parts = path.Split('/');
            for (var depth = 1; depth < Math.Max(parts.Length, 1); depth++)
            {
                var folder = string.Join("/", parts.Take(depth));
                if (spelled.TryGetValue(Fold(folder), out var seen) && seen != folder) return $"{path}: the folder {seen} already exists with other capitals";
                spelled[Fold(folder)] = folder;
            }
        }

        if (Language == CodeLanguage.Cpp && Files.Keys.Count(k => k.EndsWith(".cpp", StringComparison.Ordinal)) > MaxCppFiles)
            return $"a project has at most {MaxCppFiles} .cpp files";
        if (Language == CodeLanguage.Java && !IsApp)
        {
            foreach (var path in Sorted(Files.Keys))
            {
                var text = Files.GetValueOrDefault(path) ?? "";
                if (JavaSource.DeclaresPackage(text)) return $"{path}: Java files must not declare a package";
                if (JavaSource.DeclaresClass("OpenGrindHarness", text)) return $"{path}: the class name OpenGrindHarness is used by the runner";
            }
        }
        return null;
    }

    /// For the editor's New file: the problem the project would have with an empty file at `path`.
    public static string? Problem(string forNewFile, BuildProject project)
    {
        var path = forNewFile;
        if (project.Files.ContainsKey(path)) return $"{path} already exists";
        var changed = project with { Files = new Dictionary<string, string>(project.Files) { [path] = "" } };
        return changed.Problem();
    }

    /// What is wrong with one path on its own, whatever else is in the project. Checked again each time a path is written,
    /// because it may have come from a file on disk. Under the app rules a path may be 12 deep in any language, an app's data
    /// files are allowed, a Python file needn't import by name (a migration), and the entry's name isn't kept for it.
    public static string? PathProblem(string path, CodeLanguage language, string entry, RulesType? rules = null)
    {
        var app = rules == RulesType.App;
        if (!extensions.TryGetValue(language, out var ownExtensions)) return $"{language.DisplayName} code isn't a project";
        string[] exts = app ? [.. ownExtensions, .. appSourceExtensions.GetValueOrDefault(language) ?? [], .. AppDataExtensions] : ownExtensions;
        var segments = path.Split('/');
        if (path.StartsWith('/')) return $"{path}: a path is relative to the project, so it can't start with /";
        if (segments.Contains(".") || segments.Contains("..")) return $"{path}: a path can't use . or .. folders";
        var limit = app ? AppMaxDepth : language == CodeLanguage.Java ? 1 : MaxDepth;
        if (segments.Length > limit)
            return language == CodeLanguage.Java && !app ? $"{path}: Java files sit directly in the folder" : $"{path}: more than {limit} levels of folders and file";
        if (!segments.All(IsSegment)) return $"{path}: a name is letters, digits, _ . and -, and starts with a letter, digit or _";
        var last = segments[^1];
        if (!exts.Any(e => last.EndsWith(e, StringComparison.Ordinal)))
            return app ? $"{path}: not a {language.DisplayName} file or one of an app's data files" : $"{path}: not a {language.DisplayName} file";
        if (language == CodeLanguage.Python && !app)
        {
            var importable = segments.Select((segment, index) => IsIdentifier(index == segments.Length - 1 ? segment[..^3] : segment)).All(ok => ok);
            if (!importable) return $"{path}: a Python file or folder name must be importable";
        }

        if (!app && path != entry && last.ToLowerInvariant() == entry.ToLowerInvariant()) return $"{path}: only the entry file may be called {entry}";
        var first = segments[0].ToLowerInvariant();
        if (reservedNames.Contains(first) || reservedStarts.Any(s => first.StartsWith(s, StringComparison.Ordinal))
            || (reservedByLanguage.TryGetValue(language, out var reserved) && reserved.Contains(first)))
            return $"{path}: the name {segments[0]} is used by the runner";
        if (language == CodeLanguage.Python)
        {
            // The workspace comes first on sys.path, so a project's json.py would replace the harness's own import.
            var module = segments.Length == 1 ? first[..^3] : first;
            if (pythonStandardLibrary.Contains(module)) return $"{path}: would replace the standard library module of that name";
        }
        return null;
    }

    private static string Fold(string path) => path.Normalize(NormalizationForm.FormC).ToLowerInvariant();

    private static bool WordCharacter(Rune c) =>
        (c.Value >= 'a' && c.Value <= 'z') || (c.Value >= 'A' && c.Value <= 'Z') || (c.Value >= '0' && c.Value <= '9') || c.Value == '_';

    private static bool IsSegment(string segment)
    {
        var scalars = segment.EnumerateRunes().ToList();
        if (scalars.Count < 1 || scalars.Count > 64) return false;
        return WordCharacter(scalars[0]) && scalars.Skip(1).All(c => WordCharacter(c) || c.Value == '.' || c.Value == '-');
    }

    private static bool IsIdentifier(string name)
    {
        var scalars = name.EnumerateRunes().ToList();
        if (scalars.Count == 0 || (scalars[0].Value >= '0' && scalars[0].Value <= '9')) return false;
        return scalars.All(WordCharacter);
    }

    private static readonly Dictionary<CodeLanguage, string[]> extensions = new()
    {
        [CodeLanguage.Python] = [".py"], [CodeLanguage.JavaScript] = [".js"], [CodeLanguage.Java] = [".java"],
        [CodeLanguage.Cpp] = [".cpp", ".hpp", ".h"],
    };
    /// More code files an app may have: an Express app's modules.
    private static readonly Dictionary<CodeLanguage, string[]> appSourceExtensions = new() { [CodeLanguage.JavaScript] = [".mjs", ".cjs"] };

    /// Names the runner itself uses at the top of a run directory, compared in lower case.
    private static readonly HashSet<string> reservedNames = ["spec.json", "results.jsonl", "compile.log", "case_out.txt", "classes"];
    private static readonly string[] reservedStarts = ["stdout-", "stderr-", "ubsan."];
    private static readonly Dictionary<CodeLanguage, HashSet<string>> reservedByLanguage = new()
    {
        [CodeLanguage.Python] = ["harness.py"],
        [CodeLanguage.JavaScript] = ["harness.js"],
        [CodeLanguage.Java] = ["opengrindharness.java"],
        [CodeLanguage.Cpp] = ["main.cpp", "opengrind_runtime.cpp", "opengrind_runtime.hpp", "opengrind_hardening.hpp", "opengrind_kinds.hpp"],
    };

    /// `sys.stdlib_module_names` of Python 3.14, in lower case. `jobs/verify/runner.py` checks the live set.
    private static readonly HashSet<string> pythonStandardLibrary =
    [
        "__future__", "_abc", "_aix_support", "_android_support", "_apple_support", "_ast", "_ast_unparse", "_asyncio",
        "_bisect", "_blake2", "_bz2", "_codecs", "_codecs_cn", "_codecs_hk", "_codecs_iso2022", "_codecs_jp", "_codecs_kr",
        "_codecs_tw", "_collections", "_collections_abc", "_colorize", "_compat_pickle", "_contextvars", "_csv", "_ctypes",
        "_curses", "_curses_panel", "_datetime", "_dbm", "_decimal", "_elementtree", "_frozen_importlib",
        "_frozen_importlib_external", "_functools", "_gdbm", "_hashlib", "_heapq", "_hmac", "_imp", "_interpchannels",
        "_interpqueues", "_interpreters", "_io", "_ios_support", "_json", "_locale", "_lsprof", "_lzma", "_markupbase", "_md5",
        "_multibytecodec", "_multiprocessing", "_opcode", "_opcode_metadata", "_operator", "_osx_support", "_overlapped",
        "_pickle", "_posixshmem", "_posixsubprocess", "_py_abc", "_py_warnings", "_pydatetime", "_pydecimal", "_pyio", "_pylong",
        "_pyrepl", "_queue", "_random", "_remote_debugging", "_scproxy", "_sha1", "_sha2", "_sha3", "_signal", "_sitebuiltins",
        "_socket", "_sqlite3", "_sre", "_ssl", "_stat", "_statistics", "_string", "_strptime", "_struct", "_suggestions",
        "_symtable", "_sysconfig", "_thread", "_threading_local", "_tkinter", "_tokenize", "_tracemalloc", "_types", "_typing",
        "_uuid", "_warnings", "_weakref", "_weakrefset", "_winapi", "_wmi", "_zoneinfo", "_zstd", "abc", "annotationlib",
        "antigravity", "argparse", "array", "ast", "asyncio", "atexit", "base64", "bdb", "binascii", "bisect", "builtins", "bz2",
        "cprofile", "calendar", "cmath", "cmd", "code", "codecs", "codeop", "collections", "colorsys", "compileall",
        "compression", "concurrent", "configparser", "contextlib", "contextvars", "copy", "copyreg", "csv", "ctypes", "curses",
        "dataclasses", "datetime", "dbm", "decimal", "difflib", "dis", "doctest", "email", "encodings", "ensurepip", "enum",
        "errno", "faulthandler", "fcntl", "filecmp", "fileinput", "fnmatch", "fractions", "ftplib", "functools", "gc",
        "genericpath", "getopt", "getpass", "gettext", "glob", "graphlib", "grp", "gzip", "hashlib", "heapq", "hmac", "html",
        "http", "idlelib", "imaplib", "importlib", "inspect", "io", "ipaddress", "itertools", "json", "keyword", "linecache",
        "locale", "logging", "lzma", "mailbox", "marshal", "math", "mimetypes", "mmap", "modulefinder", "msvcrt",
        "multiprocessing", "netrc", "nt", "ntpath", "nturl2path", "numbers", "opcode", "operator", "optparse", "os", "pathlib",
        "pdb", "pickle", "pickletools", "pkgutil", "platform", "plistlib", "poplib", "posix", "posixpath", "pprint", "profile",
        "pstats", "pty", "pwd", "py_compile", "pyclbr", "pydoc", "pydoc_data", "pyexpat", "queue", "quopri", "random", "re",
        "readline", "reprlib", "resource", "rlcompleter", "runpy", "sched", "secrets", "select", "selectors", "shelve", "shlex",
        "shutil", "signal", "site", "smtplib", "socket", "socketserver", "sqlite3", "sre_compile", "sre_constants", "sre_parse",
        "ssl", "stat", "statistics", "string", "stringprep", "struct", "subprocess", "symtable", "sys", "sysconfig", "syslog",
        "tabnanny", "tarfile", "tempfile", "termios", "textwrap", "this", "threading", "time", "timeit", "tkinter", "token",
        "tokenize", "tomllib", "trace", "traceback", "tracemalloc", "tty", "turtle", "turtledemo", "types", "typing",
        "unicodedata", "unittest", "urllib", "uuid", "venv", "warnings", "wave", "weakref", "webbrowser", "winreg", "winsound",
        "wsgiref", "xml", "xmlrpc", "zipapp", "zipfile", "zipimport", "zlib", "zoneinfo",
    ];
}

/// What can be told about Java source without parsing it.
public static class JavaSource
{
    /// Only a top-level class counts: a nested one (an LRU cache's inner `ListNode`) is `LRUCache.ListNode`. Comments don't
    /// count either: the starter code shows `class ListNode` in one.
    public static bool DeclaresClass(string name, string code) => Regex.IsMatch(TopLevelText(code), $@"\bclass\s+{name}\b");

    public static bool DeclaresPackage(string code) => Regex.IsMatch(TopLevelText(code), @"(?m)^\s*package\s+[\w.]+\s*;");

    /// The code outside every pair of braces, with comments and string, character and text-block literals blanked out (a `"{"`
    /// mustn't count as a brace).
    public static string TopLevelText(string code)
    {
        var chars = code.EnumerateRunes().Select(r => r.Value).ToArray();
        var output = new StringBuilder();
        var depth = 0;
        var i = 0;
        int? At(int j) => j < chars.Length ? chars[j] : null;
        // Index just past the literal or comment starting at `start`.
        int SkipQuoted(int start, int quote)
        {
            var j = start;
            while (j < chars.Length && chars[j] != quote && chars[j] != '\n') j += chars[j] == '\\' ? 2 : 1;
            return Math.Min(j + 1, chars.Length);
        }
        while (i < chars.Length)
        {
            var c = chars[i];
            if (c == '/' && At(i + 1) == '/')
            {
                while (i < chars.Length && chars[i] != '\n') i += 1;
                continue;
            }
            if (c == '/' && At(i + 1) == '*')
            {
                i += 2;
                while (i < chars.Length && !(chars[i] == '*' && At(i + 1) == '/')) i += 1;
                i = Math.Min(i + 2, chars.Length);
                output.Append(' ');
                continue;
            }
            if (c == '"' && At(i + 1) == '"' && At(i + 2) == '"')
            {
                i += 3;
                while (i < chars.Length && !(chars[i] == '"' && At(i + 1) == '"' && At(i + 2) == '"')) i += chars[i] == '\\' ? 2 : 1;
                i = Math.Min(i + 3, chars.Length);
                output.Append(' ');
                continue;
            }
            if (c == '"' || c == '\'')
            {
                i = SkipQuoted(i + 1, c);
                output.Append(' ');
                continue;
            }
            if (c == '{')
            {
                depth += 1;
            }
            else if (c == '}')
            {
                depth = Math.Max(0, depth - 1);
                output.Append(' ');
            }
            else if (depth == 0)
            {
                output.Append(char.ConvertFromUtf32(c));
            }
            i += 1;
        }
        return output.ToString();
    }
}
