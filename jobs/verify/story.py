"""A design question written as a story: its files read, checked (gate 1) and built for the reader and both apps.

A folder with outline.yaml is one. Its files are outline.yaml, question.yaml, statement.md, numbers.yaml, figures.yaml,
terms.yaml, solution.md, and for the rooms lesson.yaml, interview.yaml and practice.yaml. docs/catalog-format.md says what
each holds and docs/writing-stories.md how to write them; the schemas are catalog/schema/system-design-*.schema.json and the
built shape is formats/story.schema.json.

    is_story(folder)          whether the folder is written this way
    problems(folder, track)   why it would be refused, as sentences; [] when it passes (system_design.py calls it)
    build(folder, question)   (story, chapter, numbers): the built story, today's chapter made from it, and the numbers

A Build question (a folder with build.yaml) is read with its `blueprint`, an lld_story.Blueprint: its growing map is the class
diagram, shown without members beside the page, and its page may hold code of the reference.

The outline owns the step ids: every other file names them, and solution.md's headings follow them.
"""
import copy
import inspect
import json
import re
from pathlib import Path

import jsonschema
import yaml

import question_figures as qf
import story_markdown as md
import written_figures as written
from sd_figures import esc

ROOT = Path(__file__).resolve().parents[2]
SCHEMAS = ROOT / "catalog/schema"
OUTLINE = "outline.yaml"
FILES = {"outline": "outline.yaml", "numbers": "numbers.yaml", "terms": "terms.yaml", "lesson": "lesson.yaml",
         "interview": "interview.yaml", "practice": "practice.yaml"}
SCHEMA_OF = {"outline": "outline", "numbers": "numbers", "terms": "terms", "lesson": "lesson", "interview": "story-interview",
             "practice": "practice"}
NEEDED = ("outline", "terms")          # with figures.yaml and solution.md; numbers.yaml only when a number is shown
ROOMS = ("lesson", "interview", "practice")
OLD = ("chapter.html", "solution.yaml", "dossier.yaml")
MAP = "map"                            # the outline's and solution.md's word for figures.yaml's diagram, a Build question's classes
FINAL = "final"
# The page's fixed sections, in order, around the steps (docs/writing-stories.md, solution.md).
BEFORE = [("question", "The question"), ("scope", "What we're building"), ("numbers", "The numbers that matter")]
AFTER = [("final", "The final design"), ("interview", "In the interview"), ("recap", "Recap")]
DEEPER = ("go-deeper", "Go deeper")
LEVELS = ("mid", "senior", "staff")
RUBRIC = {"hld": ["requirements", "estimation", "architecture", "deepDive", "tradeoffs", "communication"],
          "ml": ["framing", "dataAndFeatures", "modelChoice", "evaluation", "servingAndMonitoring", "communication"],
          "lld": ["modelling", "extensibility", "correctness", "codeQuality", "testing", "communication"]}
PLACEHOLDER = re.compile(r"\{\{([a-z][a-z0-9_]*)\}\}")
BRACES = re.compile(r"\{\{[^}]*\}\}")
_schemas = {}


def is_story(folder):
    return (Path(folder) / OUTLINE).exists()


def schema(name):
    if name not in _schemas:
        _schemas[name] = jsonschema.Draft202012Validator(json.loads((SCHEMAS / f"system-design-{SCHEMA_OF[name]}.schema.json").read_text()))
    return _schemas[name]


def load(folder):
    """{name: parsed file or None} for the YAML files, plus 'solution' (solution.md's text or None). Raises yaml.YAMLError."""
    folder = Path(folder)
    out = {}
    for name, file in FILES.items():
        path = folder / file
        out[name] = yaml.load(path.read_text(encoding="utf-8"), Loader=yaml.SafeLoader) if path.exists() else None
    path = folder / "solution.md"
    out["solution"] = path.read_text(encoding="utf-8") if path.exists() else None
    return out


def estimates(numbers):
    """numbers.yaml as today's estimation block, so the same evaluator computes it."""
    numbers = numbers or {}
    return {"estimation": {"assumptions": numbers.get("given") or [], "formulas": numbers.get("sums") or []}}


def compute(numbers):
    """Every number computed, as system_design.compute gives them. [] for a question with no numbers.yaml."""
    import system_design as sd   # here, since system_design reads this module
    return sd.compute(estimates(numbers)) if numbers else []


SCALE = ((1e12, "trillion"), (1e9, "billion"), (1e6, "million"))


def prose(value, unit=""):
    """A number as a story's text and Sam say it: 2 million views a second, 13.8 million, 117,000, 9,760, 0.85. Three
    significant figures, as the board's. Bytes and percentages read as the board writes them: 164 GB, 0.85%."""
    import system_design as sd
    if unit.startswith("bytes") or unit.startswith("%"):
        return sd.human(value, unit)
    v = float(f"{value:.3g}") if not sd.exact_whole(value) else float(value)
    words = None
    for size, name in SCALE:
        if abs(v) >= size:
            words = f"{float(f'{v / size:.3g}'):g} {name}"
            break
    if words is None:
        words = f"{int(v):,}" if v.is_integer() else f"{v:g}"
    if not unit:
        return words
    if unit[0] == "/":
        return words + unit
    return f"{words} {sd._one(unit) if words == '1' else unit}"


