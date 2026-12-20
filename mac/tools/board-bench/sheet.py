#!/usr/bin/env python3
"""The session sheet: one session's names, and one worked cue for each verb its room allows, rendered by code from the
question's own data. The bench's static prompts (prompts/voice.txt, and the app's Resources/Prompts/drawer.md) hold
the grammar with meta-names only, and no example from any question. The sheet is the one place a session's names reach
a model, so it is made here, the same way for every question.

Needs Python 3.9+, PyYAML and jsonschema (the check of the figure format reads it).

  sheet.py voice QUESTION ROOM       the voice's prompt: prompts/voice.txt with the sheet for this question and room
  sheet.py drawer QUESTION ROOM      the drawer's prompt: the app's drawer.md with its sheet, the outline made from the schema,
                                     and the minimal reply of each form the question and room allow, as the budget leaves room
  sheet.py sheet QUESTION ROOM       the voice's sheet alone
  sheet.py shape [ROOM]              the drawer's shape: the outline made from formats/figure.schema.json, the format's rules,
                                     and the minimal reply of each form the room allows when no question is at hand
  sheet.py dev                       the first code and the first system design question of the sampler's dev draw
  sheet.py check [--json FILE]       render every question in every room and prove the sheets by code
  sheet.py facts (--dev | --all | QUESTION...)
                                     one JSON line {id, facts} per question: the facts of formats/board.schema.json
  sheet.py render --facts FILE --room ROOM [--verbs a,b] [--when always|asked]
                                     one JSON line {id, room, verbs, when, text} per facts line
  sheet.py twin --swift FILE [--facts FILE]
                                     the app's sheets (lines {id, room, verbs, when, text}) against these; lists differences
  sheet.py conformance [--check]     write jobs/verify/conformance/sheets from the dev draw, the drawer's prompts in its drawer/ for
                                     the rooms the drawer serves, and formats/drawer.json with the app's copy; with --check, fail when
                                     any no longer renders from the facts the sheet files hold (a new question, which moves the draw, doesn't)
  sheet.py drawer-render --facts FILE --room ROOM
                                     one JSON line {id, room, text} per facts line: the drawer's prompt, with the twin's request and said
  sheet.py drawer-twin --swift FILE [--facts FILE]
                                     the app's drawer prompts (lines {id, room, text}) against these; lists differences

QUESTION is a question id. ROOM is a room of formats/cues.json's rights: lesson, debrief or interview.

What the sheet holds, all read from data:
  the room, what it shows, what the question has, and the limits of a tag (formats/cues.json)
  the verbs the rights function allows (formats/cues.json rights, as jobs/verify/figure_format.py works it out)
  the names a verb of this room can take: menu figures and their part ids, parameters and their types (formats/types.json),
    a SQL test's tables, solutions, wrong ideas and their traps, public test ids, estimates, stages, views, tones and
    pictures from the library that the statement names
  one worked line for each allowed verb, from formats/cues.json's patterns and this session's names. A value comes only
    from the first public example (or, on a question with estimates and no tests, from an assumption), never from a
    hidden test. A verb with nothing to name gets no line.

A sheet is rendered from the question's facts alone (sheet.facts, formats/board.schema.json) and the fixed words of
formats/sheet.json, so the app's sheet renders the same text from the same facts. verbs is what the caller allows (its
client's verbs, or none under a policy that draws nothing); when "asked" adds sheet.json's asked line.

The check renders every question in every room and fails on: a worked line that the format's cue check refuses or the
room's rights do not allow; a word of a sheet that is neither the sheet's own fixed text nor the question's own data;
and a name the prompt check would flag that belongs to another question.
"""
import ast
import argparse
import json
import re
import sqlite3
import sys
import time
from collections import Counter, defaultdict
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
sys.path.insert(0, str(HERE))
sys.path.insert(0, str(REPO / "jobs" / "verify"))
import sample  # noqa: E402
import figure_format as ff  # noqa: E402
import figure_convert  # noqa: E402
import runs as stored_runs  # noqa: E402

PROMPTS = HERE / "prompts"
DRAWER_TEMPLATE = REPO / "mac/Sources/OpenGrindCore/Resources/Prompts/drawer.md"   # the app's template, which the bench measures too
PICTURES = REPO / "mac/board/pictures/pictures.json"   # the page's library, shared by every client
SHEET = json.loads((REPO / "formats" / "sheet.json").read_text(encoding="utf-8"))
WORDS = SHEET["session"]
CUES, TYPES, SCHEMA, RULES = ff.CUES, ff.TYPES, ff.SCHEMA, ff.RULES
ROOMS = tuple(CUES["rights"]["rooms"])
VERBS = [v for v in CUES["verbs"]]
HAS = tuple(CUES["rights"]["has"])
ID = re.compile(ff.TOKENS["id"])
SLUG = re.compile(ff.TOKENS["slug"])
NAME = re.compile(ff.TOKENS["name"])
NUMBER = re.compile(r"-?[0-9]+(?:\.[0-9]+)?")   # formats/cues.json tokens.value, its number
LONGEST = CUES["tag"]["longest"]
OWN_SUFFIXES = (".yaml", ".json", ".md", ".sql", ".html")
PICTURES_ON_SHEET, PICTURES_FOR_DRAWER = 6, 24   # budgets: what a sheet may spend on pictures, never what fits a question
PICTURE_STOP_WORDS = {"group", "key", "person", "play", "target"}
TAG_WORDS = {w.lower() for w in re.findall(r"\[([A-Z]+) ", CUES["tag"]["form"])}   # the tag's own wrapper word
SLOT = re.compile(r"(?<!\{)\{([a-z_]+)\}(?!\})")


def is_id(text):
    return isinstance(text, str) and bool(ID.fullmatch(text))


def slug(name):
    """A part id from a name the catalog gives a part (formats/figure.json identity): words joined by -, lower case."""
    s = re.sub(r"(?<=[a-z0-9])(?=[A-Z])", "-", str(name))
    s = re.sub(r"[^A-Za-z0-9]+", "-", s).strip("-").lower()
    return s if is_id(s) else None


def figure_of(name):
    """The figure a see or a put makes is named after its data: the name lowered, with _ as - (formats/cues.json reading.named)."""
    s = str(name).lower().replace("_", "-")
    return s if is_id(s) else None


def limits_of(pattern_token):
    """(least, most) from a token's {a,b}, as formats/cues.json writes its lengths."""
    m = re.search(r"\{(\d+),(\d+)\}", ff.TOKENS[pattern_token])
    return (int(m.group(1)), int(m.group(2))) if m else (None, None)


# ---------------------------------------------------------------- one question's own data

class Question:
    """What a session can name, read from one question folder. Nothing here names a question or a track."""

    def __init__(self, qdir):
        self.dir = Path(qdir)
        doc = sample.read_yaml(self.dir / "question.yaml") or {}
        self.id = doc.get("id") or self.dir.name
        build = self._yaml("build.yaml")
        solution = self._yaml("solution.yaml")
        if not solution and (self.dir / "numbers.yaml").exists():
            # A question written as a story keeps its numbers in numbers.yaml: values given, and sums.
            numbers = self._yaml("numbers.yaml")
            solution = {"estimation": {"assumptions": numbers.get("given") or [], "formulas": numbers.get("sums") or []}}
        sig = doc.get("signature") or build.get("signature") or {}
        self.kind = sig.get("kind") if sig else None
        self.params = [(p["name"], str(p["type"]), p.get("passed", True) is not False) for p in sig.get("params") or []] if self.kind != "class" else []
        self.klass = sig if self.kind == "class" else None
        self.tables, self.rows = self._tables()
        self.example = sample.first_example(self.dir)
        if self.example and "sql" in self.example:
            self.rows = self._rows(self.example["sql"])
        self.tests = self._public_tests()
        approaches = self._yaml("solutions/solutions.yaml")
        runnable = [a for a in approaches.get("approaches") or [] if isinstance(a, dict) and (a.get("code") or a.get("file"))]
        runnable.sort(key=lambda a: not a.get("optimal"))  # stable: the first optimal one leads, then the written order
        self.solutions = [a["id"] for a in runnable if SLUG.fullmatch(str(a.get("id", "")))]
        self.wrong = [(w["id"], w.get("counterexample")) for w in approaches.get("wrongApproaches") or []
                      if isinstance(w, dict) and SLUG.fullmatch(str(w.get("id", "")))]
        code = bool(self.solutions) or any(p.is_file() for p in (self.dir / "solutions").glob("*/*"))
        est = solution.get("estimation") or {}
        self.assumptions = [a for a in est.get("assumptions") or [] if isinstance(a, dict) and NAME.fullmatch(str(a.get("id", "")))]
        self.formulas = [f for f in est.get("formulas") or [] if isinstance(f, dict) and NAME.fullmatch(str(f.get("id", "")))]
        self.stages = [(s["id"], s.get("title")) for s in build.get("stages") or [] if isinstance(s, dict) and s.get("id")]
        self.figures = self._figures()
        statement = self.dir / "statement.md"
        self.statement = statement.read_text(encoding="utf-8") if statement.exists() else ""
        self._own = None
        self.has = {"tests": bool(self.tests) and code, "estimates": bool(self.assumptions or self.formulas),
                    "figures": bool(self.figures), "stages": bool(self.stages)}

    def context(self):
        """What the format's check needs to know of this question (jobs/verify/figure_format.py, problems): its names, and
        from them what it has. A test is named and never read: a drawer binds no test."""
        return {"tests": {t: {} for t in self.tests} if self.has["tests"] else {},
                "estimates": [e["id"] for e in self.assumptions + self.formulas],
                "figures": [f["id"] for f in self.figures], "stages": [s for s, _ in self.stages], "solutions": self.solutions}

    def own_text(self):
        """Every text file of the question folder, statement first: what its sheet may draw words from."""
        if self._own is None:
            files = sorted((p for p in self.dir.rglob("*") if p.is_file() and p.suffix in OWN_SUFFIXES), key=lambda p: (p.name != "statement.md", p.as_posix()))
            self._own = "\n".join(p.read_text(encoding="utf-8", errors="replace") for p in files)
        return self._own

    def _yaml(self, rel):
        p = self.dir / rel
        return (sample.read_yaml(p) or {}) if p.exists() else {}

    def _tables(self):
        schema = self.dir / "schema.sql"
        if not schema.exists():
            return {}, {}
        db = sqlite3.connect(":memory:")
        try:
            db.executescript(schema.read_text(encoding="utf-8"))
            names = [r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type='table' ORDER BY rowid")]
            return {t: [r[1] for r in db.execute(f'PRAGMA table_info("{t}")')] for t in names}, {}
        finally:
            db.close()

    def _rows(self, inserts):
        """The rows of each table once the example's inserts have run, in insert order."""
        db = sqlite3.connect(":memory:")
        try:
            db.executescript((self.dir / "schema.sql").read_text(encoding="utf-8"))
            db.executescript(inserts)
            return {t: [list(r) for r in db.execute(f'SELECT * FROM "{t}" ORDER BY rowid')] for t in self.tables}
        except sqlite3.DatabaseError:
            return {}
        finally:
            db.close()

    def _public_tests(self):
        """The ids of the tests shown with the statement, in stage order. A hidden test is never named here."""
        rank = {s: i for i, s in enumerate(sample.stage_order(self.dir))}
        ids = []
        for p in sorted(self.dir.glob("tests/**/examples.json"), key=lambda p: (rank.get(p.parent.name, len(rank)), p.as_posix())):
            ids += [c["id"] for c in json.loads(p.read_text(encoding="utf-8")) if isinstance(c, dict) and "id" in c]
        for p in sorted(self.dir.glob("tests/**/datasets.yaml")):
            ids += [c["id"] for c in sample.read_yaml(p) or [] if isinstance(c, dict) and c.get("kind") == "example" and "id" in c]
        return [i for i in ids if SLUG.fullmatch(str(i))]

    def _figures(self):
        """The menu (formats/figure.json engine.menu): the question's stored figures as format 1 converts them
        (jobs/verify/figure_convert.py), less any whose body is a picture's file, which the board can't show, and any drawn
        from a test other than the example in view, whose values the board doesn't have. Each has its id, the ids of the
        parts it names, its nodes and its reveal groups, with what the learner sees: its caption, its parts' words and the
        parts each later group adds (menu_words)."""
        shown = (self.example or {}).get("id")
        figures = figure_convert.in_view(figure_convert.question_figures(self.dir), None if shown is None else str(shown))
        by_id = {f["id"]: f for f in figures}
        out = figure_convert.menu(figures)
        for item in out:
            item.update(menu_words(by_id.get(item["id"]) or {}, item["parts"]))
        return out


def plain(text):
    """A name with its case and every sign taken out, so EventWriter and event-writer read as the same words."""
    return re.sub(r"[^a-z0-9]", "", str(text).lower())


def menu_words(fig, parts):
    """What a learner sees of a menu figure, for the sheet (C4): its title or caption; each part's words where they are not
    its id written another way; and for each group after the first, the parts it adds. Read from the figure's first list, the
    one the menu takes its parts from."""
    body = figure_convert._body(fig)
    first = next((v for v in body.values() if isinstance(v, list) and v and all(isinstance(x, dict) for x in v)), [])
    words = {}
    for item in first:
        pid = item.get("id")
        said = next((item[k].strip() for k in ("label", "title", "text", "name") if isinstance(item.get(k), str) and item[k].strip()), None)
        if pid in parts and said and plain(said) != plain(pid) and pid not in words and '"' not in said:
            words[pid] = said
    adds = []
    for group in [g["id"] for g in fig.get("reveal") or []][1:]:
        added = [item["id"] for item in first if item.get("reveal") == group and item.get("id") in parts]
        if added:
            adds.append([group, added])
    caption = fig.get("title") or fig.get("caption")
    return {"caption": str(caption) if caption else None, "labels": [[p, words[p]] for p in parts if p in words], "adds": adds,
            **roles_of(fig), **({} if parts else reach_words(body))}


def roles_of(fig):
    """Each group's role and label (board.schema.json facts.figures roles), when any group of the figure has a role:
    what showing it gives away, and so when it goes up. A group without one is an answer (figure.json reveal.role)."""
    groups = [g for g in fig.get("reveal") or [] if isinstance(g, dict) and g.get("id")]
    if not any(g.get("role") for g in groups):
        return {}
    def label(g):
        text = g.get("label")
        return text.strip() if isinstance(text, str) and text.strip() and '"' not in text else None
    return {"roles": [[g["id"], g.get("role") or "answer", label(g)] for g in groups]}


QUOTES_ON_SHEET = 9   # a budget: how many words of a figure with no parts the sheet offers to quote (a 3 by 3 lettered grid is nine)
QUOTE_CHARS = 40      # and how many characters of them in all, so the sheet's line stays short; at least one is always offered
UNQUOTABLE = re.compile(r'\{\{|["\[\]]')


def reach_words(body):
    """How a figure with no part ids is addressed (R8): its cells, each a place from 0 counted across every strip of the first
    list in reading order (figure.json address.targets position), and up to QUOTES_ON_SHEET of its plain words on screen, each
    an address in double quotes, taken a strip at a time so every strip offers some. A strip whose cells come from a value has
    no count here and so the figure has none (the places after it would be unknown), and a word with a placeholder, a double
    quote or a square bracket is not offered."""
    out = {}
    first = next((v for v in body.values() if isinstance(v, list) and v and all(isinstance(x, dict) for x in v)), [])
    lists = [strip.get("cells") for strip in first]
    if lists and all(isinstance(c, list) and all(isinstance(x, dict) for x in c) for c in lists) and sum(len(c) for c in lists):
        out["cells"] = sum(len(c) for c in lists)
    offers = []
    for cells in lists:
        words = []
        for cell in cells if isinstance(cells, list) else []:
            text = cell.get("text") if isinstance(cell, dict) else None
            if isinstance(text, str) and text.strip() and not UNQUOTABLE.search(text) and len(text.strip()) <= 60:
                words.append(text.strip())
        offers.append(words)
    quotes = []
    for turn in range(max([len(w) for w in offers] or [0])):
        for words in offers:
            if turn < len(words) and words[turn] not in quotes:
                quotes.append(words[turn])
    chosen, used = [], 0
    for word in quotes[:QUOTES_ON_SHEET]:
        if chosen and used + len(word) > QUOTE_CHARS:
            break
        chosen.append(word)
        used += len(word)
    if chosen:
        out["quotes"] = chosen
    return out


# ---------------------------------------------------------------- values, written as a cue writes them

def number_text(v):
    """A number as a cue writes it: figure_format.number_text (R10), or None when that is no number of the cue grammar."""
    s = ff.number_text(v)
    return s if NUMBER.fullmatch(s) else None


def text_value(s):
    """A text in double quotes, with every character a quoted value can't hold written as \\x and two hex digits."""
    out = []
    for ch in s:
        if ch in '"[]\\' or ord(ch) < 32 or ord(ch) == 127:
            out.append("\\x%02x" % ord(ch))
        else:
            out.append(ch)
    return '"' + "".join(out) + '"'


def scalar(v):
    if v is None:
        return "null"
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, (int, float)):
        return number_text(v)
    if isinstance(v, str):
        return text_value(v)
    return None


