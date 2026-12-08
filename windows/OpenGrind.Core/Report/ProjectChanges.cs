namespace OpenGrind.Core;

/// Two texts compared line by line: the lines both keep, and those only the new one has or only the old one had. The longest common
/// run of lines decides which is which, so a moved block shows as removed and added, as in any diff.
public static class LineDiff
{
    public enum KindType { Same, Added, Removed }

    public sealed record Line
    {
        public KindType Kind { get; set; }
        public string Text { get; set; }
        /// Its number in the old text (same, removed) and in the new one (same, added), from 1.
        public int? Old { get; set; }
        public int? New { get; set; }
        /// An added line that matches a line pasted from the assistant's reply into this file (`ProjectChanges`).
        public bool FromAssistant { get; set; }

        public Line(KindType kind, string text, int? old, int? @new, bool fromAssistant = false)
        {
            Kind = kind; Text = text; Old = old; New = @new; FromAssistant = fromAssistant;
        }
    }

    /// A text's lines, with `\r\n` read as `\n` and the empty lines at its end left out: a file saved with or without a last newline
    /// is the same file.
    public static List<string> Split(string text)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        while (lines.Count > 0 && SwiftSubstrings.TrimmingWhitespaces(lines[^1]).Length == 0) lines.RemoveAt(lines.Count - 1);
        return lines;
    }

    /// Above this many cells the middle of two long texts isn't matched line by line: it shows as removed, then added.
    internal const int Largest = 4_000_000;

    public static List<Line> Lines(string old, string @new) => Lines(Split(old), Split(@new));

    public static List<Line> Lines(List<string> a, List<string> b) => Diff(a, b).Lines;

    /// The lines, and whether they were matched line by line: false when the part between the common start and end was too big to
    /// match (`Largest`), so it is shown as all removed, then all added.
    public static (List<Line> Lines, bool Matched) Diff(List<string> a, List<string> b)
    {
        // The lines both start and end with need no table.
        var head = 0;
        while (head < a.Count && head < b.Count && a[head] == b[head]) head += 1;
        var tail = 0;
        while (tail < a.Count - head && tail < b.Count - head && a[a.Count - 1 - tail] == b[b.Count - 1 - tail]) tail += 1;
        var @out = Enumerable.Range(0, head).Select(i => new Line(KindType.Same, a[i], i + 1, i + 1)).ToList();
        var midA = a.GetRange(head, a.Count - tail - head);
        var midB = b.GetRange(head, b.Count - tail - head);
        var matched = (long)midA.Count * midB.Count <= Largest;
        @out.AddRange(Middle(midA, midB, offsetA: head, offsetB: head));
        for (var k = 0; k < tail; k++)
        {
            var i = a.Count - tail + k;
            var j = b.Count - tail + k;
            @out.Add(new Line(KindType.Same, a[i], i + 1, j + 1));
        }
        return (@out, matched);
    }

    private static List<Line> Middle(List<string> a, List<string> b, int offsetA, int offsetB)
    {
        int n = a.Count, m = b.Count;
        if (!(n > 0 && m > 0 && (long)n * m <= Largest))
        {
            return a.Select((text, i) => new Line(KindType.Removed, text, offsetA + i + 1, null))
                .Concat(b.Select((text, j) => new Line(KindType.Added, text, null, offsetB + j + 1))).ToList();
        }
        // lcs[i][j]: the longest common run of a[i...] and b[j...].
        var lcs = new int[(n + 1) * (m + 1)];
        int At(int i, int j) => i * (m + 1) + j;
        for (var i = n - 1; i >= 0; i--)
        {
            for (var j = m - 1; j >= 0; j--)
            {
                lcs[At(i, j)] = a[i] == b[j] ? lcs[At(i + 1, j + 1)] + 1 : Math.Max(lcs[At(i + 1, j)], lcs[At(i, j + 1)]);
            }
        }
        var @out = new List<Line>();
        int x = 0, y = 0;
        while (x < n || y < m)
        {
            if (x < n && y < m && a[x] == b[y])
            {
                @out.Add(new Line(KindType.Same, a[x], offsetA + x + 1, offsetB + y + 1)); x += 1; y += 1;
            }
            else if (x < n && (y == m || lcs[At(x + 1, y)] >= lcs[At(x, y + 1)]))
            {
                // On a tie the removed line goes first, so a replaced line reads old, then new.
                @out.Add(new Line(KindType.Removed, a[x], offsetA + x + 1, null)); x += 1;
            }
            else
            {
                @out.Add(new Line(KindType.Added, b[y], null, offsetB + y + 1)); y += 1;
            }
        }
        return @out;
    }
}

