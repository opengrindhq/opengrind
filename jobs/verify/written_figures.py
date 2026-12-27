"""Draw format-1 question figures for reading chapters without first turning them into the retired page shapes."""
import atexit
import copy
import hashlib
import json
import os
import pathlib
import re
import shutil
import subprocess
import threading

import figure_format as ff
import sd_figures as figs


GIVEN = re.compile(r"\{\{given\.([A-Za-z_][A-Za-z0-9_]*)((?:\[-?\d+\])*)\}\}")
ESTIMATE = re.compile(r"\{\{([a-z][a-z0-9_]*)\}\}")


SKETCH = pathlib.Path(__file__).with_name("sketch.mjs")
_drawer = None
_drawer_lock = threading.Lock()  # checks run questions in threads; the one drawer answers one request at a time
_sketches = {}


def _own_drawer():
    """A forked worker starts a drawer of its own: two processes reading one drawer's answers get each other's."""
    global _drawer, _drawer_lock
    _drawer, _drawer_lock = None, threading.Lock()


os.register_at_fork(after_in_child=_own_drawer)


def sketch(fig, at=None, values=None, figures=(), wide=False, label=None, facts=None, words=False):
    """A figure drawn as the board draws it, by the board's own engine (sketch.mjs): {svg, width, stages, problems}. Every
    stage in one SVG, an element shown at some stages only tagged with data-in and data-out (docs/mac/modules/board.md, the
    reading page); with at, a reveal group's id, the figure as it stands at that group, in the whole figure's frame; wide, for a
    page with no map beside it, lets a figure be wider than the text's column.
    With words, the drawing is named by the figure's own caption, and the answer has its caption and alt too, their values
    filled in as the picture's are; one that can't be filled is a problem, with no svg.
    One Node process serves the whole run; a figure drawn once is not drawn again."""
    global _drawer
    request = {"figure": fig, "id": "f" + hashlib.sha1(json.dumps([fig, at] + [True] * wide, sort_keys=True).encode()).hexdigest()[:8],
               **({"words": True} if words else {"label": label or text(fig, fig.get("caption") or fig.get("title") or fig["id"], (values or {}).get("estimateTexts") or {})}), **({"at": at} if at else {}), **({"wide": True} if wide else {}),
               **({"values": values} if values else {}), **({"figures": list(figures)} if figures else {}),
               **({"facts": facts} if facts else {})}
    key = json.dumps(request, sort_keys=True)
    if key in _sketches:
        return _sketches[key]
    with _drawer_lock:
        if key in _sketches:
            return _sketches[key]
        if _drawer is None:
            node = shutil.which("node")
            if not node:
                raise RuntimeError("drawing a system diagram for the reading page needs Node 22 or later on PATH")
            _drawer = subprocess.Popen([node, str(SKETCH)], stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True, encoding="utf-8")
            atexit.register(_drawer.kill)
        _drawer.stdin.write(json.dumps(request) + "\n")
        _drawer.stdin.flush()
        line = _drawer.stdout.readline()
        if not line:
            raise RuntimeError(f"{SKETCH.name} stopped without drawing {fig['id']}")
        _sketches[key] = json.loads(line)
        return _sketches[key]


def sketch_run(board, fig=None, run=None, label=None, words=False):
    """A run drawn at every step by the board's own engine (page/run.js): {svg, width, stages, problems}, each step a stage of
    one SVG as sketch gives them. board is what the board reads for the question (build.board_of: its facts, figures and
    recorded runs). fig, a written figure bound to a run (data.run); without it, run, {solution, test}: the run view code makes
    by rule. words, for a written figure: as sketch takes it."""
    global _drawer
    if fig is None and run is None:
        raise ValueError("sketch_run needs a figure bound to a run, or a run")
    key_of = fig if fig is not None else run
    request = {"id": "r" + hashlib.sha1(json.dumps([key_of, board.get("facts", {}).get("example")], sort_keys=True).encode()).hexdigest()[:8],
               **({"words": True} if words else {"label": label or (fig or {}).get("caption") or (fig or {}).get("title") or (fig or run).get("id") or run["solution"]}),
               "facts": board.get("facts") or {}, "runs": board.get("runs") or [], "figures": board.get("figures") or [],
               **({"values": board["values"]} if board.get("values") else {}),
               **({"figure": fig} if fig is not None else {"run": run})}
    key = json.dumps(request, sort_keys=True)
    if key in _sketches:
        return _sketches[key]
    with _drawer_lock:
        if _drawer is None:
            node = shutil.which("node")
            if not node:
                raise RuntimeError("drawing a run for the reading page needs Node 22 or later on PATH")
            _drawer = subprocess.Popen([node, str(SKETCH)], stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True, encoding="utf-8")
            atexit.register(_drawer.kill)
        _drawer.stdin.write(json.dumps(request) + "\n")
        _drawer.stdin.flush()
        line = _drawer.stdout.readline()
        if not line:
            raise RuntimeError(f"{SKETCH.name} stopped without drawing a run")
        _sketches[key] = json.loads(line)
        return _sketches[key]


