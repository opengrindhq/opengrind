"""The reference's reading of a run on the board: the run view a run cue puts up (formats/figure.json
steps.view), the words a run's values are written in (steps.words) and the board's run line (formats/sheet.json report.run).

figure_format.py replays a trace and chooses how a solution is stepped (choose_steps); figure_reading.py reads a figure at a
step of a run and holds the board. This module makes what code makes by rule from a stored run (formats/board.schema.json
run): it reads the trace, the question's parameters and their types, never the solution's code. jobs/verify/conformance.py
writes what it says as cases for the page's engine and the app. A ruling taken here where the prose is silent is written in
the docstring of the function that takes it.
"""
import copy
import json
import re

import figure_format as ff
import figure_reading as fr

RULES, SHEET = ff.RULES, fr.SHEET
WORDS = SHEET["report"]["run"]
MISSING = object()


# ---------------------------------------------------------------------------------------------------------------------------
# What a trace holds, frame by frame.

class Walked:
    """A stored run replayed: its steps, the state after each frame, the function each frame runs in, and the frames of each
    step. F is the function the run follows, T the one the test calls."""

    def __init__(self, run):
        self.run, self.trace, self.walk = run, run["trace"], dict(run["walk"])
        self.walk_run = {"solution": run["solution"], **self.walk}
        self.steps = ff.replay(self.trace, self.walk_run)
        self.ranges = ff.step_frames(self.trace, self.walk_run)
        self.where = ff.runs_in(self.trace)
        self.test = {"args": run.get("args", {}), "expected": run.get("expected")}
        state = {"stack": [], "heap": {}, "calls": [], "leaving": 0, "written": set(), "wrote": set(), "read": set()}
        self.after = []
        for frame in self.trace["frames"]:
            ff.apply_frame(state, frame)
            self.after.append(copy.deepcopy(state))
        calls = ff.entered(self.trace)
        # A class run stepped by the calls the test makes (steps.view object): the object those calls are made on, by name.
        self.object_run = ff.class_run(self.trace) and not self.walk.get("fn")
        self.R = self.find_object() if self.object_run else None
        self.T = next(iter(calls), None)
        self.F = self.walk.get("fn") or self.T
        self.last = len(self.steps) - 1
        self.elements = self.read_elements()
        roles = self.trace.get("roles") or {}
        mine = [roles.get(self.F) or {}] + ([roles.get(self.T) or {}] if self.T != self.F else [])
        self.index, self.cell, self.positions = {}, [], {}
        for r in mine:
            for v, lists in (r.get("index") or {}).items():
                self.index.setdefault(v, [])
                self.index[v] += [l for l in lists if l not in self.index[v]]
            self.cell += [c for c in r.get("cell") or [] if c not in self.cell]
            for s, lists in (r.get("positions") or {}).items():
                self.positions.setdefault(s, [])
                self.positions[s] += [l for l in lists if l not in self.positions[s]]

    def read_elements(self):
        """steps.view marks: each variable a for loop sets to an item, with the lists it walked: at every pass so far the item the
        pass names of a list or text that the loop head read. A variable seen in two passes or more is kept."""
        found = {}
        for i, frame in enumerate(self.trace["frames"]):
            if "loop" not in frame or not self.own(i):
                continue
            state, k = self.after[i], frame["loop"]
            for name, value in frame.get("set", {}).items():
                if ff.place_parts(name)[0] is not None or is_pointer(value):
                    continue
                walked = []
                for read in frame.get("read", []):
                    held = next((scope["names"][read] for scope in reversed(state["stack"]) if read in scope["names"]), MISSING)
                    if held is MISSING:
                        continue
                    if is_pointer(held):
                        obj = state["heap"].get(held["$"])
                        items = obj["items"] if obj and obj["kind"] == "list" else None
                    else:
                        items = list(held) if isinstance(held, str) else None
                    if items is not None and k < len(items) and items[k] == value and isinstance(items[k], bool) == isinstance(value, bool):
                        walked.append(read)
                so = found.get(name)
                found[name] = {"lists": [l for l in so["lists"] if l in walked] if so else walked, "of": frame.get("of", 0), "passes": (so["passes"] if so else 0) + 1}
        return {name: e for name, e in found.items() if e["lists"] and e["passes"] >= 2}

    def find_object(self):
        """steps.view object R: the name of the first argument of the first call the test makes whose first argument holds an
        object; None when no call has one."""
        for i, frame in enumerate(self.trace["frames"]):
            args = frame.get("enter", {}).get("args", [])
            if "enter" in frame and len(self.after[i]["stack"]) == 1 and args and kind_of(self.after[i], args[0][1]) == "object":
                return args[0][0]
        return None

    def bottom(self, i):
        """Whether frame i runs in a call the test makes."""
        return len(self.after[i]["stack"]) == 1

    def object_in(self, state):
        """The id of the object R holds in the call the test makes that is on the stack, or None."""
        if not state["stack"] or self.R is None:
            return None
        value = state["stack"][0]["names"].get(self.R)
        return value["$"] if kind_of(state, value) == "object" else None

    def field_in(self, state, field):
        """What a field of R holds in a state, or MISSING."""
        o = self.object_in(state)
        return MISSING if o is None else state["heap"][o]["fields"].get(field, MISSING)

    def at_end(self, k, name):
        """What {{run.name}} reads at the end of step k, as a trace value, or MISSING."""
        try:
            return ff.value_at(self.steps[k], "run." + name, self.test)
        except KeyError:
            return MISSING

    def holds(self, name):
        """Whether a variable holds a value at the end of some step (steps.view about)."""
        return any(self.at_end(k, name) is not MISSING for k in range(len(self.steps)))

    def step_of(self, i):
        """The step frame i belongs to."""
        return next(k for k, r in enumerate(self.ranges) if i in r)

    def own(self, i):
        """Whether frame i runs in a call of F or of T."""
        return self.where[i][0] in (self.F, self.T)

    def writes(self, i):
        """The variables frame i sets by name, an entered call's arguments first."""
        frame = self.trace["frames"][i]
        names = [a[0] for a in frame.get("enter", {}).get("args", [])]
        return names + [p for p in frame.get("set", {}) if ff.place_parts(p)[0] is None]

    def reached(self, state, names, fns):
        """The ids of every object reached from these variables of calls of these functions."""
        values = [scope["names"][n] for scope in state["stack"] if scope["fn"] in fns for n in names if n in scope["names"]]
        return reach_values(state, values)

    def touches(self, i, name, fns, how=("set", "del")):
        """Whether frame i sets or removes a place of an object reached from a variable, before or after it ran."""
        before = self.after[i - 1] if i else {"stack": [], "heap": {}}
        inside = self.reached(before, [name], fns) | self.reached(self.after[i], [name], fns)
        frame = self.trace["frames"][i]
        places = (list(frame.get("set", {})) if "set" in how else []) + (frame.get("del", []) if "del" in how else [])
        return any(ff.place_parts(p)[0] in inside for p in places)


