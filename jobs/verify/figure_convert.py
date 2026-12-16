"""The catalog's stored figures in format 1: what the board's page reads, built from the data the reading pages
draw today. Written from formats/figure.json's converting rules; where the old data leaves a choice they don't name, the
choice is said beside the code that makes it.

    convert(old, fid, ctx)        one stored figure, as a figure or a scene of format 1
    question_figures(folder)      every stored figure of one question folder, converted, in the order the question names them
    question_context(folder)      what figure_format.problems needs to know of that question to check them
    menu(figures)                 the board's menu of a question (figure.json engine.menu): what the sheet names

Nothing here names a question, a track or a technique. A figure is converted by its old kind, which is the catalog's own word
for its shape, and a figure drawn from a test is converted by the view of formats/cues.json its kind names.
"""
import json
import re
from pathlib import Path

import yaml

import figure_format as ff
import question_figures as qf

ROOT = Path(__file__).resolve().parents[2]
ID = re.compile(ff.SCHEMA["$defs"]["id"]["pattern"])
ID_LONGEST = ff.SCHEMA["$defs"]["id"]["maxLength"]
KEPT = ff.KEPT
VIEWS = ff.CUES["views"]
MAIN = "diagram"            # the id of a question's main diagram: what of names (figure.json converting.of)
FIRST_GROUP = "base"        # the first reveal group of a figure built in stages: the design before any stage (figure.json reveal.stages)
ANSWER = "out"              # the figure of a test's expected answer, beside its input: the scope that names it


class Unconverted(ValueError):
    """A stored figure this script has no rule for. The build fails on it, so a new old kind is never dropped unseen."""


# ---------------------------------------------------------------- ids

def is_id(text):
    return isinstance(text, str) and bool(ID.fullmatch(text)) and len(text) <= ID_LONGEST and text not in KEPT


def id_of(name):
    """An id from a name the catalog gives a part: kept when it is one already, else its words joined by -, lower case, as
    identity.markId turns a text into an id. A name written in two capitals, ParkingLot, is two words."""
    if is_id(name):
        return name
    return ff.mark_id(re.sub(r"(?<=[a-z0-9])(?=[A-Z])", " ", str(name)))


class Ids:
    """The ids of one figure's parts. Two names that make one id take -2, -3 after it, so no two parts share an id."""

    def __init__(self):
        self.of, self.taken = {}, set()

    def new(self, name):
        base, n = id_of(name), 1
        made = base
        while made in self.taken:
            n += 1
            made = f"{base[:ID_LONGEST - len(str(n)) - 1].rstrip('-')}-{n}"
        self.taken.add(made)
        self.of.setdefault(name, made)
        return made

    def __getitem__(self, name):
        return self.of[name] if name in self.of else id_of(name)


def _put(out, key, value):
    if value is not None and value != "" and value is not False:
        out[key] = value
    return out


# ---------------------------------------------------------------- one figure

def convert(old, fid, ctx=None):
    """One stored figure as format 1. old is the figure as its YAML holds it, with its kind: graph, states, sequence, classes,
    cells, bars, schema, flow (a system design flow) or main (the main diagram), or a data kind of figures.yaml. ctx is what
    the figure may lean on: {main: {id: node}, stages: [id], params: [(name, type, passed)], returns, tests: {id: test}}."""
    ctx = ctx or {}
    kind = old.get("kind")
    makers = {"main": _main, "graph": _graph, "states": _states, "sequence": _sequence, "flow": _flow, "classes": _classes,
              "cells": _cells, "bars": _bars, "schema": _schema, "svg": _svg}
    if "test" in old:
        # A figure of figures.yaml drawn from a test. It goes by its view before any stored kind: the two files share kind
        # words (graph) that mean different shapes.
        doc = _from_test(old, fid, ctx)
    elif kind in makers:
        doc = makers[kind](old, fid, ctx)
    else:
        raise Unconverted(f"{fid}: no rule converts a stored figure of kind {kind}")
    typed = [n for _, text in ff.ink({k: v for k, v in doc.items() if k != "data"}) for n in ff.typed_numbers(text)]
    if typed:
        doc["numbers"] = "typed"   # only this script sets the flag (figure.json numbers.writer)
    return doc


def _head(fid, form, old):
    doc = {"format": ff.FORMAT, "id": fid, "form": form, "made": "writer"}
    _put(doc, "title", old.get("title"))
    _put(doc, "caption", old.get("caption"))
    _put(doc, "alt", old.get("alt"))
    return doc


