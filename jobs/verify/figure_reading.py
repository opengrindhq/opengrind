"""The reference reading's second half: what a figure shows, part by part, at a step of its run when
it is bound to one the session holds (run_states); jobs/verify/run_reading.py makes the run view and the run line.

figure_format.py checks whether a figure may be stored or shown. This module says what it then is: the figure resolved as if a
writer had written every part by hand (resolve), the parts an address names (addressed), the order its parts appear in
(reveal_plan), the figure a cue of the voice makes (made), how a cue tag is read with its arguments (cue_read), what a board
holds after a run of cue tags (Board), and the report a model is told (report_text). It states each item of formats/figure.json
reference.leaves but the last two. Nothing here lays anything out: sizes, places and the three drawn refusals are the engine's.

The JavaScript engine (mac/board/src/engine) reads the same prose. jobs/verify/conformance.py writes what this module says as
cases, so where the two differ a case fails. A ruling taken here where the prose is silent is written in the docstring of the
function that takes it, so the integrator can move it into the format files.

A refusal is {"refuse": {"code", "at", "hint"}}: a code of figure.json refusal.codes, where it is, and one sentence.
"""
import copy
import json
import re
import sys
from pathlib import Path

import jsonschema

sys.path.insert(0, str(Path(__file__).resolve().parent))
import figure_format as ff  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
CLIENT = json.loads((ROOT / "formats/client.json").read_text())
SHEET = json.loads((ROOT / "formats/sheet.json").read_text())
RULES, CUES, TYPES = ff.RULES, ff.CUES, ff.TYPES
FORMS = ff.FORMS
ITEM_STEP = re.compile(ff.STEP)
SLOT = re.compile(r"(?<!\{)\{([a-z_]+)\}(?!\})")   # how sheet.json's words are filled
ONE = re.compile(r"\{\{([^{}]+)\}\}")
NUMBER_WORD = re.compile(r"-?(?:[0-9]{1,3}(?:,[0-9]{3})+|[0-9]+)(?:\.[0-9]+)?")   # figure.json numbers.read
TONE_WORDS = RULES["open"]["tone"]["words"]
APART = [w for w in TONE_WORDS if re.fullmatch(r"c[0-9]", w)]   # c1 to c6: tone.apart
# Texts of a figure that placeholders are filled in. Ids, addresses, words of a closed or open list and paths are not texts.
TEXTS = {"title", "caption", "alt", "use", "label", "text", "sub", "then", "value", "edge", "hover", "note", "detail", "key", "ref",
         "lead", "many"}
BOUND = {("point", "value"), ("point", "x"), ("span", "start"), ("span", "end")}   # one placeholder each, kept in braces
MARK_KINDS = RULES["closed"]["mark"]
LIMIT_ROOM = {"lesson": "lesson", "debrief": "lesson", "help": "lesson", "interview": "interview", "page": "page"}
# Inside a reveal step: the name, then boxes and cells, then lines, then words (figure.json reveal.inside).
DRAW_ORDER = {"title": 0, "strip": 1, "cell": 1, "gridrow": 1, "gridcell": 1, "series": 1, "point": 1, "band": 1, "span": 1,
              "node": 1, "group": 1, "compartment": 1, "actor": 1, "frame": 1, "item": 1, "sketchpart": 1,
              "edge": 2, "message": 2, "heading": 3, "line": 3, "cardline": 3, "carditem": 3}


def refuse(code, at, hint):
    return {"refuse": {"code": code, "at": at, "hint": hint}}


class Refused(Exception):
    def __init__(self, code, at, hint, shows=None):
        super().__init__(hint)
        self.code, self.at, self.hint = code, at, hint
        self.shows = shows   # (figure, group) that shows a part not shown yet (figure.json address.shown), for a fix

    def out(self):
        return refuse(self.code, self.at, self.hint)


# ---------------------------------------------------------------------------------------------------------------------------
# Values. A test's value is read by its type (formats/types.json): a stored list becomes objects with places, a table's rows
# answer to their columns. A value at hand is plain JSON; an object is an Obj; a row of a table is a Row.

class Obj:
    """An object a reading made: the name of its class, its places, and its position as the reading counts it."""
    __slots__ = ("cls", "places", "pos", "hidden")

    def __init__(self, cls, places=None, pos=None, hidden=False):
        self.cls, self.places, self.pos, self.hidden = cls, places or {}, pos, hidden


class RunObj(Obj):
    """An object of a run: known by its id in the trace (figure.json identity.made)."""
    __slots__ = ("oid",)

    def __init__(self, cls, places, oid):
        super().__init__(cls, places)
        self.oid = oid


class RunList(list):
    """A list or a set of a run, known by its id in the trace."""
    oid = None


class RunMap(dict):
    """A map of a run, known by its id in the trace; or a call of the tree of calls (call, its number among the trace's calls),
    or a step of $steps, which are known by their positions."""
    oid = None
    call = None


def run_read(st, value, memo):
    """A value of a run (formats/trace.schema.json value) as a read value: a list or a set a RunList, a map a RunMap, an object a
    RunObj, each made once per step (memo), so one object of the run is one value. An endless number is a float."""
    if isinstance(value, list):
        return [run_read(st, v, memo) for v in value]
    if not isinstance(value, dict):
        return value
    if "$" not in value:
        return value
    if value["$"] in ("inf", "-inf"):
        return float(value["$"])
    oid = value["$"]
    if oid in memo:
        return memo[oid]
    obj = st["heap"][oid]
    if obj["kind"] == "object":
        out = memo[oid] = RunObj(obj.get("type") or "object", {}, oid)
        for k, v in obj["fields"].items():
            out.places[k] = run_read(st, v, memo)
        return out
    if obj["kind"] == "map":
        out = memo[oid] = RunMap()
        out.oid = oid
        for k, v in obj["entries"]:
            key = tuple(k) if isinstance(k, list) else run_read(st, k, memo) if isinstance(k, dict) else k
            out[key] = run_read(st, v, memo)
        return out
    out = memo[oid] = RunList()
    out.oid = oid
    out.extend(run_read(st, v, memo) for v in obj["items"])
    return out


def run_calls(st, fn, memo):
    """{{run.$calls}} as read values: each call of the followed function a RunMap of its arguments, $call, $out once it has
    returned and $kids, known by its number among the trace's calls (ruling: a call is known by the call it is, so a node
    keeps its place in the tree as calls are added)."""
    mine = [i for i, call in enumerate(st["calls"]) if (call["fn"] == fn if fn else call["parent"] is None)]
    nodes = {}
    for i in mine:
        call = st["calls"][i]
        node = RunMap({k: run_read(st, v, memo) for k, v in call["args"].items()})
        node["$call"] = call["text"]
        if "out" in call:
            node["$out"] = run_read(st, call["out"], memo)
        node["$kids"] = []
        node["$by"] = RunMap({k: run_read(st, v, memo) for k, v in call.get("by", {}).items()})
        node.call = i
        nodes[i] = node
    roots = []
    for i in mine:
        up = st["calls"][i]["parent"]
        while up is not None and up not in nodes:
            up = st["calls"][up]["parent"]
        (nodes[up]["$kids"] if up is not None else roots).append(nodes[i])
    return roots


def run_steps_value(state):
    """{{run.$steps}}: an item for each step so far, each a RunMap of what every variable held at the end of that step, the
    innermost call's first."""
    out = []
    for k, st in enumerate(state["trace"][1:state["at"]["step"] + 1], 1):
        memo = {}
        item = RunMap()
        for scope in reversed(st["stack"]):
            for name, v in scope["names"].items():
                if name not in item:
                    item[name] = run_read(st, v, memo)
        out.append(item)
    return out


def run_value(ref, state, item=None):
    """What a placeholder of the run or was scope reads at the state's step. KeyError if it has no value there."""
    st = state.get("at")
    if st is None:
        raise KeyError(ref)
    if ref.startswith("was."):
        if st.get("was") is None:
            raise KeyError(ref)
        return run_value("run." + ref[4:], {**state, "at": st["was"], "memo": {}}, item)
    memo = state.setdefault("memo", {})
    lookup = ref.find("[.")
    base, rest = (ref, "") if lookup < 0 else (ref[:lookup], ref[lookup:])
    steps = ITEM_STEP.findall(base)
    if steps[1:2] == ["$steps"]:
        value, more = run_steps_value(state), steps[2:]
    elif steps[1:2] == ["$calls"]:
        value, more = run_calls(st, (st.get("run") or {}).get("fn"), memo), steps[2:]
    else:
        try:
            raw = ff.value_at(st, base, state.get("runTest"))
        except KeyError:
            raw = ended_value(state, st, base, steps)
        value, more = run_read(st, raw, memo), []
    return follow(value, more + ITEM_STEP.findall(rest), item)


def ended_value(state, st, base, steps):
    """At the run's last step, a variable whose call has returned reads what it held at the end of the last step it had a
    value, its objects as they stand at the end (formats/figure.json steps.view final). KeyError otherwise."""
    trace, name = state.get("trace") or [], steps[1] if len(steps) > 1 else ""
    if name.startswith("$") or not trace or st is not trace[-1]:
        raise KeyError(base)
    has = lambda one: any(name in scope["names"] for scope in one["stack"])
    if has(st):   # the variable is there: what is missing is further in
        raise KeyError(base)
    earlier = next((one for one in reversed(trace[:-1]) if has(one)), None)
    if earlier is None:
        raise KeyError(base)
    return ff.value_at(dict(st, stack=earlier["stack"]), base, state.get("runTest"))


def place_of(value):
    """The id a read value of a run is known by, or None."""
    return getattr(value, "oid", None)


class Row:
    """A row of a table read by table-rows: it answers to a place and to a column's name."""
    __slots__ = ("columns", "values", "pos")

    def __init__(self, columns, values, pos):
        self.columns, self.values, self.pos = list(columns or []), list(values), pos


def row_of(type_name):
    """The type table's row for a type name, and a view's type word (tree, linked) read as its row (tree<T>, linked<T>)."""
    row, inner = ff.type_row(type_name)
    if row is TYPES["reading"]["unknown"] and f"{type_name}<T>" in TYPES["types"]:
        return TYPES["types"][f"{type_name}<T>"], "any"
    return row, inner


def link_places(type_name):
    """The places of a type's class that hold more of the same: its links, in the order the type lists them."""
    shape = ff.shape_of(type_name) if row_of(type_name)[0] is not TYPES["reading"]["unknown"] else {"k": "any"}
    if shape["k"] != "object":
        return [], []
    links = [p for p, t in shape["places"].items() if t in (type_name, f"list<{type_name}>")]
    return links, [p for p in shape["places"] if p not in links]


def draw_links(type_name):
    """The forward link and the link back, as the type's own drawing names them (formats/types.json draw)."""
    row, _ = row_of(type_name)
    spec = ((row.get("draw") or {}).get("from") or {})
    ahead = [l["at"] for l in spec.get("links", []) if not l.get("back") and not l.get("arrow")]
    back = [l["at"] for l in spec.get("links", []) if l.get("back")]
    return (ahead[0] if ahead else None), (back[0] if back else None)


def class_name(type_name):
    """The class of a type's objects: its own, or for a list of objects (list<employee>) its items' (types.json readings)."""
    row, _ = row_of(type_name)
    what = row.get("is") if isinstance(row.get("is"), dict) else {}
    if "class" in what:
        return what["class"]
    if "list" in what and row_of(what["list"])[0] is not TYPES["reading"]["unknown"]:
        item = row_of(what["list"])[0].get("is")
        if isinstance(item, dict) and "class" in item:
            return item["class"]
    return type_name


class Shaped:
    """A class for a reading over a value no signature types (from.read on a given value): its link places are the places the
    from's links name, in order, and its first other place is the first place its label or value reads."""

    def __init__(self, spec):
        self.links = [l["at"] for l in spec.get("links", []) if not l.get("arrow") and re.fullmatch(r"[A-Za-z_]\w*", l["at"])]
        self.back = [l["at"] for l in spec.get("links", []) if l.get("back") and re.fullmatch(r"[A-Za-z_]\w*", l["at"])]
        reads = re.findall(r"\{\{\.([A-Za-z_]\w*)", spec.get("label", "") + spec.get("value", ""))
        self.others = reads[:1] or ["val"]


def read(value, type_name, columns=None, reading=None, shaped=None):
    """A stored value read by its type, or by the reading a figure names (formats/types.json readings).

    Rulings where the table is silent: a records type's links are the places whose type is the type itself or a list of it; a
    class that a nested value reads fills its link places from a list in order, and a leaf fills its first other place."""
    row, _ = row_of(type_name) if type_name else (TYPES["reading"]["unknown"], None)
    how = reading or row.get("stored", "plain")
    if how == "plain" or value is None and how != "hidden":
        return value
    if how == "table-rows":
        if isinstance(value, dict) and "rows" in value:   # an answer: {columns, rows}
            cols = value.get("columns", [])
            return {"columns": list(cols), "rows": [Row(cols, r, i) for i, r in enumerate(value["rows"]) if isinstance(r, list)]}
        return [Row(columns, r, i) for i, r in enumerate(value) if isinstance(r, list)] if isinstance(value, list) else value
    if how == "hidden":
        return Obj(type_name, {}, None, hidden=True)
    links, others = link_places(type_name) if type_name else ([l for l in shaped.links if l not in shaped.back], shaped.others) if shaped else ([], [])
    cls = class_name(type_name) if type_name else "object"
    if how == "level-order":
        if not isinstance(value, list) or not value or value[0] is None:
            return None
        nodes = [None if v is None else Obj(cls, {**{p: None for p in others + links}, **({others[0]: v} if others else {})}, i)
                 for i, v in enumerate(value)]
        queue, i = [n for n in nodes[:1]], 1
        while queue and i < len(nodes):
            node = queue.pop(0)
            for place in links[:2]:
                if i < len(nodes):
                    node.places[place] = nodes[i]
                    if nodes[i] is not None:
                        queue.append(nodes[i])
                    i += 1
        return nodes[0]
    if how == "in-order":
        if not isinstance(value, list) or not value:
            return None
        ahead, back = draw_links(type_name) if type_name else ((links or [None])[0], (shaped.back or [None])[0] if shaped else None)
        nodes = [Obj(cls, {**{p: None for p in others + links}, **({others[0]: v} if others else {})}, i) for i, v in enumerate(value)]
        for a, b in zip(nodes, nodes[1:]):
            if ahead:
                a.places[ahead] = b
            if back:
                b.places[back] = a
        return nodes[0]
    if how == "records":
        record = row.get("record", [])
        if not isinstance(value, list):
            return value
        nodes = [Obj(cls, {p: None for p in others + links}, i) for i in range(len(value))]
        for node, rec in zip(nodes, value):
            for place, v in zip(record, rec if isinstance(rec, list) else [rec]):
                if place in links:
                    at = lambda n: nodes[n] if isinstance(n, int) and not isinstance(n, bool) and 0 <= n < len(nodes) else None
                    node.places[place] = [at(n) for n in v] if isinstance(v, list) else at(v)
                else:
                    node.places[place] = v
        if row.get("chained"):
            for a, b in zip(nodes, nodes[1:]):
                a.places[row["chained"]] = b
        if isinstance(row.get("is"), dict) and "list" in row["is"]:
            return nodes
        return nodes[0] if nodes else None
    if how == "nested":
        if not links:
            return value
        def make(v, counter):
            counter[0] += 1
            node = Obj(cls, {p: None for p in others + links}, counter[0] - 1)
            if isinstance(v, list):
                for place, child in zip(links, v):
                    node.places[place] = make(child, counter)
            elif others:
                node.places[others[0]] = v
            return node
        return make(value, [0])
    if how == "call-sequence":
        return value
    return value   # edge-list is read by the builder; an unknown reading keeps the stored value (types.json readings.about)


def plain(value):
    """A read value back as plain JSON, for comparing and showing."""
    if isinstance(value, Obj):
        return {p: plain(v) if not isinstance(v, Obj) else v.cls for p, v in value.places.items()}
    if isinstance(value, Row):
        return [plain(v) for v in value.values]
    if isinstance(value, list):
        return [plain(v) for v in value]
    if isinstance(value, dict):
        return {k: plain(v) for k, v in value.items()}
    return value


def item_text(value):
    """What an item of a list is written as, alone in a part: a number of five digits or more grouped (figure.json placeholders.grouped)."""
    return ff.estimate_text(value) if ff.is_number(value) else shown(value)


def same_words(a, b):
    """Two texts of one words, or of one number written with and without thousands separators."""
    return a == b or (isinstance(a, str) and isinstance(b, str) and NUMBER_WORD.fullmatch(a) is not None and NUMBER_WORD.fullmatch(b) is not None and a.replace(",", "") == b.replace(",", ""))


def shown(value):
    """A value as a text: formats/types.json text. An object shows the name of its class."""
    if isinstance(value, Obj):
        return value.cls
    if isinstance(value, Row):
        return "[" + ", ".join(shown(v) for v in value.values) + "]"
    if isinstance(value, list):
        return "[" + ", ".join(shown(v) for v in value) + "]"
    if isinstance(value, dict):
        return "{" + ", ".join(f"{k}: {shown(v)}" for k, v in value.items()) + "}"
    return ff.shown(None, value)


def follow(value, steps, item=None):
    """A path from a read value. KeyError if it leads nowhere. item is (key, at, value) inside a from, for [.] and [.$at]."""
    for step in steps:
        if step in ("$len", "$last"):
            size = len(value.values if isinstance(value, Row) else value) if isinstance(value, (list, dict, str, Row)) else None
            if size is None:
                raise KeyError(step)
            value = size if step == "$len" else size - 1
            continue
        if step.startswith("["):
            inner = step[1:-1]
            if inner in (".", ".$at"):
                if item is None:
                    raise KeyError(step)
                key = item[2] if inner == "." else item[1]
                key = plain(key)
            elif inner.startswith('"'):
                key = json.loads(inner)
            elif re.fullmatch(r"-?[0-9]+", inner):
                key = int(inner)
            else:
                raise KeyError(step)   # a lookup by a variable of the run: no run in this build
        else:
            key = step
        if isinstance(value, Obj):
            if not isinstance(key, str) or key not in value.places:
                raise KeyError(step)
            value = value.places[key]
        elif isinstance(value, Row):
            if isinstance(key, int) and not isinstance(key, bool):
                if not -len(value.values) <= key < len(value.values):
                    raise KeyError(step)
                value = value.values[key]
            elif key in value.columns:
                value = value.values[value.columns.index(key)] if value.columns.index(key) < len(value.values) else None
            else:
                raise KeyError(step)
        elif isinstance(value, (list, str)):
            if isinstance(key, bool) or not isinstance(key, int) or not -len(value) <= key < len(value):
                raise KeyError(step)
            value = value[key]
        elif isinstance(value, dict):
            if isinstance(key, int) and not isinstance(key, bool) and key not in value:
                key = str(key)
            if key not in value:
                raise KeyError(step)
            value = value[key]
        else:
            raise KeyError(step)
    return value


# ---------------------------------------------------------------------------------------------------------------------------
# The session and its one state.

def context_of(session):
    """figure_format's context from a session's facts, or None when no question is at hand (facts null)."""
    facts = session.get("facts")
    if facts is None:
        return None
    example = facts.get("example") or {}
    tests = {}
    if example:
        if "tables" in example:
            tests[example["id"]] = {"args": {n: t["rows"] for n, t in example["tables"].items()}, "expected": example.get("out")}
        else:
            tests[example["id"]] = {"args": example.get("args", {}), "expected": example.get("out")}
    context = {
        "estimates": [a["id"] for a in facts.get("assumptions", [])] + [f["id"] for f in facts.get("formulas", [])],
        "tests": tests,
        "params": {p["name"]: p["type"] for p in facts.get("params", [])},
        "tables": {t["name"]: t["columns"] for t in facts.get("tables", [])},
        "solutions": list(facts.get("solutions", [])),
        "stages": [s[0] for s in facts.get("stages", [])],
        "figures": sorted({f["id"] for f in facts.get("figures", [])} | {f["id"] for f in session.get("figures", []) or []}),
    }
    for run in session.get("runs") or []:   # a stored run brings its test, a hidden one included, and its solution
        tests.setdefault(run["test"], {"args": run.get("args", {}), "expected": run.get("expected")})
        if run["solution"] not in context["solutions"]:
            context["solutions"].append(run["solution"])
    return context


def read_by_reading(figure, problem):
    """Whether a problem is figure_format's path check on a from that names a reading (from.read): the check follows the
    stored value's plain shape, and the reading makes objects with other places, so the check does not apply. The places
    are read again when the from is built, and a place with no value leaves its part absent (R4)."""
    code, at, _ = problem
    if code != "unbound-name" or not at.endswith(".from"):
        return False
    node = figure
    for step in re.findall(r"[A-Za-z]+|\[[0-9]+\]", at):
        node = node[int(step[1:-1])] if step.startswith("[") else node.get(step, {}) if isinstance(node, dict) else {}
    return isinstance(node, dict) and "read" in node


def needs_run(doc):
    """figure.json engine.noRun: data.run, or any run., was., @name in an address (a mark's at or to), keep, when or fill.
    An @ in words, a label's or a cell's, is no address."""
    def walk(node, key):
        if isinstance(node, str):
            return bool(re.search(r"\{\{(?:run|was)\.", node) or key in ("at", "to") and re.search(r"@[A-Za-z_]", node))
        if isinstance(node, list):
            return any(walk(item, key) for item in node)
        if isinstance(node, dict):
            return any(k in ("keep", "when", "fill") or walk(v, k) for k, v in node.items())
        return False
    return "run" in doc.get("data", {}) or walk(doc, None)


def held_run(figure, session):
    """The stored run (formats/board.schema.json run) a figure's data.run names among the session's runs, or None: the page
    holds no trace of it (figure.json engine.noRun)."""
    data = figure.get("data", {}) if isinstance(figure, dict) else {}
    run = data.get("run")
    if not isinstance(run, dict):
        return None
    test = run.get("test") or data.get("test") or "given"
    return next((r for r in session.get("runs") or [] if r["solution"] == run.get("solution") and r["test"] == test), None)


def run_states(figure, session, held=None):
    """The states a figure bound to a run is shown at, one per step from the start (figure.json steps), or None when the
    session holds no trace of its run. Each is a state of states_of with the run's step under at, every step under trace,
    and the run's test under runTest; `in` and `out` are the run's test, read by their types."""
    held = held or held_run(figure, session)
    if held is None:
        return None
    walk = {k: v for k, v in figure["data"]["run"].items() if k not in ("test",)}
    steps = ff.replay(held["trace"], walk)
    base = states_of(figure, session, held)[0]
    return [dict(base, at=st, trace=steps, runTest={"args": held["args"], "expected": held.get("expected")}, memo={}, step=k, steps=len(steps))
            for k, st in enumerate(steps)]


def opening(figure, states):
    """The step a figure bound to a run opens on: the start, or the end when data.run.opens says end (steps.opens)."""
    return len(states) - 1 if figure["data"]["run"].get("opens") == "end" else 0


def states_of(figure, session, trace=None):
    """The states a figure is shown at: one with no run. `in` and `out` come from the example in view, read by their types, or
    from the run's test when trace is a stored run; `given` from data.given and what data.derive works out; `estimates` from
    the session's values."""
    facts = session.get("facts") or {}
    example = facts.get("example") or {}
    if trace is not None:
        example = {"id": trace["test"], "args": trace.get("args") or {}, "out": trace.get("expected")}
    data = figure.get("data", {})
    types = {p["name"]: p["type"] for p in facts.get("params", [])}
    columns = {t["name"]: t["columns"] for t in facts.get("tables", [])}
    raw_in, read_in = {}, {}
    if "tables" in example:
        for name, table in example["tables"].items():
            raw_in[name] = table.get("rows", [])
            read_in[name] = read(raw_in[name], "table", table.get("columns") or columns.get(name))
        out = read(example.get("out"), "answer") if isinstance(example.get("out"), dict) else example.get("out")
    else:
        for name, value in (example.get("args") or {}).items():
            raw_in[name] = value
            read_in[name] = read(value, "table", columns[name]) if name in columns else read(value, types.get(name)) if name in types else value
        out = example.get("out")
    given = dict(data.get("given", {}))
    try:
        given.update(ff.derived(data))
    except ValueError:
        pass
    estimates = dict((session.get("values") or {}).get("estimates", {}))
    texts = dict((session.get("values") or {}).get("estimateTexts", {}))
    return [{"in": read_in, "raw": raw_in, "given": given, "estimates": estimates, "estimateTexts": texts, "grouped": estimates_grouped(figure, estimates),
             "out": out, "run": None, "was": None, "step": 0, "steps": 1, "wrote": [], "read": [], "test": example.get("id")}]


def value_of(ref, state, item=None):
    """What one placeholder reads. KeyError if it has no value. item is (key, at, value) inside a from."""
    if ref.startswith("."):
        if item is None:
            raise KeyError(ref)
        steps = ITEM_STEP.findall(ref[1:]) if ref != "." else []
        key, at, value = item
        if steps and steps[0] in ("$at", "$key"):
            return follow(at if steps[0] == "$at" else key, steps[1:], item)
        if steps and steps[0] in ("$call", "$out", "$kids", "$by") and not (isinstance(value, RunMap) and steps[0] in value):
            raise KeyError(ref)
        return follow(value, steps, item)
    steps = ITEM_STEP.findall(ref)
    scope = steps[0]
    if scope in ("run", "was"):
        return run_value(ref, state, item)
    if scope == "in":
        if len(steps) < 2 or steps[1] not in state["in"]:
            raise KeyError(ref)
        return follow(state["in"][steps[1]], steps[2:], item)
    if scope == "out":
        if state["out"] is None and steps[1:]:
            raise KeyError(ref)
        return follow(state["out"], steps[1:], item)
    if scope == "given":
        if len(steps) < 2 or steps[1] not in state["given"]:
            raise KeyError(ref)
        return follow(state["given"][steps[1]], steps[2:], item)
    if ref in state["estimates"]:
        return state["estimates"][ref]
    raise KeyError(ref)


def raw_of(ref, state):
    """The stored value under a placeholder, before its type reads it: what a from with read reads again."""
    steps = ITEM_STEP.findall(ref)
    if steps[0] == "in" and len(steps) > 1 and steps[1] in state["raw"]:
        return follow(state["raw"][steps[1]], steps[2:])
    return plain(value_of(ref, state))


def names_estimate(ref):
    """Whether a placeholder names an estimate: one name with no scope (figure.json placeholders.scopes.none)."""
    steps = ITEM_STEP.findall(ref)
    return not ref.startswith(".") and len(steps) == 1 and steps[0] not in ("in", "out", "run", "was", "given")


CODE_WORDS = {"id", "ids", "code", "codes", "key", "hash", "seed", "year", "port", "zip", "pin", "phone", "version", "serial", "token", "uuid", "isbn"}


def groupable(ref, around=None):
    """Whether a number a placeholder writes may have thousands separators (figure.json placeholders.grouped): not when the
    name it reads ends in a code word or is a position ($at, $key, $call, $last), and not when the words round it make a
    code with it ("user-48213", "v12345", "id:12345"). around is (text, start, end) of the placeholder in its text."""
    last = re.sub(r"\[[^\]]*\]", "", ref).split(".")[-1]
    if last.startswith("$"):
        return last == "$len"
    if re.sub(r"([a-z0-9])([A-Z])", r"\1_\2", last).lower().split("_")[-1] in CODE_WORDS:
        return False
    if around is None:
        return True
    text, start, end = around
    b, b2, a, a2 = (text[i] if 0 <= i < len(text) else "" for i in (start - 1, start - 2, end, end + 1))
    if b and re.match(r"[A-Za-z0-9_#@:/]", b) or (b and re.match(r"[-.]", b) and b2 and re.match(r"[A-Za-z0-9]", b2)):
        return False
    return not (a and re.match(r"[A-Za-z0-9_#@:]", a) or (a and re.match(r"[-.]", a) and a2 and re.match(r"[A-Za-z0-9]", a2)))


