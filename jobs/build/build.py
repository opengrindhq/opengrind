"""Builds the catalog into static files for the Worker to serve.

    python jobs/build/build.py [out-dir] [--only=sql]     (default: dist/; --only=sql builds just the SQL questions, for the Mac app's tests)
    python jobs/build/build.py out-dir --ids=a,b          (just those questions, any kind, with the small files; for `opengrind check-questions`)
    python jobs/build/build.py out-dir --jobs=N           (N processes build the questions; default OPENGRIND_BUILD_JOBS, else every core. The files are the same for any N)

dist/
  manifest.json        catalog version, build time, the git commit it was built from, and a sha256 for every file
  index.json           every question's listing fields, for Explore and search
  topics.json          the taxonomy
  companies.json       company ids, names and aliases
  lists.json           every list; a company list carries its rule, and its members come from the Publisher
  q/<id>.json          everything about one question, large-test inputs included
  system-design.json   the System Design tracks and a listing of its questions (kept out of index.json)
  sql.json             a listing of the SQL questions, also kept out of index.json
  q/<id>.json          also one System Design question, with its estimates computed; the ids never collide
  q/<id>.json          also one SQL question, with its datasets and the expected table of each
  rooms.json           a listing of the Behavioural and Fundamentals questions, kept out of index.json
  q/<id>.json          also one story or one card: its question.yaml with the statement
  codebase.json        a listing of the Codebase questions, kept out of index.json
  q/<id>.json          also one Codebase question: its phases, starting project, tests (large ones built here) and what the room holds back;
                       an app task's (jobs/verify/apps.py page) has its start in each framework, with the test files

A DSA, System Design, Build or SQL question's file ends in `board`: what the board engine reads.
"""
import hashlib, importlib.util, json, multiprocessing, os, re, sqlite3, subprocess, sys
from concurrent.futures import ProcessPoolExecutor
from datetime import datetime, timezone
from pathlib import Path

import yaml

# Every module the build loads reads YAML with yaml.safe_load: libyaml's parser, where it is installed, reads the same documents
# several times faster (jobs/verify/rooms.py and others already use it).
if hasattr(yaml, "CSafeLoader"):
    yaml.safe_load = lambda stream: yaml.load(stream, Loader=yaml.CSafeLoader)

ROOT = Path(__file__).resolve().parents[2]
CAT = ROOT / "catalog"
ONLY_SQL = "--only=sql" in sys.argv
# None builds everything.
IDS = next((set(filter(None, a.split("=", 1)[1].split(","))) for a in sys.argv[1:] if a.startswith("--ids=")), None)
JOBS = int(next((a.split("=", 1)[1] for a in sys.argv[1:] if a.startswith("--jobs=")), None) or os.environ.get("OPENGRIND_BUILD_JOBS") or os.cpu_count() or 1)
_args = [a for a in sys.argv[1:] if not a.startswith("--")]
OUT = Path(_args[0]) if _args else ROOT / "dist"


def load_module(path, name):
    spec = importlib.util.spec_from_file_location(name, path)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


rng = load_module(CAT / "schema/rng.py", "rng")
sd = load_module(ROOT / "jobs/verify/system_design.py", "system_design")
lld = load_module(ROOT / "jobs/verify/lld_build.py", "lld_build")
sys.path.insert(0, str(ROOT / "jobs/verify"))
import codebase as cb  # noqa: E402
import apps  # noqa: E402
import figure_convert as fc  # noqa: E402
import figure_format as ff  # noqa: E402
import runs as stored_runs  # noqa: E402
sheet = load_module(ROOT / "mac/tools/board-bench/sheet.py", "sheet")
LIBRARY = sheet.load_library()


def warm(dirs):
    """Records the runs of many questions at once, so board_of finds them done."""
    stored_runs.prefetch(dirs, lambda d: sheet.facts(d, LIBRARY), processes=JOBS)


def text(path):
    return path.read_text() if path.exists() else None


def checker_for_the_app(source, signature):
    """A checker is written to get the arguments by name (args["alice_sizes"]); the app runs it with the passed
    arguments as a list, in signature order. The built checker accepts both, so it judges the same in CI and in the app."""
    # A class test's arguments are its calls and their inputs, which the app passes in that order.
    names = ["calls", "inputs"] if signature["kind"] == "class" else [p["name"] for p in signature["params"] if p.get("passed", True)]
    return source.rstrip() + f"""


_check_by_name = check
_ARG_NAMES = {json.dumps(names)}


def check(args, expected, actual):
    if isinstance(args, (list, tuple)):
        args = dict(zip(_ARG_NAMES, args))
    return _check_by_name(args, expected, actual)
"""