def _node(n, ids, ctx, notes_hover=False):
    """A node of a network or an actor of a sequence. A bare name that is a node of the main diagram takes of; any other
    bare name is its own label (as the drawing does today). A node written out in full that shares an id with the main
    diagram keeps its own words and takes the main diagram's kind when it names none, as the drawing merges them today."""
    main = ctx.get("main") or {}
    if isinstance(n, str):
        if n in main:
            return {"id": ids.new(n), "of": MAIN}
        return {"id": ids.new(n), "label": n}
    out = {"id": ids.new(n["id"])}
    if "label" not in n and n["id"] in main:
        out["of"] = MAIN
    else:
        _put(out, "label", n.get("label", n["id"]))
    kind = n.get("kind") or (main.get(n["id"], {}).get("kind") if "of" not in out else None)
    _put(out, "kind", kind)
    _put(out, "tone", n.get("tone"))
    if notes_hover:
        _put(out, "hover", n.get("note"))   # converting.notes: a system node's note is shown only on hover today
    else:
        _put(out, "note", n.get("note"))
    return out


def _edge(e, ids):
    out = {"from": ids[e["from"]], "to": ids[e["to"]]}
    _put(out, "label", e.get("label"))
    _put(out, "kind", e.get("kind"))
    _put(out, "async", e.get("async"))
    many = e.get("many")
    _put(out, "many", "*" if many is True else many)   # converting.many
    _put(out, "tone", e.get("tone"))
    return out


def _main(old, fid, ctx):
    ids = Ids()
    doc = _head(fid, "network", old)
    body = {"style": "system", "nodes": [_node(n, ids, {}, notes_hover=True) for n in old["nodes"]]}
    body["edges"] = [_edge(e, ids) for e in old.get("edges") or []]
    doc["network"] = body
    return doc


def _graph(old, fid, ctx):
    ids = Ids()
    doc = _head(fid, "network", old)
    body = {"style": "flow"}   # converting.graph
    _put(body, "direction", old.get("direction"))
    body["nodes"] = [_node(n, ids, ctx) for n in old["nodes"]]
    body["edges"] = [_edge(e, ids) for e in old.get("edges") or []]
    doc["network"] = body   # converting.sizes: box and gap are dropped
    return doc


def _states(old, fid, ctx):
    ids = Ids()
    doc = _head(fid, "network", old)
    nodes = []
    for s in old["states"]:
        node = {"id": ids.new(s["id"])}
        _put(node, "label", s.get("label"))
        _put(node, "tone", s.get("tone"))
        _put(node, "start", s.get("start"))
        nodes.append(node)
    doc["network"] = {"style": "states", "nodes": nodes, "edges": [_edge(t, ids) for t in old.get("transitions") or []]}
    return doc


def _sequence(old, fid, ctx, numbered=False, detail=None):
    ids, frames = Ids(), Ids()
    frames.taken = ids.taken   # a frame is a part too: no frame takes an actor's id
    doc = _head(fid, "sequence", old)
    actors = old.get("actors")
    if not actors:   # converting.of: no list of actors means the order the messages first name them
        actors = list(dict.fromkeys(x for m in old["messages"] for x in (m["from"], m.get("to")) if x))
    body = {"actors": [_node(a, ids, ctx) for a in actors]}
    if numbered:
        body["numbered"] = True
    framed, messages = [], []
    for m in old["messages"]:
        out = {"from": ids[m["from"]]}
        if m.get("to"):
            out["to"] = ids[m["to"]]
        out["label"] = m["label"]
        _put(out, "reply", m.get("reply"))
        _put(out, "async", m.get("async"))
        _put(out, "lost", m.get("fail"))   # converting.fail
        if m.get("good"):
            out["tone"] = "good"
        _put(out, "tone", m.get("tone"))
        if m.get("group"):
            if m["group"] not in frames.of:
                framed.append({"id": frames.new(m["group"]), "label": m["group"]})
            out["frame"] = frames[m["group"]]
        if detail:
            _put(out, "detail", m.get(detail))
        messages.append(out)
    if framed:
        body["frames"] = framed
    body["messages"] = messages
    doc["sequence"] = body
    return doc


def _flow(old, fid, ctx):
    """A system design flow: a numbered sequence whose actors are nodes of the main diagram, its steps' sentences as details,
    and its groups as frames. Its title is the figure's title."""
    return _sequence(old, fid, ctx, numbered=True, detail="text")