def text_of(ref, value, state=None, words=True, around=None):
    """A placeholder's value as a text: an estimate's as figure.json placeholders.estimates writes it, in words the page's
    text with its unit when values.estimateTexts has one, else its number grouped from four digits when the state's figure
    shows a grouped estimate; any other's as shown. A bound value (words=False) always writes the number."""
    texts = (state or {}).get("estimateTexts") or {}
    if words and names_estimate(ref) and isinstance(texts.get(ref), str):
        return texts[ref]
    if names_estimate(ref) and ff.is_number(value):
        return ff.estimate_text(value, bool((state or {}).get("grouped")))
    if ff.is_number(value) and words and groupable(ref, around):
        return ff.estimate_text(value)
    return shown(value)


def estimates_grouped(doc, estimates):
    """Whether a figure shows a grouped estimate (figure.json placeholders.estimates): a placeholder anywhere in it names an
    estimate whose whole part has five digits or more. A scene is one figure."""
    def texts(x):
        if isinstance(x, str):
            yield x
        elif isinstance(x, dict):
            for v in x.values():
                yield from texts(v)
        elif isinstance(x, list):
            for v in x:
                yield from texts(v)
    for text in texts(doc):
        for m in ONE.finditer(text):
            value = estimates.get(m.group(1)) if names_estimate(m.group(1)) else None
            if ff.is_number(value) and "," in (ff.estimate_text(value) or ""):
                return True
    return False


def fill(text, state, item=None):
    """A text with every placeholder filled. A placeholder with no value gives an empty text (R4)."""
    def one(m):
        try:
            return text_of(m.group(1), value_of(m.group(1), state, item), state, around=(text, m.start(), m.end()))
        except KeyError:
            return ""
    return ONE.sub(one, text)


def lone(text):
    """The placeholder a text is exactly, or None."""
    m = ONE.fullmatch(text or "")
    return m.group(1) if m else None


# ---------------------------------------------------------------------------------------------------------------------------
# The builder: what a from makes, as written parts (figure.json builder; types.json readings).

def held(value):
    """The items a value holds, each with its key (figure.json builder.each; engine.held): a list, a set, a map, a text, the
    numbers from 1 up to a whole number of 0 or more, and anything else as one item."""
    if isinstance(value, bool) or value is None:
        return [(None, value)]
    if isinstance(value, (int, float)):
        if value >= 0 and float(value).is_integer():
            return [(i, i + 1) for i in range(min(int(value), ff.MOST_PARTS + 1))]
        return [(None, value)]
    if isinstance(value, Row):
        return list(enumerate(value.values))
    if isinstance(value, (list, str)):
        return list(enumerate(value))
    if isinstance(value, dict):
        return list(value.items())
    return [(None, value)]


def is_thing(v):
    return isinstance(v, (Obj, Row, list, dict))


def edge_list(spec, value, state):
    """The reading edge-list: (nodes as [(name, None)], lines as [(i, line, a, b)])."""
    picks = [ITEM_STEP.findall(p.lstrip(".")) for p in spec.get("pick", [])] or [["[0]"], ["[1]"]]
    lines, names = [], []
    for i, line in enumerate(value if isinstance(value, list) else []):
        try:
            a, b = (follow(line, p) for p in picks[:2])
        except KeyError:
            continue
        lines.append((i, line, a, b))
        for n in (a, b):
            if plain(n) not in names:
                names.append(plain(n))
    listed = []
    if "nodes" in spec:
        try:
            got = value_of(lone(spec["nodes"]), state)
        except KeyError:
            got = []
        listed = [v for _, v in held(got)] if isinstance(got, (list, int)) and not isinstance(got, bool) else []
        if isinstance(got, int) and not isinstance(got, bool):
            start = 1 if any(n == got for n in names) else 0
            listed = list(range(start, got + start))
    order = list(listed) + [n for n in names if n not in listed]
    return order, lines


class Made:
    """The items a from makes, with how each is known and how they link."""

    def __init__(self):
        self.items = []     # dicts: key (as reached), at, value, name (identity text or None), pos (int or None)
        self.links = []     # (from index, to index, link index, label text or None, back, arrow)


def walk(spec, value, state, holder):
    """Every item a from reaches, in the order made, and the lines between them (figure.json builder.once)."""
    made = Made()
    seen = {}
    key_path = ITEM_STEP.findall(spec["key"].lstrip(".")) if "key" in spec else None
    stop = None
    if "stop" in spec:
        try:
            stop = value_of(lone(spec["stop"]), state)
        except KeyError:
            stop = None
    queue = held(value) if "each" in spec or isinstance(value, list) else [] if value is None else [(None, value)]
    by_map = isinstance(value, dict) and "each" in spec
    queue = [(k, v, None, None, by_map) for k, v in queue]
    pending_names = []   # (from index, link index, names) for links that name items by from.key
    while queue:
        key, item, parent, link_no, keyed = queue.pop(0)
        if item is None and parent is not None:
            continue
        mark = id(item) if is_thing(item) else None
        if mark is not None and mark in seen or stop is not None and stop is item:
            if parent is not None and mark in seen:
                made.links.append((parent, seen[mark], link_no, None, False, False))
            continue
        index = len(made.items)
        if mark is not None:
            seen[mark] = index
        name = None
        if key_path is not None:
            try:
                name = shown(follow(item, key_path))
            except KeyError:
                name = None
        elif keyed:
            name = str(key)
        # A key of a map is the part's name, never its position: a map's entry is placed as it comes (figure.json address
        # targets.position), so key 5 of a map whose first entry it is answers to 0.
        pos = item.pos if isinstance(item, (Obj, Row)) and item.pos is not None else (key if isinstance(key, int) and parent is None and "each" in spec and not keyed else None)
        made.items.append({"key": key, "at": index, "value": item, "name": name, "pos": pos, "keyed": keyed, "obj": place_of(item),
                           "call": getattr(item, "call", None)})
        if parent is not None:
            made.links.append((parent, index, link_no, None, False, False))
        for n, link in enumerate(spec.get("links", [])):
            try:
                target = follow(item, ITEM_STEP.findall(link["at"].lstrip("."))) if link["at"] != "." else item
            except KeyError:
                continue
            if link.get("arrow") or link.get("back"):
                made.links.append((index, target, n, None, link.get("back", False), link.get("arrow", False)))
                continue
            through_map = isinstance(target, dict) and not isinstance(target, (Obj, Row))
            members = held(target) if isinstance(target, (list, dict)) and not isinstance(target, Row) else [(None, target)]
            # Through a map only lists, maps and objects are items: its other values are places of the item. Through a list
            # every item but null is one, so a nested list's leaves are parts.
            things = [(k, v) for k, v in members if is_thing(v) or isinstance(target, list) and v is not None and link["at"] == "."]
            if things:
                queue += [(k, v, index, n, through_map) for k, v in things]
            elif key_path is not None:
                names = [shown(v) for _, v in members if v is not None]
                pending_names.append((index, n, names))
    # Links that name items by from.key, and links only drawn or drawn back: resolved once every item is made.
    def find(target):
        if is_thing(target) and id(target) in seen:
            return seen[id(target)]
        if key_path is not None and target is not None and not is_thing(target):
            for i, it in enumerate(made.items):
                if it["name"] == shown(target):
                    return i
        return None
    resolved = []
    for a, b, n, label, back, arrow in made.links:
        if isinstance(b, int) and not back and not arrow:
            resolved.append((a, b, n, label, back, arrow))
            continue
        targets = b if isinstance(b, list) else [b]
        for t in targets:
            i = find(t)
            if i is not None:
                resolved.append((a, i, n, label, back, arrow))
    for a, n, names in pending_names:
        for name in names:
            i = find(name)
            if i is not None:
                resolved.append((a, i, n, None, False, False))
    made.links = resolved
    return made


def item_label(spec, it, state, field="label"):
    """A part's words from a from: label, or the item itself, or its key when it is a map's value reached from a root."""
    item = (it["key"], it["at"], it["value"])
    if field in spec:
        return fill(spec[field], state, item)
    if field == "label":
        if it["keyed"] and "root" in spec:
            return str(it["key"])
        return item_text(it["value"])
    return None


def has_value(spec, it, state, field):
    """Whether every placeholder of a field reads: a from path with no value makes its part absent (R4)."""
    item = (it["key"], it["at"], it["value"])
    for ref in ONE.findall(spec.get(field, "")):
        try:
            value_of(ref, state, item)
        except KeyError:
            return False
    return True


def as_number(text):
    return float(text.replace(",", "")) if NUMBER_WORD.fullmatch(text or "") else None


def tone_of(spec, it, state, apart, text=None):
    """A part's tone by value (figure.json tone.byValue and tone.apart), or None.

    Ruling: a literal is with by compares as a number when it reads as one and the other side is a number. An entry with by
    compares the part's value: its item when that is a number or a text, else its words, read as a number when they read as one."""
    item = (it["key"], it["at"], it["value"]) if it else None
    untyped = lambda words: as_number(words) if isinstance(words, str) and as_number(words) is not None else words
    if "tone" in spec and lone(spec["tone"]):
        try:
            left = value_of(lone(spec["tone"]), state, item)
        except KeyError:
            left = None
        against = left
    elif "tone" in spec:
        left = fill(spec["tone"], state, item)
        against = untyped(left)
    else:
        left = text
        scalar = it is not None and (ff.is_number(it["value"]) or isinstance(it["value"], str))
        against = it["value"] if scalar else untyped(text)
    if "tones" not in spec:
        if "tone" not in spec or left is None:
            return None
        k = shown(left)
        if k not in apart:
            apart[k] = APART[len(apart)] if len(apart) < len(APART) else None
        return apart[k]
    for entry in spec["tones"]:
        if "by" not in entry:
            if same_words(shown(left), fill(entry["is"], state, item)):
                return entry["tone"]
            continue
        if lone(entry["is"]):
            try:
                right = value_of(lone(entry["is"]), state, item)
            except KeyError:
                continue
        else:
            right = entry["is"]
            if ff.is_number(plain(against)) and as_number(right) is not None:
                right = as_number(right)
        l, r = plain(against), plain(right)
        if entry["by"] == "in" and isinstance(r, list):
            if any(x == l for x in r):
                return entry["tone"]
            continue
        if ff.compares(l, entry["by"], r):
            return entry["tone"]
    return None


def digits_text(value, spec, widest):
    """A whole number written in a base, padded to the width (types.json text.digits)."""
    d = spec["digits"]
    if not (ff.is_number(value) and float(value).is_integer() and value >= 0):
        return shown(value)
    n, base, out = int(value), d["base"], ""
    while True:
        out = "0123456789abcdefghijklmnopqrstuvwxyz"[n % base] + out
        n //= base
        if n == 0:
            break
    return out.rjust(d.get("width", widest), "0")


def widest_digits(spec, items):
    if "digits" not in spec or "width" in spec["digits"]:
        return 0
    probe = {"digits": {"base": spec["digits"]["base"], "width": 1}}
    return max([len(digits_text(it["value"], probe, 1)) for it in items if ff.is_number(it["value"])] or [1])


# ---------------------------------------------------------------------------------------------------------------------------
# Resolve.

class Ctx:
    """What resolving one figure (or one scene) keeps: made parts' identities by path, the tones that tell values apart, and
    the arrows a from or a join draws, which become arrow marks."""

    def __init__(self, state, session, base=""):
        self.state, self.session = state, session
        self.made = {}      # path -> {"name": text or None, "pos": int or None}
        self.apart = {}
        self.arrows = []    # (base path, from path, to path, words)
        self.originals = {}  # each figure as stored, by member id (None for a figure that is no scene): what $wrote reads


def node_id(i):
    return f"n{i}"


def build_strip(strip, path, ctx):
    spec = strip.pop("from")
    value = from_value(spec, ctx.state)
    made = walk(spec, value, ctx.state, "strip")
    widest = widest_digits(spec, made.items)
    cells = []
    for i, it in enumerate(made.items):
        item = (it["key"], it["at"], it["value"])
        text = digits_text(it["value"], spec, widest) if "digits" in spec else item_label(spec, it, ctx.state)
        cell = {"text": text}
        if "value" in spec:
            cell["sub"] = fill(spec["value"], ctx.state, item)
            if not cell["sub"]:
                del cell["sub"]
        tone = tone_of(spec, it, ctx.state, ctx.apart, text)
        if "mark" in spec and mark_holds(spec, it):
            tone = tone or "accent"
        unwritten = not is_written(spec, value, it, ctx.state)
        if unwritten and spec["fill"] == "dim":
            tone = tone or "muted"
        elif unwritten:
            cell = {"text": ""}
            tone = None
        if tone:
            cell["tone"] = tone
        cells.append(cell)
        ctx.made[f"{path}/cells/{i}"] = identity(spec, it, i)
        if not has_value(spec, it, ctx.state, "label") or unwritten and spec["fill"] == "written":
            ctx.made[f"{path}/cells/{i}"]["absent"] = True
    strip["cells"] = cells or [{"text": ""}]
    if not cells:
        ctx.made[f"{path}/cells/0"] = {"name": None, "pos": 0, "absent": True}
    for a, b, n, label, back, arrow in made.links:
        link = spec["links"][n]
        if arrow:
            ctx.arrows.append((f"{path}/cells/{a}", f"{path}/cells/{b}", fill(link.get("label", ""), ctx.state, None) or None))
    return strip, any(spec["links"][n].get("back") for _, _, n, _, _, _ in made.links) or any(l.get("back") for l in spec.get("links", []))


def is_written(spec, root, it, state, column=None):
    """figure.json steps.written: whether a frame has written the place an item of a from over a list of the run was made
    from (its position in the list, or column of that item for a grid's cell). Without fill, or with fill all, every part is."""
    if spec.get("fill") in (None, "all") or state.get("at") is None:
        return True
    holder, at = (root, it["key"]) if column is None else (it["value"], column)
    if place_of(holder) is None or not isinstance(holder, list) or not isinstance(at, int):
        return True
    return f"{place_of(holder)}[{at}]" in state["at"]["written"]


def mark_holds(spec, it):
    try:
        return follow(it["value"], ITEM_STEP.findall(spec["mark"].lstrip("."))) is True
    except KeyError:
        return False


def identity(spec, it, index):
    """How a made part is known (figure.json identity.made): a name (from.key, a key in a map, an edge-list name) or a position
    as the value's reading counts it; or, for a list, a map or an object of a run, the object it was made from (obj)."""
    obj = {"obj": it["obj"]} if it.get("obj") else {"call": it["call"]} if it.get("call") is not None else {}
    if it["name"] is not None:
        return {"name": it["name"], "pos": it["pos"] if it["pos"] is not None else index, **obj}
    return {"name": None, "pos": it["pos"] if it["pos"] is not None else index, **obj}


def from_value(spec, state):
    ref = lone(spec.get("each") or spec.get("root"))
    try:
        if "read" in spec:
            how = spec["read"]
            raw = raw_of(ref, state)
            return raw if how == "edge-list" else read(raw, None, None, how, Shaped(spec))
        return value_of(ref, state)
    except KeyError:
        return []


def build_grid(grid, path, ctx):
    spec = grid.pop("from")
    value = from_value(spec, ctx.state)
    made = walk({k: v for k, v in spec.items() if k != "links"}, value, ctx.state, "grid")
    picks = [ITEM_STEP.findall(p.lstrip(".")) if p != "." else [] for p in spec.get("pick", [])]
    widest = widest_digits(spec, made.items)
    rows, row_tones, heads = [], [], None
    for i, it in enumerate(made.items):
        v = it["value"]
        item = (it["key"], it["at"], v)
        if picks:
            cells = []
            for p in picks:
                try:
                    cells.append(follow(v, p, item))
                except KeyError:
                    cells.append(None)
        elif "digits" in spec:
            cells = list(digits_text(v, spec, widest))
        elif isinstance(v, Row):
            cells = list(v.values)
            heads = heads or v.columns
        elif isinstance(v, str):
            cells = list(v)
        elif isinstance(v, list):
            cells = list(v)
        elif isinstance(v, dict):
            cells, heads = list(v.values()), heads or list(v.keys())
        elif isinstance(v, Obj):
            cells, heads = list(v.places.values()), heads or list(v.places.keys())
        else:
            cells = [v]
        texts = [None if c is None and isinstance(v, Row) else item_text(c) if not isinstance(c, str) else c for c in cells]
        if spec.get("fill") == "written":   # a cell no frame has written yet holds its slot, empty (steps.written)
            texts = ["" if not is_written(spec, value, it, ctx.state, c) else t for c, t in enumerate(texts)]
        rows.append(texts)
        row_tone = tone_of(spec, it, ctx.state, ctx.apart, None) if "tone" in spec else None
        row_tones.append(row_tone)
        ctx.made[f"{path}/cells/{i}"] = identity(spec, it, i)
    width = max([len(r) for r in rows] + [1])
    own = [len(r) for r in rows] or [0]   # a row's own cells, before the padding that makes the grid square
    rows = [r + [""] * (width - len(r)) for r in rows] or [[""]]
    if not made.items:
        ctx.made[f"{path}/cells/0"] = {"name": None, "pos": 0, "absent": True}
    grid["cells"] = rows
    if "columns" not in grid and heads and isinstance(made.items[0]["value"], Row) and picks:
        grid["columns"] = [p.lstrip(".") for p in spec.get("pick", [])]
    elif "columns" not in grid and heads and not picks:
        grid["columns"] = [str(h) for h in heads]
    # Tone by value: per row when the from has tone, else each cell by its own text. A resolved grid holds a tone only by
    # text (grid.tones), so the tones are written as the exact texts that take them, first row first, and a text two cells
    # would tone differently is refused (figure.json tone.byValue).
    tones = list(grid.get("tones", []))
    seen = {t["is"] for t in tones if "by" not in t}
    took = {}
    for r, row in enumerate(rows):
        for c, text in enumerate(row):
            if text is None:
                continue
            tone = row_tones[r] if "tone" in spec else tone_of({"tones": spec["tones"]}, None, ctx.state, ctx.apart, text) if "tones" in spec else None
            if c < own[r] and took.setdefault(text, tone) != tone:
                where = re.sub(r"/(\d+)", r"[\1]", path).strip("/").replace("/", ".")
                raise Refused("newer-format", f"{where}.tones", f"this board tints a grid's cells only by their own text, and two cells reading {json.dumps(text)} take different tones")
            if tone and text not in seen:
                tones.append({"is": text, "tone": tone})
                seen.add(text)
    if tones:
        grid["tones"] = tones
    return grid


def tone_written_grid(grid, ctx):
    """A written grid's tones by value, written as the texts that take them, first row first: a resolved grid holds a tone
    only by text (figure.json tone.byValue)."""
    tones = []
    for row in grid.get("cells", []):
        for text in row:
            if text is None or any(t["is"] == text for t in tones):
                continue
            tone = tone_of({"tones": grid["tones"]}, None, ctx.state, ctx.apart, text)
            if tone:
                tones.append({"is": text, "tone": tone})
    if tones:
        grid["tones"] = tones
    else:
        del grid["tones"]


def spread(headings, state):
    """Headings, a bound one giving one for each item of its value (figure.json builder; body_problems)."""
    out = []
    for h in headings:
        ref = lone(h)
        if ref:
            try:
                v = value_of(ref, state)
            except KeyError:
                out.append("")
                continue
            if isinstance(v, (list, Row)):
                out += [shown(x) for _, x in held(v)]
                continue
        out.append(fill(h, state))
    return out


def bound(text, state, item=None):
    """A bound field (a point's value and place, a span's ends): the value's text in braces, or None when it has none."""
    ref = lone(text)
    try:
        v = value_of(ref, state, item) if ref else None
    except KeyError:
        return None
    if v is None:
        return None
    t = text_of(ref, v, state, words=False)
    return "{{" + t + "}}" if t and "{" not in t and "}" not in t else None


EMPTY_BOUND = "{{ }}"   # a bound field with no value: the part is absent and holds its slot


def build_series(series, path, ctx):
    spec = series.pop("from")
    value = from_value(spec, ctx.state)
    made = walk(spec, value, ctx.state, "series")
    picks = [ITEM_STEP.findall(p.lstrip(".")) if p != "." else [] for p in spec.get("pick", [])]
    points = []
    for i, it in enumerate(made.items):
        v, item = it["value"], (it["key"], it["at"], it["value"])
        point = {}
        absent = False
        if "value" in spec:
            val = bound(spec["value"], ctx.state, item)
        elif len(picks) == 2:
            try:
                val = bound("{{.}}", ctx.state, (None, None, follow(v, picks[1], item)))
                x = bound("{{.}}", ctx.state, (None, None, follow(v, picks[0], item)))
                if x:
                    point["x"] = x
            except KeyError:
                val = None
        elif len(picks) == 1:
            try:
                val = bound("{{.}}", ctx.state, (None, None, follow(v, picks[0], item)))
            except KeyError:
                val = None
        else:
            val = bound("{{.}}", ctx.state, item)
        if val is None:
            val, absent = EMPTY_BOUND, True
        point["value"] = val
        if "label" in spec:
            point["label"] = fill(spec["label"], ctx.state, item) or None
            if point["label"] is None:
                del point["label"]
        tone = tone_of(spec, it, ctx.state, ctx.apart, shown(v))
        if tone:
            point["tone"] = tone
        points.append(dict(sorted(point.items(), key=lambda kv: ["x", "value", "label", "tone"].index(kv[0]))))
        ctx.made[f"{path}/points/{i}"] = identity(spec, it, i) | ({"absent": True} if absent else {})
    series["points"] = points or [{"value": EMPTY_BOUND}]
    if not points:
        ctx.made[f"{path}/points/0"] = {"name": None, "pos": 0, "absent": True}
    return series


def build_band(band, path, ctx):
    spec = band.pop("from")
    value = from_value(spec, ctx.state)
    made = walk(spec, value, ctx.state, "band")
    picks = [ITEM_STEP.findall(p.lstrip(".")) for p in spec.get("pick", [])] or [["[0]"], ["[1]"]]
    spans = []
    for i, it in enumerate(made.items):
        v, item = it["value"], (it["key"], it["at"], it["value"])
        if ff.is_number(v):
            start = end = bound("{{.}}", ctx.state, item)
        else:
            try:
                start = bound("{{.}}", ctx.state, (None, None, follow(v, picks[0], item)))
                end = bound("{{.}}", ctx.state, (None, None, follow(v, picks[1], item)))
            except KeyError:
                start = end = None
        absent = start is None or end is None
        span = {"start": start or EMPTY_BOUND, "end": end or EMPTY_BOUND}
        if "label" in spec:
            label = fill(spec["label"], ctx.state, item)
            if label:
                span["label"] = label
        tone = tone_of(spec, it, ctx.state, ctx.apart, shown(v))
        if tone:
            span["tone"] = tone
        spans.append(span)
        ctx.made[f"{path}/spans/{i}"] = identity(spec, it, i) | ({"absent": True} if absent else {})
    band["spans"] = spans or [{"start": EMPTY_BOUND, "end": EMPTY_BOUND}]
    if not spans:
        ctx.made[f"{path}/spans/0"] = {"name": None, "pos": 0, "absent": True}
    return band


def build_tree(tree, path, ctx):
    spec = tree.pop("from")
    value = from_value(spec, ctx.state)
    made = walk(spec, value, ctx.state, "tree")
    parent, side, edge = {}, {}, {}
    for a, b, n, label, back, arrow in made.links:
        if arrow:
            ctx.arrows.append((f"{path}/nodes/{a}", f"{path}/nodes/{b}", fill(spec["links"][n].get("label", ""), ctx.state) or None))
            continue
        child, up = (a, b) if back else (b, a)
        if child in parent or child == up:
            continue
        parent[child] = up
        side[child] = "left" if n == 0 else "right" if n == 1 else None
        # from.edge reads the node's own item (the choice that made it); else the link's label, read from the parent.
        if "edge" in spec:
            edge[child] = fill(spec["edge"], ctx.state, (made.items[child]["key"], made.items[child]["at"], made.items[child]["value"]))
        elif spec["links"][n].get("label"):
            edge[child] = fill(spec["links"][n]["label"], ctx.state, (made.items[up]["key"], up, made.items[up]["value"]))
    nodes = []
    binary = tree.get("style") == "binary"
    for i, it in enumerate(made.items):
        item = (it["key"], it["at"], it["value"])
        node = {"id": node_id(i), "label": item_label(spec, it, ctx.state)}
        absent = not has_value(spec, it, ctx.state, "label")
        if "value" in spec:
            v = fill(spec["value"], ctx.state, item)
            if v:
                node["value"] = v
        if i in parent:
            node["parent"] = node_id(parent[i])
            if binary and side[i]:
                node["side"] = side[i]
            if i in edge and edge[i]:
                node["edge"] = edge[i]
        if "mark" in spec and mark_holds(spec, it):
            node["end"] = True
        tone = tone_of(spec, it, ctx.state, ctx.apart, node["label"])
        if tone:
            node["tone"] = tone
        nodes.append(node)
        ctx.made[f"{path}/nodes/{i}"] = identity(spec, it, i) | ({"absent": True} if absent else {})
    tree["nodes"] = nodes or [{"id": node_id(0), "label": ""}]
    if not nodes:
        ctx.made[f"{path}/nodes/0"] = {"name": None, "pos": 0, "absent": True}
    return tree


def build_network(net, path, ctx):
    spec = net.pop("from")
    value = from_value(spec, ctx.state)
    directed = net.get("directed", net.get("style", "free") != "free")
    nodes, edges = [], []
    if spec.get("read") == "edge-list":
        order, lines = edge_list(spec, value, ctx.state)
        index = {json.dumps(n): i for i, n in enumerate(order)}
        for i, name in enumerate(order):
            node = {"id": node_id(i), "label": shown(name)}
            if "value" in spec:   # types.json edge-list: from.value is a node's second text, the item being its name
                v = fill(spec["value"], ctx.state, (name, i, name))
                if v:
                    node["value"] = v
            nodes.append(node)
            ctx.made[f"{path}/nodes/{i}"] = {"name": shown(name), "pos": i}
        for k, (i, line, a, b) in enumerate(lines):
            e = {"from": node_id(index[json.dumps(plain(a))]), "to": node_id(index[json.dumps(plain(b))])}
            if "label" in spec:
                words = fill(spec["label"], ctx.state, (i, i, line))
                if words:
                    e["label"] = words
            tone = tone_of(spec, {"key": i, "at": i, "value": line}, ctx.state, ctx.apart, None) if "tone" in spec or "tones" in spec else None
            if tone:
                e["tone"] = tone
            edges.append(e)
    else:
        made = walk(spec, value, ctx.state, "network")
        for i, it in enumerate(made.items):
            item = (it["key"], it["at"], it["value"])
            node = {"id": node_id(i), "label": item_label(spec, it, ctx.state)}
            if not node["label"]:
                del node["label"]
            if "value" in spec:
                v = fill(spec["value"], ctx.state, item)
                if v:
                    node["value"] = v
            if "mark" in spec and mark_holds(spec, it):
                node["kind"] = "end"
            tone = tone_of(spec, it, ctx.state, ctx.apart, node.get("label", ""))
            if tone:
                node["tone"] = tone
            nodes.append(node)
            ctx.made[f"{path}/nodes/{i}"] = identity(spec, it, i) | ({} if has_value(spec, it, ctx.state, "label") else {"absent": True})
        pairs = set()
        for a, b, n, label, back, arrow in made.links:
            x, y = (b, a) if back else (a, b)
            pair = (x, y) if directed else tuple(sorted((x, y)))
            if pair in pairs and not directed:
                continue
            pairs.add(pair)
            e = {"from": node_id(x), "to": node_id(y)}
            link = spec["links"][n]
            if link.get("label"):
                words = fill(link["label"], ctx.state, (made.items[a]["key"], a, made.items[a]["value"]))
                if words:
                    e["label"] = words
            edges.append(e)
    net["nodes"] = nodes or [{"id": node_id(0)}]
    if not nodes:
        ctx.made[f"{path}/nodes/0"] = {"name": None, "pos": 0, "absent": True}
    net["edges"] = edges
    return net


