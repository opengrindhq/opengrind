"""A system design solution as one page to read. The build calls `build`, and the checker calls `problems`.

A solution is `chapter.html` next to `solution.yaml`: free HTML in five sections, with figures named in it and described as
data in the YAML. The result is plain HTML; the only thing a client adds is the stylesheet.
"""
import re
from html.parser import HTMLParser

import sd_figures as figs
import written_figures as written
from sd_figures import esc

QUESTION = "question"           # the question's picture, shown in a design lesson's first step
FIG_REF = re.compile(r"\{\{fig:([a-z][a-z0-9_-]*)\}\}")
NUM_REF = re.compile(r"\{\{([a-z][a-z0-9_]*)\}\}")
FIGURE_TAG = re.compile(r"<figure\b([^>]*)>(.*?)</figure>", re.S)
SECTION = re.compile(r'<section step="([1-5])">(.*?)</section>', re.S)
ATTR = re.compile(r'([a-z-]+)="([^"]*)"')

ALLOWED_TAGS = {
    "section", "h3", "h4", "p", "ul", "ol", "li", "b", "strong", "em", "i", "code", "pre", "br", "blockquote", "span", "div",
    "table", "thead", "tbody", "tr", "th", "td", "figure", "figcaption",
    # The exception: a drawing no kind of figure can make. Colours come from class names, like every figure.
    "svg", "g", "path", "rect", "circle", "line", "polygon", "polyline", "text", "tspan", "title",
}
ALLOWED_ATTRS = {
    "step", "class", "id", "colspan", "rowspan", "data-figure", "data-flow", "data-system", "data-estimates",
    "viewbox", "role", "aria-label", "d", "x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "width", "height", "points", "text-anchor", "dx", "dy", "transform",
}
ALLOWED_CLASSES = {
    "talk", "note", "good", "bad", "picked", "compare", "label", "wide", "steps", "sum", "sums", "key-idea",
    "box", "store", "fast", "queue", "client", "outside", "decision", "state", "end", "back", "rim", "name", "link", "async", "head", "life", "dot", "num", "edge", "tag", "left", "cross", "sd",
    "t-good", "t-bad", "t-accent", "t-muted",
}


def sections_of(html):
    return [(int(n), body) for n, body in SECTION.findall(html)]


def figure_id(attrs):
    a = dict(ATTR.findall(attrs))
    if "data-system" in attrs:
        return "system"
    return a.get("data-figure") or (f"flow-{a['data-flow']}" if "data-flow" in a else a.get("id"))


def _numbering(html):
    return {fid: i + 1 for i, fid in enumerate(figure_id(m.group(1)) or f"#{k}" for k, m in enumerate(FIGURE_TAG.finditer(html)))}


def _main_nodes(sol):
    return {n["id"]: n for n in sol["highLevel"]["diagram"]["nodes"]}


def _resolve_nodes(nodes, sol):
    """A figure may name a component of the whole system by its id alone; its label and shape come from there."""
    main = _main_nodes(sol)
    out = []
    for n in nodes:
        n = {"id": n} if isinstance(n, str) else n
        merged = {**main.get(n["id"], {}), **n}
        merged.setdefault("label", n["id"])
        out.append(merged)
    return out


def _system_layout(sol):
    d = sol["highLevel"]["diagram"]
    edges = [{k: v for k, v in e.items() if k != "label"} for e in d["edges"]]
    return figs.graph_layout(d["nodes"], edges, across=False, box=(138, 50), gap=40)


def _graph_layout(fig, sol):
    nodes = _resolve_nodes(fig["nodes"], sol)
    box = figs.fitted_box(nodes, tuple(fig.get("box", (142, 56) if any(n.get("kind") == "decision" for n in nodes) else (138, 48))))
    return nodes, figs.graph_layout(nodes, fig["edges"], across=fig.get("direction") == "across", box=box, gap=fig.get("gap", 40))


def _draw(fig, sol, values, texts):
    kind = fig["kind"]
    label = fig.get("caption", "")
    if kind == "graph":
        nodes, layout = _graph_layout(fig, sol)
        return figs.graph_svg(layout, nodes, label)
    if kind == "sequence":
        return figs.sequence_svg(_resolve_nodes(fig["actors"], sol), fig["messages"], label)
    if kind == "cells":
        return figs.cells_html(fig)
    if kind == "bars":
        return figs.bars_html(fig, values, texts)
    if kind == "schema":
        return figs.schema_html(fig)
    raise ValueError(f"unknown figure kind {kind}")