def is_pointer(value):
    return isinstance(value, dict) and isinstance(value.get("$"), str) and re.fullmatch(r"o[0-9]+", value["$"]) is not None


def reach_values(state, values):
    seen, queue = set(), list(values)
    while queue:
        value = queue.pop()
        if isinstance(value, dict) and value.get("$") in state["heap"] and value["$"] not in seen:
            seen.add(value["$"])
            obj = state["heap"][value["$"]]
            queue += obj.get("items", []) + [v for _, v in obj.get("entries", [])] + list(obj.get("fields", {}).values())
    return seen


def kind_of(state, value):
    return state["heap"][value["$"]]["kind"] if isinstance(value, dict) and value.get("$") in state["heap"] else None


# ---------------------------------------------------------------------------------------------------------------------------
# The run view (formats/figure.json steps.view).

def scene_id(text):
    """An id cut as a mark's id is (identity.markId)."""
    return ff.mark_id(text)


def step_id(name):
    """A run view mark's id: step- and the name as a figure's id is made from it."""
    return ("step-" + fr.figure_id(name))[:RULES["limits"]["names"]["id"]].rstrip("-")


def variables_of(w):
    """Every variable of F or of T at some frame, in the order a frame first sets it, with each object kind it ever holds."""
    out = {}
    for i, state in enumerate(w.after):
        for scope in state["stack"]:
            if scope["fn"] not in (w.F, w.T):
                continue
            for name, value in scope["names"].items():
                out.setdefault(name, set())
                if kind_of(state, value):
                    out[name].add(kind_of(state, value))
    return out


def first_write(w, name, fns):
    return next((i for i in range(len(w.after)) if w.where[i][0] in fns and name in w.writes(i)), len(w.after))


def held_objects(w, name):
    """The ids of the objects a variable of F or T holds at some frame, in the order first held."""
    out = []
    for state in w.after:
        for scope in state["stack"]:
            if scope["fn"] in (w.F, w.T) and name in scope["names"]:
                v = scope["names"][name]
                if kind_of(state, v) and v["$"] not in out:
                    out.append(v["$"])
    return out


def collection_candidates(w, params):
    """steps.view collections: the variables of F or T that hold, at some frame, a list, a set, a map or an object no argument
    the test passes reaches; a parameter's name left out; ranked."""
    names = []
    for i, state in enumerate(w.after):
        args = list(state["calls"][0]["args"].values()) if state["calls"] else []
        from_args = reach_values(state, args)
        for scope in state["stack"]:
            if scope["fn"] not in (w.F, w.T):
                continue
            for name, value in scope["names"].items():
                if name in params or name in names:
                    continue
                if kind_of(state, value) and value["$"] not in from_args:
                    names.append(name)
    names = [n for n in names if w.holds(n)]
    fns = (w.F, w.T)
    count = {n: sum(1 for i in range(len(w.after)) if w.touches(i, n, fns)) for n in names}
    return sorted(names, key=lambda n: (-count[n], first_write(w, n, fns), n))


def collection_body(w, name, fid, oids=None):
    """How a collection is drawn: the first rule of steps.view collections that fits. Returns (form, body, kind) where kind is
    map, set, linked, tree, card, stack, grid, dim or list. name is a variable, or a path from it (steps.view object) whose
    objects are oids."""
    oids = held_objects(w, name) if oids is None else oids
    first = w.after[-1]["heap"]
    kinds = {first[o]["kind"] for o in oids}
    each = "{{run." + name + "}}"
    if kinds == {"map"}:
        return "row", {"strips": [{"id": fid, "from": fr.with_value(fr.ALIASES["entries"], each)}]}, "map"
    if kinds == {"set"}:
        return "row", {"strips": [{"id": fid, "from": {"each": each}}]}, "set"
    if kinds == {"object"}:
        fields = []
        for state in w.after:
            for o in oids:
                if o in state["heap"]:
                    fields += [f for f in state["heap"][o]["fields"] if f not in fields]
        if {"val", "next"} <= set(fields):
            form, style, _, spec = fr.builder_of("linked<any>", None, each, name)
            return form, fr.body_for(form, style, spec, fid), "linked"
        if {"val", "left", "right"} <= set(fields):
            form, style, _, spec = fr.builder_of("tree<any>", None, each, name)
            return form, fr.body_for(form, style, spec, fid), "tree"
        return "card", {"items": [{"key": f, "value": "{{run." + name + "." + f + "}}"} for f in fields]}, "card"
    spec = {"each": each}
    items_ever = [w.at_end(k, name) for k in range(len(w.steps))]
    held = [(w.steps[k], v) for k, v in enumerate(items_ever) if kind_of(w.steps[k], v) == "list"]
    members = [(st, item) for st, v in held for item in st["heap"][v["$"]]["items"]]
    if members and all(kind_of(st, m) == "object" and "val" in st["heap"][m["$"]]["fields"] for st, m in members):
        spec["label"] = "{{.val}}"
    if kinds == {"list"} and is_stack(w, oids):
        return "row", {"style": "stack", "strips": [{"id": fid, "from": spec}]}, "stack"
    if kinds == {"list"} and held and members and all(is_square(st, v) for st, v in held):
        return "grid", {"style": "matrix", "from": spec}, "grid"
    if kinds == {"list"} and is_filled(w, oids):
        return "row", {"index": True, "strips": [{"id": fid, "from": dict(spec, fill="dim")}]}, "dim"
    return "row", {"index": True, "strips": [{"id": fid, "from": spec}]}, "list"