def strings(node, path=""):
    if isinstance(node, str):
        yield path, node
    elif isinstance(node, list):
        for i, x in enumerate(node):
            yield from strings(x, f"{path}[{i}]")
    elif isinstance(node, dict):
        for k, v in node.items():
            yield from strings(v, f"{path}.{k}" if path else str(k))


def _leaves(node):
    if isinstance(node, dict):
        for v in node.values():
            yield from _leaves(v)
    elif isinstance(node, list):
        for v in node:
            yield from _leaves(v)
    else:
        yield node


# ---------------------------------------------------------------- the page

def page(outline, text):
    """solution.md read against the outline: (sections, problems). Each section gets kind and, for a step, its number."""
    sections, problems = md.parse(text)
    steps = outline["steps"]
    want = [(i, t, 2, k) for k, (i, t) in enumerate(BEFORE)]
    if not outline.get("numbers_that_matter"):
        want = [w for w in want if w[0] != "numbers"]
    want += [(s["id"], f"Step {n}: {s['title']}", 2, "step") for n, s in enumerate(steps, 1)]
    want += [(i, t, 2, i) for i, t in AFTER]
    if outline.get("go_deeper"):
        want += [(DEEPER[0], DEEPER[1], 2, "go-deeper")] + [(g["id"], g["title"], 3, "deeper") for g in outline["go_deeper"]]
    got = [(s["id"], s["title"], s["level"]) for s in sections]
    if got != [(i, t, lv) for i, t, lv, _ in want]:
        for k, (w, g) in enumerate(zip(want + [None] * len(got), got + [None] * len(want))):
            if w is None and g is None:
                break
            if w is None or g is None or (w[0], w[1], w[2]) != g:
                said = f"{'#' * g[2]} {g[1]} {{#{g[0]}}}" if g else "the end of the page"
                wanted = f"{'#' * w[2]} {w[1]} {{#{w[0]}}}" if w else "nothing more"
                problems.append(f"solution.md heading {k + 1}: wanted `{wanted}`, found `{said}` "
                                "(the headings are fixed, and the steps are the outline's, in its order, with its titles)")
                break
        return sections, problems
    for s, (_, _, _, kind) in zip(sections, want):
        s["kind"] = kind if kind in ("step", "deeper", "go-deeper") else s["id"]
    n = 0
    for s in sections:
        if s["kind"] == "step":
            n += 1
            s["number"] = n
            thinks = [b for b in s["blocks"] if b["kind"] == "think"]
            if len(thinks) != 1:
                problems.append(f"solution.md {s['id']}: a step holds one `> Think first:` line, and this one holds {len(thinks)}")
        elif any(b["kind"] == "think" for b in s["blocks"]):
            problems.append(f"solution.md {s['id']}: only a step has a `> Think first:` line")
        for kind, home in (("levels", "interview"), ("check-yourself", "recap")):
            count = sum(b["kind"] == kind for b in s["blocks"])
            if s["id"] == home and count != 1:
                problems.append(f"solution.md {home}: holds the line {{{{{kind}}}}} once")
            elif s["id"] != home and count:
                problems.append(f"solution.md {s['id']}: {{{{{kind}}}}} belongs in {home}")
        listed = [k for k, b in enumerate(s["blocks"]) if b["kind"] == "all-numbers"]
        if listed and (s["id"] != "numbers" or listed != [len(s["blocks"]) - 1]):
            problems.append(f"solution.md {s['id']}: {{{{all-numbers}}}} is one line, the last of numbers")
    return sections, problems


def section_text(section):
    return [t for b in section["blocks"] for t in md.block_texts(b)]


def placements(sections):
    """Every figure placed, in page order: [{id, group, section}]. `map` is the growing map."""
    return [{"id": b["id"], "group": b["group"], "section": s["id"], "line": b["line"]}
            for s in sections for b in s["blocks"] if b["kind"] == "figure"]


def map_stage(diagram, outline, at):
    """The diagram's group shown at a step (or final): its own group, else the latest earlier one; None when none has come."""
    if diagram is None:
        return None
    order = [s["id"] for s in outline["steps"]] + [FINAL]
    groups = [g["id"] for g in diagram["reveal"]]
    if at not in order:
        return at if at in groups else None
    shown = [g for g in groups if g in order and order.index(g) <= order.index(at)]
    return shown[-1] if shown else (groups[0] if at == FINAL else None)


def resolve(ref, figures, diagram, outline):
    """A picture reference (id, id@group, map@step) as (figure id, group or None, why it's refused or None)."""
    fid, _, group = ref.partition("@")
    group = group or None
    if fid == MAP:
        if diagram is None:
            return MAP, None, "there is no growing map: figures.yaml has no diagram (a Build question's: no classes)"
        if group is None:
            return diagram["id"], None, None
        steps = [s["id"] for s in outline["steps"]] + [FINAL]
        if group not in steps:
            return diagram["id"], None, f"map@{group}: {group} is no step of the outline"
        return diagram["id"], map_stage(diagram, outline, group), None
    if fid not in figures:
        return fid, group, f"{fid} is no figure of figures.yaml"
    if group and group not in [g["id"] for g in figures[fid]["reveal"]]:
        return fid, group, f"{fid}@{group}: {fid} has no group {group}"
    return fid, group, None


