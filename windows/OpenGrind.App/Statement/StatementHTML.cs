using System.Text.RegularExpressions;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.App;

/// What a statement view shows. Each place picks its parts: the room shows everything, the setup's peek the statement and its figures,
/// the dossier sheet everything but the title.
public sealed record StatementContent
{
    public string? Title { get; set; }
    /// The question's one-sentence overview, between the title and the statement (`CatalogEntry.Overview`): the rooms show it.
    public string? Overview { get; set; }
    public string Markdown { get; set; }
    public List<Example> Examples { get; set; }
    public List<StatementFigure> Figures { get; set; }
    public List<string> Constraints { get; set; }
    /// A SQL question's task: the statement draws its tables instead of showing their definitions first.
    public SQLTask? Sql { get; set; }

    public StatementContent(string? title = null, string markdown = "", List<Example>? examples = null, List<StatementFigure>? figures = null,
        List<string>? constraints = null, SQLTask? sql = null, string? overview = null)
    {
        Title = title; Overview = overview; Markdown = markdown; Examples = examples ?? []; Figures = figures ?? []; Constraints = constraints ?? []; Sql = sql;
    }

    public StatementContent(ProblemDossier dossier, bool title = false)
        : this(title ? dossier.Title : null, dossier.Statement, dossier.Examples, dossier.StatementFigures, dossier.Constraints, dossier.Sql) { }

    public bool Equals(StatementContent? other) =>
        other is not null && Title == other.Title && Overview == other.Overview && Markdown == other.Markdown && Examples.SequenceEqual(other.Examples) &&
        Figures.SequenceEqual(other.Figures) && Constraints.SequenceEqual(other.Constraints) && Sql == other.Sql;

    public override int GetHashCode() => HashCode.Combine(Title, Overview, Markdown, Examples.Count, Figures.Count, Constraints.Count);
}

/// The statement as one self-contained HTML page: the Markdown rendered, the examples, the figures and the constraints, styled with the
/// app's own tokens for both appearances.
///
/// The page is inert: a Content-Security-Policy that allows no scripts, no network, no frames and no images, nothing loaded from anywhere
/// (the CSS is inline, the fonts are the system's), and the page itself runs no script. Figures go in only as `FigureSanitizer` writes them
/// back out.
public static class StatementHTML
{
    public enum Style
    {
        /// The room's panel: the page scrolls itself (in `#doc`), with the panel's padding.
        Pane,
        /// Inside a card or a sheet's scroll: no padding of its own, sized to its content.
        Inline,
    }

    /// How large the page reads. The coding rooms keep `Regular` (the editor sits beside the question); the places people read the
    /// question in, with no editor next to it, use `Reading`: larger type, a capped measure and a roomier panel.
    public enum Size
    {
        Regular,
        Reading,
    }

    public const string ContentSecurityPolicy =
        "default-src 'none'; style-src 'unsafe-inline'; img-src 'none'; font-src 'none'; connect-src 'none'; "
        + "media-src 'none'; object-src 'none'; frame-src 'none'; base-uri 'none'; form-action 'none'";

    /// `centred` sets the page in a column down the middle, as a solution's pages are read across the whole window.
    public static string Page(StatementContent content, Style style, Size size = Size.Regular, bool centred = false) => $"""
        <!doctype html>
        <html lang="en"><head><meta charset="utf-8">
        <meta http-equiv="Content-Security-Policy" content="{ContentSecurityPolicy}">
        <meta name="color-scheme" content="light dark">
        <style>{Css}{(size == Size.Reading ? ReadingCss : "")}{(centred ? CentredCss : "")}</style>{PageTheme.Slot}
        </head><body class="{(style == Style.Pane ? "pane" : "inline")}{(size == Size.Reading ? " reading" : "")}{(centred ? " centred" : "")}"><main id="doc">{(centred ? $"<div class=\"sheet\">{Body(content)}</div>" : Body(content))}</main></body></html>
        """;