def is_stack(w, oids):
    """A list changed only at its last position (set at its length or one less, removed at its last position) that loses its
    last item at some step: some frame removes its last position."""
    pops = False
    for i, frame in enumerate(w.trace["frames"]):
        before = w.after[i - 1]["heap"] if i else {}
        for place in frame.get("set", {}):
            o, at = ff.place_parts(place)
            if o in oids:
                n = len(before[o]["items"]) if o in before else len(frame.get("new", {}).get(o, {}).get("items", []))
                if at not in (n, n - 1):
                    return False
        for place in frame.get("del", []):
            o, at = ff.place_parts(place)
            if o in oids:
                n = len(w.after[i]["heap"][o]["items"]) if o in w.after[i]["heap"] else 0
                size = len(before[o]["items"]) if o in before else 0
                if at != n or n != size - 1 and not frame.get("set"):
                    return False
                pops = True
    return pops


def is_square(st, value):
    """A list whose items are all lists of one length."""
    items = st["heap"][value["$"]]["items"]
    lengths = {len(st["heap"][i["$"]]["items"]) if kind_of(st, i) == "list" else -1 for i in items}
    return -1 not in lengths and len(lengths) <= 1


def is_filled(w, oids):
    """A list made with one item or more, all equal, and later set by position."""
    for o in oids:
        made = next((f["new"][o] for f in w.trace["frames"] if o in f.get("new", {})), None)
        items = (made or {}).get("items", [])
        if not items or any(json.dumps(x) != json.dumps(items[0]) for x in items):
            return False
    return any(ff.place_parts(p)[0] in oids for f in w.trace["frames"] for p in f.get("set", {}))


def param_figure(w, p, fid):
    """steps.view params: the figure see makes of a parameter, reading {{run.name}}, or {{in.name}} when a function of the
    trace other than T has a variable of that name."""
    name, type_name = p["name"], p["type"]
    other = any(w.where[i][0] not in (None, w.T) and name in w.writes(i) for i in range(len(w.after)))
    text = "{{" + ("in." if other else "run.") + name + "}}"
    form, style, series, spec = fr.builder_of(type_name, None, text, name)
    return {"id": fid, "form": form, "title": name, form: fr.body_for(form, style, spec, fid, series)}, text


def drawn(p):
    row, _ = fr.row_of(p["type"])
    draw = row.get("draw")
    return draw, row


def plan(run, facts, room="lesson"):
    """The run view's figures before any is dropped, each with what the rule needs to know of it:
    [{figure, name, sort (param, collection, variables, calls), kind}]."""
    w = Walked(run)
    params = facts.get("params") or []
    names = {p["name"] for p in params}
    room_ = fr.LIMIT_ROOM.get(room, "lesson")
    most = ff.LIMITS["scene-figures"][room_]
    taken = set()

    def fid_of(name, wanted=None):
        base = wanted or fr.figure_id(name)
        fid, n = base, 2
        while fid in taken:
            fid, n = f"{base}-{n}"[:RULES["limits"]["names"]["id"]], n + 1
        taken.add(fid)
        return fid

    if w.object_run:
        out = object_figures(w, fid_of, room_)
        kept = out[:most]
        fix_ids(kept)
        add_object_marks(w, kept)
        return w, kept
    out = []
    for p in params:
        draw, row = drawn(p)
        if not draw or draw["form"] == "card" or row.get("stored") == "hidden" or not w.holds(p["name"]):
            continue
        if len([o for o in out if o["sort"] == "param"]) == 2:
            break
        fig, text = param_figure(w, p, fid_of(p["name"], p.get("figure")))
        out.append({"figure": fig, "name": p["name"], "sort": "param", "kind": "param", "reads": text})
    for name in collection_candidates(w, names):
        fid = fid_of(name)
        form, body, kind = collection_body(w, name, fid)
        out.append({"figure": {"id": fid, "form": form, "title": name, form: body}, "name": name, "sort": "collection", "kind": kind})
    variables = card_items(w, params)
    if variables:
        out.append({"figure": {"id": "variables", "form": "card", "title": "variables", "card": {"items": variables}}, "name": None,
                    "sort": "variables", "kind": "card"})
    if w.walk["steps"] == "call":
        calls = [c for c in w.steps[-1]["calls"] if c["fn"] == w.F]
        if len(calls) <= ff.LIMITS["tree-nodes"][room_]:
            out.append({"figure": {"id": "calls", "form": "tree", "title": "calls", "tree": {"style": "general", "from": dict(fr.ALIASES["calls"])}},
                        "name": None, "sort": "calls", "kind": "calls",
                        "marks": [{"id": "step-call", "kind": "highlight", "at": ["$call"], "tone": "accent"}]})
    # Room: params first, then collections, then the card, then the calls; at most scene-figures.
    kept = [o for o in out if o["sort"] == "param"]
    for o in out:
        if o["sort"] != "param" and len(kept) < most:
            kept.append(o)
    fix_ids(kept)
    add_marks(w, kept, names)
    return w, kept


def object_fields(w):
    """Every field the object R holds at the end of some step, in the order first seen."""
    out = []
    for k, st in enumerate(w.steps):
        o = w.at_end(k, w.R)
        if kind_of(st, o) == "object":
            out += [f for f in st["heap"][o["$"]]["fields"] if f not in out]
    return out


