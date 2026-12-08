using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Turns compiler output into what a candidate (and the interviewer model) should read:
/// errors only, at most a few, located by the candidate's own line numbers. The
/// candidate's code is compiled as its own file, so its line numbers need no mapping;
/// errors inside generated harness code are rewritten without harness locations.
/// `projectFiles` are the candidate's files: an error in one but the entry names it.
internal static class CompileDiagnostics
{
    internal const int MaxErrors = 3;

    /// "Line" for the entry file, "models/spot.cpp line" for another file of the project, null for anything else.
    internal static string? Location(string file, string sourceFile, HashSet<string> projectFiles)
    {
        if (file == sourceFile) return "Line";
        return projectFiles.Contains(file) ? $"{file} line" : null;
    }

    /// Compilers print paths as they reached them (`./models/a.hpp`, `models/../a.hpp`); project files are keyed without that.
    internal static string Normalized(string path)
    {
        var parts = new List<string>();
        // A Windows compiler or linker writes `C:\path\file.cpp` with backslashes; the project's files are keyed with slashes.
        foreach (var part in path.Replace('\\', '/').Split('/'))
        {
            if (part == ".") continue;
            if (part == ".." && parts.Count > 0 && parts[^1] != "..") parts.RemoveAt(parts.Count - 1);
            else parts.Add(part);
        }
        return string.Join("/", parts);
    }

    private sealed class Block(string file, int line, string severity, string message)
    {
        internal string File { get; set; } = file;
        internal int Line { get; set; } = line;
        internal string Severity { get; set; } = severity;
        internal string Message { get; set; } = message;
        internal List<string> Context { get; set; } = [];
    }

    // MARK: clang

    // A Windows path starts with a drive letter and its colon (`C:/Users/...`).
    private static readonly Regex clangHeader = IcuRegex.Of(
        @"^(?:\./)?((?:[A-Za-z]:)?[^:\s][^:]*):(\d+):(?:\d+:)? (fatal error|error|warning|note): (.*)$");

    private static readonly Regex clangSummary = IcuRegex.Of(@"^\d+ (error|warning)s? generated\.$");

    internal static string Clang(string output, string sourceFile, HashSet<string>? projectFiles = null)
    {
        projectFiles ??= [];
        var blocks = new List<Block>();
        var loose = new List<string>();
        foreach (var line in output.Split('\n'))
        {
            if (Match(clangHeader, line) is { } m)
            {
                blocks.Add(new Block(Normalized(m[1]), ToInt(m[2]), m[3], m[4]));
            }
            else if (line.StartsWith("In file included from", StringComparison.Ordinal) || clangSummary.IsMatch(line) || line.Length == 0)
            {
                continue;
            }
            else if (blocks.Count > 0 && line.StartsWith(' '))
            {
                blocks[^1].Context.Add(line);
            }
            else
            {
                loose.Add(line);
            }
        }

        // Group each error with the notes that follow it.
        var groups = new List<List<Block>>();
        foreach (var block in blocks.Where(b => b.Severity != "warning"))
        {
            if (block.Severity == "note")
            {
                if (groups.Count > 0) groups[^1].Add(block);
            }
            else
            {
                groups.Add([block]);
            }
        }
        if (groups.Count == 0)
        {
            // Linker errors ("Undefined symbols…") have no file:line header.
            return string.Join("\n", loose.TakeLast(15)).Trim();
        }

        var lines = new List<string>();
        foreach (var group in groups.Take(MaxErrors))
            lines.AddRange(DescribeClangGroup(group, sourceFile, projectFiles));
        if (groups.Count > MaxErrors) lines.Add($"({groups.Count - MaxErrors} more errors)");
        return string.Join("\n", lines);
    }

    private static List<string> DescribeClangGroup(List<Block> group, string sourceFile, HashSet<string> projectFiles)
    {
        var error = group[0];
        var everything = string.Join("\n", group.Select(b => b.Message));
        if (FirstCapture(@"opengrind::Conv<(.+?)>'", everything) is { } unsupported)
        {
            return [$"error: the test harness can't pass or return a value of type {unsupported}. "
                + "Use int, long long, double, bool, char, string, vector<...>, ListNode* or TreeNode*."];
        }
        if (Location(error.File, sourceFile, projectFiles) is { } place)
        {
            var located = new List<string> { $"{place} {error.Line}: {error.Severity}: {error.Message}" };
            located.AddRange(error.Context);
            if (error.Message.Contains("redefinition of 'ListNode'", StringComparison.Ordinal)
                || error.Message.Contains("redefinition of 'TreeNode'", StringComparison.Ordinal))
            {
                located.Add("(ListNode and TreeNode are already defined for you; remove your definition.)");
            }
            return located;
        }
        // An error in generated code: say what is wrong without a harness location, and keep
        // the notes that point into the candidate's file ("candidate function not viable").
        var lines = new List<string> { $"error: {error.Message}" };
        if (error.Message.StartsWith("no member named", StringComparison.Ordinal))
        {
            lines[0] += " (the tests call this method; check its name)";
        }
        foreach (var note in group.Skip(1))
        {
            if (Location(note.File, sourceFile, projectFiles) is { } notePlace)
                lines.Add($"{notePlace} {note.Line}: note: {note.Message}");
        }
        return lines;
    }