def build_card(card, path, ctx, hidden_type=None):
    """A card's from makes items, each a key and a value (R5). A value of a hidden type gives one line, its class's name."""
    spec = card.pop("from")
    value = from_value(spec, ctx.state)
    if isinstance(value, Obj) and value.hidden:
        card["lines"] = [{"text": value.cls}]
        return card
    made = walk({k: v for k, v in spec.items() if k not in ("links",)}, value, ctx.state, "card")
    items = []
    for i, it in enumerate(made.items):
        item = (it["key"], it["at"], it["value"])
        key = fill(spec["label"], ctx.state, item) if "label" in spec else shown(it["key"] if it["key"] is not None else i)
        val = fill(spec["value"], ctx.state, item) if "value" in spec else digits_text(it["value"], spec, 1) if "digits" in spec else item_text(it["value"])
        entry = {"key": key or " ", "value": val or " "}
        tone = tone_of(spec, it, ctx.state, ctx.apart, val)
        if tone:
            entry["tone"] = tone
        items.append(entry)
        ctx.made[f"{path}/items/{i}"] = identity(spec, it, i)
    card["items"] = items or [{"key": " ", "value": " "}]
    return card


def fill_texts(node, state, kind=None, field=None):
    """Every text of a written figure with its placeholders filled; a bound field keeps its braces around the value's text."""
    if isinstance(node, dict):
        for k, v in list(node.items()):
            if k in ("from", "data", "marks"):
                continue
            if isinstance(v, str):
                if (kind, k) in BOUND:
                    b = bound(v, state)
                    node[k] = b if b else EMPTY_BOUND
                    # A point's value that is an estimate with a text on the page is labelled with that text, unit and all.
                    ref, texts = lone(v), (state or {}).get("estimateTexts") or {}
                    if b and kind == "point" and k == "value" and ref and names_estimate(ref) and isinstance(texts.get(ref), str):
                        node["shown"] = texts[ref]
                elif k in TEXTS:
                    node[k] = fill(v, state)
            elif k in ("columns", "rows") and isinstance(v, list) and all(isinstance(x, str) for x in v):
                node[k] = spread(v, state)
            elif k == "cells" and isinstance(v, list) and v and isinstance(v[0], list):
                node[k] = [[fill(c, state) if isinstance(c, str) else c for c in r] for r in v]
            elif k == "cells" and isinstance(v, list) and v and isinstance(v[0], str):
                node[k] = [fill(c, state) for c in v]
            elif k == "shapes" and isinstance(v, list):
                # A text shape's words are a text like any other (placeholders.form): "text x y size words".
                node[k] = [_shape_text(x, state) for x in v]
            else:
                fill_texts(v, state, {"points": "point", "spans": "span"}.get(k, kind), k)
    elif isinstance(node, list):
        for x in node:
            fill_texts(x, state, kind, field)


def _shape_text(shape, state):
    m = re.match(r"(\s*text(?:\s+\S+){3}\s+)(.*)$", shape) if isinstance(shape, str) else None
    return m.group(1) + fill(m.group(2), state) if m and "{{" in m.group(2) else shape


def defaults(fig):
    """Style and direction written even where they were defaults (figure.json layout.direction; R15)."""
    form = fig["form"]
    body = fig.get(form, {})
    if form == "row":
        body.setdefault("style", "cells")
    elif form == "grid":
        body.setdefault("style", "matrix")
    elif form == "tree":
        body.setdefault("style", "general")
        body.setdefault("direction", "down")
    elif form == "network":
        body.setdefault("style", "free")
        style = body["style"]
        if style in ("system", "flow"):
            body.setdefault("direction", "down")
        elif style in ("states", "classes"):
            body.setdefault("direction", "across")
        body.setdefault("directed", style != "free")


def build_body(fig, base, ctx):
    form = fig["form"]
    body = fig.get(form)
    if not isinstance(body, dict):
        return
    p = f"{base}/{form}"
    if form == "row":
        back = False
        for i, strip in enumerate(body["strips"]):
            if "from" in strip:
                _, b = build_strip(strip, f"{p}/strips/{i}", ctx)
                back = back or b
        if back:
            body["back"] = True
    elif form == "grid" and "from" in body:
        build_grid(body, p, ctx)
    elif form == "grid" and body.get("tones"):
        tone_written_grid(body, ctx)
    elif form == "chart":
        for i, s in enumerate(body.get("series", [])):
            if "from" in s:
                build_series(s, f"{p}/series/{i}", ctx)
        for i, b in enumerate(body.get("bands", [])):
            if "from" in b:
                build_band(b, f"{p}/bands/{i}", ctx)
    elif form == "tree" and "from" in body:
        build_tree(body, p, ctx)
    elif form == "network" and "from" in body:
        build_network(body, p, ctx)
    elif form == "card" and "from" in body:
        build_card(body, p, ctx)


def last_state(figure, session):
    """The state a figure ends in: its given values with those its groups change (reveal.given). Another figure calls its parts
    what it ends up calling them."""
    given = dict((figure.get("data") or {}).get("given") or {})
    for group in figure.get("reveal") or []:
        given.update(group.get("given") or {})
    data = {**(figure.get("data") or {}), "given": given}
    return {**states_of(figure, session)[0], "given": {**given, **ff.derived(data)}}


def of_nodes(fig, session):
    """An actor or a node with of takes the label and kind of that node in another figure of the question (identity.of)."""
    others = {f["id"]: f for f in session.get("figures") or [] if isinstance(f, dict)}
    body = fig.get(fig["form"], {})
    for part in body.get("actors", []) + body.get("nodes", []) if isinstance(body, dict) else []:
        if "of" in part and part["of"] in others:
            other = others[part["of"]]
            for node in (other.get("network") or {}).get("nodes", []):
                if node["id"] == part["id"]:
                    for k in ("label", "kind"):
                        if k in node and k not in part:
                            part[k] = fill(node[k], last_state(other, session)) if k == "label" else node[k]


LEANS = {"bad-format", "bad-body", "bad-target", "bad-id", "unbound-name"}   # a cut figure's refusals that say its examples lean on the rest


def example_groups(figure):
    """The ids of a figure's example groups (figure.json reveal.role): its groups in order, up to the first whose role is not
    example."""
    roles = {}
    for member in figure["figures"] if "figures" in figure else [figure]:
        for grp in member.get("reveal", []):
            roles.setdefault(grp["id"], grp.get("role"))
    out = []
    for grp in groups_of(figure):
        if roles.get(grp["id"]) != "example":
            break
        out.append(grp["id"])
    return out


def held_back(figure, resolved, room):
    """In an interview, the groups of a stored figure its resolution leaves out: every group after its examples. None outside
    an interview, and none for code's figures, which are shown whole."""
    if room != "interview" or figure.get("made") == "code" or "groups" not in resolved:
        return []
    kept = {g["id"] for g in resolved["groups"]}
    return [g["id"] for g in groups_of(figure) if g["id"] not in kept]


def path_pieces(path):
    return [int(p) if p.isdigit() else p.replace("~1", "/").replace("~0", "~") for p in path.split("/")[1:]]


def cut_to(figure, whole, kept):
    """The figure as written, cut to the groups kept: each part the whole resolution puts in another group is taken out at
    its path, outermost only and a later item of a list before an earlier, with the other groups, the stored marks of those
    groups, and its alt and caption, which speak of the whole figure. A part with no place of its own in the figure as
    written can't be cut, and a list the cut leaves empty can't stand: either refuses the figure."""
    fig = copy.deepcopy(figure)
    paths = list(dict.fromkeys(p["path"] for p in whole["parts"] if whole["groups"][p["group"]]["id"] not in kept))
    outer = [p for p in paths if not any(q != p and p.startswith(q + "/") for q in paths)]
    order = lambda path: [(0, n, "") if isinstance(n, int) else (1, 0, n) for n in path_pieces(path)]
    for path in sorted(outer, key=order, reverse=True):
        *head, last = path_pieces(path)
        holder = fig
        for piece in head:
            holder = holder[piece] if isinstance(holder, (dict, list)) and (isinstance(holder, dict) and piece in holder or isinstance(holder, list) and isinstance(piece, int) and piece < len(holder)) else None
        if isinstance(holder, list) and isinstance(last, int) and last < len(holder):
            del holder[last]
            if not holder:
                raise Refused("no-right", "reveal", f"the example groups of {figure['id']} don't stand without the rest: cutting the rest leaves "
                                                    f"{'.'.join(map(str, head))} empty")
        elif isinstance(holder, dict) and last in holder:
            del holder[last]
        else:
            raise Refused("no-right", "reveal", f"the example groups of {figure['id']} don't stand without the rest: {path} is made, not written")
    for member in fig["figures"] if "figures" in fig else [fig]:
        if "reveal" in member:
            member["reveal"] = [g for g in member["reveal"] if g["id"] in kept]
            if not member["reveal"]:
                del member["reveal"]
        if "marks" in member:
            member["marks"] = [m for m in member["marks"] if "reveal" not in m or m["reveal"] in kept]
            if not member["marks"]:
                del member["marks"]
    fig.pop("alt", None)
    fig.pop("caption", None)
    return fig


def resolve(figure, session, state=None):
    """A figure resolved in its session's room. In an interview a writer's figure is only its example groups (figure.json
    reveal.role): it is resolved whole in a lesson first, every part that resolution puts in a later group is
    cut from the figure as written (cut_to), and what is left is resolved in the interview, so nothing of the design reaches
    the layout, the report or an address. A writer's figure with no example group, or whose example groups don't stand
    without the rest, is refused with no-right at reveal; one a drawer made, with no-right at made (figure_format.problems)."""
    if (session.get("room") != "interview" or not isinstance(figure, dict) or figure.get("made") != "writer"
            or isinstance(figure.get("format"), int) and figure["format"] > ff.FORMAT):
        return resolve_whole(figure, session, state)
    shown = example_groups(figure)
    if not shown or len(shown) == len(groups_of(figure)):
        return resolve_whole(figure, session, state)   # figure_format.problems refuses the first
    whole = resolve_whole(figure, dict(session, room="lesson"), state)
    if "refuse" in whole:
        return whole
    try:
        cut = cut_to(figure, whole, set(shown))
    except Refused as r:
        return r.out()
    got = resolve_whole(cut, session, state)
    if "refuse" in got and got["refuse"]["code"] in LEANS:
        return refuse("no-right", "reveal", f"the example groups of {figure['id']} don't stand without the rest: {got['refuse']['hint']}")
    return got


def resolve_whole(figure, session, state=None):
    """A stored figure or scene as if its writer had written every part by hand: placeholders filled, every from
    written out, every tone by value a tone word on its part, style and direction written, no data block. Or a refusal.

    A figure that needs a run is refused with unbound-name at data.run first (R3). Then the checks that need no drawing run
    (figure_format.problems, in the session's room). After the builders run, the limits are counted again on what they made."""
    room = session.get("room", "lesson")
    if isinstance(figure, dict) and isinstance(figure.get("format"), int) and figure["format"] > ff.FORMAT:
        return refuse("newer-format", "format", f"this reads format {ff.FORMAT}")
    bound = isinstance(figure, dict) and needs_run(figure)
    if bound and (state is None or state.get("at") is None):   # R3, before any other check, so every such figure is refused alike
        states = run_states(figure, session)
        if states is None:
            return refuse("unbound-name", "data.run", "the page holds no trace of this run, so a figure bound to it has no value")
        state = states[opening(figure, states)]
    context = context_of(session)
    found = [p for p in ff.problems(figure, context, room) if not read_by_reading(figure, p)]
    if found:
        code, at, hint = found[0]
        return {**refuse(code, at, hint), "problems": [[c, a] for c, a, _ in found]}
    data = figure.get("data", {})
    example = (session.get("facts") or {}).get("example") or {}
    if "test" in data and example and data["test"] != example.get("id") and not bound:
        return refuse("unbound-name", "data.test", f"only the example in view, {example.get('id')}, has values on this board")
    # R13: the board can't show a stored picture file, so it is not on the menu and a show of it is refused alike everywhere.
    for i, member in enumerate(figure["figures"] if "figures" in figure else [figure]):
        if member.get("form") == "picture" and (member.get("picture") or {}).get("file"):
            where = f"figures[{i}].picture.file" if "figures" in figure else "picture.file"
            return refuse("newer-format", where, "the board can't show a stored picture file")
    state = state or states_of(figure, session)[0]
    fig = copy.deepcopy(figure)
    fig.pop("data", None)
    fig.pop("say", None)   # the sentence under a run picture is the page's, off the contract (figure.json steps.say)
    ctx = Ctx(state, session)
    ctx.originals = {m["id"]: m for m in figure["figures"]} if "figures" in figure else {None: figure}
    members = fig["figures"] if "figures" in fig else [fig]
    try:
        for i, member in enumerate(members):
            base = f"/figures/{i}" if "figures" in fig else ""
            of_nodes(member, session)
            fill_texts(member, state)   # its own title, caption, alt and use too; its marks are filled where they are read
            build_body(member, base, ctx)
            defaults(member)
    except Refused as r:   # a grid whose tones its text can't say
        return r.out()
    if "figures" in fig:
        for k in ("title", "caption", "alt", "use"):
            if k in fig:
                fig[k] = fill(fig[k], state)
    for key in ("title", "caption", "alt", "use"):
        if key in fig and not fig[key]:
            del fig[key]
    tidy(fig)
    problem = drawn_limits(fig, room) or schema_limits(fig)
    if problem:
        return refuse(*problem)
    try:
        return assemble(fig, ctx, room)
    except Refused as r:
        return r.out()


REQUIRED_TEXT = {("items", "key"), ("items", "value"), ("messages", "label"), ("groups", "label"), ("frames", "label"), ("lines", "text")}


def tidy(fig):
    """Ruling: a text a placeholder left empty (R4) is left out where the schema lets it go, and is one space where the
    schema needs a text that is not empty (a card item's key and value, a message's label, a group's or frame's label, a
    card line's text). A cell's text and a tree node's label may be empty, and stay so."""
    keep = {("cells", "text"), ("nodes", "label")} if fig.get("form") == "tree" else {("cells", "text")}

    def walk(node, holder):
        if isinstance(node, dict):
            for k in list(node):
                v = node[k]
                if v == "" and k in TEXTS | {"label", "title", "caption"}:
                    if (holder, k) in REQUIRED_TEXT:
                        node[k] = " "
                    elif (holder, k) not in keep:
                        del node[k]
                elif isinstance(v, (dict, list)):
                    walk(v, k if isinstance(v, list) else holder)
        elif isinstance(node, list):
            for x in node:
                walk(x, holder)
    for member in fig["figures"] if "figures" in fig else [fig]:
        walk(member, None)
    for k in ("title", "caption", "alt", "use"):
        if fig.get(k) == "":
            del fig[k]


def schema_limits(fig):
    """What the figure schema still refuses once the builders have run: a list made longer than the schema holds is too-many,
    a text too long is too-long. Anything else would be the reference's own mistake, and is bad-body."""
    errors = sorted(jsonschema.Draft202012Validator(ff.SCHEMA).iter_errors(fig), key=lambda e: list(map(str, e.absolute_path)))
    for e in errors:
        best = e
        while best.context:
            best = max(best.context, key=lambda x: len(list(x.absolute_path)))
        at = ".".join(str(p) if not isinstance(p, int) else f"[{p}]" for p in best.absolute_path).replace(".[", "[")
        if best.validator == "maxItems":
            return ("too-many", at, f"{len(best.instance)} items; this list holds at most {best.validator_value}; use a smaller input")
        if best.validator == "maxLength":
            return ("too-long", at, f"a text of {len(best.instance)} characters; at most {best.validator_value}")
        return ("bad-body", at, best.message[:160])
    return None


def drawn_limits(fig, room):
    """The limits counted on what the builders made (figure.json limits, for maker and engine alike)."""
    size = LIMIT_ROOM.get(room, "lesson")
    for i, member in enumerate(fig["figures"] if "figures" in fig else [fig]):
        where = f"figures[{i}]." if "figures" in fig else ""
        for limit in RULES["limits"]["list"]:
            path = limit.get("count")
            if path and "of" not in limit:
                for value in ff.at_path(member, path):
                    if value is not None and len(value) > limit[size]:
                        return ("too-many", where + path, f"{len(value)}; the limit for {limit['id']} is {limit[size]} here; use a smaller input")
        cells = sum(len(r) for r in member.get("grid", {}).get("cells", []) if isinstance(r, list))
        if cells > ff.LIMITS["grid-cells"][size]:
            return ("too-many", where + "grid.cells", f"{cells} cells; a grid holds at most {ff.LIMITS['grid-cells'][size]} here; use a smaller input")
        for list_path in ("network.nodes", "network.edges", "tree.nodes", "row.strips[].cells"):
            for value in ff.at_path(member, list_path):
                if value is not None and len(value) > ff.MOST_PARTS:
                    return ("too-many", where + list_path, f"{len(value)} parts; no list holds more than {ff.MOST_PARTS}; use a smaller input")
    return None


# ---------------------------------------------------------------------------------------------------------------------------
# Parts: the flat list a resolved figure carries.

def words_name(text):
    """A part's own words, as an address writes them: in double quotes."""
    return '"' + text + '"'


def address_like(name):
    """Whether a made part's name can stand in an address as written: a number or an id."""
    return bool(re.fullmatch(ff.expand("(?:<int>|<id>)", ff.TOKENS), name or ""))


class Parts:
    def __init__(self, ctx):
        self.list, self.ctx, self.keys = [], ctx, set()

    def add(self, path, kind, own_id=None, names=(), words=None, hangs=(), parent=None, group=0, list_path=None, index=None):
        made = self.ctx.made.get(path) if self.ctx else None
        if made is not None:
            if made.get("obj"):   # a part made from an object of a run is known by that object (identity.made)
                key = f"o:{made['obj']}"
            elif made.get("name") is not None:
                key = "k:" + made["name"]
            else:
                key = f"{list_path}#{made['pos']}"
        elif own_id:
            key = own_id
        elif list_path is not None:
            key = f"{list_path}#{index}"
        else:
            key = path
        base, n = key, 2
        while key in self.keys:   # two made parts with one name: the later ones take ~2, ~3 in written order
            key, n = f"{base}~{n}", n + 1
        self.keys.add(key)
        names = set(n for n in names if n)
        if words:
            names.add(words_name(words))
        part = {"key": key, "path": path, "kind": kind, "names": sorted(names), "group": group, "order": len(self.list),
                "hangs": sorted(set(hangs))}
        if parent is not None:
            part["parent"] = parent
        if made and made.get("absent"):
            part["absent"] = True
        self.list.append(part)
        return part


def group_index(groups, item, fallback=0):
    rid = item.get("reveal")
    return next((i for i, g in enumerate(groups) if g["id"] == rid), fallback) if rid else fallback


def figure_parts(fig, base, parts, groups, first):
    """Every part of one figure, in written order, with its names."""
    form = fig["form"]
    body = fig.get(form, {})
    p = f"{base}/{form}"
    made = parts.ctx.made if parts.ctx else {}
    g = lambda item, up=None: max(group_index(groups, item, first), up["group"] if up else first)

    def made_names(path, pos_name=True):
        m = made.get(path)
        if not m:
            return []
        out = []
        if m.get("name") is not None and re.fullmatch(ff.expand("<id>", ff.TOKENS), m["name"]):
            out.append(m["name"])   # outside a network a bare number is a position, so only a name that is an id answers
        return out

    if fig.get("title"):
        parts.add(f"{base}/title", "title", words=fig["title"], group=first)
    if form == "row":
        placed = set()   # a bare position is a cell's place across the strips, the earlier strips' cells counted first
        before = 0
        for i, strip in enumerate(body["strips"]):
            sp = f"{p}/strips/{i}"
            s = parts.add(sp, "strip", strip.get("id"), [strip.get("id")], strip.get("label"), group=g(strip), list_path=f"{p}/strips", index=i)
            for j, cell in enumerate(strip["cells"]):
                cp = f"{sp}/cells/{j}"
                m = made.get(cp)
                pos = m["pos"] if m else j
                names = [cell.get("id")] + made_names(cp)
                if m and m.get("name") is not None and strip.get("id") and re.fullmatch(r"[A-Za-z_][A-Za-z0-9_-]*", m["name"]):
                    names.append(f"{strip['id']}.{m['name']}")
                place = str(before + pos) if isinstance(pos, int) else str(pos)
                if place not in placed:
                    names.append(place)
                    placed.add(place)
                if strip.get("id"):
                    names.append(f"{strip['id']}.{pos}")
                parts.add(cp, "cell", cell.get("id"), names, cell.get("text") or None, [s["key"]], s["key"], g(cell, s), f"{sp}/cells", j)
            before += len(strip["cells"])
    elif form == "grid":
        heads = []
        for j, h in enumerate(body.get("columns", [])):
            heads.append(parts.add(f"{p}/columns/{j}", "heading", None, [f"*/{j}"], h or None, group=first, list_path=f"{p}/columns", index=j))
        rows = body.get("rows", [])
        # A grid's rows can name no group: under column headings or an index, with two groups or more, they are the grid's second
        # group; with neither they are its first (figure.json reveal.order).
        own = fig.get("reveal", [])
        row_group = group_index(groups, {"reveal": own[1]["id"]}, first) if len(own) >= 2 and (body.get("columns") or body.get("index")) else first
        for r, row in enumerate(body["cells"]):
            rp = f"{p}/cells/{r}"
            gr = parts.add(rp, "gridrow", None, [f"{r}/*"], group=row_group, list_path=f"{p}/cells", index=r)
            if r < len(rows):
                parts.add(f"{p}/rows/{r}", "heading", None, [f"{r}/*"], rows[r] or None, [gr["key"]], gr["key"], gr["group"], f"{p}/rows", r)
            for c, text in enumerate(row):
                parts.add(f"{rp}/{c}", "gridcell", None, [f"{r}/{c}", f"*/{c}"], text or None, [gr["key"]], gr["key"], gr["group"], rp, c)
    elif form == "chart":
        for i, s in enumerate(body.get("series", [])):
            sp = f"{p}/series/{i}"
            se = parts.add(sp, "series", s["id"], [s["id"]], s.get("label"), group=g(s))
            for j, point in enumerate(s["points"]):
                pp = f"{sp}/points/{j}"
                m = made.get(pp)
                pos = m["pos"] if m else j
                names = [point.get("id"), f"{s['id']}.{pos}"] + made_names(pp) + ([str(pos)] if i == 0 else [])
                parts.add(pp, "point", point.get("id"), names, point.get("label"), [se["key"]], se["key"], g(point, se), f"{sp}/points", j)
        for i, b in enumerate(body.get("bands", [])):
            bp = f"{p}/bands/{i}"
            ba = parts.add(bp, "band", b["id"], [b["id"]], b.get("label"), group=g(b))
            for j, span in enumerate(b["spans"]):
                pp = f"{bp}/spans/{j}"
                m = made.get(pp)
                pos = m["pos"] if m else j
                parts.add(pp, "span", span.get("id"), [span.get("id"), f"{b['id']}.{pos}"] + made_names(pp), span.get("label"), [ba["key"]], ba["key"], g(span, ba), f"{bp}/spans", j)
    elif form == "tree":
        keys = {}
        for i, node in enumerate(body["nodes"]):
            np_ = f"{p}/nodes/{i}"
            m = made.get(np_)
            pos = m["pos"] if m else i
            up = keys.get(node.get("parent"))
            own = node["id"] if not m else None
            names = ([node["id"]] if not m else []) + made_names(np_) + [str(pos)]
            part = parts.add(np_, "node", own, names, node.get("label") or None, [up["key"]] if up else [], up["key"] if up else None,
                             g(node, up), f"{p}/nodes", i)
            keys[node["id"]] = part
    elif form == "network":
        keys = {}
        made_net = any(f"{p}/nodes/0" == k for k in made)
        for i, node in enumerate(body["nodes"]):
            np_ = f"{p}/nodes/{i}"
            m = made.get(np_)
            own = node["id"] if not m else None
            name = None if not m else m["name"] if m.get("name") is not None else str(m["pos"])
            names = ([node["id"]] if not m else []) + ([name] if name is not None and address_like(name) else [])
            n = parts.add(np_, "node", own, names, node.get("label") or None, group=g(node), list_path=f"{p}/nodes", index=i)
            keys[node["id"]] = n
            for j, box in enumerate(node.get("compartments", [])):
                bp = f"{np_}/compartments/{j}"
                cn = [box.get("id")] + ([f"{node['id']}.{box['id']}"] if box.get("id") and not m else [])
                c = parts.add(bp, "compartment", box.get("id"), cn, box.get("title"), [n["key"]], n["key"], g(box, n), f"{np_}/compartments", j)
                for k, line in enumerate(box["lines"]):
                    lp = f"{bp}/lines/{k}"
                    text = line.get("text") if "text" in line else (line.get("cells") or [""])[0]
                    lname = re.split(r"[(:]", text or "", 1)[0].strip()
                    ln = [line.get("id")]
                    if lname and re.fullmatch(r"[A-Za-z_][A-Za-z0-9_-]*", lname) and not m:
                        ln.append(f"{node['id']}.{lname}")
                    if line.get("id") and not m:
                        ln.append(f"{node['id']}.{line['id']}")
                    parts.add(lp, "line", line.get("id"), ln, text or None, [c["key"]], c["key"], g(line, c), f"{bp}/lines", k)
        count = {}
        directed = body.get("directed", body.get("style", "free") != "free")
        def net_name(i, node):
            m = made.get(f"{p}/nodes/{i}")
            return node["id"] if not m else m["name"] if m.get("name") is not None else str(m["pos"])
        names_of = {node["id"]: net_name(i, node) for i, node in enumerate(body["nodes"])}
        for i, edge in enumerate(body.get("edges", [])):
            ep = f"{p}/edges/{i}"
            a, b = names_of.get(edge["from"]), names_of.get(edge["to"])
            pair = (edge["from"], edge["to"]) if directed else tuple(sorted((edge["from"], edge["to"])))
            count[pair] = count.get(pair, 0) + 1
            nth = "" if count[pair] == 1 else f"~{count[pair]}"
            names = [edge.get("id")]
            if a is not None and b is not None and address_like(str(a)) and address_like(str(b)) and count[pair] <= 9:
                names.append(f"{a}>{b}{nth}")
                if not directed:
                    names.append(f"{b}>{a}{nth}")
            ends = [keys[e]["key"] for e in (edge["from"], edge["to"]) if e in keys]
            up = max([keys[e]["group"] for e in (edge["from"], edge["to"]) if e in keys] or [first])
            parts.add(ep, "edge", edge.get("id"), names, edge.get("label"), ends, None, max(group_index(groups, edge, first), up), f"{p}/edges", i)
        for i, grp in enumerate(body.get("groups", [])):
            parts.add(f"{p}/groups/{i}", "group", grp["id"], [grp["id"]], grp.get("label"), group=g(grp))
    elif form == "sequence":
        keys = {}
        for i, actor in enumerate(body["actors"]):
            keys[actor["id"]] = parts.add(f"{p}/actors/{i}", "actor", actor["id"], [actor["id"]], actor.get("label") or actor["id"], group=g(actor))
        for i, frame in enumerate(body.get("frames", [])):
            keys[frame["id"]] = parts.add(f"{p}/frames/{i}", "frame", frame["id"], [frame["id"]], frame.get("label"), group=g(frame))
        for i, msg in enumerate(body["messages"]):
            ends = [keys[e] for e in (msg.get("from"), msg.get("to")) if e in keys]
            up = max([e["group"] for e in ends] or [first])
            parts.add(f"{p}/messages/{i}", "message", msg.get("id"), [msg.get("id"), f"#{i + 1}"], msg.get("label"), [e["key"] for e in ends], None,
                      max(group_index(groups, msg, first), up), f"{p}/messages", i)
    elif form == "picture":
        for i, item in enumerate(body.get("items", [])):
            parts.add(f"{p}/items/{i}", "item", item.get("id"), [item.get("id"), str(i)], item.get("label") or item["name"], group=g(item), list_path=f"{p}/items", index=i)
        for i, piece in enumerate((body.get("sketch") or {}).get("parts", [])):
            parts.add(f"{p}/sketch/parts/{i}", "sketchpart", piece.get("id"), [piece.get("id"), str(i)], piece.get("name"), group=g(piece), list_path=f"{p}/sketch/parts", index=i)
    elif form == "card":
        for kind, name in (("lines", "cardline"), ("items", "carditem")):
            for i, line in enumerate(body.get(kind, [])):
                lp = f"{p}/{kind}/{i}"
                m = made.get(lp)
                names = [line.get("id"), str(m["pos"] if m else i)] + made_names(lp)
                parts.add(lp, name, line.get("id"), names, line.get("text") or line.get("key"), group=g(line), list_path=f"{p}/{kind}", index=i)


