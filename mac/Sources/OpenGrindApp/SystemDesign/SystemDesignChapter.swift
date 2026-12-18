import Foundation
import OpenGrindDossier

/// A question and its solution as a page to read. The chapter's HTML and figures come finished
/// from the build; this adds the stylesheet, which gives the published class names
/// their look. It is the statement's inert page (no scripts, nothing loaded).
///
/// The app's own type throughout: the system font, its headings bold and tracked in as
/// `display` does, and SF Mono only for code. Colour is held back on
/// purpose: neutral lines and surfaces, one accent, and red and green only where something is
/// good or bad, so that a colour always means something.
enum SystemDesignChapter {
    /// The statement alone. The title and its tags above it are the app's own views, as on DSA's page.
    static func questionPage(_ q: SystemDesignQuestion) -> String {
        page("<div class=\"statement\">\(MarkdownHTML.render(q.statement))</div>", bare: true)
    }

    /// The question as the solution's first step: its title and statement in the chapter's column.
    static func questionStep(_ q: SystemDesignQuestion) -> String {
        page("<section><p class=\"eyebrow\">The question</p><h2>\(MarkdownHTML.escape(q.title))</h2>"
             + "<div class=\"statement\">\(MarkdownHTML.render(q.statement))</div></section>")
    }

    /// One step of the solution, or all of them when `step` is nil. `wide` lets a sketch run past the text column, as far as the
    /// whole window gives it room.
    static func solutionPage(_ chapter: SystemDesignChapterHTML, step: Int?, wide: Bool = false) -> String {
        let shown = chapter.steps.filter { step == nil || $0.step == step }
        return page(shown.map { "<section>\($0.html)</section>" }.joined(), attributes: wide ? "class=\"wide\"" : "")
    }

    /// One diagram alone, scaled to fill the page.
    static func figurePage(_ svg: String) -> String {
        """
        <!doctype html>
        <html lang="en"><head><meta charset="utf-8">
        <meta http-equiv="Content-Security-Policy" content="\(StatementHTML.contentSecurityPolicy)">
        <meta name="color-scheme" content="light dark">
        <style>\(css)</style>\(PageTheme.slot)
        </head><body class="stage">\(svg)</body></html>
        """
    }

    /// `attributes` go on the body as written (a Build chapter names its code language there); `article` is the article's class.
    static func page(_ body: String, bare: Bool = false, attributes: String = "", article: String? = nil) -> String {
        """
        <!doctype html>
        <html lang="en"><head><meta charset="utf-8">
        <meta http-equiv="Content-Security-Policy" content="\(StatementHTML.contentSecurityPolicy)">
        <meta name="color-scheme" content="light dark">
        <style>\(css)</style>\(PageTheme.slot)
        </head><body\(bare ? " class=\"bare\"" : "")\(attributes.isEmpty ? "" : " " + attributes)><main id="doc"><article\(article.map { " class=\"\($0)\"" } ?? "")>\(body)</article></main></body></html>
        """
    }

    /// The colour theme on a chapter page (`PageTheme`): its one accent, the wash behind a picked row, and the selection. The
    /// page's own indigo was chosen for it and sits a shade off the app's palette, so the default theme leaves the page
    /// exactly as it is (nothing to add) and the other themes take their text colour as the accent. `--lit` is the light one in
    /// both appearances: a drawing is inverted whole in dark mode (story.css).
    static func themeCSS(for theme: ColorTheme) -> String {
        guard theme != .default else { return "" }
        func rules(_ tones: ColorTheme.Tones, paper: String, wash: Double, selection: Double) -> String {
            let accent = tones.accentText
            return "--accent: \(accent.css); --accent-soft: \(PageTheme.mixed(tones.accentTint, over: paper, wash)); "
                + "--select: \(PageTheme.rgba(accent, selection));"
        }
        return ":root { \(rules(theme.light, paper: "#FFFFFF", wash: 0.1, selection: 0.16)) --lit: \(theme.light.accentText.css); } "
            + "@media (prefers-color-scheme: dark) { :root { \(rules(theme.dark, paper: "#131419", wash: 0.19, selection: 0.24)) } }"
    }