def _flow_html(flow, sol):
    main = _main_nodes(sol)
    messages = figs.flow_messages(flow)
    order = []
    for m in messages:
        for c in (m["from"], m.get("to") or m["from"]):
            if c not in order:
                order.append(c)
    return figs.sequence_svg([main[c] for c in order], messages, flow["title"])


def _flow_list(flow):
    items = "".join(f'<li value="{i + 1}">{_inline(m["text"])}</li>' for i, m in enumerate(flow["messages"]))
    return f'<ol class="steps">{items}</ol>'


def _estimates(kind, entries):
    if kind == "assumptions":
        rows = "".join(f'<tr><td>{_inline(e["label"])}</td><td class="n">{esc(e["text"])}</td></tr>' for e in entries if e["kind"] == "assumption")
        return f'<table class="numbers"><tbody>{rows}</tbody></table>'
    rows = "".join(f'<tr><td>{_inline(e["label"])}</td><td class="w">{esc(e["worked"])}</td><td class="n">{esc(e["text"])}</td></tr>' for e in entries if e["kind"] == "formula" and not e.get("aside"))
    return f'<table class="numbers worked"><tbody>{rows}</tbody></table>'


def _inline(text):
    parts = esc(text).split("`")
    return "".join(f"<code>{p}</code>" if i % 2 else p for i, p in enumerate(parts))


def build(html, sol, entries, phases, written_figures=None):
    """The five steps as finished HTML, for the app to show one at a time. `sol` has its {{estimates}} replaced already."""
    values = {e["id"]: e["value"] for e in entries}
    texts = {e["id"]: e["text"] for e in entries}
    units = {e["id"]: e.get("unit", "") for e in entries}
    numbers = _numbering(html)
    html = FIG_REF.sub(lambda m: f"Figure\u00a0{numbers[m.group(1)]}", html)
    html = NUM_REF.sub(lambda m: texts[m.group(1)], html)
    html = re.sub(r'<div data-estimates="(\w+)"></div>', lambda m: _estimates(m.group(1), entries), html)
    direct = written_figures is not None
    figures = {f["id"]: f for f in written_figures or [] if not f["id"].endswith("-map")}
    flows = {f["id"]: f for f in figures.values() if written.is_flow(f)} if direct else {f["id"]: f for f in sol["highLevel"]["flows"]}
    if not direct:
        figures = sol.get("figures", {})
    counter = {"n": 0}

    def expand(m):
        counter["n"] += 1
        n = counter["n"]
        attrs, inner = m.group(1), m.group(2)
        a = dict(ATTR.findall(attrs))
        after = ""
        if direct and "data-figure" in a:
            fig = figures[a["data-figure"]]
            drawing, caption = written.draw(fig, figures, values, texts, units=units), written.text(fig, fig.get("caption") or fig["title"], texts)
            if written.is_flow(fig):
                after = '<ol class="steps">' + ''.join(f'<li value="{i + 1}">{_inline(written.text(fig, message["detail"], texts))}</li>' for i, message in enumerate(written.body(fig)["messages"])) + '</ol>'
        elif "data-system" in attrs:
            drawing, caption = figs.graph_svg(_system_layout(sol), sol["highLevel"]["diagram"]["nodes"], "The whole system"), "The whole system"
        elif "data-flow" in a:
            flow = flows[a["data-flow"]]
            drawing, caption, after = _flow_html(flow, sol), flow["title"], _flow_list(flow)
        elif "data-figure" in a:
            fig = figures[a["data-figure"]]
            drawing, caption = _draw(fig, sol, values, texts), fig.get("caption", "")
        else:
            cap = re.search(r"<figcaption>(.*?)</figcaption>", inner, re.S)
            caption = cap.group(1) if cap else ""
            drawing = re.sub(r"<figcaption>.*?</figcaption>", "", inner, flags=re.S)
            return f'<figure class="table"><div class="plate">{drawing}</div><figcaption><b>Figure {n}.</b> {caption}</figcaption></figure>'
        return f'<figure{written.figure_attrs(drawing)}><div class="plate">{drawing}</div><figcaption><b>Figure {n}.</b> {esc(caption)}</figcaption></figure>{after}'

    html = FIGURE_TAG.sub(expand, html)
    bodies = {int(n): inner for n, inner in SECTION.findall(html)}
    steps = []
    for p in phases:
        head = (f'<p class="eyebrow">Step {p["step"]} · {esc(p["minutes"])}</p><h2>{esc(p["title"])}</h2>'
                f'<p class="lead"><strong>{esc(p["headline"])}</strong> {esc(p["advice"])}</p>')
        steps.append({"step": p["step"], "title": p["title"], "minutes": p["minutes"], "html": head + bodies.get(p["step"], "")})
    return {"steps": steps}