    /// The column of a centred page: as wide as a chapter's text, with its top margin.
    public const string CentredCss = """
        body.centred .sheet { max-width: 640px; margin: 0 auto; padding: 22px 0 72px; }
        body.centred .statement, body.centred .overview, body.centred .explanation { max-width: none; }
        """;

    public static string Body(StatementContent content)
    {
        var out_ = new StringBuilder();
        if (content.Title is { } title) out_.Append($"<h1 class=\"title\">{MarkdownHTML.Escape(title)}</h1>");
        if (content.Overview is { Length: > 0 } overview)
            out_.Append($"<aside class=\"overview\"><h6 class=\"eyebrow\">Overview</h6>{MarkdownHTML.Render(overview)}</aside>");
        out_.Append($"<div class=\"statement\">{StatementBody(content)}</div>");
        for (var index = 0; index < content.Examples.Count; index++) out_.Append(ExampleHTML(content.Examples[index], index + 1));
        foreach (var figure in content.Figures) out_.Append(FigureHTML(figure));
        if (content.Constraints.Count > 0)
        {
            out_.Append("<section class=\"constraints\"><h6 class=\"eyebrow\">Constraints</h6><ul>");
            foreach (var constraint in content.Constraints) out_.Append($"<li>{MarkdownHTML.Escape(Format.Constraint(constraint))}</li>");
            out_.Append("</ul></section>");
        }
        return out_.ToString();
    }

    /// The Markdown, with a SQL question's table definitions drawn as tables.
    private static string StatementBody(StatementContent content)
    {
        if (content.Sql is not { Tables: { Count: > 0 } tables } sql) return MarkdownHTML.Render(content.Markdown);
        var block = SQLTask.TablesBlock(sql.Schema);
        var at = content.Markdown.IndexOf(block, StringComparison.Ordinal);
        if (at < 0) return MarkdownHTML.Render(content.Markdown);
        return MarkdownHTML.Render(content.Markdown[..at]) + SQLStatementHTML.Schema(tables, sql.Schema)
            + MarkdownHTML.Render(content.Markdown[(at + block.Length)..]);
    }

    private static string ExampleHTML(Example example, int number)
    {
        if (example.InputTables is { } tables && example.OutputTable is { } result)
        {
            return SQLStatementHTML.Example(tables, result, example.Explanation, number);
        }
        var out_ = new StringBuilder($"<section class=\"example\"><h6 class=\"eyebrow\">Example {number}</h6><div class=\"io\">");
        out_.Append($"<span class=\"key\">Input</span><span class=\"value\">{MarkdownHTML.Escape(example.Input)}</span>");
        out_.Append($"<span class=\"key\">Output</span><span class=\"value out\">{MarkdownHTML.Escape(example.Output)}</span>");
        out_.Append("</div>");
        if (example.Explanation?.Trim() is { Length: > 0 } explanation) out_.Append($"<div class=\"explanation\">{MarkdownHTML.Render(explanation)}</div>");
        return out_.Append("</section>").ToString();
    }

    /// Nothing for a figure whose SVG can't be read at all; a figure with problems is drawn as the sanitiser cleaned it (the invariants
    /// keep such figures out of saved dossiers).
    public static string FigureHTML(StatementFigure figure)
    {
        if (figure.Drawn) return DrawnFigureHTML(figure);
        if (FigureSanitizer.Sanitize(figure.Svg).Clean is not { } clean) return "";
        var label = MarkdownHTML.Escape(figure.Alt.Length == 0 ? figure.Caption : figure.Alt, attribute: true);
        // The sanitiser writes `<svg xmlns=…`; the figure is an image to assistive technology, described by its alt text, rather than a
        // pile of labels.
        var at = clean.IndexOf("<svg ", StringComparison.Ordinal);
        var svg = at < 0 ? clean : string.Concat(clean.AsSpan(0, at), $"<svg role=\"img\" aria-label=\"{label}\" ", clean.AsSpan(at + 5));
        var out_ = $"<figure id=\"figure-{MarkdownHTML.Escape(figure.Id, attribute: true)}\"><div class=\"frame\">{svg}</div>";
        if (figure.Caption.Length > 0) out_ += $"<figcaption>{MarkdownHTML.Escape(figure.Caption)}</figcaption>";
        return out_ + "</figure>";
    }