def field_first(w, field):
    """The first frame after which R's field holds a value."""
    return next((i for i, st in enumerate(w.after) if w.field_in(st, field) is not MISSING), len(w.after))


def field_touches(w, i, field, how=("set", "del")):
    """Whether frame i sets or removes a place of an object reached from R's field, before or after it ran."""
    before = w.after[i - 1] if i else {"stack": [], "heap": {}}
    inside = set()
    for st in (before, w.after[i]):
        v = w.field_in(st, field)
        if v is not MISSING:
            inside |= reach_values(st, [v])
    frame = w.trace["frames"][i]
    places = (list(frame.get("set", {})) if "set" in how else []) + (frame.get("del", []) if "del" in how else [])
    return any(ff.place_parts(p)[0] in inside for p in places)


def path_objects(w, path):
    """The ids of the objects a path from R (R.f, R.f.g) holds at some frame, in the order first held."""
    out = []
    for st in w.after:
        o = w.object_in(st)
        if o is None:
            continue
        value = {"$": o}
        for step in path:
            obj = st["heap"].get(value["$"]) if is_pointer(value) else None
            if obj is None or obj["kind"] != "object" or step not in obj["fields"]:
                value = None
                break
            value = obj["fields"][step]
        if kind_of(st, value) and value["$"] not in out:
            out.append(value["$"])
    return out


def type_objects(st, root, cls):
    """The objects of class cls reached from a value, in the order of their ids."""
    ids = [o for o in reach_values(st, [root]) if st["heap"][o]["kind"] == "object" and st["heap"][o].get("type") == cls]
    return sorted(ids, key=lambda o: int(o[1:]))


def node_shape(w, name):
    """steps.view object (b): (link, mark) when R's field holds an object of class C one of whose fields holds, at some step, a
    map or a list whose values are objects of class C; mark is C's first field, in the order first written, that holds true
    or false at every step it has a value, or None. None when the field is no such node."""
    held = [(st, w.at_end(k, name)) for k, st in enumerate(w.steps)]
    held = [(st, v) for st, v in held if is_pointer(v) and v["$"] in st["heap"]]
    if not held or {st["heap"][v["$"]]["kind"] for st, v in held} != {"object"}:
        return None
    types = {st["heap"][v["$"]].get("type") for st, v in held}
    if len(types) != 1:
        return None
    cls = types.pop()
    link = None
    for st, v in held:
        for f, inner in st["heap"][v["$"]]["fields"].items():
            obj = st["heap"].get(inner["$"]) if is_pointer(inner) else None
            if obj is None or obj["kind"] not in ("map", "list"):
                continue
            values = obj["items"] if obj["kind"] == "list" else [x for _, x in obj["entries"]]
            if any(kind_of(st, x) == "object" and st["heap"][x["$"]].get("type") == cls for x in values):
                link = f
                break
        if link is not None:
            break
    if link is None:
        return None
    order, plain = [], {}
    for st, v in held:
        for o in type_objects(st, v, cls):
            for f, x in st["heap"][o]["fields"].items():
                if f not in order:
                    order.append(f)
                plain[f] = plain.get(f, True) and isinstance(x, bool)
    mark = next((f for f in order if plain[f]), None)
    return link, mark


def nests_maps(w, name):
    """steps.view object (a): a map one of whose values is a map at some step."""
    for k, st in enumerate(w.steps):
        v = w.at_end(k, name)
        if kind_of(st, v) == "map" and any(kind_of(st, x) == "map" for _, x in st["heap"][v["$"]]["entries"]):
            return True
    return False


def wrapped_list(w, name):
    """steps.view object (c): the one field of an object that holds a list at every step it has a value, or None."""
    fields, held = [], False
    for k, st in enumerate(w.steps):
        v = w.at_end(k, name)
        if not is_pointer(v) or v["$"] not in st["heap"]:
            continue
        obj = st["heap"][v["$"]]
        if obj["kind"] != "object":
            return None
        fields += [f for f in obj["fields"] if f not in fields]
        if len(fields) > 1:
            return None
        if fields and fields[0] in obj["fields"]:
            if kind_of(st, obj["fields"][fields[0]]) != "list":
                return None
            held = True
    return fields[0] if held else None


def field_body(w, name, fid):
    """How a field of R is drawn (steps.view object): (b), (a), (c), else as collections draws a variable. Returns (form, body,
    kind, what it is read through)."""
    each = "{{run." + name + "}}"
    node = node_shape(w, name)
    if node is not None:
        link, mark = node
        spec = {"root": each, "links": [{"at": link}], "label": "{{.$key}}", **({"mark": mark} if mark else {})}
        return "tree", {"style": "general", "from": spec}, "tree", name
    if nests_maps(w, name):
        return "tree", {"style": "general", "from": fr.with_value(fr.ALIASES["nested"], each)}, "tree", name
    inner = wrapped_list(w, name)
    if inner is not None:
        name = f"{name}.{inner}"
    form, body, kind = collection_body(w, name, fid, path_objects(w, name.split(".")[1:]))
    return form, body, kind, name