def figure_attrs(drawing):
    """A figure drawn in the sketch look is as wide as its drawing, past the text column where the window has room."""
    match = re.match(r'<svg class="sd sketch"[^>]*style="max-width:(\d+)px', drawing)
    return f' class="sketch" style="--w:{match.group(1)}px"' if match else ""


def body(fig):
    return fig[fig["form"]]


def engine_drawn(fig):
    """Whether the reading page draws this figure with the board's own engine (sketch.mjs): a grid, a tree, the whole
    system, a ring of places (a ring whose nodes are places and keys, formats/figure.json layout.ring), a question
    picture (a flow with a node of kind unknown, layout.question), and any figure that names its look or changes between
    stages."""
    if fig["form"] in ("grid", "tree") or "look" in fig or staged(fig):
        return True
    if fig["form"] != "network":
        return False
    style = body(fig).get("style")
    kinds = {n.get("kind") for n in body(fig).get("nodes", [])}
    return style == "system" or (style == "ring" and bool(kinds & {"place", "key"})) or (style == "flow" and "unknown" in kinds)


def as_written(fig):
    """Whether the engine draws the figure as written: one that names its look or changes between stages. The engine reads
    data.given at each stage and the estimates itself, so a bar keeps its number and a value a stage changes is still a
    placeholder; a part's of reads the question's other figures."""
    return "look" in fig or staged(fig)


def _as_written(fig, figures, values, texts, at=None, wide=False):
    others = [f for f in figures.values() if f is not fig and f.get("form") == "network"] if '"of"' in json.dumps(fig) else []
    return sketch(fig, at, {"estimates": values or {}, "estimateTexts": texts or {}}, others, wide)


def staged(fig):
    """Whether a figure changes between its stages: a group that drops parts or changes values (formats/figure.json reveal)."""
    groups = [g for f in fig.get("figures", [fig]) for g in f.get("reveal", [])]
    return any(g.get("drop") or g.get("given") for g in groups)


def is_flow(fig):
    seq = fig.get("sequence") or {}
    return fig.get("form") == "sequence" and seq.get("numbered") is True and all(m.get("detail") for m in seq.get("messages", []))


def _text(value):
    if isinstance(value, bool):
        return "true" if value else "false"
    if value is None:
        return ""
    return str(int(value)) if isinstance(value, float) and value.is_integer() else str(value)


def _shown(node, given):
    def replace(match):
        value = given[match.group(1)]
        for index in re.findall(r"\[(-?\d+)\]", match.group(2)):
            value = value[int(index)]
        return _text(value)
    if isinstance(node, str):
        return GIVEN.sub(replace, node)
    if isinstance(node, list):
        return [_shown(value, given) for value in node]
    if isinstance(node, dict):
        return {key: _shown(value, given) for key, value in node.items()}
    return node


def _values(fig):
    data = fig.get("data") or {}
    given = data.get("given") or {}
    derive = data.get("derive")
    return {**given, **ff.derived({"given": given, "derive": derive})} if derive else given


def render(text, estimates):
    return ESTIMATE.sub(lambda match: estimates.get(match.group(1), match.group(0)), text)


def text(fig, value, estimates):
    return render(_shown(value, _values(fig)), estimates)


def _final_values(fig):
    """The values a figure ends on: its own, with those its groups change."""
    values = dict(_values(fig))
    for group in fig.get("reveal", []):
        values.update(group.get("given") or {})
    return values