# Checks


class _Scan(HTMLParser):
    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.fails, self.stack, self.text = [], [], []

    def handle_starttag(self, tag, attrs):
        if tag not in ALLOWED_TAGS:
            self.fails.append(f"tag <{tag}> is not allowed")
        for name, value in attrs:
            if name.lower() not in ALLOWED_ATTRS:
                self.fails.append(f"<{tag}> has attribute {name}, which is not allowed")
            if name == "class":
                for c in (value or "").split():
                    if c not in ALLOWED_CLASSES:
                        self.fails.append(f"<{tag}> has class {c}, which the page does not style")
        if tag not in ("br", "path", "rect", "circle", "line", "polygon", "polyline"):
            self.stack.append(tag)

    def handle_startendtag(self, tag, attrs):
        self.handle_starttag(tag, attrs)
        if tag not in ("br", "path", "rect", "circle", "line", "polygon", "polyline"):
            self.stack.pop()

    def handle_endtag(self, tag):
        if not self.stack or self.stack[-1] != tag:
            self.fails.append(f"</{tag}> does not close the open tag ({self.stack[-1] if self.stack else 'none'})")
        else:
            self.stack.pop()

    def handle_data(self, data):
        self.text.append(data)


def _unknown_braces(html):
    """Braces the build fills in nothing for: `{{given.x}}` is a figure's own value, and only that figure can name it. Left in
    prose, the reader sees the braces."""
    return [f"{m.group(0)} is not a figure or an estimate: prose can't name a figure's given value, write it out"
            for m in re.finditer(r"\{\{[^{}]*\}\}", html) if not (FIG_REF.fullmatch(m.group(0)) or NUM_REF.fullmatch(m.group(0)))]


def problems(html, sol, entries, outside, math, track="hld", written_figures=None):
    """What is wrong with a chapter and its figures. The figures are drawn here, so what is checked is what is published."""
    if written_figures is not None:
        return _written_problems(html, entries, outside, math, track, written_figures)
    fails = []
    known = {e["id"] for e in entries}
    figures = sol.get("figures", {})
    flows = {f["id"]: f for f in sol["highLevel"]["flows"]}
    scan = _Scan()
    scan.feed(html)
    fails += scan.fails
    if scan.stack:
        fails.append(f"tags left open: {scan.stack}")
    text = " ".join(scan.text)
    for pattern, why in ((outside, "mentions or links an outside site"), (math, "math markup; write plain text or backticks")):
        found = pattern.search(text)
        if found:
            fails.append(f"chapter.html: {why} ({found.group(0)})")
    steps = [n for n, _ in sections_of(html)]
    if steps != [1, 2, 3, 4, 5]:
        fails.append(f'chapter.html needs <section step="1"> to step="5" in order, found {steps}')
    ids = [figure_id(m.group(1)) for m in FIGURE_TAG.finditer(html)]
    if None in ids:
        fails.append("a <figure> names no data-figure, data-flow, data-system or id")
    for fid in ids:
        if fid is None:
            continue
        if ids.count(fid) > 1:
            fails.append(f"figure {fid} appears twice")
    for m in FIGURE_TAG.finditer(html):
        a = dict(ATTR.findall(m.group(1)))
        if "data-figure" in a and a["data-figure"] not in figures:
            fails.append(f"figure {a['data-figure']} is not in solution.yaml")
        if "data-flow" in a and a["data-flow"] not in flows:
            fails.append(f"flow {a['data-flow']} is not in solution.yaml")
    for name in figures:
        if name not in ids:
            fails.append(f"figure {name} is in solution.yaml but not in the chapter")
    for ref in FIG_REF.findall(html):
        if ref not in ids:
            fails.append(f"{{{{fig:{ref}}}}} names no figure")
    for ref in NUM_REF.findall(html):
        if ref not in known:
            fails.append(f"{{{{{ref}}}}} is not an assumption or formula")
    fails += _unknown_braces(html)
    for fid in ids:
        if fid and f"{{{{fig:{fid}}}}}" not in html:
            fails.append(f"no sentence introduces figure {fid}: say {{{{fig:{fid}}}}}")
    texts = {e["id"]: e["text"] for e in entries}
    read = re.sub(r"<[^>]+>", " ", NUM_REF.sub(lambda m: texts.get(m.group(1), m.group(1)), FIG_REF.sub("Figure 1", html)))
    for repeat in re.findall(r"\b(\w{2,}) \1\b", read):
        fails.append(f"the words '{repeat} {repeat}' follow each other, usually an estimate that already has its unit")
    fails += (_ml_standard_problems if track == "ml" else _standard_problems)(html, sol, figures, flows, read)
    for flow_id, flow in flows.items():
        fails += [f"flow {flow_id}: {p}" for p in _width_problems(_flow_html(flow, sol))]
    for name, fig in figures.items():
        if fig["kind"] in ("graph", "sequence"):
            fails += [f"figure {name}: {p}" for p in _width_problems(_draw(fig, sol, {}, {}))]
    for problem in figs.layout_problems(_system_layout(sol)):
        fails.append(f"whole system: {problem}")
    for name, fig in figures.items():
        fails += [f"figure {name}: {p}" for p in _figure_problems(fig, sol, known)]
    return fails