def number(value):
    """A computed estimate as JSON writes it: a whole number without its .0."""
    return int(value) if isinstance(value, float) and value.is_integer() and abs(value) < 2 ** 53 else value


shown_estimate = sd.shown_estimate


def board_of(q_dir, numbers=None):
    """What the board engine reads for one question: the sheet's facts, worked out here once; the stored
    figures converted to format 1; and the estimates the evaluator computed, by id. A figure the format refuses stops the
    build, so the page never holds one the engine would refuse."""
    figures = fc.question_figures(q_dir)
    context = fc.question_context(q_dir, figures)
    for f in figures:
        refused = ff.problems(f, context)
        if refused:
            sys.exit(f"{q_dir.name}: its figure {f['id']} converts to one the format refuses: {refused[0]}")
    facts = sheet.facts(q_dir, LIBRARY, runs=True)
    figures = fc.in_view(figures, (facts["example"] or {}).get("id"))
    board = {"format": 1, "facts": facts}
    if figures:
        board["figures"] = figures
    # The runs of a DSA function or class question's solutions on its own tests, recorded here. A recorded run that breaks a
    # rule of the formats is left out and said; the verify jobs fail on it, and one such run never stops a publish.
    got = stored_runs.runs_of(q_dir, facts) if facts["kind"] in ("function", "class") else None
    if got:
        for fault in got["faults"]:
            print(f"{q_dir.name}: a run is left out: {fault}", file=sys.stderr)
        if got["runs"]:
            board["runs"] = got["runs"]
    if numbers:
        # The number for charts and bound values; the page's text, unit and all, for words (figure.json placeholders.estimates).
        board["values"] = {"estimates": {n["id"]: shown_estimate(n["value"]) for n in numbers},
                           "estimateTexts": {n["id"]: n["text"] for n in numbers}}
    return board


# Where a coding question's text places one of its figures: a line of its own (docs/catalog-format.md, "A coding question's figures").
PLACED = re.compile(r'^[ \t]*<figure data-figure="([a-z][a-z0-9-]*)"></figure>[ \t]*\n?', re.M)


def facts_for(q_dir, facts, test):
    """The sheet's facts with the test a figure names as the example in view, so its in. and out read that test."""
    if not test or (facts.get("example") or {}).get("id") == test:
        return facts
    examples = q_dir / "tests/examples.json"
    for t in json.loads(examples.read_text()) if examples.exists() else []:
        if t.get("id") == test:
            return {**facts, "example": {"id": test, "args": t.get("args") or t.get("input"), "out": t.get("expected")}}
    return facts


def drawn_figures(q_dir, board, statement, editorial):
    """A DSA or SQL question's figures, written in the format (figures.yaml), drawn as the reading page shows them: each one
    statement.md or editorial.md places, in the board's own engine and look, as {id, svg, caption, alt, drawn, at}, with steps
    when it steps (a run's figure at every step of the run, or a figure's reveal groups), and opens "start" for a run. at says
    which text places it: statement (shown with the question) or solution. A figure placed nowhere is left out: Learn's board
    still has it."""
    import written_figures as wf
    placed = {fid: "statement" for fid in PLACED.findall(statement or "")}
    for fid in PLACED.findall(editorial or ""):
        placed.setdefault(fid, "solution")
    out = []
    written = {f["id"]: f for f in fc.question_figures(q_dir)}
    for fid, at in placed.items():
        fig = written.get(fid)
        if fig is None:
            sys.exit(f"{q_dir.name}: its text places figure {fid}, which figures.yaml doesn't have")
        label = fig.get("caption") or fig.get("title") or fid
        if (fig.get("data") or {}).get("run"):
            got = wf.sketch_run(board, fig, label=label)
        else:
            got = wf.sketch({"look": "sketch", **fig}, label=label, facts=facts_for(q_dir, board["facts"], (fig.get("data") or {}).get("test")))
        if not got.get("svg"):
            sys.exit(f"{q_dir.name}: figure {fid} can't be drawn: {'; '.join(got.get('problems') or [])}")
        stages = got.get("stages") or []
        out.append({"id": fid, "kind": "drawn", "svg": got["svg"], "caption": fig.get("caption") or "", "alt": fig.get("alt") or "", "drawn": True,
                    "at": at, **({"steps": len(stages)} if len(stages) > 1 else {}),
                    **({"opens": "start"} if (fig.get("data") or {}).get("run") else {})})
    return out