/// What a session changed in a project of several files: each file that differs from the start, with its lines added and removed, and
/// how many files were left as they were. For a Codebase attempt, the added lines that match what was pasted from the
/// assistant's replies into that file are marked, so the page can tint them.
public sealed record ProjectChanges
{
    public sealed record File
    {
        public enum StatusType { Added, Removed, Changed }

        public string Path { get; set; }
        public StatusType Status { get; set; }
        public int Added { get; set; }
        public int Removed { get; set; }
        /// Added lines matching a paste from the assistant into this file.
        public int FromAssistant { get; set; }
        public List<LineDiff.Line> Lines { get; set; }
        /// False when the file was too large to compare line by line: its lines show as all removed and all added, which says nothing
        /// about what changed, so its counts stay out of the totals.
        public bool Compared { get; set; } = true;
        public string Id => Path;

        public File(string path, StatusType status, int added, int removed, int fromAssistant, List<LineDiff.Line> lines, bool compared = true)
        {
            Path = path; Status = status; Added = added; Removed = removed; FromAssistant = fromAssistant; Lines = lines; Compared = compared;
        }

        /// The changed lines with `context` lines around each, and how many unchanged lines each part leaves out before it.
        public List<Hunk> Hunks(int context = 3)
        {
            var changed = Enumerable.Range(0, Lines.Count).Where(i => Lines[i].Kind != LineDiff.KindType.Same).ToList();
            if (changed.Count == 0) return [];
            var ranges = new List<(int Lower, int Upper)>();
            foreach (var index in changed)
            {
                var range = (Lower: Math.Max(0, index - context), Upper: Math.Min(Lines.Count - 1, index + context));
                if (ranges.Count > 0 && range.Lower <= ranges[^1].Upper + 1)
                {
                    ranges[^1] = (ranges[^1].Lower, Math.Max(ranges[^1].Upper, range.Upper));
                }
                else
                {
                    ranges.Add(range);
                }
            }
            var @out = new List<Hunk>();
            var shownTo = 0;
            foreach (var range in ranges)
            {
                @out.Add(new Hunk(range.Lower - shownTo, Lines.GetRange(range.Lower, range.Upper - range.Lower + 1)));
                shownTo = range.Upper + 1;
            }
            if (@out.Count > 0) @out[^1].SkippedAfter = Lines.Count - shownTo;
            return @out;
        }
    }

    public sealed record Hunk
    {
        /// Unchanged lines left out before this part, and after it when it is the last.
        public int SkippedBefore { get; set; }
        public List<LineDiff.Line> Lines { get; set; }
        public int SkippedAfter { get; set; }

        public Hunk(int skippedBefore, List<LineDiff.Line> lines, int skippedAfter = 0)
        {
            SkippedBefore = skippedBefore; Lines = lines; SkippedAfter = skippedAfter;
        }
    }

    /// A paste into a file, as the work log and `codebase.json` keep it.
    public sealed record Paste
    {
        public string File { get; set; }
        public string Text { get; set; }

        public Paste(string file, string text) { File = file; Text = text; }
    }

    /// Files that differ, the entry file first, then by path.
    public List<File> Files { get; set; }
    /// Files there at the start and the end with the same text.
    public int Unchanged { get; set; }

    public int Added => Files.Where(f => f.Compared).Sum(f => f.Added);
    public int Removed => Files.Where(f => f.Compared).Sum(f => f.Removed);
    public int FromAssistant => Files.Where(f => f.Compared).Sum(f => f.FromAssistant);

    /// How a file differs from the start, null when it doesn't: what a room's file tree marks its row with.
    public File.StatusType? Status(string path) => Files.FirstOrDefault(f => f.Path == path)?.Status;