def groups_of(fig):
    """The reveal groups in order. A figure with none has one group, first. A scene's groups are its figures' groups in the
    order they first appear, one group per id, so a cue that shows a group shows it in every figure that has it; a figure of
    a scene with no reveal is in a group first that comes before them all."""
    members = fig["figures"] if "figures" in fig else [fig]
    out = [{"id": "first", "each": False}] if "figures" in fig and any(not m.get("reveal") for m in members) else []
    for member in members:
        for grp in member.get("reveal", []):
            if not any(g["id"] == grp["id"] for g in out):
                out.append({"id": grp["id"], **({"label": grp["label"]} if "label" in grp else {}), "each": bool(grp.get("each"))})
    return out or [{"id": "first", "each": False}]


def assemble(fig, ctx, room):
    """The flat parts, the groups and the marks of a resolved figure."""
    groups = groups_of(fig)
    parts = Parts(ctx)
    if "figures" in fig:
        if fig.get("title"):
            parts.add("/title", "title", words=fig["title"], group=0)
        for i, member in enumerate(fig["figures"]):
            mine = member.get("reveal", [])
            first = next(i for i, g in enumerate(groups) if g["id"] == mine[0]["id"]) if mine else 0
            figure_parts(member, f"/figures/{i}", parts, groups, first)
    else:
        figure_parts(fig, "", parts, groups, 0)
    resolved = {"figure": fig, "groups": groups, "parts": parts.list, "marks": []}
    resolved["marks"] = stored_marks(fig, resolved, ctx, room)
    return resolved


# ---------------------------------------------------------------------------------------------------------------------------
# Addresses.

def fold(text):
    return ff.key_of(text)


def member_parts(resolved, member):
    """The parts of one figure of a scene, by its id, or every part."""
    fig = resolved["figure"]
    if member is None or "figures" not in fig:
        return resolved["parts"]
    for i, m in enumerate(fig["figures"]):
        if m["id"] == member:
            return [p for p in resolved["parts"] if p["path"].startswith(f"/figures/{i}/")]
    return None


def member_form(resolved, member):
    fig = resolved["figure"]
    if "figures" not in fig:
        return fig["form"], fig
    for m in fig["figures"]:
        if m["id"] == member:
            return m["form"], m
    return None, None


def part_words(part):
    return [n[1:-1] for n in part["names"] if n.startswith('"')]


def by_words(parts, words, near, stored):
    """figure.json address.wordsMatch: an exact match of the whole text, then the shortest text that holds the words as whole
    words. Two parts that tie on those are ambiguous, refused naming them, unless one holds the other: the outer one."""
    want = fold(words)
    exact = [p for p in parts if any(fold(w) == want for w in part_words(p))]
    if exact:
        tied = exact
    else:
        inside = [(min(len(fold(w)) for w in part_words(p) if ff.whole_word(want, fold(w))), p) for p in parts
                  if any(ff.whole_word(want, fold(w)) for w in part_words(p))]
        if not inside:
            return None
        shortest = min(n for n, _ in inside)
        tied = [p for n, p in inside if n == shortest]
    if len(tied) > 1:
        keys = {p["key"] for p in tied}
        outer = [p for p in tied if not any(q is not p and q["key"] in keys and inside_of(parts, p, q["key"]) for q in tied)]
        if len(outer) > 1 or stored:
            named = [next((n for n in p["names"] if not n.startswith('"')), p["key"]) for p in outer][:4]
            raise Refused("ambiguous", '"' + words + '"', f"more than one part says \"{words}\": name one, as {' or '.join(named)}")
        tied = outer
    return [tied[0]["key"]]


def has_text(parts):
    """The addresses that work on a figure (figure.json address.search): its parts' ids, its positions or cells, its messages, a
    few of its words to quote, and all."""
    names = [n for p in parts for n in p["names"]]
    out = sorted({n for n in names if re.fullmatch(ff.expand("<id>", ff.TOKENS), n)})[:6]
    numbers = sorted({int(n) for n in names if re.fullmatch(r"[0-9]+", n)})
    if numbers:
        out.append(f"positions {numbers[0]} to {numbers[-1]}" if len(numbers) > 1 else f"position {numbers[0]}")
    cells = [tuple(map(int, n.split("/"))) for n in names if re.fullmatch(r"[0-9]+/[0-9]+", n)]
    if cells:
        r, c = max(x for x, _ in cells), max(y for _, y in cells)
        out.append(f"cells 0/0 to {r}/{c}, a row as r/*, a column as */c")
    messages = sorted({int(n[1:]) for n in names if re.fullmatch(r"#[0-9]+", n)})
    if messages:
        out.append(f"messages #{messages[0]} to #{messages[-1]}")
    words = []
    for part in parts:
        for w in part_words(part):
            if part["kind"] != "title" and w not in words and 0 < len(w) <= 30 and len(words) < 4:
                words.append(w)
    out += [f'"{w}"' for w in words]
    return "it answers to " + ", ".join(out + ["all"])


def addressed(resolved, address, near=(), stored=False):
    """The parts an address names in one resolved figure, as keys in order, or a refusal (figure.json address).

    A figure id before the colon must be the figure's own id, or in a scene one of its figures. Rulings where the prose is
    silent: all names every part in written order; */c names a column's heading and its cells; r/* names the row and its
    heading; */* names every cell; a bare position is a cell of the first strip, a point of the first series, a node of a
    tree, an item of a picture, a part of a sketch or a line or item of a card; a written network has no bare position."""
    try:
        return _addressed(resolved, address, list(near), stored)
    except Refused as r:
        return r.out()


def _addressed(resolved, address, near, stored):
    fig = resolved["figure"]
    target, member = address, None
    # A figure id before the colon, words after it included: crew:"Mira" is the words in the figure crew.
    m = re.match(r"((?:[a-z][a-z0-9]*)(?:-[a-z0-9]+)*):", address) if not address.startswith('"') else None
    if m and ":" in address.split('"')[0]:
        name = m.group(1)
        target = address[m.end():]
        if "figures" in fig and name != fig["id"]:
            member = name
        elif name != fig["id"]:
            raise Refused("bad-target", address, f"{address} names the figure {name}, and this is {fig['id']}")
    if not ff.ADDRESS.fullmatch(target):
        raise Refused("bad-target", address, f"not an address: {address}")
    # The figure's own id, or in a scene one of its figures', where no part answers to it, is that figure whole (address.targets).
    answers = lambda name: any(name in q["names"] or q["key"] == name for q in resolved["parts"])
    if not member and target == fig["id"] and not answers(target):
        target = "all"
    elif not member and "figures" in fig and any(f["id"] == target for f in fig["figures"]) and not answers(target):
        member, target = target, "all"
    parts = member_parts(resolved, member)
    if parts is None:
        raise Refused("bad-target", address, f"the scene has no figure named {member}")
    form, body_fig = member_form(resolved, member) if member or "figures" not in fig else (None, None)
    candidates = [parts] if member or "figures" not in fig else [member_parts(resolved, f["id"]) for f in fig["figures"]]
    forms = [form] if member or "figures" not in fig else [f["form"] for f in fig["figures"]]
    if not member and "figures" in fig:   # the scene's own title, after its figures
        candidates.append([p for p in resolved["parts"] if not p["path"].startswith("/figures/")])
        forms.append(None)
    last = None
    for ps, fm in zip(candidates, forms):
        try:
            got = one_target(ps, fm, target, address, near, stored)
        except Refused as r:
            last = r
            continue
        if got:
            return got
    if last:
        raise last
    raise Refused("bad-target", address, f"nothing answers to {address}; {has_text(parts)}")


def one_target(parts, form, target, address, near, stored):
    named = lambda name: [p["key"] for p in parts if name in p["names"]]
    if target == "all":
        return [p["key"] for p in parts]
    if target.startswith('"'):
        got = by_words(parts, target[1:-1], near, stored)
        if got is None:
            raise Refused("bad-target", address, f"nothing says {target}; {has_text(parts)}")
        return got
    if re.fullmatch(r"[0-9]+\.\.[0-9]+", target):
        a, b = map(int, target.split(".."))
        if form in ("grid",):
            raise Refused("bad-target", address, f"a grid has no bare position: write a cell as row/column, a row as {a}/* or a column as */{a}; {has_text(parts)}")
        if a > b:
            raise Refused("bad-target", address, f"{target} runs backwards; {has_text(parts)}")
        out = []
        for n in range(a, b + 1):
            got = named(str(n))
            if not got:
                raise Refused("bad-target", address, f"there is no position {n}; {has_text(parts)}")
            out += [k for k in got if k not in out]
        return out
    if re.fullmatch(r"[0-9]+", target):
        if form == "grid":
            raise Refused("bad-target", address, f"a grid has no bare position: write a cell as row/column, a row as {target}/* or a column as */{target}; {has_text(parts)}")
        got = named(target)
        if not got:
            raise Refused("bad-target", address, f"there is no position {target}; {has_text(parts)}")
        return got
    if target == "*/*":
        return [p["key"] for p in parts if p["kind"] == "gridcell"]
    # A run of cells in a row (2/3..5) or a column (3..5/2): each cell, in order (figure.json address.targets.position).
    m = re.fullmatch(r"([0-9]+)/([0-9]+)\.\.([0-9]+)", target) or re.fullmatch(r"([0-9]+)\.\.([0-9]+)/([0-9]+)", target)
    if m:
        in_row = target.index("/") < target.index("..")
        fixed, a, b = (m[1], int(m[2]), int(m[3])) if in_row else (m[3], int(m[1]), int(m[2]))
        if a > b + 1:   # a run that ends just before it starts is empty, as one filled from the run's values may be
            raise Refused("bad-target", address, f"{target} runs backwards; {has_text(parts)}")
        out = []
        for n in range(a, b + 1):
            cell = f"{fixed}/{n}" if in_row else f"{n}/{fixed}"
            got = named(cell)
            if not got:
                raise Refused("bad-target", address, f"the grid has no {cell}; {has_text(parts)}")
            out += got
        return out
    if re.fullmatch(r"(?:[0-9]+|\*)/(?:[0-9]+|\*)", target):
        got = named(target)
        if not got:
            raise Refused("bad-target", address, f"the grid has no {target}; {has_text(parts)}")
        return got
    if target.startswith("#"):
        got = named(target)
        if not got:
            raise Refused("bad-target", address, f"there is no message {target}; {has_text(parts)}")
        return got
    if ">" in target:
        got = named(target)
        if not got:
            raise Refused("bad-target", address, f"no line runs {target}; {has_text(parts)}")
        return got[:1]
    m = re.fullmatch(r"([a-z][a-z0-9]*(?:-[a-z0-9]+)*)\.(.+)", target)
    if m:
        outer, inner = m.groups()
        if not named(outer) and not any(p["key"] == outer for p in parts):
            raise Refused("bad-target", address, f"no part is named {outer}; {has_text(parts)}")
        if re.fullmatch(r"[0-9]+\.\.[0-9]+", inner):
            a, b = map(int, inner.split(".."))
            out = []
            for n in range(a, b + 1):
                got = named(f"{outer}.{n}")
                if not got:
                    raise Refused("bad-target", address, f"{outer} has no position {n}; {has_text(parts)}")
                out += got
            return out
        if inner.startswith('"'):
            outer_key = (named(outer) or [outer])[0]
            inside = [p for p in parts if inside_of(parts, p, outer_key)]
            got = by_words(inside, inner[1:-1], near, stored)
            if got is None:
                raise Refused("bad-target", address, f"nothing in {outer} says {inner}; {has_text(parts)}")
            return got
        got = named(target)
        if not got:
            raise Refused("bad-target", address, f"{outer} has no {inner}; {has_text(parts)}")
        return got
    got = named(target)
    if got:
        return got
    # An id no part has, that a part's own words are in another case (a node named in capitals): that part (wordsMatch).
    same = [p for p in parts if any(fold(w) == fold(target) for w in part_words(p))]
    if not stored and len(same) == 1:
        return [same[0]["key"]]
    raise Refused("bad-target", address, f"no part is named {target}; {has_text(parts)}")


def inside_of(parts, part, outer_key):
    by_key = {p["key"]: p for p in parts}
    up = part.get("parent")
    while up:
        if up == outer_key:
            return True
        up = by_key.get(up, {}).get("parent")
    return False


# ---------------------------------------------------------------------------------------------------------------------------
# Marks.

def mark_words_id(kind, text=None, tone=None):
    """A mark's id where it names none (figure.json marks and identity.markId): a pointer's text, a highlight's tone. Kinds that
    add up take none from their words; their id is given when they are set (mark_number)."""
    if kind == "pointer":
        return ff.mark_id(text or "")
    if kind == "highlight":
        return ff.mark_id(tone or "accent")
    return None


def mark_number(kind, taken):
    """Ruling: a mark of a kind that adds up is named for its kind and a number from 1, the first not taken on its figure."""
    n = 1
    while f"{kind}-{n}" in taken:
        n += 1
    return f"{kind}-{n}"


def filled_address(address, state):
    """A stored address with its placeholders filled, with their sums (figure.json address.filled and address.sum). Returns
    (address, filled from a value)."""
    hit = [False]

    def place(m):
        text = m.group(0)
        refs = ONE.findall(text)
        if not refs:
            return text
        hit[0] = True
        total, sign, rest = 0, 1, text
        for piece in re.findall(r"[+-]?(?:\{\{[^{}]+\}\}|[0-9]+)", text):
            sign = -1 if piece.startswith("-") else 1
            piece = piece.lstrip("+-")
            if piece.startswith("{{"):
                v = value_of(piece[2:-2], state)
                v = plain(v)
                if not ff.is_number(v):
                    if len(refs) == 1 and text == "{{" + refs[0] + "}}":
                        return shown(v)
                    raise KeyError(piece)
                total += sign * v
            else:
                total += sign * int(piece)
        return ff.number_text(total)
    filled = ff.PLACE.sub(place, address)
    return filled, hit[0]


def first_list_past(resolved, member, n):
    """Whether a bare position lies further out than the slot just outside the first list (a strip or a series)."""
    parts = member_parts(resolved, member) or []
    first = next((p for p in parts if p["kind"] in ("strip", "series")), None)
    if first is None:
        return False
    count = sum(1 for p in parts if p.get("parent") == first["key"])
    return n < -1 or n > count


def outside_key(resolved, address, member):
    """R7: a position filled from a value one before the first part or one past the last: the slot just outside its list,
    written as the list's path and @before or @after. A row or column of a grid takes the slot just outside the grid."""
    m = re.fullmatch(r"(?:([a-z][a-z0-9-]*):)?(?:([a-z][a-z0-9-]*)\.)?(-?[0-9]+)", address)
    g = re.fullmatch(r"(?:([a-z][a-z0-9-]*):)?(-?[0-9]+|\*)/(-?[0-9]+|\*)", address)
    named = (g or m).group(1) if (g or m) else None
    if named and named != resolved["figure"]["id"]:
        member = named
    parts = member_parts(resolved, member) or []   # only the figure the mark is on
    _, body = member_form(resolved, member)
    if g:
        rows = [p for p in parts if p["kind"] == "gridrow"]
        cols = max([len(r) for r in (body or {}).get("grid", {}).get("cells", [])] or [0])
        r, c = g.group(2), g.group(3)
        base = rows[0]["path"].rsplit("/", 1)[0] if rows else "/grid/cells"
        if r != "*" and c == "*" and int(r) in (-1, len(rows)):
            return f"{base}@{'before' if int(r) < 0 else 'after'}"
        if c != "*" and r == "*" and int(c) in (-1, cols):
            return f"{base.rsplit('/', 1)[0]}/columns@{'before' if int(c) < 0 else 'after'}"
        return None
    if not m:
        return None
    holder, n = m.group(2), int(m.group(3))
    if holder:
        hp = next((p for p in parts if p["key"] == holder or holder in p["names"]), None)
        kids = [p for p in parts if hp and p.get("parent") == hp["key"]]
    else:
        first = next((p for p in parts if p["kind"] in ("strip", "series")), None)
        kids = [p for p in parts if first and p.get("parent") == first["key"]]
    if not kids:
        return None
    base = kids[0]["path"].rsplit("/", 1)[0]
    if n == -1:
        return f"{base}@before"
    if n == len(kids):
        return f"{base}@after"
    return None


def stored_marks(fig, resolved, ctx, room):
    """A figure's own marks, resolved: their addresses filled and read, their ids given, each hidden when its target is a
    place no mark of its kind is drawn at. Arrows a from or a join draws follow, as arrow marks."""
    out, owners = [], []
    state = ctx.state
    taken = {m["id"] for member in (fig["figures"] if "figures" in fig else [fig]) for m in member.get("marks", []) if "id" in m}
    taken |= {m["id"] for m in fig.get("marks", []) if "id" in m}
    lists = [(fig.get("marks", []), None, "marks")]
    if "figures" in fig:
        lists += [(m.get("marks", []), m["id"], f"figures[{i}].marks") for i, m in enumerate(fig["figures"])]
    for marks, member, where in lists:
        for i, mark in enumerate(marks):
            kind = mark["kind"]
            text = fill(mark["text"], state) if "text" in mark else None
            if text == "":   # words a placeholder left empty are one space, as tidy writes a text the schema needs
                text = " "
            mid = mark.get("id") or mark_words_id(kind, text, mark.get("tone"))
            if mid is None:
                mid = mark_number(kind, taken)
            taken.add(mid)
            def targets_at(st):
                ats, targets, hidden = [], [], False
                for address in mark["at"]:
                    a, t, h = mark_target(resolved, address, member, st, kind, f"{where}[{i}]", ctx)
                    ats.append(a)
                    targets.append(t)
                    hidden = hidden or h
                return ats, targets, hidden
            ats, targets, hidden = targets_at(state)
            at_run = state.get("at")
            if at_run is not None and "when" in mark and not ff.holds(at_run, mark["when"], state.get("runTest")):
                hidden = True   # steps.when: drawn only at a step where its two sides compare as it says
                targets = [[] for _ in targets]
            kept = []
            if at_run is not None and mark.get("keep"):
                # steps.keep: what it named at each earlier step, with the words it had there, earliest first; one mark.
                for j in range(0, at_run["step"]):
                    earlier = dict(state, at=state["trace"][j], memo={}, step=j)
                    if "when" in mark and not ff.holds(earlier["at"], mark["when"], state.get("runTest")):
                        continue
                    try:
                        _, got, gone = targets_at(earlier)
                        far = mark_target(resolved, mark["to"], member, earlier, kind, f"{where}[{i}]", ctx) if "to" in mark else None
                    except Refused:
                        continue
                    if gone or far and far[2]:
                        continue
                    k = {"targets": got}
                    if far:
                        k["to"] = far[1]
                    if "text" in mark:
                        k["words"] = fill(mark["text"], earlier)
                    kept.append(k)
            entry = {"id": mid, "kind": kind, "at": ats, "targets": targets, "hidden": hidden and not kept}
            if kept:
                entry["kept"] = kept
            if "to" in mark:
                a, t, h = mark_target(resolved, mark["to"], member, state, kind, f"{where}[{i}]", ctx)
                entry["to"] = t
                entry["hidden"] = entry["hidden"] or h
                mark["to"] = a
            mark["at"] = ats
            if text is not None:
                mark["text"] = text
                entry["words"] = text
            if kind == "highlight":
                entry["tone"] = mark.get("tone", "accent")
            elif "tone" in mark:
                entry["tone"] = mark["tone"]
            # A mark replaces one of its id on the same figure (marks.about); figures of a scene may each hold one of an id.
            keep_ = [n for n, m in enumerate(out) if not (m["id"] == mid and owners[n] == member)]
            out, owners = [out[n] for n in keep_] + [entry], [owners[n] for n in keep_] + [member]
    by_path = {p["path"]: p for p in resolved["parts"]}
    for base, a, b, words in drawn_arrows(fig, ctx, resolved):
        mid = mark_number("arrow", taken)
        taken.add(mid)
        entry = {"id": mid, "kind": "arrow", "at": [address_for(resolved, by_path[a])], "targets": [[by_path[a]["key"]]],
                 "to": [by_path[b]["key"]], "hidden": False}
        if words:
            entry["words"] = words
        out.append(entry)
    return out


def address_for(resolved, part):
    """An address that names one part: the first of its names that names it alone, else its words; in a scene, with its
    figure before the colon."""
    names = [n for n in part["names"] if not n.startswith('"')] + [n for n in part["names"] if n.startswith('"')]
    own = next((n for n in names if addressed(resolved, n) == [part["key"]]), names[0] if names else part["key"])
    m = re.match(r"/figures/([0-9]+)/", part["path"])
    return f"{resolved['figure']['figures'][int(m.group(1))]['id']}:{own}" if m else own


def drawn_arrows(fig, ctx, resolved):
    """Arrows a from's arrow links draw, and the arrows a join with on draws between rows that hold the same value (R6)."""
    out = [(None, a, b, w) for a, b, w in ctx.arrows]
    if "figures" in fig:
        index = {m["id"]: i for i, m in enumerate(fig["figures"])}
        for join in fig.get("joins", []):
            if "on" not in join:
                continue
            start = join["from"].split(":")[0].split(".")[0]
            if start not in index or join["to"] not in index:
                continue
            a, b = fig["figures"][index[start]], fig["figures"][index[join["to"]]]
            if a["form"] != "grid" or b["form"] != "grid":
                continue
            ca = (a["grid"].get("columns") or [])
            cb = (b["grid"].get("columns") or [])
            if join["on"]["from"] not in ca or join["on"]["to"] not in cb:
                continue
            ia, ib = ca.index(join["on"]["from"]), cb.index(join["on"]["to"])
            words = fill(join.get("label", ""), ctx.state) or None
            for r, row in enumerate(a["grid"]["cells"]):
                for s, other in enumerate(b["grid"]["cells"]):
                    if ia < len(row) and ib < len(other) and row[ia] not in (None, "", "NULL") and row[ia] == other[ib]:
                        out.append((None, f"/figures/{index[start]}/grid/cells/{r}", f"/figures/{index[join['to']]}/grid/cells/{s}", words))
    return out


RUN_ALONE = re.compile(r"(?:([a-z][a-z0-9-]*):)?\{\{((?:run|was)\.[^{}]+)\}\}")


def run_target(resolved, address, member, state, kind, ctx):
    """A stored address read at a step of a run (figure.json address.targets.run), as mark_target answers, or None for an
    address read as any other. $wrote and $read name the parts made from the places the step set or read (none at the start,
    which is no step); $call the node of the call in progress in a tree of calls; a placeholder alone that is an object of the
    run the part made from that object; one that is a list or a set no part is made from, every part its members name:
    positions on the first list, [row, column] pairs on a grid. A mark that names nothing at a step is hidden there."""
    st = state["at"]
    alone = RUN_ALONE.fullmatch(address)
    if address not in ("$wrote", "$read", "$call") and not alone:
        return None
    figures = resolved["figure"].get("figures")
    if alone and alone.group(1) and figures:
        member = alone.group(1)
    mine = [member] if member is not None or not figures else [m["id"] for m in figures]
    prefix = lambda m: f"{m}:" if m is not None and figures else ""
    keys = []

    def add(m, addr):
        got = addressed(resolved, prefix(m) + addr)
        if "refuse" not in got:
            keys.extend(k for k in got if k not in keys)

    if address in ("$wrote", "$read"):
        places = st[address[1:]] if st["step"] > 0 else set()
        owners = {ff.place_parts(p)[0] for p in places} - {None}
        for m in mine:
            original = (ctx.originals or {}).get(m)
            if original is not None and places:
                for addr in ff.parts_touched(original, st, places):
                    add(m, addr)
            # A part made from an object that holds such a place answers too (steps.wrote), a node of a tree among them; a
            # grid's row answers through its cells, never as a whole.
            for part in member_parts(resolved, m) or []:
                made = re.fullmatch(r"o:(o[0-9]+)(?:~\d+)?", part["key"])
                if made and made.group(1) in owners and part["kind"] != "gridrow" and part["key"] not in keys:
                    keys.append(part["key"])
        order = {part["key"]: i for i, part in enumerate(resolved["parts"])}
        keys.sort(key=lambda k: order.get(k, len(order)))
        return address, keys, not keys
    parts = [p for m in mine for p in (member_parts(resolved, m) or [])]
    if address == "$call":
        fn = (st.get("run") or {}).get("fn")
        calls = [i for i, c in enumerate(st["calls"]) if (c["fn"] == fn if fn else c["parent"] is None)]
        paths = {path for path, made in ctx.made.items() if calls and made.get("call") == calls[-1]}
        keys = [p["key"] for p in parts if p["path"] in paths]
        return address, keys[:1], not keys
    try:
        value = value_of(alone.group(2), state)
    except KeyError:
        return address, [], True
    oid = place_of(value)
    made_from = [p["key"] for p in parts if oid and re.fullmatch(rf"o:{re.escape(oid)}(?:~\d+)?", p["key"])]
    if made_from:
        return address, made_from, False
    if isinstance(value, list):
        for m in mine:
            for item in value:
                if isinstance(item, list) and len(item) == 2 and all(ff.is_number(x) for x in item):
                    add(m, f"{ff.number_text(item[0])}/{ff.number_text(item[1])}")
                elif ff.is_number(item) and float(item).is_integer() and item >= 0:
                    add(m, ff.number_text(item))
        return address, keys, not keys
    if isinstance(value, (RunObj, RunMap)) or value is None:
        return address, [], True
    return None