    /// A figure the catalog's build drew in the board's look, as a chapter places one: as wide as its drawing, its stages (a run's
    /// steps) stepped by the page's script (shared/web/story), opening at the run's start. Its SVG names itself to assistive
    /// technology (role, aria-label).
    public static string DrawnFigureHTML(StatementFigure figure)
    {
        var width = Regex.Match(figure.Svg, @"max-width:(\d+)px");
        var attributes = $" id=\"figure-{MarkdownHTML.Escape(figure.Id, attribute: true)}\" class=\"sketch drawn\"";
        if (width.Success) attributes += $" style=\"--w:{width.Groups[1].Value}px\"";
        if (figure.Steps is > 1) attributes += $" data-steps=\"{figure.Steps}\"";
        if (figure.Opens is { } opens) attributes += $" data-opens=\"{MarkdownHTML.Escape(opens, attribute: true)}\"";
        var out_ = $"<figure{attributes}><div class=\"plate\">{figure.Svg}</div>";
        if (figure.Caption.Length > 0) out_ += $"<figcaption>{MarkdownHTML.Escape(figure.Caption)}</figcaption>";
        return out_ + "</figure>";
    }

    /// Markdown with figures placed in it, each on a line of its own as `<figure data-figure="id"></figure>`: the text between
    /// rendered as Markdown, each figure drawn where it stands. A figure the list lacks is left out.
    public static string RenderPlacing(string markdown, IReadOnlyList<StatementFigure> figures)
    {
        if (figures.Count == 0 || !markdown.Contains("<figure data-figure=", StringComparison.Ordinal)) return MarkdownHTML.Render(markdown);
        const string head = "<figure data-figure=\"", tail = "\"></figure>";
        var out_ = new StringBuilder();
        var text = new List<string>();
        void Flush()
        {
            if (text.Count > 0) out_.Append(MarkdownHTML.Render(string.Join("\n", text)));
            text.Clear();
        }
        foreach (var line in markdown.Split('\n'))
        {
            var trimmed = line.Trim(' ', '\t');
            if (trimmed.StartsWith(head, StringComparison.Ordinal) && trimmed.EndsWith(tail, StringComparison.Ordinal))
            {
                var id = trimmed[head.Length..^tail.Length];
                Flush();
                if (figures.FirstOrDefault(f => f.Id == id) is { } figure) out_.Append(FigureHTML(figure));
            }
            else
            {
                text.Add(line);
            }
        }
        Flush();
        return out_.ToString();
    }

    // Style

    /// The app's neutral tokens (`Palette`) as CSS variables for each appearance.
    private static readonly (string, string)[] neutralLight =
    [
        ("panel", "#FFFFFF"), ("raised", "#F6F7FA"), ("raised2", "#EEF0F5"), ("sunken", "#F3F4F8"),
        ("line", "rgba(20, 24, 52, 0.075)"), ("line2", "rgba(20, 24, 52, 0.13)"),
        ("label", "#15161D"), ("label2", "#565A69"), ("label3", "#666A79"), ("glyph3", "rgba(20, 24, 52, 0.28)"),
        ("fill", "rgba(0, 0, 0, 0.045)"),
        // Code: the editor's syntax colours (mac/editor/src/theme.js).
        ("code-keyword", "#6a3fd8"), ("code-string", "#a6470f"), ("code-comment", "#6e7384"), ("code-type", "#9c3584"), ("code-function", "#0b7fa8"), ("code-preproc", "#7a5200"),
        // Figures only.
        ("fig-bar", "#A3A8B9"),
    ];