def cue_values(v):
    """Values as formats/cues.json tokens.values writes them: spaces between, / before the next row. None when the value
    can't be written so: a map, a list nested deeper than rows, an empty list."""
    if not isinstance(v, list):
        return scalar(v)
    if not v:
        return None
    if all(not isinstance(x, (list, dict)) for x in v):
        parts = [scalar(x) for x in v]
    elif all(isinstance(x, list) and x and all(not isinstance(y, (list, dict)) for y in x) for x in v):
        parts = [" ".join(scalar(y) or "\0" for y in x) for x in v]
        parts = [" / ".join(parts)]
    else:
        return None
    return None if any(p is None or "\0" in p for p in parts) else " ".join(parts)


def tag(*cues):
    return say("tag", cues=WORDS["join"]["cues"].join(cues))


def fits(cue):
    return len(tag(cue)) <= LONGEST


# ---------------------------------------------------------------- what a figure made from data can be pointed at

def drawing(type_name):
    row, _ = ff.type_row(type_name)
    return row


def targets(type_name, value):
    """(one, pair): an address target of one part of the figure a value's default drawing makes, and two parts of it for a
    bracket or an arrow, read by the type's drawing and reading (formats/types.json, formats/figure.json address)."""
    row = drawing(type_name)
    draw = row.get("draw") or {}
    form, reading = draw.get("form"), row.get("stored")
    if form == "grid" and isinstance(value, list) and value and isinstance(value[0], list) and value[0]:
        pair = ("0/0", "0/1") if len(value[0]) > 1 else ("0/0", "1/0") if len(value) > 1 else None
        return "0/0", pair
    if form in ("row", "tree") and reading in ("plain", "level-order", "in-order") and isinstance(value, (list, str)):
        places = [i for i, x in enumerate(value) if x is not None] if isinstance(value, list) else list(range(len(value)))
        if places:
            return str(places[0]), (str(places[0]), str(places[1])) if len(places) > 1 else None
    return ("all", None) if form else (None, None)


# ---------------------------------------------------------------- the facts: what a sheet may name, worked out once

def plain_json(value):
    """A value as JSON can hold it. YAML can read a date and a test can hold a number JSON has no text for; such a value is
    kept as its text, so the facts always load in another language."""
    if isinstance(value, dict):
        return {str(k): plain_json(v) for k, v in value.items()}
    if isinstance(value, (list, tuple)):
        return [plain_json(v) for v in value]
    if value is None or isinstance(value, (bool, int, str)):
        return value
    if isinstance(value, float):
        return value if value == value and value not in (float("inf"), float("-inf")) else ff.number_text(value)
    return str(value)


def text_or_none(value):
    """A text the sheet writes only when it has one: an empty or missing label, unit or title is none."""
    return str(value) if value else None


def table_values(rows, table):
    """The largest prefix of a table's rows that a put line can hold, written as cue values, or None."""
    kept = []
    for r in rows:
        vals = cue_values(kept + [r])
        if vals is None or not fits(line("put", name=table, values=vals)):
            break
        kept.append(r)
    return cue_values(kept) if kept else None


def facts_of(q, library=None):
    """The facts of one question (formats/board.schema.json facts): everything its sheet names, worked out from its folder.
    Session renders from these alone, so a sheet in another language renders the same text from the same facts."""
    library = library if library is not None else load_library()
    ex = q.example or {}
    args = ex.get("args") if isinstance(ex.get("args"), dict) else {}
    params = []
    for n, t, passed in q.params:
        row = drawing(t)
        draw = row.get("draw")
        one, pair = targets(t, args[n]) if n in args else (None, None)
        params.append({"name": n, "type": t, "passed": passed, "drawn": how_drawn(t),
                       "draw": {k: draw[k] for k in ("form", "style") if k in draw} if draw else None,
                       "figure": figure_of(n) if passed else None,
                       "values": cue_values(args[n]) if n in args else None,
                       "one": one, "pair": list(pair) if pair else None})
    tables = []
    for t, columns in q.tables.items():
        rows = q.rows.get(t) or []
        one, pair = targets("table", rows) if rows else ("all", None)
        tables.append({"name": t, "columns": list(columns), "figure": figure_of(t), "values": table_values(rows, t),
                       "one": one, "pair": list(pair) if pair else None})
    klass = None
    if q.klass:
        k = q.klass
        klass = {"name": str(k.get("name")),
                 "constructor": [{"name": str(p["name"]), "type": str(p["type"])} for p in k.get("constructor") or []],
                 "methods": [{"name": str(m["name"]), "params": [{"name": str(p["name"]), "type": str(p["type"])} for p in m.get("params") or []],
                              "returns": str(m["returns"]) if m.get("returns") is not None else None}
                             for m in k.get("methods") or []]}
    example = None
    if q.example and "sql" in q.example and q.tables:
        example = {"id": str(ex.get("id")), "tables": {t: {"columns": list(c), "rows": plain_json(q.rows.get(t) or [])} for t, c in q.tables.items()},
                   "out": plain_json(ex.get("expected"))}
    elif q.example and isinstance(ex.get("args"), dict):
        example = {"id": str(ex.get("id")), "args": plain_json(args), "out": plain_json(ex.get("expected"))}
    see, data, put = choose(q, args)
    out = {
        "kind": q.kind if q.kind in ("function", "class") else "query" if q.tables else None,
        "params": params, "class": klass, "tables": tables, "example": example,
        "tests": list(q.tests), "solutions": list(q.solutions), "wrong": [[w, t] for w, t in q.wrong],
        "assumptions": [{"id": a["id"], "label": text_or_none(a.get("label")), "unit": text_or_none(a.get("unit")), "value": plain_json(a.get("value"))}
                        for a in q.assumptions],
        "formulas": [{"id": f["id"], "label": text_or_none(f.get("label"))} for f in q.formulas],
        "stages": [[str(s), text_or_none(t)] for s, t in q.stages],
        "figures": [{"id": f["id"], "parts": list(f["parts"]), "groups": list(f["groups"]), "caption": f.get("caption"),
                     **({"nodes": list(f["nodes"])} if f.get("nodes") else {}),
                     "labels": [list(x) for x in f.get("labels") or []], "adds": [[g, list(ps)] for g, ps in f.get("adds") or []],
                     **({"points": [[s, list(ws)] for s, ws in f["points"]]} if f.get("points") else {}),
                     **({"cells": f["cells"]} if f.get("cells") else {}), **({"quotes": list(f["quotes"])} if f.get("quotes") else {}),
                     **({"roles": [list(r) for r in f["roles"]]} if f.get("roles") else {})}
                    for f in q.figures],
        "pictures": pictures_named(q.statement, library, PICTURES_ON_SHEET),
        "views": None,
        "see": see, "put": list(put) if put else None,
        "data": [data[0], data[1], data[2], list(data[3]) if data[3] else None] if data else None,
        "has": dict(q.has),
    }
    for p in out["params"]:
        p["views"] = drawn_views(out, p["name"], views_for([p["type"]], False)) if p["passed"] else []
    taken = {v for p in out["params"] for v in p["views"]}
    order = [w for w in CUES["views"] if w != "about"]
    runs = views_for([t for _, t, passed in q.params if passed], True)
    out["views"] = {"norun": [w for w in order if w in taken], "run": [w for w in order if w in taken or (w in RUN_VIEWS and w in runs)]}
    return out


def facts(folder, library=None, runs=False):
    """sheet.facts(question folder): the facts of the question in that folder. With runs, a DSA question of kind function
    or class also lists the runs its page holds (facts.runs): recording them takes a moment for each question, so it is asked for."""
    f = facts_of(Question(folder), library)
    if runs and f["kind"] in ("function", "class"):
        listed = stored_runs.runs_of(folder, f)["facts"]
        if listed:
            f["runs"] = listed
    return f


def puts(cue, q):
    """Whether the reference makes a figure from a put line, read as the reader reads it: a put of a type the format can't put
    (records, nested values, hidden state) or of rows a type holds in one row is refused, so the sheet never shows it."""
    import figure_reading as fr
    params = [{"name": n, "type": t} for n, t, _ in q.params]
    got = fr.made({"verb": "put", "text": cue, "args": fr.cue_args(cue)}, {"room": "lesson", "facts": {"params": params}})
    return "refuse" not in got


def choose(q, args):
    """The data a see shows, the value a put writes, and the figure they make: (see name, (name, figure, one, pair), (name, values))."""
    shown = [(n, t) for n, t, passed in q.params if passed and n in args and drawing(t).get("is") != "hidden" and NAME.fullmatch(n) and figure_of(n)]
    positional = [(n, t) for n, t in shown if targets(t, args[n])[1]]
    see = (positional or shown or [None])[0]
    data = None
    if see:
        n, t = see
        one, pair = targets(t, args[n])
        data = (n, figure_of(n), one, pair)
    elif q.tables:
        table = next((t for t in q.tables if q.rows.get(t)), next(iter(q.tables)))
        rows = q.rows.get(table) or []
        if NAME.fullmatch(table) and figure_of(table):
            one, pair = targets("table", rows) if rows else ("all", None)
            data = (table, figure_of(table), one, pair)
    elif q.klass and args and "calls" in args:
        data = ("calls", "calls", *targets("calls", args["calls"]))
    put = None
    for n, t in sorted(shown, key=lambda p: p not in positional):
        vals = cue_values(args[n])
        if vals is not None and fits(line("put", name=n, values=vals)) and puts(line("put", name=n, values=vals), q):
            put = (n, vals)
            break
    if put is None and q.tables:
        for table in q.tables:
            vals = table_values(q.rows.get(table) or [], table)
            if vals is not None and NAME.fullmatch(table):
                put = (table, vals)
                break
    return (see[0] if see else None), data, put