# ---------------------------------------------------------------- checks

def problems(folder, track="hld", blueprint=None, built=False):
    """Why the story would be refused; [] when it passes. question.yaml and statement.md are system_design.py's, and a Build
    question's blueprint, tests and reference lld_build.py's."""
    import system_design as sd
    folder = Path(folder)
    out = []
    for old in OLD:
        if (folder / old).exists():
            out.append(f"{old}: a question written as a story keeps no {old}; the outline and its files replace it")
    try:
        f = load(folder)
    except yaml.YAMLError as e:
        return out + [f"a file would not parse: {str(e)[:200]}"]
    for name in NEEDED:
        if f[name] is None:
            out.append(f"{FILES[name]} is missing")
    if f["solution"] is None:
        out.append("solution.md is missing")
    if not qf.written(folder):
        out.append("figures.yaml is missing")
    if out:
        return out
    for name in FILES:
        if f[name] is None:
            continue
        errs = sorted(schema(name).iter_errors(f[name]), key=lambda e: list(map(str, e.absolute_path)))
        for e in errs[:6]:
            out.append(f"{FILES[name]} {'.'.join(map(str, e.absolute_path))}: {qf.schema_message(e, 140)}")
    if out:
        return out
    outline = f["outline"]
    if outline["question"] != folder.name:
        out.append(f"outline.yaml question: {outline['question']} is not the folder's name {folder.name}")
    steps = [s["id"] for s in outline["steps"]]
    deeper = [g["id"] for g in outline.get("go_deeper") or []]
    fixed = [i for i, _ in BEFORE + AFTER] + [DEEPER[0]]
    for i in sorted({x for x in steps + deeper if (steps + deeper + fixed).count(x) > 1}):
        out.append(f"outline.yaml: the id {i} is used twice (steps, go_deeper and the page's fixed sections share ids)")
    if f["interview"] is not None and "interview" in outline:
        out.append("outline.yaml interview: interview.yaml holds the path and levels now; take the draft out of the outline")

    # numbers
    try:
        entries = compute(f["numbers"])
    except ValueError as e:
        return out + [f"numbers.yaml: {e}"]
    names = {e["id"]: e for e in entries}
    if f["numbers"]:
        sums = f["numbers"].get("sums") or []
        listed = sum(1 for s in sums if not s.get("aside"))
        if listed > 32 or len(sums) - listed > 16:
            out.append(f"numbers.yaml sums: {listed} listed and {len(sums) - listed} aside; at most 32 listed and 16 aside")
    texts = {e["id"]: e["text"] for e in entries}
    said = {e["id"]: prose(e["value"], e.get("unit", "")) for e in entries}

    # the page
    sections, found = page(outline, f["solution"])
    out += [f"solution.md: {p}" if not p.startswith("solution.md") else p for p in found]
    by_id = {s["id"]: s for s in sections}
    doc = qf._doc(folder) or {}
    figures = {fig["id"]: fig for fig in doc.get("figures") or []}
    whole = qf.CLASSES if blueprint else qf.DIAGRAM
    diagram = figures.get(whole)
    out += [f"figures.yaml: {p}" if not p.startswith("figures.yaml") else p
            for p in qf.problems(folder, {**(blueprint.context if blueprint else {}), "estimates": list(names)}, track)]

    # every {{id}} is a number, everywhere
    sources = [("solution.md", re.sub(r"(?m)^\{\{(levels|timeplan)\}\}\s*$", "", f["solution"]))]
    hows = [(f"numbers.yaml sums.{s['id']}.how", s["how"]) for s in (f["numbers"] or {}).get("sums") or [] if "how" in s]
    sources += hows
    sources += [(f"{FILES[n]} {w}", t) for n in ("outline", "terms") + ROOMS if f[n] is not None for w, t in strings(f[n])]
    used = set()
    for where, t in sources:
        for name in PLACEHOLDER.findall(t):
            used.add(name)
            if name not in names:
                out.append(f"{where}: {{{{{name}}}}} is no number of numbers.yaml")
    for where, t in [("solution.md", f["solution"])] + hows:
        for m in BRACES.finditer(t):
            if not (PLACEHOLDER.fullmatch(m.group(0)) or md.FIG.fullmatch(m.group(0)) or md.FILLED.match(m.group(0))
                    or md.FIGURE_LINE.match(m.group(0)) or md.CODE_LINE.match(m.group(0))):
                out.append(f"{where}: {m.group(0)} is not a number, a figure or a filled line")
    if any(b["kind"] == "all-numbers" for s in sections for b in s["blocks"]):
        if not f["numbers"]:
            out.append("solution.md numbers: {{all-numbers}} lists numbers.yaml, and there is none")
        lacking = [s["id"] for s in (f["numbers"] or {}).get("sums") or [] if "how" not in s]
        if lacking:
            out.append(f"numbers.yaml sums: {', '.join(lacking)} {'has' if len(lacking) == 1 else 'have'} no how, the sum in plain words, which {{{{all-numbers}}}} shows")
    formula_names = {n for s in (f["numbers"] or {}).get("sums") or [] for n in re.findall(r"[A-Za-z_][A-Za-z0-9_]*", s["formula"])}
    figure_names = {n for fig in figures.values() for _, t in strings(fig) for n in re.findall(r"\{\{(?:estimates\.)?([a-z][a-z0-9_]*)\}\}", t)}
    for g in (f["numbers"] or {}).get("given") or []:
        if g["id"] not in used | formula_names | figure_names:
            out.append(f"numbers.yaml given.{g['id']}: no sum or text uses it")
    for n in outline.get("numbers_that_matter") or []:
        if n["n"] not in names:
            out.append(f"outline.yaml numbers_that_matter: {n['n']} is no number of numbers.yaml")
        elif "numbers" in by_id and n["n"] not in PLACEHOLDER.findall(" ".join(section_text(by_id["numbers"]))):
            out.append(f"solution.md numbers: shows no {{{{{n['n']}}}}}, which the outline says matters")
    for s in outline["steps"]:
        for key in ("n", "against"):
            if s["reason"].get(key) and s["reason"][key] not in names:
                out.append(f"outline.yaml {s['id']} reason.{key}: {s['reason'][key]} is no number of numbers.yaml")
        shown = set(PLACEHOLDER.findall(" ".join(section_text(by_id[s["id"]])))) if s["id"] in by_id else None
        for n in s["numbers"]:
            if n not in names:
                out.append(f"outline.yaml {s['id']} numbers: {n} is no number of numbers.yaml")
            elif shown is not None and n not in shown:
                out.append(f"solution.md {s['id']}: the outline lists {n} for this step, and its text never shows {{{{{n}}}}}")
    # a number typed by hand, where it should be {{id}}; a worked example's own value is a figure's given, and passes
    example = {str(v) for _, v in strings(doc.get("given") or {})} | {
        str(v) for v in _leaves(doc.get("given") or {}) if isinstance(v, (int, float))}
    typed = {(e["id"], shown) for e in entries for shown in (texts[e["id"]], said[e["id"]])
             if re.search(r"\d", shown) and len(shown) >= 4 and " " in shown and shown.split(" ")[0].replace(",", "") not in example}
    for where, t in [("solution.md", md._no_code(PLACEHOLDER.sub(" ", f["solution"])))] + hows + \
                    [(f"figures.yaml {fid}", t) for fid, fig in figures.items() for _, t in strings(fig)]:
        for nid, shown in sorted(typed):
            if re.search(rf"(?<![\d.,]){re.escape(shown)}(?![\w])", t):
                out.append(f"{where}: '{shown}' is typed; write {{{{{nid}}}}} so it's computed")

    # pictures
    placed = placements(sections)
    for p in placed:
        _, _, why = resolve(p["id"] + (f"@{p['group']}" if p["group"] else ""), figures, diagram, outline)
        if why:
            out.append(f"solution.md line {p['line']}: {why}")
    placed_ids = {whole if p["id"] == MAP else p["id"] for p in placed}
    fig_refs = set(md.FIG.findall(f["solution"]))
    for fid in sorted(fig_refs):
        if fid not in {p["id"] for p in placed}:
            out.append(f"solution.md: {{{{fig:{fid}}}}} names no figure placed on the page")
    for p in outline["pictures"]:
        pid = whole if p["id"] == MAP else p["id"]
        if pid not in figures:
            out.append(f"outline.yaml pictures: {p['id']} is no figure of figures.yaml")
        elif pid != whole and pid not in placed_ids:
            out.append(f"solution.md: the outline's picture {p['id']} is never placed; put a line {{{{figure: {p['id']}}}}} where it's shown")
    for s in outline["steps"]:
        for ref in s["pictures"]:
            fid, _, stage = ref.partition(":")
            _, _, why = resolve(f"{fid}@{stage}" if stage else fid, figures, diagram, outline)
            if why:
                out.append(f"outline.yaml {s['id']} pictures: {why}")
    for key in ("picture",):
        for ref in (outline["final"][key], outline["recap"][key]):
            fid, _, stage = ref.partition(":")
            _, _, why = resolve(f"{fid}@{stage}" if stage else fid, figures, diagram, outline)
            if why:
                out.append(f"outline.yaml final/recap picture: {why}")
    for flow in outline["final"]["flows"]:
        if flow["id"] not in figures:
            out.append(f"outline.yaml final flows: {flow['id']} is no figure of figures.yaml")
        elif not qf.is_flow(figures[flow["id"]]):
            out.append(f"figures.yaml {flow['id']}: a final flow is a numbered sequence with a detail on every message")
    if outline["final"].get("stored") and outline["final"]["stored"] not in figures:
        out.append(f"outline.yaml final stored: {outline['final']['stored']} is no figure of figures.yaml")
    for fid, fig in figures.items():
        if "look" not in fig:
            out.append(f"figures.yaml {fid}: a story's figure says its look, sketch or clean, so the engine draws it and can show it a stage at a time")
    if diagram is not None:
        order = steps + [FINAL]
        groups = [g["id"] for g in diagram["reveal"]]
        for g in groups:
            if g not in order:
                out.append(f"figures.yaml {whole} group {g}: the growing map's groups are named by the step that adds them (or final)")
        known = [order.index(g) for g in groups if g in order]
        if known != sorted(known):
            out.append(f"figures.yaml {whole}: its groups run out of the outline's step order")
    room_refs = [(f"{FILES[n]} {w}", t) for n in ROOMS if f[n] is not None
                 for w, t in strings(f[n]) if w.rsplit(".", 1)[-1] in ("shows", "board")]
    for where, ref in room_refs:
        _, _, why = resolve(ref, figures, diagram, outline)
        if why:
            out.append(f"{where}: {why}")
    in_rooms = {resolve(ref, figures, diagram, outline)[0] for _, ref in room_refs}
    for fid in figures:
        if fid not in placed_ids | in_rooms | {whole} and fid not in {fl["id"] for fl in outline["final"]["flows"]}:
            out.append(f"figures.yaml {fid}: never shown; place it in solution.md or show it in a lesson or the interview")

    # terms
    terms = f["terms"]["terms"]
    tids = [t["id"] for t in terms]
    for i in sorted({x for x in tids if tids.count(x) > 1}):
        out.append(f"terms.yaml: two terms are named {i}")
    homes = steps + deeper + ["scope", "numbers"]
    by_term = {t["id"]: t for t in terms}
    for t in terms:
        if t["step"] not in homes:
            out.append(f"terms.yaml {t['id']}: step {t['step']} is no step, go_deeper id, scope or numbers")
    for s in outline["steps"]:
        if s["term"] is None:
            continue
        if s["term"] not in by_term:
            out.append(f"outline.yaml {s['id']} term: {s['term']} is no term of terms.yaml")
        elif by_term[s["term"]]["step"] != s["id"]:
            out.append(f"terms.yaml {s['term']}: the outline teaches it at {s['id']}, so its step is {s['id']}")
    order = [x["id"] for x in sections]
    for t in terms:
        if t["step"] not in order:
            continue
        before = " ".join(md.plain(x) for s in sections[:order.index(t["step"])] for x in section_text(s))
        if qf.held_in(before, t["name"]):
            first = next(s["id"] for s in sections if qf.held_in(" ".join(md.plain(x) for x in section_text(s)), t["name"]))
            out.append(f"solution.md {first}: says '{t['name']}' before {t['step']}, the step that teaches it")
    held = [t for t in terms if t.get("held_back")]
    if held:
        spoken = []
        if f["interview"] is not None:
            iv = f["interview"]
            spoken += [("interview.yaml opening", iv["opening"])]
            spoken += [(f"interview.yaml clarifications[{i}].answer", c["answer"]) for i, c in enumerate(iv["clarifications"])]
            # A Build probe of a later stage or a twist is asked once that has opened, and may say its word.
            asked = [(i, p) for i, p in enumerate(iv["probes"]) if blueprint is None or blueprint.open_from_the_start(p)]
            spoken += [(f"interview.yaml probes[{i}].first", p["first"]) for i, p in asked]
            spoken += [(f"interview.yaml probes[{i}].push", x) for i, p in asked for x in p.get("push") or []]
            spoken += [(f"interview.yaml wrong_roads[{i}].{k}", w[k]) for i, w in enumerate(iv["wrong_roads"]) for k in ("case", "ask") if k in w]
        for fid, fig in figures.items():
            spoken += [(f"figures.yaml {fid} title", fig["title"])] + ([(f"figures.yaml {fid} caption", fig["caption"])] if fig.get("caption") else [])
            spoken += [(f"figures.yaml {fid} group {g['id']}", g.get("label") or "") for g in fig["reveal"] if g.get("role") in ("example", "setup")]
        for t in held:
            for where, text in spoken:
                for phrase in [t["name"]] + (t.get("also") or []):
                    if qf.held_in(text, phrase):
                        out.append(f"{where}: says '{phrase}', which terms.yaml holds back (say '{t['say_instead']}')")

    # the rooms: a story opens every room, so none may be left out. Said here and not with NEEDED above, so a writer who
    # checks the page before the rooms are written still hears what is wrong with the page.
    out += [f"{FILES[n]} is missing: a story is written with its lesson, interview and practice" for n in ROOMS if f[n] is None]
    if f["lesson"] is not None:
        got = [x["step"] for x in f["lesson"]["steps"]]
        if got != steps:
            out.append(f"lesson.yaml steps: one for each outline step, in its order ({', '.join(steps)}); found {', '.join(got)}")
        by_step = {s["id"]: s for s in outline["steps"]}
        for x in f["lesson"]["steps"]:
            if x.get("term") and x["step"] in by_step and x["term"] != by_step[x["step"]]["term"]:
                out.append(f"lesson.yaml {x['step']} term: the outline's step teaches {by_step[x['step']]['term']}")
    if f["interview"] is not None:
        iv = f["interview"]
        for i, phase in enumerate(iv["path"]):
            for s in phase["steps"]:
                if s not in steps:
                    out.append(f"interview.yaml path[{i}]: {s} is no step of the outline")
        missing = [s for s in steps if s not in {x for p in iv["path"] for x in p["steps"]}]
        if missing:
            out.append(f"interview.yaml path: no phase reaches {', '.join(missing)}")
        total = sum(p["minutes"] for p in iv["path"])
        if not 35 <= total <= 60:
            out.append(f"interview.yaml path: the minutes add up to {total}; a round is 35 to 60")
        for i, p in enumerate(iv["probes"]):
            if p["step"] not in steps + deeper:
                out.append(f"interview.yaml probes[{i}]: {p['step']} is no step or go_deeper id")
        dims = sorted(r["dimension"] for r in iv["rubric"])
        want = RUBRIC.get(track, RUBRIC["hld"])
        if dims != sorted(want):
            out.append(f"interview.yaml rubric: one row for each of {', '.join(want)}")
    if f["practice"] is not None:
        ids = [c["id"] for c in f["practice"]["checkpoints"]]
        for i in sorted({x for x in ids if ids.count(x) > 1}):
            out.append(f"practice.yaml: two checkpoints are named {i}")
        for c in f["practice"]["checkpoints"]:
            for s in c["steps"]:
                if s not in steps + deeper:
                    out.append(f"practice.yaml {c['id']}: {s} is no step or go_deeper id")

    # what only a Build question writes, and what its blueprint and reference say
    if blueprint:
        out += blueprint.problems(folder, f, sections)
    else:
        out += only_builds(f, sections)

    # no outside site, no math markup, in anything a reader or Sam says
    for where, t in sources:
        m = sd.OUTSIDE.search(t)
        if m:
            out.append(f"{where}: mentions or links an outside site ({m.group(0)})")
        if sd.MATH.search(t):
            out.append(f"{where}: math markup; write plain text or backticks")
    for s in sections:
        for b in s["blocks"]:
            for t in md.block_texts(b):
                for m in md.LINK.finditer(t):
                    if not md.PATTERN.fullmatch(m.group(2)):
                        out.append(f"solution.md line {b['line']}: a link goes to a pattern page, [text](pattern:<id>); {m.group(2)} isn't one")

    # every placed figure can be drawn, at the width a page has
    if not out:
        values = {e["id"]: e["value"] for e in entries}
        units = {e["id"]: e.get("unit", "") for e in entries}
        board = {fig["id"]: fig for fig in qf.figures(folder)}
        for fid in sorted(placed_ids):
            try:
                out += [f"figures.yaml {fid}: {p}" for p in written.drawing_problems(board[fid], board, values, texts, units=units)]
            except (KeyError, ValueError, IndexError) as error:
                out.append(f"figures.yaml {fid}: cannot be drawn ({error})")

    # the built pages keep no unfilled name: every {{...}} in a drawing, a caption or a picture's spoken name is filled.
    # Building draws every figure at every stage it is placed, so this runs for the questions named, not the whole catalog.
    if built and not out:
        built, _, _ = build(folder, None, blueprint)
        pages = [(s["id"], s["html"]) for s in built["sections"]] + ([("map", built["map"]["html"])] if built.get("map") else [])
        for where, html in pages:
            for name in sorted(set(re.findall(r"\{\{[^}]*\}\}", html))):
                out.append(f"{where}: the built page shows {name} unfilled; a figure's value or a label taken from another figure isn't filled")
    return out