def _written_problems(html, entries, outside, math, track, written_figures):
    """Chapter checks for figures that stay in format 1 all the way to their drawing."""
    figures = {f["id"]: f for f in written_figures if not f["id"].endswith("-map")}
    fails, known = [], {entry["id"] for entry in entries}
    scan = _Scan()
    scan.feed(html)
    fails += scan.fails
    if scan.stack:
        fails.append(f"tags left open: {scan.stack}")
    text = " ".join(scan.text)
    for pattern, why in ((outside, "mentions or links an outside site"), (math, "math markup; write plain text or backticks")):
        found = pattern.search(text)
        if found:
            fails.append(f"chapter.html: {why} ({found.group(0)})")
    steps = [number for number, _ in sections_of(html)]
    if steps != [1, 2, 3, 4, 5]:
        fails.append(f'chapter.html needs <section step="1"> to step="5" in order, found {steps}')
    tags = [(dict(ATTR.findall(match.group(1))), figure_id(match.group(1))) for match in FIGURE_TAG.finditer(html)]
    ids = [fid for _, fid in tags]
    if None in ids:
        fails.append("a <figure> names no data-figure or id")
    direct_ids = {attrs["data-figure"] for attrs, _ in tags if "data-figure" in attrs}
    for fid in {fid for fid in ids if fid}:
        if ids.count(fid) > 1:
            fails.append(f"figure {fid} appears twice")
        if fid in direct_ids and fid not in figures:
            fails.append(f"figure {fid} is not in figures.yaml")
        elif fid in direct_ids and f"{{{{fig:{fid}}}}}" not in html:
            fails.append(f"no sentence introduces figure {fid}: say {{{{fig:{fid}}}}}")
    for fid in figures:
        # The question's picture is for the lesson's first step; the chapter may leave it out (question-figures.json ids.question).
        if fid not in ids and fid != QUESTION:
            fails.append(f"figure {fid} is in figures.yaml but not in the chapter")
    for fid in FIG_REF.findall(html):
        if fid not in ids:
            fails.append(f"{{{{fig:{fid}}}}} names no figure")
    for name in NUM_REF.findall(html):
        if name not in known:
            fails.append(f"{{{{{name}}}}} is not an assumption or formula")
    fails += _unknown_braces(html)
    values = {entry["id"]: entry["value"] for entry in entries}
    texts = {entry["id"]: entry["text"] for entry in entries}
    units = {entry["id"]: entry.get("unit", "") for entry in entries}
    by_step = dict(sections_of(html))
    needed = ["diagram"] + [fig["id"] for fig in figures.values() if written.is_flow(fig)]
    for fid in needed:
        if f'data-figure="{fid}"' not in by_step.get(3, ""):
            fails.append(f"step 3 needs figure {fid}")
    # The chapter standard (the ML standard, docs/catalog-format.md for HLD) holds whatever file the figures are in; a
    # format-1 figure is read by its form and style, and the caller has checked the whole system and its flows above.
    read = re.sub(r"<[^>]+>", " ", NUM_REF.sub(lambda m: texts.get(m.group(1), m.group(1)), FIG_REF.sub("Figure 1", html)))
    kinds = {fid: {"kind": written_kind(fig)} for fid, fig in figures.items()}
    fails += (_ml_standard_problems if track == "ml" else _standard_problems)(html, None, kinds, {}, read, written_figures=True)
    for name, fig in figures.items():
        try:
            fails += [f"figure {name}: {problem}" for problem in written.drawing_problems(fig, figures, values, texts, units=units)]
        except (KeyError, ValueError, IndexError) as error:
            fails.append(f"figure {name}: cannot be drawn ({error})")
    return fails


