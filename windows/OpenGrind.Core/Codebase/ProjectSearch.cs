using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// Searching a project's files as an editor's Search view does: a query with match case, whole word and regex, the hits grouped by
/// file, and a line per hit with the text it was found in. The assistant's lookup (`CodebaseLookup`) scans the files the same way.
///
/// Offsets and lengths are in UTF-16 units, as the editor page counts them.
public static class ProjectSearch
{
    public sealed record Options(bool MatchCase = false, bool WholeWord = false, bool Regex = false)
    {
        /// The options a click on an assistant's search lookup runs its pattern with: the person's own, with regular expression on,
        /// because a lookup's pattern is one. Match case and whole word stay as they were.
        public Options ForAssistantPattern => this with { Regex = true };
    }

    /// A stretch of a preview to emphasise.
    public sealed record Span(int Start, int Length);

    /// A line with at least one hit.
    public sealed record Match(int Line, int Column, int Length, string Preview, List<Span> Spans)
    {
        /// 1-based.
        public int Line { get; set; } = Line;
        /// Where the line's first hit starts, and how long it is: what the editor selects.
        public int Column { get; set; } = Column;
        public int Length { get; set; } = Length;
        /// The line as the list shows it: its indent dropped, and cut to `PreviewLength` around the first hit.
        public string Preview { get; set; } = Preview;
        /// The hits within `Preview`.
        public List<Span> Spans { get; set; } = Spans;
    }

    /// One file's lines with hits.
    public sealed record FileMatches(string Path, List<Match> Matches, int Count)
    {
        public string Path { get; set; } = Path;
        public List<Match> Matches { get; set; } = Matches;
        /// Every hit in the file, those past the cap too.
        public int Count { get; set; } = Count;

        public string Id => Path;
        /// "Clinic.java".
        public string Name => Path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? Path;
        /// "src/main/java", or "" for a file at the top.
        public string Folder => string.Join("/", Path.Split('/', StringSplitOptions.RemoveEmptyEntries).SkipLast(1));
    }

    public sealed record Results
    {
        public List<FileMatches> Files { get; set; } = [];
        /// Every hit, those past the cap too.
        public int Total { get; set; }
        /// Every file with a hit, those past the cap too.
        public int FileCount { get; set; }
        /// More lines had hits than are listed.
        public bool Capped { get; set; }
        /// Why nothing could be searched: a pattern that isn't a regular expression.
        public string? Problem { get; set; }

        /// "12 results in 3 files", "No results", or the problem.
        public string Summary
        {
            get
            {
                if (Problem is { } problem) return problem;
                if (Total == 0) return "No results";
                return $"{Total} {(Total == 1 ? "result" : "results")} in {FileCount} {(FileCount == 1 ? "file" : "files")}";
            }
        }

        /// "3 usages in 2 files" or "No usages", for Find usages' list.
        public string UsageSummary => Total == 0 ? "No usages" : $"{Total} {(Total == 1 ? "usage" : "usages")} in {FileCount} {(FileCount == 1 ? "file" : "files")}";

        /// The line under the summary when the list was cut: what was kept, and what to do.
        public string? CappedNote => Capped ? $"Only the first {MaxLines} lines are listed. Narrow the search to see the rest." : null;
    }

    /// The most lines listed.
    public const int MaxLines = 500;
    /// The longest preview, and how much of the line before the first hit it keeps when it has to cut.
    public const int PreviewLength = 200;
    internal const int PreviewLead = 10;

    /// The regular expression a query and its options stand for; null for an empty query or a pattern that isn't one.
    public static Regex? Expression(string query, Options options, double budget = Budget)
    {
        if (query.Length == 0) return null;
        var pattern = options.Regex ? query : System.Text.RegularExpressions.Regex.Escape(query);
        if (options.WholeWord) pattern = "(?<!\\w)(?:" + pattern + ")(?!\\w)";
        var flags = RegexOptions.CultureInvariant | (options.MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase);
        try { return new Regex(pattern, flags, TimeSpan.FromSeconds(budget)); }
        catch (ArgumentException) { return null; }
    }