def _member(m, stages):
    if isinstance(m, str):
        return {"text": m}
    line = {"text": m["text"]}
    if m.get("stage"):
        line["reveal"] = stages[m["stage"]]
    return line


def _classes(old, fid, ctx):
    """converting.compartments for a class. A figure that names a stage is revealed in groups: the first holds the design
    before any stage, then one group per stage it names, in the question's order of stages (figure.json reveal.stages)."""
    ids = Ids()
    order = list(ctx.get("stages") or [])
    named = {c.get("stage") for c in old["classes"]} | {m.get("stage") for c in old["classes"]
                                                        for m in (c.get("fields") or []) + (c.get("methods") or []) if isinstance(m, dict)}
    named.discard(None)
    used = [s for s in order if s in named] + sorted(named - set(order))
    groups = Ids()
    groups.new(FIRST_GROUP)
    stages = {s: groups.new(s) for s in used}
    doc = _head(fid, "network", old)
    if used:
        doc["reveal"] = [{"id": groups[FIRST_GROUP]}] + [{"id": stages[s], "stage": s} for s in used]
    nodes = []
    for c in old["classes"]:
        node = {"id": ids.new(c["name"]), "label": c["name"]}
        _put(node, "layer", c.get("row"))
        _put(node, "kind", c.get("stereotype"))
        if c.get("stage"):
            node["reveal"] = stages[c["stage"]]
        parts = [{"title": title, "lines": [_member(m, stages) for m in c[key]]} for key, title in (("fields", "fields"), ("methods", "methods")) if c.get(key)]
        if parts:
            node["compartments"] = parts
        nodes.append(node)
    doc["network"] = {"style": "classes", "nodes": nodes, "edges": [_edge(r, ids) for r in old.get("relations") or []]}
    return doc


def _cells(old, fid, ctx):
    doc = _head(fid, "row", old)
    strips = []
    for r in old["rows"]:
        strip = {}
        _put(strip, "label", r.get("label"))
        strip["cells"] = [_put(_put({"text": c.get("text", "")}, "sub", c.get("sub")), "tone", c.get("tone")) for c in r["cells"]]
        _put(strip, "then", r.get("then"))
        strips.append(strip)
    doc["row"] = {"strips": strips}
    return doc


def _bars(old, fid, ctx):
    """Bars bound to the solution's estimates by name: one series of bars along categories, each bar's value one placeholder."""
    doc = _head(fid, "chart", old)
    points = [_put({"label": b["label"], "value": "{{" + b["value"] + "}}"}, "tone", b.get("tone")) for b in old["bars"]]
    doc["chart"] = {"x": {"kind": "category"}, "y": {"scale": "linear"}, "series": [{"id": "bars", "kind": "bars", "points": points}]}
    return doc


def _schema(old, fid, ctx):
    """converting.compartments for a table, and converting.notes: a table's note stays a note."""
    ids = Ids()
    doc = _head(fid, "network", old)
    nodes = []
    for t in old["tables"]:
        node = {"id": ids.new(t["name"]), "label": t["name"]}
        lines = []
        for c in t["columns"]:
            line = {"text": c["name"]}
            _put(line, "sub", c.get("type"))
            _put(line, "badge", c.get("key"))
            _put(line, "ref", c.get("ref"))
            _put(line, "note", c.get("note"))
            lines.append(line)
        parts = [{"title": "columns", "lines": lines}]
        if t.get("rows"):
            # converting.nulls names null for a NULL, and a line's cells hold texts only: a NULL is written as the empty text
            # it shows, like -. No stored table holds either today.
            rows = [["" if v in (None, "NULL", "-") else str(v) for v in r] for r in t["rows"]]
            parts.append({"title": "example rows", "columns": [c["name"] for c in t["columns"]], "lines": [{"cells": r} for r in rows]})
        node["compartments"] = parts
        _put(node, "note", t.get("note"))
        nodes.append(node)
    doc["network"] = {"style": "tables", "nodes": nodes}
    return doc


def _svg(old, fid, ctx):
    """A hand drawing stays a file for reading pages (figure.json engine.menu): the board's menu leaves it out."""
    doc = _head(fid, "picture", old)
    doc["picture"] = {"file": old["file"]}
    return doc


# ---------------------------------------------------------------- a figure drawn from a test

