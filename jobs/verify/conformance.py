#!/usr/bin/env python3
"""The conformance set: what the reference reading says, written out as cases every client runs.

  conformance.py write    write jobs/verify/conformance/ from the reference as it stands
  conformance.py check    make the set again in memory and fail if any file differs, is missing or is extra, or if a
                          closed word, a type row, a view or a refusal code checked from data has no case

Only this script writes the set (sheets/ aside, which the sheet's own script writes). Python makes it from
figure_format.py and figure_reading.py; the JavaScript engine and the Swift reader run it, so a difference between the
reference and a client is a failing case and not a reading of prose. Each file says what its cases hold and how a runner
compares them. A case has a neutral id and holds its input inline, with no source path (R21). Every figure comes from
formats/examples, from a type row of formats/types.json, or from a rule applied to one of them, never from a list.
"""
import copy
import itertools
import json
import re
import sys
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import figure_format as ff  # noqa: E402
import figure_reading as fr  # noqa: E402
import question_figures as qf  # noqa: E402

OUT = HERE / "conformance"
ROOT = HERE.parents[1]
EXAMPLES = ROOT / "formats/examples"
CLIENT = json.loads((ROOT / "formats/client.json").read_text())
HAS = tuple(ff.CUES["rights"]["has"])
ROOMS = tuple(ff.CUES["rights"]["rooms"])
EVERY = {name: True for name in HAS}
NOTHING = {name: False for name in HAS}
DRAWN = ("too-big", "overlap", "clipped", "needs-run")   # refusal codes only a drawing or the drawer gives
# bad-number answers a note's numbers against the run it holds (engine.note), which only the page checks: mac/board/test/engine/notecheck.test.mjs.
PAGE_ONLY = ("bad-number",)

COMPARE_CUES = ("Each case is one tag read with now. inner is the text between the square brackets as the reply parser cuts it. A runner "
                "compares tag (null, or its text and each kept cue's verb, text and args, in order), each drop's cue and code in order, and "
                "counts after the tag. A hint only has to be there. args follow formats/board.schema.json cue: addresses stay as written, "
                "words lose their quotes and take their escapes, and a value is {k, t}.")
COMPARE_RESOLVE = ("A runner resolves figure with session and compares out: a refusal by code and at (at is one of problems where they are "
                   "given), or the Resolved whole, where names and hangs are sets and every other list is in order. session is {room, "
                   "facts, values, figures}: figures is the question's other figures, which of reads. A case with needs gives what a "
                   "client that lacks them returns; a client with them will answer otherwise, and the set says so when it has one. A case "
                   "with build is refused by the format check in the page room, which the build runs on every stored figure, so no page "
                   "ever holds it; the page's runner may leave it to the build.")


# ---------------------------------------------------------------------------------------------------------------------------
# Sessions: a question's facts, built the way mac/tools/board-bench/sheet.py builds them, from what an example entry holds.

def facts(params=(), tables=None, example=None, tests=(), solutions=(), estimates=(), stages=(), figures=(), pictures=()):
    """A Facts object (formats/board.schema.json facts) holding what a session's reading needs. Fields the reading never
    reads are left empty."""
    has = {"tests": bool(tests) and bool(solutions), "estimates": bool(estimates), "figures": bool(figures), "stages": bool(stages)}
    return {
        "kind": "query" if tables else "function" if params else None,
        "params": [{"name": n, "type": t, "passed": True, "drawn": "", "draw": None, "figure": None, "values": None, "one": None, "pair": None}
                   for n, t in params],
        "class": None,
        "tables": [{"name": n, "columns": list(c), "figure": None, "values": None, "one": None, "pair": None} for n, c in (tables or {}).items()],
        "example": example,
        "tests": list(tests), "solutions": list(solutions), "wrong": [],
        "assumptions": [{"id": e, "label": None, "unit": None, "value": v} for e, v in estimates],
        "formulas": [], "stages": [[s, None] for s in stages],
        "figures": [{"id": f, "parts": [], "groups": []} for f in figures],
        "pictures": list(pictures), "views": {"run": [], "norun": []}, "see": None, "put": None, "data": None, "has": has,
    }


def estimate_value(i):
    """Ruling for the set: the estimate evaluator's value for the i-th estimate of an example, a whole number by a fixed rule."""
    return (i + 1) * 1200


def question_facts(q):
    """An example entry's question (formats/examples/figures.yaml) as Facts, or None when the entry has none."""
    if q is None:
        return None
    tests = q.get("tests", {})
    first = next(iter(tests), None)
    example = None
    if first:
        t = tests[first]
        example = {"id": first, "args": t.get("args", {}), "out": t.get("expected")}
        if q.get("tables") and set(t.get("args", {})) <= set(q["tables"]):
            out = t.get("expected") if isinstance(t.get("expected"), dict) else {"columns": [], "rows": []}
            example = {"id": first, "tables": {n: {"columns": c, "rows": t["args"].get(n, [])} for n, c in q["tables"].items()}, "out": out}
    return facts(params=(q.get("params") or {}).items(), tables=q.get("tables"), example=example, tests=list(tests),
                 solutions=q.get("solutions", []), estimates=[(e, estimate_value(i)) for i, e in enumerate(q.get("estimates", []))],
                 stages=q.get("stages", []), figures=q.get("figures", []))


def examples():
    """Every example figure with its session, in the order figures.yaml lists them. A drawer's output is stamped first, as
    the engine stamps it."""
    index = yaml.safe_load((EXAMPLES / "figures.yaml").read_text())["figures"]
    docs = {e["file"]: json.loads((EXAMPLES / "figures" / e["file"]).read_text()) for e in index}
    out = []
    for entry in index:
        q = entry.get("question")
        f = question_facts(q)
        doc = docs[entry["file"]]
        if entry.get("drawer"):
            doc = ff.stamp(doc, None, ff.has_of(fr.context_of({"facts": f})) if f is not None else None)
        menu = [docs[o["file"]] for o in index if q is not None and o.get("question") is q and o is not entry]
        values = {"estimates": {a["id"]: a["value"] for a in (f or {}).get("assumptions", [])}}
        out.append({"figure": doc, "room": entry.get("room", "lesson"), "facts": f, "values": values, "menu": menu})
    return out


def form_of(doc):
    return doc.get("form", "scene")


class Ids:
    """Neutral case ids: a kind, a form and a number (R21)."""

    def __init__(self):
        self.n = {}

    def __call__(self, kind, form):
        k = (kind, form)
        self.n[k] = self.n.get(k, 0) + 1
        return f"{kind}-{form}-{self.n[k]}"


def session_of(ex, room=None):
    return {"room": room or ex["room"], "facts": ex["facts"], "values": ex["values"], "figures": ex["menu"]}


def resolve_out(doc, session):
    got = fr.resolve(doc, session)
    if "refuse" in got:
        out = {"refuse": {"code": got["refuse"]["code"], "at": got["refuse"]["at"]}}
        if "problems" in got:
            out["problems"] = got["problems"]
        return out, None
    return got, got


def resolve_case(ids, kind, doc, session, what=None):
    out, resolved = resolve_out(doc, session)
    case = {"id": ids(kind, form_of(doc))}
    if what:
        case["what"] = what
    if fr.needs_run(doc):
        case["needs"] = ["run"]
    elif "problems" in out and [p for p in ff.problems(doc, fr.context_of(session), "page") if not fr.read_by_reading(doc, p)]:
        case["build"] = True   # the build refuses this figure, so no page holds it
    case.update({"figure": doc, "session": session, "out": out})
    return case, resolved


# ---------------------------------------------------------------------------------------------------------------------------
# Rules that change a figure, each in a way the reference must answer: a part taken out, an id doubled, a limit passed.

def part_lists(doc):
    """Every written list of parts in a figure, as (path, list), in written order."""
    out = []

    def walk(node, path):
        if isinstance(node, dict):
            for k, v in node.items():
                if k in ("data", "marks", "reveal", "from"):
                    continue
                if isinstance(v, list) and v and all(isinstance(x, dict) for x in v) and k not in ("joins", "place", "tones", "align"):
                    out.append((path + [k], v))
                walk(v, path + [k])
        elif isinstance(node, list):
            for i, v in enumerate(node):
                walk(v, path + [i])
    walk(doc, [])
    return out


def pointer(doc, path):
    """The value at a JSON pointer, or None."""
    for piece in path.split("/")[1:]:
        piece = piece.replace("~1", "/").replace("~0", "~")
        if isinstance(doc, list) and piece.isdigit() and int(piece) < len(doc):
            doc = doc[int(piece)]
        elif isinstance(doc, dict) and piece in doc:
            doc = doc[piece]
        else:
            return None
    return doc


def at(doc, path):
    for p in path:
        doc = doc[p]
    return doc


def removed(doc):
    """The last part of the last written list that holds two or more, taken out."""
    d = copy.deepcopy(doc)
    lists = [(p, l) for p, l in part_lists(d) if len(l) >= 2]
    if not lists:
        return None
    path, items = lists[-1]
    items.pop()
    return d


def doubled(doc):
    """The id of the first part with one given to a second part of the same list."""
    d = copy.deepcopy(doc)
    for path, items in part_lists(d):
        with_id = [x for x in items if "id" in x]
        if with_id and len(items) >= 2:
            other = next(x for x in items if x is not with_id[0])
            other["id"] = with_id[0]["id"]
            return d
    return None


def over_limits(doc, room):
    """For each limit of figure.json counted on a written list this figure has, the figure with that list one past the room's
    limit, made by repeating its last item with fresh ids."""
    size = fr.LIMIT_ROOM[room]
    out = []
    members = doc["figures"] if "figures" in doc else [doc]
    for limit in ff.RULES["limits"]["list"]:
        path = limit.get("count")
        if not path or "of" in limit:
            continue
        for i, member in enumerate(members):
            found = ff.at_path(member, path)
            if not found or not isinstance(found[0], list) or not found[0]:
                continue
            d = copy.deepcopy(doc)
            target = ff.at_path(d["figures"][i] if "figures" in d else d, path)[0]
            last = target[-1]
            own = {x["id"] for x in target if isinstance(x, dict) and isinstance(x.get("id"), str)}
            n = 0
            while len(target) <= limit[size]:
                n += 1
                before = target[-1]
                extra = copy.deepcopy(last)   # the last item, so a list whose first item is special (a root) gains no second one
                if isinstance(extra, dict):
                    fresh_ids(extra, n)
                    extra.pop("reveal", None)
                    # a place naming an item of its own list names the item before it, so the copies chain and no item
                    # gains more neighbours than the form lets it hold
                    for k, v in extra.items():
                        if k != "id" and isinstance(v, str) and v in own and isinstance(before, dict) and "id" in before:
                            extra[k] = before["id"]
                target.append(extra)
            out.append((limit["id"], d))
    return out


def fresh_ids(node, n):
    """Every id inside a repeated item made new, so the copy is one more part and not a doubled id."""
    if isinstance(node, dict):
        if isinstance(node.get("id"), str):
            node["id"] = f"{node['id']}-x{n}"
        for v in node.values():
            fresh_ids(v, n)
    elif isinstance(node, list):
        for v in node:
            fresh_ids(v, n)


def breaks(doc):
    """One change per refusal code that a figure's data alone can earn, where this figure takes it: (code meant, figure)."""
    out = []
    d = copy.deepcopy(doc)
    d["format"] = 2
    out.append(("newer-format", d))
    d = copy.deepcopy(doc)
    d["stray"] = True
    out.append(("bad-format", d))
    members = doc.get("figures", [doc])
    d = copy.deepcopy(doc)
    m = d["figures"][0] if "figures" in d else d
    m.setdefault("reveal", [{"id": "first"}]).append({"id": "unused"})
    out.append(("empty-group", d))
    d = copy.deepcopy(doc)
    d["title"] = "a\u0007 title"
    out.append(("bad-text", d))
    d = copy.deepcopy(doc)
    d["title"] = "{{nothing_named_so}}"
    out.append(("unbound-name", d))
    d = copy.deepcopy(doc)
    m = d["figures"][0] if "figures" in d else d
    m.setdefault("marks", []).append({"kind": "pointer", "at": [("" if "figures" not in d else m["id"] + ":") + "nothing-named-so"], "text": "here"})
    out.append(("bad-target", d))
    d = copy.deepcopy(doc)
    m = d["figures"][0] if "figures" in d else d
    m.setdefault("marks", []).append({"kind": "pointer", "at": [("" if "figures" not in d else m["id"] + ":") + "all"]})
    out.append(("bad-mark", d))
    d = copy.deepcopy(doc)
    d["title"] = "after 12 steps"
    out.append(("typed-number", d))
    d = copy.deepcopy(doc)
    m = d["figures"][0] if "figures" in d else d
    m.setdefault("marks", []).append({"kind": "pointer", "at": [("" if "figures" not in d else m["id"] + ":") + "all"],
                                      "text": "w" * (ff.RULES["marks"]["pointer"]["text"] + 1)})
    out.append(("too-long", d))
    if "figures" not in doc and doc.get("form") in ("network", "tree", "row", "sequence"):
        body = doc[doc["form"]]
        key = {"network": "nodes", "tree": "nodes", "row": "strips", "sequence": "actors"}[doc["form"]]
        if isinstance(body.get(key), list) and body[key]:
            d = copy.deepcopy(doc)
            d[doc["form"]]["from"] = {"each": "{{nothing_named_so}}"}
            out.append(("bad-body", d))
    texts = [t for t in [p.get("label") or p.get("text") for _, l in part_lists(doc) for p in l] if isinstance(t, str) and t and '"' not in t and "{{" not in t and len(t) <= 60]
    dup = next((t for t in texts if texts.count(t) > 1), None)
    if dup and "figures" not in doc:
        d = copy.deepcopy(doc)
        d.setdefault("marks", []).append({"kind": "cross", "at": ['"' + dup + '"']})
        out.append(("ambiguous", d))
    return out


# ---------------------------------------------------------------------------------------------------------------------------
# Addresses and reveal, on each resolved example.

def address_probes(resolved):
    """Every name of every part, all, a run of positions, a position one past the last, a name nothing has, words inside a
    part's words, words nothing says, and words several parts say, with the laser near the last of them."""
    probes = []
    for p in resolved["parts"]:
        for n in p["names"]:
            if n not in probes:
                probes.append(n)
    probes.append("all")
    positions = sorted({int(n) for p in resolved["parts"] for n in p["names"] if re.fullmatch(r"[0-9]+", n)})
    if len(positions) >= 2:
        probes.append(f"{positions[0]}..{positions[1]}")
    probes.append(str((positions[-1] + 1) if positions else 0))
    probes.append("nothing-named-so")
    probes.append('"words nothing says"')
    for p in resolved["parts"]:
        for w in fr.part_words(p):
            bits = fr.fold(w).split(" ")
            if len(bits) >= 2 and re.fullmatch(r"[^\"\[\]]{1,60}", bits[-1]):
                probes.append('"' + bits[-1] + '"')
                break
    out = [(a, ()) for a in dict.fromkeys(probes)]
    folded = {}
    for p in resolved["parts"]:
        for w in fr.part_words(p):
            folded.setdefault(fr.fold(w), []).append(p["key"])
    tie = next((w for w, keys in folded.items() if len(keys) > 1 and re.fullmatch(r"[^\"\[\]]{1,60}", w)), None)
    if tie:
        out.append(('"' + tie + '"', ()))
        out.append(('"' + tie + '"', tuple(reversed(folded[tie]))))
    fig = resolved["figure"]
    out.append((fig["id"] + ":all", ()))
    out.append((fig["id"], ()))   # the figure's own id is the whole figure where no part answers to it
    out.append((fig["id"] + ":" + fig["id"], ()))
    keys = {p["key"]: p for p in resolved["parts"]}
    for p in resolved["parts"]:   # a run of a holder's positions, and words inside a holder
        up = keys.get(p.get("parent"))
        if up and re.fullmatch(ff.expand("<id>", ff.TOKENS), up["key"]):
            kids = [n for q in resolved["parts"] if q.get("parent") == up["key"] for n in q["names"] if re.fullmatch(re.escape(up["key"]) + r"\.[0-9]+", n)]
            if len(kids) >= 2:
                out.append((f"{up['key']}.0..1", ()))
            words = fr.part_words(p)
            if words and re.fullmatch(r"[^\"\[\]]{1,60}", words[0]):
                out.append((f'{up["key"]}."{words[0]}"', ()))
            break
    if any(p["kind"] == "gridcell" for p in resolved["parts"]):
        out.append(("*/*", ()))
    # Words that are a part's id, or a part's second text (a cell's sub, a node's value or note, a card item's value): only a
    # part's own words answer to words, so these name the part whose words hold them, or nothing.
    seconds = []
    for p in resolved["parts"]:
        node = pointer(fig, p["path"])
        if isinstance(node, dict):
            seconds += [node[k] for k in ("id", "sub", "value", "note") if isinstance(node.get(k), str)]
    for text in dict.fromkeys(seconds):
        words = fr.fold(text)
        if words and re.fullmatch(r"[^\"\[\]]{1,60}", words):
            out.append(('"' + words + '"', ()))
            if " " in words:
                out.append(('"' + words.split(" ")[0] + '"', ()))
    if "figures" in fig:
        member = fig["figures"][-1]["id"]
        named = next((n for p in fr.member_parts(resolved, member) for n in p["names"] if not n.startswith('"')), None)
        if named:
            out.append((f"{member}:{named}", ()))
        # Words after a figure's id: the words in that figure of the scene.
        for m in fig["figures"]:
            said = next((w for p in fr.member_parts(resolved, m["id"]) for w in fr.part_words(p) if re.fullmatch(r"[^\"\[\]]{1,60}", w)), None)
            if said:
                out.append((f'{m["id"]}:"{said}"', ()))
    else:
        named = next((n for p in resolved["parts"] for n in p["names"] if not n.startswith('"')), None)
        if named:
            out.append((f"{fig['id']}:{named}", ()))
            out.append((f"another-figure:{named}", ()))
        said = next((w for p in resolved["parts"] for w in fr.part_words(p) if re.fullmatch(r"[^\"\[\]]{1,60}", w)), None)
        if said:
            out.append((f'{fig["id"]}:"{said}"', ()))
    return list(dict.fromkeys(out))