def placed_apart(figures, editorial):
    """A coding question's drawn pictures and placed text, kept apart from the fields an app released before them reads
    (docs/catalog-format.md, "A coding question's figures"): figures loses every picture the build drew, the statement's
    too, since that app would strip its letters and colours; editorial loses its figure lines. The pictures and the text
    that places the solution's go in placedFigures and editorialPlaced. With neither, figures and editorial as they are."""
    placed = [f for f in figures or [] if f.get("kind") == "drawn"]
    apart = {"figures": [f for f in figures if f.get("kind") != "drawn"], "placedFigures": placed} if placed else {"figures": figures}
    if not PLACED.search(editorial or ""):
        return {**apart, "editorial": editorial}
    return {**apart, "editorial": re.sub(r"\n{3,}", "\n\n", PLACED.sub("", editorial)).strip() + "\n", "editorialPlaced": editorial}


def build_question(q_dir):
    q = yaml.safe_load((q_dir / "question.yaml").read_text())
    sol = yaml.safe_load((q_dir / "solutions/solutions.yaml").read_text())
    board = board_of(q_dir)
    statement = text(q_dir / "statement.md")
    editorial = text(q_dir / "solutions/editorial.md")
    if fc.qf.written(q_dir):
        # Figures written in the format: drawn here by the board's own engine, a run's figure at every step of it.
        figures = drawn_figures(q_dir, board, statement, editorial)
        statement = PLACED.sub("", statement or "").strip() + "\n"
    else:
        figures = yaml.safe_load(text(q_dir / "figures.yaml") or "[]") or []
        for f in figures:
            if f["kind"] == "svg":
                f["svg"] = (q_dir / f.pop("file")).read_text()
    examples = json.loads((q_dir / "tests/examples.json").read_text())
    hidden = json.loads((q_dir / "tests/hidden.json").read_text())
    gen = load_module(q_dir / "tests/large.py", f"large_{q['id']}") if (q_dir / "tests/large.py").exists() else None
    for t in hidden:
        if "generator" in t:
            t["args"] = getattr(gen, t["generator"])(rng.Rng(t["seed"]))
    for a in sol["approaches"]:
        a["code"] = {lang: (q_dir / "solutions" / f).read_text() for lang, f in a["code"].items()}
    for w in sol["wrongApproaches"]:
        w["code"] = (q_dir / "wrong" / w["code"]).read_text()
    if q.get("compare", {}).get("mode") == "checker":
        q["compare"]["checkerCode"] = checker_for_the_app((q_dir / q["compare"]["checker"]).read_text(), q["signature"])
    full = {
        **q,
        "status": "reviewed" if q.get("provenance", {}).get("reviewer") else ("reported" if q.get("stub") else "verified"),
        "statement": statement,
        "learn": text(q_dir / "learn.md"),
        "interview": yaml.safe_load(text(q_dir / "interview.yaml") or "null"),
        "solutions": sol,
        **placed_apart(figures, editorial),
        "tests": {"examples": examples, "hidden": hidden},
    }
    full["board"] = board
    listing = {k: full.get(k) for k in ("id", "title", "summary", "knownAs", "domain", "difficulty", "topics", "status", "related")}
    # Which rooms a question has, from which files it ships: nothing is flagged by hand. Practice always; Learn and
    # Interview only with their content. (A Reported question has none: the app doesn't open it at all.)
    listing["modes"] = [] if full["status"] == "reported" else ["practice"] + [
        m for m, content in (("learn", full["learn"]), ("interview", full["interview"])) if content]
    return full, listing