    // MARK: javac

    private static readonly Regex javacHeader = IcuRegex.Of(@"^([^:\s]+\.java):(\d+): (error|warning): (.*)$");

    private static readonly Regex javacSummary = IcuRegex.Of(@"^\d+ (error|warning)s?$");

    internal static string Javac(string output, string sourceFile, HashSet<string>? projectFiles = null)
    {
        projectFiles ??= [];
        var blocks = new List<Block>();
        foreach (var line in output.Split('\n'))
        {
            if (Match(javacHeader, line) is { } m)
            {
                blocks.Add(new Block(m[1], ToInt(m[2]), m[3], m[4]));
            }
            else if (line.StartsWith("Note:", StringComparison.Ordinal) || javacSummary.IsMatch(line) || line.Length == 0)
            {
                continue;
            }
            else if (blocks.Count > 0)
            {
                blocks[^1].Context.Add(line);
            }
        }
        var errors = blocks.Where(b => b.Severity == "error").ToList();
        if (errors.Count == 0) return output.Trim();
        var lines = new List<string>();
        foreach (var error in errors.Take(MaxErrors))
        {
            if (Location(error.File, sourceFile, projectFiles) is { } place)
            {
                lines.Add($"{place} {error.Line}: error: {error.Message}");
                lines.AddRange(error.Context);
            }
            else
            {
                // Harness or support file: the code excerpt is not the candidate's, the
                // symbol/location details still help.
                lines.Add($"error: {error.Message}");
                lines.AddRange(error.Context.Where(c => c.StartsWith("  ", StringComparison.Ordinal) && c.Contains(':')));
            }
        }
        if (errors.Count > MaxErrors) lines.Add($"({errors.Count - MaxErrors} more errors)");
        return string.Join("\n", lines);
    }

    // MARK: helpers

    private static List<string>? Match(Regex regex, string line)
    {
        var m = regex.Match(line);
        if (!m.Success) return null;
        return m.Groups.Cast<Group>().Select(g => g.Value).ToList();
    }

    /// `Int(text) ?? 0`.
    private static int ToInt(string text) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : 0;

    /// The first group of the first match, for a pattern written as an ICU (`NSRegularExpression`) one.
    internal static string? FirstCapture(string pattern, string text)
    {
        var m = IcuRegex.Of(pattern).Match(text);
        return m.Success && m.Groups.Count > 1 ? m.Groups[1].Value : null;
    }
}

/// Explains a harness process that died in the middle of a test.
internal static class CrashDiagnostics
{
    internal enum Kind { Crash, Timeout, Memory }

    /// `captured` is what the test printed (for C++ that includes libc++'s abort message);
    /// `stderr` is the tail of the process's own stderr; `sanitizerLog` is UBSan's report. (`sourceFile` comes before
    /// `sanitizerLog` because C# puts the parameters that have defaults last: name the arguments.)
    internal static (string Message, Kind Kind) Explain(
        ChildProcess.Exit exit, CodeLanguage language, string captured, string stderr, string sourceFile,
        string sanitizerLog = "", HashSet<string>? projectFiles = null)
    {
        projectFiles ??= [];
        var text = captured + "\n" + stderr;
        if (language == CodeLanguage.Cpp)
        {
            if (CompileDiagnostics.FirstCapture(@"(?m)^(?:\./)?(\S+:\d+:\d+: runtime error: .+)$", sanitizerLog + "\n" + text) is { } ub)
            {
                return (UndefinedBehaviour(ub, sourceFile, projectFiles), Kind.Crash);
            }
            if (sanitizerLog.Contains("UndefinedBehaviorSanitizer: stack-overflow", StringComparison.Ordinal))
            {
                return ("Stack overflow: the recursion is too deep, or never stops", Kind.Crash);
            }
            if (CompileDiagnostics.FirstCapture(@"UndefinedBehaviorSanitizer: (?:SEGV|BUS) on unknown address (0x[0-9a-f]+)", sanitizerLog) is { } address)
            {
                if (sanitizerLog.Contains("address points to the zero page", StringComparison.Ordinal))
                {
                    return ($"Segmentation fault: a null pointer was dereferenced (address {address})", Kind.Crash);
                }
                return ($"Segmentation fault: invalid memory access at {address} (a dangling pointer, or an index out of bounds)", Kind.Crash);
            }
            if (CompileDiagnostics.FirstCapture(@"libc\+\+ Hardening assertion .*? failed: (.+)", text) is { } check)
            {
                return ($"Runtime error: {TrimmedSpaces(check)}", Kind.Crash);
            }
            if (CompileDiagnostics.FirstCapture(@"terminating due to (uncaught exception of type .+)", text) is { } uncaught)
            {
                return ($"Runtime error: {TrimmedSpaces(uncaught)}", Kind.Crash);
            }
        }
        if (text.Contains("JavaScript heap out of memory", StringComparison.Ordinal))
            return ("Memory limit exceeded (JavaScript heap out of memory)", Kind.Memory);
        if (text.Contains("java.lang.OutOfMemoryError", StringComparison.Ordinal))
            return ("Memory limit exceeded (OutOfMemoryError)", Kind.Memory);
        if (CompileDiagnostics.FirstCapture(@"(?m)^(Fatal Python error: .+)$", text) is { } fatal) return (fatal, Kind.Crash);

        switch (exit)
        {
            case ChildProcess.Exit.Signaled s:
                if (s.Signal == Signals.SIGXCPU) return ("Timed out: used up its CPU time limit", Kind.Timeout);
                return (SignalDescription(s.Signal), Kind.Crash);
            case ChildProcess.Exit.Exited e:
            {
                var last = stderr.Split('\n', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } pieces
                    ? ": " + TrimmedSpaces(pieces[^1])
                    : "";
                return ($"The program exited with code {e.Code} in the middle of this test{last}", Kind.Crash);
            }
            default:
                return ("The program stopped in the middle of this test", Kind.Crash);
        }
    }