# ---------------------------------------------------------------------------------------------------------------------------
# A value of every type row, taken from the examples' tests where one has that type, else shaped from their values by rule.

def pool():
    index = yaml.safe_load((EXAMPLES / "figures.yaml").read_text())["figures"]
    typed, ints, texts, lists, grids, tables = {}, [], [], [], [], []
    for entry in index:
        q = entry.get("question") or {}
        for tid, t in (q.get("tests") or {}).items():
            for name, value in (t.get("args") or {}).items():
                ptype = (q.get("params") or {}).get(name)
                if ptype and ptype not in typed:
                    typed[ptype] = value
                if name in (q.get("tables") or {}):
                    tables.append((q["tables"][name], value, t.get("expected")))
                elif isinstance(value, int) and not isinstance(value, bool):
                    ints.append(value)
                elif isinstance(value, str):
                    texts.append(value)
                elif isinstance(value, list) and value and all(isinstance(v, int) and not isinstance(v, bool) for v in value):
                    lists.append(value)
                elif isinstance(value, list) and value and all(isinstance(v, list) for v in value):
                    grids.append(value)
    calls = next(((t["args"]) for e in index for t in ((e.get("question") or {}).get("tests") or {}).values()
                  if "calls" in (t.get("args") or {})), None)
    return {"typed": typed, "ints": ints, "texts": texts, "lists": lists, "grids": grids, "tables": tables, "calls": calls}


def value_for(type_name, row, p):
    """A stored value of a type row."""
    for t, v in p["typed"].items():
        if t == type_name:
            return v
    stored, shape = row.get("stored", "plain"), row.get("is")
    longest = max(p["lists"], key=len)
    distinct = list(dict.fromkeys(longest))
    if stored == "hidden":
        return None
    if stored == "plain":
        if shape == "number":
            return p["ints"][0]
        if shape == "truth":
            return True
        if shape == "text":   # a text held as one value is one character; one counted by characters is the whole text
            return p["texts"][0][:1] if row.get("size") == "one" else p["texts"][0]
        if shape == "nothing":
            return None
        if isinstance(shape, dict) and "list" in shape:
            return p["grids"][0] if str(shape["list"]).startswith("list") else longest
        return longest
    if stored == "level-order":
        return next((v for t, v in p["typed"].items() if fr.row_of(t)[0].get("stored") == "level-order"), longest)
    if stored == "in-order":
        return longest
    if stored == "records":
        links, others = fr.link_places(type_name if not (isinstance(shape, dict) and "list" in shape) else shape["list"])
        record = row.get("record", [])
        n = min(len(distinct), 5)
        out = []
        base = type_name if not (isinstance(shape, dict) and "list" in shape) else shape["list"]
        places = ff.shape_of(base)["places"] if ff.shape_of(base)["k"] == "object" else {}
        for i in range(n):
            rec = []
            for place in record:
                t = places.get(place, "int")
                nxt = i + 1 if i + 1 < n else None
                if place in links:
                    rec.append(([nxt] if nxt is not None else []) if t.startswith("list") else nxt)
                elif t.startswith("list"):
                    rec.append([distinct[nxt]] if nxt is not None else [])
                else:
                    rec.append(distinct[i])
            out.append(rec)
        return out
    if stored == "nested":
        links, _ = fr.link_places(type_name)
        if links:
            return [distinct[i % len(distinct)] for i in range(len(links))]
        return [distinct[0], [distinct[1], distinct[2]], distinct[3]]
    return longest


def type_rows():
    rows = {**{k: v for k, v in ff.TYPES["types"].items()}, **{k: v for k, v in ff.TYPES["tests"].items() if isinstance(v, dict)}}
    return {k: v for k, v in rows.items() if k != "about"}


def type_session(type_name, row, p, room="lesson"):
    """A session whose one parameter, a, has this type and a value of it. A type stored as a table's rows is a table named a;
    one stored as a sequence of calls is the calls and their inputs of a test on a class."""
    name = "a"
    concrete = type_name.replace("<T>", "<int>")
    stored = row.get("stored", "plain")
    if stored == "table-rows":
        columns, rows, expected = p["tables"][0]
        example = {"id": "example", "tables": {name: {"columns": columns, "rows": rows}},
                   "out": expected if isinstance(expected, dict) else {"columns": columns, "rows": rows}}
        f = facts(tables={name: columns}, example=example, tests=["example"], solutions=["solution"])
    elif stored == "call-sequence":
        example = {"id": "example", "args": dict(p["calls"]), "out": None}
        # the place holding the calls' names (a list of texts) has the type; the others hold each call's arguments
        names = sorted(p["calls"], key=lambda n: not all(isinstance(v, str) for v in p["calls"][n]))
        f = facts(params=[(names[0], type_name)] + [(n, "list<list<int>>") for n in names[1:]], example=example, tests=["example"],
                  solutions=["solution"])
    else:
        value = value_for(concrete, fr.row_of(concrete)[0], p) if "<T>" in type_name else value_for(type_name, row, p)
        example = {"id": "example", "args": {name: value}, "out": value if fr.row_of(concrete)[0].get("stored") == "plain" else None}
        f = facts(params=[(name, concrete)], example=example, tests=["example"], solutions=["solution"])
    return {"room": room, "facts": f, "values": {"estimates": {}}, "figures": []}


def see_text(type_name, row, session, view):
    """see of the session's value of this type: a table's answer is out (a row whose value is a class holding the rows), any
    other value the parameter that has the type, else a."""
    shape = row.get("is")
    if row.get("stored") == "table-rows" and isinstance(shape, dict) and "class" in shape:
        data = "out"
    else:
        data = next((q["name"] for q in session["facts"]["params"] if q["type"] == type_name), "a")
    return f"see {data}" + (f" as {view}" if view else "")


# ---------------------------------------------------------------------------------------------------------------------------
# The files.

def has_combos():
    return [dict(zip(HAS, flags)) for flags in itertools.product((False, True), repeat=len(HAS))]


def cue_case(n, tag, room, has, said=(), held=(), counts=None, kind="cue", sentence=None, can=None, inputs=None, turn=None):
    start = dict(counts or {"cues": 0, "points": 0})
    now = {"room": room, "has": has, "can": list(can or CLIENT["verbs"]), "held": list(held), "said": list(said), "counts": start}
    if sentence is not None:
        now["sentence"] = sentence
    if turn is not None:
        now["turn"] = turn
    if inputs is not None:
        now["inputs"] = dict(inputs)
    got = fr.cue_read(tag[1:-1], now)
    return {
        "id": f"{kind}-{n}",
        "inner": tag[1:-1],
        "now": now,
        "out": {"tag": got["tag"], "drops": [{"cue": d["cue"], "code": d["code"]} for d in got["drops"]], "counts": got["counts"]},
    }