def mark_target(resolved, address, member, state, kind, at, ctx=None):
    """(the address as filled, the keys it names, whether the mark is hidden)."""
    if state.get("at") is not None and ctx is not None:
        got = run_target(resolved, address, member, state, kind, ctx)
        if got is not None:
            return got
    stretch = ff.STORED.fullmatch(address)
    if stretch or address.startswith(("x=", "y=")):
        try:
            filled, _ = filled_address(address, state)
        except KeyError:
            return address, [], True
        return filled, [], False   # a place on an axis names no part; the layout reads the place from the address
    try:
        filled, from_value_ = filled_address(address, state)
    except KeyError:
        return address, [], True
    prefix = f"{member}:" if member and not filled.startswith(f"{member}:") else ""
    bare = re.fullmatch(r"(?:[a-z][a-z0-9-]*:)?(-?[0-9]+)", filled)
    if from_value_ and bare:
        # A filled bare position counts on the first list only: past its end it is the slot or further out, never a later
        # strip's cell, which only a typed position reaches (address.targets).
        slot = outside_key(resolved, filled, member)
        if slot:
            return filled, ([slot] if kind == "pointer" else []), kind != "pointer"
        if first_list_past(resolved, member, int(bare.group(1))):
            return filled, [], True
    got = addressed(resolved, prefix + filled, (), True)
    if "refuse" not in got:
        return filled, got, False
    if got["refuse"]["code"] == "ambiguous":
        raise Refused("ambiguous", at, got["refuse"]["hint"])
    if from_value_:
        slot = outside_key(resolved, filled, member)
        if slot:
            return filled, ([slot] if kind == "pointer" or "/" in filled.split(":")[-1] else []), not (kind == "pointer" or "/" in filled.split(":")[-1])
        return filled, [], True
    raise Refused("bad-target", at, got["refuse"]["hint"])


# ---------------------------------------------------------------------------------------------------------------------------
# Reveal.

LEADS = {"message", "gridrow", "cell", "cardline", "carditem", "point", "span", "node", "item", "sketchpart"}


def _acting_groups(fig):
    """The ids of the groups of a figure, or of a scene's figures, that drop parts, change values or bring stored marks."""
    members = fig.get("figures") or [fig]
    out = {g["id"] for m in members for g in m.get("reveal", []) if g.get("drop") or g.get("given")}
    return out | {mk["reveal"] for m in members for mk in m.get("marks", []) if mk.get("reveal")}


def reveal_plan(resolved):
    """One entry per reveal step. A group gives one step, or with each one step per part (figure.json reveal.each):
    a message, a row of a grid, a cell, a line or item of a card, a point, a span, a node, an item of a picture or a part of a
    sketch each starts a step. Ruling: every other part of the group comes with the step of the latest part of the group it
    hangs on, or with the first step when it hangs on none there (a strip, a series, an actor, a title, a heading). Inside a
    step the keys go name, boxes, lines, words, each kind in written order."""
    plan = []
    for gi, group in enumerate(resolved["groups"]):
        mine = [p for p in resolved["parts"] if p["group"] == gi]
        if not mine:
            # A group with no parts of its own is still a step when it does something: drops parts, changes values or brings
            # stored marks (figure.json reveal.drop, reveal.given). Shown, it shows nothing new.
            if group["id"] in _acting_groups(resolved.get("figure") or {}):
                plan.append({"group": group["id"], "keys": []})
            continue
        if not group["each"] or not any(p["kind"] in LEADS for p in mine):
            plan.append({"group": group["id"], "keys": ordered(mine)})
            continue
        steps, step_of, head = [], {}, []
        for p in mine:
            inside = [step_of[h] for h in p["hangs"] if h in step_of]
            if p["kind"] in LEADS:
                steps.append({"lead": p["key"], "parts": [p]})
                step_of[p["key"]] = len(steps) - 1
            elif inside:
                at = max(inside)
                steps[at]["parts"].append(p)
                step_of[p["key"]] = at
            elif steps:
                steps[0]["parts"].append(p)
                step_of[p["key"]] = 0
            else:
                head.append(p)
        steps[0]["parts"] = head + steps[0]["parts"]
        for p in head:
            step_of[p["key"]] = 0
        for s in steps:
            plan.append({"group": group["id"], "part": s["lead"], "keys": ordered(s["parts"])})
    return plan


def ordered(parts):
    return [p["key"] for p in sorted(parts, key=lambda p: (DRAW_ORDER[p["kind"]], p["order"]))]


# ---------------------------------------------------------------------------------------------------------------------------
# Figures a cue makes: see, put, note and picture (formats/cues.json views and reading).

VIEWS = {k: v for k, v in CUES["views"].items() if k != "about"}
ALIASES = {k: v for k, v in RULES["aliases"].items() if k != "about"}
KEPT = ff.KEPT


def figure_id(name):
    """A figure named after its data (cues.json reading.named): the name lowered, with _ as -. Ruling: a name that is then no
    id, or is a word cues keep, takes f- in front."""
    s = re.sub(r"-+", "-", re.sub(r"[^a-z0-9-]", "-", name.lower().replace("_", "-"))).strip("-")
    if not re.fullmatch(r"[a-z][a-z0-9]*(?:-[a-z0-9]+)*", s or "") or s in KEPT:
        s = ("f-" + s).rstrip("-")
    return s[:RULES["limits"]["names"]["id"]].rstrip("-")


def with_value(spec, value_text, name=None):
    """A builder with <value> and <name> filled in (figure.json aliases.about)."""
    text = json.dumps(spec).replace("<value>", value_text.replace('"', '\\"'))
    if name is not None:
        text = text.replace("<name>", name)
    return json.loads(text)


def type_word(view):
    """The type a view names (cues.json views type), as a row of the type table."""
    t = view.get("type")
    if t is None:
        return None
    return f"{t}<any>" if f"{t}<T>" in TYPES["types"] else t


def guess_type(value):
    """Ruling: the type of a value no signature types (an answer with no return type, a value put under a new name), from
    its shape: a number, a truth, a text, a list of lists, a list, and anything else unknown."""
    if isinstance(value, bool):
        return "bool"
    if isinstance(value, int):
        return "int"
    if isinstance(value, float):
        return "double"
    if isinstance(value, str):
        return "string"
    if value is None:
        return "void"
    if isinstance(value, list) and value and all(isinstance(v, list) for v in value):
        return "grid<any>"
    if isinstance(value, list):
        return "list<any>"
    return "unknown"


def body_for(form, style, spec, fid, series=None):
    """A form's body holding one from (or, for a card with no builder, written items)."""
    if form == "row":
        return {**({"style": style} if style else {}), "strips": [{"id": fid, "from": spec}]}
    if form == "grid":
        return {**({"style": style} if style else {}), "from": spec}
    if form == "chart":
        if "pick" in spec and len(spec["pick"]) == 2 and series is None:
            return {"bands": [{"id": fid, "from": spec}]}
        return {"series": [{"id": fid, "kind": series or "line", "from": spec}]}
    if form in ("tree", "network"):
        return {**({"style": style} if style else {}), "from": spec}
    if form == "card":
        return {"from": spec}
    raise Refused("bad-body", "view", f"nothing is drawn as a {form} from a value")


def builder_of(type_name, view, value_text, name):
    """The form, style, series kind and builder a value is drawn with: the type's own drawing, or the view's (cues.json views).
    Ruling: a view whose form is the type's own keeps the type's builder; a view that names a type reads the value as that
    type (from.read) and takes its builder; any other view makes a part of each item."""
    row, _ = row_of(type_name)
    draw = row.get("draw")
    if view is None:
        if draw is None:
            raise Refused("bad-body", "name", f"a value of type {type_name} is never shown")
        spec = with_value(draw["from"], value_text) if "from" in draw else None
        return draw["form"], draw.get("style"), None, spec
    form, style, series = view["form"], view.get("style"), view.get("series")
    if "alias" in view:
        return form, style, series, with_value(ALIASES[view["alias"]], value_text, name)
    if draw and draw["form"] == form and "from" in draw:
        return form, style or draw.get("style"), series, with_value(draw["from"], value_text)
    as_type = type_word(view)
    if as_type:
        other, _ = row_of(as_type)
        odraw = other.get("draw") or {}
        if odraw.get("form") == form and "from" in odraw:
            spec = with_value(odraw["from"], value_text)
            if other.get("stored", "plain") != "plain" and row.get("stored", "plain") == "plain":
                key = "root" if "root" in spec else "each"
                spec = {key: spec[key], "read": other["stored"], **{k: v for k, v in spec.items() if k != key}}
            return form, style or odraw.get("style"), series, spec
    return form, style, series, {"each": value_text}


def made(cue, session):
    """The stored figure a see, put, note or picture makes, or a refusal. The board resolves it like any other."""
    try:
        figure = _made(cue, session)
        if cue["verb"] in ("see", "put") and cue["args"].get("view") is not None:
            nothing = draws_nothing(figure, session)
            if nothing:
                raise Refused("bad-body", "view", f"as {cue['args']['view']} draws nothing of this value: {nothing}")
            figure = without_cycle(figure, VIEWS.get(cue["args"]["view"]), session)
        return figure
    except Refused as r:
        return r.out()


def without_cycle(figure, view, session):
    """A view's style for a network whose lines make no cycle (cues.json views about, acyclic): read from each line's first end
    to its second, no node is reached again, so a chain, a tree or a pipeline is laid out in layers; a graph with a cycle
    keeps the view's own style. A figure resolve refuses is left as it is."""
    if not (view or {}).get("acyclic") or figure.get("form") != "network":
        return figure
    r = resolve(figure, session)
    if "refuse" in r:
        return figure
    net = r["figure"]["network"]
    ids = [n["id"] for n in net.get("nodes", [])]
    out = {i: [] for i in ids}
    for e in net.get("edges", []):
        if e["from"] in out:
            out[e["from"]].append(e["to"])
    state = {}

    def cycle_from(node):   # depth first: a node met again while it is still open closes a cycle
        state[node] = 1
        for nxt in out.get(node, []):
            if state.get(nxt) == 1 or (nxt not in state and cycle_from(nxt)):
                return True
        state[node] = 2
        return False

    if any(i not in state and cycle_from(i) for i in ids):
        return figure
    # The view's lines keep the direction they had: a ring draws arrowheads, a free graph draws them only when told.
    directed = figure["network"].get("directed", figure["network"].get("style", "free") != "free")
    return {**figure, "network": {**figure["network"], "style": view["acyclic"], "directed": directed}}


def draws_nothing(figure, session):
    """Why a figure a view made draws nothing of its value (formats/cues.json reading.drawn), or None. A figure resolve refuses
    is left to resolve."""
    r = resolve(figure, session)
    if "refuse" in r:
        return None
    fig = r["figure"]

    def number(v):
        if isinstance(v, (int, float)) and not isinstance(v, bool):
            return True
        inner = ONE.fullmatch(v) if isinstance(v, str) else None
        return as_number(inner.group(1) if inner else v if isinstance(v, str) else None) is not None

    if fig["form"] == "chart":
        body = fig["chart"]
        points = any(number(p.get("value")) for s in body.get("series", []) for p in s.get("points", []))
        spans = any(number(sp.get("start")) and number(sp.get("end")) for b in body.get("bands", []) for sp in b.get("spans", []))
        return None if points or spans else "no point reads as a number"
    paths = [p["path"] for p in r["parts"]]
    leaves = [p for p in r["parts"] if p["path"] != "/title" and not any(q.startswith(p["path"] + "/") for q in paths)]
    return None if any(not p.get("absent") for p in leaves) else "no part of it is drawn"


def made_sequence(verb, args, facts):
    """A sequence from values (cues.json views about, sequence): each row is a message, who sends it, who gets it and its words,
    and the parties are the names the rows hold, in the order first met. The sequence form has no builder, so the actors and
    messages are written out, each text a placeholder into the values, as a writer would store them."""
    if verb == "put":
        if len(args["sets"]) != 1:
            raise Refused("bad-body", "sets", "a sequence is drawn from one name's rows")
        name = args["sets"][0]["name"]
        rows = [[value_of_cue(v) for v in r] for r in args["sets"][0]["rows"]]
        base, data = "given." + name, {"given": {name: rows}}
    else:
        if args.get("scope") in ("out", "run", "was", "given"):
            raise Refused("bad-body", "view", "a sequence is drawn from rows an input of the test holds")
        example = facts.get("example")
        if not example:
            raise Refused("unbound-name", "data.test", "this question has no example in view")
        name = args.get("name")
        if name not in (example.get("args") or {}):
            raise Refused("unbound-name", "name", f"the test has no argument named {name}")
        type_name = next((p["type"] for p in facts.get("params", []) if p["name"] == name), None)
        if type_name and row_of(type_name)[0].get("stored", "plain") != "plain":
            raise Refused("bad-body", "view", f"a {type_name} is read as objects, and a sequence is drawn from rows of plain values")
        rows = example["args"][name]
        base, data = "in." + name, {"test": example["id"]}
    if not isinstance(rows, list) or not rows or not all(isinstance(r, list) and len(r) == 3 for r in rows):
        raise Refused("bad-body", "sets[0]" if verb == "put" else "name",
                      "each row of a sequence is a message: who sends it, who gets it, and its words, so three values a row, between /")
    actors, ids = [], {}

    def actor(value, r, c):
        text = shown(value)
        if text in ids:
            return ids[text]
        taken = {a["id"] for a in actors}
        first = aid = figure_id(text)
        n = 2
        while aid in taken:
            aid, n = f"{first}-{n}"[:RULES["limits"]["names"]["id"]], n + 1
        ids[text] = aid
        actors.append({"id": aid, "label": "{{" + f"{base}[{r}][{c}]" + "}}"})
        return aid

    messages = []
    for r, row in enumerate(rows):
        a, b = actor(row[0], r, 0), actor(row[1], r, 1)
        messages.append({"from": a, **({} if a == b else {"to": b}), "label": "{{" + f"{base}[{r}][2]" + "}}"})
    fid = args.get("named") or figure_id(name)
    return {"format": 1, "id": fid, "form": "sequence", "made": "code", "title": name, "data": data,
            "sequence": {"actors": actors, "messages": messages}}


def _made(cue, session):
    verb, args = cue["verb"], cue["args"]
    facts = session.get("facts") or {}
    room = session.get("room", "lesson")
    if verb in ("see", "put") and (VIEWS.get(args.get("view")) or {}).get("form") == "sequence":
        return made_sequence(verb, args, facts)
    if verb == "see":
        return made_see(args, facts, room)
    if verb == "put":
        return made_put(args, facts)
    if verb == "note":
        fid = args.get("named") or "note"
        lines = [line for line in args["words"].split("\n") if line]
        if not lines:
            raise Refused("bad-format", "words", "a note's words are empty once their escapes are filled: write the words")
        if len(lines) == 1:
            return {"format": 1, "id": fid, "form": "card", "made": "code", "data": {"given": {"words": lines[0]}},
                    "card": {"lines": [{"text": "{{given.words}}"}]}}
        # A note of several lines (formats/figure.json engine.note): a line each, an empty one left out.
        return {"format": 1, "id": fid, "form": "card", "made": "code", "data": {"given": {"lines": lines}},
                "card": {"lines": [{"text": "{{given.lines[%d]}}" % i} for i in range(len(lines))]}}
    if verb == "picture":
        fid = args.get("named") or "picture"
        given, items = {}, []
        for i, item in enumerate(args["items"]):
            entry = {"name": item["name"]}
            if item.get("words"):
                given[f"label{i}"] = item["words"]
                entry["label"] = "{{given.label%d}}" % i
            items.append(entry)
        return {"format": 1, "id": fid, "form": "picture", "made": "code", **({"data": {"given": given}} if given else {}),
                "picture": {"items": items}}
    raise Refused("bad-format", "verb", f"{verb} makes no figure")


def made_see(args, facts, room):
    scope, name = args.get("scope"), args.get("name")
    view = None
    if args.get("view") is not None:
        view = VIEWS.get(args["view"])
        if view is None:
            raise Refused("bad-format", "view", f"no view is named {args['view']}; the views are {', '.join(VIEWS)}")
        if "alias" in view and needs_run(ALIASES[view["alias"]]):
            raise Refused("unbound-name", "data.run", "this view draws a run, and this board has no recorder")
    if scope in ("run", "was"):
        raise Refused("unbound-name", "data.run", "this board has no recorder, so a variable of a run has no value")
    example = facts.get("example")
    if not example:
        raise Refused("unbound-name", "data.test", "this question has no example in view")
    types = {p["name"]: p["type"] for p in facts.get("params", [])}
    tables = {t["name"]: t["columns"] for t in facts.get("tables", [])}
    args_of = dict(example.get("args") or {}) | {n: t.get("rows") for n, t in (example.get("tables") or {}).items()}
    if scope == "given":
        raise Refused("unbound-name", "name", f"nothing was given under the name {name}")
    if scope == "out" and room == "interview":
        raise Refused("no-right", "out", "an interview shows an input and nothing else, never the expected answer")
    if scope == "out":
        text, title = "{{out}}", "out"
        type_name = "answer" if "tables" in example else guess_type(example.get("out"))
    else:
        if name not in args_of and name not in types and name not in tables:
            if scope is None:
                raise Refused("unbound-name", "data.run", f"{name} is no argument of the test in view, and this board has no run to read it from")
            raise Refused("unbound-name", "name", f"the test has no argument named {name}")
        text, title = "{{in." + name + "}}", name
        type_name = "table" if name in tables else types.get(name) or guess_type(args_of.get(name))
    row, _ = row_of(type_name)
    if row.get("stored") == "hidden" and room == "interview":
        raise Refused("no-right", "name", "an interview never shows an object the question provides")
    fid = args.get("named") or figure_id(name or "out")
    shape = ff.shape_of(type_name) if row is not TYPES["reading"]["unknown"] else {"k": "any"}
    if shape["k"] == "object" and view is None:
        # A value that is an object holding a table (an answer): drawn from that table, its list of texts as the headings.
        rows_at = next((p for p, t in shape["places"].items() if t == "table"), None)
        heads = next((p for p, t in shape["places"].items() if t == "list<string>"), None)
        if rows_at:
            base = text[2:-2]
            grid = {"style": "table", **({"columns": ["{{" + base + "." + heads + "}}"]} if heads else {}), "from": {"each": "{{" + base + "." + rows_at + "}}"}}
            return {"format": 1, "id": fid, "form": "grid", "made": "code", "title": title, "data": {"test": example["id"]}, "grid": grid}
    if row.get("stored") == "hidden" and view is None:   # R5: one line, the class's name
        return {"format": 1, "id": fid, "form": "card", "made": "code", "title": title, "card": {"lines": [{"text": class_name(type_name)}]}}
    form, style, series, spec = builder_of(type_name, view, text, name)
    if spec is None:   # a value whose type draws no builder: one item, the name and its value
        if form != "card":
            raise Refused("bad-body", "view", f"a {type_name} has no builder for a {form}")
        body = {"items": [{"key": title, "value": text}]}
    elif form == "card" and row.get("stored") != "hidden" and not isinstance(args_of.get(name, example.get("out")), (list, dict)):
        body = {"items": [{"key": title, "value": text}]}
    else:
        body = body_for(form, style, spec, fid, series)
        if view is not None and view.get("index") and form == "row":
            body["index"] = True
    return {"format": 1, "id": fid, "form": form, "made": "code", "title": title, "data": {"test": example["id"]}, form: body}


def value_of_cue(v):
    """A cue's value (board.schema value): a number keeps its source text, a quoted text its text, a bare word is null, true,
    false or the word."""
    if v["k"] == "n":
        return int(v["t"]) if re.fullmatch(r"-?[0-9]+", v["t"]) else float(v["t"])
    if v["k"] == "w":
        return {"null": None, "true": True, "false": False}.get(v["t"], v["t"])
    return v["t"]


def example_value(name, facts):
    """The value the test in view gives a name of the question: an argument, or a table's rows. (False, None) when it has none."""
    example = facts.get("example") or {}
    args_of = dict(example.get("args") or {}) | {n: t.get("rows") for n, t in (example.get("tables") or {}).items()}
    return (name in args_of, args_of.get(name))


def example_kind(verb, name, given, facts):
    """figure.json engine.example: "own" for a figure that holds the question's example, "other" for a put of other values
    under a name of the question, None for anything else."""
    if name is None:
        return None
    has, value = example_value(name, facts)
    if not has:
        return None
    if verb == "see":
        return "own"
    return "own" if same_value(given.get(name), value) else "other"


def same_value(a, b):
    """Two JSON values alike: numbers by value, true and false apart from numbers, lists item by item, maps key by key."""
    if isinstance(a, bool) or isinstance(b, bool):
        return isinstance(a, bool) and isinstance(b, bool) and a == b
    if isinstance(a, (int, float)) and isinstance(b, (int, float)):
        return a == b
    if isinstance(a, list) and isinstance(b, list):
        return len(a) == len(b) and all(same_value(x, y) for x, y in zip(a, b))
    if isinstance(a, dict) and isinstance(b, dict):
        return a.keys() == b.keys() and all(same_value(a[k], b[k]) for k in a)
    return type(a) is type(b) and a == b


def kept_id(fid):
    """The id the question's example keeps beside another example: its id with -example, cut as a mark id is."""
    return (fid + "-example")[:RULES["limits"]["names"]["id"]].rstrip("-")


def read_sets(sets, types, view=None):
    """The values of put's or try's names, read as the parameter of that name stores its type: (given, typed), each by name. A name
    that is no parameter takes the view's type, else one value is that value, one row a list and several rows a list of lists.
    Raises bad-body for a value the type can't be put as."""
    given, typed = {}, {}
    for i, entry in enumerate(sets):
        rows = [[value_of_cue(v) for v in r] for r in entry["rows"]]
        type_name = types.get(entry["name"]) or (type_word(view) if view and view.get("type") else None)
        if type_name is None:
            type_name = guess_type(rows[0][0] if len(rows) == 1 and len(rows[0]) == 1 else rows[0] if len(rows) == 1 else rows)
        row, inner = row_of(type_name)
        stored, shape, size = row.get("stored", "plain"), row.get("is"), row.get("size")
        item = None
        if isinstance(shape, dict) and "list" in shape:   # what one item is, its T filled: a list of lists takes several rows
            item = str(shape["list"]) if inner is None else re.sub(r"\bT\b", inner, str(shape["list"]))
        if stored in ("records", "nested", "hidden", "table-rows", "call-sequence"):
            raise Refused("bad-body", f"sets[{i}]", f"a value of type {type_name} can't be put; show its test with see")
        if size == "characters":   # a text counted by its characters (types.json sizes): several values are joined into one text
            if len(rows) != 1:
                raise Refused("bad-body", f"sets[{i}]", f"{entry['name']} is one text: no /")
            value = "".join(str(v) for v in rows[0]) if len(rows[0]) > 1 else rows[0][0]
        elif isinstance(shape, str) and shape in ("number", "truth", "text", "nothing", "any"):
            if len(rows) != 1 or len(rows[0]) != 1:
                raise Refused("bad-body", f"sets[{i}]", f"{entry['name']} holds one value")
            value = rows[0][0]
        elif item is not None and item.startswith(("list", "grid")):
            value = rows
        else:
            if len(rows) != 1:
                raise Refused("bad-body", f"sets[{i}]", f"{entry['name']} is one row: no /")
            value = rows[0]
        given[entry["name"]], typed[entry["name"]] = value, type_name
    return given, typed


def made_put(args, facts):
    """put: the values the voice chose, read as the parameter of that name stores its type, under data.given. Rulings: a name
    that is no parameter takes the view's type, else one value is that value, one row a list and several rows a list of lists;
    a type stored as records, nested values, a table or hidden state can't be put; several names are one row of strips. A
    name that is a table of the question, and no parameter, is its rows: a grid of style table, as see draws the table, however
    few rows (formats/cues.json put)."""
    types = {p["name"]: p["type"] for p in facts.get("params", [])}
    tables = {t["name"] for t in facts.get("tables", [])} - set(types)
    types |= {name: "grid<any>" for name in tables}
    view = VIEWS.get(args["view"]) if args.get("view") is not None else None
    if args.get("view") is not None and view is None:
        raise Refused("bad-format", "view", f"no view is named {args['view']}; the views are {', '.join(VIEWS)}")
    one_row(args["sets"], view, args.get("view"))
    given, typed = read_sets(args["sets"], types, view)
    first = args["sets"][0]["name"]
    fid = args.get("named") or figure_id(first)
    # A put written part by part has one group with each (formats/figure.json reveal.made).
    reveal = {"reveal": [{"id": "parts", "each": True}]} if args.get("parts") else {}
    if len(args["sets"]) == 1:
        form, style, series, spec = builder_of(typed[first], view, "{{given." + first + "}}", first)
        if first in tables and view is None:
            style = "table"
        spec = read_given(spec, typed[first], view, form)
        if spec is None:
            body = {"items": [{"key": first, "value": "{{given." + first + "}}"}]}
        else:
            body = body_for(form, style, spec, fid, series)
            if view is not None and view.get("index") and form == "row":
                body["index"] = True
        # A table's rows keep its column names as the grid's headings, as see draws the table.
        columns = next((t["columns"] for t in facts.get("tables", []) if t["name"] == first), None)
        if first in tables and view is None and form == "grid" and columns:
            body["columns"] = list(columns)
        other = not args.get("named") and example_kind("put", first, given, facts) == "other"
        title = RULES["engine"]["another"].replace("{name}", first) if other else first
        return {"format": 1, "id": fid, "form": form, "made": "code", "title": title, "data": {"given": given}, **reveal, form: body}
    strips = []
    for entry in args["sets"]:
        type_name = typed[entry["name"]]
        form, style, series, spec = builder_of(type_name, None, "{{given." + entry["name"] + "}}", entry["name"])
        # In lists in line, a name holding a single value is a one-item row (formats/cues.json verbs.put).
        one = row_of(type_name)[0].get("is") in ("number", "truth", "text", "nothing", "any")
        if (form != "row" or spec is None) and one and not isinstance(given[entry["name"]], list):
            given[entry["name"]] = [given[entry["name"]]]
            type_name = "list<any>"
            form, style, series, spec = builder_of(type_name, None, "{{given." + entry["name"] + "}}", entry["name"])
        if form != "row" or spec is None:
            raise Refused("bad-body", "sets", f"several names are drawn as lists in line, and {entry['name']} is no list")
        strips.append({"id": figure_id(entry["name"]), "label": entry["name"], "from": read_given(spec, type_name, None, form)})
    row = {"strips": strips, **({"index": True} if view is not None and view.get("index") else {})}
    return {"format": 1, "id": fid, "form": "row", "made": "code", "data": {"given": given}, **reveal, "row": row}


def one_row(sets, view, word):
    """A view drawn as one row takes one row (formats/cues.json verbs.put): a / under it is refused with what works."""
    if view is None or view.get("form") != "row" or "alias" in view:
        return
    for i, entry in enumerate(sets):
        if len(entry["rows"]) > 1:
            raise Refused("bad-body", f"sets[{i}]", f"as {word} draws one row, and {entry['name']} has several: put each row under a name "
                                                    f"of its own, or draw them as grid or as table")