    private static readonly (string, string)[] neutralDark =
    [
        ("panel", "#131419"), ("raised", "#1A1B22"), ("raised2", "#22232C"), ("sunken", "#0F1014"),
        ("line", "rgba(255, 255, 255, 0.065)"), ("line2", "rgba(255, 255, 255, 0.11)"),
        ("label", "#ECEDF2"), ("label2", "#A2A5B3"), ("label3", "#838696"), ("glyph3", "rgba(255, 255, 255, 0.26)"),
        ("fill", "rgba(255, 255, 255, 0.06)"),
        ("code-keyword", "#b3a8ff"), ("code-string", "#f0a868"), ("code-comment", "#7f8396"), ("code-type", "#f08bd0"), ("code-function", "#5cc8f2"), ("code-preproc", "#f2b65a"),
        ("fig-bar", "#4A4E60"),
    ];

    /// The colour theme's part of the tokens, for one appearance: the accent, its second colour, text and tint, and the figures' (water
    /// is the second colour, at the alphas it always had; a token is the tint; a figure's line is the stroke).
    public static (string, string)[] AccentTokens(ColorTheme.Tones tones, bool dark) =>
    [
        ("accent", tones.Accent.Css), ("accent2", tones.Accent2.Css), ("accent-text", tones.AccentText.Css),
        ("accent-tint", tones.AccentTint.Css),
        ("fig-water", PageTheme.Rgba(tones.Accent2, dark ? 0.42 : 0.26)), ("fig-water-edge", PageTheme.Rgba(tones.Accent2, dark ? 0.8 : 0.7)),
        ("fig-token", tones.AccentTint.Css), ("fig-accent", tones.AccentStroke.Css),
    ];

    /// Every token of the light appearance with `theme`'s accent.
    public static (string, string)[] LightTokens(ColorTheme theme) => [.. neutralLight, .. AccentTokens(theme.Light, false)];

    /// Every token of the dark appearance with `theme`'s accent.
    public static (string, string)[] DarkTokens(ColorTheme theme) => [.. neutralDark, .. AccentTokens(theme.Dark, true)];

    private static string Variables((string, string)[] tokens) => string.Join(" ", tokens.Select(t => $"--{t.Item1}: {t.Item2};"));

    /// The accent for `theme`, as the rules a page's `<style id="og-theme">` holds (`PageTheme`): put in when the page loads, and again
    /// when the theme changes under an open page, so the page is never reloaded for it.
    public static string ThemeCSS(ColorTheme theme)
    {
        var light = Variables(AccentTokens(theme.Light, false));
        var dark = Variables(AccentTokens(theme.Dark, true));
        return $":root {{ {light} }} @media (prefers-color-scheme: dark) {{ :root {{ {dark} }} }}";
    }