    /// A folder holds a file that differs, a removed one included, at any depth: the tree marks its row with a dot.
    public bool Touches(string folder) => Files.Any(f => f.Path.StartsWith(folder + "/", StringComparison.Ordinal));

    /// `start` and `end` map paths to texts. `pastes` are the assistant's code pasted into files, in the order pasted.
    public ProjectChanges(Dictionary<string, string> start, Dictionary<string, string> end, string? entry = null, List<Paste>? pastes = null)
    {
        pastes ??= [];
        var files = new List<File>();
        var unchanged = 0;
        foreach (var path in start.Keys.Union(end.Keys))
        {
            var before = start.TryGetValue(path, out var startText) ? LineDiff.Split(startText) : null;
            var after = end.TryGetValue(path, out var endText) ? LineDiff.Split(endText) : null;
            if (before is not null && after is not null && before.SequenceEqual(after)) { unchanged += 1; continue; }
            var (lines, matched) = LineDiff.Diff(before ?? [], after ?? []);
            var fromAssistant = MarkPasted(lines, pastes.Where(p => p.File == path).ToList());
            var status = before is null ? File.StatusType.Added : after is null ? File.StatusType.Removed : File.StatusType.Changed;
            files.Add(new File(
                path, status, lines.Count(l => l.Kind == LineDiff.KindType.Added), lines.Count(l => l.Kind == LineDiff.KindType.Removed),
                fromAssistant, lines, compared: matched));
        }
        Files = files.OrderBy(f => f.Path == entry ? 0 : 1).ThenBy(f => f.Path, StringComparer.Ordinal).ToList();
        Unchanged = unchanged;
    }

    /// What an attempt changed, from what its folder kept: `start/` (else, for a Codebase attempt saved before it was kept, the
    /// question's start in its language), and the end as `codebase.json` has it (else `project/`). Only pastes that matched one of the
    /// assistant's replies are counted as its code. Null when either side isn't known.
    public static ProjectChanges? Attempt(
        Dictionary<string, string>? start, Dictionary<string, string>? project, CodebaseAttempt? codebase, Dictionary<string, string>? questionStart)
    {
        var end = codebase?.Project.Files ?? project;
        var begin = start ?? (codebase is null ? null : questionStart);
        if (end is null || begin is null) return null;
        var pastes = new List<Paste>();
        foreach (var line in codebase?.Log ?? [])
        {
            if (line.Action is CodebaseAction.Paste { Reply: not null } paste && codebase?.Pasted is { } pasted && pasted.TryGetValue(line.Id, out var text))
            {
                pastes.Add(new Paste(paste.File, text));
            }
        }
        return new ProjectChanges(begin, end, codebase?.Project.Entry, pastes);
    }

    /// Marks the added lines that match, trimmed, a pasted line with code on it; each pasted line marks one added line at most.
    /// Returns how many were marked.
    internal static int MarkPasted(List<LineDiff.Line> lines, List<Paste> pastes)
    {
        var left = new Dictionary<string, int>();
        foreach (var paste in pastes)
        {
            foreach (var line in CodeLines(paste.Text)) left[line] = left.GetValueOrDefault(line) + 1;
        }
        if (left.Count == 0) return 0;
        var marked = 0;
        for (var i = 0; i < lines.Count; i++)
        {
            if (lines[i].Kind != LineDiff.KindType.Added) continue;
            var key = SwiftSubstrings.TrimmingWhitespaces(lines[i].Text);
            if (!left.TryGetValue(key, out var n) || n <= 0) continue;
            left[key] = n - 1;
            lines[i] = lines[i] with { FromAssistant = true };
            marked += 1;
        }
        return marked;
    }

    /// Lines with code on them, trimmed: a blank line or a lone bracket matches anything, so it never counts.
    internal static List<string> CodeLines(string text) =>
        LineDiff.Split(text).Select(SwiftSubstrings.TrimmingWhitespaces)
            .Where(l => Characters.Of(l).Any(c => Characters.IsLetter(c) || Characters.IsNumber(c))).ToList();
}