def read_given(spec, type_name, view, form):
    """A put's builder with its type's reading (formats/cues.json verbs.put): values under given are stored as the type stores
    them, so a builder that is the type's own drawing (no view, or a view in the type's own form and no alias) reads them as
    the type does. A view that names another type has its reading already (builder_of)."""
    if spec is None or "read" in spec:
        return spec
    row = row_of(type_name)[0]
    stored, draw = row.get("stored", "plain"), row.get("draw") or {}
    own = view is None or ("alias" not in view and draw.get("form") == form and "from" in draw)
    if stored == "plain" or not own:
        return spec
    key = "root" if "root" in spec else "each"
    return {key: spec[key], "read": stored, **{k: v for k, v in spec.items() if k != key}}


# ---------------------------------------------------------------------------------------------------------------------------
# The cue reader with arguments (R1 and R2 are figure_format.cue_verdicts).

def unquote(words):
    return ff.filled(words)


def cue_value(token):
    if token.startswith('"'):
        return {"k": "s", "t": unquote(token)}
    if re.fullmatch(r"-?[0-9]+(?:\.[0-9]+)?", token):
        return {"k": "n", "t": token}
    return {"k": "w", "t": token}


def split_outside(text, sep):
    """A text split at sep outside double quotes."""
    out, start, quoted, i = [], 0, False, 0
    while i < len(text):
        if text[i] == '"':
            quoted = not quoted
        elif not quoted and text.startswith(sep, i):
            out.append(text[start:i])
            start = i + len(sep)
            i += len(sep)
            continue
        i += 1
    out.append(text[start:])
    return out


def tail(tokens):
    """A cue's ending: named and an id, which a mark or a new figure may carry."""
    named = None
    if len(tokens) >= 2 and tokens[-2] == "named":
        named, tokens = tokens[-1], tokens[:-2]
    return tokens, named


def cue_args(cue):
    """A kept cue's arguments by verb. Addresses stay as written; words lose their quotes and take their escapes."""
    tokens = ff.spaced(cue)
    verb, rest = tokens[0], tokens[1:]
    out = {}
    if verb == "show":
        fig, _, upto = rest[0].partition(":")
        out = {"figure": fig, **({"upto": upto} if upto else {})}
    elif verb == "add":
        if rest:
            fig, _, after = rest[0].partition(":")
            out["figure"] = fig
            if after:
                out["part" if re.fullmatch(r"#?[0-9]+", after) else "group"] = after
    elif verb == "point":
        out = {"where": rest}
    elif verb == "see":
        rest, named = tail(rest)
        data = rest[0]
        view = rest[2] if len(rest) >= 3 and rest[1] == "as" else None
        scope, _, name = data.partition(".") if data.split(".")[0] in ("in", "run", "given") and "." in data else (None, "", data)
        if data == "out":
            scope, name = "out", ""
        out = {"scope": scope, **({"name": name} if name else {}), **({"view": view} if view else {}), **({"named": named} if named else {})}
    elif verb == "put":
        words, parts, named = ff.put_tail(rest)
        body = cue[len("put "):]
        if len(words) < len(rest):   # the ending read off: the body is the words before it, as written
            body = body[:len(body) - len(" ".join(rest[len(words):]))].rstrip()
        view = None
        m = re.search(r" as ([a-z]+)$", body)
        if m and body.count('"', m.start()) == 0:
            view, body = m.group(1), body[:m.start()]
        sets = []
        for part in split_outside(body, ", "):
            name, _, values = part.partition(" = ")
            rows = [[cue_value(t) for t in ff.spaced(r)] for r in split_outside(values, " / ")]
            sets.append({"name": name.strip(), "rows": rows})
        out = {"sets": sets, **({"view": view} if view else {}), **({"parts": True} if parts else {}), **({"named": named} if named else {})}
    elif verb in ("pointer", "callout"):
        rest, named = tail(rest)
        out = {"where": rest[0], "words": unquote(rest[1]), **({"named": named} if named else {})}
    elif verb in ("highlight", "cross"):
        rest, named = tail(rest)
        tone = None
        if len(rest) >= 2 and rest[-2] == "as":
            tone, rest = rest[-1], rest[:-2]
        out = {"where": rest, **({"tone": tone} if tone else {}), **({"named": named} if named else {})}
    elif verb in ("bracket", "arrow"):
        rest, named = tail(rest)
        out = {"from": rest[0], "to": rest[2], **({"words": unquote(rest[3])} if len(rest) > 3 else {}), **({"named": named} if named else {})}
    elif verb == "unmark":
        if rest:
            fig, _, mark = rest[0].partition(":")
            out = {"figure": fig, **({"mark": mark} if mark else {})}
    elif verb == "clear":
        out = {"figure": rest[0]} if rest else {}
    elif verb == "note":
        rest, named = tail(rest)
        out = {"words": "\n".join(unquote(t) for t in rest), **({"named": named} if named else {})}
    elif verb == "picture":
        rest, named = tail(rest)
        items = []
        for t in rest:
            if t.startswith('"') and items:
                items[-1]["words"] = unquote(t)
            else:
                items.append({"name": t})
        out = {"items": items, **({"named": named} if named else {})}
    return out


def cue_read(inner, now):
    """How the reader takes one tag: {tag, drops, counts}. now is {room, has, can, held, said, counts}, and sentence, inputs and turn when the host gives them; counts are
    the reply's so far and come back updated."""
    tag = "[" + inner + "]"
    counts = dict(now.get("counts") or {"cues": 0, "points": 0})
    kept, drops = ff.cue_verdicts(tag, now["room"], now.get("has"), now.get("can"), list(now.get("held") or []), list(now.get("said") or []), counts,
                                  now.get("sentence"), now.get("inputs"), now.get("turn"))
    cues = [{"verb": c.split(" ", 1)[0], "text": c, "args": cue_args(c)} for c in kept]
    return {"tag": {"text": tag, "cues": cues} if cues else None,
            "drops": [{"cue": cue, "code": code, "hint": hint} for code, cue, hint in drops], "counts": counts}


# ---------------------------------------------------------------------------------------------------------------------------
# The board: what is on it after each tag, with no layout.

def words_limit(kind):
    return RULES["marks"][kind].get("text")


def cue_addresses(cue):
    """The addresses a cue names: a point's or a mark's targets and its far end."""
    args = cue.get("args") or {}
    where = args.get("where")
    out = [where] if isinstance(where, str) else list(where or [])
    out += [args[k] for k in ("from", "to") if isinstance(args.get(k), str)]
    return out


def keeps(kind):
    return RULES["marks"][kind]["keeps"]


# A tag's removers and the cues that make or show a figure (figure.json engine.atomic).
DRAW_NAMED = re.compile(r'"\s+named\s+([a-z][a-z0-9]*(?:-[a-z0-9]+)*)$')   # a draw cue's named, after its request's closing quote


def draw_named(text):
    """The named of a draw cue, read from its text (formats/cues.json verbs.draw), or None."""
    m = DRAW_NAMED.search(text or "")
    return m.group(1) if m else None


def drawer_figure(output, session, said=None):
    """A drawer's reply to a draw cue, checked and stamped (formats/figure.json engine.drawer), for a session {room, facts, ...}.
    said is {name: number}, the learner's numbers the app named. Returns {"figure": stamped, "resolved": ...}, or a refusal
    whose problems are every problem the format's check finds, as [code, at]: the page names one of them, the first it finds.
    What the question has is read from the session as resolve reads it (context_of); the page reads facts.has, which agrees."""
    context = context_of(session)
    found = ff.drawn_problems(output, context, session.get("room", "lesson"), said)
    if found:
        code, at, hint = found[0]
        return {**refuse(code, at, hint), "problems": [[c, a] for c, a, _ in found]}
    figure = ff.stamp(output, said, ff.has_of(context))
    got = resolve(figure, session)
    if "refuse" in got:
        return {**got, "problems": [[got["refuse"]["code"], got["refuse"]["at"]]]}
    return {"figure": figure, "resolved": got}


REMOVERS = ("clear", "unmark")
MAKERS = ("show", "add", "see", "put", "note", "picture", "run", "try")
MARK_VERBS = ("pointer", "highlight", "bracket", "cross", "arrow", "callout")
NAMED_AT = re.compile(r"([a-z][a-z0-9]*(?:-[a-z0-9]+)*):")


def value_word(v):
    """A value of a cue written back as put reads it (figure.json refusal.fixes about)."""
    if v["k"] in ("n", "w"):
        return v["t"]
    return '"' + re.sub(r'[\x00-\x1f"\\\[\]]', lambda m: "\\x%02x" % ord(m.group(0)), v["t"]) + '"'


def one_edit(a, b):
    """Whether two names are one edit apart: one letter added, dropped or changed, or two side by side swapped."""
    if a == b or abs(len(a) - len(b)) > 1:
        return False
    i = 0
    while i < len(a) and i < len(b) and a[i] == b[i]:
        i += 1
    if len(a) == len(b):
        return a[i + 1:] == b[i + 1:] or (a[i + 2:] == b[i + 2:] and a[i:i + 2] == b[i:i + 2][::-1])
    return a[i + 1:] == b[i:] if len(a) > len(b) else a[i:] == b[i + 1:]


BOARD = json.loads((ff.F / "board.schema.json").read_text())
RUN_SCHEMA = {"$schema": "https://json-schema.org/draft/2020-12/schema", "$ref": "#/$defs/run", "$defs": BOARD["$defs"]}


def run_problem(run):
    """Why a run the trace call brings is not one (formats/board.schema.json run), or None: it passes the schema, its trace passes
    the trace schema with the run's solution and test, and the trace replays."""
    for schema, doc in ((RUN_SCHEMA, run), (ff.TRACE, run.get("trace") if isinstance(run, dict) else None)):
        errors = sorted(ff.jsonschema.Draft202012Validator(schema).iter_errors(doc), key=lambda e: list(map(str, e.absolute_path)))
        if errors:
            return "/".join(map(str, errors[0].absolute_path)) + ": " + errors[0].message[:120]
    if (run["trace"]["solution"], run["trace"]["test"]) != (run["solution"], run["test"]):
        return "the trace is of another solution or test than the run's"
    try:
        ff.replay(run["trace"], {"solution": run["solution"], "steps": "line"})
    except (ValueError, KeyError, IndexError, TypeError) as error:
        return f"the trace does not replay: {error}"
    return None