    /// How long a search may take before it stops: a pattern that backtracks without end would otherwise never finish.
    public const double Budget = 2;
    internal const string TooLong = "The search took too long";

    /// Searches `files` (path to text) for `query`. The files come in path order, and a line is listed once with every hit in it. A hit of no
    /// length (`^$`) is no hit here. It stops, saying so, when one match takes longer than `budget` seconds.
    public static Results Run(string query, Options? options, Dictionary<string, string> files, int limit = MaxLines, double budget = Budget)
    {
        if (query.Length == 0) return new Results();
        if (Expression(query, options ?? new Options(), budget) is not { } regex) return new Results { Problem = "Not a valid regular expression" };
        var results = new Results();
        var lines = 0;
        FileMatches? current = null;
        try
        {
            Scan(regex, files, _ => true, (path, index, text, found) =>
            {
                var ranges = found.Where(r => r.Length > 0).ToList();
                if (ranges.Count == 0) return;
                if (current?.Path != path)
                {
                    if (current is { Matches.Count: > 0 }) results.Files.Add(current);
                    current = new FileMatches(path, [], 0);
                    results.FileCount += 1;
                }
                current.Count += ranges.Count;
                results.Total += ranges.Count;
                if (lines < limit)
                {
                    current.Matches.Add(Listing(index + 1, text, ranges));
                    lines += 1;
                }
                else results.Capped = true;
            });
        }
        catch (RegexMatchTimeoutException)
        {
            return new Results { Problem = TooLong };
        }
        if (current is { Matches.Count: > 0 }) results.Files.Add(current);
        return results;
    }

    /// Every line of `files` that `regex` matches at all, file by file in path order: its path, its 0-based index, its text and the
    /// matches in it (UTF-16 ranges, an empty one for a match of no length, as `^$` makes). The lookup counts such a line; the Search view
    /// skips the empty ranges. A match that runs past the regex's timeout throws `RegexMatchTimeoutException`.
    internal static void Scan(Regex regex, Dictionary<string, string> files, Func<string, bool> include, Action<string, int, string, List<(int Location, int Length)>> visit)
    {
        foreach (var path in files.Keys.OrderBy(k => k, StringComparer.Ordinal))
        {
            if (!include(path)) continue;
            var lines = CodebaseLookup.Lines(files[path]);
            for (var index = 0; index < lines.Count; index++)
            {
                var text = lines[index];
                var ranges = regex.Matches(text).Select(m => (m.Index, m.Length)).ToList();
                if (ranges.Count > 0) visit(path, index, text, ranges);
            }
        }
    }

    /// A use of a name the editor page found for Find usages: its file, its 1-based line, where it starts in the line and how long it is
    /// (UTF-16 units), and the line's text as the page has it now.
    public sealed record Usage(string Path, int Line, int Column, int Length, string Text);

    /// The Search view's list for Find usages: the uses grouped by file in path order, a line listed once with every use in it, cut at
    /// `limit` lines as a search is.
    public static Results Usages(List<Usage> found, int limit = MaxLines)
    {
        var results = new Results();
        var lines = 0;
        var byPath = found.Where(u => u.Length > 0).GroupBy(u => u.Path).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var path in byPath.Keys.OrderBy(k => k, StringComparer.Ordinal))
        {
            var uses = byPath[path];
            var file = new FileMatches(path, [], uses.Count);
            foreach (var onLine in uses.GroupBy(u => u.Line).OrderBy(g => g.Key).Select(g => g.OrderBy(u => u.Column).ToList()))
            {
                if (lines >= limit) { results.Capped = true; break; }
                var ranges = onLine.Select(u => (u.Column, u.Length)).ToList();
                file.Matches.Add(Listing(onLine[0].Line, onLine[0].Text, ranges));
                lines += 1;
            }
            results.Total += uses.Count;
            results.FileCount += 1;
            if (file.Matches.Count > 0) results.Files.Add(file);
        }
        return results;
    }

    /// A line's listing: the indent dropped, cut around the first hit when it is long, and the hits moved to match.
    internal static Match Listing(int line, string text, List<(int Location, int Length)> ranges)
    {
        var start = 0;
        while (start < text.Length && (text[start] == ' ' || text[start] == '\t')) start += 1;
        var first = ranges[0];
        var prefix = "";
        if (first.Location - start > PreviewLead * 2)
        {
            start = first.Location - PreviewLead;
            prefix = "…";
        }
        start = Math.Min(start, first.Location);
        if (start > 0 && start < text.Length && char.IsLowSurrogate(text[start])) start -= 1;
        var end = Math.Min(text.Length, start + PreviewLength);
        var suffix = "";
        if (end < text.Length)
        {
            if (char.IsLowSurrogate(text[end])) end -= 1;
            suffix = "…";
        }
        var shift = prefix.Length - start;
        var spans = new List<Span>();
        foreach (var range in ranges)
        {
            int from = Math.Max(range.Location, start), to = Math.Min(range.Location + range.Length, end);
            if (to > from) spans.Add(new Span(from + shift, to - from));
        }
        var preview = prefix + text[start..end] + suffix;
        return new Match(line, first.Location, first.Length, preview, spans);
    }
}