def written_kind(fig):
    """A format-1 figure as the older kind the standard names: tables are a schema, a chart is bars (or bands, when it lays
    spans along an axis), a row is cells, any other network is a graph, and a sequence stays one."""
    if fig["form"] == "network":
        return "schema" if written.body(fig).get("style") == "tables" else "graph"
    if fig["form"] == "chart" and written.body(fig).get("bands"):
        return "bands"
    return {"chart": "bars", "row": "cells"}.get(fig["form"], fig["form"])


def _standard_problems(html, sol, figures, flows, read, written_figures=False):
    """The standard every solution is held to (docs/catalog-format.md): what a reader can count on finding."""
    fails = []
    steps = dict(sections_of(html))
    drawn = {name for name, fig in figures.items()}
    used = re.findall(r'data-figure="([^"]+)"', html)
    kinds = [figures[n]["kind"] for n in used if n in figures]
    words = len(read.split())
    if words < 1500:
        fails.append(f"the chapter is {words} words; a solution explains, so at least 1500")
    if len(FIGURE_TAG.findall(html)) < 12:
        fails.append(f"the chapter has {len(FIGURE_TAG.findall(html))} figures and tables, at least 12")
    if steps.get(1, "").count('class="talk"') < 3:
        fails.append("step 1 needs at least 3 questions to the interviewer, as talk blocks")
    two = steps.get(2, "")
    for needed, why in (('data-estimates="assumptions"', "the assumptions"), ('data-estimates="sums"', "the worked sums"), ("<pre>", "the API as code")):
        if needed not in two:
            fails.append(f"step 2 needs {why}")
    in_two = [figures[n]["kind"] for n in re.findall(r'data-figure="([^"]+)"', two) if n in figures]
    # The estimates drawn to scale: bars, or bands whose ends are estimates; and the data as a schema.
    if not {"bars", "bands"} & set(in_two):
        fails.append("step 2 needs a bars figure (or bands) of the estimates that stand out")
    if "schema" not in in_two:
        fails.append("step 2 needs a schema figure")
    three = steps.get(3, "")
    if not written_figures and "data-system" not in three:
        fails.append("step 3 needs the whole system")
    for key, flow in flows.items():
        if f'data-flow="{key}"' not in three:
            fails.append(f"step 3 needs flow {key}")
    dives = re.split(r"<h3>", steps.get(4, ""))[1:]
    if len(dives) < 2:
        fails.append("step 4 needs at least 2 deep dives, each under an h3")
    fails += _dive_problems(dives, figures)
    fails += _wrap_up_problems(steps.get(5, ""))
    return fails


def _dive_problems(dives, figures):
    """A deep dive: the problem, a diagram, the options compared, what we choose, a follow-up, and what can still go wrong."""
    fails = []
    for dive in dives:
        title = re.sub(r"<.*", "", dive, flags=re.S)[:40]
        names = re.findall(r'data-figure="([^"]+)"', dive)
        if not any(figures.get(n, {}).get("kind") in ("graph", "sequence", "cells", "bars", "bands", "picture") for n in names) and "<svg" not in dive:
            fails.append(f"deep dive '{title}' needs a diagram")
        if 'class="compare"' not in dive:
            fails.append(f"deep dive '{title}' needs a table comparing its options")
        if "We choose" not in dive:
            fails.append(f"deep dive '{title}' must say what we choose, and why")
        if 'class="talk"' not in dive:
            fails.append(f"deep dive '{title}' needs a follow-up from the interviewer")
        if "<ul>" not in re.sub(r"<table.*?</table>", "", dive, flags=re.S):
            fails.append(f"deep dive '{title}' must say what can still go wrong")
    return fails


def _wrap_up_problems(five):
    fails = []
    if 'class="compare"' not in five:
        fails.append("step 5 needs a table of what breaks first, how you would see it, and what you would do")
    for heading in ("The trade-offs we made", "What we would watch", "What we would build next"):
        if heading not in five:
            fails.append(f"step 5 needs '{heading}'")
    return fails