def _nodes(nodes, diagram):
    main = {node["id"]: _shown(node, _final_values(diagram)) for node in body(diagram).get("nodes", [])} if diagram else {}
    out = []
    for node in nodes:
        node = {"id": node} if isinstance(node, str) else node
        merged = {**main.get(node["id"], {}), **node}
        merged.setdefault("label", merged["id"])
        if merged.get("hover") and not merged.get("note"):
            merged["note"] = merged["hover"]
        out.append(merged)
    return out


def _graph(fig, diagram):
    graph = body(fig)
    nodes = _nodes(graph["nodes"], diagram)
    box = figs.fitted_box(nodes, (142, 56) if any(node.get("kind") == "decision" for node in nodes) else (138, 48))
    return nodes, figs.graph_layout(nodes, graph.get("edges", []), across=graph.get("direction") == "across", box=box, gap=40)


def _messages(sequence, numbered=False):
    frames = {frame["id"]: frame["label"] for frame in sequence.get("frames", [])}
    out = []
    for index, message in enumerate(sequence["messages"]):
        message = dict(message)
        if message.pop("lost", False):
            message["fail"] = True
        if message.get("frame"):
            message["group"] = frames[message.pop("frame")]
        if numbered:
            message["number"] = index + 1
        out.append(message)
    return out


def _classes(fig):
    groups = {group["id"]: group.get("stage") for group in fig.get("reveal", [])}
    classes = []
    for node in body(fig)["nodes"]:
        item = {"name": node.get("label", node["id"])}
        if node.get("layer") is not None:
            item["row"] = node["layer"]
        if node.get("kind"):
            item["stereotype"] = node["kind"]
        if node.get("reveal") in groups and groups[node["reveal"]]:
            item["stage"] = groups[node["reveal"]]
        for part in node.get("compartments", []):
            item[part["title"]] = [({"text": line["text"], "stage": groups.get(line.get("reveal"))} if groups.get(line.get("reveal")) else line["text"])
                                   for line in part["lines"]]
        classes.append(item)
    labels = {node["id"]: node.get("label", node["id"]) for node in body(fig)["nodes"]}
    relations = [{**edge, "from": labels[edge["from"]], "to": labels[edge["to"]]} for edge in body(fig).get("edges", [])]
    return classes, relations


def _tables(fig):
    tables = []
    for node in body(fig)["nodes"]:
        parts = node.get("compartments", [])
        columns = next((part for part in parts if "columns" not in part), {"lines": []})
        rows = next((part for part in parts if "columns" in part), None)
        table = {"name": node.get("label", node["id"]), "columns": []}
        if node.get("note"):
            table["note"] = node["note"]
        for line in columns["lines"]:
            column = {"name": line["text"]}
            if line.get("sub"):
                column["type"] = line["sub"]
            if line.get("badge"):
                column["key"] = line["badge"]
            column.update({key: line[key] for key in ("ref", "note") if key in line})
            table["columns"].append(column)
        if rows:
            table["rows"] = [line["cells"] for line in rows["lines"]]
            table["row_columns"] = rows["columns"]
        tables.append(table)
    return tables


def _row(fig):
    rows = []
    for strip in body(fig)["strips"]:
        row = {"cells": [{"text": cell.get("text", ""), **{key: cell[key] for key in ("sub", "tone") if key in cell}} for cell in strip["cells"]]}
        for key in ("label", "then"):
            if strip.get(key):
                row[key] = strip[key]
        rows.append(row)
    return {"rows": rows}