def near_misses():
    """Tags that sit just outside the grammar or a limit, each with what it tests."""
    longest, most, points = ff.CUES["tag"]["longest"], ff.CUES["tag"]["most"], ff.CUES["tag"]["points"]
    pad = lambda body, size: "[BOARD " + body + " " * (size - len("[BOARD " + body + "]")) + "]"
    wide = "\U0001d538"   # one scalar, two UTF-16 units: length is counted in scalars
    return [
        ("a lowercase word", "[board show f]", "lesson", {}),
        ("a colon after the word", "[BOARD: show f]", "lesson", {}),
        ("a nested bracket", "[BOARD show [f]]", "lesson", {}),
        ("an odd quote", '[BOARD point "a b]', "lesson", {}),
        ("an empty cue at the end", "[BOARD show f;]", "lesson", {}),
        ("an empty cue at the start", "[BOARD ; show f]", "lesson", {}),
        ("an empty cue between two", "[BOARD show f;; add]", "lesson", {}),
        ("only spaces", "[BOARD  ]", "lesson", {}),
        ("a tag at the longest", pad("show f", longest), "lesson", {}),
        ("a tag one past the longest", pad("show f", longest + 1), "lesson", {}),
        ("a tag at the longest in scalars, longer in UTF-16 units", pad(f'note "{wide * 20}"', longest), "lesson", {}),
        ("a ; inside quotes does not split", '[BOARD point "a; b"]', "lesson", {}),
        ("spaces round cues are trimmed", "[BOARD show f ;  add f ]", "lesson", {}),
        ("one more cue than a lesson holds", "[BOARD " + "; ".join(["show f"] * (most["lesson"] + 1)) + "]", "lesson", {}),
        ("one more cue than an interview holds", "[BOARD " + "; ".join(["clear"] * (most["interview"] + 1)) + "]", "interview", {}),
        ("a point past the points of a reply", "[BOARD " + "; ".join(["point p"] * (points["lesson"] + 1)) + "]", "lesson", {}),
        ("points do not count as cues", "[BOARD " + "; ".join(["point p"] * most["lesson"] + ["show f"]) + "]", "lesson", {}),
        ("a bad cue drops only itself", "[BOARD show f; array a 3; add]", "lesson", {}),
        ("a dropped cue counts toward nothing", "[BOARD " + "; ".join(["run s"] + ["show f"] * most["lesson"]) + "]", "lesson", {}),
        ("a figure written with _ is read with -", "[BOARD show yard_workers; clear Yard_Workers]", "lesson", {}),
        ("a figure before a colon written with _ is read with -", '[BOARD point some_fig:3; callout some_fig:"a_b" "the a_b"]', "lesson", {}),
        ("a name of put keeps its _", "[BOARD put a_b = 1 2]", "lesson", {}),
        ("a part in mixed case or with _ is read as its words", '[BOARD arrow rel:Owner to Pet_Shop "has"; highlight Owner as good named who]', "lesson", {}),
        ("a part in capitals alone stays a placeholder", '[BOARD pointer rel:API "x"]', "lesson", {}),
        ("a placeholder in capitals is no figure", "[BOARD show F; point F:W]", "lesson", {}),
        ("a verb the client does not perform", "[BOARD step]", "lesson", {}),
        ("a verb the rights do not give", "[BOARD show f]", "interview", {}),
        ("a view in an interview", "[BOARD put a = 3 2 4 as chart]", "interview", {}),
        ("the expected answer in a lesson", "[BOARD see out]", "lesson", {}),
        ("the expected answer in an interview", "[BOARD see out]", "interview", {}),
        ("a verb the policy holds", "[BOARD point p]", "interview", {"held": [v for v in CLIENT["verbs"] if v != "clear"]}),
        ("clear is never held", "[BOARD clear]", "interview", {"held": [v for v in CLIENT["verbs"] if v != "clear"]}),
        ("a number in words that nobody said", '[BOARD pointer f:4 "after 12 steps"]', "lesson", {}),
        ("a number in words that was said", '[BOARD pointer f:4 "after 12 steps"]', "lesson", {"said": ["12"]}),
        ("a number with a comma, said without", '[BOARD callout p "about 1,200 a day"]', "lesson", {"said": ["1200"]}),
        ("a number written as an escape", '[BOARD note "\\x35 left"]', "lesson", {}),
        ("a value the learner gave in words, written in digits", '[BOARD note "$20 order, two sellers"]', "interview", {"said": ["I'd like that twenty dollar example"]}),
        ("a value with a word of scale, stored in digits", '[BOARD note "100M users a day"]', "lesson", {"said": ["100000000"]}),
        ("a unit with a prefix, stored in digits", '[BOARD callout p "1 KB each"]', "lesson", {"said": ["1000"]}),
        ("a value the sentence spells", '[BOARD note "$20 order"]', "lesson", {"sentence": "Take a twenty dollar order."}),
        ("a value worked out from given ones is refused in an interview", '[BOARD note "40 in all"]', "interview", {"said": ["twenty and twenty"]}),
        ("a value worked out from given ones alone, none of them in its words, is refused in a lesson too", '[BOARD note "40 in all"]', "lesson", {"said": ["twenty and twenty"]}),
        ("a number one plain step from a number of its words goes up (reading.worked derived)", '[BOARD note "12.5, round up: 13 nodes"]', "lesson", {"said": ["12.5"]}),
        ("a quotient of a number of its words and a given one goes up (reading.worked derived)", '[BOARD note "30 TB a data centre: 13 machines"]', "lesson", {"said": ["30 TB of carts", "2.4 TB a machine"]}),
        ("a number nobody gave and no step reaches is refused in a lesson too", '[BOARD note "777 in all"]', "lesson", {"said": ["twenty and twenty"]}),
        ("a count of time with its unit", '[BOARD note "86,400 s in a day"]', "lesson", {}),
        ("a count of time with no unit is refused", '[BOARD note "divide by 86,400"]', "lesson", {}),
        ("a pointer's words at its limit", '[BOARD pointer f:4 "' + "w" * ff.RULES["marks"]["pointer"]["text"] + '"]', "lesson", {}),
        ("a pointer's words one past its limit are drawn as a callout outside an interview (reading.mends)", '[BOARD pointer f:4 "' + "w" * (ff.RULES["marks"]["pointer"]["text"] + 1) + '"]', "lesson", {}),
        ("an escape counts as one character of a pointer's words", '[BOARD pointer f:4 "\\x22' + "w" * (ff.RULES["marks"]["pointer"]["text"] - 1) + '"]', "lesson", {}),
        ("a callout's words are held to the words token, under its mark's limit", '[BOARD callout p "' + "w" * 60 + '"]', "lesson", {}),
        ("a note's words one past the words token are too-long, not bad-format", '[BOARD note "' + "w" * (ff.WORDS_MOST + 1) + '"]', "lesson", {}),
        ("an interviewer's note one past the words token is too-long", '[BOARD note "' + "w" * (ff.WORDS_MOST + 1) + '"]', "interview", {}),
        ("quoted words in an address past the words token are too-long", '[BOARD point "' + "w" * (ff.WORDS_MOST + 1) + '"]', "lesson", {}),
        ("words past the token in a verb the room lacks are no-right first", '[BOARD pointer f:4 "' + "w" * (ff.WORDS_MOST + 1) + '"]', "interview", {}),
        ("the words token counts as written, an escape as four", '[BOARD note "' + "\\x35" * 16 + '"]', "lesson", {}),
        ("a request past the request token is too-long", '[BOARD draw "' + "w" * (ff.BOUNDS["request"][1] + 1) + '"]', "lesson", {}),
        ("a request under the request token stays bad-format", '[BOARD draw "a box"]', "lesson", {}),
        ("a request at the request token, named, fits the tag", '[BOARD draw "' + "w" * ff.BOUNDS["request"][1] + '" named some-figure]', "lesson", {}),
        ("a number too long and unsaid is typed-number first", '[BOARD pointer f:4 "after 12 steps, then more"]', "lesson", {}),
        ("a number inside an address is a position", '[BOARD bracket f:"a 3" to f:"b 4"]', "lesson", {}),
        ("a name that holds a digit is no number", '[BOARD note "keep p99 low"]', "lesson", {}),
        ("a picture's label is not read for numbers", '[BOARD picture p "the 2nd"]', "lesson", {}),
        ("the counts carry over from an earlier tag", "[BOARD show f; add]", "lesson", {"counts": {"cues": most["lesson"] - 1, "points": 0}}),
        ("points carry over from an earlier tag", "[BOARD point a b]", "lesson", {"counts": {"cues": 0, "points": points["lesson"] - 1}}),
        ("a note that only echoes its sentence, case and punctuation aside", '[BOARD note "Hash, then store!"]', "debrief", {"sentence": "We hash the link, then we store it."}),
        ("a named note in a lesson is a card, held to echo", '[BOARD note "Hash, then store!" named n]', "lesson", {"sentence": "We hash the link, then we store it."}),
        ("a line of a lesson's notes column may restate its sentence", '[BOARD note "Hash, then store!"]', "lesson", {"sentence": "We hash the link, then we store it."}),
        ("a note in a lesson whose words say named is no named note", '[BOARD note "a file named x"]', "lesson", {"sentence": "We keep a file named x."}),
        ("a note that adds a word its sentence lacks", '[BOARD note "hash then store in one table"]', "lesson", {"sentence": "We hash the link, then we store it."}),
        ("an interviewer's note may restate its sentence", '[BOARD note "a twenty dollar order, two sellers"]', "interview",
         {"sentence": "Take a twenty dollar order with two sellers."}),
        ("a note with no sentence given is not checked for echo", '[BOARD note "hash then store"]', "lesson", {}),
        ("a pointer's words may echo its sentence", '[BOARD pointer f:4 "here"]', "lesson", {"sentence": "Look here."}),
        ("an echo past the cues of a reply is echo, which comes before too-many", '[BOARD note "store it"]', "debrief",
         {"sentence": "Then we store it.", "counts": {"cues": most["lesson"], "points": 0}}),
        ("a debrief counts as a lesson", "[BOARD " + "; ".join(["show f"] * (most["lesson"] + 1)) + "]", "debrief", {}),
        ("every argument of a put: rows, a quoted text with an escape, a bare word and a view",
         '[BOARD put a = 1 2.5 / -3 null, b = "x\\x2c y" w as grid]', "lesson", {}),
        ("every argument of a mark", '[BOARD highlight f:a.1 "b c" 2/* as good named hot; bracket 0 to 3 "a run"; arrow f:a>b~2 to g:#2]', "lesson", {}),
        ("the ending of see and picture", '[BOARD see in.a as tree named t; picture p "one" q; picture r named s]', "lesson", {}),
        ("put carries over to each cue of a name and = after it", "[BOARD put a = 1 4 5 7; b = 1 3 4 5; c = 7]", "lesson", {}),
        ("put carries over past a put that is dropped", "[BOARD put a = x as; b = 3]", "lesson", {}),
        ("put carries over in an interview too", "[BOARD put a = 1 2; b = 3]", "interview", {}),
        ("nothing carries over from another verb", "[BOARD see a; b = 3]", "lesson", {}),
        ("a cue of a name and = with nothing before it is no cue", "[BOARD b = 3; put a = 1 2]", "lesson", {}),
        ("several names in one put, one a card of one value, are kept: it is a one-item row", "[BOARD put a = 1 3 4 5, c = 7]", "lesson", {"inputs": {"a": "row", "c": "card"}}),
        ("several names in one put, one a card of several values, are bad-body", "[BOARD put a = 1 3 4 5, c = 7 8]", "lesson", {"inputs": {"a": "row", "c": "card"}}),
        ("the same put, carried over, is two puts the page draws", "[BOARD put a = 1 3 4 5; c = 7]", "lesson", {"inputs": {"a": "row", "c": "card"}}),
        ("several names in one put, one drawn as a grid, are bad-body", "[BOARD put g = 1 2 / 3 4, a = 1 2]", "lesson", {"inputs": {"g": "grid", "a": "row"}}),
        ("several lists in one put are kept", "[BOARD put a = 1 3 4 5, b = 2 2 2 2]", "lesson", {"inputs": {"a": "row", "b": "row"}}),
        ("a name the inputs do not list is left to the page", "[BOARD put a = 1 2, z = 3]", "lesson", {"inputs": {"a": "row"}}),
        ("a card given several values is bad-body", "[BOARD put c = 7 8]", "lesson", {"inputs": {"c": "card"}}),
        ("a card given rows is bad-body", "[BOARD put c = 7 / 8]", "lesson", {"inputs": {"c": "card"}}),
        ("without inputs a put's body is not checked", "[BOARD put a = 1 3 4 5, c = 7]", "lesson", {}),
        ("a put dropped for its body counts toward nothing", "[BOARD put c = 7 8; " + "; ".join(["show f"] * most["lesson"]) + "]", "lesson",
         {"inputs": {"c": "card"}}),
        ("put ends in a view, part by part and named, in that order", "[BOARD put a = 1 2 as array part by part named f]", "lesson", {}),
        ("named before part by part is no put", "[BOARD put a = 1 2 named f part by part]", "lesson", {}),
        ("values that are only the words part by part are values", "[BOARD put a = part by part]", "lesson", {}),
        ("a put's body is checked without its ending", "[BOARD put c = 7 8 named f]", "lesson", {"inputs": {"c": "card"}}),
        # Board coverage: what a teacher draws in a lesson, each picture a cue line the sheet's verbs and views read (board.md).
        ("coverage: boxes and arrows", "[BOARD put flow = phone server \"sends order\" / server db \"reads stock\" / server cache \"checks first\" as network]", "lesson", {"said": ["A request goes from the phone to the server, which reads the database."]}),
        ("coverage: timeline", "[BOARD put lease = 0 10 / 4 12 as spans]", "lesson", {"said": ["The lease runs from second 0 to 10, the pause from 4 to 12."]}),
        ("coverage: state machine", "[BOARD put states = open paid pay / paid used scan / paid open refund as graph]", "lesson", {"said": ["A ticket goes open, then paid, then used, and can be refunded back to open."]}),
        ("coverage: tree walk", "[BOARD put t = 8 3 10 1 6 null 14 as tree]", "lesson", {"said": ["Here is the tree."]}),
        ("coverage: tree walk", "[BOARD highlight t:0 t:1 as good; pointer t:2 \"next\"]", "lesson", {"said": ["We visit 8 then 3."]}),
        ("coverage: graph walk", "[BOARD put g = A B / A C / B D / C D as graph]", "lesson", {"said": ["A to B, A to C, B to D, C to D."]}),
        ("coverage: array with pointers", "[BOARD put a = 1 3 4 7 9 12; pointer a:0 \"left\"; pointer a:5 \"right\"]", "lesson", {"said": ["Left at 0 and right at 5."]}),
        ("coverage: grid", "[BOARD put grid = 0 1 0 / 1 1 0 / 0 0 1 as grid; highlight grid:1/1 as accent]", "lesson", {"said": ["A 3 by 3 grid of 0 and 1."]}),
        ("coverage: made-up table", "[BOARD put kv = key value / cart:7 \"3 items\" / cart:9 \"1 item\" as table]", "lesson", {"said": ["Two columns, key and value."]}),
        ("coverage: small chart", "[BOARD put load = 10 20 35 40 as line]", "lesson", {"said": ["Requests rise from 10 to 40 over 4 hours."]}),
        ("coverage: bars", "[BOARD put ops = 600 200 as bars]", "lesson", {"said": ["Reads 600, writes 200."]}),
        ("coverage: formula", "[BOARD note \"s\\x5bi\\x5d = s\\x5bi-1\\x5d + x\\x5bi\\x5d\"]", "lesson", {"said": ["Each prefix sum adds the next value."]}),
        ("coverage: matrix", "[BOARD put m = 1 2 / 3 4 as matrix]", "lesson", {"said": ["A 2 by 2 matrix."]}),
        ("coverage: comparison", "[BOARD put compare = \"\" SQL \"key-value\" / joins yes no / scale \"one machine\" \"many machines\" as table]", "lesson", {"said": ["SQL against key-value."]}),
        ("coverage: request and response", "[BOARD put talk = client server \"GET /cart\" / server db \"read cart\" / db server rows / server client \"200 OK\" as sequence]", "lesson", {"said": ["The client asks the server, the server asks the database."]}),
        ("coverage: stack", "[BOARD put st = 3 5 8 as stack]", "lesson", {"said": ["Push 3, 5, 8."]}),
        ("coverage: queue", "[BOARD put q = job1 job2 job3 as list; pointer q:0 \"front\"; pointer q:2 \"back\"]", "lesson", {"said": ["A queue with a front and a back."]}),
        ("coverage: hash ring", "[BOARD put ring = n1 n2 / n2 n3 / n3 n4 / n4 n1 as graph]", "lesson", {"said": ["Four nodes on a ring."]}),
        ("coverage: cache hits", "[BOARD put lookups = key result / a hit / b miss / a hit as table; highlight lookups:2/* as bad; highlight lookups:1/* lookups:3/* as good]", "lesson", {"said": ["Two hits and a miss."]}),
        ("coverage: ml curve", "[BOARD put loss = 2.3 1.4 0.9 0.6 0.4 as line]", "lesson", {"said": ["Loss falls from 2.3 to 0.4 over 5 epochs."]}),
        ("coverage: sql join", "[BOARD put orders = id user / 1 u1 / 2 u2 as table; put users = id name / u1 Ann / u2 Bo as table]", "lesson", {"said": ["Orders and users joined on user id."]}),
        ("coverage: sql join", "[BOARD arrow orders:1/1 to users:1/0 \"match\"]", "lesson", {"said": ["Row one matches Ann."]}),
        ("coverage: class change", "[BOARD put cls = Account Checking \"is a\" / Account Savings \"is a\" / Ledger Account holds as network]", "lesson", {"said": ["Account and its kinds."]}),
        ("coverage: hierarchy", "[BOARD put calls = \"fib(3)\" null \"\" / \"fib(2)\" \"fib(3)\" \"\" / \"fib(1)\" \"fib(3)\" \"\" as hierarchy]", "lesson", {"said": ["The calls fib 3 then fib 2 and fib 1."]}),
        ("a note of four lines", '[BOARD note "a" "b" "c" "d"]', "lesson", {}),
        ("a note of empty lines once its escapes are filled is bad-format", '[BOARD note "\\x0a" "\\x0a"]', "lesson", {}),
        ("a note with one line empty is kept", '[BOARD note "a" "\\x0a"]', "lesson", {}),
        ("a note of five lines is no note", '[BOARD note "a" "b" "c" "d" "e"]', "lesson", {}),
        # A note's lines parted with ; (reading.lines).
        ("texts after ; continue the note before them", '[BOARD note "A fires: passes"; "A repeats at once: stopped"; "A repeats after B fires: refused"]', "lesson", {}),
        ("texts after ; go before the note's named", '[BOARD note "a" named n; "b" "c"]', "lesson", {}),
        ("texts after ; past the note's most lines are dropped, the hint naming the most", '[BOARD note "a" "b" "c"; "d"; "e"]', "lesson", {}),
        ("several texts after ; that would pass the most stay their own cue", '[BOARD note "a" "b"; "c" "d" "e"]', "lesson", {}),
        ("texts after a verb that takes no lines are no cue", '[BOARD show f; "x"]', "lesson", {}),
        ("texts after a note after another cue are no cue", '[BOARD note "a"; show f; "b"]', "lesson", {}),
        ("continued lines are read for numbers", '[BOARD note "first"; "then 7"]', "lesson", {"said": ["nothing"]}),
        ("continued lines in an interview", '[BOARD note "a"; "b"]', "interview", {}),
        ("a typed number on a note's second line is read", '[BOARD note "first" "then 7"]', "lesson", {"said": ["nothing"]}),
        ("a note echoes its sentence only when every line does", '[BOARD note "hash it" "store it"]', "debrief", {"sentence": "We hash it and store it."}),
        # Bare words (tokens.value): any run with no space, quote, bracket, semicolon or comma that is no number whole.
        ("bare words may hold signs and digits", "[BOARD put s = set w / none 0 / 1+4 x1 n-1 a_b 3.5K -x 1/2]", "lesson", {}),
        ("a number whole stays a number, a word after it a word", "[BOARD put a = -3 2.5 2.5.1 07]", "lesson", {}),
        ("a lone = is no value", "[BOARD put a = x = 3]", "lesson", {}),
        ("a lone / between values is a row break, joined it is a word", "[BOARD put a = 1 / 2 1/2]", "lesson", {}),
        ("a word a cue keeps is no value, joined to more it is", '[BOARD put a = as-is to1 named_x "as"]', "lesson", {}),
        ("a comma ends a value in an interview", "[BOARD put a = 1,2]", "interview", {}),
        ("a comma between values is left out outside an interview (reading.mends)", "[BOARD put a = 1,2]", "lesson", {}),
        ("a quote escaped with a backslash is read as \\x22 (reading.mends)", '[BOARD note "\\"saved\\" only after 2 disks"]', "lesson", {"said": ["2"]}),
        ("a part written with a capital is read as its words (reading.mends)", "[BOARD point scan:M-2]", "lesson", {}),
        ("a note's text past the words token is split into two lines (reading.mends)", '[BOARD note "' + "word " * 14 + 'end"]', "lesson", {}),
        ("a comma and a space start the next name", "[BOARD put a = 1+4 2, b = n-1]", "lesson", {}),
        ("bare words in try", "[BOARD try a = x1 y+z, b = 3]", "lesson", {"turn": "x1 y+z and 3"}),
        ("bare words before part by part and named", "[BOARD put a = 1+4 n-1 part by part named f]", "lesson", {}),
        ("bare words before a view", "[BOARD put a = i+1 j-1 as array]", "lesson", {}),
        # Worked numbers (reading.worked).
        ("a statement that holds, from numbers the learner said", '[BOARD note "37 x 43 = 1591"]', "lesson", {"said": ["37 and 43"]}),
        ("a statement that does not hold", '[BOARD note "37 x 43 = 1600"]', "lesson", {"said": ["37 and 43"]}),
        ("the same statement in an interview", '[BOARD note "37 x 43 = 1591"]', "interview", {"said": ["37 and 43"]}),
        ("the same statement in a help room before the solution is shown", '[BOARD note "37 x 43 = 1591"]', "help", {"said": ["37 and 43"]}),
        ("the same statement in a debrief", '[BOARD note "37 x 43 = 1591"]', "debrief", {"said": ["37 and 43"]}),
        ("a statement in plain words", '[BOARD pointer f:4 "12 times 4 is 48"]', "lesson", {"said": ["12", "4"]}),
        ("an approximate statement within its digits", '[BOARD note "10B / 100K s ≈ 100K a second"]', "lesson", {"said": ["10B a day", "100K seconds"]}),
        ("an approximate statement past its digits", '[BOARD note "10B / 100K s ≈ 90K a second"]', "lesson", {"said": ["10B a day", "100K seconds"]}),
        ("a value written rounded after = holds as ≈ does (reading.worked derived)", '[BOARD note "10 / 3 = 3.33"]', "lesson", {"said": ["10", "3"]}),
        ("a rounded value with about", '[BOARD note "10 / 3 is about 3.3"]', "lesson", {"said": ["10", "3"]}),
        ("a chain: a result works the next statement", '[BOARD note "2 x 3 = 6, 6 + 1 = 7"]', "lesson", {"said": ["2 and 3", "1"]}),
        ("a result used in the same statement's working", '[BOARD note "2 x 3 = 6 + 1 = 7"]', "lesson", {"said": ["2 and 3", "1"]}),
        ("a result repeated after its statement", '[BOARD note "2 x 3 = 6" "so 6 rows"]', "lesson", {"said": ["2 and 3"]}),
        ("a result before its working holds", '[BOARD note "12 = 3 x 4"]', "lesson", {"said": ["3", "4"]}),
        ("a share with %", '[BOARD callout p "80% of 1M = 800K"]', "lesson", {"said": ["80%", "1M users"]}),
        ("units and scales on every side", '[BOARD note "100M users x 2 KB = 200 GB"]', "lesson", {"said": ["100 million users", "2 KB"]}),
        ("commas in a number", '[BOARD note "1,024 x 2 = 2,048"]', "lesson", {"said": ["1024", "2"]}),
        ("brackets in a statement", '[BOARD note "(2 + 3) x 4 = 20"]', "lesson", {"said": ["2 3 4"]}),
        ("a comparison that holds", '[BOARD note "3 x 4 = 12 > 10"]', "lesson", {"said": ["3 4 10"]}),
        ("a comparison that does not hold", '[BOARD note "3 x 4 = 12 > 20"]', "lesson", {"said": ["3 4 20"]}),
        ("a division by zero", '[BOARD note "6 / 0 = 1"]', "lesson", {"said": ["6 and 0"]}),
        ("a wrong statement whose numbers are all given is not checked", '[BOARD note "2 x 3 = 7"]', "lesson", {"said": ["2 3 7"]}),
        ("algebra is not checked", '[BOARD note "x + 1 = 6"]', "lesson", {"said": ["1"]}),
        ("a bare product of two given numbers, with no working, is refused in a lesson too", '[BOARD note "total 1591"]', "lesson", {"said": ["37 and 43"]}),
        ("a bare worked number is refused in an interview", '[BOARD note "total 1591"]', "interview", {"said": ["37 and 43"]}),
        ("a statement that holds goes up though an operand nobody gave (reading.worked derived)", '[BOARD note "37 x 50 = 1850"]', "lesson", {"said": ["37"]}),
        ("a statement that does not hold is refused whatever was given", '[BOARD note "37 x 50 = 1900"]', "lesson", {"said": ["37"]}),
        ("a given number rounded to the figures written goes up (reading.worked derived)", '[BOARD note "each machine takes 43 MB/s"]', "lesson", {"said": ["Each node takes 42.9 MB/s."]}),
        ("with about before it, a number within a twentieth of a given one goes up", '[BOARD note "about 41 MB/s a machine"]', "lesson", {"said": ["Each node takes 42.9 MB/s."]}),
        ("with about before it, a number further off is still refused", '[BOARD note "around 50 MB/s a machine"]', "lesson", {"said": ["Each node takes 42.9 MB/s."]}),
        ("a power written raised reads as ^ (reading.worked derived)", '[BOARD note "3000³ ÷ 6 ≈ 4.5 billion sums"]', "lesson", {"said": ["3000 and 6"]}),
        ("a statement and its units, a rate after a /", '[BOARD note "200K x 3 + 600K x 2 = 1.8M ops/s"]', "lesson", {"said": ["200K 600K 3 2"]}),
        ("a result rounded up from a quotient of given numbers", '[BOARD note "410K / 30K, rounded up: 14 shards"]', "lesson", {"said": ["410K and 30K"]}),
        ("a whole given number is no rounding of the next one up", '[BOARD callout f:a "waits 50 now"]', "lesson", {"said": ["Next: i 2, t 49."]}),
        ("a big number said in words goes up in its short form (reading.forms spelt)", '[BOARD note "27B tries, about 4.5B groups"]', "lesson",
         {"said": ["That is twenty-seven billion tries, about four and a half billion groups."]}),
        ("a decimal said in words, then rounded down after an arrow", '[BOARD note "round down: 14.985 → 14 cents"]', "lesson",
         {"said": ["Nine hundred ninety-nine cents would earn fourteen point nine eight five."]}),
        ("a decimal two given numbers make exactly goes up", '[BOARD note "14.985 → 14 cents"]', "lesson", {"said": ["999 cents at a rate of 0.015"]}),
        ("a decimal two given numbers make only nearly is refused", '[BOARD note "14.98 cents"]', "lesson", {"said": ["999 cents at a rate of 0.015"]}),
        # Structure (reading.worked structure), in every room.
        ("an index with a letter is structure", '[BOARD note "s\\x5bi\\x5d = s\\x5bi-1\\x5d + x\\x5bi\\x5d"]', "lesson", {}),
        ("index and size expressions are structure", '[BOARD note "n+1, a\\x5b2k\\x5d, 2k+1, n/2, k^2"]', "interview", {}),
        ("an index with spaces is no structure", '[BOARD note "i - 1"]', "lesson", {}),
        ("a rate is no structure", '[BOARD note "100K/s and 60/s"]', "interview", {}),
        ("a scale joined to a sign is no structure", '[BOARD note "10K-1"]', "lesson", {}),
        # A put is not read for numbers, in any room.
        ("a put of worked values is unchanged: its values are not read for numbers", '[BOARD put calc = 2 x 3 "=" 6 as row]', "lesson", {"said": ["nothing"]}),
        ("a put of values is unchanged in an interview", "[BOARD put a = 1591 6]", "interview", {"said": ["nothing"]}),
    ]