def object_figures(w, fid_of, room_):
    """steps.view object: the field figures, ranked, then the variables card, then the calls row."""
    out = []
    fields = object_fields(w) if w.R is not None else []
    collections = [f for f in fields if any(kind_of(st, w.at_end(k, f"{w.R}.{f}")) for k, st in enumerate(w.steps))]
    count = {f: sum(1 for i in range(len(w.after)) if field_touches(w, i, f)) for f in collections}
    for f in sorted(collections, key=lambda f: (-count[f], field_first(w, f), f)):
        fid = fid_of(f)
        form, body, kind, reads = field_body(w, f"{w.R}.{f}", fid)
        out.append({"figure": {"id": fid, "form": form, "title": f, form: body}, "name": f"{w.R}.{f}", "field": f, "sort": "field",
                    "kind": kind, "reads": reads})
    items = object_card_items(w, [f for f in fields if f not in collections])
    if items:
        out.append({"figure": {"id": "variables", "form": "card", "title": "variables", "card": {"items": items}}, "name": None,
                    "sort": "variables", "kind": "card"})
    each = {"each": "{{run.$calls}}", "label": "{{.$call}}", "value": "{{.$out}}"}
    out.append({"figure": {"id": "calls", "form": "row", "title": "calls", "row": {"strips": [{"id": "calls", "from": each}]}},
                "name": None, "sort": "calls", "kind": "calls",
                "marks": [{"id": "step-call", "kind": "highlight", "at": ["$call"], "tone": "accent"}]})
    return out


def object_card_items(w, fields):
    """steps.view object's card: each field of R that never holds a list, a set, a map or an object (at any frame), is written
    in two steps or more and holds a value at the end of some step, in the order first written; at most six."""
    steps_of = {}
    for i, frame in enumerate(w.trace["frames"]):
        k = w.step_of(i)
        if k == 0:
            continue
        objects = {w.object_in(st) for st in ((w.after[i - 1] if i else None), w.after[i]) if st} - {None}
        for place in frame.get("set", {}):
            o, key = ff.place_parts(place)
            if o in objects and key in fields:
                steps_of.setdefault(key, set()).add(k)
    never = [f for f in fields if not any(kind_of(st, w.field_in(st, f)) for st in w.after)]
    chosen = [f for f in never if len(steps_of.get(f, ())) >= 2 and w.holds(f"{w.R}.{f}")]
    chosen.sort(key=lambda f: field_first(w, f))
    return [{"key": f, "value": "{{run." + w.R + "." + f + "}}"} for f in chosen[:6]]


def bottom_variables(w):
    """The variables of the calls the test makes, R left out, in the order a frame first writes them."""
    out = []
    for i in range(len(w.after)):
        if w.bottom(i):
            out += [n for n in w.writes(i) if n not in out and n != w.R]
    return out


def field_parts(w, name):
    """The objects a field figure makes parts from at some step: what the field's value reaches, its own list, set or map
    left out."""
    out = set()
    for k, st in enumerate(w.steps):
        v = w.at_end(k, name)
        if not kind_of(st, v):
            continue
        ids = reach_values(st, [v])
        if kind_of(st, v) in ("list", "set", "map"):
            ids.discard(v["$"])
        out |= ids
    return out


def add_object_marks(w, kept):
    """steps.view object marks: on each field figure, pointers by object for the variables of the calls the test makes, at
    most three, then the write highlight; the calls row carries step-call."""
    keeps = RULES["marks"]["highlight"]["keeps"]
    every = bottom_variables(w)
    first_any = lambda n: next((i for i in range(len(w.after)) if n in w.writes(i)), len(w.after))
    for o in kept:
        if o["sort"] != "field":
            continue
        fig = o["figure"]
        parts = field_parts(w, o["reads"])
        pointers = []
        for v in every:
            if not w.holds(v):
                continue
            if any(kind_of(st, val) and val["$"] in parts for k, st in enumerate(w.steps) for val in [w.at_end(k, v)]):
                pointers.append(v)
        pointers.sort(key=lambda v: (-written_count(w, v), first_any(v)))
        marks = [{"id": step_id(v), "kind": "pointer", "at": ["{{run." + v + "}}"], "text": v} for v in pointers[:3]]
        highlights = []
        if any(field_touches(w, i, o["field"], ("set",)) for k in range(1, len(w.steps)) for i in w.ranges[k]):
            highlights.append({"id": "step-wrote", "kind": "highlight", "at": ["$wrote"], "tone": "accent",
                               **({"keep": True} if o["kind"] == "dim" else {})})
        marks += highlights[:keeps]
        if marks:
            fig["marks"] = marks
    for o in kept:
        if o.get("marks"):
            o["figure"]["marks"] = o["marks"]


def fix_ids(kept):
    """The variables card and the calls tree take -2 on a clash with an id before them."""
    seen = set()
    for o in kept:
        fid = o["figure"]["id"]
        if fid in seen and o["sort"] in ("variables", "calls"):
            n = 2
            while f"{fid}-{n}" in seen:
                n += 1
            o["figure"]["id"] = f"{fid}-{n}"
        seen.add(o["figure"]["id"])


def card_items(w, params):
    """steps.view variables: card-drawn parameters that are not hidden, then each variable of F that never holds a list, a
    set, a map or an object, is written in two steps or more and holds a value at the end of some step, in the order a
    frame of F first writes it; at most six."""
    items = []
    for p in params:
        draw, row = drawn(p)
        if draw and draw["form"] == "card" and row.get("stored") != "hidden" and w.holds(p["name"]):
            items.append(p["name"])
    order, objects, steps_of = [], set(), {}
    for i, state in enumerate(w.after):
        for scope in state["stack"]:
            for name, value in scope["names"].items():
                if kind_of(state, value):
                    objects.add(name)
        if w.where[i][0] != w.F:
            continue
        for name in w.writes(i):
            if name not in order:
                order.append(name)
            k = w.step_of(i)
            if k > 0:
                steps_of.setdefault(name, set()).add(k)
    for name in order:
        if name not in items and name not in objects and len(steps_of.get(name, ())) >= 2 and w.holds(name):
            items.append(name)
    return [{"key": n, "value": "{{run." + n + "}}"} for n in items[:6]]


def part_objects(w, o):
    """The ids of the objects a parameter's figure makes a part from, at any step."""
    spec = from_of(o["figure"])
    out = set()
    if spec is None:
        return out
    for st in w.steps:
        try:
            items = ff.items_at(st, spec, w.test)
        except KeyError:
            continue
        out |= {v["$"] for _, v in items if kind_of(st, v)}
    return out