# ---------------------------------------------------------------- the grammar, written from formats/cues.json's patterns

FORMS = WORDS["forms"]
DIGITS = re.compile(r"\[[0-9]-[0-9]\](?:\[[0-9]-[0-9]\][?*+]?)*")   # a number spelt as classes of digits, as #[1-9][0-9]? is


def _pattern_items(p, i=0):
    """A verb's pattern as alternatives of items, read as far as the ) that closes it: each item a ("lit", text), a ("tok", name)
    or a ("grp", alternatives, quantifier). Only what the patterns of formats/cues.json use is read."""
    alts, items = [], []
    while i < len(p):
        c = p[i]
        if c == ")":
            break
        if c == "|":
            alts.append(items)
            items = []
            i += 1
        elif p.startswith("(?:", i):
            inner, i = _pattern_items(p, i + 3)
            i += 1   # the )
            quant = None
            m = re.match(r"\?|\*|\+|\{\d*,\d*\}", p[i:])
            if m:
                quant = m.group(0)
                i += len(quant)
            items.append(("grp", inner, quant))
        elif c == "<":
            j = p.index(">", i)
            items.append(("tok", p[i + 1:j]))
            i = j + 1
        elif c == "\\":
            items.append(("lit", p[i + 1]))
            i += 2
        elif c == "[":
            j = p.index("]", i)
            items.append(("lit", p[i:j + 1]))
            i = j + 1
        else:
            items.append(("lit", c))
            i += 1
    alts.append(items)
    return alts, i


def _has_token(items, name):
    for it in items:
        if it[0] == "tok" and it[1] == name:
            return True
        if it[0] == "grp" and any(_has_token(a, name) for a in it[1]):
            return True
    return False


def _words_of(items):
    """The literal text of a group's items, its subgroups' included."""
    return "".join(it[1] if it[0] == "lit" else _words_of([x for a in it[1] for x in a]) if it[0] == "grp" else "\0" for it in items)


def verb_form(verb, flags=None):
    """A verb's pattern written as a form in meta-names (sheet.json session.forms). An optional part that holds an options
    entry's token or words is left out unless one of its needs is among flags; with no flags, nothing is left out."""
    pattern = DIGITS.sub(FORMS["number"], CUES["verbs"][verb]["pattern"])
    alts, _ = _pattern_items(pattern)
    seen = Counter()
    mark = verb in RULES["marks"]
    opt, grp, rep_, either = FORMS["option"], FORMS["group"], FORMS["repeat"], FORMS["or"]

    def meta(name, before):
        if name == "id" and before.endswith("named "):
            return FORMS["named"]["mark" if mark else "figure"]
        own = FORMS.get(name + "s", {}).get(verb) if name in ("id", "slug") else None
        k = seen[name]
        seen[name] += 1
        if own and k < len(own):
            return own[k]
        return FORMS["tokens"].get(name, name.upper())

    def seq(items):
        out = ""
        for it in items:
            if it[0] == "lit":
                out += it[1]
            elif it[0] == "tok":
                out += meta(it[1], out)
            else:
                out += group(it[1], it[2])
        return out

    def group(alts, quant):
        if quant == "?" and flags is not None:
            for o in FORMS["options"]:
                held = any(_has_token(a, o["token"]) for a in alts) if "token" in o else any(o["words"] in _words_of(a) for a in alts)
                if held and not any(n in flags for n in o["needs"]):
                    return ""
        if quant is None:
            texts = [seq(a) for a in alts]
            return texts[0] if len(texts) == 1 else grp[0] + either.join(texts) + grp[1]
        lead = ""
        if len(alts) == 1:
            items = alts[0]
            if items and items[0] == ("lit", " "):
                lead, items = " ", items[1:]
            if len(items) == 1 and items[0][0] == "grp" and items[0][2] is None:
                inner = either.join(seq(a) for a in items[0][1])
            else:
                inner = seq(items)
        else:
            inner = either.join(seq(a) for a in alts)
        return lead + opt[0] + inner + opt[1] + ("" if quant == "?" else rep_)

    return either.join(seq(a) for a in alts)


def metas_of(texts):
    """The meta-names the texts use, each that sheet.json session.means explains, in its order."""
    used = {m for t in texts for m in re.findall(r"\b[A-Z]+\b", t)}
    return [m for m in WORDS["means"] if m in used]


# ---------------------------------------------------------------- sizes and shapes of a test's value

def cells(value, top=True):
    """How many cells a value draws: a text at the top is its characters, a list its leaves; None for anything else."""
    if isinstance(value, str):
        return len(value) if top else 1
    if isinstance(value, list):
        counts = [cells(x, False) for x in value]
        return None if any(c is None for c in counts) else sum(counts)
    if value is None or isinstance(value, (bool, int, float)):
        return 1
    return None


def smaller(value, most):
    """A value cut to at most most cells, as an input of its own: a text's first characters, a list's first items, a list of
    rows' first whole rows. None when it can't be cut so."""
    if isinstance(value, str):
        return value[:most] or None
    if not isinstance(value, list) or not value:
        return None
    if all(not isinstance(x, (list, dict)) for x in value):
        return value[:most]
    kept, total = [], 0
    for row in value:
        n = cells(row, False)
        if n is None or total + n > most:
            break
        kept.append(row)
        total += n
    return kept or None


def is_number(v):
    return isinstance(v, (int, float)) and not isinstance(v, bool)


def flat(v):
    return isinstance(v, list) and len(v) > 0 and all(not isinstance(x, (list, dict)) for x in v)


def family_address(view, value, fid):
    """The address of one part of the figure a view draws a value as, or None when that view would draw nothing of it
    (formats/cues.json reading.drawn): a place on a row or a chart, a cell of a grid, a span of a band of pairs."""
    spec = CUES["views"][view]
    form, alias = spec["form"], spec.get("alias")
    if form == "chart":
        if alias == "pairs":
            ok = isinstance(value, list) and value and all(isinstance(x, list) and len(x) == 2 and all(is_number(y) for y in x) and x[0] <= x[1] for x in value)
            return f"{fid}.0" if ok else None
        return ("1" if len(value) > 1 else "0") if flat(value) and all(is_number(x) for x in value) else None
    if form == "grid":
        if alias == "binary":
            return "0/0" if flat(value) and all(is_number(x) and x == int(x) and x >= 0 for x in value) else None
        if alias is None and isinstance(value, list) and value and all(flat(r) for r in value):
            return "0/0"
        return None
    if form == "row" and alias is None and spec.get("type") == "list" and flat(value):
        return "1" if len(value) > 1 else "0"
    return None


# ---------------------------------------------------------------- the session

def interview_menu(figures):
    """The menu an interview may show (sheet.json build.menu): each figure whose first group is an example, cut to
    its leading example groups. Its parts are those no later group adds, and a figure with a later group gives no points, cells or
    words to quote, since the facts don't say which group holds them. A figure with no example group is left out."""
    out = []
    for x in figures:
        roles = x.get("roles") or []
        kept = []
        for g, r, _ in roles:
            if r != "example":
                break
            kept.append(g)
        if not kept:
            continue
        whole = len(kept) == len(x["groups"])
        later = {p for g, ps in x.get("adds") or [] if g not in kept for p in ps}
        parts = [p for p in x["parts"] if p not in later]
        cut = {"id": x["id"], "parts": parts, "groups": kept, "caption": x.get("caption"),
               "labels": [l for l in x.get("labels") or [] if l[0] in parts], "adds": [a for a in x.get("adds") or [] if a[0] in kept],
               "roles": [r for r in roles if r[0] in kept]}
        if whole:
            cut.update({k: x[k] for k in ("points", "cells", "quotes") if k in x})
        out.append(cut)
    return out


def fill_words(template, **slots):
    """formats/sheet.json's slots filled in one pass: a value is never read again for slots."""
    return SLOT.sub(lambda m: str(slots[m.group(1)]), template)


def spoken(items):
    """Items as a sentence lists them: joined by join.list, the last by join.both."""
    j = WORDS["join"]
    return j["both"].join(x for x in (j["list"].join(items[:-1]), items[-1]) if x) if items else ""


def parts(value, flags):
    """A teach text as the session writes it (sheet.json session.forms.needs): a text as it is, or the parts whose needs are none
    or include a flag of the session, in order."""
    if isinstance(value, str):
        return value
    return "".join(p["text"] for p in value if not p.get("needs") or any(n in flags for n in p["needs"]))


TAKES = {k: set(v) for k, v in CUES["rights"]["takes"].items() if k != "about"}


def say(key, flags=(), **slots):
    return fill_words(parts(WORDS[key], flags), **slots)


def line(verb, **slots):
    return fill_words(WORDS["lines"][verb], **slots)


def point_series(series, words):
    """One series of a chart's points on the menu line (sheet.json build.menu): each point with its words while they are few,
    else the run of addresses once and the words in order, else the address's form alone."""
    j = WORDS["join"]["list"]
    if not words:
        return say("menuPointForm", series=series)
    if len(words) <= WORDS["menuPointsEach"]:
        return j.join(say("menuPart", id=f"{series}.{i}", words=w) for i, w in enumerate(words))
    return say("menuPointRun", first=f"{series}.0", last=f"{series}.{len(words) - 1}", words=j.join(say("menuPointWords", words=w) for w in words))


