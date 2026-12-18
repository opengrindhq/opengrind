using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// A design question written as a story, as the solution reader shows it: the question, then a page for every section after it
/// (what we build, the numbers, each step, the final design, the interview, the recap, the deep dives), in one column; each step
/// ends with the growing map at its stage. The page is the chapter's inert page; `story.js` (shared/web/story) is ours, run by the
/// reader after the page loads: it draws each step's map, holds a step's answer back under Think first, and steps staged pictures.
public static partial class SystemDesignStoryPage
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// A Build question's code: the language its blocks are read in (one of `BuildChapter.CodeLanguages`), and the reference project,
    /// the last page, its entry file first.
    public sealed record Code(string Language, Dictionary<string, string> Reference, string? Entry = null);

    /// The sections read as pages after the question, in order. The deep dives' own heading is a heading in the list, not a page.
    public static List<SystemDesignStory.Section> Sections(SystemDesignStory story) =>
        [.. story.Sections.Where(s => s.Kind != SystemDesignStory.Section.KindType.Question && s.Kind != SystemDesignStory.Section.KindType.GoDeeper)];

    [GeneratedRegex(@"^Step\s+\d+\s*:\s*")]
    private static partial Regex StepPrefix();

    [GeneratedRegex("<li data-step=\"([^\"]+)\">(.*?)</li>", RegexOptions.Singleline)]
    private static partial Regex CheckItem();

    /// A step's title without its "Step N:", which the reader shows apart.
    public static string ShortTitle(SystemDesignStory.Section section)
    {
        if (section.Kind != SystemDesignStory.Section.KindType.Step) return section.Title;
        var match = StepPrefix().Match(section.Title);
        return match.Success ? section.Title[match.Length..] : section.Title;
    }

    /// What a page says it is, over its title: "Step 3 of 10", "Before the design".
    public static string Eyebrow(SystemDesignStory.Section section, int steps) => section.Kind switch
    {
        SystemDesignStory.Section.KindType.Question => "The question",
        SystemDesignStory.Section.KindType.Step => $"Step {section.Number ?? 0} of {steps}",
        SystemDesignStory.Section.KindType.Scope or SystemDesignStory.Section.KindType.Numbers => "Before the design",
        SystemDesignStory.Section.KindType.Final => "The design, whole",
        SystemDesignStory.Section.KindType.Interview or SystemDesignStory.Section.KindType.Recap => "After the design",
        _ => "Go deeper · optional",
    };

    /// The reader's steps: the question (0), then a page per section, numbered on. A step's badge is its own number; any other
    /// section's is a dot. The first deep dive starts "Go deeper".
    public static List<ChapterStep> Steps(SystemDesignStory story, Code? code = null)
    {
        var pages = Sections(story);
        var count = story.Steps.Count;
        var firstDeeper = pages.FindIndex(s => s.Kind == SystemDesignStory.Section.KindType.Deeper);
        List<ChapterStep> steps = [new ChapterStep(0, "The question", "The question")];
        steps.AddRange(pages.Select((section, index) =>
        {
            var title = ShortTitle(section);
            return new ChapterStep(index + 1, title, $"{Eyebrow(section, count)} · {title}",
                Badge: section.Kind == SystemDesignStory.Section.KindType.Step ? (section.Number ?? 0).ToString(Invariant) : "",
                Heading: index == firstDeeper ? "Go deeper" : null);
        }));
        if (HasReference(code)) steps.Add(new ChapterStep(pages.Count + 1, "Reference code", "Reference code", Badge: ""));
        return steps;
    }

    private static bool HasReference(Code? code) => code is { Reference.Count: > 0 };

    /// The page of each section, by its id: where the reader opens to show one (a practice checkpoint's step).
    public static Dictionary<string, int> PageNumbers(SystemDesignStory story)
    {
        var pages = new Dictionary<string, int>();
        foreach (var (section, index) in Sections(story).Select((s, i) => (s, i))) pages.TryAdd(section.Id, index + 1);
        return pages;
    }

    /// The map's stage drawn at a section's end, as an index into its stages (-1: none), and
    /// whether the section adds that stage. A step shows its own stage or the latest before it; the final design and everything after
    /// it, the whole map.
    public static (int Index, bool Owns) Stage(SystemDesignStory.Section section, SystemDesignStory story)
    {
        var stages = story.Map?.Stages ?? [];
        switch (section.Kind)
        {
            case SystemDesignStory.Section.KindType.Step:
            {
                var index = section.Map is { } map ? stages.IndexOf(map) : -1;
                return (index, index >= 0 && section.Map == section.Id);
            }
            case SystemDesignStory.Section.KindType.Final:
            {
                var index = section.Map is { } map ? stages.IndexOf(map) : -1;
                return (index >= 0 ? index : stages.Count - 1, false);
            }
            case SystemDesignStory.Section.KindType.Interview or SystemDesignStory.Section.KindType.Recap or SystemDesignStory.Section.KindType.Deeper:
                return (stages.Count - 1, false);
            default:
                return (-1, false);
        }
    }

    /// The section kind as the page names it.
    public static string KindName(SystemDesignStory.Section.KindType kind) => kind switch
    {
        SystemDesignStory.Section.KindType.GoDeeper => "go-deeper",
        _ => kind.ToString().ToLowerInvariant(),
    };