def from_of(fig):
    body = fig[fig["form"]]
    if fig["form"] == "row":
        return body["strips"][0].get("from")
    return body.get("from")


def list_figure(w, o):
    """Whether a figure is a row drawn from a list of the run (where a pointer by an index goes)."""
    if o["figure"]["form"] != "row" or o["kind"] in ("map", "set", "linked"):
        return False
    spec = from_of(o["figure"])
    if not spec or "each" not in spec:
        return False
    return any(kind_of(st, w.at_end(k, o["name"])) == "list" for k, st in enumerate(w.steps))


def written_count(w, name):
    """How often a variable is written: the frames that set it and the calls it is passed into."""
    return sum(1 for i in range(len(w.after)) if name in w.writes(i))


def add_marks(w, kept, names=()):
    """steps.view marks: pointers, writes, the cell, positions, on each figure, in that order; at most three pointers and the
    highlight kind's keeps."""
    figs = [o for o in kept if o["sort"] in ("param", "collection")]
    keeps = RULES["marks"]["highlight"]["keeps"]
    positions = {}
    for s, lists in w.positions.items():
        if not w.holds(s):
            continue
        target = next((o for o in figs if o["name"] in lists), None)
        if target is not None:
            positions.setdefault(target["figure"]["id"], []).append(s)
    every = list(variables_of(w))
    for o in figs:
        name, fig = o["name"], o["figure"]
        pointers = []
        if list_figure(w, o):
            strip = fig["row"]["strips"][0]["id"]
            for v, lists in w.index.items():
                if name in lists and v != name and w.holds(v):
                    pointers.append((v, f"{strip}.{{{{run.{v}}}}}"))
        # A loop that takes its items one by one from the list or text: a pointer on the one in hand, at the pass in progress.
        if fig["form"] == "row" and fig["row"].get("style") != "stack":
            for v, e in w.elements.items():
                if name not in e["lists"] or v == name or v in names or any(v == p for p, _ in pointers) or not w.holds(v):
                    continue
                if any(name in lists for lists in w.index.values()):
                    continue
                pointers.append((v, f"{fig['id']}.{{{{run.$loop[{e['of']}]}}}}"))
        if o["sort"] == "param":
            objects = part_objects(w, o)
            for v in every:
                if v == name or any(v == p for p, _ in pointers):
                    continue
                if any(kind_of(w.steps[k], val) and val["$"] in objects for k in range(len(w.steps)) for val in [w.at_end(k, v)]):
                    pointers.append((v, "{{run." + v + "}}"))
        pointers.sort(key=lambda p: (-written_count(w, p[0]), first_write(w, p[0], (w.F, w.T))))
        marks = [{"id": step_id(v), "kind": "pointer", "at": [at], "text": v} for v, at in pointers[:3]]
        highlights = []
        if any(w.touches(i, name, (w.F, w.T), ("set",)) for k in range(1, len(w.steps)) for i in w.ranges[k]):
            highlights.append({"id": "step-wrote", "kind": "highlight", "at": ["$wrote"], "tone": "accent",
                               **({"keep": True} if o["kind"] == "dim" else {})})
        if fig["form"] == "grid":
            cell = next((c for c in w.cell if c[2] == name and w.holds(c[0]) and w.holds(c[1])), None)
            if cell:
                highlights.append({"id": "step-cell", "kind": "highlight", "at": [f"{{{{run.{cell[0]}}}}}/{{{{run.{cell[1]}}}}}"], "tone": "accent"})
        for s in positions.get(fig["id"], []):
            highlights.append({"id": step_id(s), "kind": "highlight", "at": ["{{run." + s + "}}"], "tone": "muted"})
        marks += highlights[:keeps]
        if marks:
            fig["marks"] = marks
    for o in kept:
        if o.get("marks"):
            o["figure"]["marks"] = o["marks"]


def scene_of(run, kept):
    """The run view from its figures: a scene, or the one figure alone with the scene's id and data."""
    data = {"test": run["test"], "run": {"solution": run["solution"], **run["walk"]}}
    if run["test"] == "given":
        data["given"] = copy.deepcopy(run["args"])   # a run on values given in the session reads them under in. (steps.view scene)
    sid = scene_id(run["solution"])
    figs = [copy.deepcopy(o["figure"]) for o in kept]
    if len(figs) == 1:
        return {"format": 1, "id": sid, "made": "code", "data": data, **{k: v for k, v in figs[0].items() if k != "id"}}
    ids = lambda sorts: [o["figure"]["id"] for o in kept if o["sort"] in sorts]
    rows = [row for row in (ids(("param", "field")), ids(("collection", "calls"))) if row]
    card = ids(("variables",))
    return {"format": 1, "id": sid, "made": "code", "data": data, "figures": figs, "rows": rows, **({"aside": card[0]} if card else {})}


def session_for(run, facts, room):
    return {"room": room, "facts": facts, "values": {}, "figures": [], "runs": [run]}


def view(run, facts, room="lesson"):
    """The run view of a stored run (steps.view), checked at every step: {figure, dropped, shows, walked, params} or a refusal. A figure the
    limits refuse at some step is dropped, the last first, down to the parameters' figures; refused then, the run is not
    offered and the refusal is the answer (steps.view refused)."""
    w, kept = plan(run, facts, room)
    if not kept:
        return fr.refuse("unbound-name", "data.run", "the run view has nothing to show of this run")
    session = session_for(run, facts, room)
    dropped = []
    while True:
        scene = scene_of(run, kept)
        problem = first_refusal(scene, session, run)
        if problem is None:
            # shows names what an address can name: a lone figure is the run view itself, under the scene's id (steps.view scene).
            shows = [o["figure"]["id"] for o in kept] if len(kept) > 1 else [scene["id"]]
            return {"figure": scene, "dropped": dropped, "shows": shows, "walked": w, "params": shown_params(kept, facts),
                    "kept": list(kept)}
        if problem["refuse"]["code"] not in ("too-many", "too-big") or all(o["sort"] == "param" for o in kept):
            return problem
        dropped.append(kept.pop()["figure"]["id"])
        if not kept:
            return problem