def build_system_design(q_dir):
    """One System Design question: its files, with every {{estimate}} in the solution replaced by the computed value."""
    q, statement, sol = sd.load(q_dir)
    full = {**q, "domain": "system-design", "statement": statement, "solution": None}
    numbers = None
    if sd.story.is_story(q_dir):
        # Written as a story: the story for the new readers, and today's chapter made from it for the readers that know only
        # chapters. Its lesson and interview are part of the story (the check refuses one without them), so all three rooms open.
        full["story"], full["chapter"], numbers = sd.story.build(q_dir, q)
        given = sd.story.load(q_dir)["numbers"] or {}
        sums = [{k: v for k, v in s.items() if k != "how"} for s in given.get("sums") or []]   # how is the page's
        full["solution"] = {"estimation": {"assumptions": given.get("given") or [], "formulas": sums,
                                           "results": full["story"]["numbers"]}}
        full["board"] = board_of(q_dir, numbers)
        listing = {**{k: q.get(k) for k in ("id", "title", "knownAs", "track", "category", "difficulty")},
                   "hasSolution": True, "modes": ["practice", "learn", "interview"]}
        return full, listing
    if sol:
        numbers = sd.compute(sol)
        sol = sd.render(sol, {n["id"]: n["text"] for n in numbers})
        full["chapter"] = sd.sd_chapter.build(sd.chapter_html(q_dir), sol, numbers, sd.phases(q["track"]),
                                               sd.qf.figures(q_dir) if sd.qf.written(q_dir) else None)
        sol["estimation"]["results"] = [{k: n[k] for k in ("id", "label", "kind", "value", "text", "unit", "formula", "worked") if k in n} for n in numbers]
        full["solution"] = sol
    # What Interview and Learn read. Like DSA, the rooms follow from the files: nothing is flagged by hand.
    dossier = sd.load_dossier(q_dir)
    if dossier and sol:
        dossier = sd.render(dossier, {n["id"]: n["text"] for n in numbers})
        for c in dossier["clarifications"]:
            c.setdefault("volunteer", False)
        dossier["referenceDesign"] = sd.reference_text(full["chapter"])
        dossier["commonMistakes"] = sol["commonMistakes"]
        dossier["vocabulary"] = sol["vocabulary"]
        full["dossier"] = dossier
    full["board"] = board_of(q_dir, numbers)
    listing = {
        **{k: q.get(k) for k in ("id", "title", "knownAs", "track", "category", "difficulty")},
        "hasSolution": sol is not None,
        "modes": ["practice", "learn", "interview"] if dossier and sol else ["practice"],
    }
    return full, listing


def build_lld(q_dir):
    """One Build question: its blueprint, its stages' tests in one list, and the reference design's files."""
    q = yaml.safe_load((q_dir / "question.yaml").read_text())
    b = lld.blueprint(q_dir)
    tests = {"examples": [], "hidden": []}
    for stage, (examples, hidden) in lld.stage_tests(q_dir, [s["id"] for s in b["stages"]]).items():
        tests["examples"] += [{**t, "stage": stage} for t in examples]
        tests["hidden"] += [{**t, "stage": stage} for t in hidden]
    projects = lld.projects(q_dir, b["signature"]["name"])
    reference = {"id": "reference", "name": "Reference design", "idea": b["design"]["overview"], "optimal": True,
                 "code": {lang: files[entry] for lang, (entry, files) in projects.items()},
                 "files": {lang: files for lang, (_, files) in projects.items()}}
    full = {
        **q,
        "domain": "build",
        "statement": (q_dir / "statement.md").read_text(),
        "summary": b["summary"],
        "topics": {"primary": f"{q['track']}/{q['category']}"},
        "status": "reviewed" if q.get("provenance", {}).get("reviewer") else "verified",
        "formats": b["formats"],
        "signature": b["signature"],
        "compare": b["compare"],
        "limits": b["limits"],
        "hints": b.get("hints") or [],
        "build": {k: b[k] for k in ("scenario", "requirements", "stages", "twists", "design")},
        "tests": tests,
        "solutions": {"approaches": [reference], "wrongApproaches": []},
        "editorial": text(q_dir / "solutions/editorial.md"),
    }
    # The solution as a chapter: one run of parts for each format, drawn and filled in here. A question
    # without one has no solution yet, and the app says so.
    chapter, numbers = lld.chapter_html(q_dir), None
    told = sd.story.is_story(q_dir)
    if told:
        # Written as a story: the story, the chapter of each format made from it, and the rooms' dossier from the same files.
        blueprint = lld.story_blueprint(q_dir, b, projects)
        full["story"], chapter, numbers = sd.story.build(q_dir, q, blueprint)
        full["chapter"] = lld.lld_story.chapter(full["story"], chapter["steps"], b, lld.topics())
    elif chapter is not None:
        full["chapter"] = lld.lld_chapter.build(chapter, b, {lang: files for lang, (_, files) in projects.items()}, lld.topics(),
                                                  lld.qf.figures(q_dir) if lld.qf.written(q_dir) else None)
    # Interview and Learn: a dossier beside the chapter opens them, as in System Design. The chapter goes along as
    # plain text, one for each format, for the second interviewer and the report; the voices never get it.
    dossier = (lld.lld_story.dossier(sd.story.load(q_dir)["outline"], full["story"], blueprint, lld.qf.figures(q_dir)) if told
               else lld.load_dossier(q_dir))
    if dossier and chapter is not None:
        for c in dossier["clarifications"]:
            c.setdefault("volunteer", False)
        dossier["referenceDesign"] = {fmt: sd.reference_text({"steps": [{"title": p["title"], "html": p["html"]} for p in v["parts"]]})
                                      for fmt, v in full["chapter"].items()}
        full["dossier"] = dossier
    full["board"] = board_of(q_dir, numbers)
    listing = {
        **{k: q.get(k) for k in ("id", "title", "knownAs", "track", "category", "difficulty")},
        "hasSolution": chapter is not None,
        "modes": ["practice", "learn", "interview"] if "dossier" in full else ["practice"],
        "formats": b["formats"],
        "summary": b["summary"],
    }
    return full, listing