def only_builds(f, sections):
    """What a question with no blueprint writes that only a Build question may."""
    out = [f"solution.md line {b['line']}: only a Build question has code of its reference, java and python blocks and a time plan"
           for s in sections for b in s["blocks"] if b["kind"] in ("reference", "timeplan") or b.get("lang") in md.TWINS]
    out += [f"outline.yaml {x['id']}: {k} is a Build question's" for x in f["outline"]["steps"] + (f["outline"].get("go_deeper") or [])
            for k in ("stage", "twist", "formats") if k in x]
    iv = f["interview"] or {}
    out += ["interview.yaml entities: only a Build question has classes to find"] if "entities" in iv else []
    out += [f"interview.yaml {key}[{i}]: {k} is a Build question's" for key, ks in (("probes", ("stage", "twist")), ("wrong_roads", ("case", "ask")))
            for i, x in enumerate(iv.get(key) or []) for k in ks if k in x]
    return out


# ---------------------------------------------------------------- the build

def _draw(fig, group, figures, values, texts, units, wide=False):
    """A figure's drawing, as it stands at `group` when one is given. The picture engine draws a stage itself. wide: it has the
    whole page, with no map beside it."""
    if wide:
        return written.draw(fig, figures, values, texts, build=True, units=units, at=group, wide=True)
    if group and "at" in inspect.signature(written.draw).parameters:
        return written.draw(fig, figures, values, texts, build=True, units=units, at=group)
    return written.draw(fig, figures, values, texts, build=True, units=units)


