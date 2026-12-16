// Ported whole. Under OG_PURE (OpenGrind.App.Tests) only the solution itself is compiled, not its pages.
#if !OG_PURE
using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
#endif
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
    /// The figures the editorial places (`<figure data-figure="id"></figure>` on a line of its own), drawn by the build.
    public List<StatementFigure> Figures { get; set; } = [];

    public bool IsEmpty => Approaches.Count == 0 && Editorial is null;

    public ApproachSolution(List<ShownApproach> approaches, string? editorial = null, List<WrongIdea>? wrongIdeas = null, List<StatementFigure>? figures = null)
    {
        Approaches = approaches;
        Editorial = editorial;
        WrongIdeas = wrongIdeas ?? [];
        Figures = figures ?? [];
    }

    /// The published solution, or a dossier's own ladder with its Python.
    public ApproachSolution(CatalogQuestion? question, ProblemDossier? dossier)
    {
        var text = question?.SolutionText?.Trim();
        Editorial = text is { Length: > 0 } ? text : null;
        Figures = question?.SolutionFigures ?? [];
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

#if !OG_PURE
/// A DSA or SQL solution's pages in the chapter's look, one per step (`ApproachSteps`) or all of them on one: the question, the hints one
/// at a time, each approach with its part of the editorial, its cost and its key insight, the best one's code, the mistakes. The code's
/// language is switched in the page by our script, so the page doesn't load again and keeps its place.
public static class ApproachPage
{
    /// One step's page, or every step but the question's on one page (`step` null).
    public static string Page(ApproachSolution solution, List<ApproachSteps.Step> steps, int? step, StatementContent? question, List<string> hints,
        string language)
    {
        if (step is { } number && ApproachSteps.StepNamed(number, steps) is { KindValue: ApproachSteps.Kind.Question })
        {
            return StatementHTML.Page(question ?? new StatementContent(), StatementHTML.Style.Pane, StatementHTML.Size.Reading, centred: true);
        }
        var last = steps.Count == 0 ? 0 : steps[^1].Number;
        var shown = steps.Where(s => step is null ? s.KindValue is not ApproachSteps.Kind.Question : s.Number == step);
        var body = string.Concat(shown.Select(s => Section(s, solution, last, hints, language)));
        return SystemDesignChapter.Page(body, article: "approaches");
    }

    private static string Section(ApproachSteps.Step step, ApproachSolution solution, int last, List<string> hints, string language)
    {
        var out_ = new StringBuilder($"<section class=\"step\"><p class=\"eyebrow\">Step {step.Number} of {last}</p>");
        switch (step.KindValue)
        {
            case ApproachSteps.Kind.Question:
                return "";
            case ApproachSteps.Kind.Hints:
                out_.Append("<h2>Hints</h2><p class=\"note\">Open one at a time. Each says a little more.</p><div class=\"hints\">");
                out_.Append(string.Concat(hints.Select((hint, index) =>
                    $"<details class=\"hint\"><summary>Show hint {index + 1}</summary>{MarkdownHTML.Render(hint)}</details>")));
                out_.Append("</div>");
                break;
            case ApproachSteps.Kind.Approach { Index: var index }:
            {
                var approach = solution.Approaches[index];
                var (lead, parts) = ApproachSolution.Split(solution.Editorial, solution.Approaches.Count);
                var best = ApproachSteps.Best(solution) == index;
                out_.Append($"<h2>{MarkdownHTML.Escape(approach.Name)}{(best && solution.Approaches.Count > 1 ? " <span class=\"best\">Best</span>" : "")}</h2>");
                var cost = new[]
                {
                    approach.Time.Length == 0 ? null : $"{MarkdownHTML.Escape(ApproachSteps.Time(approach.Time))} time",
                    approach.Space.Length == 0 ? null : $"{MarkdownHTML.Escape(ApproachSteps.Time(approach.Space))} space",
                }.OfType<string>().ToList();
                if (cost.Count > 0) out_.Append("<p class=\"chips\">" + string.Concat(cost.Select(c => $"<span class=\"chip\">{c}</span>")) + "</p>");
                // The editorial's opening leads the first approach; one that can't be cut per approach is read whole there.
                if (index == 0 && lead is not null) out_.Append(StatementHTML.RenderPlacing(lead, solution.Figures));
                if (parts is not null && parts[index].Length > 0) out_.Append(StatementHTML.RenderPlacing(parts[index], solution.Figures));
                else if (parts is null && index == 0 && lead is not null) { /* Read whole above. */ }
                else out_.Append(MarkdownHTML.Render(approach.Idea));
                if (approach.KeyInsight is { Length: > 0 } insight) out_.Append($"<div class=\"insight\"><b>Key insight</b>{MarkdownHTML.Render(insight)}</div>");
                if (!best) out_.Append(Code(approach, language));
                break;
            }
            case ApproachSteps.Kind.WriteUp:
                out_.Append("<h2>The solution</h2>" + StatementHTML.RenderPlacing(solution.Editorial ?? "", solution.Figures));
                break;
            case ApproachSteps.Kind.Code:
            {
                if (ApproachSteps.Best(solution) is not { } best) return "";
                var approach = solution.Approaches[best];
                out_.Append($"<h2>The code</h2><p class=\"note\">{MarkdownHTML.Escape(approach.Name)}, in every language it is written in.</p>");
                out_.Append(Code(approach, language));
                break;
            }
            case ApproachSteps.Kind.Mistakes:
                out_.Append("<h2>Mistakes to avoid</h2>" + Mistakes(solution));
                break;
        }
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
        var bugs = ApproachSteps.Bugs(solution);
        var out_ = new StringBuilder("<div class=\"mistakes\">");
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
        return out_.Append("</div>").ToString();
    }

    public static readonly string Css = $$"""
        article.approaches section + section { margin-top: 52px; padding-top: 40px; }
        .approaches h2 { font-size: 24px; margin: 2px 0 12px; }
        .approaches .eyebrow { margin-bottom: 2px; }
        .chips { display: flex; flex-wrap: wrap; gap: 6px; margin: -2px 0 18px; }
        .chip { font: 12.5px/1.5 {{WebFonts.Mono}}; color: var(--ink2); background: var(--fill); border-radius: 6px; padding: 2px 8px; }
        .hints details { border: 1px solid var(--rule); border-radius: 9px; background: var(--plate); margin: 0 0 10px; padding: 0 16px; }
        .hints details[open] { padding-bottom: 4px; }
        .hints summary { font-size: 14px; font-weight: 600; color: var(--accent); padding: 11px 0; cursor: default; list-style: none; }
        .hints summary::-webkit-details-marker { display: none; }
        .hints details[open] summary { color: var(--ink3); }
        /* One at a time: a hint shows its button only once the one before it is open. */
        .hints details:not([open]) ~ details { display: none; }
        .best { display: inline-block; vertical-align: 4px; margin-left: 6px; font-size: 11.5px; font-weight: 600; letter-spacing: 0;
                line-height: 1.5; color: var(--good); background: var(--good-soft); border-radius: 5px; padding: 1px 7px; }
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
        /* A run drawn at every step: the stepper under it (shared/web/story/story.js). */
        figure.drawn .stepper { display: flex; align-items: center; justify-content: center; gap: 6px; margin-top: 10px; }
        figure.drawn .stepper button { width: 30px; height: 28px; border-radius: 7px; border: 1px solid var(--rule2); background: var(--paper);
                                       color: var(--ink); font-size: 13px; line-height: 1; cursor: default; }
        figure.drawn .stepper button:disabled { opacity: .35; }
        figure.drawn .stepper .of { font-size: 12.5px; color: var(--ink2); min-width: 86px; text-align: center; font-feature-settings: "tnum"; }
        figure.drawn svg g[data-in], figure.drawn svg g[data-out] { transition: opacity .25s ease; }
        @media (prefers-reduced-motion: reduce) { figure.drawn svg g[data-in], figure.drawn svg g[data-out] { transition: none; } }
        /* A run that opens at its start shows its start before the stepper runs, not its last step for a moment (the stepper's own opacity wins). */
        figure.drawn[data-opens="start"] svg g[data-in]:not([data-in="0"]) { opacity: 0; }
        figure.drawn[data-opens="start"] svg g[data-in="0"] { opacity: 1; }
        """;
}
#endif