def build_codebase(q_dir):
    """One Codebase question; formats/page.schema.json says what each part is for. A large test's calls and inputs
    are built here from its generator and seed and stored compressed ({deflate, bytes}), so they never sit in the repository and
    the app inflates them before a run. What the room holds back goes under heldBack, which the Publisher serves as its own file,
    t/<hash>, beside the hidden tests: the bugs, the explain keys, the reference, the chapter, the dossier, and each wrong
    version's idea and tests. The patches in fixes/ and the code in wrong/ are the verifier's only and never ship."""
    c = cb.Question(q_dir)
    c.read()
    b = c.b
    built = {t["id"]: t["args"] for t in c.expanded()}
    tests = {"examples": [], "hidden": []}
    for phase, (examples, hidden) in c.tests.items():
        tests["examples"] += [{**t, "phase": phase} for t in examples]
        tests["hidden"] += [{**{k: v for k, v in t.items() if k not in ("generator", "seed")}, "args": cb.runner.pack(built[t["id"]]), "phase": phase}
                            if cb.is_large(t) else {**t, "phase": phase} for t in hidden]
    reference = {"code": {lang: code[entry] for lang, (entry, code) in c.reference.items()},
                 "files": {lang: code for lang, (_, code) in c.reference.items()}}
    q = {k: v for k, v in c.q.items() if k not in ("task", "technique")}
    phases = [{**p, "kind": cb.kind_of(p)} for p in b["phases"]]
    held = {
        "bugs": [{**bug, "phase": c.bug_phase[bug["id"]]} for bug in b["bugs"]],
        "explain": [{"id": x["id"], "phase": p, "key": x["key"]} for p, questions in c.explain.items() for x in questions],
        "reference": reference,
        # Each naive version's idea and the tests that catch it, without its code: what the report counts as traps hit in runs.
        "wrong": [{"id": w["id"], "idea": w["idea"], "caughtBy": w["caughtBy"]} for w in b.get("wrong", [])],
    }
    chapter = text(q_dir / "chapter.html")
    if chapter is not None:
        held["chapter"] = cb.codebase_chapter.build(chapter, {**b, "phases": phases}, reference["files"])
    dossier = yaml.safe_load(text(q_dir / "dossier.yaml") or "null")
    if dossier:
        held["dossier"] = dossier
    # What the markers in the texts stand for in each language: on the page for the brief, and in the held-back file for the rest.
    names = cb.codebase_names.page_names(b)
    held["names"] = names
    full = {
        **q,
        "domain": "codebase",
        "statement": c.statement,
        "topics": {"primary": f"{q['track']}/{q['topic']}"},
        "status": "verified",
        "formats": b["formats"],
        "signature": c.signature(),
        "compare": b["compare"],
        "limits": b["limits"],
        "codebase": {
            "phases": phases,
            "start": {lang: {"entry": entry, "files": code} for lang, (entry, code) in c.start.items()},
            "explain": [{"id": x["id"], "phase": p, "question": x["question"]} for p, questions in c.explain.items() for x in questions],
            "names": names,
        },
        "tests": tests,
        "heldBack": held,
    }
    listing = {
        **{k: q.get(k) for k in ("id", "title", "summary", "track", "topic", "difficulty")},
        "formats": b["formats"],
        "hasSolution": chapter is not None,
        "modes": ["practice", "interview"] if dossier else ["practice"],   # the room follows from the files, as for Build
    }
    return full, listing


