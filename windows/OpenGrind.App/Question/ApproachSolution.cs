using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// An approach as a solution page shows it, from the catalog or from a dossier.
public sealed record ShownApproach(string Id, string Name, string Idea, string Time, string Space, bool Optimal, string? KeyInsight,
    Dictionary<string, string> Code, List<string>? CommonBugs = null)
{
    /// Language (`python`, `cpp`, `java`, `javascript`, `sql`) to source.
    public Dictionary<string, string> Code { get; set; } = Code;
    public List<string> CommonBugs { get; set; } = CommonBugs ?? [];
}

/// A DSA or SQL solution: its approaches from the first idea to the best, the editorial written about them, and the ideas that look right
/// but fail.
public sealed record ApproachSolution
{
    public sealed record WrongIdea(string Idea, string WhyWrong);

    public List<ShownApproach> Approaches { get; set; }
    public string? Editorial { get; set; }
    public List<WrongIdea> WrongIdeas { get; set; }

    public bool IsEmpty => Approaches.Count == 0 && Editorial is null;

    public ApproachSolution(List<ShownApproach> approaches, string? editorial = null, List<WrongIdea>? wrongIdeas = null)
    {
        Approaches = approaches;
        Editorial = editorial;
        WrongIdeas = wrongIdeas ?? [];
    }

    /// The published solution, or a dossier's own ladder with its Python.
    public ApproachSolution(CatalogQuestion? question, ProblemDossier? dossier)
    {
        var text = question?.Editorial?.Trim();
        Editorial = text is { Length: > 0 } ? text : null;
        if (question?.Solutions?.Approaches is { Count: > 0 } published)
        {
            Approaches = [.. published.Select(a => new ShownApproach(a.Id, a.Name, a.Idea, a.Time ?? "", a.Space ?? "", a.Optimal, a.KeyInsight, a.Code, a.CommonBugs ?? []))];
            WrongIdeas = [.. (question.Solutions.WrongApproaches ?? []).Select(w => new WrongIdea(w.Idea, w.WhyWrong))];
        }
        else
        {
            Approaches = [.. (dossier?.SolutionLadder ?? []).Select(step => new ShownApproach(
                step.Id, step.Name, step.Idea, step.TimeComplexity, step.SpaceComplexity, step.Optimal, step.KeyInsight.Length == 0 ? null : step.KeyInsight,
                step.ReferencePython is { } code ? new Dictionary<string, string> { [dossier?.Sql is null ? "python" : "sql"] = code } : [], step.CommonBugs))];
            WrongIdeas = [.. (dossier?.WrongApproaches ?? []).Select(w => new WrongIdea(w.Idea, w.WhyWrong))];
        }
    }

    public static readonly string[] LanguageOrder = ["python", "cpp", "java", "javascript"];

    /// An approach's languages, in the usual order.
    public static List<string> Languages(ShownApproach approach) =>
        [.. LanguageOrder.Where(approach.Code.ContainsKey), .. approach.Code.Keys.Where(k => !LanguageOrder.Contains(k)).Order(StringComparer.Ordinal)];

    public static string Title(string language) => language switch
    {
        "python" => "Python",
        "cpp" => "C++",
        "java" => "Java",
        "javascript" => "JavaScript",
        "sql" => "SQL",
        _ => language,
    };

    /// The editorial cut at its `##` headings. When it has one part per approach, as nearly all do, each part is read with its approach and
    /// `lead` is what comes before the first heading. Otherwise `parts` is null and the editorial is read whole, before the approaches.
    public static (string? Lead, List<string>? Parts) Split(string? editorial, int count)
    {
        if (editorial is null) return (null, null);
        var lead = new List<string>();
        var parts = new List<List<string>>();
        var inFence = false;
        foreach (var line in editorial.Split('\n'))
        {
            if (line.StartsWith("```", StringComparison.Ordinal)) inFence = !inFence;
            if (!inFence && line.StartsWith("## ", StringComparison.Ordinal)) parts.Add([]);
            else if (parts.Count == 0) lead.Add(line);
            else parts[^1].Add(line);
        }
        if (count <= 0 || parts.Count != count) return (editorial, null);
        var leadText = string.Join("\n", lead).Trim();
        return (leadText.Length == 0 ? null : leadText, [.. parts.Select(p => string.Join("\n", p).Trim())]);
    }
}