def hint_cases():
    """Drops whose hints a runner compares exactly: where a cue stops fitting its form (tag.checks bad-format) and a worked number's
    hint (reading.worked refused)."""
    tags = [
        ("a put with no name", "[BOARD put 1 2 3]", "lesson", {}),
        ("a value with a comma", "[BOARD put a = 1,2]", "interview", {}),
        ("a value that is a kept word", "[BOARD put a = as b]", "lesson", {}),
        ("a put cut short", "[BOARD put a =]", "lesson", {}),
        ("a put ending in as", "[BOARD put a = x as]", "lesson", {}),
        ("a word past a whole show", "[BOARD show f g]", "lesson", {}),
        ("a pointer's words unquoted", "[BOARD pointer f:4 here]", "lesson", {}),
        ("a word past a put's view", "[BOARD put a = 1 2 as table extra]", "lesson", {}),
        ("a bracket with no to", '[BOARD bracket 1 4 "x"]', "lesson", {}),
        ("a try with no =", "[BOARD try a 3]", "lesson", {}),
        ("a tone that is none", "[BOARD highlight f:1 as hot]", "lesson", {}),
        ("a long word is cut", "[BOARD show f " + "w" * 50 + "]", "lesson", {}),
        ("a placeholder named", "[BOARD point F:W here]", "lesson", {}),
        ("no verb", "[BOARD sketch f]", "lesson", {}),
        ("a statement that does not hold", '[BOARD note "37 x 43 = 1600"]', "lesson", {"said": ["37 and 43"]}),
        ("an approximate statement past its digits", '[BOARD note "10B / 100K s ≈ 90K a second"]', "lesson", {"said": ["10B a day", "100K seconds"]}),
        ("a comparison that does not hold", '[BOARD note "3 x 4 = 12 > 20"]', "lesson", {"said": ["3 4 20"]}),
        ("a division by zero", '[BOARD note "6 / 0 = 1"]', "lesson", {"said": ["6 and 0"]}),
        ("an operand nobody gave", '[BOARD note "37 x 50 = 1900"]', "lesson", {"said": ["37"]}),
        ("a bare worked number in a lesson", '[BOARD note "total 1591"]', "lesson", {"said": ["37"]}),
        ("a bare worked number in an interview", '[BOARD note "total 1591"]', "interview", {"said": ["37"]}),
        ("a statement in an interview", '[BOARD note "37 x 43 = 1591"]', "interview", {"said": ["37 and 43"]}),
    ]
    cases = []
    for n, (what, tag, room, extra) in enumerate(tags, 1):
        case = cue_case(n, tag, room, EVERY, extra.get("said", ()), kind="hint")
        got = fr.cue_read(tag[1:-1], case["now"])
        case["out"]["drops"] = [{"cue": d["cue"], "code": d["code"], "hint": d["hint"]} for d in got["drops"]]
        cases.append({"what": what, **case})
    return {"about": "Drops whose hint a runner compares exactly, as well as their code: where a cue stops fitting its verb's form and what "
                     "fits there (formats/cues.json tag.checks bad-format), and a worked number's hint (reading.worked refused). " + COMPARE_CUES,
            "cases": cases}


def cue_files():
    good, bad, near = [], [], []
    n = 0
    for tag in ff.CUES["good"]:
        for room in ROOMS:
            for has in (EVERY, NOTHING):
                n += 1
                good.append(cue_case(n, tag, room, has))
    for entry in ff.CUES["bad"]:
        for room in ROOMS:
            for has in (EVERY, NOTHING):
                n += 1
                bad.append(cue_case(n, entry["tag"], room, has))
    for what, tag, room, extra in near_misses():
        n += 1
        case = cue_case(n, tag, room, EVERY, extra.get("said", ()), extra.get("held", ()), extra.get("counts"), sentence=extra.get("sentence"),
                        inputs=extra.get("inputs"), turn=extra.get("turn"))
        near.append({"what": what, **case})
    return {
        "cues/good.json": {"about": "Every good tag of formats/cues.json in each room, on a question that has everything and on one that has nothing. " + COMPARE_CUES, "cases": good},
        "cues/bad.json": {"about": "Every bad tag of formats/cues.json in each room, the same way. " + COMPARE_CUES, "cases": bad},
        "cues/near.json": {"about": "Tags just outside the grammar or a limit, with the checks' order, the counts, the policy, typed numbers and the arguments. " + COMPARE_CUES, "cases": near},
    }


def resolve_files(ids):
    """resolve/examples.json, resolve/rooms.json, resolve/mutations.json and resolve/rulings.json; and the resolved figures
    by case id, for the address and reveal files."""
    cases, rooms, mutations, resolved = [], [], [], {}
    for ex in examples():
        case, got = resolve_case(ids, "resolve", ex["figure"], session_of(ex))
        cases.append(case)
        if got:
            resolved[case["id"]] = got
        if ex["room"] != "interview":
            other, _ = resolve_case(ids, "room", ex["figure"], session_of(ex, "interview"), "the same figure in an interview")
            rooms.append(other)
        if fr.needs_run(ex["figure"]):
            continue
        s = session_of(ex)
        changed = [("one part taken out", removed(ex["figure"])), ("one id given twice", doubled(ex["figure"]))]
        changed += [(f"one past the limit {limit}", d) for limit, d in over_limits(ex["figure"], s["room"])]
        if s["room"] != "interview":
            # The same limits in an interview, where they are smaller than the schema's, so each is met as too-many and not
            # only as the schema's bad-format. An interview shows only code's figures, so the figure is made code's.
            smaller = {l["id"] for l in ff.RULES["limits"]["list"] if l["interview"] < l[fr.LIMIT_ROOM[s["room"]]]}
            as_code = dict(ex["figure"], made="code")
            for limit, d in over_limits(as_code, "interview"):
                if ex["figure"].get("made") == "code" or limit in smaller:
                    what = f"one past the limit {limit} in an interview" + ("" if ex["figure"].get("made") == "code" else ", the figure made code's")
                    case, _ = resolve_case(ids, "mutation", d, session_of(ex, "interview"), what)
                    mutations.append(case)
        changed += [(f"a change that earns {code}", d) for code, d in breaks(ex["figure"])]
        for what, doc in changed:
            if doc is not None:
                case, got = resolve_case(ids, "mutation", doc, s, what)
                mutations.append(case)
                if got:
                    resolved[case["id"]] = got
        grown = grown_value(ex)
        if grown:
            case, got = resolve_case(ids, "mutation", ex["figure"], grown, "the test's value made one past a limit, so a from makes too many")
            mutations.append(case)
    rulings = ruling_cases(ids)
    for case in rulings:
        if "refuse" not in case["out"]:
            resolved[case["id"]] = case["out"]
    files = {
        "resolve/examples.json": {"about": "Every example figure of formats/examples in the room its entry names (a lesson where it names none). " + COMPARE_RESOLVE, "cases": cases},
        "resolve/rooms.json": {"about": "Every example figure in an interview, where only code's figures are shown. " + COMPARE_RESOLVE, "cases": rooms},
        "resolve/mutations.json": {"about": "Every example figure that needs no run, changed by a rule: a part taken out, an id given twice, a list one past each limit it has, a change for each refusal code the data alone can earn, and a test value grown past a limit. what says which. " + COMPARE_RESOLVE, "cases": mutations},
        "resolve/rulings.json": {"about": "Figures made by rule from the examples to state a ruling: the slot just outside a list (R7), a placeholder with no value (R4), a card from a map (R5), a join (R6), tone by value and tones that tell values apart, a figure with no reveal, a scene. what says which. " + COMPARE_RESOLVE, "cases": rulings},
    }
    return files, resolved


def grown_value(ex):
    """The example's session with the first list its figure is made from grown one past the room's strip limit."""
    f = ex["facts"]
    if not f or not f.get("example") or "args" not in f["example"]:
        return None
    text = json.dumps(ex["figure"])
    for name, value in f["example"]["args"].items():
        if isinstance(value, list) and value and "{{in." + name + "}}" in text and not isinstance(value[0], list):
            limit = max(l[fr.LIMIT_ROOM[ex["room"]]] for l in ff.RULES["limits"]["list"] if l.get("count") and "of" not in l)
            g = copy.deepcopy(f)
            g["example"]["args"][name] = [value[i % len(value)] for i in range(max(limit, ff.MOST_PARTS) + 1)]
            return {"room": ex["room"], "facts": g, "values": ex["values"], "figures": ex["menu"]}
    return None


def ruling_cases(ids):
    """Figures that state rulings, each made from an example figure by a rule."""
    out = []
    exs = examples()
    by = lambda pred: next((e for e in exs if not fr.needs_run(e["figure"]) and pred(e["figure"])), None)
    # R7: a row made from a list, with marks at a position filled one past the end and one before the start.
    def values(e):
        args = (((e["facts"] or {}).get("example") or {}).get("args") or {})
        return [("in." + k, v) for k, v in args.items()] + [("given." + k, v) for k, v in e["figure"].get("data", {}).get("given", {}).items()]
    listed = lambda e, text: any(isinstance(v, list) and "{{" + k + "}}" in text for k, v in values(e))
    ex = next((e for e in exs if not fr.needs_run(e["figure"]) and e["figure"].get("form") == "row"
               and any("from" in s and listed(e, s["from"].get("each", "")) for s in e["figure"]["row"]["strips"])), None)
    if ex:
        strip = next(s for s in ex["figure"]["row"]["strips"] if "from" in s and listed(ex, s["from"].get("each", "")))
        name = re.search(r"\{\{((?:in|given)\.[A-Za-z_]\w*)\}\}", strip["from"]["each"]).group(1)
        for what, place, kind in (("a pointer one past the last cell, filled from a value", "{{" + name + ".$len}}", "pointer"),
                                  ("a pointer one before the first cell, filled from a value", "{{" + name + ".$len}}-{{" + name + ".$len}}-1", "pointer"),
                                  ("a cross one past the last cell is hidden", "{{" + name + ".$len}}", "cross"),
                                  ("a pointer two past the last cell is hidden", "{{" + name + ".$len}}+1", "pointer")):
            d = copy.deepcopy(ex["figure"])
            d["marks"] = [{"kind": kind, "at": [f"{strip['id']}.{place}"], **({"text": "past"} if kind == "pointer" else {})}]
            case, _ = resolve_case(ids, "ruling", d, session_of(ex), "R7: " + what)
            out.append(case)
    ex = by(lambda d: d.get("form") == "grid" and "from" in d["grid"] and "{{in." in d["grid"]["from"].get("each", ""))
    if ex:
        name = re.search(r"\{\{in\.([A-Za-z_]\w*)\}\}", ex["figure"]["grid"]["from"]["each"]).group(1)
        for what, place in (("a row of a grid one past the last row", "{{in." + name + ".$len}}/*"),
                            ("a row of a grid one before the first row", "{{in." + name + ".$len}}-{{in." + name + ".$len}}-1/*")):
            d = copy.deepcopy(ex["figure"])
            d["marks"] = [{"kind": "highlight", "at": [place], "tone": "good"}]
            case, _ = resolve_case(ids, "ruling", d, session_of(ex), "R7: " + what)
            out.append(case)
    # R7 in a scene: a row one past the last row of each figure made from a value, measured on that figure alone.
    made_grid = lambda m: m.get("form") == "grid" and fr.lone(m["grid"].get("from", {}).get("each", ""))
    ex = by(lambda d: "figures" in d and sum(1 for m in d["figures"] if made_grid(m)) >= 2)
    if ex:
        for i, member in enumerate(ex["figure"]["figures"]):
            if made_grid(member):
                name = fr.lone(member["grid"]["from"]["each"])
                d = copy.deepcopy(ex["figure"])
                d["figures"][i]["marks"] = [{"kind": "highlight", "at": ["{{" + name + ".$len}}/*"], "tone": "good"}]
                case, _ = resolve_case(ids, "ruling", d, session_of(ex), f"R7: a row one past the last row of the scene's figure {i + 1}")
                out.append(case)
    def linked(e):
        spec = e["figure"].get(e["figure"].get("form"), {}).get("from", {}) if isinstance(e["figure"].get(e["figure"].get("form")), dict) else {}
        m = re.fullmatch(r"\{\{in\.([A-Za-z_]\w*)\}\}", spec.get("root", ""))
        types = {p["name"]: p["type"] for p in (e["facts"] or {}).get("params", [])}
        return m and fr.link_places(types.get(m.group(1), ""))[0] and fr.link_places(types.get(m.group(1), ""))[1]
    ex = next((e for e in exs if not fr.needs_run(e["figure"]) and linked(e)), None)
    if ex:
        d = copy.deepcopy(ex["figure"])
        spec = d[d["form"]]["from"]
        name = re.fullmatch(r"\{\{in\.([A-Za-z_]\w*)\}\}", spec["root"]).group(1)
        links, others = fr.link_places({p["name"]: p["type"] for p in ex["facts"]["params"]}[name])
        spec["label"] = "{{." + links[0] + "." + others[0] + "}}"
        case, _ = resolve_case(ids, "ruling", d, session_of(ex), "R4: a from's words read a place some items lack: those parts are absent and hold their slots")
        out.append(case)
    # R5: a card made from a value's items; a card of a hidden type.
    ex = by(lambda d: "data" in d and "given" in d["data"] and any(isinstance(v, list) for v in d["data"]["given"].values()) and d.get("made") != "drawer")
    if ex:
        name = next(k for k, v in ex["figure"]["data"]["given"].items() if isinstance(v, list))
        d = {"format": 1, "id": ex["figure"]["id"], "form": "card", "made": ex["figure"]["made"], "data": {"given": ex["figure"]["data"]["given"]},
             "card": {"from": {"each": "{{given." + name + "}}"}}}
        case, _ = resolve_case(ids, "ruling", d, session_of(ex), "R5: a card's from makes items, a key and a value each")
        out.append(case)
    # Tone by value: each by word of closed.compare on a row made from a list.
    ex = by(lambda d: d.get("form") == "row" and any("from" in s and "tones" in s["from"] for s in d["row"]["strips"]))
    if ex:
        strip_at = next(i for i, s in enumerate(ex["figure"]["row"]["strips"]) if "from" in s and "tones" in s["from"])
        for how in ff.RULES["closed"]["compare"]:
            d = copy.deepcopy(ex["figure"])
            spec = d["row"]["strips"][strip_at]["from"]
            first = spec["tones"][0]
            spec["tones"] = [{"is": first["is"] if how == "in" else "3", "by": how, "tone": "good"}]
            case, _ = resolve_case(ids, "ruling", d, session_of(ex), f"tone by value compared with {how}")
            out.append(case)
        d = copy.deepcopy(ex["figure"])
        spec = d["row"]["strips"][strip_at]["from"]
        spec.pop("tones")
        spec["tone"] = "{{.}}"
        case, _ = resolve_case(ids, "ruling", d, session_of(ex), "a tone with no tones tells values apart with c1 to c6, a seventh value taking none")
        out.append(case)
    # A bare position is a cell's place counted across the strips, the earlier strips' cells first (address.targets).
    ex = by(lambda d: d.get("form") == "row")
    if ex:
        d = copy.deepcopy(ex["figure"])
        d.pop("marks", None)
        d.pop("reveal", None)
        d["row"] = {"strips": [{"label": "before", "cells": [{"text": t} for t in "abc"]},
                               {"label": "after", "cells": [{"text": t} for t in "abxyz"]},
                               {"label": "last", "cells": [{"text": t} for t in "ghi"]}]}
        case, _ = resolve_case(ids, "ruling", d, session_of(ex), "every cell of a row answers to its place counted across the strips, a strip of the same length included")
        out.append(case)
    # Closed words a figure can hold with no run, each set on an example of its form that lacks it.
    for what, pred, change in closed_word_rules():
        ex = by(pred)
        if ex:
            for word, d, node, key in change(ex["figure"]):
                out_, _ = resolve_out(d, session_of(ex))
                other = re.split(r"[./]", out_.get("refuse", {}).get("at", ""))[-1]
                if out_.get("refuse", {}).get("code") == "bad-body" and other in node and other != key:
                    del node[other]   # a setting of the example the word does not allow is left out, so the word is read
                case, _ = resolve_case(ids, "ruling", d, session_of(ex), f"{what}: {word}")
                out.append(case)
    return out + value_rulings(ids, by) + example_rulings(ids, by)