PAGE_SCHEMA = None


def served_page_problems(full):
    """A built page as the Publisher serves it (hidden tests and held-back material taken out) against formats/page.schema.json.
    Run on Build and Codebase pages, so the build and the format can't drift apart."""
    global PAGE_SCHEMA
    import jsonschema
    if PAGE_SCHEMA is None:
        PAGE_SCHEMA = jsonschema.Draft202012Validator(json.loads((ROOT / "formats/page.schema.json").read_text()))
    page = {k: v for k, v in full.items() if k != "heldBack"}
    if isinstance(page.get("tests"), dict):
        page["tests"] = {k: v for k, v in page["tests"].items() if k != "hidden"}
    return [f"{full['id']}: its page breaks formats/page.schema.json at {'.'.join(map(str, e.absolute_path)) or 'the top'}: {e.message[:160]}"
            for e in PAGE_SCHEMA.iter_errors(page)][:3]


def example_tables(schema, dataset):
    """The rows an example's INSERT statements put in each table, in creation order, for the statement to show."""
    conn = sqlite3.connect(":memory:")
    conn.executescript(schema)
    conn.executescript(dataset)
    out = []
    for (name,) in conn.execute("select name from sqlite_master where type = 'table' and name not like 'sqlite_%' order by rowid").fetchall():
        cur = conn.execute(f'select * from "{name}" order by rowid')
        out.append({"name": name, "columns": [d[0] for d in cur.description], "rows": [list(r) for r in cur.fetchall()]})
    return out


def schema_tables(schema):
    """Each table's columns as the statement draws them: the engine says what they are, the schema's own comment what they mean."""
    conn = sqlite3.connect(":memory:")
    conn.executescript(schema)
    notes = {}
    table = None
    for line in schema.splitlines():
        opened = re.match(r"\s*CREATE TABLE\s+\"?(\w+)", line, re.I)
        if opened:
            table = opened.group(1)
            continue
        said = re.match(r"\s*\"?(\w+)\"?\b.*?--\s*(.+?)\s*$", line)
        if said and table:
            notes[(table, said.group(1))] = said.group(2)
    out = []
    for (name,) in conn.execute("select name from sqlite_master where type = 'table' and name not like 'sqlite_%' order by rowid").fetchall():
        keys = {row[3]: f"FOREIGN KEY to {row[2]}.{row[4]}" for row in conn.execute(f'pragma foreign_key_list("{name}")')}
        unique = set()
        for index in conn.execute(f'pragma index_list("{name}")').fetchall():
            if index[2] and index[3] == "u":
                cols = [c[2] for c in conn.execute(f'pragma index_info("{index[1]}")')]
                if len(cols) == 1:
                    unique.add(cols[0])
        columns = []
        for _, column, kind, not_null, _, pk in conn.execute(f'pragma table_info("{name}")').fetchall():
            says = ["PRIMARY KEY"] if pk else []
            if not_null:
                says.append("NOT NULL")
            if column in unique:
                says.append("UNIQUE")
            if column in keys:
                says.append(keys[column])
            entry = {"name": column, "type": kind}
            if says:
                entry["constraints"] = ", ".join(says)
            if (name, column) in notes:
                entry["note"] = notes[(name, column)]
            columns.append(entry)
        out.append({"name": name, "columns": columns})
    return out