    static let css: String = """
        :root { color-scheme: light; --paper: #FFFFFF; --ink: #1B1C20; --ink2: #5A5C66; --ink3: #8A8C96; --rule: #E6E6EB; --rule2: #C9CAD2;
                --plate: #F8F8FA; --fill: #F1F1F4; --node: #FFFFFF; --store: #F1F1F6; --accent: #4B44D6; --accent-soft: #EEEDFB;
                --good: #1B7A4C; --good-soft: #E9F5EF; --bad: #B23A2E; --bad-soft: #FAECEA; --select: rgba(75, 68, 214, 0.16); }
        @media (prefers-color-scheme: dark) { :root { color-scheme: dark; --paper: #131419; --ink: #E7E8EC; --ink2: #A6A8B4; --ink3: #7A7C88; --rule: #2A2B33; --rule2: #43454F;
                --plate: #191A20; --fill: #22232A; --node: #1F2027; --store: #26272F; --accent: #9C95FF; --accent-soft: #25244A;
                --good: #62CF9B; --good-soft: #17302A; --bad: #EE8B80; --bad-soft: #36201F; --select: rgba(156, 149, 255, 0.24); } }
        * { box-sizing: border-box; }
        html, body { margin: 0; padding: 0; height: 100%; background: transparent; }
        body { font-family: -apple-system, BlinkMacSystemFont, sans-serif; color: var(--ink); -webkit-font-smoothing: antialiased;
               text-rendering: optimizeLegibility; overflow: hidden; }
        #doc { height: 100vh; overflow-y: auto; scrollbar-gutter: stable; }
        article { max-width: 720px; margin: 0 auto; padding: 34px 40px 96px; font-size: 16px; line-height: 1.62; }
        ::selection { background: var(--select); }
        @media (max-width: 640px) { article { padding: 24px 28px 72px; } figure { margin-left: -12px; margin-right: -12px; } figcaption { padding: 0 12px; } }

        /* Expand's page: the drawing in a view that zooms and pans (zoom.js); without the script, fitted. */
        body.stage { box-sizing: border-box; height: 100vh; display: flex; flex-direction: column; overflow: hidden; }
        body.stage > svg.sd { flex: 1 1 0; min-height: 0; width: 100%; padding: 28px; max-width: none !important; min-width: 0 !important; }
        body.stage .viewport { flex: 1 1 0; min-height: 0; position: relative; overflow: hidden; touch-action: none; user-select: none; -webkit-user-select: none; }
        body.stage .viewport.pans { cursor: grab; }
        body.stage .viewport.panning { cursor: grabbing; }
        body.stage .viewport svg.sd { position: absolute; left: 0; top: 0; transform-origin: 0 0; max-width: none !important; min-width: 0 !important; }
        body.stage .tag { fill: var(--paper); }
        body.stage svg g[data-in], body.stage svg g[data-out] { transition: opacity .25s ease; }
        @media (prefers-reduced-motion: reduce) { body.stage svg g[data-in], body.stage svg g[data-out] { transition: none; } }
        /* A stepped picture opened large: its stepper under it (story.js). */
        body.stage .stepper { flex: none; display: flex; align-items: center; justify-content: center; gap: 6px; padding: 10px 0 18px; }
        body.stage .stepper button { width: 32px; height: 30px; border-radius: 7px; border: 1px solid var(--rule2); background: var(--paper);
                                     color: var(--ink); font-size: 14px; line-height: 1; cursor: default; }
        body.stage .stepper button:disabled { opacity: .35; }
        body.stage .stepper .of { font-size: 13px; color: var(--ink2); min-width: 92px; text-align: center; font-feature-settings: "tnum"; }
        figure { position: relative; }
        /* Expand sits off the drawing: at the end of the caption, or on a line under a picture with none. */
        .expand { font: 500 11.5px -apple-system, sans-serif; color: var(--ink2); background: var(--paper); border: 1px solid var(--rule2);
                  border-radius: 6px; margin-left: 8px; padding: 1px 7px; vertical-align: 1px; cursor: default; }
        .expand:hover { color: var(--ink); }
        .expand-row { text-align: right; margin-top: 6px; }
        body.bare #doc { scrollbar-gutter: auto; }
        body.bare article { margin: 0; max-width: \(Int(Metrics.readingWidth) + 2 * Int(Metrics.pageMargin))px; padding: 14px \(Int(Metrics.pageMargin))px 72px; font-size: 15.5px; line-height: 1.68; }
        section + section { margin-top: 72px; padding-top: 48px; border-top: 1px solid var(--rule); }
        h2, h3, h4 { font-weight: 700; color: var(--ink); text-wrap: balance; }
        h2 { font-size: 28px; line-height: 1.16; letter-spacing: -0.035em; margin: 6px 0 16px; }
        h3 { font-size: 19px; line-height: 1.3; font-weight: 650; letter-spacing: -0.02em; margin: 42px 0 10px; }
        h4 { font-size: 16px; line-height: 1.35; font-weight: 650; letter-spacing: -0.01em; margin: 28px 0 8px; }
        .eyebrow { font-size: 12.5px; line-height: 1.4; font-weight: 500; color: var(--ink3); margin: 0; }
        p { margin: 0 0 15px; text-wrap: pretty; }
        .statement h2 { font-size: 16px; line-height: 1.3; letter-spacing: 0; }
        .statement h3 { font-size: 14.5px; }
        .statement h4 { font-size: 13.5px; }
        body.bare .statement h2 { font-size: 18.5px; }
        body.bare .statement h3 { font-size: 16.5px; }
        body.bare .statement h4 { font-size: 15.5px; }
        .lead { font-size: 15px; line-height: 1.58; color: var(--ink2); margin: 0 0 30px; padding-bottom: 24px; border-bottom: 1px solid var(--rule); }
        .lead strong { color: var(--ink); font-weight: 600; }
        ul, ol { margin: 0 0 18px; padding-left: 22px; }
        li { margin: 0 0 7px; text-wrap: pretty; }
        li::marker { color: var(--ink3); }
        b, strong { font-weight: 600; }
        .note { font-size: 14.5px; color: var(--ink2); margin: 0 0 20px; }

        code, pre { font-family: ui-monospace, "SF Mono", Menlo, monospace; }
        code { font-size: 0.82em; background: var(--fill); padding: 1.5px 5px; border-radius: 4px; display: inline-block; max-width: 100%; line-height: 1.3;
               overflow-wrap: anywhere; }
        pre { font-size: 13px; line-height: 1.65; background: var(--plate); border: 1px solid var(--rule); border-radius: 8px; padding: 13px 16px; margin: 0 0 10px; overflow-x: auto; }
        pre code { background: none; padding: 0; font-size: inherit; display: inline; line-height: inherit; overflow-wrap: normal; }

        .talk { margin: 0 0 16px; }
        .talk p { position: relative; margin: 0 0 3px; padding-left: 104px; }
        .talk p > b:first-child { position: absolute; left: 0; top: 0; width: 92px; font-size: 13.5px; font-weight: 600; color: var(--ink2); padding-top: 1.5px; }

        figure { margin: 26px -20px 30px; }
        figure.table { margin-left: 0; margin-right: 0; }
        .plate { background: var(--plate); border: 1px solid var(--rule); border-radius: 10px; padding: 18px; overflow-x: auto; }
        figure.table .plate { background: none; border: none; border-radius: 0; padding: 0; overflow: visible; }
        figcaption { font-size: 13px; line-height: 1.45; color: var(--ink2); margin-top: 9px; padding: 0 20px; }
        figure.table figcaption { padding: 0; }
        figcaption b { color: var(--ink); }

        table { border-collapse: collapse; font-size: 14px; line-height: 1.45; text-align: left; width: 100%; }
        th, td { padding: 9px 12px 9px 0; vertical-align: top; border-bottom: 1px solid var(--rule); }
        th:last-child, td:last-child { padding-right: 0; }
        thead th { font-weight: 600; border-bottom: 1.5px solid var(--rule2); vertical-align: bottom; }
        tbody tr:last-child td { border-bottom: 1.5px solid var(--rule2); }

        .numbers { margin: 0 0 20px; font-feature-settings: "tnum"; }
        .numbers td { padding: 7.5px 12px 7.5px 0; }
        .numbers td:last-child { padding-right: 0; }
        .numbers .n { font-weight: 600; text-align: right; white-space: nowrap; }
        .numbers .w { color: var(--ink2); font-size: 13px; padding-top: 8.5px; }
        .numbers.worked .n { color: var(--accent); }

        .compare { table-layout: fixed; }
        .compare ul { margin: 0; padding: 0; list-style: none; }
        .compare li { margin: 0 0 6px; }
        .compare li:last-child { margin: 0; }
        .compare .label td { font-size: 12px; color: var(--ink3); padding: 10px 0 3px; border-bottom: none; }
        .compare .label + tr td { padding-top: 2px; }
        .compare th span { display: block; font-size: 12px; font-weight: 500; color: var(--accent); margin-top: 1px; }
        .compare .picked { background: var(--accent-soft); padding-left: 11px; padding-right: 11px; }
        .compare .picked + td, .compare .picked + th { padding-left: 14px; }
        .compare td.good { color: var(--good); }
        .compare td.bad { color: var(--bad); }
        tr.picked td { background: var(--accent-soft); }
        tr.picked td:first-child { box-shadow: -8px 0 0 var(--accent-soft); }
        tr.picked td:last-child { box-shadow: 8px 0 0 var(--accent-soft); }

        .steps { padding-left: 28px; margin-top: 2px; }
        .steps li { margin-bottom: 6px; font-size: 15px; line-height: 1.5; }
        .steps li::marker { color: var(--accent); font-weight: 600; }

        svg.sd { display: block; width: 100%; height: auto; margin: 0 auto; font-family: -apple-system, BlinkMacSystemFont, sans-serif; overflow: visible; }
        /* The system look, drawn as the board draws it: as wide as its drawing, past the text column where the window has room,
           never below 0.8 of its size (it scrolls instead), on the page's paper, and dark the way the board is. */
        figure.sketch { width: min(var(--w), calc(100vw - 48px)); max-width: none; margin-left: 50%; margin-right: 0; transform: translateX(-50%); }
        figure.sketch .plate { background: none; border: none; border-radius: 0; padding: 0; overflow-x: auto; }
        figure.sketch figcaption { max-width: 680px; margin-left: auto; margin-right: auto; }
        svg.sd.sketch { min-width: calc(var(--w) * 0.8); }
        body.bare figure.sketch { width: auto; margin-left: 0; transform: none; }
        body.wide figure.sketch { width: min(var(--w), 1060px, calc(100vw - 48px)); }
        @media (prefers-color-scheme: dark) { svg.sd.sketch { filter: invert(93%) hue-rotate(180deg); } }
        .box { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        .box.store, .box.queue { fill: var(--store); }
        .box.fast { fill: var(--accent-soft); stroke: var(--accent); stroke-opacity: 0.45; }
        .box.client { fill: var(--fill); }
        .box.back { fill: var(--node); opacity: 0.7; }
        .box.outside { fill: none; stroke-dasharray: 4 3; }
        .box.end { fill: var(--fill); }
        .box.t-good { fill: var(--good-soft); stroke: var(--good); stroke-opacity: 0.6; }
        .box.t-bad { fill: var(--bad-soft); stroke: var(--bad); stroke-opacity: 0.6; }
        .box.t-accent { fill: var(--accent-soft); stroke: var(--accent); }
        .box.t-muted { opacity: 0.55; }
        .rim { fill: none; stroke: var(--rule2); stroke-width: 1; }
        .name { fill: var(--ink); font-size: 12.5px; font-weight: 600; text-anchor: middle; }
        .link { fill: none; stroke: var(--ink2); stroke-width: 1.15; }
        .link.async { stroke-dasharray: 5 3.5; }
        .link.reply { stroke-dasharray: 4 3; }
        .head { fill: var(--ink2); }
        .open-head { fill: none; stroke: var(--ink2); stroke-width: 1.15; stroke-linejoin: round; stroke-linecap: round; }
        .link.t-good { stroke: var(--good); } .head.t-good { fill: var(--good); } .open-head.t-good { stroke: var(--good); }
        .link.t-bad { stroke: var(--bad); } .head.t-bad { fill: var(--bad); } .open-head.t-bad { stroke: var(--bad); }
        .cross { fill: none; stroke: var(--bad); stroke-width: 2; stroke-linecap: round; }
        .edge { fill: var(--ink2); font-size: 12px; text-anchor: middle; }
        .seq { fill: var(--accent); font-weight: 600; }
        .tag { fill: var(--plate); }
        .life { stroke: var(--rule2); stroke-width: 1; stroke-dasharray: 4 4; }
        .actor { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        .bar-on { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        .frame { fill: var(--accent-soft); fill-opacity: 0.32; stroke: var(--rule2); stroke-width: 1; }
        .frame-tab { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        .frame-kind { fill: var(--ink); font-size: 11.5px; font-weight: 600; }
        .frame-guard { fill: var(--ink2); font-size: 12px; }

        .strips { display: flex; flex-direction: column; gap: 14px; font-size: 13px; line-height: 1.35; }
        .strip-label { font-size: 13px; color: var(--ink2); margin-bottom: 6px; }
        .strip-cells { display: flex; gap: 6px; }
        .cell { flex: 1 1 0; min-width: 0; display: flex; flex-direction: column; justify-content: center; text-align: center; padding: 9px 4px; border: 1px solid var(--rule2); border-radius: 6px; background: var(--node); }
        .cell span { display: block; font: 500 12.5px/1.3 ui-monospace, "SF Mono", Menlo, monospace; color: var(--ink); overflow-wrap: anywhere; }
        .cell small { display: block; font-size: 11.5px; color: var(--ink2); margin-top: 3px; }
        .cell.t-good { background: var(--good-soft); border-color: var(--good); }
        .cell.t-bad { background: var(--bad-soft); border-color: var(--bad); }
        .cell.t-accent { background: var(--accent-soft); border-color: var(--accent); }
        .cell.t-muted { opacity: 0.5; border-style: dashed; }
        .strip-then { font-size: 13px; color: var(--ink3); margin: -8px 0 8px; }

        .bars { display: flex; flex-direction: column; gap: 11px; font-size: 13.5px; line-height: 1.3; font-feature-settings: "tnum"; }
        .bar-row { display: grid; grid-template-columns: 192px 1fr 104px; gap: 12px; align-items: center; }
        .bar-track { height: 16px; }
        .bar { height: 100%; background: var(--rule2); border-radius: 2px; }
        .bar.t-accent { background: var(--accent); }
        .bar.t-good { background: var(--good); }
        .bar.t-bad { background: var(--accent); }
        .bar-value { font-weight: 600; text-align: right; }

        .schema { display: flex; flex-direction: column; gap: 30px; font-size: 13.5px; }
        .schema table { font-size: 13px; }
        .schema-name { font: 600 14px ui-monospace, "SF Mono", Menlo, monospace; color: var(--ink); margin-bottom: 8px; }
        .schema thead th { font-size: 12px; font-weight: 500; color: var(--ink3); padding-top: 0; }
        .schema td.k { width: 36px; padding-right: 8px; }
        .schema td.c { font: 500 13px/1.55 ui-monospace, "SF Mono", Menlo, monospace; white-space: nowrap; color: var(--ink); }
        .schema td.ty { font: 12.5px/1.6 ui-monospace, "SF Mono", Menlo, monospace; white-space: nowrap; color: var(--ink2); }
        .schema td.w { color: var(--ink2); }
        .key { display: inline-block; font-size: 10.5px; font-weight: 600; letter-spacing: 0.2px; padding: 0.5px 4.5px; border-radius: 3px; background: var(--accent-soft); color: var(--accent); }
        .key.k-fk, .key.k-index, .key.k-unique { background: var(--fill); color: var(--ink2); }
        .ref { display: block; font: 12.5px ui-monospace, "SF Mono", Menlo, monospace; color: var(--ink2); }
        .schema-note { font-size: 13px; line-height: 1.45; color: var(--ink2); margin: 9px 0 0; }
        .schema-rows { margin-top: 16px; overflow-x: auto; }
        .schema-rows-title { position: sticky; left: 0; font-size: 12px; color: var(--ink3); margin-bottom: 5px; }
        .schema-rows th { font: 400 12px ui-monospace, "SF Mono", Menlo, monospace; color: var(--ink3); padding: 3px 14px 5px 0; vertical-align: bottom; }
        .schema-rows td { font: 12.5px/1.5 ui-monospace, "SF Mono", Menlo, monospace; white-space: nowrap; padding: 5px 14px 5px 0; }
        \(BuildChapterPage.css)
        \(ApproachPage.css)
        \(CodeColours.css)
        """
}