class Session:
    """One question in one room: the verbs the session may write, the names they can take, and one worked line for each,
    rendered from the question's facts alone. verbs is what the caller allows, None for every verb; the sheet
    lists the room's rights within it. when is "always", or "asked" for a session that draws only when asked. record is the caller
    saying it records the learner's runs (sheet.json session.build verbs): run and step then stay listed with no run of the page's.

    The old call Session(question, room, library) still works: the facts are worked out from the question first."""

    def __init__(self, facts, room, verbs=None, when="always", library=None, record=False):
        if isinstance(facts, Question):
            if library is None and verbs and not all(isinstance(v, str) for v in verbs):
                library, verbs = verbs, None   # the old third argument was the picture library
            facts = facts_of(facts, library)
        if room not in TAKES["answers"]:   # sheet.json build.menu: a room that shows no answers lists each figure's example groups alone
            facts = {**facts, "figures": interview_menu(facts["figures"])}
        if room not in TAKES["solutions"] and facts.get("runs"):   # build.runs: a room without solutions lists only the wrong ideas' runs
            facts = {**facts, "runs": [r for r in facts["runs"] if r.get("wrong")]}
        self.f, self.room, self.when = facts, room, when
        self.has = facts["has"]
        self.rights = ff.rights(room, self.has)
        allowed = set(VERBS) if verbs is None else set(verbs)
        self.verbs = [v for v in VERBS if v in self.rights["verbs"] and v in allowed]
        if not facts.get("runs") and not record:
            self.verbs = [v for v in self.verbs if v not in ("run", "step", "try")]   # sheet.json build.verbs: no run, no verb to name or try one, unless the app records
        if not self.rights["views"] and not any(p["passed"] for p in facts["params"]) and not facts["tables"]:
            self.verbs = [v for v in self.verbs if v != "put"]   # build.verbs: a put here names nothing it can read
        if room not in TAKES["answers"] and not facts["figures"]:
            self.verbs = [v for v in self.verbs if v not in ("show", "add")]   # build.verbs: no example group, nothing to show
        # sheet.json forms.needs: what a teach part may need.
        self.flags = set(self.verbs) | {k for k in HAS if self.has[k]} | {k for k, rooms in TAKES.items() if room in rooms}
        if any((p.get("draw") or {}).get("form") == "grid" for p in facts["params"] if p["passed"]) or facts["tables"]:
            self.flags.add("grid")
        if "column" in self.flags and any(f.get("id") == "diagram" and f.get("nodes") is not None for f in facts["figures"]):
            self.flags.add("map")   # build.rules: a lesson's map, the system figure diagram (figure.json engine.map)
        self.skipped = {}   # verb -> why it has no worked line
        self.lines = {}
        self._choose()
        self._work()

    # -- the names this session can use

    def _choose(self):
        f = self.f
        self.menu = next((x for x in f["figures"] if len(x["parts"]) > 1), f["figures"][0] if f["figures"] else None)
        self.data = tuple(f["data"]) if f["data"] else None   # (name, figure id, one target, pair)
        self.put = tuple(f["put"]) if f["put"] else None
        self.pictures = f["pictures"]
        # build.worked: a see of a test whose input is over the room's cells has no line, and a put's values are cut to fit. In an
        # interview every input is held to it, so what goes up is small; in a lesson, an input drawn as a row.
        self.big = False
        most = room_cells(self.room)
        held = lambda name: self.room == "interview" or self.form_of(name) == "row"   # noqa: E731
        if self.data and held(self.data[0]):
            value = self.value_of(self.data[0])
            n = cells(value) if value is not None else None
            self.big = n is None or n > most
        if self.put and held(self.put[0]):
            value = self.value_of(self.put[0])
            n = cells(value) if value is not None else None
            if n is None or n > most:
                small = smaller(value, most) if value is not None else None
                vals = cue_values(small) if small is not None else None
                self.put = (self.put[0], vals) if vals is not None else None
        if self.big and not (self.put and self.data and figure_of(self.put[0]) == self.data[1]):
            self.data = None   # the marks' figure would never go up

    def form_of(self, name):
        """The form an input is drawn as: a parameter's draw, or a table's grid."""
        param = next((p for p in self.f["params"] if p["name"] == name), None)
        if param is None:
            return "grid" if any(t["name"] == name for t in self.f["tables"]) else None
        return (param.get("draw") or {}).get("form")

    def value_of(self, name):
        """The first example's value of an input: a parameter's argument, or a table's rows."""
        ex = self.f.get("example") or {}
        if isinstance(ex.get("args"), dict) and name in ex["args"]:
            return ex["args"][name]
        table = (ex.get("tables") or {}).get(name)
        return table.get("rows") if isinstance(table, dict) else None

    def own_names(self):
        """sheet.json ownNames that name nothing of this question: its parameters, tables and figures."""
        used = {p["name"].lower() for p in self.f["params"]} | {t["name"].lower() for t in self.f["tables"]} | {x["id"] for x in self.f["figures"]}
        return [n for n in WORDS["ownNames"] if n not in used]

    def _target(self):
        """The figure the marks land on, and its targets. Where the room shows no menu, only this session's data. Else the
        data when its figure has two parts to name, then a menu figure with named parts, then the data, then any menu figure."""
        data = self.data[1:] if self.has["tests"] and self.data and self.data[1] else None
        menu = None
        if self.menu and "show" in self.verbs:
            # build.facts: only the parts show puts up, those no later group adds.
            later = {p for g, ps in self.menu.get("adds") or [] if g not in self.menu["groups"][:1] for p in ps}
            parts = [p for p in self.menu["parts"] if p not in later]
            # In a room that shows no answers the figure is held to its example groups, so all reaches parts not on view.
            if parts or self.room in TAKES["answers"]:
                menu = (self.menu["id"], parts[0] if parts else "all", (parts[0], parts[1]) if len(parts) > 1 else None)
        for pick in ((data if data and data[2] else None), (menu if menu and menu[1] != "all" else None), data, menu):
            if pick:
                return pick
        return None, None, None

    # -- one worked line per verb

    def _work(self):
        f, fid, one, pair = self.f, *self._target()
        tests = f["tests"]
        test = tests[0] if tests else None
        other_test = tests[1] if len(tests) > 1 else test
        menu = self.menu["id"] if self.menu else None
        drawn = next(n for n in WORDS["sketches"] if n not in {x["id"] for x in f["figures"]} and n != fid)
        some = fid or (menu if "show" in self.verbs else None)
        words_most = limits_of("words")[1]
        cut = {k: v[:words_most] for k, v in WORDS["words"].items()}
        out = {}
        if menu:
            out["show"] = line("show", figure=menu)
            if len(self.menu["groups"]) > 1:   # show puts up the first group: one group leaves nothing to add
                out["add"] = line("add", figure=menu)
        if fid and one:
            for verb in ("point", "pointer", "highlight", "cross", "callout"):
                out[verb] = line(verb, figure=fid, one=one, words=cut.get(verb, ""))
            out["unmark"] = line("unmark", figure=fid)
        if fid and pair:
            out["bracket"] = line("bracket", figure=fid, **{"from": pair[0], "to": pair[1]}, words=cut["bracket"])
            out["arrow"] = line("arrow", figure=fid, **{"from": pair[0], "to": pair[1]})
        # build.worked: on a grid of the data an arrow and a callout aim at whole rows, whose ends sit at the grid's edge, where
        # the band round the figure has room; a cell inside a wide grid has none. The callout points at the whole grid, whose
        # words find free space beside it; a row of a wide table, even the last as the example writes it, may have none.
        cell = re.fullmatch(r"(\d+)/\d+", one or "")
        rows = self.value_of(self.data[0]) if cell and self.data and fid == self.data[1] else None
        if cell and isinstance(rows, list) and len(rows) > int(cell.group(1)) + 1:
            r = int(cell.group(1))
            out["arrow"] = line("arrow", figure=fid, **{"from": f"{r}/*", "to": f"{r + 1}/*"})
            out["callout"] = line("callout", figure=fid, one=WORDS["menuAll"], words=cut["callout"])
        if self.data and self.has["tests"] and not self.big:
            out["see"] = line("see", name=self.data[0])
        if self.put and self.has["tests"]:
            out["put"] = line("put", name=self.put[0], values=self.put[1])
        if f.get("runs"):
            out["run"] = line("run", solution=f["runs"][0]["solution"], test=f["runs"][0]["test"])
            out["step"] = line("step")
        if self.has["tests"]:
            if other_test:
                out["try"] = line("tryTest", test=other_test)
        elif f["assumptions"]:
            a = f["assumptions"][0]
            vals = cue_values(a.get("value"))
            if vals is not None and NUMBER.fullmatch(vals):
                out["try"] = line("try", name=a["id"], values=vals)
        out["draw"] = line("draw", words=WORDS["words"]["draw"], figure=drawn)
        out["note"] = line("note", words=cut["note"])
        if self.pictures:
            out["picture"] = line("picture", name=self.pictures[0])
        out["clear"] = line("clear", figure=some) if some else line("clearAll")
        for verb in self.verbs:
            if verb in out and fits(out[verb]):
                self.lines[verb] = out[verb]
            else:
                self.skipped[verb] = why_none(verb, out.get(verb))
        self.families = [t for t in self._families() if fits(t)]
        self.owned = [t for t in self._own_line() if fits(t)]
        self.more = self.families + self.owned

    def _families(self):
        """build.worked: for each form of formats/cues.json views but the input's own, the first view of the question's views that
        draws the first example's input so, as a see with a point at an address of that form."""
        f = self.f
        if not (self.rights["views"] and "see" in self.verbs and "point" in self.verbs and self.has["tests"] and self.data):
            return []
        name, fid = self.data[0], self.data[1]
        value = self.value_of(name)
        if value is None or not fid:
            return []
        own = self.form_of(name)
        if own not in ("row", "grid") or cells(value) is None or cells(value) > room_cells(self.room):
            return []
        out, done = [], {own, "card"}
        for view in next((p.get("views") or [] for p in f["params"] if p["name"] == name), []):
            spec = CUES["views"].get(view)
            if not spec or spec["form"] in done:
                continue
            at = family_address(view, value, fid)
            if at is None:
                continue
            done.add(spec["form"])
            out.append(WORDS["join"]["cues"].join((line("seeAs", name=name, view=view), line("point", figure=fid, one=at))))
        return out

    def _own_line(self):
        """build.worked: two lists of the learner's own names in one figure, from the first example's list, and a pointer at a
        place of the second; in a room that takes views, when put is a verb and that value is a list."""
        if not (self.rights["views"] and "put" in self.verbs and "pointer" in self.verbs and self.put):
            return []
        value, names = self.value_of(self.put[0]), self.own_names()
        if not flat(value) or len(value) < 2 or len(names) < 2:
            return []
        a, b = names[0], names[1]
        cue = line("putTwo", name=a, other=b, values=self.put[1])
        at = f"{b}.1"
        return [WORDS["join"]["cues"].join((cue, line("pointer", figure=a, one=at, words=WORDS["words"]["pointer"][:limits_of("words")[1]])))]

    # -- the sheet

    def text(self):
        room, j = self.room, WORDS["join"]
        has = [k for k in HAS if self.has[k]]
        out = [say("head"), say("room", room=room, about=CUES["rights"]["rooms"][room]),
               say("has", has=j["words"].join(CUES["rights"]["has"][k] for k in has) if has else say("hasNothing"))]
        if not self.verbs:
            out.append(say("noVerbs", nothing=CUES["rights"]["nothing"]))
            return j["lines"].join(out) + j["lines"]
        most = CUES["tag"]["most"]["interview" if room == "interview" else "lesson"]
        lo, hi = limits_of("words")
        rlo, rhi = limits_of("request")
        out.append(say("limits", most=most, longest=LONGEST, least=lo, words=hi,
                       request=say("request", least=rlo, most=rhi) if "draw" in self.verbs else "",
                       marks="".join(say("markWords", verb=verb, count=n) for verb, n in self._word_limits(hi)),
                       targets="".join(say("targets", verb=verb, count=n) for verb, n in self._target_limits())))
        out.append(say("verbs", verbs=j["list"].join(self.verbs)))
        if self.when == "asked":
            out.append(SHEET["asked"])
        out.append("")
        out += self._grammar()
        out.append("")
        out.append(say("names"))
        out += [say("name", line=n) for n in self._names()]
        out.append("")
        out.append(say("worked", views=say("workedViews") if self.families else "", own=say("workedOwn") if self.owned else ""))
        for verb in self.verbs:
            if verb in self.lines:
                out.append(tag(self.lines[verb]))
        out += [tag(t) for t in self.more]
        none = [v for v in self.verbs if v not in self.lines]
        if none:
            out.append(say("noLine", verbs=j["list"].join(none)))
        return j["lines"].join(out) + j["lines"]

    def _grammar(self):
        """The GRAMMAR section (sheet.json build.grammar): each verb's form and teach, then the rules its forms need."""
        j, v = WORDS["join"], set(self.verbs)
        forms = [verb_form(verb, self.flags) for verb in self.verbs]
        rows = [say("form", form=fm, teach=parts(CUES["verbs"][verb]["teach"], self.flags)) if CUES["verbs"][verb].get("teach") else say("formBare", form=fm)
                for verb, fm in zip(self.verbs, forms)]
        rules = []
        if any("VALS" in fm for fm in forms):
            kept = RULES["identity"]["kept"]
            rules.append(say("values", kept=j["or"].join([j["list"].join(kept[:-1]), kept[-1]]) if len(kept) > 1 else kept[0]))
        if any("W" in re.findall(r"\b[A-Z]+\b", fm) for fm in forms):
            rules.append(say("addresses", self.flags))
        typed = [x for x in self.verbs if x in CUES["tag"]["typed"]]
        if typed:
            rules.append(say("numbers", verbs=spoken(typed)) + say("numbersWorked" if "worked" in self.flags else "numbersHeld"))   # build.numbers
        lesson = self.room != "interview"
        if lesson and "note" in v:
            rules.append(say("echo"))
        if "column" in self.flags and "note" in v:
            rules.append(say("column"))
        if "map" in self.flags and "show" in v:
            rules.append(say("map"))
        marking = [x for x in self.verbs if x in RULES["marks"]]
        if lesson and (marking or "note" in v):
            rules.append(say("ageing", replies=RULES["marks"]["ages"]))
        made = say("replaceMade", self.flags) if v & {"see", "put"} else ""
        notes = [x for x in ("note", "picture") if x in v]
        notes = say("replaceNotes", verbs=j["either"].join(notes)) if notes else ""
        marks = say("replaceMarks") if marking else ""
        if made or notes or marks:
            rules.append(say("replacing", made=made, notes=notes, marks=marks))
        metas = metas_of(forms + rules)
        head = say("grammar", metas=j["list"].join(say("meta", meta=m, means=WORDS["means"][m]) for m in metas))
        return [head] + rows + rules

    def _word_limits(self, most):
        """Each verb of the session whose mark holds fewer characters of words than the words token: formats/figure.json marks."""
        for verb in self.verbs:
            n = (ff.RULES["marks"].get(verb) or {}).get("text")
            if verb in CUES["tag"]["typed"] and isinstance(n, int) and n < most:
                yield verb, n

    def _target_limits(self):
        for verb in self.verbs:
            m = re.search(r"\{0,(\d+)\}", CUES["verbs"][verb]["pattern"])
            if m:
                yield verb, int(m.group(1)) + 1

    def _runs_listed(self, runs):
        """build.runs: every run, ranked so the list holds for any question (each solution's first run, then each wrong idea's,
        then the rest, each group in the facts' order), as long as the line's runs fit runsBudget; then runsLeft."""
        firsts, wrong, rest, seen = [], [], [], set()
        for r in runs:
            if r.get("wrong"):
                wrong.append(r)
            elif r["solution"] in seen:
                rest.append(r)
            else:
                seen.add(r["solution"])
                firsts.append(r)
        out, j = [], WORDS["join"]["items"]
        for k, r in enumerate(firsts + wrong + rest):
            text = self._run_words(r)
            if out and len(j.join(out + [text])) > WORDS["runsBudget"]:
                out.append(say("runsLeft", count=len(runs) - k))
                break
            out.append(text)
        return out

    @staticmethod
    def _run_words(r):
        """One run of the facts, in sheet.json's words: what it is walked on, how many steps, what a step is, the figures."""
        by = say("byLoop") if r["by"] != "call" else say("byCall", fn=r["fn"]) if "fn" in r else say("byOperation")
        return say("runWrong" if r.get("wrong") else "run", solution=r["solution"], test=r["test"], steps=r["steps"], by=by,
                   shows=WORDS["join"]["list"].join(r["shows"]))

    def _names(self):
        f, v, j = self.f, set(self.verbs), WORDS["join"]
        tests = self.has["tests"]
        passed = [p for p in f["params"] if p["passed"]]
        out = []
        if f["figures"] and v & {"show", "add"}:
            out.append(say("menu"))
            for x in f["figures"]:
                labels, adds = dict(x.get("labels") or []), dict(x.get("adds") or [])
                bits = []
                if x["parts"]:
                    bits.append(say("menuParts", parts=j["list"].join(say("menuPart", id=p, words=labels[p]) if p in labels else p for p in x["parts"])))
                else:
                    ways = []
                    if x.get("cells"):
                        ways.append(say("menuCells", last=x["cells"] - 1) if x["cells"] > 1 else say("menuCell"))
                    if x.get("quotes"):
                        ways.append(say("menuQuotes", words=j["list"].join(say("menuQuote", words=q) for q in x["quotes"])))
                    ways.append(say("menuAll"))
                    bits.append(say("menuReach", ways=j["or"].join([j["list"].join(ways[:-1]), ways[-1]]) if len(ways) > 1 else ways[0]))
                if x.get("points"):
                    bits.append(say("menuPoints", points=j["list"].join(point_series(s, ws) for s, ws in x["points"])))
                if x["groups"]:
                    roles = {g: (r, w) for g, r, w in x.get("roles") or []}
                    def group(g):
                        if g not in roles:
                            return g
                        r, w = roles[g]
                        return say("menuRole", group=g, role=r) if w is None else say("menuRoleLabel", group=g, role=r, label=w)
                    bits.append(say("menuGroups", groups=j["list"].join(say("menuAdds", group=group(g), parts=j["list"].join(adds[g])) if g in adds else group(g) for g in x["groups"])))
                out.append(say("menuFigure", id=x["id"], caption=say("menuCaption", caption=x["caption"]) if x.get("caption") else "",
                               bits=say("menuBits", bits=j["items"].join(bits)) if bits else ""))
            if any(x.get("roles") for x in f["figures"]):
                out.append(say("roles" if self.room in TAKES["answers"] else "rolesHeld"))
        elif v & {"show", "add"}:
            out.append(say("noMenu"))
        if v & {"see", "put", "try"} and tests:
            if f["params"]:
                out.append(say("params", verbs=spoken([x for x in ("see", "put", "try") if x in v]),
                               params=j["list"].join(say("param", name=p["name"], type=p["type"], drawn=p["drawn"]) for p in passed)))
                hidden = [p["name"] for p in f["params"] if not p["passed"]]
                if hidden:
                    out.append(say("notPassed", names=j["list"].join(hidden)))
            if f["tables"]:
                out.append(say("tables", tables=j["items"].join(say("table", name=t["name"], columns=j["list"].join(t["columns"])) for t in f["tables"])))
            if f["class"]:
                k = f["class"]
                typed = lambda ps: j["list"].join(say("typed", name=p["name"], type=p["type"]) for p in ps)   # noqa: E731
                methods = j["list"].join(say("method", name=m["name"], params=typed(m["params"]),
                                             returns=say("returns", returns=m["returns"]) if m["returns"] is not None else "") for m in k["methods"])
                out.append(say("class", name=k["name"], constructor=typed(k["constructor"]), methods=methods))
            if f["params"] or f["tables"]:
                made = [(p["name"], p["figure"]) for p in passed] + [(t["name"], t["figure"]) for t in f["tables"]]
                out.append(say("named", pairs=j["list"].join(say("makes", name=n, figure=fig) for n, fig in made if fig)))
        if "run" in v and f.get("runs"):
            out.append(say("runs", runs=j["items"].join(self._runs_listed(f["runs"]))))
        if v & {"run", "try"} and tests:
            out.append(say("tests", verbs=spoken([x for x in ("run", "try") if x in v]), tests=j["list"].join(f["tests"])))
        if self.has["estimates"] and v & {"try"}:
            out.append(say("assumptions", assumptions=j["list"].join(
                say("assumption", id=a["id"], label=a["label"] or a["id"], unit=say("unit", unit=a["unit"]) if a["unit"] else "") for a in f["assumptions"])))
            if f["formulas"]:
                out.append(say("formulas", formulas=j["list"].join(say("formula", id=x["id"], label=x["label"] or x["id"]) for x in f["formulas"])))
        if f["stages"] and v & {"show", "add"}:
            out.append(say("stages", stages=j["list"].join(say("stage", id=s, title=t) if t else s for s, t in f["stages"])))
        if self.rights["views"] and v & {"see", "put"} and tests:
            # build.names: each passed input's own views (facts params' views), then the views drawn from a run when run is a verb.
            each = [say("viewsOf", name=p["name"], views=j["words"].join(p["views"])) for p in passed if p.get("views")]
            ran = [w for w in f["views"]["run"] if w not in f["views"]["norun"]] if "run" in v else []
            if ran:
                each.append(say("viewsRun", views=j["words"].join(ran)))
            if each:
                out.append(say("views", views=j["items"].join(each)))
        if "put" in v:
            out.append(say("own", what=say("ownLesson" if self.rights["views"] else "ownInterview")))
            if self.rights["views"]:
                # build.names: a view a put can take with no input behind it reads a type, or reads values by their look (no alias,
                # no card); then the teach words of those views that have them.
                own = [w for w, x in CUES["views"].items() if isinstance(x, dict) and ("type" in x or ("alias" not in x and x["form"] != "card"))]
                out.append(say("ownViews", views=j["words"].join(own)))
                taught = [say("viewTeach", view=w, teach=CUES["views"][w]["teach"]) for w in own if CUES["views"][w].get("teach")]
                if taught:
                    out.append(say("viewsTeach", views=j["items"].join(taught)))
        if v & {"highlight"}:
            out.append(say("tones", tones=j["words"].join(re.findall(r"[a-z]+", ff.TOKENS["tone"]))))
        if "picture" in v and self.pictures:
            out.append(say("pictures", pictures=j["list"].join(self.pictures)))
        if "note" in v and v & {"pointer", "highlight", "bracket", "cross", "arrow", "callout"}:
            out.append(say("reach"))
        return out