def build_sql(q_dir):
    """One SQL question, shaped like a DSA one wherever the shapes coincide, so the question page, solutions and rooms
    read it as they read any other: a test's `args` is its dataset's INSERT statements, an approach's `code` is
    `{"sql": …}`. What is new is `sql`: the tables the candidate sees and how a result is judged."""
    q = yaml.safe_load((q_dir / "question.yaml").read_text())
    for key in ("output", "compare", "limits", "dialect"):
        q.pop(key, None)
    out = yaml.safe_load((q_dir / "question.yaml").read_text())
    schema = (q_dir / "schema.sql").read_text()
    sol = yaml.safe_load((q_dir / "solutions/solutions.yaml").read_text())
    for a in sol["approaches"]:
        a["code"] = {"sql": (q_dir / "solutions" / a.pop("file")).read_text()}
    for w in sol["wrongApproaches"]:
        w["code"] = (q_dir / "wrong" / w.pop("file")).read_text()
    expected = json.loads((q_dir / "tests/expected.json").read_text())
    datasets = yaml.safe_load((q_dir / "tests/datasets.yaml").read_text())
    tests = {"examples": [], "hidden": []}
    for d in datasets:
        t = {"id": d["id"], "args": d["sql"], "expected": expected[d["id"]]}
        for k in ("explain", "covers", "note"):
            if k in d:
                t[k] = d[k]
        if d["kind"] == "example":
            t["tables"] = example_tables(schema, d["sql"])
        tests["examples" if d["kind"] == "example" else "hidden"].append(t)
    board = board_of(q_dir)
    statement = (q_dir / "statement.md").read_text()
    figures = None
    editorial = text(q_dir / "solutions/editorial.md")
    if fc.qf.written(q_dir):
        # As for DSA: the pictures its text places, drawn by the board's own engine.
        figures = drawn_figures(q_dir, board, statement, editorial)
        statement = PLACED.sub("", statement).strip() + "\n"
    full = {
        **q,
        "status": "reviewed" if q.get("provenance", {}).get("reviewer") else "verified",
        "statement": statement,
        **({k: v for k, v in placed_apart(figures, editorial).items() if k != "figures" or figures is not None}),
        "sql": {"schema": schema, "tables": schema_tables(schema), "columns": out["output"]["columns"], "ordered": out["output"]["ordered"],
                "tolerance": out.get("compare", {}).get("tolerance", 1e-9)},
        "tests": tests,
        "solutions": sol,
        "learn": text(q_dir / "learn.md"),
        "interview": yaml.safe_load(text(q_dir / "interview.yaml") or "null"),
    }
    full["board"] = board
    listing = {k: full.get(k) for k in ("id", "title", "summary", "knownAs", "domain", "difficulty", "topics", "status", "related")}
    # The rooms follow from the files, as for DSA: Practice always, Learn and Interview with their content.
    listing["modes"] = ["practice"] + [m for m, content in (("learn", full["learn"]), ("interview", full["interview"])) if content]
    return full, listing


def build_room(q_dir):
    """A Behavioural story or a Fundamentals card: its question.yaml and the statement. They have one room each, so no modes."""
    q = yaml.safe_load(text(q_dir / "question.yaml"))
    full = {**q, "statement": text(q_dir / "statement.md").strip()}
    listing = {k: full.get(k) for k in ("id", "title", "summary", "knownAs", "domain", "difficulty", "topics", "status")}
    listing["themes"] = full.get("themes") or ([full["theme"]] if full.get("theme") else [])
    listing["modes"] = ["practice"]
    return full, listing


def git_commit():
    """The commit this build came from, or None outside a checkout. Being on a commit's history is how a job tells a merged fix is live."""
    try:
        run = subprocess.run(["git", "rev-parse", "HEAD"], cwd=ROOT, capture_output=True, text=True)
    except OSError:
        return None
    return run.stdout.strip() if run.returncode == 0 else None


def encoded(obj):
    return json.dumps(obj, separators=(",", ":"), ensure_ascii=False).encode()


def built_page(job):
    """In a worker: one question built, checked and written to q/<id>.json. Returns (id, sha256, bytes, listing, why it stops the
    build or None). Each question depends on its own folder alone, so the order the workers take them in changes nothing."""
    build, q_dir, check = job
    try:
        full, listing = build(q_dir)
        if check:
            problems = served_page_problems(full)
            if problems:
                return None, None, None, None, "\n".join(problems)
    except SystemExit as e:
        return None, None, None, None, str(e.code)
    data = encoded(full)
    (OUT / "q" / f"{full['id']}.json").write_bytes(data)
    return full["id"], hashlib.sha256(data).hexdigest(), len(data), listing, None