def example_rulings(ids, by):
    """A writer's figure in an interview is its example groups (formats/figure.json reveal.role): cut from the rest, with the
    rest's marks, its alt and its caption; whole when every group is an example; refused with no-right at reveal when the
    examples don't stand without what was cut."""
    out = []
    ex = by(lambda d: d.get("made") == "writer" and ff.opens_with_example(d) and len(d.get("reveal", [])) > 1 and d.get("form") == "row")
    if ex:
        d = copy.deepcopy(ex["figure"])
        groups = [g["id"] for g in d["reveal"]]
        d["alt"] = "What the whole figure shows, the answer included."
        d["caption"] = "A caption that speaks of the whole figure."
        d["marks"] = [{"kind": "highlight", "at": ["0"], "tone": "accent"},
                      {"kind": "callout", "at": ["0"], "text": "the answer's own words", "reveal": groups[-1]}]
        case, _ = resolve_case(ids, "ruling", d, session_of(ex, "interview"), "in an interview a writer's figure is its example groups: the "
                               "later groups' parts and marks, its alt and its caption are cut")
        out.append(case)
        d = copy.deepcopy(ex["figure"])
        for g in d["reveal"]:
            g["role"] = "example"
        case, _ = resolve_case(ids, "ruling", d, session_of(ex, "interview"), "in an interview a figure whose groups are all examples is shown whole")
        out.append(case)
    ex = by(lambda d: d.get("form") == "network" and len(d["network"].get("nodes", [])) > 3 and "from" not in d["network"] and not d["network"].get("groups") and "figures" not in d)
    if ex:
        d = copy.deepcopy(ex["figure"])
        d.pop("marks", None)
        d["made"] = "writer"
        d["reveal"] = [{"id": "case", "role": "example", "label": "two of the boxes"}, {"id": "rest", "role": "answer", "label": "the rest"}]
        for i, node in enumerate(d["network"]["nodes"]):
            node.pop("reveal", None)
            if i >= 2:
                node["reveal"] = "rest"
        for edge in d["network"]["edges"]:
            edge.pop("reveal", None)
        case, _ = resolve_case(ids, "ruling", d, session_of(ex, "interview"), "in an interview a network keeps its example boxes and the "
                               "edges between them; an edge to a box cut goes with it")
        out.append(case)
    ex = by(lambda d: d.get("form") == "grid" and "from" not in d["grid"] and d["grid"].get("columns") and len(d["grid"].get("cells", [])) > 1)
    if ex:
        d = copy.deepcopy(ex["figure"])
        d.pop("marks", None)
        d["made"] = "writer"
        d["reveal"] = [{"id": "heads", "role": "example", "label": "the columns"}, {"id": "rows", "role": "answer", "label": "the rows"}]
        case, _ = resolve_case(ids, "ruling", d, session_of(ex, "interview"), "in an interview a grid whose example group is only its "
                               "headings: its rows are cut, so it holds no cells and is refused with no-right")
        out.append(case)
    return out


def value_rulings(ids, by):
    """Figures over given values that state how values compare, tint, read and derive, each where a text and a value differ."""
    out = []
    ex = by(lambda d: d.get("form") == "row" and "given" in d.get("data", {}))
    if not ex:
        return out
    base = {"format": 1, "id": ex["figure"]["id"], "made": ex["figure"]["made"]}
    s = session_of(ex)
    def case(what, form, given, body, **more):
        d = {**base, "form": form, "data": {"given": given, **more.pop("data", {})}, form: body, **more}
        out.append(resolve_case(ids, "ruling", d, s, what)[0])
    numbers = [10, 5, 1, 100, 9]   # numbers whose texts order differently from them
    for how in ("lt", "ge"):
        case(f"tone by value with {how} and no tone compares the item, a number, as a number", "row", {"v": numbers, "mid": 5},
             {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "tones": [{"is": "{{given.mid}}", "by": how, "tone": "good"}]}}]})
    case("tone by value against a literal compares a number item as a number", "row", {"v": numbers},
         {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "tones": [{"is": "5", "by": "lt", "tone": "good"}]}}]})
    case("tone by value on digits compares the number, not its digits", "row", {"v": numbers, "mid": 5},
         {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "digits": {"base": 2}, "tones": [{"is": "{{given.mid}}", "by": "ge", "tone": "good"}]}}]})
    case("tone by value compares a text item as a text", "row", {"v": ["c", "a", "10"], "mid": "b"},
         {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "tones": [{"is": "{{given.mid}}", "by": "lt", "tone": "good"}]}}]})
    case("tone by value on an object item compares its words, a number when they read as one", "row", {"v": [{"n": 10}, {"n": 1}], "mid": 5},
         {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "label": "{{.n}}", "tones": [{"is": "{{given.mid}}", "by": "lt", "tone": "good"}]}}]})
    case("a grid made by from compares each cell's words as a number when they read as one", "grid", {"rows": [[10, 5], [1, 100]], "mid": 5},
         {"from": {"each": "{{given.rows}}", "tones": [{"is": "{{given.mid}}", "by": "lt", "tone": "good"}]}})
    case("a written grid compares each cell's words as a number when they read as one", "grid", {"a": 10, "b": 5},
         {"cells": [["{{given.a}}", "{{given.b}}"]], "tones": [{"is": "{{given.b}}", "by": "le", "tone": "good"}]})
    case("a grid whose row tones give one text two tones is refused", "grid", {"rows": [["a", "x"], ["b", "x"]]},
         {"from": {"each": "{{given.rows}}", "tone": "{{.[0]}}"}})
    case("the cells that square a short row take no part in a clash of row tones", "grid", {"rows": [["a", "x"], ["b"]]},
         {"from": {"each": "{{given.rows}}", "tone": "{{.[0]}}"}})
    case("an @ in words is no address, so the figure needs no run", "row", {"v": ["b@W", "c"]},
         {"strips": [{"id": "s", "from": {"each": "{{given.v}}"}}]}, caption="b@W waits")
    case("a space is a point with a value, not an absent one", "chart", {"s": "a b"},
         {"x": {"kind": "index"}, "series": [{"id": "s", "kind": "columns", "from": {"each": "{{given.s}}"}}]})
    shown = {"items": [{"key": "d", "value": "{{given.d}}"}]}
    for what, given, formula in (("% floors a double as the solution's language does", {"a": 1, "b": 0.1}, "a % b"),
                                 ("// floors a double as the solution's language does", {"a": 1, "b": 0.1}, "a // b"),
                                 ("% takes the divisor's sign", {"a": -7.5, "b": 2}, "a % b"),
                                 ("a whole number past 2^53 is the nearest double", {"a": 2 ** 53 + 1, "b": 1}, "a + b"),
                                 ("round rounds the double's exact value", {"a": 2.675, "b": 2}, "round(a, b)"),
                                 ("round takes an exact half to the even neighbour", {"a": 0.125, "b": 2}, "round(a, b)"),
                                 ("a space before the first name is no formula", {"a": 6, "b": 4}, " a + b"),
                                 ("a line break is no formula", {"a": 6, "b": 4}, "a\n+ b"),
                                 ("a comment is no formula", {"a": 6, "b": 4}, "a + b # sum"),
                                 ("a comma with no argument after it is no formula", {"a": 6, "b": 4}, "round(a, )"),
                                 ("round's places are a whole number", {"a": 6, "b": 1.5}, "round(a, b)"),
                                 ("a power past the doubles gives no value", {"a": 1e200, "b": 64}, "a ** b"),
                                 ("a formula that gives no finite number gives no value", {"a": 1e200, "b": 1e200}, "a * b - a * b"),
                                 ("a function given one value where it takes two gives no value", {"a": 6, "b": 4}, "min(a)")):
        case(f"data.derive: {what}", "card", given, shown, data={"derive": [{"name": "d", "formula": formula}]})
    out.extend(estimate_rulings(ids))
    return out


def estimate_rulings(ids):
    """Figures over estimates of every size (figure.json placeholders.estimates): grouped in words and in a bound value,
    read back as numbers by a chart and by tone by value."""
    sizes = [("small", 9999), ("big", 231000), ("huge", 10700000000), ("part", -45678.5)]
    session = {"room": "lesson", "facts": facts(estimates=sizes), "values": {"estimates": dict(sizes)}, "figures": []}
    base = {"format": 1, "id": "estimates", "made": "writer"}
    out = []
    def case(what, form, body):
        out.append(resolve_case(ids, "ruling", {**base, "form": form, form: body}, session, what)[0])
    case("an estimate of five digits or more is grouped by commas in a bound value, and so is four digits beside it", "chart",
         {"x": {"kind": "category"}, "y": {"scale": "linear"},
          "series": [{"id": "bars", "kind": "bars", "points": [{"label": name, "value": "{{" + name + "}}"} for name, _ in sizes]}]})
    case("four digits stay ungrouped in a figure whose other estimates are not grouped", "chart",
         {"x": {"kind": "category"}, "y": {"scale": "linear"},
          "series": [{"id": "bars", "kind": "bars", "points": [{"label": "small", "value": "{{small}}"}]}]})
    case("four digits are grouped in words once any estimate the figure names is, wherever it stands", "card",
         {"lines": [{"text": "{{small}} at most"}], "title": "beside {{big}}"})
    case("an estimate is grouped in words, alone or among other words", "card",
         {"lines": [{"text": "{{big}}"}, {"text": "about {{huge}} a day, {{small}} at most and {{part}} in all"}]})
    case("tone by value reads an estimate's grouped words as a number", "grid",
         {"cells": [["{{small}}", "{{big}}", "{{huge}}"]], "tones": [{"is": "100000", "by": "gt", "tone": "good"}]})
    # With the page's texts, words show an estimate unit and all; a bound value keeps the number (placeholders.estimates).
    worded = {**session, "values": {"estimates": dict(sizes), "estimateTexts": {"small": "9,999 ids", "big": "231K requests/s", "part": "-45.7K s"}}}

    def worded_case(what, form, body):
        out.append(resolve_case(ids, "ruling", {**base, "form": form, form: body}, worded, what)[0])
    worded_case("an estimate with a text shows it in words, alone or among other words, and one without shows its number", "card",
                {"lines": [{"text": "{{big}}"}, {"text": "about {{big}} at peak, {{small}} at most and {{huge}} a day"}, {"text": "under {{part}}"}]})
    worded_case("a chart's point keeps the number while its label shows the text", "chart",
                {"x": {"kind": "category"}, "y": {"scale": "linear"},
                 "series": [{"id": "bars", "kind": "bars", "points": [{"label": "{{big}} at peak", "value": "{{big}}"}, {"label": "the rest", "value": "{{small}}"}]}]})
    worded_case("a grid's cells and headings show the text", "grid",
                {"style": "table", "columns": ["{{small}}", "at {{big}}"], "cells": [["{{big}}", "{{huge}}"]]})
    return out


def closed_word_rules():
    """For a closed word no example holds, a rule that writes it into an example of its form."""
    closed = ff.RULES["closed"]

    def setting(path, words):
        def change(doc):
            for w in words:
                d = copy.deepcopy(doc)
                node = d
                for p in path[:-1]:
                    node = node[p] if not isinstance(node, list) else node[0]
                    if isinstance(node, list):
                        node = node[0]
                node[path[-1]] = w
                yield w, d, node, path[-1]
        return change
    chart_series = lambda d: d.get("form") == "chart" and "series" in d["chart"] and not any("from" in s for s in d["chart"]["series"])
    chart_bands = lambda d: d.get("form") == "chart" and "bands" in d["chart"]
    return [
        ("a series kind", chart_series, setting(["chart", "series", "kind"], closed["series"])),
        ("an axis kind", chart_series, setting(["chart", "x", "kind"], closed["axis"])),
        ("a scale", chart_series, setting(["chart", "y", "scale"], closed["scale"])),
        ("the ends of a band", chart_bands, setting(["chart", "bands", "ends"], closed["ends"])),
        ("a row style", lambda d: d.get("form") == "row" and "from" not in json.dumps(d["row"]), setting(["row", "style"], closed["rowStyle"])),
        ("a grid style", lambda d: d.get("form") == "grid" and "cells" in d["grid"], setting(["grid", "style"], closed["gridStyle"])),
        ("a tree style", lambda d: d.get("form") == "tree" and "nodes" in d["tree"], setting(["tree", "style"], closed["treeStyle"])),
        ("a direction", lambda d: d.get("form") == "tree" and "nodes" in d["tree"], setting(["tree", "direction"], closed["direction"])),
        ("a network style", lambda d: d.get("form") == "network" and "nodes" in d["network"] and not any(n.get("start") for n in d["network"]["nodes"]),
         setting(["network", "style"], [w for w in closed["networkStyle"] if w != "states"])),
    ]


def address_files(ids, resolved):
    cases = []
    for of, r in resolved.items():
        for address, near in address_probes(r):
            got = fr.addressed(r, address, list(near))
            out = {"refuse": {"code": got["refuse"]["code"], "at": got["refuse"]["at"]}} if "refuse" in got else got
            cases.append({"id": ids("address", form_of(r["figure"])), "of": of, "address": address, "near": list(near), "out": out})
    return {"address/cases.json": {"about": "The parts an address names in one resolved figure (figure.json address). of is "
                                            "the id of a resolve case whose out is the resolved figure, so an address case does not hang on a "
                                            "client's resolve. near is the part keys nearest the laser, nearest first. A runner compares out: the "
                                            "keys in order, or a refusal by code and at. Words are matched as a cue's words are: a tie goes to the "
                                            "part nearest the laser, then a node before a line's label, then written order.",
                                   "cases": cases}}


def reveal_files(ids, resolved):
    cases = [{"id": ids("reveal", form_of(r["figure"])), "of": of, "out": fr.reveal_plan(r)} for of, r in resolved.items()]
    return {"reveal/cases.json": {"about": "The reveal plan of each resolved figure: one step per group, or one per part "
                                           "of a group with each. of is a resolve case id. A runner compares every step's group, part and keys "
                                           "in order.", "cases": cases}}


def made_files(ids):
    """A made figure for every view of formats/cues.json on a value of every type row of formats/types.json, and the figures put,
    note and picture make; each with what the board's resolve makes of it."""
    p = pool()
    views = [None] + [v for v in ff.CUES["views"] if v != "about"]
    cases = []
    for type_name, row in type_rows().items():
        for view in views:
            for room in (("lesson", "interview") if view is None else ("lesson",)):
                session = type_session(type_name, row, p, room)
                text = see_text(type_name, row, session, view)
                cue = {"verb": "see", "text": text, "args": fr.cue_args(text)}
                cases.append(made_case(ids, "see", type_name, view, session, cue))
    for type_name in [t for t, r in type_rows().items() if r.get("stored", "plain") in ("plain", "level-order", "in-order")]:
        row = type_rows()[type_name]
        session = type_session(type_name, row, p)
        value = session["facts"]["example"].get("args", {}).get("a")
        values = put_values(value)
        if values is None:
            continue
        text = f"put a = {values}"
        cases.append(made_case(ids, "put", type_name, None, session, {"verb": "put", "text": text, "args": fr.cue_args(text)}))
    session = type_session("list<T>", type_rows()["list<T>"], p)
    for text in ["put a = 3 1 2, b = 4 5 6", "put b = 1 0 / 0 1 as grid", "put b = 2 7 1 as chart", "put b = 2 7 1 as linked",
                 'put b = "x" y null true', "put b = 1 / 2", 'note "one line" named first', 'note "a line \\x22 with a quote"',
                 'picture book "a book" bell', "picture book named shelf",
                 # A view that names a type reads the values by it, a view in the type's own form keeps its reading, named and
                 # part by part, an array's positions, and a note of several lines (formats/cues.json verbs.put, verbs.note).
                 "put t = 5 3 8 null 4 as tree", "put l = 3 2 1 as linked", "put l = 3 2 1 as linked named chain",
                 "put b = 4 2 7 as array part by part", 'put b = "abc" as array', "put a = 1 2, b = 3 4 as array named both",
                 # In lists in line, a single value is a one-item row.
                 "put odds = 3, pay = 1", "put r0 = 7, r1 = 3 8", 'put a = 1 2, b = true, c = "x"', "put a = 1 2, b = 3 / 4",
                 'note "a first line" "a second line"', 'note "one\\x0atwo" named split',
                 # A row view takes one row; a note of empty lines is refused.
                 "put b = 1 0 / 0 1 as array", "put b = 1 / 2 as row", "put b = 1 0 / 0 1 as grid", 'note "\\x0a"', 'note "\\x0a" "\\x0a"']:
        verb = text.split(" ", 1)[0]
        cases.append(made_case(ids, verb, "any", None, session, {"verb": verb, "text": text, "args": fr.cue_args(text)}))
    # A table of the question is put as its rows, a grid however few (formats/cues.json put).
    session = type_session("table", type_rows()["table"], p)
    for text in ['put a = 1 "x"', 'put a = 1 "x" / 2 "y"', 'put a = 1 2 as chart']:
        cases.append(made_case(ids, "put", "table", None, session, {"verb": "put", "text": text, "args": fr.cue_args(text)}))
    return {"made/cases.json": {"about": "The figure a cue makes and what resolve then makes of it, in the session's room. "
                                         "type is the type row of formats/types.json the session's parameter a has, with T as int. A runner "
                                         "compares figure (the made figure whole, or a refusal by code and at) and resolved (as the resolve "
                                         "files compare it).", "cases": cases}}