    /// What a page has before the app has told it a theme: the default theme's accent. The faces are Windows' own (`WebFonts`).
    public static readonly string Css = $$"""
        :root { {{Variables(LightTokens(ColorTheme.Default))}} color-scheme: light; }
        @media (prefers-color-scheme: dark) { :root { {{Variables(DarkTokens(ColorTheme.Default))}} color-scheme: dark; } }
        html, body { margin: 0; padding: 0; background: transparent; }
        body { font: 13.5px/1.62 {{WebFonts.Ui}}; color: var(--label);
               -webkit-font-smoothing: antialiased; text-rendering: optimizeLegibility; overflow-wrap: break-word; }
        /* The panel scrolls #doc, not the viewport: WebKit's snapshots leave out the viewport's scroll bars,
           so only an element's thin thumb (ScrollBars) can be seen in the tour. The stable gutter is the
           thumb's 10 px; with 10 px of padding the text keeps 20 px from either edge. */
        body.pane { height: 100vh; overflow: hidden; }
        body.pane #doc { box-sizing: border-box; height: 100%; overflow-y: auto; scrollbar-gutter: stable;
                         padding: 6px 10px 32px 20px; }
        body.inline { overflow: hidden; }
        ::selection { background: var(--accent-tint); }
        h1.title { font-size: 19px; line-height: 1.25; font-weight: 700; letter-spacing: -0.66px; margin: 0 0 12px; }
        /* The overview: what is asked, in one sentence, read before the statement. */
        .overview { background: var(--accent-tint); box-shadow: inset 0 0 0 1px var(--accent-tint); border-radius: 8px;
                    padding: 9px 12px 10px; margin: 0 0 14px; }
        .overview .eyebrow { color: var(--accent-text); margin: 0 0 6px; }
        .overview p { margin: 0; font-size: 14px; line-height: 1.5; font-weight: 500; }
        .overview p + p { margin-top: 6px; }
        .statement h2, .statement h3, .statement h4, .statement h5 { line-height: 1.3; margin: 18px 0 6px; letter-spacing: -0.2px; }
        .statement h2 { font-size: 16px; font-weight: 700; }
        .statement h3 { font-size: 14.5px; font-weight: 650; }
        .statement h4, .statement h5 { font-size: 13.5px; font-weight: 650; color: var(--label2); }
        .statement > :first-child { margin-top: 0; }
        .statement:empty { display: none; }
        .statement:empty + figure { margin-top: 0; }
        p { margin: 0 0 10px; }
        .statement > :last-child, .explanation > :last-child, li > p:last-child { margin-bottom: 0; }
        strong { font-weight: 650; }
        a { color: var(--accent-text); text-decoration: none; }
        a:hover { text-decoration: underline; }
        code { font: 12.4px/1.4 {{WebFonts.Mono}}; background: var(--fill);
               border-radius: 5px; padding: 1.5px 5px; display: inline-block; max-width: 100%; overflow-wrap: anywhere; }
        pre { background: var(--sunken); border: 1px solid var(--line); border-radius: 8px; padding: 10px 12px;
              margin: 0 0 12px; overflow-x: auto; }
        pre code { background: none; padding: 0; font-size: 12px; line-height: 1.55; white-space: pre; display: inline; overflow-wrap: normal; }
        ul, ol { margin: 0 0 10px; padding-left: 22px; }
        li { margin: 4px 0; padding-left: 2px; }
        li > p { margin: 0; }
        li > ul, li > ol { margin: 4px 0 0; }
        li::marker { color: var(--label3); }
        ol > li::marker { font: 12px {{WebFonts.Mono}}; }
        blockquote { margin: 0 0 10px; padding: 2px 0 2px 12px; border-left: 2px solid var(--line2); color: var(--label2); }
        hr { border: 0; border-top: 1px solid var(--line); margin: 16px 0; }
        del { color: var(--label3); }
        .table { overflow-x: auto; margin: 0 0 12px; border: 1px solid var(--line); border-radius: 8px; }
        table { border-collapse: separate; border-spacing: 0; width: 100%; font-size: 12.5px; }
        th, td { padding: 6px 10px; text-align: left; border-bottom: 1px solid var(--line); vertical-align: top; }
        tr:last-child td { border-bottom: 0; }
        th { background: var(--raised); font-weight: 600; color: var(--label2); }
        th.center, td.center { text-align: center; }
        th.right, td.right { text-align: right; }
        .eyebrow { font-size: 10px; line-height: 1; font-weight: 600; letter-spacing: 0.8px; text-transform: uppercase;
                   color: var(--label3); margin: 0 0 8px; }
        .example { margin-top: 20px; }
        .io { display: grid; grid-template-columns: max-content 1fr; column-gap: 12px; row-gap: 5px; align-items: baseline;
              background: var(--sunken); border: 1px solid var(--line); border-radius: 8px; padding: 10px 12px; }
        .io .key { font-size: 10.5px; font-weight: 600; color: var(--label3); }
        .io .value { font: 12px/1.5 {{WebFonts.Mono}}; white-space: pre-wrap; word-break: break-word; }
        .io .out { font-weight: 600; }
        .explanation { font-size: 12px; line-height: 1.55; color: var(--label2); margin-top: 8px; }
        .explanation code { font-size: 11.4px; }
        figure { margin: 20px 0 0; }
        figure .frame { background: var(--sunken); border: 1px solid var(--line); border-radius: 10px; padding: 14px 12px; }
        figure svg { display: block; width: 100%; max-width: 460px; height: auto; margin: 0 auto; overflow: visible;
                     color: var(--label2); font: 14px {{WebFonts.Ui}}; }
        figcaption { font-size: 11.5px; line-height: 1.5; color: var(--label2); margin-top: 8px; }
        /* A figure the build drew in the board's look: as wide as its drawing, no frame, inverted for the dark page as the board is. */
        figure.drawn .plate { overflow-x: auto; }
        figure.drawn svg { width: auto; max-width: min(100%, var(--w, 100%)); margin: 0; }
        @media (prefers-color-scheme: dark) { figure.drawn svg { filter: invert(93%) hue-rotate(180deg); } }
        /* SQL: tables drawn as tables, and SQL in the editor's colours. */
        .tok-k { color: var(--code-keyword); font-weight: 600; }
        .tok-s, .tok-n { color: var(--code-string); }
        .tok-c { color: var(--code-comment); font-style: italic; }
        .tok-t { color: var(--code-type); }
        .tok-f { color: var(--code-function); }
        .tok-p { color: var(--code-preproc); }
        .sql-table { margin: 0 0 12px; }
        .sql-table:last-child { margin-bottom: 0; }
        .sql-name { font: 600 12.4px/1.4 {{WebFonts.Mono}}; margin: 0 0 5px; }
        .sql-table .table { margin: 0; display: inline-block; max-width: 100%; vertical-align: top; }
        .sql-table.wide .table { display: block; }
        .sql-table table { width: auto; }
        .sql-table.wide table { width: 100%; }
        .sql-table th { font-size: 11.5px; padding: 5px 12px; }
        .sql-table td { padding: 4.5px 12px; white-space: nowrap; font: 12px/1.5 {{WebFonts.Mono}}; }
        .sql-table td.text { white-space: normal; font: 12px/1.45 {{WebFonts.Ui}}; color: var(--label2); min-width: 140px; }
        .sql-table td.dim { color: var(--label2); }
        .sql-table td.null { color: var(--label3); font-style: italic; }
        .sql-table td.none { color: var(--label3); font: italic 12px {{WebFonts.Ui}}; }
        .sql-table.result th { background: var(--accent-tint); color: var(--accent-text); }
        .sql-tables { display: flex; flex-wrap: wrap; column-gap: 16px; row-gap: 12px; }
        .sql-tables .sql-table { margin: 0; max-width: 100%; }
        .io-head { font-size: 10.5px; font-weight: 600; color: var(--label3); margin: 10px 0 6px; }
        .eyebrow + .io-head { margin-top: 0; }
        details.definitions { margin: 2px 0 12px; }
        details.definitions summary { font-size: 11.5px; color: var(--label2); cursor: default; list-style: none; }
        details.definitions summary::-webkit-details-marker { display: none; }
        details.definitions summary::before { content: ""; display: inline-block; width: 4.5px; height: 4.5px; margin: 0 7px 1px 1px;
                                              border-top: 1.5px solid var(--label3); border-right: 1.5px solid var(--label3);
                                              transform: rotate(45deg); transition: transform 0.15s ease-out; }
        details.definitions[open] summary::before { transform: rotate(135deg); }
        details.definitions pre { margin: 8px 0 0; }
        .constraints { margin-top: 22px; }
        .constraints ul { list-style: none; padding: 0; margin: 0; }
        .constraints li { font: 11.5px/1.5 {{WebFonts.Mono}}; color: var(--label2); margin: 0 0 5px; padding: 0; }
        /* Figures: themed by class, never by their own colours (FigureSanitizer.themedClasses). */
        svg text { fill: var(--label2); }
        svg .bar { fill: var(--fig-bar); stroke: var(--sunken); stroke-width: 1; }
        svg .ground { stroke: var(--label3); stroke-width: 1.5; fill: none; }
        svg .water { fill: var(--fig-water); }
        svg .accent { fill: var(--accent); }
        svg text.accent { fill: var(--accent-text); }
        svg .accent2 { fill: var(--accent2); }
        svg .line { fill: none; stroke: var(--fig-accent); stroke-width: 2.25; stroke-linejoin: round; stroke-linecap: round; }
        svg .dot { fill: var(--sunken); stroke: var(--fig-accent); stroke-width: 2; }
        svg .muted { fill: var(--fill); }
        svg .faint { fill: var(--fill); opacity: 0.6; }
        svg .grid { stroke: var(--line2); stroke-width: 1; stroke-dasharray: 2 3; fill: none; }
        svg .axis { stroke: var(--glyph3); stroke-width: 1.25; fill: none; }
        svg .surface { fill: var(--raised); stroke: var(--line2); stroke-width: 1; }
        svg .token { fill: var(--fig-token); stroke: var(--fig-accent); stroke-width: 1.5; }
        svg .target { fill: var(--fig-water); stroke: var(--fig-water-edge); stroke-width: 1.5; }
        svg .label { fill: var(--label); }
        svg .label2 { fill: var(--label2); }
        svg .label3 { fill: var(--label3); }
        svg .mono { font-family: {{WebFonts.Mono}}; }
        svg .small { font-size: 12.5px; }
        svg .strong { font-weight: 600; }
        """;

