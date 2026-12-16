"""Checks system design questions. DSA questions are checked by verify.py; this is a separate check.

    python system_design.py [question-id ...] [--show] [--catalog=DIR]

Needs PyYAML and jsonschema only; nothing is compiled or run. For each question it checks:
the files and schemas, that the track and category exist, that every estimation result computes from its formula,
that every message of a flow follows an edge of the diagram, that the chapter and its figures meet the standard
(sd_chapter.py), and that no text links to or names an outside site. A question written as a story (an outline.yaml) is
checked by story.py instead of the chapter checks. --show prints the computed estimates.

`jobs/build/build.py` imports this file for the same computation, so what is checked is what is published.
"""
import ast, json, math, os, re, sys
from pathlib import Path

import jsonschema, yaml

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(Path(__file__).resolve().parent))
import sd_chapter  # noqa: E402
import story  # noqa: E402
import question_figures as qf  # noqa: E402
CAT = Path(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--catalog=")), ROOT / "catalog"))
SD = CAT / "questions/system-design"
SOLUTION_TRACKS = {"hld", "ml", "genai", "aiinfra"}  # tracks that take solutions; genai and aiinfra are held to HLD's standard and rubric
# What a dossier's rubric scores, by track. A round of each track is judged on its own six.
RUBRIC = {
    "hld": ["requirements", "estimation", "architecture", "deepDive", "tradeoffs", "communication"],
    "ml": ["framing", "dataAndFeatures", "modelChoice", "evaluation", "servingAndMonitoring", "communication"],
}


def _extra_names():
    """Extra names no text may carry: the plain-text file OPENGRIND_EXTRA_BANNED_WORDS names, one lower-case name per line, two words
    with one space, # starting a comment. With the variable unset there are none and only web addresses are looked for."""
    path = os.environ.get("OPENGRIND_EXTRA_BANNED_WORDS")
    if not path:
        return frozenset()
    try:
        lines = Path(path).read_text().splitlines()
    except OSError as e:
        raise SystemExit(f"OPENGRIND_EXTRA_BANNED_WORDS names a file that can't be read: {e}")
    return frozenset(" ".join(line.split("#", 1)[0].lower().split()) for line in lines) - {""}


_EXTRA_NAMES = _extra_names()
_ADDRESS = re.compile(r"https?://|www\.|\b[a-z0-9-]+\.(?:com|org|net|io|dev|co|ai|app|edu|gov|info|me|tv|ly|so|xyz)\b", re.I)
_WORD = re.compile(r"[a-z0-9]+", re.I)


class _Outside:
    """Finds a web address or an extra name (_EXTRA_NAMES), one word or two. `search` returns a match, as a compiled pattern's does."""

    def search(self, text):
        if _EXTRA_NAMES:
            words = list(_WORD.finditer(text))
            for a, b in zip(words, words[1:] + [None]):
                ends = [a.end()] + ([b.end()] if b and text[a.end():b.start()] == " " else [])
                for end in ends:
                    if text[a.start():end].lower() in _EXTRA_NAMES:
                        return re.compile(re.escape(text[a.start():end])).search(text, a.start())
        return _ADDRESS.search(text)


OUTSIDE = _Outside()
MATH = re.compile(r"\$\$|\\(?:text|le|leq|ge|geq|times|cdot|frac|sum|log|mathrm)\b|\\[()\[\]]")
PLACEHOLDER = re.compile(r"\{\{([a-z][a-z0-9_]*)\}\}")

BUILTINS = {"KB": 1e3, "MB": 1e6, "GB": 1e9, "TB": 1e12, "PB": 1e15, "HOUR": 3600.0, "DAY": 86400.0, "MONTH": 2592000.0, "YEAR": 31536000.0}
BUILTIN_TEXT = {"KB": "1 KB", "MB": "1 MB", "GB": "1 GB", "TB": "1 TB", "PB": "1 PB", "HOUR": "3,600 s", "DAY": "86,400 s", "MONTH": "2.59M s", "YEAR": "31.5M s"}
FUNCTIONS = {"ceil": math.ceil, "floor": math.floor, "min": min, "max": max, "sqrt": math.sqrt, "log2": math.log2, "round": round}
_BINOPS = {ast.Add: lambda a, b: a + b, ast.Sub: lambda a, b: a - b, ast.Mult: lambda a, b: a * b, ast.Div: lambda a, b: a / b,
           ast.Pow: lambda a, b: a ** b, ast.Mod: lambda a, b: a % b, ast.FloorDiv: lambda a, b: a // b}


def evaluate(expr, names):
    """A formula is arithmetic over named numbers: + - * / ** % //, parentheses, and a few functions. Nothing else runs."""
    def go(n):
        if isinstance(n, ast.Expression):
            return go(n.body)
        if isinstance(n, ast.Constant) and isinstance(n.value, (int, float)) and not isinstance(n.value, bool):
            return float(n.value)
        if isinstance(n, ast.Name):
            if n.id not in names:
                raise ValueError(f"unknown name {n.id}")
            return names[n.id]
        if isinstance(n, ast.UnaryOp) and isinstance(n.op, (ast.USub, ast.UAdd)):
            return -go(n.operand) if isinstance(n.op, ast.USub) else go(n.operand)
        if isinstance(n, ast.BinOp) and type(n.op) in _BINOPS:
            a, b = go(n.left), go(n.right)
            if isinstance(n.op, ast.Pow) and abs(b) > 64:
                raise ValueError("exponent too large")
            return _BINOPS[type(n.op)](a, b)
        if isinstance(n, ast.Call) and isinstance(n.func, ast.Name) and n.func.id in FUNCTIONS and not n.keywords:
            return float(FUNCTIONS[n.func.id](*[go(a) for a in n.args]))
        raise ValueError(f"not allowed: {ast.dump(n)[:40]}")
    return go(ast.parse(expr, mode="eval"))


def _sig(v):
    return f"{v:.3g}"


def exact_whole(v):
    """A whole number of four digits or fewer, which an estimate shows exactly: 1024 bits read wrong as 1020."""
    return isinstance(v, (int, float)) and not isinstance(v, bool) and float(v).is_integer() and abs(v) < 10000


def shown_estimate(v):
    """An estimate as the board shows it (formats/figure.json placeholders.estimates): three significant digits, as the
    page's own sums do, so no bar reads 231481.4814814815; but a whole number up to 9,999 exactly. A whole one is an int."""
    if not isinstance(v, (int, float)) or isinstance(v, bool):
        return v
    shown = float(v) if exact_whole(v) else float(_sig(v))
    return int(shown) if shown.is_integer() and abs(shown) < 2 ** 53 else shown


def _one(unit):
    """A unit after the number one: '1 core', '1 cost unit', '1 query'. Words whose singular can't be told from the
    spelling (boxes, matches, series) are left as they are."""
    words = unit.split(" ")
    last = words[-1]
    if not re.fullmatch(r"[a-z]{3,}s", last) or last in ("series", "species") or re.search(r"(ss|us|is|xes|ches|shes|sses)$", last):
        return unit
    words[-1] = last[:-3] + "y" if last.endswith("ies") else last[:-1]
    return " ".join(words)


def human(v, unit=""):
    """1234567 'writes/s' -> '1.23M writes/s'; 3.2e12 'bytes' -> '3.2 TB'; 99.9 '%' -> '99.9%'. A whole number up to 9,999
    that three digits would change is shown exactly: 1024 'ids' -> '1,024 ids', not '1.02K ids' (as shown_estimate).
    Bytes over a time are bytes too: 4.5e11 'bytes/day' -> '450 GB/day'. One of a thing is singular: 1 'cores' -> '1 core'."""
    if unit.startswith("bytes/"):
        return human(v, "bytes") + unit[len("bytes"):]
    if unit and _sig(v) == "1" and unit[0] not in "/%":
        unit = _one(unit)
    if exact_whole(v) and float(_sig(v)) != v:
        text = f"{int(v):,}" + (" B" if unit == "bytes" else "")
        return text if not unit or unit == "bytes" else (text + unit if unit[0] in "/%" else f"{text} {unit}")
    if unit == "bytes":
        for i, suffix in enumerate(["B", "KB", "MB", "GB", "TB", "PB", "EB"]):
            if v < 1000 or suffix == "EB":
                return f"{_sig(v)} {suffix}"
            v /= 1000
    suffix = ""
    for s in ("K", "M", "B", "T"):
        if abs(v) >= 1000:
            v /= 1000
            suffix = s
    text = _sig(v) + suffix
    if not unit:
        return text
    return text + unit if unit[0] in "/%" else f"{text} {unit}"


def compute(sol):
    """Every assumption and formula as {id, label, kind, value, text, unit, formula?}, in order. Raises ValueError on a bad formula."""
    names, out = dict(BUILTINS), []
    for a in sol["estimation"]["assumptions"]:
        if a["id"] in names:
            raise ValueError(f"{a['id']} is defined twice")
        names[a["id"]] = float(a["value"])
        out.append({"id": a["id"], "label": a["label"], "kind": "assumption", "value": names[a["id"]], "unit": a.get("unit", "")})
    for f in sol["estimation"]["formulas"]:
        if f["id"] in names:
            raise ValueError(f"{f['id']} is defined twice")
        try:
            names[f["id"]] = evaluate(f["formula"], names)
        except (ValueError, ZeroDivisionError, SyntaxError, OverflowError) as e:
            raise ValueError(f"formula {f['id']}: {e}") from None
        if not math.isfinite(names[f["id"]]) or names[f["id"]] <= 0:
            raise ValueError(f"formula {f['id']} gives {names[f['id']]}")
        out.append({"id": f["id"], "label": f["label"], "kind": "formula", "formula": f["formula"], "value": names[f["id"]], "unit": f.get("unit", ""), "aside": f.get("aside", False)})
    for e in out:
        e["text"] = human(e["value"], e["unit"])
    texts = {**BUILTIN_TEXT, **{e["id"]: e["text"] for e in out}}
    plain = {e["id"]: f"{e['value']:g}" for e in out}
    for e in out:
        if e["kind"] == "formula":
            e["worked"] = worked(e["formula"], texts, plain)
    return out


def worked(formula, texts, plain):
    """'new_per_day / DAY' -> '100M links/day ÷ 86,400 s': the sum with its numbers in, for reading. Computed like them."""
    bare = re.sub(r"\*\*\s*([A-Za-z_][A-Za-z0-9_]*)", lambda m: f"** {plain.get(m.group(1), m.group(1))}", formula)  # an exponent has no unit
    shown = re.sub(r"[A-Za-z_][A-Za-z0-9_]*", lambda m: texts.get(m.group(0), m.group(0)), bare)
    return re.sub(r"\s*\*\*\s*", "^", shown).replace(" // ", " ÷ ").replace(" / ", " ÷ ").replace(" * ", " × ")


def render(node, values):
    """Replaces {{id}} in every string of a loaded solution with the computed, readable value."""
    if isinstance(node, str):
        return PLACEHOLDER.sub(lambda m: values[m.group(1)], node)
    if isinstance(node, list):
        return [render(x, values) for x in node]
    if isinstance(node, dict):
        return {k: render(v, values) for k, v in node.items()}
    return node


def strings(node, path=""):
    if isinstance(node, str):
        yield path, node
    elif isinstance(node, list):
        for i, x in enumerate(node):
            yield from strings(x, f"{path}[{i}]")
    elif isinstance(node, dict):
        for k, v in node.items():
            yield from strings(v, f"{path}.{k}" if path else k)


def load_schemas():
    d = CAT / "schema"
    return {n: json.loads((d / f"system-design-{n}.schema.json").read_text()) for n in ("question", "solution", "dossier")}


def tracks():
    return yaml.safe_load((CAT / "topics/system-design.yaml").read_text())


def question_dirs():
    return sorted(p for t in SD.iterdir() if t.is_dir() for p in t.iterdir() if p.is_dir()) if SD.exists() else []


def phases(track="hld"):
    """The five steps of a round of this track: its own file if it has one, otherwise HLD's."""
    own = CAT / f"topics/system-design-phases-{track}.yaml"
    return yaml.safe_load((own if own.exists() else CAT / "topics/system-design-phases.yaml").read_text())


def chapter_html(d):
    """The written chapter of a question folder, or None if its chapter is made from the solution's fields."""
    if not (d / "chapter.html").exists():
        return None
    return (d / "chapter.html").read_text()


def load(d, raw=False):
    """(question, statement, solution or None) of one question folder."""
    q = yaml.safe_load((d / "question.yaml").read_text())
    statement = (d / "statement.md").read_text() if (d / "statement.md").exists() else None
    sol = yaml.safe_load((d / "solution.yaml").read_text()) if (d / "solution.yaml").exists() else None
    return q, statement, sol


def load_dossier(d):
    """What Interview and Learn need beyond the solution, or None."""
    f = d / "dossier.yaml"
    return yaml.safe_load(f.read_text()) if f.exists() else None


def reference_text(chapter):
    """A built chapter as plain text, figures reduced to their captions, for the second interviewer and the report."""
    out = []
    for step in chapter["steps"]:
        html = re.sub(r"<svg\b.*?</svg>", "", step["html"], flags=re.S)
        html = re.sub(r"<(script|style)\b.*?</\1>", "", html, flags=re.S)
        html = re.sub(r"</(p|li|h3|h4|tr|figcaption|div|figure|summary)>", "\n", html)
        html = re.sub(r"</t[dh]>", " | ", html)
        html = re.sub(r"<[^>]+>", "", html)
        for a, b in (("&amp;", "&"), ("&lt;", "<"), ("&gt;", ">"), ("&quot;", '"'), ("&#39;", "'"), ("&nbsp;", " ")):
            html = html.replace(a, b)
        lines = [re.sub(r"[ \t]+", " ", l).strip() for l in html.split("\n")]
        out.append(f"## {step['title']}\n" + "\n".join(l for l in lines if l))
    return "\n\n".join(out)


_MARKED = re.compile(r"\x00([a-z][a-z0-9_]*)\x00((?:\s+[A-Za-z][A-Za-z-]*){1,2})")


def _forms(word):
    """A word and its plural or singular, in lower case: items and item, query and queries."""
    w = word.lower()
    out = {w, w + "s", w + "es"}
    if w.endswith("ies"):
        out.add(w[:-3] + "y")
    elif w.endswith("es"):
        out |= {w[:-2], w[:-1]}
    elif w.endswith("s"):
        out.add(w[:-1])
    if w.endswith("y"):
        out.add(w[:-1] + "ies")
    return out


def unit_repeats(text, entries):
    """An estimate is shown with its unit, so the words written after its placeholder must not say the unit again: '{{qps}}
    requests' builds as '133 requests/s requests', and '{{flagged}} severe items' as '4 items/day severe items'. The one or
    two words right after a placeholder are read, in the built text (tags dropped), against every word of the estimate's
    unit and its shown value, singular or plural. Returns one message for each repeat."""
    # A one-letter unit (s) is matched as it is, since its plural would be any two-letter word.
    words = {e["id"]: {f for w in re.findall(r"[A-Za-z]+", f"{e.get('unit', '')} {e['text']}") for f in (_forms(w) if len(w) > 1 else {w})} for e in entries}
    shown = {e["id"]: e["text"] for e in entries}
    plain = PLACEHOLDER.sub(lambda m: f"\x00{m.group(1)}\x00", text)
    plain = re.sub(r"</?(?:b|strong|em|i|code|span)\b[^>]*>", " ", plain)  # inside a sentence
    plain = re.sub(r"<[^>]+>", " | ", plain)  # a cell, an item or a paragraph ends the sentence
    out = []
    for m in _MARKED.finditer(plain):
        name, after = m.group(1), m.group(2).split()
        hit = next((w for w in after if w.lower() in words.get(name, ())), None)
        if hit:
            out.append(f"'{{{{{name}}}}} {' '.join(after)}' builds as '{shown[name]} {' '.join(after)}': "
                       f"the estimate already carries its unit, so '{hit}' says it twice")
    return out


def unit_problems(d, sol, dossier):
    """unit_repeats over what a question publishes with its estimates in: the chapter, the figures and the dossier."""
    try:
        entries = compute(sol)
    except ValueError:
        return []
    sources = []
    if (d / "chapter.html").exists():
        sources.append(("chapter.html", (d / "chapter.html").read_text()))
    if qf.written(d):
        sources += [(f"figures.yaml {fig['id']}{where and '.' + where}", t) for fig in qf.figures(d) for where, t in strings({k: v for k, v in fig.items() if k != "id"})]
    else:
        sources += [(f"solution.yaml {where}", t) for where, t in strings(sol)]
    if dossier:
        sources += [(f"dossier.yaml {where}", t) for where, t in strings(dossier)]
    return [f"{where}: {problem}" for where, t in sources for problem in unit_repeats(t, entries)]


def check_dossier(dossier, sol, schema, statement, track="hld"):
    """The failures of one dossier.yaml, which only a question with a solution may have."""
    fails = []
    if sol is None:
        return ["dossier.yaml needs a solution.yaml: the interviewer judges against it"]
    errs = sorted(jsonschema.Draft202012Validator(schema).iter_errors(dossier), key=lambda e: list(e.path))
    for e in errs[:6]:
        fails.append(f"dossier.yaml {'.'.join(map(str, e.path))}: {qf.schema_message(e, 120)}")
    if errs:
        return fails
    dims = [r["dimension"] for r in dossier["rubric"]]
    want = RUBRIC.get(track, RUBRIC["hld"])
    if sorted(dims) != sorted(want):
        fails.append(f"rubric: one row for each of the six dimensions of a {track} round: {', '.join(want)}")
    levels = [h["level"] for h in dossier["hints"]]
    if levels != list(range(1, len(levels) + 1)):
        fails.append(f"hints: levels must run 1, 2, 3… (got {levels})")
    ids = [a["id"] for a in dossier["approaches"]] + [w["id"] for w in dossier["wrongApproaches"]]
    if len(ids) != len(set(ids)):
        fails.append("approaches and wrongApproaches: ids must be unique")
    if sum(1 for a in dossier["approaches"] if a.get("strong")) != 1:
        fails.append("approaches: exactly one is marked strong")
    # Numbers come from the estimates, as in the solution; this catches a name that isn't one.
    names = {n["id"] for n in compute(sol)}
    for where, t in strings(dossier):
        for name in PLACEHOLDER.findall(t):
            if name not in names:
                fails.append(f"dossier.yaml {where}: {{{{{name}}}}} is not an estimate")
        m = OUTSIDE.search(t)
        if m:
            fails.append(f"dossier.yaml {where}: mentions or links an outside site ({m.group(0)})")
    low = statement.lower() if statement else ""
    for phrase in dossier["neverReveal"]:
        if phrase.lower() in low:
            fails.append(f"neverReveal: {phrase!r} is in the statement, so it can't be held back")
    return fails


def check(d, schemas, taxonomy, dsa_ids, show=False, built=False):
    """Returns the failures of one question folder (an empty list means it passes)."""
    fails = []

    def ok(cond, msg):
        if not cond:
            fails.append(msg)

    try:
        q, statement, sol = load(d, raw=True)
    except (OSError, yaml.YAMLError) as e:
        return [f"cannot read: {e}"]
    errs = sorted(jsonschema.Draft202012Validator(schemas["question"]).iter_errors(q), key=lambda e: list(e.path))
    for e in errs[:5]:
        ok(False, f"question.yaml {'.'.join(map(str, e.path))}: {qf.schema_message(e, 120)}")
    if errs:
        return fails
    ok(q["id"] == d.name, f"id {q['id']} must be the folder name {d.name}")
    ok(q["track"] == d.parent.name, f"track {q['track']} must be the folder {d.parent.name}")
    ok(q["track"] in taxonomy, f"unknown track {q['track']}")
    ok(q["category"] in taxonomy.get(q["track"], {}).get("categories", {}), f"category {q['category']} is not in track {q['track']}")
    ok(q["id"] not in dsa_ids, f"id {q['id']} is already a DSA question")
    ok(q["id"].startswith(q["track"] + "-"), f"id {q['id']} must start with {q['track']}-")
    ok("(" not in q["title"], "title has a parenthesis: other names go in knownAs")

    ok(statement is not None, "statement.md missing")
    if statement is not None:
        words = len(statement.split())
        ok(25 <= words <= 220, f"statement is {words} words (25 to 220)")
    texts = [("title", q["title"])] + [("knownAs", k) for k in q.get("knownAs", [])] + ([("statement", statement)] if statement else [])

    if story.is_story(d):
        # Written as a story: its own files and checks (story.py), and nothing of a chapter's. A Build question's also needs its
        # blueprint and reference, so lld_build.py runs them.
        if not (d / "build.yaml").exists():
            ok(q["track"] in SOLUTION_TRACKS, f"track {q['track']} has no solution format yet")
            fails.extend(story.problems(d, q["track"], built=built))
        sol = None

    if sol is not None:
        ok(q["track"] in SOLUTION_TRACKS, f"track {q['track']} has no solution format yet")
        errs = sorted(jsonschema.Draft202012Validator(schemas["solution"]).iter_errors(sol), key=lambda e: list(e.path))
        for e in errs[:6]:
            ok(False, f"solution.yaml {'.'.join(map(str, e.path))}: {qf.schema_message(e, 120)}")
        if not errs:
            listed = sum(1 for f in sol["estimation"]["formulas"] if not f.get("aside"))
            ok(listed <= 32, f"solution.yaml estimation.formulas: {listed} are listed sums, at most 32; the rest are aside")
        if not errs and qf.written(d):
            # The figures are figures.yaml's: none stay in solution.yaml, and the chapter names them by id.
            for key in ("highLevel", "figures"):
                ok(key not in sol, f"solution.yaml {key}: the figures are in figures.yaml, so solution.yaml keeps none")
            for word in qf.older_words((d / "chapter.html").read_text() if (d / "chapter.html").exists() else ""):
                ok(False, f"chapter.html: {word} is the older file's word; name the figure with data-figure")
            fails.extend(qf.problems(d, {"estimates": [e["id"] for e in compute(sol)]}, q["track"]))
        elif not errs:
            ok("highLevel" in sol, "solution.yaml highLevel: the whole system and its flows, or a figures.yaml")
        if not errs and not fails:
            direct = qf.figures(d) if qf.written(d) else None
            fails.extend(check_solution(sol, show, chapter_html(d), q["track"], direct))
            texts += list(strings(sol))
    # A Build question's dossier is the blueprint's, and lld_build.py checks it.
    try:
        dossier = None if (d / "build.yaml").exists() else load_dossier(d)
    except yaml.YAMLError as e:
        return fails + [qf.yaml_message(d / "dossier.yaml", e)]
    if dossier is not None:
        fails.extend(check_dossier(dossier, sol, schemas["dossier"], statement, q["track"]))
        if qf.written(d) and sol is not None:
            fails.extend(qf.dossier_problems(dossier, d))
    if sol is not None and not fails:
        fails.extend(unit_problems(d, sol, dossier))
    for where, t in texts:
        m = OUTSIDE.search(t)
        ok(not m, f"{where}: mentions or links an outside site ({m.group(0) if m else ''})")
        ok(not MATH.search(t), f"{where}: math markup; write plain text or backticks")
    return fails


def ragged_tables(html):
    """The first header of each table in the chapter whose rows don't all hold the same number of cells, colspan counted:
    a label row spanning too few columns, or a header missing the corner cell over the row names."""
    def width(row):
        return sum(int(m.group(1)) if (m := re.search(r'colspan="(\d+)"', attrs)) else 1 for attrs in re.findall(r"<t[hd]\b([^>]*)>", row))
    bad = []
    for table in re.findall(r"<table\b[^>]*>(.*?)</table>", html, re.S):
        rows = re.findall(r"<tr\b[^>]*>(.*?)</tr>", table, re.S)
        if len({width(r) for r in rows}) > 1:
            bad.append(re.sub(r"<[^>]+>", " ", rows[0]).split()[:4])
    return bad


def check_solution(sol, show=False, chapter=None, track="hld", written_figures=None):
    fails = []

    def ok(cond, msg):
        if not cond:
            fails.append(msg)

    try:
        entries = compute(sol)
    except ValueError as e:
        return [f"estimation: {e}"]
    if chapter is not None and (ragged := ragged_tables(chapter)):
        return [f"a table's rows don't all have its header's number of cells: {' '.join(h)}…" for h in ragged]
    if show:
        for e in entries:
            print(f"      {e['id']:<18} {e['text']:<16} {e.get('formula', '')}")
    if written_figures is not None:
        if chapter is None:
            return ["chapter.html is missing: a solution is a written chapter"]
        return sd_chapter.problems(chapter, sol, entries, OUTSIDE, MATH, track, written_figures)
    values = {e["id"]: e["text"] for e in entries}
    if chapter is None:
        return ["chapter.html is missing: a solution is a written chapter"]
    chapter_numbers = " ".join(PLACEHOLDER.findall(chapter))
    bar_values = " ".join(b["value"] for f in sol.get("figures", {}).values() if f["kind"] == "bars" for b in f["bars"])
    used = " ".join(f["formula"] for f in sol["estimation"]["formulas"]) + " " + " ".join(m for _, s in strings(sol) for m in PLACEHOLDER.findall(s)) + " " + chapter_numbers + " " + bar_values
    for a in sol["estimation"]["assumptions"]:
        ok(re.search(rf"\b{a['id']}\b", used), f"assumption {a['id']} is used by no formula or sentence")
    for where, t in strings(sol):
        for m in PLACEHOLDER.finditer(t):
            ok(m.group(1) in values, f"{where}: {{{{{m.group(1)}}}}} is not an assumption or formula")
    ok(len({e["id"] for e in entries}) == len(entries), "duplicate estimation ids")

    nodes = {n["id"]: n for n in sol["highLevel"]["diagram"]["nodes"]}
    ok(len(nodes) == len(sol["highLevel"]["diagram"]["nodes"]), "duplicate node ids")
    edges = set()
    for e in sol["highLevel"]["diagram"]["edges"]:
        ok(e["from"] in nodes and e["to"] in nodes, f"edge {e['from']} -> {e['to']} names a component that is not in the diagram")
        ok(e["from"] != e["to"], f"edge {e['from']} -> itself")
        edges.add(frozenset((e["from"], e["to"])))
    touched = {x for e in edges for x in e}
    for n in nodes:
        ok(n in touched, f"component {n} has no edge")
    ok(len({f["title"] for f in sol["highLevel"]["flows"]}) == len(sol["highLevel"]["flows"]), "two flows have the same title")
    for flow in sol["highLevel"]["flows"]:
        name = f"flow '{flow['title'][:30]}'"
        for m in flow["messages"]:
            a, b = m["from"], m.get("to") or m["from"]
            ok(a in nodes and b in nodes, f"{name}: {a} -> {b} names a component that is not in the diagram")
            if a != b and a in nodes and b in nodes:
                ok(frozenset((a, b)) in edges, f"{name}: {a} -> {b} has no edge in the diagram")
    fails.extend(sd_chapter.problems(chapter, sol, entries, OUTSIDE, MATH, track))
    return fails


def main():
    schemas, taxonomy = load_schemas(), tracks()
    dsa_ids = {p.name for p in (CAT / "questions/dsa").iterdir()}
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    dirs = [d for d in question_dirs() if not want or d.name in want]
    seen, total, with_solution = {}, 0, 0
    for d in dirs:
        fails = check(d, schemas, taxonomy, dsa_ids, show="--show" in sys.argv, built=bool(want))
        if d.name in seen:
            fails.append(f"id also used in {seen[d.name]}")
        seen[d.name] = d.parent.name
        has = (d / "solution.yaml").exists() or story.is_story(d)
        with_solution += has
        print(f"{'FAIL' if fails else 'ok  '} {d.parent.name}/{d.name}" + ("" if has else "  (statement only)"))
        for f in fails:
            print(f"     - {f}")
        total += bool(fails)
    print(f"\nsystem design: {len(dirs)} questions, {with_solution} with a solution, {total} failing")
    sys.exit(1 if total else 0)


if __name__ == "__main__":
    main()