def put_values(value):
    """A value as a put writes it, or None when it is not one row of plain values or rows of them."""
    word = lambda v: ('"' + v + '"' if v in ff.KEPT or not re.fullmatch(r"[A-Za-z]+", v) else v) if isinstance(v, str) else "null" if v is None else str(v).lower() if isinstance(v, bool) else ff.number_text(v)
    if isinstance(value, list) and value and all(isinstance(r, list) for r in value):
        return " / ".join(" ".join(word(v) for v in r) for r in value)
    if isinstance(value, list) and all(not isinstance(v, (list, dict)) for v in value) and value:
        return " ".join(word(v) for v in value)
    if isinstance(value, (int, float, str)) and not isinstance(value, bool):
        return word(value)
    return None


def made_case(ids, verb, type_name, view, session, cue):
    fig = fr.made(cue, session)
    case = {"id": ids("made", verb), "type": type_name, "session": session, "cue": cue}
    if "refuse" in fig:
        case["out"] = {"figure": {"refuse": {"code": fig["refuse"]["code"], "at": fig["refuse"]["at"]}}}
        return case
    out, _ = resolve_out(fig, session)
    case["out"] = {"figure": fig, "resolved": out}
    return case


def board_files(ids):
    """Board sequences: show, add to the end, replace in place, each mark kind past its keeps, unmark, clear,
    the laser last, the slot just outside (R7) and show and add by group and part (R12). Each tag is read by the reader
    first, so a case holds only kept cues."""
    cases = []
    exs = examples()
    usable = lambda f: not fr.needs_run(f) and "figures" not in f and "file" not in f.get("picture", {})
    menus = [[e["figure"]] + e["menu"] for e in exs if e["facts"] is not None and usable(e["figure"])]
    menus = [[f for f in m if usable(f)] for m in menus]
    figures = max(menus, key=lambda m: (len(m), sum(len(f.get("reveal", [])) for f in m)))
    first = next(e for e in exs if e["figure"] is figures[0])
    session = {"room": "lesson", "facts": first["facts"], "values": first["values"], "figures": figures}
    board = fr.Board(session)
    ok = [f for f in figures if "refuse" not in board.cache.get(f["id"], {"refuse": 1})]
    each = next((f for f in ok if any(g["each"] for g in board.cache[f["id"]]["groups"])), ok[0])
    many = next((f for f in ok if len(board.cache[f["id"]]["groups"]) > 1), ok[-1])
    r = board.cache[each["id"]]
    plain_part = next(p for p in r["parts"] if p["kind"] != "title" and any(not n.startswith('"') for n in p["names"]))
    name = next(n for n in plain_part["names"] if not n.startswith('"'))
    word = next((fr.part_words(p)[0] for p in r["parts"] if p["kind"] != "title" and fr.part_words(p) and '"' not in fr.part_words(p)[0] and len(fr.part_words(p)[0]) <= 60), None)
    lead = next((s["part"] for s in reversed(fr.reveal_plan(r)) if "part" in s and s["part"] != plain_part["key"]), None)
    lead_name = next((n for n in r["parts"][[p["key"] for p in r["parts"]].index(lead)]["names"] if not n.startswith('"')), None) if lead else None
    second_group = board.cache[many["id"]]["groups"][-1]["id"]
    tags = [
        f"show {each['id']}",
        f"add {each['id']}",
        "add",
        f"add {each['id']}:{lead_name}" if lead_name else "add",
        f"show {each['id']}:all",
        "add",
        f"show {many['id']}:{second_group}",
        f"show {many['id']}:{second_group}",
        f"show nothing-on-the-menu",
        f"pointer {each['id']}:{name} \"here\"",
        f"pointer {each['id']}:{name} \"here\"",
    ] + [f"pointer {each['id']}:{name} \"{w}\"" for w in ("one", "two", "three", "four", "five", "six")] + [
        f"highlight {each['id']}:{name} as {t}" for t in ("good", "bad", "accent", "muted")] + [
        f"bracket {each['id']}:{name} to {each['id']}:{name}"] * 5 + [
        f"cross {each['id']}:{name}"] * 5 + [
        f"arrow {each['id']}:{name} to {many['id']}:all"] * 7 + [
        f"callout {each['id']}:{name} \"a word\"" for _ in range(3)] + [
        f"bracket {each['id']}:{name} to {many['id']}:all",
        f"pointer {each['id']}:{name} \"{'x' * (ff.RULES['marks']['pointer']['text'] + 1)}\"",
        f"pointer {each['id']}:{name} \"kept\" named kept",
        f"unmark {each['id']}:kept",
        f"unmark {each['id']}:kept",
        f"unmark {each['id']}",
        f"point {each['id']}:{name}; show {many['id']}:all",
        f"point \"{word}\"" if word else f"point {name}",
        f"point \"words nothing says\"",
        f"point @i",
        {"erase": many["id"]},
        f"show {many['id']}",
        f"clear {many['id']}",
        f"clear {many['id']}",
        "clear",
        "add",
    ]
    cases.append(board_case(ids, "a menu of prepared figures: show, add, every mark kind past its keeps, unmark, point and clear", session, tags, learner=["some words of the learner"]))
    # A cue's named never takes a menu figure's id, shown or not (formats/cues.json reading.named).
    tags = [f'note "a note" named {many["id"]}', f"picture book named {each['id']}", f"show {each['id']}", f'note "a note" named {each["id"]}', "note \"a note\" named mine"]
    cases.append(board_case(ids, "a named id held by a figure on the menu is refused, shown or not", session, tags))
    grouped = max((e for e in exs if usable(e["figure"])), key=lambda e: len(e["figure"].get("reveal", [])))
    gs = [g["id"] for g in grouped["figure"]["reveal"]]
    # In a debrief: in a lesson a system figure called diagram is the map, whose groups light once it is whole (engine.map).
    session = {"room": "debrief", "facts": grouped["facts"], "values": grouped["values"], "figures": [grouped["figure"]] + [f for f in grouped["menu"] if usable(f)]}
    fid = grouped["figure"]["id"]
    tags = [f"add {fid}", f"show {fid}:{gs[1]}", f"show {fid}", f"add {fid}:{gs[-1]}", f"add {fid}:{gs[1]}", f"show {fid}:nothing-so", "add"]
    cases.append(board_case(ids, "a figure in groups: add puts it up, show and add by group, and a show never hides (R12)", session, tags))
    # A lesson's map (figure.json engine.map): shown whole it stays whole; a show or an add of a group lights it, a clear keeps it.
    mapped = next((e for e in exs if usable(e["figure"]) and e["figure"]["id"] == "diagram" and (e["figure"].get("network") or {}).get("style") == "system"
                   and len(e["figure"].get("reveal", [])) > 1), None)
    if mapped:
        ms = [g["id"] for g in mapped["figure"]["reveal"]]
        session = {"room": "lesson", "facts": mapped["facts"], "values": mapped["values"], "figures": [mapped["figure"]] + [f for f in mapped["menu"] if usable(f)]}
        tags = [f"show diagram:{ms[0]}", "clear", "show diagram:all", f"show diagram:{ms[0]}", f"add diagram:{ms[1]}", f"show diagram:nothing-so", "clear",
                "add diagram", "show diagram", "clear diagram", f"show diagram:{ms[0]}", f"add diagram:{ms[1]}"]
        cases.append(board_case(ids, "a lesson's map: shown whole it stays whole, a show or an add of its group lights the group, a clear keeps it, "
                                     "clear diagram takes it off", session, tags))
        # Mends of the page in a lesson (figure.json refusal.fixes words, engine.showAdd): a bare word no part is named, read as
        # a part's words; an add of what is up already.
        ids_of = {n["id"] for n in mapped["figure"]["network"]["nodes"]}
        two = next(((n.get("label") or "").split()[:2] for n in mapped["figure"]["network"]["nodes"]
                    if len((n.get("label") or "").split()) > 1 and all(w.isalpha() for w in (n.get("label") or "").split()[:2])), None)
        word = " ".join(w.lower() for w in two) if two else None
        if word:
            cases.append(board_case(ids, "in a lesson a bare word no part is named points at the part whose words hold it, by a sure fix; an add "
                                         "of what is up already is done", session, ["show diagram:all", f"point diagram:{word}", "add diagram:" + ms[0],
                                                                                    "add diagram"]))
    # A Build lesson's class map (figure.json engine.classMap): the build's map of a class diagram, pinned as diagram is; a group
    # of the class diagram shows its stage's change, also one the map leaves out, and an add of a class opens it.
    classes = next((e for e in exs if usable(e["figure"]) and (e["figure"].get("network") or {}).get("style") == "classes"
                    and len(e["figure"].get("reveal", [])) > 1), None)
    if classes:
        diagram = {"title": "Classes", **classes["figure"], "id": "classes"}
        cmap = qf._map(diagram)
        stages = [g["id"] for g in diagram["reveal"]]
        node = diagram["network"]["nodes"][0]["id"]
        built = {"room": "lesson", "facts": classes["facts"], "values": classes["values"], "figures": [diagram, cmap]}
        tags = ["show classes-map:all", f"show classes-map:{stages[-1]}", f"add classes-map:{node}", f"add classes-map:{stages[0]}",
                "show classes-map:nothing-so", "add classes-map:nothing-so", "clear", "show classes-map"]
        cases.append(board_case(ids, "a Build lesson's class map: pinned whole, a stage's group lights its change, an add of a class opens it, "
                                     "a clear keeps it", built, tags))
    # A grid's bare position read as its row in a lesson (figure.json refusal.fixes gridRows).
    grid = type_session("grid<T>", type_rows()["grid<T>"], pool())
    cases.append(board_case(ids, "in a lesson a grid's bare position is read as its row, by a sure fix", grid, ["see a", "point 0", "highlight a:1 as good"]))
    # A cue reaches only what is on view (figure.json address.shown).
    r = fr.Board(session).cache[fid]
    later = next((n for p in r["parts"] if p["group"] == len(gs) - 1 and p["kind"] != "title" for n in p["names"] if not n.startswith('"')), None)
    if later:
        tags = [f"show {fid}", f"point {fid}:{later}", f"pointer {fid}:{later} \"here\"", f"point {fid}:all", f"add {fid}:{gs[-1]}",
                f"point {fid}:{later}", f"pointer {fid}:{later} \"here\""]
        cases.append(board_case(ids, "a point or a mark at a part not shown yet is refused, and the hint names the group that shows it", session, tags))
    # Replace in place, R7 and R12 on figures a cue makes from a test's value.
    p = pool()
    s = type_session("list<T>", type_rows()["list<T>"], p)
    value = s["facts"]["example"]["args"]["a"]
    n = len(value)
    tags = [
        "see a",
        f"pointer a:a.{n - 1} \"last\"",
        f"pointer a:a.{n} \"past\"",
        f"highlight a:a.0 a:a.1",
        f"put a = {' '.join(ff.number_text(v) for v in value[:n - 1])}",
        f"put a = {' '.join(ff.number_text(v) for v in value + value[:1])}",
        "see a as chart",
        "note \"a note\"; picture book \"a book\" named things",
        "see run.a",
        "see a as history",
        "add",
    ]
    cases.append(board_case(ids, "figures a cue makes: a pointer past the end is refused (R7); another example keeps the question's example beside it with "
                                 "its marks, made again from other data takes marks off, the question's example again comes back; nothing is left to add", s, tags))
    # named keeps two figures of one name side by side, and leaves the question's example alone; part by part goes up with its
    # first part and add shows the next (formats/cues.json verbs.put, formats/figure.json reveal.made).
    tags = ["see a", f"put a = {' '.join(ff.number_text(v) for v in value[:n - 1])} named before",
            f"put a = {' '.join(ff.number_text(v) for v in value + value[:1])} named after",
            "put w = 4 2 7 as array part by part", "add w", "add w:2", "add w", "put t = 5 3 8 null 4 as tree part by part", "add", "show t:all",
            # named never takes the question's example or its kept copy (formats/cues.json reading.named).
            "highlight a:a.0 as good", "put a = 9 9 named a", "put a = 9 9 named before", "put a = 9 8", "put a = 9 9 named a-example",
            'note "a note" named a', "see a named a-example", "put b = 1 0 / 0 1 as array", "put b = 1 0 / 0 1 as stack", "put b = 1 0 / 0 1 as grid"]
    cases.append(board_case(ids, "put named stands beside the figure of its name and the question's example; part by part shows one part, add the next", s, tags))
    # What the board says it did, and what would work where it refused (formats/figure.json engine.effects, engine.atomic,
    # engine.trial and refusal.fixes): a second put of a name replaces the first and says how to keep both; a clear in a tag
    # whose put would be refused is held; a mark on an input not up, a show of an input, a view one letter off, a mark over two
    # figures and a bracket across them each get a fix that draws; a trial leaves the board as it was.
    trial = lambda tags, tag: {"trial": {"tags": tags, "tag": tag}}
    tags = ["put left = 1 2 6 24", "put left = 60 20 5 1", "clear; put left = 1 2 6 24 / 60 20 5 1 as array",
            "pointer a:a.0 \"here\"", "see a as chrat", "see a", "highlight a:a.0 left:0", "bracket a:a.0 to left:1",
            trial(["clear left"], "put right = 7 8 9"), trial([], "clear; see a as arry"), "unmark a", "clear a", "show a",
            "put b = 1 0 / 0 1 as array part by part", "unmark left; put c = 1 2 / 3 4 as stack", "point left:0"]
    cases.append(board_case(ids, "a cue's effects, a held clear, a fix that draws for each refusal a rule mends, and a trial that leaves no trace", s, tags))
    cases.append(board_case(ids, "show of an input never drawn is mended by see; a mark on it is mended by see before it", s,
                            ["show a", "cross a:a.0", "see a", "show a"]))
    # A refused show or add of a figure made earlier and cleared changes nothing; unmark leaves the focus where it is
    # (formats/cues.json reading.focus); rows of a one-row input with no view have one reading, the fix is sure.
    cases.append(board_case(ids, "a refused show or add of a figure made earlier puts nothing up; unmark keeps the focus; rows with no view are sure", s,
                            ["put w = 1 2 3 part by part", "clear w", "show w:nogroup", "add w:nogroup", "see a", "highlight a:a.0",
                             "put left = 4 5", "unmark a", "point 0", "put a = 1 2 / 3 4", "put a = 1 2 / 3 4 as stack"]))
    # A clear of the question's example, then another example: the question's example comes back beside it (engine.example).
    tags = ["see a", "clear a", f"put a = {' '.join(ff.number_text(v) for v in value[:n - 1])}", "point a-example:all",
            f"put a = {' '.join(ff.number_text(v) for v in value + value[:1])}", "clear a-example",
            f"put a = {' '.join(ff.number_text(v) for v in value[:n - 1])}", "see a"]
    cases.append(board_case(ids, "another example put up with no figure holding the question's example brings the question's example back "
                                 "beside it, under the kept id; the question's example again takes it back", s, tags))
    # Marks age out (figure.json marks.ageing): untouched for marks.ages replies, a cue mark goes; sending it again or pointing
    # into it keeps it, a mark on another part of the figure or a point at all does not, and the figure stays.
    reply = lambda n: {"reply": n}
    tags = ["see a", reply(1), "highlight a:a.0 as good", "pointer a:a.1 \"here\"", reply(2), "point a:a.0", reply(3),
            "point a:all", f"cross a:a.{n - 1}", reply(4), reply(5), "highlight a:a.0 as good", reply(6), reply(7), reply(8),
            reply(9), "cross a:a.0", "add"]
    cases.append(board_case(ids, "marks age out after replies with no cue touching them; a re-sent or pointed-at mark stays, the figure never goes; "
                                 "a cross set after one aged out takes the next number (marks.count)", s, tags))
    # What touches a mark (marks.ageing): an address no wider than the mark, a cue the page refused, and an address the reply
    # call names for a cue that never reached the page.
    long = "x" * (ff.RULES["marks"]["pointer"]["text"] + 1)
    tags = ["see a", "highlight a:a.0 a:a.1 as good", "pointer a:a.2 \"here\"", reply(1), "point a:a.0", f"point a:a.1..{n - 1}", reply(2),
            f"pointer a:a.2 \"{long}\"", reply(3), {"reply": 4, "aimed": ["a:a.0"]}, reply(5), reply(6), reply(7)]
    cases.append(board_case(ids, "a mark is touched by an address no wider than it, by a cue the page refused, and by an address the reply "
                                 "names for a cue that never reached the page; a range over it is wider and touches nothing", s, tags))
    # A note belongs to the figure in focus and leaves the focus there; it ages as a mark does, named as a mark of that figure;
    # sending it again or pointing at it touches it (engine.note).
    tags = ["see a", "note \"the rule in a few words\"", "point 0", reply(1), reply(2), "point note:all", reply(3), reply(4), reply(5),
            "note \"the rule again\"", reply(6), reply(7), reply(8), reply(9), "note \"another one\" named alone", "point 0"]
    debrief = dict(s, room="debrief")   # a lesson's notes with no named go to its notes column (engine.column), so cards are shown in a debrief
    cases.append(board_case(ids, "a note belongs to the figure in focus, which keeps the focus; it ages as a mark of that figure, and a "
                                 "point at it or sending it again keeps it", debrief, tags))
    # Notes with no named pile up, the same lines being that note again, at most marks.notes of them; named replaces one; an
    # interview's note with no named replaces the one before (engine.notes).
    tags = ["see a", "note \"first card\"", "note \"second card\"", "note \"first card\"", "note \"third card\"", "note \"fourth card\"",
            "note \"second again\" named note-2", "point note-3:all", "note \"its own\" named mine", "note \"fifth card\""]
    cases.append(board_case(ids, "notes with no named pile up, at most three, the oldest going first; the same lines are that note again; "
                                 "named replaces one", debrief, tags))
    # A lesson's notes column (engine.column): a note with no named makes no figure and takes no focus, a clear leaves it; named is a card.
    cases.append(board_case(ids, "a lesson's note with no named goes to the notes column: no figure, no focus, nothing a clear takes; named "
                                 "makes a card", s, ["see a", "note \"a line\"", "point 0", "note \"a line\"", "note \"a card\" named card", "clear",
                                                     "note \"after a clear\"", "point note:all"]))
    cases.append(board_case(ids, "an interview's note with no named replaces the one before", type_session("list<T>", type_rows()["list<T>"], p, "interview"),
                            ["see a", "note \"a scenario\"", "note \"another scenario\""]))
    # An interview: only see, put, point and clear; the laser skips the learner's words (R11).
    s = type_session("list<T>", type_rows()["list<T>"], p, "interview")
    tags = ["see a", "point a:0", "point \"some words\"", f"put a = {' '.join(ff.number_text(v) for v in value)}", "note \"a scenario\"",
            reply(1), reply(2), reply(3), reply(4), reply(5), "clear a", "clear"]
    cases.append(board_case(ids, "an interview: the input, the laser, the learner's words skipped (R11), and a note that never ages", s, tags, learner=["some words"]))
    # An interview shows a writer's figure's example groups and nothing else of it (formats/figure.json reveal.role).
    opening = next((e for e in exs if ff.opens_with_example(e["figure"]) and e["figure"]["made"] == "writer" and len(e["figure"]["reveal"]) > 1), None)
    closed = next((e for e in exs if e["facts"] is not None and e["figure"]["made"] == "writer" and usable(e["figure"])
                   and not ff.opens_with_example(e["figure"]) and len(e["figure"].get("reveal", [])) > 1), None)
    if opening and closed:
        f, g = opening["figure"], closed["figure"]
        examples_, after = [x["id"] for x in f["reveal"] if x["role"] == "example"], [x["id"] for x in f["reveal"] if x["role"] != "example"]
        fx = copy.deepcopy(closed["facts"])
        fx["figures"] += [{"id": x["id"], "parts": [], "groups": []} for x in (f, g) if x["id"] not in {y["id"] for y in fx["figures"]}]
        fx["has"]["figures"] = True
        s = {"room": "interview", "facts": fx, "values": closed["values"], "figures": [f, g]}
        tags = [f"show {f['id']}", f"show {f['id']}:all", f"add {f['id']}", f"add {f['id']}:{after[0]}", f"show {f['id']}:{after[-1]}",
                f"show {f['id']}:{examples_[0]}", f"show {g['id']}", f"add {g['id']}", f"show {g['id']}:all", f"clear {f['id']}", f"add {f['id']}", "add"]
        cases.append(board_case(ids, "an interview shows a writer's figure up to its last example group: a group after them, an add past them "
                                     "and a figure with no example group are refused with no-right", s, tags))
        s = dict(s, room="lesson")
        cases.append(board_case(ids, "the same cues in a lesson: every group shows", s, tags))
    return {"board/cases.json": {"about": "Board sequences with no layout. session opens the board; learner is the learner's words "
                                          "on it. Each step is a tag the reader kept, with the seq the app gives it, or {erase: id} when the "
                                          "learner erases a figure's ink. A runner applies each and compares results (ok, and for a refusal "
                                          "code and at; did and hint only have to be there) and the report whole, text included.",
                                 "cases": cases}}