def reads_as(want, have):
    """Whether a value of one shape can be read as another: a list as a list, a list of lists as a grid, an object as its class."""
    if want["k"] == "any":
        return True
    if want["k"] != have["k"]:
        return False
    if want["k"] == "list":
        return reads_as(ff.inner(want, want["of"]), ff.inner(have, have["of"]))
    return want["k"] != "object" or want["class"] == have["class"]


def views_for(types, has_run):
    """The views of formats/cues.json that one of these types can be read as. A view that names no type reads none: it is
    listed, unless its builder reads a run and no run can be walked here. So a sheet never offers a view its question's own
    data can't take, and no view is listed or left out by name."""
    shapes = [ff.shape_of(t) for t in types]
    out = []
    for word, view in CUES["views"].items():
        if word == "about":
            continue
        if "type" in view:
            name = view["type"] if view["type"] in ff.TYPES["types"] else view["type"] + "<any>"   # any: a type with no row, so a value of any kind
            if any(reads_as(ff.shape_of(name), have) for have in shapes):
                out.append(word)
        elif "alias" not in view and view.get("form") != "card":
            # A view with no type reads a value by its look (cues.json views.about), so it is listed where a value of these types is
            # drawn in its form: a row view for a list or a text, never for an object a card shows.
            if any((drawing(t).get("draw") or {}).get("form") == view.get("form") for t in types):
                out.append(word)
        elif has_run or "{{run." not in json.dumps(RULES["aliases"].get(view.get("alias"), {})):
            out.append(word)
    return out


def room_cells(room):
    """The most cells a list may draw in a room: formats/figure.json limits strip-cells."""
    return next(x[room if room in x else "lesson"] for x in RULES["limits"]["list"] if x["id"] == "strip-cells")


RUN_VIEWS = {w for w, v in CUES["views"].items() if isinstance(v, dict) and "alias" in v and "{{run." in json.dumps(RULES["aliases"].get(v["alias"], {}))}


def drawn_views(f, name, views):
    """The views of views_for that draw an input's first example value, as the reference makes the figure a see of it with that
    view (figure_reading.made: refused, or drawing nothing of the value, formats/cues.json reading.drawn); the engine's own made()
    keeps the same rules, and the conformance cases hold the two together. A view drawn from a run draws no input and is left
    out. So a sheet never offers a view an input can't take."""
    import figure_reading as fr
    ex = f.get("example") or {}
    if not (isinstance(ex.get("args"), dict) and name in ex["args"]):
        return []
    session = {"room": "lesson", "facts": f}
    return [w for w in views if w not in RUN_VIEWS
            and "refuse" not in fr.made({"verb": "see", "text": f"see {name} as {w}", "args": {"name": name, "view": w}}, session)]


def why_none(verb, line):
    if line is not None:
        return "too-long"
    return {
        "show": "no-menu", "add": "no-menu",
        "see": "no-data", "put": "no-value", "run": "no-solution", "step": "no-run",
        "try": "no-value", "picture": "no-picture",
    }.get(verb, "no-figure")


def how_drawn(type_name):
    row = drawing(type_name)
    draw = row.get("draw")
    if not draw:
        return say("neverDrawn")
    return say("drawn", drawing=WORDS["join"]["words"].join(x for x in (draw.get("style"), draw["form"]) if x))


def load_library():
    """The picture library's names, written as a cue names them: words joined by -."""
    try:
        pics = json.loads(PICTURES.read_text(encoding="utf-8"))["pictures"]
    except (OSError, ValueError, KeyError):
        return []
    return [(slug(p["name"]), [p["name"]] + list(p.get("aliases") or [])) for p in pics if slug(p.get("name", ""))]


def pictures_named(statement, library, most):
    """Library pictures whose name the statement uses as words, in the order the statement first uses them. Aliases are
    left out: they are loose (a goal, a fit, a grid), and a picture matched by one says little about the question."""
    text = " " + re.sub(r"[^a-z0-9]+", " ", statement.lower()) + " "
    found = []
    for name, words in library:
        if name in PICTURE_STOP_WORDS:
            continue
        at = [text.find(" " + re.sub(r"[^a-z0-9]+", " ", w.lower()).strip() + " ") for w in words[:1]]
        at = [a for a in at if a >= 0]
        if at:
            found.append((min(at), name))
    return [n for _, n in sorted(found)[:most]]


# ---------------------------------------------------------------- the drawer's sheet and its shape, from the schema

def facts_for(q, library=None):
    """A question's facts, or the facts themselves: what the drawer's sheet and prompt are rendered from."""
    return facts_of(q, library) if isinstance(q, Question) else q


def context_of_facts(facts):
    """What the format's check needs to know of a question (figure_format.problems' context), from its facts: the same as
    Question.context, so the app, which has only the facts, renders the same drawer's prompt."""
    has = facts["has"]
    return {"tests": {t: {} for t in facts.get("tests") or []} if has["tests"] else {},
            "estimates": [e["id"] for e in (facts.get("assumptions") or []) + (facts.get("formulas") or [])],
            "figures": [f["id"] for f in facts.get("figures") or []], "stages": [s_[0] for s_ in facts.get("stages") or []],
            "solutions": list(facts.get("solutions") or [])}


def drawer_sheet(q, room, library=None):
    """The drawer's session sheet, from the question's facts alone (formats/board.schema.json facts), so the app renders it
    byte for byte (mac/Sources/OpenGrindCore/Board/DrawerPrompt.swift)."""
    facts = facts_for(q, library)
    rights = ff.rights(room, facts["has"])
    out = ["SESSION SHEET. Made by code for this question and this room."]
    out.append(f"Room: {room}. {CUES['rights']['rooms'][room]}")
    if "draw" not in rights["verbs"]:
        out.append("The drawer is never asked in this room.")
        return "\n".join(out) + "\n"
    channel = rights["values"]
    out.append("Values: " + RULES["numbers"]["channels"][channel])
    estimates = (facts.get("assumptions") or []) + (facts.get("formulas") or [])
    if facts["has"]["estimates"] and estimates:
        out.append("Estimates you may bind, each as one placeholder: " + ", ".join(
            "{{" + e["id"] + "}}" + f" ({e.get('label') or e['id']})" for e in estimates) + ".")
    else:
        out.append("Estimates you may bind: none.")
    nets = [f for f in facts.get("figures") or [] if f.get("nodes")]
    if nets:
        out.append("Figures of this question, for of: a node or an actor with of and an id takes that node's words. "
                   + "; ".join(f"{f['id']} has {' '.join(f['nodes'])}" for f in nets) + ".")
    else:
        out.append("Figures of this question, for of: none.")
    lib = facts.get("pictures") or []
    out.append("Pictures from the library that this question's own text names, for a picture item, a node or a sketch's pic: "
               + (" ".join(lib) if lib else "none") + ". Any other box is drawn plain.")
    return "\n".join(out) + "\n"


DEFS = SCHEMA["$defs"]
DRAWN = DEFS["drawn"]
FORM_WORDS = DRAWN["properties"]["form"]["enum"]
NAMED_TEXTS = [n for n, d in DEFS.items() if d.get("type") == "string"]   # a text with a name of its own: an id, a word, a placeholder
DRAWER_TOKENS = 2500      # budget: what the whole drawer instruction may cost, never what fits a question
CHARACTERS_PER_TOKEN = 4  # how this bench counts tokens without a tokenizer: the drawer's old shape was 17,000 characters and 4,200 tokens
SEARCH_DEPTH = 3          # how many fields a minimal instance may add to what the schema requires before the search gives up


def _ref(node):
    return node["$ref"].rsplit("/", 1)[-1] if isinstance(node, dict) and "$ref" in node else None


def meta(name):
    """A schema name as a meta-name in capitals: treeNode is TREE_NODE."""
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])", "_", name).upper()