def _depth(value):
    d = 0
    while isinstance(value, list):
        d += 1
        value = value[0] if value else None
    return d


def _type_depth(name):
    """How many lists deep a type of formats/types.json is: list<T> one, grid<T> two, a number none."""
    shape = ff.shape_of(name) if name else {"k": "any"}
    d = 0
    while shape.get("k") == "list":
        d += 1
        shape = ff.inner(shape, shape["of"])
    return d


def _view_depth(view):
    """The depth of the type a view of formats/cues.json reads, by the row of formats/types.json its type names. A view with no
    type reads values by their own look (cues.json views.about), so its depth is its form's: a row is one list deep, a grid two."""
    family = view.get("type")
    if family is None:
        return {"row": 1, "grid": 2}.get(view.get("form"))
    rows = list(ff.TYPES["types"])
    name = next((r for r in rows if r == family or r.startswith(f"{family}<")), None)
    return _type_depth(name.replace("<T>", "<int>")) if name else None


def _from_test(old, fid, ctx):
    """A figure of figures.yaml drawn from a test's argument: the view of formats/cues.json its kind names, made from that
    argument as a see makes it. The argument is the one the figure names, else the first passed one whose example value is
    as many lists deep as the view reads. A grid whose question returns a grid has the expected answer beside it, whichever
    argument it draws, as the reading page draws it today; no other view does."""
    view = VIEWS.get(old.get("kind"))
    if view is None:
        raise Unconverted(f"{fid}: no view of formats/cues.json draws a figure of kind {old.get('kind')}")
    test = (ctx.get("tests") or {}).get(old.get("test"))
    if test is None:
        raise Unconverted(f"{fid}: its test {old.get('test')} is not an example of the question")
    args = test.get("args") or {}
    want = _view_depth(view)
    params = [(n, t) for n, t, passed in ctx.get("params") or [] if passed]
    named = next((old[k] for k in ("value", "height", "x") if old.get(k)), None)
    name = named or next((n for n, _ in params if n in args and _depth(args[n]) == want), None)
    if name is None or name not in args:
        raise Unconverted(f"{fid}: no argument of its test can be drawn as {old['kind']}")
    count = len(args[name]) if isinstance(args[name], (list, str)) else 1
    marks = [mark for mark in (_mark(m, id_of(name), count, fid) for m in old.get("marks") or []) if mark]
    members = [_view_figure(view, id_of(name), "{{in." + name + "}}", name, scalar=_depth(args[name]) == 0)]
    if view["form"] == "grid" and _type_depth(ctx.get("returns")) == 2:
        members.append(_view_figure(view, ANSWER, "{{out}}", None))
    if len(members) == 1:
        doc = {"format": ff.FORMAT, "id": fid, "form": members[0]["form"], "made": "writer"}
        _put(doc, "caption", old.get("caption"))
        _put(doc, "alt", old.get("alt"))
        doc["data"] = {"test": old["test"]}
        doc.update({k: v for k, v in members[0].items() if k not in ("id", "form")})
        if marks:
            doc["marks"] = marks
        return doc
    doc = {"format": ff.FORMAT, "id": fid, "made": "writer"}
    _put(doc, "caption", old.get("caption"))
    _put(doc, "alt", old.get("alt"))
    doc["data"] = {"test": old["test"]}
    if marks:
        members[0]["marks"] = marks
    doc["figures"] = members
    doc["place"] = [{"figure": members[1]["id"], "beside": members[0]["id"]}]
    return doc


def _view_figure(view, mid, value, label, scalar=False):
    """One member drawn as a view reads its value: a row's strip, a grid, or a chart's series, made from the value; a single
    number on a chart is one point (from.each would count up to it, figure.json builder.each)."""
    form = view["form"]
    builder = {"each": value}
    if view.get("alias"):
        builder = {k: v.replace("<value>", value) if isinstance(v, str) else v for k, v in ff.RULES["aliases"][view["alias"]].items()}
    out = {"id": mid, "form": form}
    if form == "row":
        strip = {"id": mid}
        _put(strip, "label", label)
        strip["from"] = builder
        out["row"] = _put({}, "style", view.get("style")) | {"strips": [strip]}
    elif form == "grid":
        out["grid"] = _put({}, "style", view.get("style")) | {"from": builder}
    elif form == "chart" and view.get("series"):
        series = {"id": mid, "kind": view["series"]}
        if scalar:
            series["points"] = [_put({"value": value}, "label", label)]
        else:
            series["from"] = builder
        out["chart"] = {"x": {"kind": "index"}, "series": [series]}
    else:
        raise Unconverted(f"{mid}: no rule draws the view {view} from a stored figure")
    return out