class Board:
    """Figures on the board, the groups and parts shown, the focus, marks with their keeps, and the report.

    Rulings where the prose is silent:
    - Results come back in the order the cues are written; points run last all the same.
    - show f shows every step of its first group, show f:g every step through group g, show f:all every step. A figure that
      is already showing more shows no less. add shows the next step; add f:g every step through g; add f:#n and add f:n
      every step through the one that holds that part. add on a menu figure not yet up puts it up first.
    - A mark that a cue sets counts toward its kind's keeps on its figure, and the oldest of the kind goes when one more
      comes; then the oldest cue mark goes while the figure holds more marks than the room's limit. A figure's own marks
      never go.
    - A mark is hidden while a part it names is not shown, and when a figure replaced under its id no longer has a part
      its address names. A stored mark with a reveal group is hidden until that group shows. A cue's mark at a part not
      shown yet is refused, and a point names only the parts on view (figure.json address.shown).
    - An address with no figure is read on the figure in focus, then on the others from the newest; a point that still
      finds nothing reads the learner's words (R11: not in an interview). A bracket's two ends are on one figure.
    - A figure from see, put, note or picture is shown whole, and replaces one of the same id in place.
    - A figure whose ink the learner erased is gone until a show, an add or a replacement draws it again."""

    def __init__(self, session, learner=(), can=None):
        self.session = dict(session)
        self.session["runs"] = list(session.get("runs") or [])   # the runs the page holds: the trace call changes them (engine.trace)
        self.room = session.get("room", "lesson")
        self.learner = list(learner)
        self.can = list(can if can is not None else CLIENT["verbs"])
        self.run = None    # the run on the board: {run, made, step, states, id}
        self.menu, self.cache = {}, {}
        for fig in session.get("figures") or []:
            if fig.get("form") == "picture" and "file" in fig.get("picture", {}):
                continue   # R13: the board can't show a kept file
            self.menu[fig["id"]] = fig
            self.cache[fig["id"]] = resolve(fig, session)
        self.on = []   # figures on the board, oldest first: {id, stored, resolved, plan, shown, marks, gone}
        self.focus = None
        self.through = 0
        self.laser = []
        self.counter = {}
        self.heard = 0     # the teacher's replies heard so far (op reply); a cue now is in reply heard + 1
        self.aged = []     # the marks the last reply took off (figure.json marks.ageing)
        self.fx = None     # the effects of the cue being done (figure.json engine.effects)
        self.made = {}     # the figures cues made this session, by id, which show and add may name again (formats/cues.json show)
        self.fixing = False   # while a fix is tried, no fix is looked for
        self.column = []   # a lesson's notes column, [{title, lines}] (figure.json engine.column)
        self.heading = None   # the heading the cue call brought (board.schema.json request heading)

    def effect(self, kind, figure, **extra):
        if self.fx is not None:
            self.fx.append({"kind": kind, "figure": figure, **extra})

    def copy(self):
        """The board's state copied, to try cues on (figure.json engine.trial): what no cue changes is shared."""
        memo = {id(x): x for x in (self.session, self.menu, self.cache, self.can, self.learner)}
        for made_ in self.made.values():
            for x in made_:
                memo[id(x)] = x
        for r in self.session["runs"]:
            memo[id(r)] = r
        for e in self.on:
            for k in ("stored", "resolved", "plan", "state"):
                if e.get(k) is not None:
                    memo[id(e[k])] = e[k]
        if self.run:
            for k in ("run", "made", "states"):
                memo[id(self.run[k])] = self.run[k]
        return copy.deepcopy(self, memo)

    def free_id(self, base, start, also=()):
        """A free id from base (figure.json refusal.fixes about): base and -n, n from start on, the first no figure on the board holds
        and a named may take."""
        n = start
        while True:
            tail = f"-{n}"
            fid = base[:RULES["limits"]["names"]["id"] - len(tail)].rstrip("-") + tail
            if self.get(fid) is None and not self.taken_by(fid) and fid not in also:
                return fid
            n += 1

    def value_count(self, entry):
        return values_of(entry["resolved"]).get("count", 0)

    # --- what is on the board

    def get(self, fid):
        return next((f for f in self.on if f["id"] == fid), None)

    def place(self, fid, stored, resolved, shown, keep=True):
        """A figure on the board, or one replaced in place under its id. keep carries the cue marks over, read again."""
        old = self.get(fid)
        entry = {"id": fid, "stored": stored, "resolved": resolved, "plan": reveal_plan(resolved), "shown": 0, "marks": [], "gone": False}
        entry["marks"] = [dict(m, own=True) for m in resolved["marks"]]
        if old:
            for m in [m for m in old["marks"] if not m.get("own") and keep]:
                entry["marks"].append(self.readdress(entry, m))
            self.on[self.on.index(old)] = entry
            for other in self.on:   # an arrow on another figure whose end is on this one
                if other is not entry:
                    other["marks"] = [self.readdress_to(entry, m) if m.get("toFigure") == fid and not m.get("own") else m
                                      for m in other["marks"]]
        else:
            self.on.append(entry)
        entry["shown"] = min(max(shown, 0), len(entry["plan"]))
        return entry

    def readdress(self, entry, mark):
        """A cue mark read again on a figure replaced under its id, with the same laser tie-break as when it was set; hidden
        while an end it names is gone."""
        mark = dict(mark)
        near = self.near(entry)
        got = [self.keys_of(entry, a, near, mark["kind"]) for a in mark["at"]]
        if any("refuse" in g for g in got):
            mark["hidden_by_replace"] = True
            mark["targets"] = []
        else:
            mark["hidden_by_replace"] = False
            mark["targets"] = got
        if mark.get("toFigure") == entry["id"]:
            mark = self.readdress_to(entry, mark, mark["hidden_by_replace"])
        return mark

    def readdress_to(self, entry, mark, hidden=None):
        mark = dict(mark)
        if hidden is None:   # its own ends are on a figure not replaced: hidden only if they were already gone
            hidden = bool(mark.get("hidden_by_replace")) and not mark.get("targets")
        got = self.keys_of(entry, mark["toAt"], self.near(entry), mark["kind"])
        mark["to"] = [] if "refuse" in got else got
        mark["hidden_by_replace"] = hidden or "refuse" in got
        return mark

    @staticmethod
    def strip(address, fid):
        return address[len(fid) + 1:] if address.startswith(fid + ":") else address

    def shown_keys(self, entry):
        return {k for step in entry["plan"][:entry["shown"]] for k in step["keys"]}

    def group_shown(self, entry, gid):
        return any(s["group"] == gid for s in entry["plan"][:entry["shown"]])

    # --- reading an address

    @staticmethod
    def live(address):
        """Whether an address names a variable of the run: @name in a cue, stored as {{run.name}} (address.targets.live)."""
        return bool(re.search(r"(?:^|[:./=])@[A-Za-z_]", address) or "{{run." in address)

    def scene_of(self, fid):
        """The board figure that is a scene holding a figure of this id, when no board figure has the id."""
        return next((e for e in self.on if any(m["id"] == fid for m in e["resolved"]["figure"].get("figures", []))), None)

    def keys_of(self, entry, address, near=(), kind="point"):
        """The keys an address names on one board figure; a live one read at the step the run is on. A refusal dict if none."""
        target = self.strip(address, entry["id"])
        if not self.live(target):
            return addressed(entry["resolved"], target, near)
        state = entry.get("state")
        if state is None:
            return refuse("unbound-name", address, "@ names a variable of a run, and no run is on the board: run one first")
        stored = re.sub(r"@([A-Za-z_]\w*)", r"{{run.\1}}", target)
        m = re.match(r"([a-z][a-z0-9]*(?:-[a-z0-9]+)*):(.*)$", stored)
        member, rest = (m.group(1), m.group(2)) if m else (None, stored)
        ctx = Ctx(state, self.session)
        try:
            _, keys, hidden = mark_target(entry["resolved"], rest if member else stored, member, state, kind, address, ctx)
        except Refused as r:
            return refuse("bad-target", address, r.hint)
        if not keys:
            return refuse("bad-target", address, f"{address} names nothing at this step of the run")
        return keys

    def target(self, address, point=False, kind="point"):
        """(entry or "learner", keys) for an address, or raises Refused."""
        if self.live(address) and self.run is None:
            raise Refused("unbound-name", address, "@ names a variable of a run, and no run is on the board: run one first")
        m = re.match(r"([a-z][a-z0-9]*(?:-[a-z0-9]+)*):", address)
        if m and not address.startswith('"'):
            entry = self.get(m.group(1)) or self.scene_of(m.group(1))   # a board figure's id before a scene member's
            if entry is None:
                raise Refused("bad-target", address, f"{m.group(1)} is not on the board")
            got = self.keys_of(entry, address if entry["id"] != m.group(1) else address, self.near(entry), kind)
            if "refuse" in got:
                raise Refused(got["refuse"]["code"], address, got["refuse"]["hint"])
            return entry, got
        if self.live(address):   # a live address with no figure is read on the run's own figures
            entry = self.get(self.run["id"])
            got = self.keys_of(entry, address, self.near(entry), kind) if entry else refuse("bad-target", address, "the run is not on the board")
            if "refuse" in got:
                raise Refused(got["refuse"]["code"], address, got["refuse"]["hint"])
            return entry, got
        order = ([self.get(self.focus)] if self.get(self.focus) else []) + [f for f in reversed(self.on) if f["id"] != self.focus]
        first = None
        for entry in order:
            got = addressed(entry["resolved"], address, self.near(entry))
            if "refuse" not in got:
                return entry, got
            first = first or got
        if point and address.startswith('"') and not (self.room == "interview"):
            want = fold(address[1:-1])
            for i, text in enumerate(self.learner):
                if fold(text) == want or ff.whole_word(want, fold(text)):
                    return "learner", [str(i)]
        if first:
            raise Refused("bad-target", address, first["refuse"]["hint"])
        raise Refused("bad-target", address, "the board is empty")

    def near(self, entry):
        return [k for f, k in self.laser if f == entry["id"]]

    # --- one tag

    def apply(self, seq, tag, heading=None):
        """Every cue of a tag in written order, every point last. Returns {seq, results, report}."""
        self.heading = heading
        results = self.apply_tag(tag)
        self.through = seq
        return {"seq": seq, "results": results, "report": self.report()}

    def apply_tag(self, tag):
        """A tag's results (figure.json engine.atomic): one holding a remover and a cue that makes or shows is tried whole on a copy
        first, and when such a cue would be refused, its removers are answered held and not done."""
        cues = tag["cues"]
        held = {}
        if any(c["verb"] in REMOVERS for c in cues) and any(c["verb"] in MAKERS for c in cues):
            tried = self.copy().run_tag(cues)
            bad = next((i for i, c in enumerate(cues) if c["verb"] in MAKERS and not tried[i]["ok"]), None)
            if bad is not None:
                why = f"not done: {cues[bad]['text']} would be refused ({tried[bad]['code']}: {tried[bad]['hint']}), so the board keeps what it had"
                held = {i: {"cue": c["text"], "ok": False, "code": "held", "hint": why} for i, c in enumerate(cues) if c["verb"] in REMOVERS}
        return self.run_tag(cues, held)

    def run_tag(self, cues, held=None):
        order = [i for i, c in enumerate(cues) if c["verb"] != "point"] + [i for i, c in enumerate(cues) if c["verb"] == "point"]
        results = [None] * len(cues)
        for i in order:
            results[i] = (held or {}).get(i) or self.run_cue(cues[i])
        return results

    def run_cue(self, cue):
        """One cue as its result, with its effects, or its refusal and any fix (figure.json refusal.fixes)."""
        outer, self.fx = self.fx, []
        try:
            did = self.one(cue)
            return {"cue": cue["text"], "ok": True, "did": did, "effects": self.fx}
        except Refused as r:
            fix = self.fix_of(cue, r)
            for address in cue_addresses(cue):   # a refused cue aimed at a mark's part still touches it (marks.ageing)
                self.aim(address)
            res = {"cue": cue["text"], "ok": False, "code": r.code}
            if r.at is not None:
                res["at"] = r.at
            res["hint"] = r.hint
            if fix:
                res["fix"] = fix
            return res
        finally:
            self.fx = outer

    def trial(self, tags, tag, seqs=None, figures=()):
        """op trial (figure.json engine.trial): the drawer's figures come and not up yet (engine.drawer), then the tags not drawn
        yet, less those whose seq is applied, then tag, on a copy; each tag's results. self is untouched."""
        board = self.copy()
        for f in figures:
            board.drawn(f)
        done = lambda i: seqs is not None and i < len(seqs) and 0 < seqs[i] <= self.through
        return [[] if done(i) else board.apply_tag(t) for i, t in enumerate(tags)] + [board.apply_tag(tag)]

    # --- the drawer (figure.json engine.drawer)

    def do_draw(self, cue, args):
        """A draw cue, answered at once with nothing put up: an interview never asks the drawer, and a named another figure holds
        for the question or the run is refused as any cue's named is."""
        if self.room == "interview":
            raise Refused("no-right", None, "an interview never asks the drawer: show the input, or say it in words")
        named = draw_named(cue["text"])
        taken = self.taken_by(named) if named else None
        if taken:
            raise Refused("bad-target", "named", f"{named} is taken by {taken}: name your figure otherwise")
        return f"the drawer is asked for {named}" if named else "the drawer is asked for a figure"

    def drawn(self, request):
        """op figure (engine.drawer): the drawer's reply to a draw cue checked, stamped and put up under named, or under the
        drawer's id made free when the cue named none, showing its first group, in focus. Returns the draw cue's result."""
        text = request.get("cue") or "draw"
        named = request.get("named")
        outer, self.fx = self.fx, []
        try:
            taken = self.taken_by(named) if named else None
            if taken:
                raise Refused("bad-target", "named", f"{named} is taken by {taken}: name your figure otherwise")
            got = drawer_figure(request["figure"], self.session, request.get("said"))
            if "refuse" in got:
                raise Refused(got["refuse"]["code"], got["refuse"]["at"], got["refuse"]["hint"])
            base = got["figure"]["id"]
            fid = named or (self.free_id(base, 2) if self.get(base) is not None or self.taken_by(base) else base)
            fig = got["figure"] if fid == base else dict(got["figure"], id=fid)
            resolved = got["resolved"] if fid == base else resolve(fig, self.session)
            old = self.get(fid)
            keep = old is None or old["stored"] == fig
            off = [] if keep else [m["id"] for m in old["marks"] if not m.get("own")]
            parts = 0 if keep else self.value_count(old)
            self.made[fid] = (fig, resolved)
            entry = self.place(fid, fig, resolved, 0, keep=keep)
            groups = [g["id"] for g in resolved["groups"]]
            entry["shown"] = min(self.through_group(entry, groups[0]) if groups else len(entry["plan"]), len(entry["plan"]))
            self.focus = fid
            if old is None:
                self.effect("made", fid)
            elif keep:
                self.effect("shown", fid)
            else:
                self.effect("replaced", fid, parts=parts)
            for mid in off:
                self.effect("took-off", fid, id=mid, reason="data-changed")
            return {"cue": text, "ok": True, "did": f"drew {fid}", "effects": self.fx}
        except Refused as r:
            res = {"cue": text, "ok": False, "code": r.code}
            if r.at is not None:
                res["at"] = r.at
            res["hint"] = r.hint
            return res
        finally:
            self.fx = outer

    def figure(self, request):
        """op figure: put up, or with trial only tried on a copy. {drawn, report}; with trial, {drawn}."""
        if request.get("trial"):
            return {"drawn": self.copy().drawn(request)}
        return {"drawn": self.drawn(request), "report": self.report()}

    # --- a refused cue's fix (figure.json refusal.fixes)

    def fix_of(self, cue, r):
        if self.fixing:
            return None
        for cues, sure in self.fixes_for(cue, r):
            board = self.copy()
            board.fixing = True
            if all(board.run_cue(c)["ok"] for c in cues):
                return {"cue": "; ".join(c["text"] for c in cues), "sure": sure}
        return None

    def fixes_for(self, cue, r):
        """The fixes the rules find for a refused cue, in rule order: [(cues, sure)]."""
        args = cue.get("args") or {}
        verb = cue["verb"]
        new = lambda text: {"verb": text.split(" ", 1)[0], "text": text, "args": cue_args(text)}
        example = (self.session.get("facts") or {}).get("example") or {}
        inputs = list((example.get("args") or {}).keys()) + list((example.get("tables") or {}).keys())
        input_of = lambda fid: [n for n in inputs if figure_id(n) == fid]
        out = []
        sets = args.get("sets") or []
        if verb == "put" and r.code == "bad-body" and len(sets) == 1 and not args.get("named") and len(sets[0]["rows"]) > 1:
            name, ids = sets[0]["name"], []
            for _ in sets[0]["rows"]:
                ids.append(self.free_id(figure_id(name), 1, ids))
            tail = (f" as {args['view']}" if args.get("view") else "") + (" part by part" if args.get("parts") else "")
            # With a view, grid or table would hold the rows as one figure: two readings fit.
            out.append(([new(f"put {name} = {' '.join(value_word(v) for v in row)}{tail} named {ids[i]}") for i, row in enumerate(sets[0]["rows"])], not args.get("view")))
        if r.code == "bad-target":
            named = next((m.group(1) for m in (NAMED_AT.match(a) if not a.startswith('"') else None for a in cue_addresses(cue)) if m), None)
            if named and self.get(named) is None and self.scene_of(named) is None:
                names = input_of(named)
                if len(names) == 1:
                    out.append(([new(f"see {names[0]}"), cue], True))
                elif not names and named in self.menu:
                    out.append(([new(f"show {named}"), cue], True))
        lesson = self.room != "interview"
        if lesson and r.code == "bad-target" and r.at in cue_addresses(cue):   # words: a bare word no part is named (refusal.fixes words)
            m = re.fullmatch(r"(?:([a-z][a-z0-9]*(?:-[a-z0-9]+)*):)?([A-Za-z][A-Za-z0-9_.-]*)", r.at)
            where = args.get("where") if isinstance(args.get("where"), list) else []
            if m and m.group(2) != "all" and r.at in cue["text"]:
                prefix = f"{m.group(1)}:" if m.group(1) else ""
                after = []
                if r.at in where:
                    for w in where[where.index(r.at) + 1:]:
                        if not re.fullmatch(r"[A-Za-z][A-Za-z0-9_-]*", w):
                            break
                        after.append(w)
                if after:
                    joined = " ".join([r.at] + after)
                    out.append(([new(cue["text"].replace(joined, f'{prefix}"{" ".join([m.group(2)] + after)}"', 1))], True))
                out.append(([new(cue["text"].replace(r.at, f'{prefix}"{m.group(2)}"', 1))], True))
        if lesson and r.code == "bad-target" and (r.hint or "").startswith("a grid has no bare position"):   # rows (refusal.fixes rows)
            where = args.get("where") if isinstance(args.get("where"), list) else [args["where"]] if isinstance(args.get("where"), str) else []
            bare = [w for w in where if re.fullmatch(r"(?:[a-z][a-z0-9]*(?:-[a-z0-9]+)*:)?[0-9]+", w)]
            if bare:
                text = cue["text"]
                for w in bare:
                    text = text.replace(w, f"{w}/*", 1)
                out.append(([new(text)], True))
        if verb == "show" and r.code == "bad-target" and self.get(args.get("figure")) is None and args.get("figure") not in self.menu:
            names = input_of(args.get("figure"))
            if len(names) == 1:
                out.append(([new(f"see {names[0]}")], True))
        if r.code == "bad-target" and r.shows:
            out.append(([new(f"add {r.shows[0]}:{r.shows[1]}"), cue], True))
        if r.code == "bad-mark" and verb in MARK_VERBS:
            tail = f" named {args['named']}" if args.get("named") else ""
            if verb == "bracket" and isinstance(args.get("from"), str) and isinstance(args.get("to"), str):
                words = " " + value_word({"k": "s", "t": args["words"]}) if args.get("words") is not None else ""
                out.append(([new(f"arrow {args['from']} to {args['to']}{words}{tail}")], False))
            elif isinstance(args.get("where"), list) and len(args["where"]) > 1:
                groups = {}
                for address in args["where"]:
                    try:
                        entry, _ = self.target(address)
                    except Refused:
                        entry = None
                    if entry is None or entry == "learner":
                        groups = {}
                        break
                    written = address if not address.startswith('"') and NAMED_AT.match(address) else f"{entry['id']}:{address}"
                    groups.setdefault(entry["id"], []).append(written)
                if len(groups) > 1:
                    tone = f" as {args['tone']}" if args.get("tone") else ""
                    # Words go on each figure's mark, or are lost on a kind that takes none: not what the cue asked for.
                    keeps_words = args.get("words") is not None and isinstance(RULES["marks"][verb].get("text"), int)
                    words = " " + value_word({"k": "s", "t": args["words"]}) if keeps_words else ""
                    out.append(([new(f"{verb} {' '.join(where)}{words}{tone}{tail}") for where in groups.values()], args.get("words") is None))
        view = args.get("view")
        if r.code == "bad-format" and r.at == "view" and isinstance(view, str):
            near = [v for v in VIEWS if one_edit(view, v)]
            at = cue["text"].rfind(f" as {view}")
            if len(near) == 1 and at >= 0:
                text = cue["text"][:at] + f" as {near[0]}" + cue["text"][at + 4 + len(view):]
                out.append(([dict(cue, text=text, args=dict(args, view=near[0]))], True))
        named = args.get("named")
        if r.code == "bad-target" and r.at == "named" and isinstance(named, str) and cue["text"].endswith(f" named {named}"):
            fid = self.free_id(named, 2)
            out.append(([dict(cue, text=cue["text"][:-len(named)] + fid, args=dict(args, named=fid))], False))
        return out

    def reply(self, n, aimed=()):
        """The host heard the teacher's reply n (op reply): the addresses of that reply's cues that never reached the page touch
        what they reach, then every mark a cue set that no cue has touched for marks.ages replies is taken off (figure.json
        marks.ageing). Returns {report}."""
        self.heard = max(self.heard, n)
        for address in aimed:
            self.aim(address, self.heard)
        ages = RULES["marks"]["ages"]
        self.aged = []
        for entry in self.on:
            for m in [m for m in entry["marks"] if not m.get("own") and self.heard - m.get("touched", 0) >= ages]:
                entry["marks"].remove(m)
                self.aged.append({"figure": entry["id"], "id": m["id"]})
        if self.room != "interview":   # a note ages as a mark does, named as a mark of the figure it belongs to (engine.note)
            for entry in [e for e in self.on if e.get("note") and self.heard - e.get("touched", 0) >= ages]:
                self.on.remove(entry)
                if self.focus == entry["id"]:
                    self.focus = None
                self.aged.append({"figure": entry.get("owner") or entry["id"], "id": entry["id"]})
        return {"report": self.report(), "effects": [{"kind": "took-off", "figure": a["figure"], "id": a["id"], "reason": "aged"} for a in self.aged]}

    def touch(self, entry, keys, address, now=None):
        """The cue marks on entry that an address touches: one no wider than the mark, every part it names a part the mark is on
        or inside one (marks.ageing). all touches none."""
        if entry.get("note"):   # a cue whose address is on a note touches it (engine.note)
            entry["touched"] = self.heard + 1 if now is None else now
        target = self.strip(address, entry["id"])
        whole = target == "all" or (target == entry["id"] and not any(target in q["names"] or q["key"] == target for q in entry["resolved"]["parts"]))
        if whole or not keys:
            return
        parts = entry["resolved"]["parts"]
        by_key = {p["key"]: p for p in parts}
        for m in entry["marks"]:
            ends = {k for t in m.get("targets") or [] for k in t} | set(m.get("to") or [])
            covered = lambda k: k in ends or (k in by_key and any(inside_of(parts, by_key[k], e) for e in ends))
            if not m.get("own") and ends and all(covered(k) for k in keys):
                m["touched"] = self.heard + 1 if now is None else now

    def aim(self, address, now=None):
        """A refused cue's address still touches the marks it reaches (marks.ageing): read as the cue would read it, if it can be."""
        try:
            entry, keys = self.target(address)
        except Refused:
            return
        if entry != "learner":
            self.touch(entry, keys, address, now)

    def erase(self, fid):
        """The learner erased all of a figure's ink (host.alive false)."""
        entry = self.get(fid)
        if entry:
            entry["gone"] = True

    def one(self, cue):
        verb, args = cue["verb"], cue["args"]
        if verb not in self.can:
            raise Refused("newer-format", None, f"{verb} is not a verb this board performs yet")
        return getattr(self, "do_" + verb, self.do_mark)(cue, args)

    # --- a run (figure.json engine.run and engine.step)

    def runs_held(self):
        return ", ".join(f"{r['solution']} on {r['test']}" for r in self.session.get("runs") or []) or "none"

    def on_board(self):
        """The run on the board while its figure is still up, else None."""
        if self.run is not None and self.get(self.run["id"]) is None:
            self.run = None
        return self.run

    def seen_session(self):
        """The session a run on the board is read in: its runs are the page's and the run on the board, which stays readable after
        the page lets go of it (an earlier run of yours)."""
        runs = self.session["runs"]
        if self.run is None or any(r is self.run["run"] for r in runs):
            return self.session
        return dict(self.session, runs=runs + [self.run["run"]])

    def do_run(self, cue, args):
        words = ff.spaced(cue["text"])
        solution = words[1]
        if len(words) > 3:
            test = words[3]
        elif solution == "yours":   # the held run of the learner's code on the test the app recorded it on, else the one on given (engine.run)
            mine = [r["test"] for r in self.session["runs"] if r["solution"] == "yours"]
            test = next((t for t in mine if t != "given"), mine[0] if mine else None)
        else:
            test = ((self.session.get("facts") or {}).get("example") or {}).get("id")
        held = next((r for r in self.session["runs"] if r["solution"] == solution and r["test"] == test), None)
        if held is None:
            on = f"{solution} on {test}" if test else solution
            raise Refused("bad-target", on, f"the page holds no run of {on}; it holds {self.runs_held()}")
        return self.put_up(held, 0)

    def put_up(self, held, at):
        """The run view of a held run on the board, opened at step at (engine.run): a run of the one already up goes to that step and keeps
        its marks."""
        import run_reading as rr
        solution, test = held["solution"], held["test"]
        if self.run and (self.run["run"]["solution"], self.run["run"]["test"]) == (solution, test) and self.get(self.run["id"]):
            self.go(len(self.run["states"]) - 1 if at == "end" else at)   # run of the run already up goes back to its start and keeps its marks
            self.focus = self.run["id"]
            self.effect("stepped", self.run["id"], step=self.run["step"])
            return f"back to the start of {solution} on {test}" if at == 0 else f"at the end of {solution} on {test}"
        made = rr.view(held, self.session.get("facts") or {}, self.room)
        if "refuse" in made:
            raise Refused(made["refuse"]["code"], made["refuse"]["at"], made["refuse"]["hint"])
        scene = made["figure"]
        ids = {scene["id"]} | set(made["shows"])
        shown_params = set(made["params"])   # as a figure of its own or as an item of its variables card
        off = [e for e in self.on if e.get("bound")] if self.run else []   # the run on the board, and what see drew of it
        for e in self.on:
            if e in off:
                continue
            if e.get("name") in shown_params and e.get("example") in ("own", "other") or e["id"] in ids:
                off.append(e)
        at_place = min((self.on.index(e) for e in off), default=len(self.on))
        off.sort(key=self.on.index)   # in board order, as the effects name them
        for e in off:
            self.on.remove(e)
            if self.focus == e["id"]:
                self.focus = None
        states = run_states(scene, self.session, held)
        resolved = resolve(scene, self.session, states[0])
        if "refuse" in resolved:
            raise Refused(resolved["refuse"]["code"], resolved["refuse"]["at"], resolved["refuse"]["hint"])
        entry = self.place(scene["id"], scene, resolved, 0)
        self.on.remove(entry)
        self.on.insert(min(at_place, len(self.on)), entry)
        entry["shown"] = len(entry["plan"])
        entry["state"], entry["bound"] = states[0], True
        self.run = {"run": held, "made": made, "step": 0, "states": states, "id": scene["id"]}
        self.focus = scene["id"]
        for e in off:
            self.effect("took-off", e["id"], reason="run")
        self.effect("made", scene["id"])
        for name in made["dropped"]:
            self.effect("left-out", name, reason="too-big")
        said = [f"put up {solution} on {test} at its start"]
        if off:
            said.append("took off " + ", ".join(e["id"] for e in off))
        if made["dropped"]:
            said.append("left out " + ", ".join(made["dropped"]) + ": too many for the board")
        if at == "end":
            self.go(len(states) - 1)
            said[0] = f"put up {solution} on {test} at its end"
        return "; ".join(said)

    def go(self, k):
        """The run on the board at step k: every figure bound to it read again there, its cue marks read again, and those that
        follow the run touched (marks.ageing)."""
        self.run["step"] = k
        held = self.run["run"]
        seen = self.seen_session()
        for entry in self.on:
            data = entry["stored"].get("data") or {}
            run = data.get("run") or {}
            if not entry.get("bound") or (run.get("solution"), data.get("test")) != (held["solution"], held["test"]):
                continue
            states = self.run["states"] if entry["id"] == self.run["id"] else run_states(entry["stored"], seen, held)
            state = states[min(k, len(states) - 1)]
            resolved = resolve(entry["stored"], seen, state)
            if "refuse" in resolved:
                continue
            entry["resolved"], entry["state"] = resolved, state
            entry["plan"] = reveal_plan(resolved)
            entry["shown"] = len(entry["plan"])
            cue_marks = [m for m in entry["marks"] if not m.get("own")]
            entry["marks"] = [dict(m, own=True) for m in resolved["marks"]] + [self.readdress(entry, m) for m in cue_marks]
            for m in entry["marks"]:
                if not m.get("own") and any(self.live(a) or a in ("$wrote", "$read") for a in m["at"] + ([m["toAt"]] if m.get("toAt") else [])):
                    m["touched"] = self.heard + 1

    def do_step(self, cue, args):
        if self.run is None or self.get(self.run["id"]) is None:
            self.run = None
            raise Refused("bad-target", None, "no run is on the board: run one first")
        words = ff.spaced(cue["text"])
        k, last = self.run["step"], len(self.run["states"]) - 1
        where = f"the run is at step {k} of {last}"
        to = k + 1 if len(words) == 1 else k - 1 if words[1] == "back" else last if words[1] == "end" else int(words[1])
        if to > last:
            raise Refused("bad-target", None, f"{where}, its end" if k == last else f"{where}; it has {last} steps")
        if to < 0:
            raise Refused("bad-target", None, f"{where}, its start")
        self.go(to)
        self.focus = self.run["id"]
        self.effect("stepped", self.run["id"], step=to)
        return f"step {to} of {last}"

    # --- the learner's run, and try (figure.json engine.trace and engine.try)

    def holds(self):
        """The runs the page holds, as [solution, test] in order."""
        return [[r["solution"], r["test"]] for r in self.session["runs"]]

    def trace(self, run):
        """op trace with a run: check it, give it a walk when it has none, make its run view and hold it. Returns {held} with the
        answer formats/board.schema.json response held gives, or {refuse} with the refusal that kept the page from holding it, or
        {error} when the run does not pass the schema. A run replaces the held run of its solution and test and no other, a refused one
        nothing. The walk is that of a held run of the same solution, else chosen: the host sends forget before a new code run's run."""
        import run_reading as rr
        problem = run_problem(run)
        if problem:
            return {"error": {"code": "bad-request", "hint": problem}}
        walk = run.get("walk") or next((r["walk"] for r in self.session["runs"] if r["solution"] == run["solution"]), None) or ff.choose_steps(run["trace"], least=1 if run["solution"] == "yours" else 2)
        if walk is None:
            return {"refuse": {"code": "unbound-name", "at": "data.run.steps", "hint": "the run has no loop pass or repeated call to step"}}
        steps = len(ff.replay(run["trace"], {"solution": run["solution"], **walk})) - 1
        if steps > ff.LIMITS["steps"][LIMIT_ROOM.get(self.room, "lesson")]:
            return {"refuse": {"code": "too-many", "at": "data.run.steps", "hint": f"the run has {steps} steps, more than a run offers"}}
        whole = dict(run, walk=walk)
        made = rr.view(whole, self.session.get("facts") or {}, self.room)
        if "refuse" in made:
            return {"refuse": {k: made["refuse"][k] for k in ("code", "at", "hint")}}
        self.session["runs"] = [r for r in self.session["runs"] if (r["solution"], r["test"]) != (run["solution"], run["test"])] + [whole]
        return {"held": {"solution": run["solution"], "test": run["test"], "walk": walk, "steps": steps, "shows": made["shows"]}}

    def forget(self):
        """op trace with forget: let go of every run of yours the page holds, and take one on the board off as a clear of it does
        (steps.yours): its code has changed."""
        self.session["runs"] = [r for r in self.session["runs"] if r["solution"] != "yours"]
        board = self.on_board()
        if board is not None and board["run"]["solution"] == "yours":
            self.do_clear(None, {"figure": board["id"]})

    def try_plan(self, text):
        """What a try cue runs (engine.try): (solution, test, given), given being every argument by parameter name for values and
        None for a test. Rulings: the solution is the run on the board's, else the first run of facts.runs that is no wrong idea;
        a parameter no name gives takes the run on the board's argument, else the test in view's."""
        facts = self.session.get("facts") or {}
        board = self.on_board()
        solution = board["run"]["solution"] if board else next((r["solution"] for r in facts.get("runs") or [] if not r.get("wrong")), None)
        if solution is None:
            raise Refused("bad-target", None, "no run is on the board, and the page offers no run to try on")
        rest = text[len("try "):]
        if " = " not in rest:
            return solution, rest.strip(), None
        sets = cue_args("put " + rest)["sets"]
        params = [p["name"] for p in facts.get("params", []) if p.get("passed", True)]
        names = [e["name"] for e in sets]
        for n, name in enumerate(names):
            if name not in params:
                raise Refused("bad-target", name, f"{name} is no argument the function is passed; its arguments are {', '.join(params) or 'none'}")
            if name in names[:n]:
                raise Refused("bad-target", name, f"{name} is named twice")
        given, _ = read_sets(sets, {p["name"]: p["type"] for p in facts.get("params", [])})
        example = facts.get("example") or {}
        base = board["run"]["args"] if board else example.get("args") or {}
        out = {}
        for name in params:
            if name in given:
                out[name] = given[name]
            elif name in base:
                out[name] = base[name]
            else:
                raise Refused("bad-target", name, f"nothing gives {name} a value: name it in the try")
        return solution, "given", out

    def held_try(self, solution, test, given):
        return next((r for r in self.session["runs"] if (r["solution"], r["test"]) == (solution, test)
                     and (given is None or same_value(r.get("args"), given))), None)

    def args(self, text):
        """op args: what a try cue will run (formats/board.schema.json response args), before its word comes."""
        try:
            solution, test, given = self.try_plan(text)
        except Refused as r:
            return {"cue": text, "ok": False, "code": r.code, **({"at": r.at} if r.at is not None else {}), "hint": r.hint}
        out = {"cue": text, "ok": True, "solution": solution, "test": test, "held": self.held_try(solution, test, given) is not None}
        if given is not None:
            out["args"] = given
        return out

    def do_try(self, cue, args):
        solution, test, given = self.try_plan(cue["text"])
        held = self.held_try(solution, test, given)
        if held is None:
            on = f"{solution} on {test}" if given is None else f"{solution} on those values"
            raise Refused("bad-target", on, f"the page holds no run of {on}; it holds {self.runs_held()}")
        return self.put_up(held, "end")

    def unplaced(self, step):
        """show and add of a figure not on the board place it before reading its group: refused, it goes again, as a refused cue
        changes nothing."""
        def run(cue, args):
            had = list(self.on)
            try:
                return step(cue, args)
            except Refused:
                self.on = had
                raise
        return run

    MAPS = {"diagram": "system", "classes-map": "classes"}   # a lesson's map and its style (engine.map, engine.classMap)

    def is_map(self, entry):
        """A lesson's map (figure.json engine.map): the menu's system figure diagram, or a Build question's class map."""
        stored = entry["stored"]
        style = self.MAPS.get(entry["id"])
        return (style is not None and self.room == "lesson" and stored is self.menu.get(entry["id"])
                and (stored.get("network") or {}).get("style") == style)

    def class_groups(self, entry):
        """A pinned class map's stages (engine.classMap): the groups of the class diagram it was made from; None for any other
        figure."""
        if not entry.get("pinned") or self.MAPS.get(entry["id"]) != "classes":
            return None
        return [g["id"] for g in (self.menu.get(entry["id"][:-len("-map")]) or {}).get("reveal") or []]

    def class_open(self, entry, part):
        """The class an add names on a pinned class map, opened in place (engine.classMap): its label."""
        got = addressed(entry["resolved"], part, self.near(entry))
        if "refuse" in got:
            raise Refused(got["refuse"]["code"], f"{entry['id']}:{part}", got["refuse"]["hint"])
        parents = {p["key"]: p.get("parent") for p in entry["resolved"]["parts"]}
        nodes = {n["id"]: n for n in (entry["stored"].get("network") or {}).get("nodes") or []}
        for key in got:
            seen = 0
            while key and key not in nodes and seen < 32:
                key, seen = parents.get(key), seen + 1
            if key in nodes:
                self.light(entry, [key])
                return nodes[key].get("label") or key
        raise Refused("bad-target", part, f"{part} is no class of {entry['id']}; name a class, as {next(iter(nodes), '')}")

    def pin(self, entry):
        """The map is pinned once it shows whole (engine.map); the whole-system map from its first group, so it grows in place."""
        if self.is_map(entry) and (self.MAPS[entry["id"]] == "system" or entry["shown"] >= len(entry["plan"])):
            entry["pinned"] = True

    def grow(self, entry, upto):
        """A pinned map grown through a group (all: whole); never shrunk (engine.map)."""
        if upto is None:
            return
        want = len(entry["plan"]) if upto == "all" else self.through_group(entry, upto)
        entry["shown"] = max(entry["shown"], want)

    def light_tied(self, entry):
        """A figure whose parts are boxes of the map (of: diagram) lights those shown on the pinned map (engine.map); nothing the
        report tells."""
        stored = entry["stored"]
        tied = [n["id"] for n in ((stored.get("network") or {}).get("nodes") or []) + ((stored.get("sequence") or {}).get("actors") or [])
                if n.get("of") == "diagram"]
        for m in self.on:
            if m is not entry and m.get("pinned") and self.MAPS.get(m["id"]) == "system":
                shown = {k for st in m["plan"][:m["shown"]] for k in st["keys"]}
                keys = [k for k in tied if k in shown]
                if keys:
                    m["lit"] = keys

    def light(self, entry, keys):
        """What is lit on the whole map; nothing the report tells (engine.map)."""
        entry["lit"] = list(keys or [])
        entry["gone"] = False
        self.focus = entry["id"]
        self.effect("shown", entry["id"])

    def do_show(self, cue, args):
        return self.unplaced(self.show_one)(cue, args)

    def do_add(self, cue, args):
        return self.unplaced(self.add_one)(cue, args)

    def show_one(self, cue, args):
        fid = args["figure"]
        entry = self.get(fid)
        new = entry is None
        if entry is None:
            if fid not in self.menu and fid not in self.made:
                have = ", ".join(sorted(self.menu)) or "nothing"
                raise Refused("bad-target", fid, f"no figure is named {fid}; the menu has {have}")
            stored, got = self.made[fid] if fid in self.made else (self.menu[fid], self.cache[fid])   # one made earlier, then the menu
            if "refuse" in got:
                raise Refused(got["refuse"]["code"], got["refuse"]["at"], got["refuse"]["hint"])
            entry = self.place(fid, stored, got, 0)
        plan = entry["plan"]
        upto = args.get("upto")
        groups = [g["id"] for g in entry["resolved"]["groups"]]
        stages = self.class_groups(entry)
        if stages is not None and upto not in (None, "all"):   # a class map shows a stage's change (engine.classMap)
            if upto not in stages:
                raise Refused("bad-target", f"{fid}:{upto}", f"{fid} has no group {upto}; it has {', '.join(stages) or 'none'}")
            self.light(entry, [])
            return f"lit {fid}:{upto} on the whole map"
        if entry.get("pinned"):   # the whole map lights a group shown again, and never shows less (engine.map)
            if upto not in (None, "all") and upto not in groups:
                raise Refused("bad-target", f"{fid}:{upto}", f"{fid} has no group {upto}; its groups are {', '.join(groups)}")
            lit = upto not in (None, "all")
            self.grow(entry, upto)
            self.light(entry, [k for st in plan if st["group"] == upto for k in st["keys"]] if lit else [])
            return f"lit {fid}:{upto} on the whole map" if lit else f"showed {fid}"
        if upto is None:   # its first group (cues.json show), whole even when it comes part by part
            want = self.through_group(entry, groups[0]) if groups else len(plan)
        elif upto == "all":
            want = len(plan)
        else:
            if upto not in groups:
                self.past_examples(entry, upto, f"{fid}:{upto}")
                raise Refused("bad-target", f"{fid}:{upto}", f"{fid} has no group {upto}; its groups are {', '.join(groups)}")
            want = self.through_group(entry, upto)
        entry["shown"] = max(entry["shown"], min(want, len(plan)))
        entry["gone"] = False   # the engine draws it again
        if entry.get("note"):
            entry["touched"] = self.heard + 1
        self.pin(entry)
        self.focus = fid
        self.effect("made" if new else "shown", fid)
        self.light_tied(entry)
        return f"showed {fid}"

    def past_examples(self, entry, want, at):
        """In an interview, a group after a figure's example groups (want, or any when want is None) is refused with no-right:
        the figure's resolution holds only its examples (figure.json reveal.role)."""
        held = held_back(entry["stored"], entry["resolved"], self.room)
        if held and (want is None or want in held):
            raise Refused("no-right", at, f"an interview shows only the example groups of {entry['id']}, and {', '.join(held)} come after them")

    @staticmethod
    def through_group(entry, gid):
        groups = [g["id"] for g in entry["resolved"]["groups"]]
        upto = groups.index(gid)
        return max([i + 1 for i, s in enumerate(entry["plan"]) if groups.index(s["group"]) <= upto] or [0])

    def add_one(self, cue, args):
        fid = args.get("figure") or self.focus
        if fid is None:
            raise Refused("bad-target", None, "no figure is in focus: name one")
        entry = self.get(fid)
        new = entry is None
        if entry is None:
            if fid not in self.menu and fid not in self.made:
                raise Refused("bad-target", fid, f"{fid} is not on the board or the menu")
            stored, got = self.made[fid] if fid in self.made else (self.menu[fid], self.cache[fid])   # one made earlier, then the menu
            if "refuse" in got:
                raise Refused(got["refuse"]["code"], got["refuse"]["at"], got["refuse"]["hint"])
            entry = self.place(fid, stored, got, 0)
        plan = entry["plan"]
        stages = self.class_groups(entry)
        if stages is not None and ("group" in args or "part" in args):   # a stage's change, or a class opened (engine.classMap)
            # add F:ID reads ID as a group (cues.json reading): a class's id that is no stage opens that class.
            classes = {n["id"] for n in (entry["stored"].get("network") or {}).get("nodes") or []}
            opens = args.get("part") or (args["group"] if args["group"] not in stages and args["group"] in classes else None)
            if opens is not None:
                return f"opened {self.class_open(entry, opens)} on the whole map"
            if args["group"] not in stages:
                raise Refused("bad-target", f"{fid}:{args['group']}", f"{fid} has no group {args['group']}; it has {', '.join(stages) or 'none'}")
            self.light(entry, [])
            return f"lit {fid}:{args['group']} on the whole map"
        if entry.get("pinned") and ("group" in args or "part" in args):   # the whole map lights what an add names (engine.map)
            boxes = {n["id"] for n in (entry["stored"].get("network") or {}).get("nodes") or [] if n.get("compartments")}
            groups = [g["id"] for g in entry["resolved"]["groups"]]
            if "group" in args and self.MAPS.get(fid) == "system" and args["group"] in boxes and args["group"] not in groups:
                keys = [args["group"]]   # add diagram:BOX opens that box in place (engine.map)
            elif "group" in args:
                if args["group"] not in groups:
                    raise Refused("bad-target", f"{fid}:{args['group']}", f"{fid} has no group {args['group']}; its groups are {', '.join(groups)}")
                self.grow(entry, args["group"])
                keys = [k for st in plan if st["group"] == args["group"] for k in st["keys"]]
            else:
                keys = addressed(entry["resolved"], args["part"], self.near(entry))
                if "refuse" in keys:
                    raise Refused(keys["refuse"]["code"], f"{fid}:{args['part']}", keys["refuse"]["hint"])
            self.light(entry, keys)
            return f"lit {fid}:{args.get('group') or args['part']} on the whole map"
        if "group" in args:
            groups = [g["id"] for g in entry["resolved"]["groups"]]
            if args["group"] not in groups:
                self.past_examples(entry, args["group"], f"{fid}:{args['group']}")
                raise Refused("bad-target", f"{fid}:{args['group']}", f"{fid} has no group {args['group']}; its groups are {', '.join(groups)}")
            want = self.through_group(entry, args["group"])
            at = f"{fid}:{args['group']}"
        elif "part" in args:
            got = addressed(entry["resolved"], args["part"], self.near(entry))
            if "refuse" in got:
                self.past_examples(entry, None, f"{fid}:{args['part']}")
                raise Refused(got["refuse"]["code"], f"{fid}:{args['part']}", got["refuse"]["hint"])
            steps = [i for i, s in enumerate(plan) if got[0] in s["keys"]]
            want = steps[0] + 1 if steps else 0
            at = f"{fid}:{args['part']}"
        else:
            want, at = entry["shown"] + 1, fid
            if entry["shown"] >= len(plan):
                self.past_examples(entry, None, fid)
        if (want <= entry["shown"] or entry["shown"] >= len(plan)) and not new and self.room == "lesson":
            entry["gone"] = False   # in a lesson an add of what is up already is done: nothing changes (engine.showAdd)
            self.focus = fid
            self.effect("shown", fid)
            return f"{at} is up already"
        if want <= entry["shown"] or entry["shown"] >= len(plan):
            raise Refused("bad-target", at, "nothing left to add")
        entry["shown"] = min(want, len(plan))
        entry["gone"] = False
        self.pin(entry)
        self.focus = fid
        self.effect("made" if new else "shown", fid)
        return f"added to {fid}"

    def on_view(self, entry, keys, address, every):
        """The keys of an address that are on view (figure.json address.shown): a mark's must all be, a point's at least one.
        Else bad-target, with the group that shows the first key off view."""
        shown = self.shown_keys(entry)
        on = [k for k in keys if k in shown or k.endswith(("@before", "@after"))]
        off = [k for k in keys if k not in on]
        if off and (every or not on):
            step = next((s for s in entry["plan"] if off[0] in s["keys"]), None)
            group = next((g for g in entry["resolved"]["groups"] if step and g["id"] == step["group"]), None)
            shows = f"; add {entry['id']}:{group['id']}{' (' + group['label'] + ')' if group.get('label') else ''} shows it" if group else ""
            raise Refused("bad-target", address, f"{address} is not shown yet{shows}", (entry["id"], group["id"]) if group else None)
        return on

    def do_point(self, cue, args):
        hits = [self.target(a, point=True) for a in args["where"]]
        hits = [(e, keys if e == "learner" else self.on_view(e, keys, a, False)) for (e, keys), a in zip(hits, args["where"])]
        for (e, keys), a in zip(hits, args["where"]):
            if e != "learner":
                self.touch(e, keys, a)
                if e.get("pinned"):   # a point at the whole map lights what it points at (engine.map)
                    e["lit"] = list(keys)
        self.laser = [(e["id"] if e != "learner" else "learner", k) for e, keys in hits for k in keys]
        return "pointed"

    def made_figure(self, cue, args=None):
        """A figure a cue makes, in focus. Made again from other data it takes off the cue marks on it (address.replace); the
        question's own example is kept beside another example and taken back when it is made again (engine.example)."""
        named = (cue.get("args") or {}).get("named")
        taken = self.taken_by(named) if named else None
        if taken:
            raise Refused("bad-target", "named", f"{named} is taken by {taken}: name your figure otherwise")
        run_name = self.run_variable(cue)
        if run_name:
            return self.see_run(cue, run_name)
        fig = made(cue, self.session)
        if "refuse" in fig:
            raise Refused(fig["refuse"]["code"], fig["refuse"]["at"], fig["refuse"]["hint"])
        if cue["verb"] == "note" and not (cue.get("args") or {}).get("named") and self.room in ff.CUES["rights"]["takes"].get("column", []):
            return self.column_note(fig)
        # A note sent with no named, in a room that takes piles, piles up (formats/figure.json engine.notes): the note on the board with
        # the same lines and no named is that note sent again; else note, or note-2 and on, the first free.
        loose = cue["verb"] == "note" and not (cue.get("args") or {}).get("named") and self.room in ff.CUES["rights"]["takes"]["piles"]
        if loose:
            same = next((e for e in self.on if e.get("note") and e.get("loose") and e["stored"].get("data") == fig.get("data")), None)
            fig = dict(fig, id=same["id"] if same else fig["id"] if self.get(fig["id"]) is None and not self.taken_by(fig["id"]) else self.free_id(fig["id"], 2))
        got = resolve(fig, self.session)
        if "refuse" in got:
            raise Refused(got["refuse"]["code"], got["refuse"]["at"], got["refuse"]["hint"])
        fid, said = fig["id"], []
        # A note belongs to the figure in focus when it is sent and leaves the focus there (engine.note).
        owner = self.focus if cue["verb"] == "note" and self.focus not in (None, fid) and self.get(self.focus) else None
        cue_args = cue.get("args") or {}
        sets = cue_args.get("sets") or []
        name = cue_args.get("name") if cue["verb"] == "see" and cue_args.get("scope") in (None, "in") else sets[0]["name"] if cue["verb"] == "put" and len(sets) == 1 else None
        if cue["verb"] == "put" and cue_args.get("named"):   # a put named its own id stands beside any figure of its name
            name = None
        kind = example_kind(cue["verb"], name, (fig.get("data") or {}).get("given") or {}, self.session.get("facts") or {})
        keep_both = {}
        if cue["verb"] in ("see", "put") and not cue_args.get("named") and not self.fixing and self.get(fid) is not None:
            # the cue that would keep both figures, should this one replace one: tried now, before the cue (refusal.fixes keep)
            named_ = self.free_id(fid, 2)
            text = f"{cue['text']} named {named_}"
            board = self.copy()
            board.fixing = True
            if board.run_cue({"verb": cue["verb"], "text": text, "args": dict(cue_args, named=named_)})["ok"]:
                keep_both = {"fix": {"cue": text, "sure": False}}
        old, kept = self.get(fid), kept_id(fid)
        # Another example with nothing on the board holding the question's example of that name (cleared, or never shown):
        # the question's example goes up again first, as see draws it, under the kept id, and the new one stands beside it.
        if kind == "other" and (old is None or old.get("example") != "own") and self.get(kept) is None:
            own = made({"verb": "see", "args": {"name": name, "scope": "in", **({"view": cue_args["view"]} if cue_args.get("view") is not None else {})}}, self.session)
            own_got = resolve(own, self.session) if "refuse" not in own else {"refuse": own["refuse"]}
            if "refuse" not in own_got:
                back = self.place(kept, own, own_got, 0, keep=True)
                self.made[kept] = (own, own_got)
                back["example"], back["name"] = "own", name
                back["shown"] = len(back["plan"])
                said.append(f"the question's example is back as {kept}")
                self.effect("made", kept, reason="example")
        if kind == "other" and old is not None and old.get("example") == "own":
            if self.get(kept):
                self.on.remove(self.get(kept))
                self.effect("took-off", kept, reason="example")
            self.rename(fid, kept)
            self.effect("renamed", kept, id=fid, reason="example")
            said.append(f"the question's example stays as {kept}")
        elif kind == "own" and self.get(kept) is not None and (old is None or old.get("example") != "own"):
            if old is not None:
                self.on.remove(old)
                if self.focus == fid:
                    self.focus = None
                self.effect("took-off", fid, reason="example")
                said.append(f"took off {fid}, the other example")
            self.rename(kept, fid)
            self.effect("renamed", fid, id=kept, reason="example")
        old = self.get(fid)
        if loose and old is None:   # at most marks.notes notes with no named stand: one more takes off the oldest (engine.notes)
            notes = [e for e in self.on if e.get("note") and e.get("loose")]
            if len(notes) >= RULES["marks"]["notes"]:
                self.on.remove(notes[0])
                if self.focus == notes[0]["id"]:
                    self.focus = None
                self.effect("took-off", notes[0]["id"], reason="most")
                said.append(f"took off {notes[0]['id']}, the oldest note")
        keep = old is None or old["stored"] == fig
        off = [] if keep else [m["id"] for m in old["marks"] if not m.get("own")]
        if cue["verb"] == "note" and old is not None and old.get("note") and old.get("owner") != owner:
            self.effect("moved", fid)   # a note sent again with another figure in focus moves under that one
        parts = 0 if keep else self.value_count(old)
        self.made[fid] = (fig, got)
        entry = self.place(fid, fig, got, 0, keep=keep)
        entry["example"], entry["name"] = kind, name
        # A put written part by part goes up showing its first part (formats/figure.json reveal.made).
        entry["shown"] = min(1, len(entry["plan"])) if cue_args.get("parts") else len(entry["plan"])
        if cue["verb"] == "note":
            entry["note"], entry["owner"], entry["touched"], entry["loose"] = True, owner, self.heard + 1, loose
        if owner is None:
            self.focus = fid
        if old is None:
            self.effect("made", fid)
        elif keep:
            self.effect("shown", fid)
        else:   # replaced under its id, with the cue that would have kept both (figure.json refusal.fixes keep)
            self.effect("replaced", fid, parts=parts, **keep_both)
        for mid in off:
            self.effect("took-off", fid, id=mid, reason="data-changed")
        if off:
            said.append(f"took off {', '.join(off)}: its data changed")
        return f"drew {fid}" + "".join(f"; {x}" for x in said)

    def run_variable(self, cue):
        """The variable of the run a see names (cues.json reading.data): run.name, or a bare name that is no argument of the
        test in view while a run is on the board. None otherwise."""
        if cue["verb"] != "see" or self.run is None:
            return None
        args = cue["args"]
        if args.get("scope") == "run":
            return args.get("name")
        example = (self.session.get("facts") or {}).get("example") or {}
        if args.get("scope") is None and args.get("name") and args["name"] not in (example.get("args") or {}):
            return args["name"]
        return None

    def taken_by(self, fid):
        """Who holds an id a cue's named may not take (formats/cues.json reading.named), or None: a figure on the menu, the
        question's example or its kept copy on the board, the run view on the board or one of its figures."""
        if fid in self.menu:
            return "a figure on the menu"
        if any(e["id"] == fid and e.get("example") == "own" for e in self.on):
            return "the question's example"
        view = self.get(self.run["id"]) if self.run else None
        if view is not None and (view["id"] == fid or any(f.get("id") == fid for f in view["stored"].get("figures") or [])):
            return "the run on the board"
        return None

    def see_run(self, cue, name):
        """see run.name with a run on the board (steps.view see): the variable drawn as the run view draws a collection, or
        as an item of the variables card when it holds no list, set, map or object, under the id see gives it; it steps with
        the run."""
        import run_reading as rr
        held, made_ = self.run["run"], self.run["made"]
        w = made_["walked"]
        if not w.holds(name):
            raise Refused("unbound-name", "name", f"no step of the run has a variable named {name}")
        fid = cue["args"].get("named") or figure_id(name)
        if rr.held_objects(w, name):
            form, body, _ = rr.collection_body(w, name, fid)
        else:
            form, body = "card", {"items": [{"key": name, "value": "{{run." + name + "}}"}]}
        fig = {"format": 1, "id": fid, "form": form, "made": "code", "title": name,
               "data": {"test": held["test"], "run": {"solution": held["solution"], **held["walk"]}}, form: body}
        seen = self.seen_session()
        states = run_states(fig, seen, held)
        state = states[min(self.run["step"], len(states) - 1)]
        got = resolve(fig, seen, state)
        if "refuse" in got:
            raise Refused(got["refuse"]["code"], got["refuse"]["at"], got["refuse"]["hint"])
        old = self.get(fid)
        same = old is not None and old["stored"] == fig
        parts = self.value_count(old) if old is not None and not same else 0
        entry = self.place(fid, fig, got, 0, keep=same)
        entry["shown"], entry["state"], entry["bound"] = len(entry["plan"]), state, True
        self.focus = fid
        self.effect("made" if old is None else "shown" if same else "replaced", fid, **({"parts": parts} if old is not None and not same else {}))
        return f"drew {fid}"

    def rename(self, old, new):
        """A figure on the board takes another id, where it stands, with its marks (engine.example)."""
        entry = self.get(old)
        entry["id"] = new
        if old in self.made:
            self.made[new] = self.made[old]
        for other in self.on:
            for m in other["marks"]:
                if m.get("toFigure") == old:
                    m["toFigure"] = new
        if self.focus == old:
            self.focus = new

    do_see = do_put = do_note = do_picture = made_figure

    def column_note(self, fig):
        """A note with no named in a lesson (figure.json engine.column): its lines at the foot of the notes column, under the
        heading the cue call brought; a new heading starts a group, and the column's last lines sent again are that note. No figure,
        no focus, no effect."""
        given = fig["data"]["given"]
        lines = ["\n".join(given.get("lines") or [given["words"]])]   # a note of several lines is one line of the column
        title = self.heading.strip() if isinstance(self.heading, str) and self.heading.strip() else None
        # A line the step's group holds already, or the line just before, is that note again, case, spacing and closing marks aside.
        same = lambda a: re.sub(r"[\s.,;:!?…]+$", "", re.sub(r"\s+", " ", a.lower())).strip()   # noqa: E731
        before = [line for g in self.column for line in g["lines"]][-1:]
        if (self.column and self.column[-1]["title"] == title and any(same(l) == same(lines[0]) for l in self.column[-1]["lines"])
                or before and same(before[0]) == same(lines[0])):
            return "the notes hold this line already"
        if not self.column or self.column[-1]["title"] != title:
            self.column.append({"title": title, "lines": []})
        group = self.column[-1]
        group["lines"].extend(lines)
        return f"wrote {'a line' if len(lines) == 1 else f'{len(lines)} lines'} in the notes" + (f" under {title}" if title else "")

    def do_unmark(self, cue, args):
        fid = args.get("figure") or self.focus
        entry = self.get(fid) if fid else None
        if entry is None:
            raise Refused("bad-target", fid, f"{fid} is not on the board" if fid else "no figure is in focus: name one")
        if "mark" in args:
            if not any(m["id"] == args["mark"] and not m.get("own") for m in entry["marks"]):
                raise Refused("bad-target", f"{fid}:{args['mark']}", f"{fid} has no mark {args['mark']} set in this session")
            entry["marks"] = [m for m in entry["marks"] if m.get("own") or m["id"] != args["mark"]]
            self.effect("unmarked", fid, id=args["mark"])
        else:
            for m in entry["marks"]:
                if not m.get("own"):
                    self.effect("unmarked", fid, id=m["id"])
            entry["marks"] = [m for m in entry["marks"] if m.get("own")]
        return f"unmarked {fid}"

    def do_clear(self, cue, args):
        if "figure" in args:
            entry = self.get(args["figure"])
            if entry is None:
                raise Refused("bad-target", args["figure"], f"{args['figure']} is not on the board")
            self.on.remove(entry)
            if self.focus == entry["id"]:
                self.focus = None
            self.effect("cleared", entry["id"])
            if self.run and entry["id"] == self.run["id"]:   # a clear of the run view takes the run off (engine.run)
                self.run = None
                gone = [e for e in self.on if e.get("bound")]   # with what see drew of it (steps.view see)
                for e in gone:
                    self.on.remove(e)
                    if self.focus == e["id"]:
                        self.focus = None
                    self.effect("took-off", e["id"], reason="run")
                if gone:
                    return f"cleared {entry['id']}; took off {', '.join(e['id'] for e in gone)}"
            return f"cleared {entry['id']}"
        kept = [e for e in self.on if e.get("pinned")]   # a bare clear keeps a lesson's whole map (engine.map)
        for e in self.on:
            if not e.get("pinned"):
                self.effect("cleared", e["id"])
        self.on, self.run = kept, None
        if self.focus not in [e["id"] for e in kept]:
            self.focus = None
        return "cleared the board"

    def do_mark(self, cue, args):
        kind = cue["verb"]
        words = args.get("words")
        limit = words_limit(kind)
        if words is not None and limit is not None and len(words) > limit:
            raise Refused("too-long", None, f"a {kind} holds at most {limit} characters")
        ends = [args["where"]] if isinstance(args.get("where"), str) else list(args.get("where") or [args["from"]])
        hits = [self.target(a, kind=kind) for a in ends]
        entry = hits[0][0]
        if entry == "learner" or any(h[0] is not entry for h in hits):
            raise Refused("bad-mark", ends[0], "a mark's targets are on one figure")
        for (_, keys), address in zip(hits, ends):
            self.on_view(entry, keys, address, True)
        to = None
        if "to" in args:
            other, to_keys = self.target(args["to"])
            # An arrow may join two figures on the board, routed between them by the board (figure.json marks.arrow); any
            # other mark is placed on one laid figure, so its two ends are on one.
            if other == "learner" or (other is not entry and kind != "arrow"):
                raise Refused("bad-mark", args["to"], f"a {kind}'s two ends are on one figure; an arrow may join two figures on the board")
            self.on_view(other, to_keys, args["to"], True)
            to = (other["id"], to_keys)
        stored = {m["id"] for m in entry["marks"] if m.get("own")}
        if args.get("named") in stored:   # marks.about: a cue never replaces a mark written with its figure
            raise Refused("bad-mark", ends[0], f"{args['named']} is a mark {entry['id']} was drawn with, and a cue never replaces it: name yours otherwise")
        mid = args.get("named") or mark_words_id(kind, words, args.get("tone"))
        if mid in stored:   # a default id that is a stored mark's takes -2, then -3, the first no stored mark has
            n = 2           # (ruling: a cue mark that took it before is the same mark set again, and is replaced)
            while f"{mid}-{n}" in stored:
                n += 1
            mid = f"{mid}-{n}"
        if mid is None:
            n = self.counter.get((entry["id"], kind), 0) + 1
            taken = {m["id"] for m in entry["marks"]}
            while f"{kind}-{n}" in taken:
                n += 1
            self.counter[(entry["id"], kind)] = n
            mid = f"{kind}-{n}"
        for (_, keys), address in zip(hits, ends):
            self.touch(entry, keys, address)
        if to and to[0] == entry["id"]:
            self.touch(entry, to[1], args["to"])
        live = lambda a: re.sub(r"@([A-Za-z_]\w*)", r"{{run.\1}}", a)   # stored as {{run.name}}: it follows the run
        mark = {"id": mid, "kind": kind, "at": [live(a) for a in ends], "targets": [k for _, k in hits], "hidden": False, "own": False,
                "touched": self.heard + 1}
        if to:
            mark["toFigure"], mark["to"], mark["toAt"] = to[0], to[1], live(args["to"])
        if words is not None:
            mark["words"] = words
        if kind == "highlight":
            mark["tone"] = args.get("tone", "accent")
        again = any(m["id"] == mid and not m.get("own") for m in entry["marks"])
        entry["marks"] = [m for m in entry["marks"] if m["id"] != mid or m.get("own")] + [mark]
        gone = []
        mine =[m for m in entry["marks"] if not m.get("own") and m["kind"] == kind]
        while len(mine) > keeps(kind):
            old = mine.pop(0)
            entry["marks"].remove(old)
            gone.append((old["id"], "keeps"))
        most = ff.LIMITS["marks"][LIMIT_ROOM.get(self.room, "lesson")]
        while len(entry["marks"]) > most:
            oldest = next((m for m in entry["marks"] if not m.get("own")), None)
            if oldest is None:
                break
            entry["marks"].remove(oldest)
            gone.append((oldest["id"], "most"))
        self.effect("moved" if again else "marked", entry["id"], id=mid)
        for gid, why in gone:
            if gid != mid:
                self.effect("took-off", entry["id"], id=gid, reason=why)
        self.focus = entry["id"]
        return f"set {kind} {mid} on {entry['id']}"

    # --- the report

    def report(self):
        figures = []
        for entry in self.on:
            stored = entry["stored"]
            fig = entry["resolved"]["figure"]
            form = fig.get("form", "scene")
            body = stored.get(form) if isinstance(stored.get(form), dict) else {}
            line = {"id": entry["id"], "form": form}
            if body.get("style"):
                line["style"] = body["style"]
            line["title"] = fig.get("title") or fig.get("caption") or entry["id"]
            line["made"] = stored.get("made", "code")
            if "figures" in fig:   # a scene's figures, which an address may name before its colon (cues.json reading.shown)
                line["members"] = [m["id"] for m in fig["figures"]]
            if fig.get("illustration"):
                line["illustration"] = True
            if entry["gone"]:
                line["gone"] = True
            groups = []
            for g in entry["resolved"]["groups"]:
                steps = [i for i, s in enumerate(entry["plan"]) if s["group"] == g["id"]]
                shown = sum(1 for i in steps if i < entry["shown"])
                groups.append({"id": g["id"], **({"label": g["label"]} if "label" in g else {}), "shown": shown > 0, "parts": len(steps),
                               "partsShown": shown})
            keys = self.shown_keys(entry)
            line.update(values_of(entry["resolved"], keys))   # the values on view in short (sheet.json report.valuesOf)
            line["groups"] = groups
            # A stored mark with reveal appears with that group (figure.json marks), matched to its resolved mark by order when
            # it has no id of its own. A mark is hidden while any key it is drawn at, or its far end, is not shown.
            written = stored.get("marks", [])
            reveal = {m.get("id"): m.get("reveal") for m in written if m.get("reveal")}
            if len(written) == len(entry["resolved"].get("marks", [])):
                reveal |= {r["id"]: m["reveal"] for r, m in zip(entry["resolved"]["marks"], written) if m.get("reveal")}
            slot = ("@before", "@after")
            marks = []
            for m in entry["marks"]:
                ends = [k for t in m["targets"] for k in t] + ([] if m.get("toFigure", entry["id"]) != entry["id"] else list(m.get("to") or []))
                hidden = m["hidden"] or m.get("hidden_by_replace", False) or any(k not in keys for k in ends if not k.endswith(slot))
                if m.get("toFigure", entry["id"]) != entry["id"]:   # an arrow to another figure: hidden while its far end is not shown
                    far = self.get(m["toFigure"])
                    hidden = hidden or far is None or any(k not in self.shown_keys(far) for k in m.get("to") or [] if not k.endswith(slot))
                if m.get("own") and m["id"] in reveal and not self.group_shown(entry, reveal[m["id"]]):
                    hidden = True
                item = {"id": m["id"], "kind": m["kind"], "at": list(m["at"])}
                if not m.get("own") and m.get("toAt") is not None:
                    item["to"] = m["toAt"]
                if m.get("words") is not None:
                    item["words"] = m["words"]
                if m.get("tone"):
                    item["tone"] = m["tone"]
                item["hidden"] = bool(hidden)
                marks.append(item)
            line["marks"] = marks
            figures.append(line)
        report = {"through": self.through, "focus": self.focus}
        if self.aged:
            report["aged"] = [dict(a) for a in self.aged]
        report["figures"] = figures
        report["text"] = report_text(report)
        if self.run is not None:
            import run_reading as rr
            report["run"] = rr.report_run(self.run, self.session.get("facts") or {}, self.room)
        return report