def draw(fig, figures, values, texts, build=False, units=None, at=None, wide=False):
    """The written figure itself is the drawing input; no legacy page figure is made. at, a reveal group's id: the figure as it
    stands at that group, which only the board's own engine draws (a figure that names its look or changes between stages).
    wide: such a figure may be wider than the text's column (sketch)."""
    if as_written(fig):
        drawn = _as_written(fig, figures, values, texts, at, wide)
        if not drawn["svg"]:
            raise ValueError(f"figure {fig['id']}: " + "; ".join(drawn["problems"]))
        return drawn["svg"]
    fig = _shown(copy.deepcopy(fig), _values(fig))
    if fig["form"] != "chart":
        fig = _estimate_text(fig, texts)
    diagram = figures.get("diagram")
    caption = fig.get("caption") or fig["title"]
    style = body(fig).get("style") if fig["form"] == "network" else None
    if at is not None and not engine_drawn(fig):
        raise ValueError(f"figure {fig['id']}: only a figure with a look or stages is drawn at one group; give it a look")
    if engine_drawn(fig):   # drawn by the board's own engine
        drawn = sketch(fig, at)
        if not drawn["svg"]:
            raise ValueError(f"figure {fig['id']}: " + "; ".join(drawn["problems"]))
        return drawn["svg"]
    if fig["form"] == "network" and style == "flow":
        nodes, layout = _graph(fig, diagram)
        return figs.graph_svg(layout, nodes, caption)
    if fig["form"] == "network" and style == "states":
        states = [{key: node[key] for key in ("id", "label", "tone", "start") if key in node} for node in body(fig)["nodes"]]
        layout = figs.states_layout(states, body(fig).get("edges", []))
        return figs.states_svg(layout, states, caption)
    if fig["form"] == "network" and style == "classes":
        classes, relations = _classes(fig)
        return figs.classes_svg(figs.classes_layout(classes, relations), classes, caption)
    if fig["form"] == "network" and style == "tables":
        return figs.schema_html({"tables": _tables(fig)})
    if fig["form"] == "sequence":
        sequence = body(fig)
        args = {"min_bar": 18, "self_tail": 10, "pad": 14, "lift": 2, "clear_lives": True, "entry_bar": False, "foot": 12} if build else {}
        return figs.sequence_svg(_nodes(sequence["actors"], diagram), _messages(sequence, is_flow(fig)), caption, **args)
    if fig["form"] == "row":
        return figs.cells_html(_row(fig))
    if fig["form"] == "chart" and body(fig).get("bands"):
        return figs.bands_svg(_bands_layout(fig, values, texts, units)[0], caption)
    if fig["form"] == "chart":
        # A bar's value stays its estimate's name, for its length; its label is words, so an estimate in it is filled in.
        bars = [{"label": render(point["label"], texts), "value":re.fullmatch(r"\{\{([a-z][a-z0-9_]*)\}\}", point["value"]).group(1),
                 **({"tone": point["tone"]} if point.get("tone") else {})}
                for series in body(fig)["series"] for point in series["points"]]
        return figs.bars_html({"bars": bars}, values, texts)
    raise ValueError(f"no reading-page drawing for {fig['form']} {style or ''}".rstrip())


def drawing_problems(fig, figures, values, texts, build=False, units=None):
    """The chapter's readable-drawing checks over the same direct input it publishes."""
    if as_written(fig):
        return _as_written(fig, figures, values, texts)["problems"]
    fig = _shown(copy.deepcopy(fig), _values(fig))
    if fig["form"] != "chart":
        fig = _estimate_text(fig, texts)
    diagram = figures.get("diagram")
    style = body(fig).get("style") if fig["form"] == "network" else None
    if engine_drawn(fig):
        return sketch(fig)["problems"]
    if fig["form"] == "network" and style == "flow":
        _, layout = _graph(fig, diagram)
        return figs.layout_problems(layout) + _wide(layout["size"][0])
    if fig["form"] == "network" and style == "states":
        states = [{key: node[key] for key in ("id", "label", "tone", "start") if key in node} for node in body(fig)["nodes"]]
        layout = figs.states_layout(states, body(fig).get("edges", []))
        return figs.layout_problems(layout) + _wide(layout["size"][0])
    if fig["form"] == "network" and style == "classes":
        classes, relations = _classes(fig)
        layout = figs.classes_layout(classes, relations)
        return figs.classes_problems(layout) + _wide(layout["size"][0])
    if fig["form"] == "sequence":
        return _width(draw(fig, figures, values, texts, build))
    if fig["form"] == "chart":
        return _chart_problems(fig, values, texts, units)
    return []


def _wide(width):
    return [f"is {width:.0f} wide, over 680: its text would shrink. Shorten its labels or show fewer things."] if width > 680 else []


def _width(html):
    match = re.search(r'viewBox="0 0 ([0-9.]+)', html)
    return _wide(float(match.group(1))) if match else []


def _estimate_text(node, estimates):
    if isinstance(node, str):
        return render(node, estimates)
    if isinstance(node, list):
        return [_estimate_text(value, estimates) for value in node]
    if isinstance(node, dict):
        return {key: _estimate_text(value, estimates) for key, value in node.items()}
    return node