# ---------------------------------------------------------------------------------------------------------------------------
# The drawer's figure (formats/figure.json engine.drawer). Words and ids here are the set's own, for no question.

def bare_facts(**has):
    """Facts of a question that has what has names and nothing else to bind: no example, no parameter, no figure."""
    tests = has.get("tests")
    return {"kind": "function" if tests else None, "params": [], "class": None, "tables": [],
            "example": {"id": "first", "args": {}, "out": None} if tests else None, "tests": ["first"] if tests else [],
            "solutions": ["plain"] if tests else [], "wrong": [],
            "assumptions": [{"id": "load", "label": "the load", "unit": None, "value": None}] if has.get("estimates") else [],
            "formulas": [], "stages": [], "figures": [], "pictures": [], "views": {"run": [], "norun": []}, "see": None, "put": None,
            "data": None, "has": {"tests": False, "estimates": False, "figures": False, "stages": False, **has}}


DRAWER_NET = {"id": "parts", "form": "network", "title": "How the parts connect",
              "network": {"nodes": [{"id": "reader", "label": "reader"}, {"id": "store", "label": "store"}, {"id": "writer", "label": "writer"}],
                          "edges": [{"from": "writer", "to": "store", "label": "writes"}, {"from": "reader", "to": "store", "label": "reads"}]}}
DRAWER_TREE = {"id": "levels", "form": "tree", "title": "Levels",
               "tree": {"nodes": [{"id": "top", "label": "top"}, {"id": "left", "parent": "top", "label": "left"}, {"id": "right", "parent": "top", "label": "right"}]}}
DRAWER_CHART = {"id": "load-over-a-day", "form": "chart", "title": "Load over a day",
                "given": [{"name": "load", "numbers": [3, 9, 4]}, {"name": "hours", "texts": ["morning", "noon", "night"]}],
                "chart": {"series": [{"id": "load", "kind": "line", "points": [
                    {"x": "{{given.hours[0]}}", "value": "{{given.load[0]}}"}, {"x": "{{given.hours[1]}}", "value": "{{given.load[1]}}"},
                    {"x": "{{given.hours[2]}}", "value": "{{given.load[2]}}"}]}]}}


def drawer_case(ids, what, room, has, reply, said=None):
    session = {"room": room, "facts": bare_facts(**has), "values": {"estimates": {}}, "figures": []}
    got = fr.drawer_figure(reply, session, said)
    out = {"figure": got["figure"]} if "figure" in got else {"refuse": {"code": got["refuse"]["code"], "at": got["refuse"]["at"]}, "problems": got["problems"]}
    return {"id": ids("drawer", reply.get("form", "none") if isinstance(reply, dict) else "none"), "what": what, "session": session,
            **({"said": said} if said else {}), "reply": reply, "out": out}


def drawer_files(ids):
    """A drawer's reply checked and stamped (engine.drawer), and a draw cue and its figure on a board."""
    tests, est, bare = {"tests": True}, {"estimates": True}, {}
    net = lambda **change: {**DRAWER_NET, **change}
    nodes = DRAWER_NET["network"]["nodes"]
    big = {"id": "wide", "form": "tree", "tree": {"nodes": [{"id": "root"}] + [{"id": f"n-{i}", "parent": "root"} for i in range(40)]}}
    cases = [
        drawer_case(ids, "a network on a question with tests: stamped made drawer, no illustration", "lesson", tests, DRAWER_NET),
        drawer_case(ids, "the same on a question with neither tests nor estimates: stamped an illustration", "debrief", bare, DRAWER_NET),
        drawer_case(ids, "example values on a question with neither: given goes under data.given, bound where shown", "lesson", bare, DRAWER_CHART),
        drawer_case(ids, "the learner's number, named by the app, bound on a question with tests", "lesson", tests,
                    {"id": "said", "form": "card", "card": {"lines": [{"text": "they said {{given.size}}"}]}}, {"size": 12}),
        drawer_case(ids, "a model's own made is never trusted: the schema has no made", "lesson", tests, net(made="code")),
        drawer_case(ids, "a form the format does not have", "lesson", tests, net(form="flow")),
        drawer_case(ids, "a digit in a text", "lesson", tests, net(title="The parts in 3 steps")),
        drawer_case(ids, "a digit in a node's words", "lesson", bare, net(network={**DRAWER_NET["network"], "nodes": nodes[:2] + [{"id": "writer", "label": "writer 2"}]})),
        drawer_case(ids, "example values on a question with tests", "lesson", tests, DRAWER_CHART),
        drawer_case(ids, "example values on a question with estimates", "lesson", est, DRAWER_CHART),
        drawer_case(ids, "a given name nothing gives", "lesson", bare, {"id": "x", "form": "card", "card": {"lines": [{"text": "about {{given.size}}"}]}}),
        drawer_case(ids, "an estimate the question does not have", "lesson", est, {"id": "x", "form": "card", "card": {"lines": [{"text": "about {{no_such_estimate}}"}]}}),
        drawer_case(ids, "a test's value bound by a drawer", "lesson", tests, {"id": "x", "form": "card", "card": {"lines": [{"text": "it gives {{out}}"}]}}),
        drawer_case(ids, "an example value nothing shows", "lesson", bare, {**DRAWER_CHART, "given": DRAWER_CHART["given"] + [{"name": "spare", "number": 5}]}),
        drawer_case(ids, "an edge to a node that does not exist", "lesson", tests, net(network={**DRAWER_NET["network"], "edges": [{"from": "writer", "to": "nowhere"}]})),
        drawer_case(ids, "a parent that does not exist", "lesson", tests, {**DRAWER_TREE, "tree": {"nodes": DRAWER_TREE["tree"]["nodes"][:2] + [{"id": "right", "parent": "gone"}]}}),
        drawer_case(ids, "two parts of one id", "lesson", tests, net(network={"nodes": nodes + [{"id": "store"}]})),
        drawer_case(ids, "a reveal group no part names", "lesson", tests, net(reveal=[{"id": "first"}, {"id": "later"}])),
        drawer_case(ids, "an interview never shows a drawer's figure", "interview", tests, DRAWER_NET),
        drawer_case(ids, "needs-run: the drawer's own answer that code works the figure out", "lesson", tests, {"id": "result", "form": "grid", "refuse": "needs-run"}),
        drawer_case(ids, "needs-run with a body beside it", "lesson", tests, {"id": "result", "form": "grid", "refuse": "needs-run", "grid": {"cells": [["a"]]}}),
        drawer_case(ids, "too big for a lesson: more nodes than a tree holds", "lesson", tests, big),
    ]
    board = []
    session = {"room": "lesson", "facts": bare_facts(), "values": {"estimates": {}}, "figures": []}
    cue = 'draw "how the parts connect" named sketch'
    board.append(board_case(ids, "a draw cue puts nothing up; the drawer's figure goes up under its named, marks reach it, show reaches it "
                                 "again, a refused reply changes nothing, and a reply named nothing takes the drawer's id made free", session, [
        cue,
        {"figure": {"cue": cue, "named": "sketch", "figure": DRAWER_NET, "trial": True}},
        {"trial": {"tags": [], "tag": "highlight sketch:store", "figures": [{"cue": cue, "named": "sketch", "figure": DRAWER_NET}]}},
        {"figure": {"cue": cue, "named": "sketch", "figure": DRAWER_NET}},
        "highlight sketch:store",
        {"figure": {"cue": cue, "named": "sketch", "figure": net(title="The parts in 3 steps")}},
        {"figure": {"cue": cue, "named": "sketch", "figure": DRAWER_TREE}},
        'draw "the levels"',
        {"figure": {"cue": 'draw "the levels"', "figure": DRAWER_TREE}},
        {"figure": {"cue": 'draw "the levels"', "figure": DRAWER_TREE}},
        "show sketch",
    ], kind="drawn"))
    session = {"room": "interview", "facts": bare_facts(tests=True), "values": {"estimates": {}}, "figures": []}
    board.append(board_case(ids, "an interview never puts up a drawer's figure", session, [{"figure": {"cue": cue, "named": "sketch", "figure": DRAWER_NET}}], kind="drawn"))
    return {"drawer/cases.json": {"about": "A drawer's reply to a draw cue, checked and stamped (formats/figure.json engine.drawer). session is the "
                                           "board's; said is the learner's numbers the app named; reply is the drawer's reply as it came. out is "
                                           "the stamped figure, or a refusal by code and at with every problem the format's check finds: the page "
                                           "may name any of them.", "cases": cases},
            "drawer/board.json": {"about": "Board sequences with a draw cue and the figure call (formats/figure.json engine.drawer), as board/cases.json "
                                           "holds them: a step with figure is the call, with what it brought, and its drawn answer by ok, code and at.",
                                  "cases": board}}


def trace_out(got):
    """What the page answers the trace call with, as a case holds it: the held answer, or the refusal by code and at, or the
    error by code (formats/figure.json engine.trace); a hint only has to be there."""
    if "held" in got:
        return {"held": got["held"]}
    if "refuse" in got:
        return {"refuse": {"code": got["refuse"]["code"], "at": got["refuse"]["at"]}}
    return {"error": {"code": got["error"]["code"]}}


def board_case(ids, what, session, tags, learner=(), can=None, kind="board"):
    """One board sequence: each tags entry is a tag's text, or a dict for what the host does between tags: reply (the host heard
    the teacher's reply), erase (the learner erased a figure's ink), trace (a run the app recorded is brought to the page, as
    the op trace with a run), forget (op trace with forget: the learner's runs are let go), args (op args with a try cue's
    text), and tag with turn (a tag read when the learner's last turn is turn). A step holds what it was given and its out."""
    board = fr.Board(session, learner, can)
    steps, seq = [], 0
    now = {"room": session["room"], "has": session["facts"]["has"] if session["facts"] else EVERY, "can": list(can or CLIENT["verbs"]), "held": [], "said": [], "counts": {"cues": 0, "points": 0}}
    for text in tags:
        turn = None
        if isinstance(text, dict) and "reply" in text:
            aimed = text.get("aimed", [])
            steps.append({"reply": text["reply"], **({"aimed": aimed} if aimed else {}), "out": board.reply(text["reply"], aimed)})
            continue
        if isinstance(text, dict) and "erase" in text:
            board.erase(text["erase"])
            steps.append({"erase": text["erase"], "out": {"report": board.report()}})
            continue
        if isinstance(text, dict) and "trace" in text:
            got = board.trace(text["trace"])
            steps.append({"trace": text["trace"], "out": {**trace_out(got), "report": board.report()}})
            continue
        if isinstance(text, dict) and "forget" in text:
            board.forget()
            steps.append({"forget": text["forget"], "out": {"report": board.report()}})
            continue
        if isinstance(text, dict) and "trial" in text:
            # The trial call (figure.json engine.trial): tags read now, tried on a copy; the board is left as it was.
            read = lambda t: fr.cue_read("BOARD " + t, now | {"counts": {"cues": 0, "points": 0}})["tag"]
            tags, tag = [read(t) for t in text["trial"]["tags"]], read(text["trial"]["tag"])
            figures = text["trial"].get("figures", [])
            tried = board.trial(tags, tag, figures=figures)
            steps.append({"trial": {"tags": tags, "tag": tag, **({"figures": figures} if figures else {})},
                          "out": {"tried": [[{k: v for k, v in r.items() if k not in ("did", "hint")} for r in rs] for rs in tried], "report": board.report()}})
            continue
        if isinstance(text, dict) and "figure" in text:
            # The drawer's reply to a draw cue (figure.json engine.drawer): put up, or with trial only tried.
            got = board.figure(text["figure"])
            out = {"drawn": {k: v for k, v in got["drawn"].items() if k not in ("did", "hint")}}
            steps.append({"figure": text["figure"], "out": out | {"report": board.report()}})
            continue
        if isinstance(text, dict) and "args" in text:
            answer = board.args(text["args"])
            steps.append({"args": text["args"], "out": {"args": {k: v for k, v in answer.items() if k != "hint"}}})
            continue
        if isinstance(text, dict):
            text, turn = text["tag"], text.get("turn")
        got = fr.cue_read("BOARD " + text, now | {"counts": {"cues": 0, "points": 0}, **({"turn": turn} if turn is not None else {})})
        long = {d["cue"] for d in got["drops"] if d["code"] == "too-long"}
        if long:
            # The page checks a mark's words itself, for a client whose reader lets them through: those cases stay in the set.
            kept = {c["text"] for c in (got["tag"] or {}).get("cues", [])} | long
            cues = [{"verb": c.split(" ", 1)[0], "text": c, "args": fr.cue_args(c)} for c in ff.split_cues(text) if c in kept]
            got = {"tag": {"text": "[BOARD " + text + "]", "cues": cues}}
        if got["tag"] is None:
            continue
        seq += 1
        out = board.apply(seq, got["tag"])
        steps.append({"seq": seq, "tag": got["tag"], "out": {"results": [{k: v for k, v in r.items() if k not in ("did", "hint")} for r in out["results"]], "report": out["report"]}})
    return {"id": ids(kind, session["room"]), "what": what, "session": session, "learner": list(learner), "steps": steps}