def _mark(m, target, count, fid):
    """A mark of a figure drawn from a test. A span from one position to another is a bracket from the first of those parts
    to the second, both included, as the reading page draws it. A span the reading page cannot place, an end past the last
    part or ends the wrong way round, is left out, as that page leaves it out: a position typed out of range names nothing
    (figure.json address.outside), and moving it to the last part would draw a bracket its label does not describe."""
    if m.get("type") == "span":
        if not placed(m, count):
            return None
        out = {"kind": "bracket", "at": [f"{target}.{m['from']}"], "to": f"{target}.{m['to']}"}
        return _put(out, "text", m.get("label"))
    raise Unconverted(f"{fid}: no rule converts a mark of type {m.get('type')}")


def placed(m, count):
    """Whether an old span lies inside a value of count parts, its ends in order."""
    return isinstance(m.get("from"), int) and isinstance(m.get("to"), int) and 0 <= m["from"] <= m["to"] < count


# ---------------------------------------------------------------- one question

LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)


def _yaml(path):
    return (yaml.load(path.read_text(encoding="utf-8"), Loader=LOADER) or {}) if path.exists() else {}


def _sources(folder):
    """Each stored figure of a question folder as (id, old figure with its kind), in the order the question names them:
    the solution's figures, the blueprint's, the main diagram, its flows, then figures.yaml. A second figure under an id
    already taken is left out, as the menu has always done."""
    sol, build = _yaml(folder / "solution.yaml"), _yaml(folder / "build.yaml")
    out = []
    for doc in (sol, build):
        for name, old in (doc.get("figures") or {}).items():
            if isinstance(old, dict):
                out.append((id_of(name), old))
    for doc in (sol, build):
        hl = doc.get("highLevel") or {}
        if isinstance(hl.get("diagram"), dict):
            out.append((MAIN, {"kind": "main", **hl["diagram"]}))
        for flow in hl.get("flows") or []:
            if isinstance(flow, dict) and flow.get("id"):
                out.append((id_of(flow["id"]), {"kind": "flow", **flow}))
    for old in (yaml.load((folder / "figures.yaml").read_text(encoding="utf-8"), Loader=LOADER) if (folder / "figures.yaml").exists() else None) or []:
        if isinstance(old, dict) and old.get("id"):
            out.append((id_of(old["id"]), old))
    seen, kept = set(), []
    for fid, old in out:
        if fid not in seen:
            seen.add(fid)
            kept.append((fid, old))
    return kept


def _examples(folder):
    tests = {}
    for p in sorted(folder.glob("tests/**/examples.json")):
        for t in json.loads(p.read_text(encoding="utf-8")):
            if isinstance(t, dict) and "id" in t:
                tests.setdefault(t["id"], {"args": t.get("args"), "expected": t.get("expected")})
    return tests


def _counterexamples(folder, sol_doc):
    """The hidden tests a wrong idea fails: a figure may step the wrong idea on its own counterexample (its stored run carries
    the values). Other hidden tests stay out of the pictures."""
    wanted = {w.get("counterexample") for w in sol_doc.get("wrongApproaches") or [] if isinstance(w, dict)}
    tests = {}
    path = folder / "tests" / "hidden.json"
    if wanted and path.exists():
        for t in json.loads(path.read_text(encoding="utf-8")):
            if isinstance(t, dict) and t.get("id") in wanted:
                tests[t["id"]] = {"args": t.get("args") or {}, "expected": t.get("expected")}
    return tests