def shown_params(kept, facts):
    """The parameters the run view shows (figure.json engine.run): each as a figure of its own or as an item of its variables
    card. A run takes off the see and put figures of these."""
    names = {p["name"] for p in (facts or {}).get("params", [])}
    out = [o["name"] for o in kept if o["sort"] == "param"]
    for o in kept:
        if o["sort"] == "variables":
            out += [item["key"] for item in o["figure"]["card"]["items"] if item["key"] in names]
    return out


def first_refusal(scene, session, run):
    states = fr.run_states(scene, session, run)
    for st in states:
        got = fr.resolve(scene, session, st)
        if "refuse" in got:
            return got
    return None


# ---------------------------------------------------------------------------------------------------------------------------
# Words (figure.json steps.words) and the run line (formats/sheet.json report.run).

def words(state, value, depth=6):
    """A value as steps.words writes it."""
    if isinstance(value, bool):
        return "true" if value else "false"
    if value is None:
        return "null"
    if isinstance(value, (int, float)):
        return ff.number_text(value)
    if isinstance(value, str):
        return '"' + value + '"'
    if isinstance(value, list):
        return "[" + ", ".join(words(state, v, depth) for v in value) + "]"
    if isinstance(value, dict) and value.get("$") in ("inf", "-inf"):
        return "∞" if value["$"] == "inf" else "-∞"
    if isinstance(value, dict) and value.get("$") in state["heap"]:
        obj = state["heap"][value["$"]]
        if depth == 0:
            return "…"
        if obj["kind"] in ("list", "set"):
            return "[" + ", ".join(words(state, v, depth - 1) for v in obj["items"]) + "]"
        if obj["kind"] == "map":
            return "{" + ", ".join(f"{words(state, k, depth - 1)}: {words(state, v, depth - 1)}" for k, v in obj["entries"]) + "}"
        if "val" in obj["fields"]:
            return words(state, obj["fields"]["val"], depth - 1)
        return obj.get("type") or "object"
    return str(value)


def cut(text):
    """Words longer than longest are cut to one less and end in an ellipsis (report.run.build.line)."""
    most = WORDS["longest"]
    return text if len(text) <= most else text[:most - 1] + "…"


def say(key, **slots):
    return fr.SLOT.sub(lambda m: str(slots[m.group(1)]) if m.group(1) in slots else m.group(0), WORDS[key])


def place_name(state, oid):
    """The variable that reaches an object in the fewest steps, looked for in the innermost call first and in each call in the
    order it first set its variables, with the steps from it; None if none does."""
    best = None
    for depth_rank, scope in enumerate(reversed(state["stack"])):
        for var_rank, (name, value) in enumerate(scope["names"].items()):
            queue, seen = [(value, name, 0)], set()
            while queue:
                v, path, n = queue.pop(0)
                if not (isinstance(v, dict) and v.get("$") in state["heap"]) or v["$"] in seen:
                    continue
                seen.add(v["$"])
                if v["$"] == oid:
                    if best is None or (n, depth_rank, var_rank) < best[0]:
                        best = ((n, depth_rank, var_rank), path)
                    break
                obj = state["heap"][v["$"]]
                if obj["kind"] == "list":
                    queue += [(x, f"{path}[{j}]", n + 1) for j, x in enumerate(obj["items"])]
                elif obj["kind"] == "map":
                    queue += [(x, f"{path}[{words(state, k)}]", n + 1) for k, x in obj["entries"]]
                elif obj["kind"] == "object":
                    queue += [(x, f"{path}.{f}", n + 1) for f, x in obj["fields"].items()]
    return best[1] if best else None


def frame_items(w, i):
    """What frame i did, as the run line's items (report.run.build.did): (place or None, text, what) in order; what is set, del
    or other. A place no variable reaches is left out."""
    frame, state = w.trace["frames"][i], w.after[i]
    out = []
    # A class run stepped by the calls the test makes follows those calls; its constructor says only call (report.run.build.did).
    if w.object_run:
        follows = w.bottom(i)
        text = state["calls"][state["stack"][-1]["call"]]["text"] if state["stack"] else ""
        says_return = follows and not text.startswith(w.trace.get("entry", "") + "(")
    else:
        follows = says_return = None
    if "enter" in frame and (follows if w.object_run else frame["enter"]["fn"] == w.F):
        out.append((None, say("call", call=frame["enter"]["text"]), "other"))
    for place, value in frame.get("set", {}).items():
        oid, key = ff.place_parts(place)
        if oid is None:
            out.append((place, say("value", name=place, value=cut(words(state, value))), "set"))
            continue
        name = place_name(state, oid)
        if name is None:
            continue
        if state["heap"][oid]["kind"] == "set":
            out.append((place, say("adds", place=name, value=cut(words(state, key))), "set"))
            continue
        out.append((place, say("place", place=name + step_words(state, oid, key), value=cut(words(state, value))), "set"))
    for place in frame.get("del", []):
        oid, key = ff.place_parts(place)
        if oid is None:
            continue
        before = w.after[i - 1] if i else state
        name = place_name(state, oid) or place_name(before, oid)
        if name is None:
            continue
        kind = (state["heap"].get(oid) or before["heap"].get(oid) or {}).get("kind")
        if kind == "set":
            out.append((place, say("drops", place=name, value=cut(words(state, key))), "del"))
        else:
            out.append((place, say("removed", place=name + step_words(state, oid, key)), "del"))
    if "exit" in frame and (says_return if w.object_run else w.where[i][0] == w.F):
        out.append((None, say("returns", fn=w.where[i][0], value=cut(words(state, frame["exit"]))), "other"))
    return out