#if !OG_PURE
    /// One page (null: every page after the question, one under another). `thinking` holds each step's answer
    /// back until it is asked for; `still` moves nothing. `code` is a Build question's.
    public static string Page(SystemDesignStory story, string title, string statement, int? page, bool thinking, bool still, Code? code = null)
    {
        var pages = Sections(story);
        var count = story.Steps.Count;
        string body;
        if (page == 0)
        {
            var own = story.Sections.FirstOrDefault(s => s.Kind == SystemDesignStory.Section.KindType.Question);
            body = "<section class=\"page\" data-kind=\"question\" data-stage=\"-1\"><p class=\"eyebrow\">The question</p>"
                + $"<h2>{MarkdownHTML.Escape(title)}</h2>"
                + (own?.Html ?? $"<div class=\"statement\">{MarkdownHTML.Render(statement)}</div>") + "</section>";
        }
        else
        {
            var shown = page is { } at ? (at - 1 >= 0 && at - 1 < pages.Count ? [pages[at - 1]] : []) : pages;
            body = string.Concat(shown.Select(s => Section(story, s, count)));
            if (code is not null && HasReference(code) && (page is null || page == pages.Count + 1)) body += ReferencePage(story, code);
        }
        if (code is not null) body = BuildChapterPage.WrapCode(BuildChapterPage.ColourCode(body, code.Language));
        List<string> classes = ["story", "wide"];
        if (thinking) classes.Add("thinking");
        if (still) classes.Add("still");
        return $"""
            <!doctype html>
            <html lang="en"><head><meta charset="utf-8">
            <meta http-equiv="Content-Security-Policy" content="{StatementHTML.ContentSecurityPolicy}">
            <meta name="color-scheme" content="light dark">
            <style>{SystemDesignChapter.Css}
            {Css}</style>{PageTheme.Slot}
            </head><body class="{string.Join(" ", classes)}"{(code is null ? "" : $" data-lang=\"{code.Language}\"")}><main id="doc"><div class="story-grid"><article>{body}</article>{Map(story)}</div></main></body></html>
            """;
    }

    /// A Build question's last page: the reference project, file by file, beside the whole design.
    private static string ReferencePage(SystemDesignStory story, Code code) =>
        $"<section class=\"page\" data-kind=\"reference\" data-id=\"reference\" data-number=\"\" data-stage=\"{((story.Map?.Stages.Count ?? 0) - 1).ToString(Invariant)}\" data-owns=\"0\">"
            + "<p class=\"eyebrow\">The whole project</p><h2>Reference code</h2>"
            + BuildChapterPage.ReferenceFiles(code.Reference, code.Entry) + "</section>";

    private static string Section(SystemDesignStory story, SystemDesignStory.Section section, int steps)
    {
        var (index, owns) = Stage(section, story);
        var html = section.Html;
        if (section.Kind == SystemDesignStory.Section.KindType.Recap)
        {
            // Each question says which step answers it.
            var number = new Dictionary<string, int>();
            foreach (var step in story.Steps) number.TryAdd(step.Id, step.Number ?? 0);
            html = CheckItem().Replace(html, match =>
            {
                var id = match.Groups[1].Value;
                var to = number.TryGetValue(id, out var n) ? $" <span class=\"to\">Step {n.ToString(Invariant)}</span>" : "";
                return $"<li data-step=\"{id}\">{match.Groups[2].Value}{to}</li>";
            });
        }
        var exit = section.Kind == SystemDesignStory.Section.KindType.Step && section.Exit is { } said
            ? $"<aside class=\"exit\"><p class=\"k\">Before you go on</p><p>{MarkdownHTML.Escape(said)}</p></aside>" : "";
        return $"<section class=\"page\" data-kind=\"{KindName(section.Kind)}\" data-id=\"{MarkdownHTML.Escape(section.Id, attribute: true)}\""
            + $" data-number=\"{(section.Number is { } k ? k.ToString(Invariant) : "")}\" data-stage=\"{index.ToString(Invariant)}\" data-owns=\"{(owns ? 1 : 0)}\">"
            + $"<p class=\"eyebrow\">{MarkdownHTML.Escape(Eyebrow(section, steps))}</p><h2>{MarkdownHTML.Escape(ShortTitle(section))}</h2>"
            + html + DesignSoFar(story, section, index, owns) + WayThrough(story, section) + exit + "</section>";
    }

    /// The end of a step: the design as it stands after it, drawn by story.js from the map at that stage, its new parts marked.
    public static string DesignSoFar(SystemDesignStory story, SystemDesignStory.Section section, int index, bool owns)
    {
        if (section.Kind != SystemDesignStory.Section.KindType.Step || index < 0 || string.IsNullOrEmpty(story.Map?.Html)) return "";
        var number = section.Number ?? 0;
        var first = story.Steps.FirstOrDefault()?.Id == section.Id;
        var title = first ? "The design so far" : $"The design after step {number.ToString(Invariant)}";
        var sub = owns && index > 0 ? "<i></i>The parts in purple are new in this step."
            : first ? "The first version that works." : "This step adds no new parts.";
        return $"<section class=\"sofar\" data-stage=\"{index.ToString(Invariant)}\" data-owns=\"{(owns && index > 0 ? 1 : 0)}\"><h4>{title}</h4><p class=\"sub\">{sub}</p>"
            + "<div class=\"sofar-fig\"></div></section>";
    }

    /// The end of "What we're building": the steps, one line each.
    public static string WayThrough(SystemDesignStory story, SystemDesignStory.Section section)
    {
        if (section.Kind != SystemDesignStory.Section.KindType.Scope || story.Steps.Count == 0) return "";
        var count = story.Steps.Count;
        var rows = string.Concat(story.Steps.Select(s => $"<li><span>{(s.Number ?? 0).ToString(Invariant)}</span>{MarkdownHTML.Escape(ShortTitle(s))}</li>"));
        return $"<section class=\"sofar way\"><h4>The way through</h4><p class=\"sub\">{count.ToString(Invariant)} {(count == 1 ? "step" : "steps")}, each adding one thing to the design.</p>"
            + $"<ol>{rows}</ol></section>";
    }

    /// The map, drawn once with every stage and kept out of sight: story.js copies it into each step's end at that step's stage.
    private static string Map(SystemDesignStory story)
    {
        var drawn = story.Map?.Html ?? "";
        return drawn.Length == 0 ? "" : $"<div class=\"story-map\" hidden>{drawn}</div>";
    }

    /// Where each page starts on the page of them all, for the reader to follow its scroll.
    public static List<PageSection> Followed(SystemDesignStory story, Code? code = null) =>
        [.. Enumerable.Range(0, Sections(story).Count + (HasReference(code) ? 1 : 0)).Select(i => new PageSection("section.page", i))];

    /// The page's stylesheet and script, one copy for both apps (shared/web/story).
    public static string Css => css ??= Resource("story.css");
    public static string Script => script ??= Resource("story.js");
    /// Expand's page: the drawing in a view that zooms and pans (shared/web/story/zoom.js).
    public static string ZoomScript => zoomScript ??= Resource("zoom.js");
    private static string? css;
    private static string? script;
    private static string? zoomScript;

    private static string Resource(string name)
    {
        try { return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Resources", "Story", name)); }
        catch (IOException) { return ""; }
        catch (UnauthorizedAccessException) { return ""; }
    }
#endif
}

#if !OG_PURE
public static class SystemDesignStoryPageExtensions
{
    extension(SystemDesignQuestion question)
    {
        /// What the solution reader reads: the story, where the question is written as one, else its chapter. Null with neither.
        public PageSolution.Kind? SolutionKind =>
            question.Story is { Sections.Count: > 0 } story ? new PageSolution.Kind.Story(story, question)
            : question.Chapter is { } chapter ? new PageSolution.Kind.SystemDesign(chapter, question)
            : null;
    }
}
#endif