def _ctx(folder):
    folder = Path(folder)
    q, sol, build = _yaml(folder / "question.yaml"), _yaml(folder / "solution.yaml"), _yaml(folder / "build.yaml")
    if not sol and (folder / "numbers.yaml").exists():   # a question written as a story: its numbers.yaml
        numbers = _yaml(folder / "numbers.yaml")
        sol = {"estimation": {"assumptions": numbers.get("given") or [], "formulas": numbers.get("sums") or []}}
    sig = q.get("signature") or build.get("signature") or {}
    params = [(p["name"], str(p["type"]), p.get("passed", True) is not False) for p in sig.get("params") or []] if sig.get("kind") != "class" else []
    hl = sol.get("highLevel") or build.get("highLevel") or {}
    main = {n["id"]: n for n in (hl.get("diagram") or {}).get("nodes") or [] if isinstance(n, dict)}
    est = sol.get("estimation") or {}
    sol_doc = _yaml(folder / "solutions" / "solutions.yaml")
    # A run may step a wrong idea too, on the test it fails: the build stores that run (runs.named_runs).
    approaches = (sol_doc.get("approaches") or []) + (sol_doc.get("wrongApproaches") or [])
    return {
        "main": main,
        "stages": [s["id"] for s in build.get("stages") or [] if isinstance(s, dict) and s.get("id")],
        "params": params,
        "returns": str(sig["returns"]) if sig.get("returns") is not None else None,
        "tests": {**_counterexamples(folder, sol_doc), **_examples(folder)},
        "estimates": [e["id"] for e in (est.get("assumptions") or []) + (est.get("formulas") or []) if isinstance(e, dict) and "id" in e],
        "solutions": [a["id"] for a in approaches if isinstance(a, dict) and "id" in a],
    }


def question_figures(folder):
    """Every stored figure of a question folder in format 1, in the order the question names them. A question whose figures
    are written in format 1 (figures.yaml) has them read as written: nothing is converted."""
    folder = Path(folder)
    if qf.written(folder):
        return qf.figures(folder)
    sources = _sources(folder)
    ctx = _ctx(folder) if sources else {}
    return [convert(old, fid, ctx) for fid, old in sources]


def question_context(folder, figures=None):
    """The context figure_format.problems checks a question's figures in: its estimates, example tests, parameters, return
    type, solutions, stages and the ids of its figures."""
    ctx = _ctx(folder)
    figures = question_figures(folder) if figures is None else figures
    return {"estimates": ctx["estimates"], "tests": ctx["tests"], "params": {n: t for n, t, _ in ctx["params"]},
            "returns": ctx["returns"], "solutions": ctx["solutions"], "stages": ctx["stages"], "figures": [f["id"] for f in figures]}


def in_view(figures, test):
    """The figures the board can draw for a question whose example in view is test (facts.example's id, or None): every
    figure but one drawn from another test. The engine fills `in` and `out` from facts.example alone, so a figure
    bound to another test would draw that example's values under its own caption and marks."""
    return [f for f in figures if (f.get("data") or {}).get("test", test) == test]


# ---------------------------------------------------------------- the menu

def _body(fig):
    return fig.get(fig.get("form"), {}) if "form" in fig else {}


def menu(figures):
    """The menu (figure.json engine.menu): every converted figure but one whose body is a picture's file, with the ids of the
    parts of the first list its body writes (a network's nodes, a sequence's actors, a row's strips, a chart's series), its
    nodes (a network's nodes or a sequence's actors, which of may name) and its reveal groups."""
    out = []
    for fig in figures:
        if "file" in fig.get("picture", {}):
            continue
        body = _body(fig)
        first = next((value for value in body.values() if isinstance(value, list) and value and all(isinstance(x, dict) for x in value)), [])
        parts = [item["id"] for item in first if is_id(item.get("id"))]
        nodes = [n["id"] for n in body.get("nodes") or body.get("actors") or [] if isinstance(n, dict) and "id" in n] if fig.get("form") in ("network", "sequence") else []
        item = {"id": fig["id"], "parts": list(dict.fromkeys(parts)), "nodes": nodes, "groups": [g["id"] for g in fig.get("reveal") or []]}
        if fig.get("form") == "chart":
            item["points"] = chart_points(body)
        out.append(item)
    return out


def chart_points(body):
    """A chart's points for the sheet (board.schema.json facts.figures points): [series id, the words of each point in order]
    for each series with an id. The words are empty when the points come from a value, or when any point's words are not
    plain words (a placeholder, a double quote, none), since the sheet then gives the address's form alone."""
    out = []
    for series in body.get("series") or []:
        if not isinstance(series, dict) or not is_id(series.get("id")):
            continue
        points = series.get("points") if isinstance(series.get("points"), list) else []
        words = [p.get("label") for p in points if isinstance(p, dict)]
        plain = points and len(words) == len(points) and all(isinstance(w, str) and w.strip() and "{{" not in w and '"' not in w for w in words)
        out.append([series["id"], [w.strip() for w in words] if plain else []])
    return out