def step_words(state, oid, key):
    kind = (state["heap"].get(oid) or {}).get("kind")
    if kind == "object":
        return "." + str(key)
    if kind == "list":
        return f"[{key}]"
    return f"[{words(state, key)}]"


def did_items(w, k):
    """A step's items: its frames' items in order, a set of a place the same step sets again later, with no del of it
    between, left out."""
    items = [it for i in w.ranges[k] for it in frame_items(w, i)]
    out = []
    for n, (place, text, what) in enumerate(items):
        if what == "set" and any(p == place and q == "set" for p, _, q in items[n + 1:]
                                 [:next((m for m, (p, _, q) in enumerate(items[n + 1:]) if p == place and q == "del"), len(items))]):
            continue
        out.append(text)
    return out


def now_items(w, k, kept):
    """report.run.build.now: each collection's variable, each parameter the run writes into, each card item, then each
    pointer's variable; each name once, with what it reads at the step. In a class run, each field figure's R.f whose value at
    the step is a list, a set or a map, each card item as R.f, then each pointer's variable."""
    if w.object_run:
        names = [o["name"] for o in kept if o["sort"] == "field" and kind_of(w.steps[k], w.at_end(k, o["name"])) in ("list", "set", "map")]
        for o in kept:
            if o["sort"] == "variables":
                names += [f"{w.R}.{item['key']}" for item in o["figure"]["card"]["items"]]
        names += [m["text"] for o in kept for m in o["figure"].get("marks", []) if m["kind"] == "pointer"]
        return named_values(w, k, names)
    names = [o["name"] for o in kept if o["sort"] == "collection"]
    for o in kept:
        if o["sort"] == "param" and any(w.touches(i, o["name"], (w.F, w.T), ("set",)) for j in range(1, len(w.steps)) for i in w.ranges[j]):
            names.append(o["name"])
    for o in kept:
        if o["sort"] == "variables":
            names += [item["key"] for item in o["figure"]["card"]["items"]]
    for o in kept:
        for m in o["figure"].get("marks", []):
            if m["kind"] == "pointer":
                names.append(m["text"])
    return named_values(w, k, names)


def named_values(w, k, names):
    """now's items: each name once, with what it reads at step k; a name with no value there left out."""
    out, seen = [], set()
    for n in names:
        if n in seen:
            continue
        seen.add(n)
        value = w.at_end(k, n)
        if value is not MISSING:
            out.append(say("value", name=n, value=cut(words(w.steps[k], value))))
    return out


def wrong_of(run, facts):
    """Whether the run line says the test's expected answer beside what the run returns: a wrong idea's run, and the learner's own."""
    if run["solution"] == "yours":
        return True
    if any(r.get("wrong") and r["solution"] == run["solution"] for r in (facts or {}).get("runs") or []):
        return True
    return run["solution"] in ((facts or {}).get("wrong") or [])


def error_of(trace):
    """The error a trace ends in (formats/figure.json steps.stops): the last frame's error as written, or None."""
    frames = trace["frames"]
    return frames[-1].get("error") if frames else None


def run_line(run, k, facts, room="lesson", made=None):
    """report.run.text at step k (formats/sheet.json report.run.build).

    Rulings: given's words stand in for {test} only in the head; expects and right say what the run's expected answer is, and
    only for a wrong idea or yours; stops is said at the last step when the trace ends in an error, in place of end."""
    made = made or view(run, facts, room)
    w = made["walked"]
    # The figures the view kept, a lone one included: shows names that one by the scene's id, which no planned figure has.
    kept = made["kept"]
    if w.walk["steps"] == "loop":
        by = SHEET["session"]["byLoop"]
    elif w.object_run and w.walk["steps"] == "call":
        by = SHEET["session"]["byOperation"]
    else:
        by = fr.SLOT.sub(lambda m: w.F if m.group(1) == "fn" else m.group(0), SHEET["session"]["byCall"])
    given = run["test"] == "given"
    head = say("head", solution=run["solution"], test=WORDS["given"] if given else run["test"], step=k, last=w.last, by=by)
    now = now_items(w, k, kept)
    did = did_items(w, k) if k > 0 else None
    nxt = did_items(w, k + 1) if k < w.last else None
    tail = ""
    error = error_of(w.trace)
    if k == w.last and error:
        tail += say("stops", error=cut(error))
    elif w.object_run and k == w.last and "result" in w.trace:
        tail += say("endCalls", value=cut(words(w.steps[k], w.trace["result"])))
    elif w.object_run:
        pass
    elif k == w.last and w.steps[k]["calls"] and "out" in w.steps[k]["calls"][0]:
        tail += say("end", value=cut(words(w.steps[k], w.steps[k]["calls"][0]["out"])))
    if wrong_of(run, facts):
        tail += say("right" if given else "expects", value=cut(words(w.steps[k], run.get("expected"))))
    join = SHEET["report"]["join"]
    most = SHEET["report"]["runMost"]

    def text(parts):
        body = head
        for key, items in parts:
            if items is not None:
                body += say(key, items=join.join(items))
        return body + tail

    # Ruling: a part with no item is left out, as one with nothing to say (a start with no variable set yet).
    parts = [["now", now or None], ["did", did or None], ["next", nxt or None]]
    for part in parts:   # cut: now loses its last item, and more stands in their place, until the text fits; then did; then next
        if not part[1]:
            continue
        lost, items = 0, list(part[1])
        while len(text(parts)) > most and items:
            items.pop()
            lost += 1
            part[1] = items + [say("more", count=lost)]
        if len(text(parts)) <= most:
            break
    return text(parts)


def report_run(board_run, facts, room="lesson"):
    """report.run for the run on the board: {solution, test, step, last, text}."""
    run, k, made = board_run["run"], board_run["step"], board_run["made"]
    return {"solution": run["solution"], "test": run["test"], "step": k, "last": made["walked"].last,
            "text": run_line(run, k, facts, room, made)}