/// The solution as one page in the chapter's look: each approach once, with its part of the editorial, its cost, its key insight and its
/// code; then the common mistakes. The code's language is switched in the page by our script, so the page doesn't load again and keeps
/// its place.
public static class ApproachPage
{
    public static string Html(ApproachSolution solution, string language)
    {
        var count = solution.Approaches.Count;
        var (lead, parts) = ApproachSolution.Split(solution.Editorial, count);
        var body = new StringBuilder();
        if (lead is not null) body.Append($"<div class=\"walk\">{MarkdownHTML.Render(lead)}</div>");
        for (var index = 0; index < count; index++) body.Append(Section(solution.Approaches[index], index, count, parts?[index], language));
        body.Append(Mistakes(solution));
        return SystemDesignChapter.Page(body.ToString(), article: "approaches");
    }

    private static string Section(ShownApproach approach, int index, int count, string? prose, string language)
    {
        var out_ = new StringBuilder("<section class=\"approach\">");
        if (count > 1) out_.Append($"<p class=\"eyebrow\">Approach {index + 1} of {count}</p>");
        out_.Append($"<h2>{MarkdownHTML.Escape(approach.Name)}{(approach.Optimal ? " <span class=\"best\">Optimal</span>" : "")}</h2>");
        var cost = new[] { approach.Time.Length == 0 ? null : $"{MarkdownHTML.Escape(approach.Time)} time", approach.Space.Length == 0 ? null : $"{MarkdownHTML.Escape(approach.Space)} space" }
            .OfType<string>().ToList();
        if (cost.Count > 0) out_.Append($"<p class=\"cost\">{string.Join(" · ", cost)}</p>");
        out_.Append(prose is { Length: > 0 } ? MarkdownHTML.Render(prose) : MarkdownHTML.Render(approach.Idea));
        if (approach.KeyInsight is { Length: > 0 } insight) out_.Append($"<div class=\"insight\"><b>Key insight</b>{MarkdownHTML.Render(insight)}</div>");
        out_.Append(Code(approach, language));
        return out_.Append("</section>").ToString();
    }

    private static string Code(ShownApproach approach, string language)
    {
        var languages = ApproachSolution.Languages(approach);
        var shown = languages.Contains(language) ? language : languages.FirstOrDefault();
        if (shown is null) return "";
        string head;
        if (languages.Count > 1)
        {
            head = "<span class=\"langs\">" + string.Concat(languages.Select(l =>
                $"<button data-lang=\"{l}\"{(l == shown ? " class=\"on\"" : "")}>{ApproachSolution.Title(l)}</button>")) + "</span>";
        }
        else
        {
            head = $"<span class=\"one\">{ApproachSolution.Title(shown)}</span>";
        }
        // Many approaches are written in Python alone: say so, rather than pass Python off as the reader's language.
        var lacks = shown != language && ApproachSolution.LanguageOrder.Contains(language) && ApproachSolution.LanguageOrder.Contains(shown);
        head += $"<span class=\"lacks\"{(lacks ? "" : " hidden")}>{(lacks ? LacksNote(language, shown) : "")}</span>";
        var blocks = string.Concat(languages.Select(l =>
        {
            var source = (approach.Code.GetValueOrDefault(l) ?? "").Trim('\n', '\r');
            return $"<pre class=\"sol{(l == shown ? " on" : "")}\" data-lang=\"{l}\"><code>{BuildChapterPage.WrapLines(CodeColours.Html(source, l))}</code></pre>";
        }));
        return $"<div class=\"codeblock\" aria-label=\"{MarkdownHTML.Escape(approach.Name, attribute: true)} code\"><div class=\"codehead\">{head}<button class=\"copy\">Copy</button></div>{blocks}</div>";
    }

    /// "No Java version; shown in Python". The page's script writes the same words when the reader picks a language there.
    public static string LacksNote(string language, string shown) =>
        $"No {ApproachSolution.Title(language)} version; shown in {ApproachSolution.Title(shown)}";

    private static string Mistakes(ApproachSolution solution)
    {
        var best = solution.Approaches.Where(a => a.Optimal).ToList();
        var bugs = new List<string>();
        foreach (var bug in (best.Count == 0 ? solution.Approaches.TakeLast(1) : best).SelectMany(a => a.CommonBugs))
        {
            if (!bugs.Contains(bug)) bugs.Add(bug);
        }
        if (solution.WrongIdeas.Count == 0 && bugs.Count == 0) return "";
        var out_ = new StringBuilder("<section class=\"mistakes\"><h2>Common mistakes</h2>");
        if (solution.WrongIdeas.Count > 0)
        {
            out_.Append("<h3>Ideas that look right but fail</h3><ul class=\"wrong\">");
            out_.Append(string.Concat(solution.WrongIdeas.Select(w => $"<li>{MarkdownHTML.Render(w.Idea)}<div class=\"why\">{MarkdownHTML.Render(w.WhyWrong)}</div></li>")));
            out_.Append("</ul>");
        }
        if (bugs.Count > 0)
        {
            out_.Append("<h3>Bugs to watch for</h3><ul class=\"bugs\">");
            out_.Append(string.Concat(bugs.Select(b => $"<li>{MarkdownHTML.Render(b)}</li>")));
            out_.Append("</ul>");
        }
        return out_.Append("</section>").ToString();
    }

    public static readonly string Css = $$"""
        article.approaches section + section { margin-top: 52px; padding-top: 40px; }
        .approaches .walk { margin-bottom: 40px; }
        .approaches h2 { font-size: 24px; margin: 2px 0 12px; }
        .approaches .eyebrow { margin-bottom: 2px; }
        .best { display: inline-block; vertical-align: 4px; margin-left: 6px; font-size: 11.5px; font-weight: 600; letter-spacing: 0;
                line-height: 1.5; color: var(--good); background: var(--good-soft); border-radius: 5px; padding: 1px 7px; }
        .cost { font: 13px/1.5 {{WebFonts.Mono}}; color: var(--ink2); margin: -8px 0 18px; }
        .insight { background: var(--accent-soft); border-left: 3px solid var(--accent); border-radius: 0 8px 8px 0; padding: 11px 16px 12px; margin: 6px 0 22px; }
        .insight b { display: block; font-size: 12.5px; font-weight: 600; color: var(--accent); margin-bottom: 2px; }
        .insight p { margin: 0; font-size: 15px; }
        .codeblock { border: 1px solid var(--rule); border-radius: 9px; background: var(--plate); margin: 0 0 12px; overflow: hidden; }
        .codehead { display: flex; align-items: center; gap: 2px; padding: 5px 6px 5px 8px; border-bottom: 1px solid var(--rule); }
        .codehead button { font: 500 12px/1.4 {{WebFonts.Ui}}; color: var(--ink2); background: none;
                           border: 1px solid transparent; border-radius: 6px; padding: 2px 9px; cursor: default; }
        .codehead button:hover { color: var(--ink); }
        .codehead button.on { color: var(--ink); background: var(--paper); border-color: var(--rule2); }
        .codehead .one { font-size: 12px; font-weight: 500; color: var(--ink2); padding: 3px 4px; }
        .codehead .copy { margin-left: auto; }
        .codehead .lacks { font-size: 12px; color: var(--ink3); padding: 3px 6px; }
        .codehead .lacks[hidden] { display: none; }
        .codeblock pre.sol { display: none; margin: 0; border: none; border-radius: 0; background: none; padding: 13px 16px; }
        .codeblock pre.sol.on { display: block; }
        .codeblock pre.sol { white-space: pre-wrap; overflow-x: visible; }
        .mistakes ul { padding-left: 20px; }
        .mistakes li { margin-bottom: 14px; }
        .mistakes li p { margin: 0; }
        .mistakes .why { color: var(--ink2); font-size: 15px; margin-top: 2px; }
        .mistakes .bugs li { margin-bottom: 8px; }
        """;
}

/// A DSA or SQL solution read as one page that scrolls itself, on the question's page and in practice.
public sealed partial class ApproachSolutionView : UserControl
{
    public ApproachSolutionView(ApproachSolution solution, string language, Action<string>? onLanguage = null)
    {
        var pages = new SolutionPageCache();
        // Kept from the first look: switching in the page doesn't load it again.
        var html = pages.Page($"{language}|{string.Join(",", solution.Approaches.Select(a => a.Id))}", () => ApproachPage.Html(solution, language));
        Content = new SystemDesignPageView(html, onLanguage: onLanguage);
        AutomationProperties.SetName(this, "Solution");
        IsTabStop = false;
    }
}