def report_files(ids):
    """Report texts (sheet.json report): from an empty board to one over the most, cut in both ways."""
    def figure(i, **kw):
        f = {"id": f"f{i}", "form": "row", "title": f"figure {i}", "made": "code",
             "groups": [{"id": "first", "shown": True, "parts": 1, "partsShown": 1}], "marks": []}
        f.update(kw)
        return f
    each = [{"id": "first", "shown": True, "parts": 1, "partsShown": 1}, {"id": "steps", "label": "one at a time", "shown": True, "parts": 4, "partsShown": 2},
            {"id": "last", "shown": False, "parts": 1, "partsShown": 0}]
    marks = [{"id": "here", "kind": "pointer", "at": ["0"], "words": "here", "hidden": False}, {"id": "good", "kind": "highlight", "at": ["1"], "tone": "good", "hidden": True}]
    reports = [
        ("an empty board", {"through": 0, "focus": None, "figures": []}),
        ("one figure, all shown", {"through": 1, "focus": "f1", "figures": [figure(1)]}),
        ("a style, an illustration, groups partly shown and marks", {"through": 2, "focus": "f2", "figures": [figure(1, style="linked"), figure(2, form="chart", illustration=True, groups=each, marks=marks)]}),
        ("a figure the learner erased", {"through": 3, "focus": None, "figures": [figure(1, gone=True), figure(2)]}),
        ("nothing shown yet", {"through": 4, "focus": "f1", "figures": [figure(1, groups=[{"id": "first", "shown": False, "parts": 1, "partsShown": 0}])]}),
        ("a title with a slot's braces in it", {"through": 5, "focus": "f1", "figures": [figure(1, title="a {title} and {{id}}")]}),
        ("marks taken off at the last reply", {"through": 8, "focus": "f2", "aged": [{"figure": "f1", "id": "here"}, {"figure": "f2", "id": "good"}],
                                                "figures": [figure(1), figure(2)]}),
        ("marks taken off, and over the most: the aged line stays", {"through": 9, "focus": "f6", "aged": [{"figure": "f1", "id": "pointer-1"}],
                                                                      "figures": [figure(i, title="a title of some length " * 2) for i in range(1, 7)]}),
        ("over the most: lines made short, oldest first", {"through": 6, "focus": "f6", "figures": [figure(i, title="a title of some length " * 2) for i in range(1, 7)]}),
        ("over the most with every line short: the oldest dropped", {"through": 7, "focus": "f30", "figures": [figure(i, title="t") for i in range(1, 81)]}),
        ("many marks taken off: the aged line folds to its count first, and the figure lines stay",
         {"through": 10, "focus": "f1", "aged": [{"figure": f"f{i % 3 + 1}", "id": f"mark-{i}"} for i in range(60)],
          "figures": [figure(i, values="1 2 3", count=3) for i in range(1, 3)]}),
        ("a focus too long for the most alone: the text is cut, never longer than the most",
         {"through": 11, "focus": "f" * 1000, "figures": [figure(1)]}),
    ]
    cases = []
    for what, report in reports:
        cases.append({"id": ids("report", "text"), "what": what, "report": report, "out": fr.report_text(report)})
    return {"reports/cases.json": {"about": "Report.text from a Report without its text (formats/sheet.json report). A runner compares out "
                                            "byte for byte. Lengths count code points.", "cases": cases}}


def number_cases():
    values = [0, 1, -1, 4.0, 0.5, -2.5, 1e15, 1e16, 1e21, 1e-7, 1.5e-10, 0.1 + 0.2, -0.0, 123456789.125, 2 ** 53, 2 ** 53 + 2.0, 1 / 3, 5e-324,
              1.7976931348623157e308, float("inf"), float("-inf"), float("nan"), 9999, 10000, -12345, 231000, 1.07e10, -45678.5, 100000.25]
    cases = []
    for i, v in enumerate(values, 1):
        written = "Infinity" if v == float("inf") else "-Infinity" if v == float("-inf") else "NaN" if v != v else repr(float(v))
        cases.append({"id": f"number-{i}", "value": written, "out": ff.number_text(v), "estimate": ff.estimate_text(v)})
    return {"about": "A number as a text (formats/figure.json placeholders.shown). value is the number as a double, written as Python's repr "
                     "writes it, or Infinity, -Infinity or NaN; out is the text. A runner reads value as a double and compares out exactly. "
                     "estimate is the same number as an estimate is shown (placeholders.estimates), compared exactly by a runner that shows estimates.",
            "cases": cases}


def grouped_cases():
    """Numbers a placeholder writes (formats/figure.json placeholders.grouped): from five digits grouped, unless a name or the words round them make a code."""
    given = {"total": 82890, "ratio": 12345.5, "small": 9999, "user_id": 48213, "userId": 48213, "zip_code": 94105, "visits": 1000000, "negative": -45000}
    rows = [("{{given.total}}", "a number alone"), ("{{given.total}} dollars billed", "a number in words"), ("about {{given.total}}/s", "a rate"),
            ("{{given.ratio}} on average", "a fraction keeps its digits"), ("{{given.small}} a day", "four digits stay as they are"),
            ("{{given.user_id}}", "a name ending in id"), ("user {{given.userId}}", "a name in camel case ending in Id"), ("{{given.zip_code}}", "a name ending in code"),
            ("user-{{given.total}}", "joined to a word by a hyphen"), ("v{{given.total}}", "joined to a letter"), ("id:{{given.total}}", "after a colon"),
            ("{{given.total}}x", "followed by a letter"), ("room 5.{{given.total}}", "after a point that follows a digit"),
            ("({{given.visits}})", "in brackets"), ("{{given.negative}} left", "a negative number"), ("$" + "{{given.total}}", "after a sign"),
            ("{{given.total}}.", "at the end of a sentence"), ("{{given.total}} and {{given.visits}}", "two in words")]
    cases = []
    for i, (text, what) in enumerate(rows, 1):
        cases.append({"id": f"grouped-{i}", "what": what, "text": text, "given": given, "out": fr.fill(text, {"given": given})})
    return {"about": "A text with placeholders of numbers a test or a figure gives, filled (formats/figure.json placeholders.grouped). A runner reads "
                     "the figure's data as given, fills text and compares out exactly.", "cases": cases}


def mark_id_cases():
    texts = ["here", "Here It Is", "  two  words  ", "a-b_c d", "3 left", "", "{{run.i}}", "as", "named", "to", "x" * 40, "a" * 31 + " b",
             "café au lait", "İstanbul", "straße", "nach {{run.i}} vorn", "--", "ok!", "A1", "m-1"]
    return {"about": "A mark's id from its text (formats/figure.json identity.markId). A runner compares out exactly.",
            "cases": [{"id": f"markid-{i}", "text": t, "out": ff.mark_id(t)} for i, t in enumerate(texts, 1)]}


def key_cases():
    pairs = [("Two Words", "two words"), ("two-words", "two words"), ("a_b-c", "a b"), ("  a   b  ", "a b"), ("Café", "café"), ("İSTANBUL", "i̇stanbul"),
             ("STRASSE", "strasse"), ("straße", "strasse"), ("two words here", "words"), ("swords", "words"), ("words2", "words"), ("x-words", "words"),
             ("the café", "café"), ("cafés", "café"), ("a.b", "a"), ("ab", "a"), ("Ωmega", "ω"), ("one two", "one two")]
    cases = []
    for i, (text, words) in enumerate(pairs, 1):
        t, w = ff.key_of(text), ff.key_of(words)
        cases.append({"id": f"key-{i}", "text": text, "words": words, "folded": t, "wordsFolded": w, "exact": t == w, "whole": ff.whole_word(w, t)})
    return {"about": "How words are folded and matched (formats/figure.json address.wordsMatch). folded and wordsFolded are the two folds; exact is "
                     "whether they are equal, whole whether the words stand in the text as whole words. A runner compares all four exactly.",
            "cases": cases}


def rights_cases():
    cases, n = [], 0
    for room in ROOMS:
        for has in has_combos():
            n += 1
            r = ff.rights(room, has)
            effective = [v for v in CLIENT["verbs"] if v in r["verbs"]]
            cases.append({"id": f"rights-{n}", "room": room, "has": has, "verbs": sorted(r["verbs"]), "client": effective,
                          "views": r["views"], "values": r["values"], "illustration": r["illustration"]})
    return {"about": "What a session may do (formats/cues.json rights): for each room and each combination of what a question has, the verbs "
                     "of the grammar it allows (sorted), those the client performs (in client.json's order), whether a view may be named, the value "
                     "channel and whether a drawer's figure is an illustration. A runner compares every field; verbs as a set.",
            "cases": cases}


def typed_cases():
    texts = ["S-1 is free", "MD5, then base62", "10 s up", "25 × 1", "O(1) a lookup", "keeps {{an_estimate}}", "0-3", "about 1,200 a second", "9h",
             "3x faster", "the 2nd try", "v2", "p99", "two of them", "1e3 tokens", "UTF-8", "seat 2A", "O(n^2) pairs", "３ edits", "½ full", "v2.5",
             "0.5 of it", "-4 and 7", "1.2.3", "x800"]
    return {"about": "The numbers a text holds (formats/figure.json numbers.tokens). A runner compares out exactly, in order.",
            "cases": [{"id": f"typed-{i}", "text": t, "out": ff.typed_numbers(t)} for i, t in enumerate(texts, 1)]}


def value_cases():
    pairs = [
        (["twenty dollars"], "$20"), (["100000000"], "100M"), (["100 million"], "100M users"), (["100M"], "100000000"),
        (["1000"], "1 KB"), (["1024"], "1 KB"), (["1 kilobyte"], "1000 bytes"), (["2 GB"], "2"), (["2"], "2 GB"),
        (["one hundred and five"], "105"), (["twenty-five"], "25"), (["twenty five"], "25"), (["twenty five"], "20 and 5"),
        (["a million"], "1M"), (["two million five hundred thousand"], "2.5M"), (["Five Hundred"], "500"), (["one two three"], "6"),
        (["nineteen hundred"], "1900"), (["1,200 a day"], "1200"), (["1200"], "1,200"), (["1.2.3"], "1.2.3"), (["1.2.3"], "123"),
        (["3"], "3x"), (["9"], "9h"), (["100 B"], "100"), (["100B"], "100 billion"), (["10 KBs"], "10000"),
        ([], "60 s"), ([], "24 hours"), ([], "7 days"), ([], "30 days"), ([], "12 months"), ([], "52 weeks"), ([], "365 days"),
        ([], "86,400 seconds"), ([], "1,000 ms"), ([], "3 days"), ([], "86400"), ([], "60"), ([], "2 min"),
        (["{{n}} is 20"], "20"), (["keep {{twenty}}"], "20"), (["the first one"], "1"), (["and twenty"], "20"),
        (["twenty, five"], "5"), (["twenty, five"], "25"), (["３ edits"], "3"), (["0.1 million"], "100000"),
    ]
    # In an interview, where only what is given counts: a lesson also takes a number one plain step from given ones (reading.worked derived).
    cases = [{"what": f"said {said!r}, a note of {words!r}", **cue_case(i, f'[BOARD note "{words}"]', "interview", EVERY, said, kind="value")}
             for i, (said, words) in enumerate(pairs, 1)]
    return {"about": "A note whose words hold numbers in many written forms, with the texts the host gave as said: whether reading.forms "
                     "finds each value given. " + COMPARE_CUES, "cases": cases}


# ---------------------------------------------------------------------------------------------------------------------------
# Coverage: what the set must hold a case for.

def read_words_of(case, out):
    """The figures whose words a case makes a runner read: a figure that resolves, with what it resolves to; a made figure that
    resolves, with what it resolves to. A refused figure reads no word, except one refused only for want of a run (R3), whose
    words are read once a recorder exists (needs: run)."""
    if not isinstance(out, dict):
        return []
    run_bound = case.get("needs") == ["run"] and out.get("refuse", {}).get("code") == "unbound-name"
    if isinstance(case.get("figure"), dict) and ("refuse" not in out or run_bound):
        return [case["figure"]] + ([out["figure"]] if "parts" in out else [])
    made_ = out.get("figure")
    if isinstance(made_, dict) and "refuse" not in made_ and isinstance(out.get("resolved"), dict) and "refuse" not in out["resolved"]:
        return [made_, out["resolved"]["figure"]]
    return []


def coverage(files):
    """What has no case: a closed word of figure.json, a type row, a view, or a refusal code checked from data."""
    figures, codes, types, views = [], set(), set(), set()
    for name, body in files.items():
        for case in body.get("cases", []) if isinstance(body, dict) else []:
            out = case.get("out")
            figures += read_words_of(case, out)
            text = json.dumps(out)
            codes |= set(re.findall(r'"code": "([a-z-]+)"', text))
            for step in case.get("steps", []):
                codes |= {r.get("code") for r in step["out"].get("results", []) if not r["ok"]}
            if name.startswith("made/"):
                types.add(case["type"])
                if case["cue"]["verb"] == "see":
                    views.add(case["cue"]["args"].get("view"))
    missing = []
    found = {}

    def words(node, key=None):
        if isinstance(node, dict):
            for k, v in node.items():
                words(v, k)
        elif isinstance(node, list):
            for v in node:
                words(v, key)
        elif isinstance(node, str):
            found.setdefault(key, set()).add(node)
            for m in re.findall(r"\$[a-z]+", node):
                found.setdefault("$", set()).add(m)
            for m in re.findall(r"\{\{(in|out|run|was|given)\b", node):
                found.setdefault("scope", set()).add(m)
            for m in re.findall(r"^(rect|ellipse|circle|line|arrow|text|pic) ", node):
                found.setdefault("shape", set()).add(m)
        elif isinstance(node, bool) and node:
            found.setdefault(key, set()).add(True)
    for f in figures:
        words(f)
    # Where each closed list's words sit in a figure.
    where = {"form": ["form"], "made": ["made"], "mark": ["kind"], "steps": ["steps"], "rowStyle": ["style"], "gridStyle": ["style"],
             "treeStyle": ["style"], "networkStyle": ["style"], "series": ["kind"], "axis": ["kind"], "scale": ["scale"], "scope": ["scope"],
             "shape": ["shape"], "fill": ["fill"], "compare": ["by", "is"], "ends": ["ends"], "opens": ["opens"], "recorder": ["$"],
             "align": ["align"], "direction": ["direction"], "side": ["side"], "lane": ["lane"], "role": ["role"]}
    for closed, words_ in ff.RULES["closed"].items():
        held = set().union(*[found.get(k, set()) for k in where[closed]])
        for w in words_:
            if w not in held:
                missing.append(f"no case holds the closed word {w} ({closed})")
    for t in type_rows():
        if t not in types:
            missing.append(f"no made case has a value of the type row {t}")
    for v in [None] + [v for v in ff.CUES["views"] if v != "about"]:
        if v not in views:
            missing.append(f"no made case draws the view {v or '(the default)'}")
    for code in ff.RULES["refusal"]["codes"]:
        if code not in DRAWN and code not in PAGE_ONLY and code not in codes:
            missing.append(f"no case refuses with {code}")
    return missing


def the_set():
    ids = Ids()
    files = dict(cue_files())
    rfiles, resolved = resolve_files(ids)
    files.update(rfiles)
    files.update(address_files(ids, resolved))
    files.update(reveal_files(ids, resolved))
    files.update(made_files(ids))
    files.update(board_files(ids))
    files.update(drawer_files(ids))
    files.update(report_files(ids))
    files["numbers.json"] = number_cases()
    files["grouped.json"] = grouped_cases()
    files["markids.json"] = mark_id_cases()
    files["keys.json"] = key_cases()
    files["rights.json"] = rights_cases()
    files["typed.json"] = typed_cases()
    files["cues/values.json"] = value_cases()
    files["cues/hints.json"] = hint_cases()
    import run_cases   # noqa: E402: it reads this module's sessions and readers
    runs = run_cases.files(sys.modules[__name__], ids)
    files.update(runs)
    performs = all(v in CLIENT["verbs"] for v in ("run", "step"))
    import live_cases   # noqa: E402: the same
    live = live_cases.files(sys.modules[__name__])
    files.update(live)
    tries = "try" in CLIENT["verbs"]
    listed = sorted(name for name in files if (performs or name not in runs) and (tries or name not in live))
    files["index.json"] = {
        "about": "The conformance set. jobs/verify/conformance.py writes every file from the reference reading; nothing else "
                 "writes here but sheets/, which mac/tools/board-bench/sheet.py writes. A refusal is compared by code and at; a hint only "
                 "has to be there. A case with needs gives what a client that lacks what needs names returns, so every client runs it; "
                 "needs marks the cases a recorder will change. No case holds a source path, and every case id is a kind, a form and a "
                 "number.",
        "client": CLIENT,
        "files": listed,
    }
    if not performs:
        files["index.json"]["runs"] = sorted(runs)
        files["index.json"]["runsAbout"] = ("The files of a client that performs run and step. They are listed under files "
                                            "once formats/client.json names both verbs, and every client runs them then; until that, a "
                                            "client that performs them runs these too, and one that does not leaves them.")
    if not tries:
        files["index.json"]["live"] = sorted(live)
        files["index.json"]["liveAbout"] = ("The files of live try: the trace call and the reading of try. They are listed under "
                                            "files once formats/client.json names try, and every client runs them then; until that, no "
                                            "client's runner reads them.")
    return {name: json.dumps(body, indent=1, ensure_ascii=False) + "\n" for name, body in files.items()}, files


def main(argv):
    if argv[1:] not in (["write"], ["check"]):
        print(__doc__.strip().split("\n\n")[1])
        return 2
    want, files = the_set()
    missing = coverage(files)
    if argv[1] == "write":
        for old in OUT.rglob("*.json") if OUT.exists() else []:
            if str(old.relative_to(OUT)) not in want and not str(old.relative_to(OUT)).startswith("sheets/"):
                old.unlink()
        for name, text in want.items():
            path = OUT / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(text, encoding="utf-8")
        print(f"conformance: {sum(len(json.loads(t).get('cases', [])) for t in want.values())} cases in {len(want)} files")
        for m in missing:
            print(m, file=sys.stderr)
        return 1 if missing else 0
    have = {str(p.relative_to(OUT)): p.read_text(encoding="utf-8") for p in OUT.rglob("*.json")} if OUT.exists() else {}
    have = {k: v for k, v in have.items() if not k.startswith("sheets/")}
    problems = [f"{name} differs from the reference: run conformance.py write" for name in want if name in have and have[name] != want[name]]
    problems += [f"{name} is missing: run conformance.py write" for name in want if name not in have]
    problems += [f"{name} is not made by the reference: remove it" for name in have if name not in want]
    problems += missing
    for problem in problems:
        print(problem, file=sys.stderr)
    if not problems:
        print(f"conformance ok: {len(want)} files")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