def built_pages(jobs):
    """Every question of `jobs` [(build, folder, check)], in their order. The workers are forked, so they share what is loaded here
    (the board's library, the runs warm() recorded)."""
    if JOBS <= 1 or len(jobs) <= 1:
        yield from map(built_page, jobs)
        return
    with ProcessPoolExecutor(min(JOBS, len(jobs)), mp_context=multiprocessing.get_context("fork")) as pool:
        yield from pool.map(built_page, jobs)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / "q").mkdir(exist_ok=True)
    files, index = {}, []

    def write(rel, obj):
        data = encoded(obj)
        (OUT / rel).write_bytes(data)
        files[rel] = {"sha256": hashlib.sha256(data).hexdigest(), "bytes": len(data)}

    def pages(jobs, taken=lambda got: (), ids_of=""):
        """Builds `jobs` and records each page in the order given; a question that stops the build stops it here, as it always did.
        taken(listings so far) is the ids this kind's may not reuse."""
        listings = []
        for qid, sha, size, listing, stop in built_pages(jobs):
            if stop:
                sys.exit(stop)
            assert qid not in taken(listings), f"{qid} is {ids_of}"
            files[f"q/{qid}.json"] = {"sha256": sha, "bytes": size}
            listings.append(listing)
        return listings

    def wanted(dirs):
        # Folders only: a stray file beside the questions (Finder leaves one) is not a question.
        return [d for d in dirs if d.is_dir() and (IDS is None or d.name in IDS)]

    dsa = [] if ONLY_SQL else wanted(sorted((CAT / "questions/dsa").iterdir()))
    warm(dsa)
    index += pages([(build_question, q_dir, False) for q_dir in dsa])
    write("index.json", {"questions": index})
    # System Design has its own listing: the app reads index.json as DSA questions (topics, three difficulties), and
    # its question files sit in q/ so they are fetched when opened, like the others.
    design = [] if ONLY_SQL else wanted(sd.question_dirs())
    sd_index = pages([(build_lld, q_dir, True) if (q_dir / "build.yaml").exists() else (build_system_design, q_dir, False) for q_dir in design],
                     lambda got: {x["id"] for x in index}, "also a DSA question")
    write("system-design.json", {"tracks": sd.tracks(), "questions": sd_index})
    sql_dir = CAT / "questions/sql"
    sql_index = pages([(build_sql, q_dir, False) for q_dir in (wanted(sorted(sql_dir.iterdir())) if sql_dir.exists() else [])],
                      lambda got: {x["id"] for x in index} | {x["id"] for x in sd_index}, "also another question's id")
    write("sql.json", {"questions": sql_index})
    rooms = []
    for domain in ("behavioural", "fundamentals"):
        room_dir = CAT / "questions" / domain
        rooms += [] if ONLY_SQL else wanted(sorted(room_dir.iterdir())) if room_dir.exists() else []
    rooms_index = pages([(build_room, q_dir, False) for q_dir in rooms], lambda got: {x["id"] for x in index + sd_index + sql_index + got}, "also another question's id")
    write("rooms.json", {"questions": rooms_index})
    codebase = [] if ONLY_SQL else wanted(cb.question_dirs(CAT, apps=True))
    codebase_index = pages([(apps.page if apps.is_app_task(q_dir) else build_codebase, q_dir, True) for q_dir in codebase],
                           lambda got: {x["id"] for x in index + sd_index + sql_index + rooms_index}, "also another question's id")
    write("codebase.json", {"questions": codebase_index})
    missing = sorted((IDS or set()) - {x["id"] for x in index + sd_index + sql_index + rooms_index + codebase_index})
    if missing:
        sys.exit(f"no question with the id {', '.join(missing)}")
    write("topics.json", {"dsa": yaml.safe_load((CAT / "topics/dsa.yaml").read_text()), "sql": yaml.safe_load((CAT / "topics/sql.yaml").read_text())})
    write("companies.json", {"companies": yaml.safe_load((CAT / "companies.yaml").read_text()) or []})
    lists = [yaml.safe_load(f.read_text()) for f in sorted((CAT / "lists").glob("*.yaml"))]
    write("lists.json", {"lists": [{"domain": "dsa", **lst} for lst in lists]})
    version = hashlib.sha256(json.dumps(files, sort_keys=True).encode()).hexdigest()[:12]
    manifest = {"schema": 2, "version": version, "builtAt": datetime.now(timezone.utc).isoformat(timespec="seconds"), "commit": git_commit(), "files": files}
    (OUT / "manifest.json").write_text(json.dumps(manifest, indent=1) + "\n")
    total = sum(f["bytes"] for f in files.values())
    print(f"built {len(index)} questions + {len(sd_index)} system design + {len(sql_index)} SQL + {len(rooms_index)} stories and cards + {len(codebase_index)} codebase, {len(files)} files, {total / 1e6:.1f} MB, version {version} -> {OUT}")


if __name__ == "__main__":
    main()