def _kind(node, used):
    """What one value is, in meta-names and closed words only: never a value anyone could copy."""
    ref = _ref(node)
    if ref:
        used.append(ref)
        return meta(ref)
    if "enum" in node:
        return "|".join(map(str, node["enum"]))
    t = node.get("type")
    if t == "array":
        return f"[{_kind(node['items'], used)}]"
    if t == "object" and "properties" in node:
        return _object(node, used)
    if t == "object":
        # A map by name (a group's given): its keys' kind, then the values a given holds.
        return "{" + _kind(node.get("propertyNames", {"type": "string"}), used) + ": " + MAP_VALUE + "}"
    if t == ["string", "null"]:
        return "TEXT|null"
    if t == "string":
        return "TEXT" + (f" matching {node['pattern']}" if "pattern" in node else "")
    return {"integer": "WHOLE", "number": "NUMBER", "boolean": "true|false"}[t]


MAP_VALUE = "NUMBER|TEXT|[NUMBER]|[TEXT]"


def _object(node, used, body=None, hidden=()):
    """An object's fields: a key with ? may be left out. body folds the fields named by a closed list into one key; hidden fields
    are left out."""
    req, parts, folded = node.get("required", []), [], False
    for key, sub in node["properties"].items():
        if key in hidden or sub.get("drawer") is False:   # drawer false: a field only a writer's figure sets
            continue
        if body and key in body:
            if not folded:
                parts.append("FORM: BODY")
                folded = True
            continue
        parts.append(f"{key}{'' if key in req else '?'}: {_kind(sub, used)}")
    return "{" + ", ".join(parts) + "}"


def outline_text(hidden=()):
    """The drawer's outline of its answer, made from formats/figure.schema.json's drawn: the reply's top-level shape, the forms as
    the only values form takes, and every object it reaches with its fields, their kinds and their closed words. Values are
    meta-names in capitals and closed words; no value is content. hidden: fields of the reply this session refuses a drawer
    outright (refused_fields), left out with all that only they reach."""
    used, done = [], set()
    lines = ["OUTLINE of the reply, made by code from the schema. A key with ? may be left out, every other key must be "
             "there, and no other key is taken. A|B is one of them, [X] a list of X, and a word in small letters is written as it stands.",
             "REPLY: " + _object(DRAWN, used, body=FORM_WORDS, hidden=hidden).replace("form: " + "|".join(FORM_WORDS), "form: FORM"),
             "FORM: " + "|".join(FORM_WORDS) + ". No other word is a form. The reply holds one body, under the form's word as its key: "
             "the outline below in capitals, ROW for row and so on."]
    body_names = [_ref(DRAWN["properties"][w]) for w in FORM_WORDS]
    queue = body_names + used
    while queue:
        name = queue.pop(0)
        if name in done or name in NAMED_TEXTS:
            continue
        done.add(name)
        mine = []
        node = DEFS[name]
        # Where the reply may give no values, a group may change none either (its given).
        lines.append(f"{meta(name)}: " + (_object(node, mine, hidden=set(hidden) & {"given"}) if node.get("type") == "object" else _kind(node, mine)))
        queue += [m for m in mine if m not in done]
    reached = {r for r in re.findall(r"\b[A-Z][A-Z_]+\b", "\n".join(lines))}
    for name in NAMED_TEXTS:
        if meta(name) in reached:
            lines.append(f"{meta(name)}: {UNSEEN_FILE.sub('', first_sentence(DEFS[name].get('description', 'A text.')))}")
    plain = {"TEXT": "words", "WHOLE": "a whole number", "NUMBER": "a number"}
    lines.append(" ".join(f"{k}: {v}." for k, v in plain.items() if k == "TEXT" or re.search(rf"\b{k}\b", "\n".join(lines))))
    return "\n".join(lines) + "\n"


# A minimal instance: the least a form's figure holds and passes the format's own drawer check, every value a meta-token.

def _token(key, node):
    """The meta-token a value holds: a text holds its field's own name, a named text the name of its kind, a closed list its first word."""
    ref = _ref(node)
    if ref in NAMED_TEXTS:
        return "{{" + ref + "}}" if ref == "bound" else ref
    if "enum" in node:
        return node["enum"][0]
    t = node.get("type")
    if t == "boolean":
        return True
    if t == "integer":
        return node.get("minimum", 0)
    if t == "number":
        return node.get("minimum", 0)
    return key


def _build(key, node, path, chosen, fixed):
    """One value of a minimal instance: what the schema requires, and the optional fields chosen by path."""
    if path in fixed:
        return fixed[path]
    ref = _ref(node)
    if ref and ref not in NAMED_TEXTS:
        return _build(key, DEFS[ref], path, chosen, fixed)
    t = node.get("type")
    if t == "array":
        count = max(node.get("minItems", 0), 1 if path + (0,) in chosen else 0)
        return [_build(key, node["items"], path + (i,), chosen, fixed) for i in range(count)]
    if t == "object" and "properties" in node:
        req = node.get("required", [])
        return {k: _build(k, sub, path + (k,), chosen, fixed) for k, sub in node["properties"].items() if k in req or path + (k,) in chosen}
    return _token(key, node)


def _options(value, node, path):
    """The optional fields an instance could add, in the schema's order: each object it holds, and each field that object leaves out."""
    ref = _ref(node)
    if ref and ref not in NAMED_TEXTS:
        node = DEFS[ref]
    if isinstance(value, dict) and "properties" in node:
        for k, sub in node["properties"].items():
            if k not in value:
                yield path + (k,)
        for k, sub in node["properties"].items():
            if k in value:
                yield from _options(value[k], sub, path + (k,))
    elif isinstance(value, list) and "items" in node:
        for i, item in enumerate(value):
            yield from _options(item, node["items"], path + (i,))
    if isinstance(value, list) and "items" in node and not value:
        yield path + (0,)   # an empty list may need one item


def _instance(form, chosen):
    """A form's figure with the chosen optional fields. A placeholder binds the first name the reply gives, when it gives one;
    otherwise it names its own kind."""
    fig = _build(None, DRAWN, (), chosen | {(form,)}, {("form",): form})
    if fig.get("given"):
        bound = "{{given." + fig["given"][0]["name"] + "}}"
        fig = json.loads(json.dumps(fig).replace(json.dumps(_token(None, {"$ref": "#/$defs/bound"})), json.dumps(bound)))
    return fig


def minimal_instance(form, room="lesson", context=None):
    """The smallest figure of a form that the format's own drawer check passes, found by trying the schema's optional fields in its
    order: first none, then one, then two, up to SEARCH_DEPTH. Every value is a meta-token. None when no figure of the form passes.
    context is the question's (Question.context), or None for none at hand."""
    frontier = [frozenset()]
    seen = set(frontier)
    for _ in range(SEARCH_DEPTH + 1):
        nxt = []
        for chosen in frontier:
            fig = _instance(form, chosen)
            if not ff.drawn_problems(fig, context, room):
                return fig
            for path in _options(fig, DRAWN, ()):
                more = chosen | {path}
                if path[0] in FORM_WORDS and path[0] != form or path[0] == "refuse" or more in seen:
                    continue   # a second body, or a refusal, is never a figure: the check refuses both whatever they hold
                seen.add(more)
                nxt.append(more)
        frontier = nxt
    return None


_FOUND = {}


def allowed_instances(room, context):
    """The minimal reply of each form that this room and this question allow, in the order of the forms. The search runs once for
    each room and each set of what a question has; each reply found is then checked again on the question's own names."""
    has = ff.has_of(context)
    out = []
    for form in FORM_WORDS:
        key = (form, room, json.dumps(has, sort_keys=True))
        if key not in _FOUND:
            _FOUND[key] = minimal_instance(form, room, context)
        fig = _FOUND[key]
        if fig is not None and not ff.drawn_problems(fig, context, room):
            out.append(fig)
    return out


UNSEEN_FILE = re.compile(r"\s+in (?:formats/)?[a-z-]+\.json\b")   # a description's pointer to a file the drawer never sees


def refused_fields(room, context):
    """The reply's own optional fields that this room and question refuse a drawer outright: added to a minimal reply that passes,
    each brings a no-right. A field refused only for its content (an unbound name, a mark with no text) is kept."""
    allowed = allowed_instances(room, context)
    if not allowed:
        return frozenset()
    out = set()
    for key, node in DRAWN["properties"].items():
        if key in DRAWN.get("required", []) or key in FORM_WORDS or key in allowed[0]:
            continue
        fig = dict(allowed[0], **{key: _build(key, node, (key,), frozenset(), {})})
        found = ff.drawn_problems(fig, context, room)
        if any(code == "no-right" for code, _, _ in found):
            out.add(key)
    return frozenset(out)


def first_sentence(text):
    return re.split(r"(?<=\.) ", text, maxsplit=1)[0]


ELSEWHERE_ONLY = re.compile(r"In an? [^:]+ only:")   # an address target figure.json keeps for a stored figure or a cue, never a drawer's


def rules_text():
    """What the outline can't say, from formats/figure.json: what each mark takes, how an address names a part, and the sketch's
    grammar. The room's limits are left to the check: a figure past one is refused with a hint, and the drawer tries again."""
    lines = []
    marks = RULES["marks"]
    lines.append("MARKS: " + "; ".join(
        f"{k} takes {v['targets']} target{'s' if v['targets'] > 1 else ''}" + (" and a to" if v.get("to") else "")
        + (f", text ≤{v['text']}" + (" and required" if v.get("needsText") else "") if v.get("text") else ", no text")
        for k, v in marks.items() if isinstance(v, dict) and "targets" in v) + ".")
    lines.append("ADDRESS GRAMMAR: " + first_sentence(RULES["address"]["about"].split(". ", 1)[1]) + " "
                 + " ".join(f"{name}: {min(first_sentence(text), text.split(': ', 1)[0], key=len).rstrip('.')}."
                            for name, text in RULES["address"]["targets"].items() if not ELSEWHERE_ONLY.match(text)))
    sketch = RULES["sketch"]
    lines.append(f"SKETCH: the canvas is {sketch['canvas']} Shapes: {sketch['reads']}")
    return "\n".join(lines) + "\n"


def shape_text(shown=(), hidden=()):
    """The drawer's SHAPE section: the outline, the format's rules, and the minimal replies shown."""
    out = outline_text(hidden) + rules_text()
    if shown:
        out += ("MINIMAL REPLIES, made by code, that the check passes here. Each value is a meta-token, the name of its field or "
                "kind: put yours in its place.\n" + "".join(json.dumps(fig, separators=(",", ":")) + "\n" for fig in shown))
    return out


# ---------------------------------------------------------------- prompts

def fill(template, slots):
    def put(m):
        if m.group(1) not in slots:
            raise KeyError(f"no value for the slot {{{m.group(1)}}}")
        return slots[m.group(1)]
    return SLOT.sub(put, template)


def voice_prompt(q, room, library=None):
    return fill((PROMPTS / "voice.txt").read_text(encoding="utf-8"), {"sheet": Session(q, room, library=library).text()})


APP_SLOT = re.compile(r"\{\{([A-Z][A-Z0-9_]*)\}\}")   # a slot as the app's PromptLibrary fills it


def fill_app(template, slots):
    """A template of the app's (mac/Sources/OpenGrindCore/Resources/Prompts) filled as PromptLibrary.render fills it: each
    {{UPPER}} slot in one pass, a missing one an error, and no text of a value read again."""
    missing = [k for k in APP_SLOT.findall(template) if k not in slots]
    if missing:
        raise KeyError(f"no value for the slots {missing}")
    return APP_SLOT.sub(lambda m: slots[m.group(1)], template)


def drawer_prompt(q, room, request="{request}", said="{said}", library=None):
    """The app's drawer template (Resources/Prompts/drawer.md) with the sheet, the outline, the format's rules and as many minimal
    replies as the budget leaves room for, in the order of the forms. The first is always shown: it is the only real syntax the
    drawer sees, so a long sheet costs the budget, never the one reply. q is a Question or its facts."""
    facts = facts_for(q, library)
    template = DRAWER_TEMPLATE.read_text(encoding="utf-8")
    slots = {"SHEET": drawer_sheet(facts, room), "REQUEST": request, "SAID": said}
    context = context_of_facts(facts)
    hidden, shown = refused_fields(room, context), []
    for fig in allowed_instances(room, context):
        if shown and len(fill_app(template, slots | {"SHAPE": shape_text(shown + [fig], hidden)})) > DRAWER_TOKENS * CHARACTERS_PER_TOKEN:
            break
        shown.append(fig)
    return fill_app(template, slots | {"SHAPE": shape_text(shown, hidden)})


CHANNEL_CONTEXTS = {   # one question for each way values reach a figure (formats/figure.json numbers.channels), with a name each
    "tests": {"tests": {"first": {}}, "estimates": [], "figures": [], "stages": [], "solutions": ["plain"]},
    "estimates": {"tests": {}, "estimates": ["load"], "figures": [], "stages": [], "solutions": []},
    "neither": {"tests": {}, "estimates": [], "figures": [], "stages": [], "solutions": []},
}
DRAWER_FILE = REPO / "formats" / "drawer.json"
DRAWER_COPY = REPO / "mac/Sources/OpenGrindCore/Resources/Formats/drawer.json"