# ---------------------------------------------------------------------------------------------------------------------------
# The report's text (formats/sheet.json report).

def say(key, **slots):
    words = SHEET["report"][key]
    return SLOT.sub(lambda m: str(slots[m.group(1)]) if m.group(1) in slots else m.group(0), words)


def values_of(resolved, shown=None):
    """A figure's values on view in short (sheet.json report.valuesOf): {values, count}, or {} with none. shown None is every part."""
    words = SHEET["report"]["valuesOf"]
    text, count, last = "", 0, None
    for part in resolved["parts"]:
        template = words["of"].get(part["kind"])
        if template is None or (shown is not None and part["key"] not in shown):
            continue
        value = resolved["figure"]
        for step in part["path"].split("/")[1:]:
            if isinstance(value, list):
                value = value[int(step)] if step.isdigit() and int(step) < len(value) else None
            elif isinstance(value, dict):
                value = value.get(step)
            else:
                value = None
        fields = {"text": value} if isinstance(value, str) else value if isinstance(value, dict) else None
        if fields is None:
            continue
        slots = SLOT.findall(template)
        if any(not isinstance(fields.get(n), str) or fields.get(n) == "" for n in slots):
            continue
        written = SLOT.sub(lambda m: fields[m.group(1)], template)
        if last is not None:
            holder = lambda path: path[:path.rfind("/")]
            text += words["rows"] if holder(last["path"]) != holder(part["path"]) else words["close"][part["kind"]] if part["kind"] in words["close"] and last["kind"] == part["kind"] else words["apart"]
        text += written
        count += 1
        last = part
    if not count:
        return {}
    return {"values": text if len(text) <= words["most"] else text[:words["most"] - 1] + "…", "count": count}


def mark_text(m):
    """One mark of a figure's line: its id, where it is, its words; hidden around it (sheet.json report.build.line)."""
    where = {"id": m["id"], "at": SHEET["report"]["atJoin"].join(m["at"])}
    out = say("markTo", **where, to=m["to"]) if "to" in m else say("mark", **where)
    if m.get("words") is not None:
        out += say("markWords", words=m["words"])
    return say("hidden", mark=out) if m["hidden"] else out


def figure_line(f):
    """One figure's line (sheet.json report.build.line)."""
    if f.get("gone"):
        return say("gone", id=f["id"])
    line = say("styled", id=f["id"], form=f["form"], style=f["style"], title=f["title"]) if f.get("style") else say("figure", id=f["id"], form=f["form"], title=f["title"])
    if f.get("illustration"):
        line += say("illustration")
    join = SHEET["report"]["join"]
    each = {g["id"]: g for g in f["groups"]}
    shown = []
    for g in f["groups"]:
        if not g["shown"]:
            continue
        partial = g["partsShown"] < g["parts"] and g["parts"] > 1
        shown.append(say("partly", group=g["id"], shown=g["partsShown"], parts=g["parts"]) if partial else g["id"])
    if shown:
        line += say("shown", groups=join.join(shown))
    left = next((g["id"] for g in f["groups"] if g["partsShown"] < g["parts"]), None)
    line += say("next", group=left) if left else say("all")
    if "values" in f:
        line += say("values", values=f["values"])
    if f["marks"]:
        line += say("marks", marks=join.join(mark_text(m) for m in f["marks"]))
    return line


def report_text(report):
    """Report.text (sheet.json report): at most `most` code points, figure lines made short oldest first, then dropped."""
    figures = report["figures"]
    if not figures:
        return say("empty")
    most = SHEET["report"]["most"]
    head = [say("head")] + ([say("focus", id=report["focus"])] if report.get("focus") else [])
    if report.get("aged"):
        marks = SHEET["report"]["join"].join(say("agedMark", id=a["id"], figure=a["figure"]) for a in report["aged"])
        head.append(say("aged", replies=RULES["marks"]["ages"], marks=marks))
    lines = [figure_line(f) for f in figures]
    short = [say("short", id=f["id"], form=f["form"], count=f.get("count", 0), marks=len(f["marks"])) for f in figures]
    text = lambda body, dropped=0: "\n".join(head + ([say("dropped", count=dropped)] if dropped else []) + body)
    if report.get("aged") and len(text(lines)) > most:   # the aged list folds to its count first, so figure lines stay
        head[-1] = say("agedCount", replies=RULES["marks"]["ages"], count=len(report["aged"]))
    body = list(lines)
    i = 0
    while len(text(body)) > most and i < len(body):
        body[i] = short[i]
        i += 1
    dropped = 0
    while len(text(body, dropped)) > most and body:
        body.pop(0)
        dropped += 1
    out = text(body, dropped)
    return out if len(out) <= most else out[:most - 1] + "…"