    /// The rules that make a page read larger (`Size.Reading`), laid over `Css`: body 15.5 px on 1.68, the title 23 px, the
    /// statement's measure capped at 62 characters, a panel padded 22 px by 26 px, and every other part about a seventh larger.
    public const string ReadingCss = """
        body.reading { font-size: 15.5px; line-height: 1.68; }
        body.reading.pane #doc { padding: 22px 16px 22px 26px; }
        body.reading h1.title { font-size: 23px; line-height: 1.25; letter-spacing: -0.8px; margin-bottom: 14px; }
        body.reading .overview { max-width: 62ch; padding: 11px 14px 12px; margin-bottom: 16px; }
        body.reading .overview p { font-size: 15.5px; }
        body.reading .statement, body.reading .explanation { max-width: 62ch; }
        body.reading .statement h2 { font-size: 18.5px; }
        body.reading .statement h3 { font-size: 16.5px; }
        body.reading .statement h4, body.reading .statement h5 { font-size: 15.5px; }
        body.reading code { font-size: 14.2px; }
        body.reading pre code { font-size: 13.5px; }
        body.reading ol > li::marker { font-size: 13.5px; }
        body.reading table { font-size: 14px; }
        body.reading .eyebrow { font-size: 11.5px; }
        body.reading .io .key { font-size: 12px; }
        body.reading .io .value { font-size: 13.5px; }
        body.reading .explanation { font-size: 14px; }
        body.reading .explanation code { font-size: 13px; }
        body.reading figcaption { font-size: 13px; }
        body.reading .constraints li { font-size: 13px; }
        body.reading .sql-name { font-size: 14px; }
        body.reading .sql-table th { font-size: 13px; }
        body.reading .sql-table td { font-size: 13.5px; }
        body.reading .sql-table td.text { font-size: 13.5px; }
        body.reading .io-head { font-size: 12px; }
        body.reading details.definitions summary { font-size: 13px; }
        """;
}

/// The faces a page the app builds sets its text in: Segoe UI Variable where the Mac's page asks for the system face, Cascadia Mono where
/// it asks for SF Mono (Windows 11 has both; Consolas is there on any Windows).
public static class WebFonts
{
    public const string Ui = "\"Segoe UI Variable Text\", \"Segoe UI\", sans-serif";
    public const string Mono = "\"Cascadia Mono\", Consolas, ui-monospace, monospace";
}