def drawer_replies():
    """formats/drawer.json: for each room and each way values reach a figure, the minimal replies the search finds and the reply's
    fields refused outright. The app reads them, since the search's judge is the format's whole check, which only the reference
    holds; the twin test proves the app's prompts equal this file's on every question it is run on."""
    rooms = {}
    for room in ROOMS:
        rooms[room] = {}
        for channel, context in CHANNEL_CONTEXTS.items():
            rooms[room][channel] = {"replies": allowed_instances(room, context), "refused": sorted(refused_fields(room, context))}
    body = {"about": "The drawer's minimal replies, found by mac/tools/board-bench/sheet.py's search over formats/figure.schema.json "
                     "drawn with the format's own drawer check as its judge, for each room and each way values reach a figure (formats/figure.json "
                     "numbers.channels): replies, the smallest figure of each form the check passes there, in the order of the forms, every value a "
                     "meta-token; refused, the reply's own fields the room and question refuse a drawer outright, which the outline leaves out. "
                     "Written by sheet.py conformance and checked by its --check; the app's drawer prompt reads it. Nothing here is a question's.",
            "rooms": rooms}
    return json.dumps(body, indent=1, ensure_ascii=False) + "\n"


# ---------------------------------------------------------------- finding questions

def folders(root=REPO):
    return sorted(p.parent for p in (root / "catalog" / "questions").rglob("question.yaml"))


def find(qid, root=REPO):
    for f in folders(root):
        if f.name == qid:
            return Question(f)
    raise SystemExit(f"no question {qid}")


def dev_picks(root=REPO):
    """The first question of each kind of answer the taxonomy names, in the dev draw's pick order. The sampler chooses;
    nobody here does, and a new kind of answer is covered with no change here."""
    rules = sample.load_rules(sample.RULES)
    result, _ = sample.make(root, rules, "dev")
    first = {}
    for q in result["questions"]:
        first.setdefault(q["answer"], q)
    return list(first.values())


def dev_folders(root=REPO):
    """The dev draw's question folders, in its pick order. Only the draw is made, not its moments."""
    rules = sample.load_rules(sample.RULES)
    population, _ = sample.load_population(root, rules)
    picks, _ = sample.draw(population, rules["dev"]["seed"], rules["dev"]["n"], rules["strata"]["floor_above"])
    return [q.dir for q, _ in picks]


# ---------------------------------------------------------------- the facts as lines, and the sheets for other languages

CONFORMANCE = REPO / "jobs" / "verify" / "conformance" / "sheets"
CLIENT = json.loads((REPO / "formats" / "client.json").read_text(encoding="utf-8"))
VERB_SETS = (("every", VERBS), ("client", CLIENT["verbs"]), ("none", []))   # what a caller may allow
WHENS = ("always", "asked")


def fact_lines(dirs, library=None, runs=True):
    """One {id, facts} for each question folder, as `sheet.py facts` prints them, with the runs its page holds."""
    library = library if library is not None else load_library()
    for d in dirs:
        yield {"id": Question(d).id, "facts": facts(d, library, runs)}


def read_lines(path):
    with open(path, encoding="utf-8") as f:
        return [json.loads(text) for text in f if text.strip()]


def as_json(value):
    return json.dumps(value, ensure_ascii=False, allow_nan=False, separators=(",", ":"))


def conformance_files(root=REPO):
    """jobs/verify/conformance/sheets: for each question of the dev draw, its facts and the sheet for every room, every verb set
    and both whens. A file is named by its place in the draw, never by its question (R21)."""
    library = load_library()
    out = {}
    lines = list(fact_lines(dev_folders(root), library))
    # One more: the first facts of the draw with charts on its menu, since the draw may hold none (sheet.json build.menu points):
    # a series of a few points with words, one of more than menuPointsEach, and one whose points come from a value.
    if lines:
        charts = json.loads(as_json(lines[0]))
        many = [f"step {n}" for n in range(1, WORDS["menuPointsEach"] + 3)]
        charts["facts"]["figures"] = list(charts["facts"].get("figures") or []) + [
            {"id": "load", "parts": ["bars"], "groups": [], "caption": "Two rates", "labels": [], "adds": [],
             "points": [["bars", ["reads a second", "writes a second"]]]},
            {"id": "steps", "parts": ["a", "b"], "groups": [], "caption": None, "labels": [], "adds": [], "points": [["a", many], ["b", []]]},
            # Figures with no part ids (build.menu): cells written out and words to quote; one cell; nothing but all.
            {"id": "queue", "parts": [], "groups": [], "caption": "Who waits", "labels": [], "adds": [], "cells": 4, "quotes": ["first in", "next", "last"]},
            {"id": "one", "parts": [], "groups": [], "caption": None, "labels": [], "adds": [], "cells": 1},
            # Places counted across the strips: a 3 by 3 lettered grid of three strips has places 0..8 and offers nine words.
            {"id": "letters", "parts": [], "groups": [], "caption": "Nine letters", "labels": [], "adds": [], "cells": 9, "quotes": list("ABCDEFGHI")},
            {"id": "card", "parts": [], "groups": [], "caption": "A rule", "labels": [], "adds": []},
            # A figure written in format 1: its title as its caption, and a role on each group, one with no label.
            {"id": "steps-up", "parts": ["ask", "store", "cache"], "groups": ["seen", "start", "faster"], "caption": "Reading a page twice",
             "labels": [], "adds": [["faster", ["cache"]]], "roles": [["seen", "example", "two reads of one page"], ["start", "setup", None], ["faster", "answer", "what the second read skips"]]},
        ]
        charts["facts"]["has"] = {**charts["facts"]["has"], "figures": True}
        lines.append(charts)
        # And one with runs of every kind (sheet.json build.runs): by loop, by call and by the calls the test makes, a wrong idea, and more than runsBudget holds,
        # so the ranking and the cut show.
        walked = json.loads(as_json(lines[0]))
        walked["facts"]["has"] = {**walked["facts"]["has"], "tests": True}
        walked["facts"]["tests"] = walked["facts"]["tests"] or ["example-1", "example-2"]
        walked["facts"]["runs"] = [
            {"solution": "one-pass", "test": "example-1", "steps": 5, "by": "loop", "shows": ["list", "table", "variables"]},
            {"solution": "one-pass", "test": "example-2", "steps": 3, "by": "loop", "shows": ["list", "table", "variables"]},
            {"solution": "recursive", "test": "example-1", "steps": 7, "by": "call", "fn": "visit", "shows": ["root", "variables", "calls"]},
            # A class's run: a step for each call the test makes, so it has no fn (session.byOperation).
            {"solution": "letter-path", "test": "example-1", "steps": 6, "by": "call", "shows": ["root", "calls"]},
            {"solution": "brute-force", "test": "example-1", "steps": 12, "by": "loop", "shows": ["list", "variables"]},
            {"solution": "greedy-slip", "test": "slip-trap", "steps": 4, "by": "loop", "shows": ["list"], "wrong": True},
        ] + [{"solution": "one-pass", "test": f"example-{n}", "steps": n, "by": "loop", "shows": ["list", "table", "variables"]} for n in range(3, 15)]
        lines.append(walked)
        # And one whose page holds no run, which the app records for: run and step stay when the caller says it records (build.verbs).
        bare = json.loads(as_json(lines[0]))
        bare["facts"]["has"] = {**bare["facts"]["has"], "tests": True}
        bare["facts"]["tests"] = bare["facts"]["tests"] or ["example-1", "example-2"]
        bare["facts"].pop("runs", None)
        bare["record"] = True
        lines.append(bare)
    for i, line_ in enumerate(lines, 1):
        out[f"{i:02d}.json"] = sheet_file(i, json.loads(as_json(line_["facts"])), bool(line_.get("record")))
    return out


def sheet_file(i, f, records):
    """The text of sheet file i: facts f (as another language reads them) and the sheet each room renders from them."""
    cases, first = [], {}
    for room in ROOMS:
        for name, verbs in VERB_SETS:
            for when in WHENS:
                for record in (False, True) if records else (False,):
                    text = Session(f, room, verbs, when, record=record).text()
                    case = {"room": room, "set": name, "when": when, **({"record": True} if record else {})}
                    case.update({"as": first[text]} if text in first else {"text": text})
                    first.setdefault(text, len(cases))
                    cases.append(case)
    body = {"id": f"sheet-{i}", "about": SHEET_CASE_ABOUT, "sets": {name: list(verbs) for name, verbs in VERB_SETS}, "facts": f, "cases": cases}
    return json.dumps(body, indent=1, ensure_ascii=False) + "\n"


def stored_conformance_files():
    """The sheet files rendered again from the facts each file on disk holds. The dev draw is made from the whole catalog, so a new
    question can move it; the check renders the facts already written, so only a change to the sheets or their rules shows as drift."""
    out = {}
    for i, p in enumerate(sorted(CONFORMANCE.glob("*.json")), 1):
        body = json.loads(p.read_text(encoding="utf-8"))
        out[f"{i:02d}.json"] = sheet_file(i, body.get("facts"), any(c.get("record") for c in body.get("cases") or []))
    return out


SHEET_CASE_ABOUT = ("One question's facts (formats/board.schema.json facts) and the session sheet each room renders from them, for each set of "
                    "verbs a caller may allow and each when. Written by mac/tools/board-bench/sheet.py conformance from the dev draw; a runner "
                    "renders the facts with room, the verbs its set names in sets, and when, and compares text exactly. A case with record true is rendered "
                    "for a caller that says it records the learner's runs (formats/sheet.json session.build verbs); one without it is not. A case with as, "
                    "in place of text, expects the same text as the case at that index of cases.")


TWIN_REQUEST = "the parts of this problem and how they connect"   # the twin's request and said: any text works, the same on both sides
TWIN_SAID = "none"
DRAWER_ROOMS = tuple(r for r in ROOMS if "draw" in ff.rights(r, None)["verbs"])   # the rooms the drawer serves


def drawer_conformance_files(sheets):
    """jobs/verify/conformance/sheets/drawer: for each sheet file, the drawer's prompt in each room the drawer serves, rendered from
    that file's facts with the twin's request and said."""
    out = {}
    for name, text in sheets.items():
        facts = json.loads(text)["facts"]
        cases = [{"room": room, "text": drawer_prompt(facts, room, TWIN_REQUEST, TWIN_SAID)} for room in DRAWER_ROOMS]
        body = {"about": DRAWER_CASE_ABOUT, "sheet": name, "request": TWIN_REQUEST, "said": TWIN_SAID, "cases": cases}
        out[name] = json.dumps(body, indent=1, ensure_ascii=False) + "\n"
    return out


DRAWER_CASE_ABOUT = ("The drawer's prompt (the app's Resources/Prompts/drawer.md, filled) for the facts of the sheet file sheet names, in each room "
                     "the drawer serves, with this request and said. Written by mac/tools/board-bench/sheet.py conformance; a runner renders the "
                     "same and compares text exactly.")


def conformance(check_only=False, root=REPO):
    """Write the sheets' conformance files, the drawer's prompts beside them and formats/drawer.json with its copy, or with
    check_only report how the files on disk differ from what they render: the check renders the facts the sheet files hold (see
    stored_conformance_files), and only writing draws them again."""
    sheets = stored_conformance_files() if check_only else conformance_files(root)
    if check_only and not sheets:
        return [str(CONFORMANCE.relative_to(REPO)) + " holds no sheet files"]
    replies = drawer_replies()
    want = {CONFORMANCE / n: t for n, t in sheets.items()}
    want |= {CONFORMANCE / "drawer" / n: t for n, t in drawer_conformance_files(sheets).items()}
    want |= {DRAWER_FILE: replies, DRAWER_COPY: replies}
    have = {p: p.read_text(encoding="utf-8") for d in (CONFORMANCE, CONFORMANCE / "drawer") if d.exists() for p in d.glob("*.json")}
    have |= {p: p.read_text(encoding="utf-8") for p in (DRAWER_FILE, DRAWER_COPY) if p.exists()}
    drift = sorted(str(p.relative_to(REPO)) for p in set(want) | set(have) if want.get(p) != have.get(p))
    if not check_only:
        for p in set(have) - set(want):
            p.unlink()
        for p, text in want.items():
            if have.get(p) != text:
                p.parent.mkdir(parents=True, exist_ok=True)
                p.write_text(text, encoding="utf-8")
    return drift


def drawer_twin(swift_lines, facts_by_id):
    """The app's drawer prompts against this file's, each rendered from the same facts and room with the twin's request and said."""
    out = []
    for s_ in swift_lines:
        f = facts_by_id.get(s_["id"])
        if f is None:
            out.append({"id": s_["id"], "room": s_.get("room"), "why": "no facts for this id"})
            continue
        want = drawer_prompt(f, s_["room"], TWIN_REQUEST, TWIN_SAID)
        if want != s_["text"]:
            a, b = want.split("\n"), s_["text"].split("\n")
            at = next((i for i, (x, y) in enumerate(zip(a, b)) if x != y), min(len(a), len(b)))
            out.append({"id": s_["id"], "room": s_["room"], "line": at + 1, "python": a[at] if at < len(a) else None, "swift": b[at] if at < len(b) else None})
    return out


def twin(swift_lines, facts_by_id):
    """Swift's sheets against this file's, each rendered from the same facts with the same room, verbs and when. A line names its
    question by id; verbs null or absent is every verb. Returns the differences, each with the first line where the texts part."""
    out = []
    for s in swift_lines:
        f = facts_by_id.get(s["id"])
        if f is None:
            out.append({"id": s["id"], "room": s.get("room"), "why": "no facts for this id"})
            continue
        want = Session(f, s["room"], s.get("verbs"), s.get("when") or "always", record=bool(s.get("record"))).text()
        if want != s["text"]:
            a, b = want.split("\n"), s["text"].split("\n")
            at = next((i for i, (x, y) in enumerate(zip(a, b)) if x != y), min(len(a), len(b)))
            out.append({"id": s["id"], "room": s["room"], "verbs": s.get("verbs"), "when": s.get("when") or "always", **({"record": True} if s.get("record") else {}), "line": at + 1,
                        "python": a[at] if at < len(a) else None, "swift": b[at] if at < len(b) else None})
    return out