    /// `trimmingCharacters(in: .whitespaces)`: spaces and tabs, not newlines.
    private static string TrimmedSpaces(string text) =>
        text.Trim(text.Where(c => c == '\t' || char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator).Distinct().ToArray());

    /// `solution.cpp:7:14: runtime error: signed integer overflow: …` → `Runtime error: signed integer overflow: … (line 7)`.
    private static string UndefinedBehaviour(string report, string sourceFile, HashSet<string> projectFiles)
    {
        var parts = report.Split(": runtime error: ");
        var location = parts[0].Split(':', StringSplitOptions.RemoveEmptyEntries);
        var message = parts.Length > 1 ? parts[1] : report;
        if (location.Length >= 2)
        {
            var file = CompileDiagnostics.Normalized(location[0]);
            if (file == sourceFile) return $"Runtime error: {message} (line {location[1]})";
            if (projectFiles.Contains(file)) return $"Runtime error: {message} ({file} line {location[1]})";
        }
        return $"Runtime error: {message}";
    }

    internal static string SignalDescription(int signal) => signal switch
    {
        // Windows says when a stack ran out (STATUS_STACK_OVERFLOW), which the Mac learns from UBSan's report.
        Signals.StackOverflow => "Stack overflow: the recursion is too deep, or never stops",
        Signals.SIGSEGV =>
            "Segmentation fault: the code accessed memory it doesn't own (a null or dangling pointer, an index out of bounds, or recursion too deep for the stack)",
        Signals.SIGBUS => "Bus error: invalid memory access",
        Signals.SIGABRT => "Aborted",
        Signals.SIGFPE => "Floating-point exception (integer division by zero?)",
        Signals.SIGILL => "Illegal instruction: a runtime check failed",
        // A libc++ check that failed without its message (opengrind_hardening.hpp prints it).
        Signals.SIGTRAP => "Runtime error: a library check failed (an index out of range, or an empty container read?)",
        Signals.SIGKILL => "Killed by the system (out of memory?)",
        Signals.SIGXFSZ => "Stopped for writing too large a file",
        _ => $"Crashed with signal {signal} ({Signals.Name(signal)})",
    };
}

/// Swift's `NSRegularExpression` is ICU's, which .NET's differs from in two ways that matter for compiler output: `.` stops at
/// any line terminator (`\r` too, where .NET's stops only at `\n`), and `$` matches before a line terminator at the end of
/// the text. A pattern is written as for ICU (`(?m)` at its start for multiline) and translated here.
internal static class IcuRegex
{
    private const string Terminator = @"[\n\r\u0085\u2028\u2029]";
    private const string NotTerminator = @"[^\n\r\u0085\u2028\u2029]";
    private static readonly ConcurrentDictionary<string, Regex> cache = new();

    internal static Regex Of(string pattern) => cache.GetOrAdd(pattern, Build);

    private static Regex Build(string pattern)
    {
        var multiline = pattern.StartsWith("(?m)", StringComparison.Ordinal);
        if (multiline) pattern = pattern[4..];
        var sb = new StringBuilder();
        var inClass = false;
        for (var i = 0; i < pattern.Length; i++)
        {
            var c = pattern[i];
            if (c == '\\' && i + 1 < pattern.Length)
            {
                sb.Append(c).Append(pattern[++i]);
            }
            else if (inClass)
            {
                if (c == ']') inClass = false;
                sb.Append(c);
            }
            else if (c == '[')
            {
                inClass = true;
                sb.Append(c);
            }
            else if (c == '.')
            {
                sb.Append(NotTerminator);
            }
            else if (c == '$')
            {
                sb.Append(multiline ? $"(?={Terminator}|\\z)" : $"(?=(?:\\r\\n|{Terminator})?\\z)");
            }
            else
            {
                sb.Append(c);
            }
        }
        return new Regex(sb.ToString(), multiline ? RegexOptions.Multiline : RegexOptions.None, TimeSpan.FromSeconds(10));
    }
}