def _ml_standard_problems(html, sol, figures, flows, read, written_figures=False):
    """The standard an ML system design solution is held to: the same reading bar as HLD, with the
    deep dives where an ML round goes deep (labels, features, the model, evaluation) instead of in one step. With written
    figures, `figures` holds each one's older kind, and the whole system and its flows are checked by the caller."""
    fails = []
    steps = dict(sections_of(html))

    def kinds(step):
        return [figures[n]["kind"] for n in re.findall(r'data-figure="([^"]+)"', steps.get(step, "")) if n in figures]

    def tables(step):
        return len(re.findall(r'<figure id="', steps.get(step, "")))

    words = len(read.split())
    if words < 1500:
        fails.append(f"the chapter is {words} words; a solution explains, so at least 1500")
    if len(FIGURE_TAG.findall(html)) < 12:
        fails.append(f"the chapter has {len(FIGURE_TAG.findall(html))} figures and tables, at least 12")
    one = steps.get(1, "")
    if one.count('class="talk"') < 3:
        fails.append("step 1 needs at least 3 questions to the interviewer, as talk blocks")
    for needed, why in (('data-estimates="assumptions"', "the assumptions"), ('data-estimates="sums"', "the worked sums")):
        if needed not in one:
            fails.append(f"step 1 needs {why}")
    if tables(1) < 2:
        fails.append("step 1 needs two tables of its own: the goal turned into a label, and the metrics offline and online")
    if "schema" not in kinds(2):
        fails.append("step 2 needs a schema figure: what one training example holds")
    if not {"graph", "picture"} & set(kinds(2)):
        fails.append("step 2 needs a graph or a picture figure: how logs become labels and features, in batch and at request time")
    three = steps.get(3, "")
    if not written_figures and "data-system" not in three:
        fails.append("step 3 needs the whole system")
    for key in flows:
        if f'data-flow="{key}"' not in three:
            fails.append(f"step 3 needs flow {key}")
    dives = [d for step in (2, 3, 4) for d in re.split(r"<h3>", steps.get(step, ""))[1:]]
    if len(dives) < 3:
        fails.append("steps 2 to 4 need at least 3 deep dives between them, each under an h3")
    for step, what in ((2, "data or the features"), (3, "the model")):
        if "<h3>" not in steps.get(step, ""):
            fails.append(f"step {step} needs a deep dive on {what}, under an h3")
    fails += _dive_problems(dives, figures)
    if 'class="compare"' not in re.sub(r"<h3>.*", "", steps.get(4, ""), flags=re.S):
        fails.append("step 4 needs a table of the offline metrics and the experiment, before its deep dives")
    fails += _wrap_up_problems(steps.get(5, ""))
    return fails


def _width_problems(svg):
    """A drawing wider than the page has its text shrunk, so it fails here while it is cheap to fix."""
    width = float(re.search(r'viewBox="0 0 ([0-9.]+)', svg).group(1))
    return [f"is {width:.0f} wide, over 680: its text would shrink. Shorten its labels or show fewer things."] if width > 680 else []


def _figure_problems(fig, sol, known):
    fails, kind = [], fig["kind"]
    if kind == "graph":
        nodes, layout = _graph_layout(fig, sol)
        ids = {n["id"] for n in nodes}
        for e in fig["edges"]:
            if e["from"] not in ids or e["to"] not in ids:
                fails.append(f"edge {e['from']} -> {e['to']} names a node that is not in the figure")
        fails += figs.layout_problems(layout)
    elif kind == "sequence":
        actors = {(a if isinstance(a, str) else a["id"]) for a in fig["actors"]}
        for m in fig["messages"]:
            for end in (m["from"], m.get("to") or m["from"]):
                if end not in actors:
                    fails.append(f"message names {end}, who is not an actor")
    elif kind == "bars":
        for b in fig["bars"]:
            if b["value"] not in known:
                fails.append(f"bar {b['label']}: {b['value']} is not an assumption or formula")
    elif kind == "schema":
        columns = {(t["name"], c["name"]) for t in fig["tables"] for c in t["columns"]}
        for t in fig["tables"]:
            for c in t["columns"]:
                if c.get("ref"):
                    target = tuple(c["ref"].split(".", 1))
                    if target not in columns:
                        fails.append(f"{t['name']}.{c['name']} refers to {c['ref']}, which is not in the figure")
            for r in t.get("rows", []):
                if len(r) != len(t["columns"]):
                    fails.append(f"{t['name']}: a sample row has {len(r)} values for {len(t['columns'])} columns")
    return fails