# ---------------------------------------------------------------- the proof by code

WORD = re.compile(r"[A-Z]?[a-z]+|[A-Z]+(?![a-z])|[0-9]+")   # as jobs/check-prompts reads words: camelCase splits
WHOLE = re.compile(r"[A-Za-z]+|[0-9]+")


def words_of(text):
    """The words of a text, with a cue's \\x escapes read back first, so an escaped character never splits a word. A word
    in camelCase counts both whole and in its parts, as jobs/check-prompts reads it."""
    text = re.sub(r"\\x([0-9a-f]{2})", lambda m: chr(int(m.group(1), 16)), text)
    return {w.lower() for w in WORD.findall(text)} | {w.lower() for w in WHOLE.findall(text)}


def own_words(q):
    """Every word of a question's own files: what a sheet may repeat."""
    return words_of(q.own_text())


def fixed_words():
    """The words a sheet holds whatever the question: the texts this file writes, the format's files and the picture
    library. This file's comments and docstrings are not texts it writes, so a word that stands only there is not fixed."""
    tree = ast.parse(Path(__file__).read_text(encoding="utf-8"))
    docs = {id(node.body[0].value) for node in ast.walk(tree)
            if isinstance(node, (ast.Module, ast.ClassDef, ast.FunctionDef)) and node.body and isinstance(node.body[0], ast.Expr)}
    out = set()
    for node in ast.walk(tree):
        if isinstance(node, ast.Constant) and isinstance(node.value, str) and id(node) not in docs:
            out |= words_of(node.value)
    for p in (REPO / "formats").glob("*.json"):
        out |= words_of(p.read_text(encoding="utf-8"))
    if PICTURES.exists():   # the library's words: its names, aliases and nodes, never its drawings
        pics = json.loads(PICTURES.read_text(encoding="utf-8"))["pictures"]
        out |= words_of(json.dumps([{k: p.get(k) for k in ("name", "aliases", "nodes")} for p in pics]))
    return out


def check(root=REPO, out_json=None, lint=True):
    started = time.time()
    library = load_library()
    fixed_set = fixed_words()
    counts = Counter()
    failures = defaultdict(list)
    lines_by_verb = defaultdict(Counter)
    skipped = defaultdict(Counter)
    sizes = defaultdict(list)
    texts = []   # (qid, room, kind, text, own) for the lint
    instances = defaultdict(Counter)   # room: how many minimal replies a drawer prompt shows, of how many the question allows
    for room in ROOMS:   # the shape is the same for every question: none of its words may be any question's
        shape = shape_text(allowed_instances(room, None))
        bad = words_of(shape) - fixed_set
        if bad:
            failures["word from neither the question nor the sheet's fixed text"].append(f"shape {room}: {sorted(bad)[:8]}")
        texts.append(("shape", room, "drawer", shape, set()))
    for qdir in folders(root):
        q = Question(qdir)
        own = own_words(q)
        counts["questions"] += 1
        for room in ROOMS:
            s = Session(facts_of(q, library), room)
            sheet = s.text()
            counts["voice sheets"] += 1
            sizes[("voice", room)].append(len(sheet))
            if not s.verbs:
                counts[f"no verb ({room})"] += 1
            for verb, cue in s.lines.items():
                lines_by_verb[room][verb] += 1
                problems = ff.cue_problems(tag(cue), room, q.has)
                if problems:
                    failures[f"cue refused: {problems[0][0]}"].append(f"{q.id} {room}: {tag(cue)}: {problems[0][2]}")
                if verb not in s.rights["verbs"]:
                    failures["verb not allowed"].append(f"{q.id} {room}: {cue}")
            for verb, why in s.skipped.items():
                skipped[room][f"{verb}: {why}"] += 1
            bad = words_of(sheet) - fixed_set - own
            if bad:
                failures["word from neither the question nor the sheet's fixed text"].append(f"{q.id} {room} voice: {sorted(bad)[:8]}")
            texts.append((q.id, room, "voice", sheet, own))
            if room != "interview":
                d = drawer_sheet(q, room, library)
                counts["drawer sheets"] += 1
                sizes[("drawer", room)].append(len(d))
                prompt = drawer_prompt(q, room, library=library)
                sizes[("drawer prompt", room)].append(len(prompt))
                shown, allowed = prompt.count('\n{"id"'), allowed_instances(room, q.context())
                instances[room][f"{shown} of {len(allowed)}"] += 1
                if not shown:
                    failures["a drawer prompt with no minimal reply"].append(f"{q.id} {room}")
                bad = words_of(d) - fixed_set - own
                if bad:
                    failures["word from neither the question nor the sheet's fixed text"].append(f"{q.id} {room} drawer: {sorted(bad)[:8]}")
                texts.append((q.id, room, "drawer", d, own))
    counts["worked lines"] = sum(sum(c.values()) for c in lines_by_verb.values())
    linted = lint_sheets(root, texts, failures) if lint else None
    result = {
        "seconds": round(time.time() - started, 1),
        "counts": dict(counts),
        "worked_lines_by_room_and_verb": {r: dict(sorted(c.items())) for r, c in lines_by_verb.items()},
        "no_line_by_room_and_reason": {r: dict(sorted(c.items())) for r, c in skipped.items()},
        "sheet_characters": {f"{k} {r}": {"min": min(v), "median": sorted(v)[len(v) // 2], "max": max(v)} for (k, r), v in sizes.items()},
        "minimal_replies_shown": {r: dict(sorted(c.items())) for r, c in instances.items()},
        "lint": linted,
        "failures": {k: {"count": len(v), "first": v[:10]} for k, v in sorted(failures.items())},
    }
    if out_json:
        Path(out_json).write_text(json.dumps(result, indent=1, ensure_ascii=False) + "\n", encoding="utf-8")
    return result


_LINT = {}


def _lint_chunk(chunk):
    """The prompt check's rules on a few sheets, in a worker that shares the parent's catalog."""
    cp, catalog, vocab, root = _LINT["cp"], _LINT["catalog"], _LINT["vocab"], _LINT["root"]
    cp.pieces = lambda _root: [cp.Piece(key, 1, text, False) for key, text in chunk]
    return cp.violations(root, catalog, vocab)


def lint_sheets(root, texts, failures, workers=None):
    """The prompt check on every sheet, as if each were a prompt: a hit is a failure unless every word of it is in
    the sheet's own question. So a sheet that holds another question's name fails, and so does fixed text of the sheet
    that names any question. The catalog is read once; workers are forked so they share it."""
    import multiprocessing
    sys.path.insert(0, str(root / "jobs" / "check-prompts"))
    import check_prompts as cp
    _LINT.update(cp=cp, catalog=cp.Catalog(root), vocab=cp.format_vocabulary(root), root=root)
    own = {f"{qid}|{room}|{kind}": words for qid, room, kind, _, words in texts}
    keyed = [(f"{qid}|{room}|{kind}", text) for qid, room, kind, text, _ in texts]
    chunks = [keyed[i:i + 200] for i in range(0, len(keyed), 200)]
    try:
        pool = multiprocessing.get_context("fork").Pool(workers)
    except ValueError:
        pool = None
    found = [v for part in (pool.imap(_lint_chunk, chunks) if pool else map(_lint_chunk, chunks)) for v in part]
    if pool:
        pool.close()
    by_rule, own_hits, grammar = Counter(), Counter(), Counter()
    for file, line, rule, term, why in found:
        words = words_of(term)
        if words <= own[file]:
            own_hits[rule] += 1
        elif words <= own[file] | _LINT["vocab"] | TAG_WORDS:
            grammar[term] += 1   # a cue's own word beside this question's name, read together as some other name
        else:
            by_rule[rule] += 1
            failures[f"another question's name ({rule})"].append(f"{file.replace('|', ' ')}: {term} ({why})")
    return {"sheets": len(texts), "own_names_flagged": dict(own_hits), "format_word_beside_own_name": dict(grammar), "foreign": dict(by_rule)}


# ---------------------------------------------------------------- commands

def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    for name in ("voice", "drawer", "sheet"):
        p = sub.add_parser(name)
        p.add_argument("question")
        p.add_argument("room", choices=ROOMS)
    p = sub.add_parser("shape")
    p.add_argument("room", nargs="?", default="lesson", choices=ROOMS)
    sub.add_parser("dev")
    p = sub.add_parser("check")
    p.add_argument("--json")
    p.add_argument("--no-lint", action="store_true")
    p = sub.add_parser("facts")
    g = p.add_mutually_exclusive_group(required=True)
    g.add_argument("--dev", action="store_true")
    g.add_argument("--all", action="store_true")
    g.add_argument("ids", nargs="*", default=[])
    p = sub.add_parser("render")
    p.add_argument("--facts", required=True)
    p.add_argument("--room", required=True, choices=ROOMS)
    p.add_argument("--verbs", help="verbs the caller allows, joined by commas; an empty text is none; left out, every verb")
    p.add_argument("--when", default="always", choices=WHENS)
    p.add_argument("--record", action="store_true", help="the caller records the learner's runs, so run and step stay with no run of the page's")
    p = sub.add_parser("twin")
    p.add_argument("--swift", required=True)
    p.add_argument("--facts", help="the facts lines the Swift sheets were rendered from; left out, they are worked out from the catalog")
    p = sub.add_parser("drawer-render")
    p.add_argument("--facts", required=True)
    p.add_argument("--room", required=True, choices=ROOMS)
    p = sub.add_parser("drawer-twin")
    p.add_argument("--swift", required=True)
    p.add_argument("--facts")
    p = sub.add_parser("conformance")
    p.add_argument("--check", action="store_true")
    a = ap.parse_args(argv)
    if a.cmd == "facts":
        if a.dev:
            dirs = dev_folders()
        elif a.all:
            dirs = folders()
        else:
            by_name = {d.name: d for d in folders()}
            missing = [i for i in a.ids if i not in by_name]
            if missing:
                raise SystemExit(f"no question {' '.join(missing)}")
            dirs = [by_name[i] for i in a.ids]
        for row in fact_lines(dirs):
            print(as_json(row))
        return 0
    if a.cmd == "render":
        verbs = None if a.verbs is None else [v for v in a.verbs.split(",") if v]
        for row in read_lines(a.facts):
            s = Session(row["facts"], a.room, verbs, a.when, record=a.record)
            print(as_json({"id": row["id"], "room": a.room, "verbs": verbs, "when": a.when, **({"record": True} if a.record else {}), "text": s.text()}))
        return 0
    if a.cmd == "twin":
        swift = read_lines(a.swift)
        if a.facts:
            known = {row["id"]: row["facts"] for row in read_lines(a.facts)}
        else:
            ids = {row["id"] for row in swift}
            known = {row["id"]: row["facts"] for row in fact_lines(d for d in folders() if d.name in ids)}
        diffs = twin(swift, known)
        for d in diffs:
            print(as_json(d))
        print(f"{len(swift)} sheets, {len(diffs)} differ", file=sys.stderr)
        return 1 if diffs else 0
    if a.cmd == "drawer-render":
        for row in read_lines(a.facts):
            print(as_json({"id": row["id"], "room": a.room, "text": drawer_prompt(row["facts"], a.room, TWIN_REQUEST, TWIN_SAID)}))
        return 0
    if a.cmd == "drawer-twin":
        swift = read_lines(a.swift)
        if a.facts:
            known = {row["id"]: row["facts"] for row in read_lines(a.facts)}
        else:
            ids = {row["id"] for row in swift}
            known = {row["id"]: row["facts"] for row in fact_lines(d for d in folders() if d.name in ids)}
        diffs = drawer_twin(swift, known)
        for d in diffs:
            print(as_json(d))
        print(f"{len(swift)} drawer prompts, {len(diffs)} differ", file=sys.stderr)
        return 1 if diffs else 0
    if a.cmd == "conformance":
        drift = conformance(check_only=a.check)
        if a.check and drift:
            print("these differ from what the facts and the search render: " + " ".join(drift) + ". Run sheet.py conformance.", file=sys.stderr)
            return 1
        return 0
    if a.cmd in ("voice", "drawer", "sheet"):
        q = find(a.question)
        text = {"voice": voice_prompt, "drawer": drawer_prompt, "sheet": lambda q, r: Session(q, r).text()}[a.cmd](q, a.room)
        sys.stdout.write(text)
        return 0
    if a.cmd == "shape":
        sys.stdout.write(shape_text(allowed_instances(a.room, None)))
        return 0
    if a.cmd == "dev":
        for pick in dev_picks():
            print(f"{pick['id']}  ({pick['category']}, answer {pick['answer']}, {pick['why']})")
        return 0
    if a.cmd == "check":
        result = check(out_json=a.json, lint=not a.no_lint)
        print(json.dumps({k: v for k, v in result.items() if k != "failures"}, indent=1, ensure_ascii=False))
        for k, v in result["failures"].items():
            print(f"FAIL {k}: {v['count']}")
            for x in v["first"]:
                print("   ", x)
        return 1 if result["failures"] else 0
    return 2


if __name__ == "__main__":
    sys.exit(main())
