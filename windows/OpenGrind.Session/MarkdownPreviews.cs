namespace OpenGrind.Session;

/// Which Markdown files of a room's project the editor shows as formatted reading text rather than their source. Kept per room:
/// every Markdown file the project opens with starts as reading text (an app task's README is its API contract, read first), a
/// file made in the room starts as source, and a file's choice holds until the candidate switches it or a line in it is asked for.
public sealed class MarkdownPreviews
{
    private readonly HashSet<string> shown;

    /// The project as it opens: its Markdown files read as text.
    public MarkdownPreviews(IEnumerable<string> paths) => shown = paths.Where(IsMarkdown).ToHashSet(StringComparer.Ordinal);

    public MarkdownPreviews() => shown = new HashSet<string>(StringComparer.Ordinal);

    /// The files shown as reading text.
    public IReadOnlySet<string> Shown => shown;

    /// A file the editor can show as reading text: `.md` or `.markdown`, in any case.
    public static bool IsMarkdown(string path)
    {
        var name = path.Split('/').Last();
        var dot = name.LastIndexOf('.');
        if (dot <= 0) return false;
        var ext = name[(dot + 1)..].ToLowerInvariant();
        return ext is "md" or "markdown";
    }

    public bool IsShown(string path) => shown.Contains(path);

    /// The tab row's switch: reading text and source in turn. A file that isn't Markdown stays source. Returns whether it reads as
    /// text now.
    public bool Toggle(string path)
    {
        if (!IsMarkdown(path)) return false;
        if (!shown.Remove(path)) shown.Add(path);
        return shown.Contains(path);
    }

    /// A line in the file is about to be shown or selected (an error, a Search view hit, a citation, Find), which only its source
    /// can do. Returns whether it was reading text.
    public bool ShowSource(string path) => shown.Remove(path);

    /// The choice follows a renamed file while it is still Markdown.
    public void Renamed(string from, string to)
    {
        if (!shown.Remove(from) || !IsMarkdown(to)) return;
        shown.Add(to);
    }

    public void Removed(string path) => shown.Remove(path);
}