# A chart is drawn on the reading page as bars (series of kind bars, one estimate each) or as bands (spans along one axis
# of kind number or time). A grid, a tree, the whole system, a ring of places and a question picture are drawn by the board's
# own engine (sketch.mjs).

ENDLESS = re.compile(r"^[-\u2212]?\u221e$")
TIME = re.compile(r"^(?:(\d{4})-(\d{2})-(\d{2}))?[ T]?(?:(\d{1,2}):(\d{2})(?::(\d{2}(?:\.\d+)?))?)?$")


def time_of(text):
    """Seconds from the written time, as the board reads one (a date, a time of day, or both); None when it is neither."""
    m = TIME.match(text)
    if not m or not (m.group(1) or m.group(4)):
        return None
    import datetime
    day = (datetime.date(int(m.group(1)), int(m.group(2)), int(m.group(3))) - datetime.date(1970, 1, 1)).days * 86400 if m.group(1) else 0
    return day + (int(m.group(4)) * 3600 + int(m.group(5)) * 60 + float(m.group(6) or 0) if m.group(4) else 0)


def _chart_problems(fig, values, texts, units):
    chart = body(fig)
    series, bands = chart.get("series") or [], chart.get("bands") or []
    if series and bands:
        return ["a chart is bars or bands on the reading page, not both: split it into two figures"]
    if series:
        kinds = sorted({s.get("kind") for s in series} - {"bars"})
        if kinds:
            return [f"the reading page draws a chart's series only as bars, not {', '.join(map(str, kinds))}"]
        return []
    if not bands:
        return ["a chart needs bars or bands"]
    try:
        layout, problems = _bands_layout(fig, values, texts, units)
    except ValueError as error:
        return [str(error)]
    return problems + layout["problems"] + _wide(layout["width"])


def _bands_layout(fig, values, texts, units):
    """The figure's bands with every end read as a place on the axis, and what stops it being read on the page."""
    chart = body(_shown(copy.deepcopy(fig), _values(fig)))
    kind = (chart.get("x") or {}).get("kind") or "number"
    if kind not in ("number", "time"):
        raise ValueError(f"bands need an x axis of kind number or time, not {kind}")
    units = units or {}
    seen_units, problems = set(), []

    def place(raw):
        text = str(raw).strip() if raw is not None else ""
        if text in ("", "null") or ENDLESS.match(text):
            return None
        whole = re.fullmatch(r"\{\{([a-z][a-z0-9_]*)\}\}", text)
        if whole:
            name = whole.group(1)
            if name not in values:
                raise ValueError(f"{text} is not an estimate")
            seen_units.add(units.get(name, ""))
            return float(values[name])
        if kind == "time":
            seconds = time_of(text)
            if seconds is None:
                raise ValueError(f"{text} is not a time")
            return {"at": seconds, "text": text}
        try:
            return float(text)
        except ValueError:
            raise ValueError(f"{text} is not a number") from None

    bands = []
    for band in chart["bands"]:
        spans = []
        for span in band.get("spans", []):
            start, end = place(span.get("start")), place(span.get("end"))
            if start is not None and end is not None:
                a, z = (start["at"] if isinstance(start, dict) else start), (end["at"] if isinstance(end, dict) else end)
                if z < a:
                    problems.append(f'the span "{span.get("label", "")}" ends before it starts')
            spans.append({"start": start, "end": end, "label": render(span["label"], texts) if span.get("label") else "",
                          "tone": span.get("tone")})
        bands.append({"label": render(band["label"], texts) if band.get("label") else "", "tone": band.get("tone"),
                      "ends": band.get("ends"), "spans": spans})
    named = {u for u in seen_units if u}
    if len(named) > 1:
        problems.append(f"its spans' ends are estimates in different units ({', '.join(sorted(named))}): one axis takes one unit")
    # The ticks are bare numbers, as the board writes them; the axis's label names the unit, once, for both.
    axis_label = (chart.get("x") or {}).get("label")
    if named and kind == "number" and not axis_label:
        problems.append(f"name the axis with its unit ({named.pop()}): the ticks are bare numbers on the page and the board")
    return figs.bands_layout(bands, kind, None, render(axis_label, texts) if axis_label else None), problems