/// Go to file: a project's paths ranked against a few typed letters, as an editor's quick open ranks them. The letters are found in
/// order, the file's own name first, and runs, word starts and an early first letter score higher.
public static class QuickOpen
{
    /// The most paths listed.
    public const int MaxResults = 50;

    /// `paths` ranked for `query`. An empty query keeps the order given (the caller puts the open files first).
    public static List<string> Rank(string query, List<string> paths, int limit = MaxResults)
    {
        var wanted = new string(query.Where(c => !char.IsWhiteSpace(c)).ToArray());
        if (wanted.Length == 0) return [.. paths.Take(limit)];
        return [.. paths
            .Select(path => (Path: path, Score: Score(wanted, path)))
            .Where(p => p.Score is not null)
            .OrderByDescending(p => p.Score)
            // Ties go to the shorter name, then the shorter path: `Booking.java` before `BookingTest.java`.
            .ThenBy(p => (p.Path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? p.Path).Length)
            .ThenBy(p => p.Path.Length)
            .ThenBy(p => p.Path, StringComparer.Ordinal)
            .Take(limit)
            .Select(p => p.Path)];
    }

    /// How well `query` fits `path`; null when its letters aren't all in it, in order. A query with a `/` is matched on the whole
    /// path; otherwise the name is tried first and wins by a wide margin.
    internal static int? Score(string query, string path)
    {
        var name = path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? path;
        if (!query.Contains('/') && Fit(query, name) is { } inName)
        {
            var score = 1000 + inName;
            string lowerName = name.ToLowerInvariant(), lowerQuery = query.ToLowerInvariant();
            var stem = lowerName.Split('.', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? lowerName;
            if (stem == lowerQuery || lowerName == lowerQuery) score += 100;
            else if (lowerName.StartsWith(lowerQuery, StringComparison.Ordinal)) score += 50;
            return score;
        }
        return Fit(query, path);
    }

    /// The letters of `query` found in order in `text`, case aside, each placed as early as it can be; null when one is missing.
    internal static int? Fit(string query, string text)
    {
        var letters = query.ToLowerInvariant();
        var lower = text.ToLowerInvariant();
        if (lower.Length != text.Length) return null;
        var score = 0;
        var at = 0;
        var previous = -2;
        foreach (var letter in letters)
        {
            var found = lower.IndexOf(letter, at);
            if (found < 0) return null;
            score += 1;
            if (found == previous + 1) score += 5;
            if (IsWordStart(found, text)) score += 8;
            if (found == 0) score += 10;
            previous = found;
            at = found + 1;
        }
        return score;
    }

    /// The first letter, one after a separator, or a capital after a small letter (`Booking` in `ClinicBooking`).
    internal static bool IsWordStart(int index, string text)
    {
        if (index == 0) return true;
        char before = text[index - 1], here = text[index];
        if ("/._- ".Contains(before)) return true;
        return before is >= 'a' and <= 'z' && here is >= 'A' and <= 'Z';
    }
}