def all_numbers(numbers, entries, said, inline):
    """{{all-numbers}}: every value given and every sum, with how it is worked out, closed until it is opened."""
    def table(title, head, rows):
        cells = "".join("<tr>" + "".join(f"<td>{c}</td>" for c in row) + "</tr>" for row in rows)
        return (f'<h3>{title}</h3><table class="numbers"><thead><tr>{"".join(f"<th>{h}</th>" for h in head)}</tr></thead>'
                f"<tbody>{cells}</tbody></table>") if rows else ""
    how = {s["id"]: s["how"] for s in numbers.get("sums") or []}
    given = [(esc(e["label"]), esc(said[e["id"]])) for e in entries if e["id"] not in how]
    sums = [(esc(e["label"]), inline(how[e["id"]]), esc(said[e["id"]])) for e in entries if e["id"] in how]
    return ('<details class="all-numbers"><summary>All the numbers</summary>' + table("What we assume", ("What it is", "Value"), given)
            + table("What we work out", ("What it is", "How", "Value"), sums) + "</details>")


def build(folder, question, blueprint=None):
    """(story, chapter, numbers) for q/<id>.json. story follows formats/story.schema.json; chapter is today's stepped chapter
    made from the same sections, so a reader that knows only chapters still shows the solution."""
    import system_design as sd
    folder = Path(folder)
    f = load(folder)
    outline = f["outline"]
    entries = compute(f["numbers"])
    texts = {e["id"]: e["text"] for e in entries}           # as the board writes them: 2M views/s
    said = {e["id"]: prose(e["value"], e.get("unit", "")) for e in entries}   # as the story reads them: 2 million views a second
    values = {e["id"]: e["value"] for e in entries}
    units = {e["id"]: e.get("unit", "") for e in entries}
    sections, found = page(outline, f["solution"])
    if found:
        raise SystemExit(f"{folder.name}: solution.md: {found[0]}")
    figures = {fig["id"]: fig for fig in qf.figures(folder)}
    diagram = figures.get(qf.CLASSES if blueprint else qf.DIAGRAM)
    # What stands beside the page: the growing map itself, or the class diagram's map, without members.
    beside_map = figures.get(qf.CLASSES + qf.MAP) if blueprint else diagram
    exits = {s["id"]: s["exit"] for s in outline["steps"]}
    steps_by_id = {s["id"]: s for s in outline["steps"]}
    levels = f["interview"]["levels"] if f["interview"] else (outline.get("interview") or {}).get("levels")
    check_yourself = [{"step": s["id"], "question": sd.render(s["exit"], said)} for s in outline["steps"]]

    # Figure numbers: each placement in page order is one figure.
    numbered = []
    for s in sections:
        for b in s["blocks"]:
            if b["kind"] == "figure":
                fid, group, _ = resolve(b["id"] + (f"@{b['group']}" if b["group"] else ""), figures, diagram, outline)
                numbered.append((s["id"], b, fid, group))
                b["n"] = len(numbered)

    def figure_number_in(section_id):
        def number(name):
            fid = diagram["id"] if name == MAP and diagram else name
            here = [b["n"] for sid, b, f_id, _ in numbered if f_id == fid and sid == section_id]
            if here:
                return here[0]
            anywhere = [b["n"] for _, b, f_id, _ in numbered if f_id == fid]
            return anywhere[0] if anywhere else None
        return number

    def figure_html(fid, group, n, wide=False):
        fig = figures[fid]
        drawing = _draw(fig, group, figures, values, texts, units, wide)
        caption = written.text(fig, fig.get("caption") or fig["title"], texts)
        after = ""
        if written.is_flow(fig):
            after = '<ol class="steps">' + "".join(
                f'<li value="{i + 1}">{md.inline(written.text(fig, m["detail"], said), said, lambda _: None)}</li>'
                for i, m in enumerate(written.body(fig)["messages"])) + "</ol>"
        label = f"<b>Figure {n}.</b> " if n else ""
        stages = [g["id"] for g in fig["reveal"]]
        attrs = (f' data-figure="{fid}"' + (f' data-group="{group}"' if group else "")
                 + (f' data-stages="{" ".join(stages)}"' if len(stages) > 1 else ""))
        return (f'<figure{attrs}{written.figure_attrs(drawing)}><div class="plate">{drawing}</div>'
                f"<figcaption>{label}{esc(caption)}</figcaption></figure>{after}")

    def block_html(b, number):
        k = b["kind"]
        if k == "p":
            return f"<p>{md.inline(b['text'], said, number)}</p>"
        if k in ("ul", "ol"):
            return f"<{k}>" + "".join(f"<li>{md.inline(x, said, number)}</li>" for x in b["items"]) + f"</{k}>"
        if k == "table":
            head = "".join(f"<th>{md.inline(c, said, number)}</th>" for c in b["head"])
            rows = "".join("<tr>" + "".join(f"<td>{md.inline(c, said, number)}</td>" for c in r) + "</tr>" for r in b["rows"])
            return f'<table class="numbers"><thead><tr>{head}</tr></thead><tbody>{rows}</tbody></table>'
        if k == "code" and "python" in b:
            return blueprint.twins({"java": b["text"], "python": b["python"]})
        if k == "code":
            return f'<pre><code class="language-{b["lang"]}">{esc(b["text"])}</code></pre>'
        if k == "know":
            return f'<aside class="know-first"><p><b>Know first.</b> {md.inline(b["text"], said, number)}</p></aside>'
        if k == "figure":
            fid, group, _ = resolve(b["id"] + (f"@{b['group']}" if b["group"] else ""), figures, diagram, outline)
            # The final design's page has no map beside it, so a class diagram there reads left to right and fits the window.
            return figure_html(fid, group, b["n"], wide=bool(blueprint) and fid == qf.CLASSES and b in final_blocks)
        if k == "levels":
            rows = "".join(f'<tr><th>{lv.capitalize()}</th><td>{md.inline(sd.render(levels[lv], said), said, number)}</td></tr>'
                           for lv in LEVELS) if levels else ""
            return f'<table class="levels"><tbody>{rows}</tbody></table>'
        if k == "check-yourself":
            return '<ol class="check-yourself">' + "".join(
                f'<li data-step="{c["step"]}">{md.inline(c["question"], said, number)}</li>' for c in check_yourself) + "</ol>"
        if k == "all-numbers":
            return all_numbers(f["numbers"], entries, said, lambda t: md.inline(t, said, number))
        if k == "reference":
            return blueprint.code(b["name"])
        if k == "timeplan":
            return blueprint.timeplan()
        raise ValueError(k)

    final_blocks = next((s["blocks"] for s in sections if s["id"] == FINAL), [])
    out_sections = []
    only_for = {g["id"]: g["formats"] for g in outline.get("go_deeper") or [] if "formats" in g}
    for s in sections:
        number = figure_number_in(s["id"])
        blocks = s["blocks"]
        think = next((i for i, b in enumerate(blocks) if b["kind"] == "think"), None)
        entry = {"id": s["id"], "kind": s["kind"], "title": s["title"], "figures": [
            {"id": fid, "group": group, "n": b["n"]} for sid, b, fid, group in numbered if sid == s["id"]]}
        if think is None:
            entry["html"] = "".join(block_html(b, number) for b in blocks)
        else:
            q = blocks[think]["text"]
            entry["think"] = md.plain(q, said)
            entry["html"] = ("".join(block_html(b, number) for b in blocks[:think])
                             + f'<p class="think"><b>Think first.</b> {md.inline(q, said, number)}</p>'
                             + '<div class="after-think">' + "".join(block_html(b, number) for b in blocks[think + 1:]) + "</div>")
        if s["kind"] == "step":
            entry["number"] = s["number"]
            entry["idea"] = md.plain(sd.render(" ".join(steps_by_id[s["id"]]["idea"].split()), said))
            entry["exit"] = md.plain(sd.render(exits[s["id"]], said))
            entry["map"] = map_stage(beside_map, outline, s["id"])
        elif s["id"] == FINAL:
            entry["map"] = map_stage(beside_map, outline, FINAL)
        if s["id"] in only_for:
            entry["formats"] = only_for[s["id"]]
        out_sections.append(entry)

    render = lambda node: sd.render(copy.deepcopy(node), said)   # noqa: E731
    story = {
        "format": 1,
        "wayIn": outline["way_in"]["main"],
        "sections": out_sections,
        "levels": render(levels) if levels else None,
        "checkYourself": check_yourself,
        "numbers": [{**{k: e[k] for k in ("id", "label", "kind", "value", "text", "unit", "formula", "worked", "aside") if k in e},
                     "said": said[e["id"]]} for e in entries],
        "terms": [{k: t[k] for k in ("id", "name", "plain", "step", "also", "held_back", "say_instead") if k in t}
                  for t in f["terms"]["terms"]],
    }
    if beside_map is not None:
        # Drawn once with every group; the picture engine tags each part with the stage it comes in and goes at.
        story["map"] = {"figure": beside_map["id"], "stages": [g["id"] for g in beside_map["reveal"]],
                        "html": figure_html(beside_map["id"], None, None)}
    for room in ROOMS:
        if f[room] is not None:
            story[room] = render(f[room])
    # Today's chapter, made from the same sections: one step for each, with the growing map at its stage beside a step.
    chapter = []
    for k, sec in enumerate(out_sections):
        head = f"<h2>{esc(sec['title'])}</h2>"
        beside = ""
        if sec.get("map") and not any(x["id"] == diagram["id"] for x in sec["figures"]):
            beside = figure_html(beside_map["id"], sec["map"], None)
        body = sec["html"].replace('<div class="after-think">', "<div>")
        chapter.append({"step": k + 1, "title": sec["title"], "minutes": "", "html": head + beside + body})
    return story, {"steps": chapter}, entries
