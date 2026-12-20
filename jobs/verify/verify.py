"""Checks schema-2 questions the way CI will.

    python verify.py [question-id ...] [--fill] [--catalog=DIR] [--jobs=N] [--lists-only] [--shard=I/N]

Needs PyYAML and jsonschema, plus clang++, a JDK and Node for the other languages. Every solution runs
through the Mac app's own harnesses (runner.py), so CI and the app judge code the same way.
--fill writes expected values that are still null (computed by the four-language approach), replaces a
large test's long answer with its fingerprint, and prints what each slow approach's tooSlowFor should
be, without editing any YAML.
"""
import importlib.util, json, os, re, sys, time
from pathlib import Path

import jsonschema, yaml
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import runner  # noqa: E402
import runs as stored_runs  # noqa: E402
import wording  # noqa: E402
import figure_convert as fc  # noqa: E402
import question_figures as qf  # noqa: E402

CAT = Path(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--catalog=")), HERE.parents[1] / "catalog"))
FILL = "--fill" in sys.argv
QIDS = [a for a in sys.argv[1:] if not a.startswith("--")] or sorted(p.name for p in (CAT / "questions/dsa").iterdir())
LARGE_EXPECTED = 2000  # a large test's answer longer than this (as compact JSON) is stored as its fingerprint
MAX_STORED = 20_000  # no stored answer may be longer: it would bloat the repo and the app's downloads
MAX_PACKED = 200_000  # a compressed one (float mode, which can't be hashed) may be longer: few questions need it

spec = importlib.util.spec_from_file_location("rng", CAT / "schema/rng.py")
rngmod = importlib.util.module_from_spec(spec); spec.loader.exec_module(rngmod)
schemas = {p.name: json.loads(p.read_text()) for p in (CAT / "schema").glob("*.schema.json")}
REG = Registry().with_resources([(s["$id"].split("/")[-1], Resource.from_contents(s)) for s in schemas.values()])
TOPICS = yaml.safe_load((CAT / "topics/dsa.yaml").read_text())
ALL_IDS = {p.name for p in (CAT / "questions/dsa").iterdir()}
camel = lambda s: re.sub(r"_([a-z])", lambda m: m.group(1).upper(), s)
total_fail = 0


# The app shows question text as written, so math markup would appear raw ($x$, \text{low}, \le). Plain text and backticks only.
_CODE = re.compile(r"```.*?```|`[^`\n]*`", re.S)
_PAIR = re.compile(r"\$([^$\n]+)\$")
_MATHCHARS = re.compile(r"[A-Za-z0-9_\s\[\]\(\)\{\}\|<>=+\-*/^,.:'!\\]+")
_PROSE = re.compile(r"[A-Za-z]{3,}\s+[A-Za-z]{2,}")
_LATEX = re.compile(r"\\(?:text|le|leq|ge|geq|ne|neq|times|cdot|ldots|dots|sum|frac|binom|lfloor|rfloor|lceil|rceil|in|log|max|min|mathrm|mathbf|oplus|bmod|pmod|to|infty|approx|quad|Sigma)\b|\\\(|\\\)|\\\[|\\\]")


def ragged_table_rows(text):
    """Line numbers of table rows whose cell count differs from their table's header. A pipe inside a code span, such as
    `|a - b|`, still ends a cell, so the row shows a cell too many and the apps drop the last one: write abs(a - b)."""
    def cells(line):
        s = line.strip()
        s = s[1:] if s.startswith("|") else s
        s = s[:-1] if s.endswith("|") else s
        return len(re.split(r"(?<!\\)\|", s))
    lines, bad = text.split("\n"), []
    row, rule = re.compile(r"^\s*\|.*\|\s*$"), re.compile(r"^\s*\|?\s*:?-{2,}")
    for i in range(len(lines) - 1):
        if row.match(lines[i]) and rule.match(lines[i + 1]) and not (i and row.match(lines[i - 1])):
            width, j = cells(lines[i]), i + 2
            while j < len(lines) and row.match(lines[j]):
                if cells(lines[j]) != width:
                    bad.append(j + 1)
                j += 1
    return bad


def has_math_markup(text):
    """LaTeX commands, $$ blocks, or a $...$ pair holding only math (no padding spaces, so prices like "$5 and $10" pass)."""
    t = _CODE.sub("", text)
    if _LATEX.search(t) or "$$" in t:
        return True
    return any(m.group(1) == m.group(1).strip() and _MATHCHARS.fullmatch(m.group(1)) and re.search(r"[A-Za-z0-9]", m.group(1))
               and not (_PROSE.search(m.group(1)) and not re.search(r"\\[A-Za-z]+", m.group(1))) for m in _PAIR.finditer(t))


def jdump(obj):
    return "[\n" + ",\n".join("  " + json.dumps(t, separators=(", ", ": ")) for t in obj) + "\n]\n"


LANGS = ("python", "cpp", "java", "javascript")


def rerun_slow(lang, code, sig, tests, got, per_test_s):
    """A test that ran out of time while many jobs shared the machine is run again, alone, with nothing else started by this check. A solution
    that is really too slow is slow again; one that was only starved of cpu is not. Only tests whose sole error is "slow" are run again."""
    slow = [t for t in tests if got.get(t["id"], {}).get("error") == "slow"]
    if not slow or len(slow) == len(tests):
        return got
    again = runner.run(lang, code, sig, slow, per_test_s=per_test_s)
    out = dict(got)
    for t in slow:
        if "value" in again.get(t["id"], {}):
            out[t["id"]] = again[t["id"]]
    return out


def verify(qid):
    global total_fail
    Q = CAT / "questions/dsa" / qid
    fails = []

    def check(ok, msg):
        print(("  ok   " if ok else "  FAIL ") + msg)
        if not ok:
            fails.append(msg)

    print(f"\n=== {qid}")
    q = yaml.safe_load((Q / "question.yaml").read_text())
    sol = yaml.safe_load((Q / "solutions/solutions.yaml").read_text())
    # figures.yaml is either the older list (figures.schema.json) or a mapping in the figure format (question_figures.py).
    written = qf.written(Q)
    figures = [] if written else (yaml.safe_load((Q / "figures.yaml").read_text()) if (Q / "figures.yaml").exists() else []) or []
    docs = [("question.schema.json", q), ("solutions.schema.json", sol)] + ([] if written else [("figures.schema.json", figures)])
    # Learn and Interview content is optional: a question without it is a core question (practice only).
    if (Q / "interview.yaml").exists():
        docs.append(("interview.schema.json", yaml.safe_load((Q / "interview.yaml").read_text())))
    examples = json.loads((Q / "tests/examples.json").read_text())
    hidden = json.loads((Q / "tests/hidden.json").read_text())

    # tests: large inputs from generators
    gen = None
    if (Q / "tests/large.py").exists():
        gspec = importlib.util.spec_from_file_location("large", Q / "tests/large.py")
        gen = importlib.util.module_from_spec(gspec); gspec.loader.exec_module(gen)
    tests = []
    for t in examples + hidden:
        args = t["args"] if "args" in t else getattr(gen, t["generator"])(rngmod.Rng(t["seed"]))
        tests.append({"id": t["id"], "args": args, "large": "generator" in t})
    sig = q["signature"]
    compare = q.get("compare") or {"mode": "exact"}
    mode = compare.get("mode", "exact")
    checker = None
    if mode == "checker":
        ns = {"__name__": "checker"}
        exec(compile((Q / compare["checker"]).read_text(), "checker", "exec"), ns)
        checker = ns["check"]
    limit = q["limits"]["timeMs"]
    # GitHub's runners are several times slower than a laptop and vary from run to run, so on CI the optimal approach gets
    # three times the limit. The limit stored with the question is what the app judges a candidate against.
    bound = limit * 3 if os.environ.get("CI") else limit
    by_id = {t["id"]: t for t in tests}

    four = next(a for a in sol["approaches"] if a["optimal"] and len(a["code"]) == 4)
    ref = runner.run("python", (Q / "solutions" / four["code"]["python"]).read_text(), sig, tests, per_test_s=max(5 * limit / 1000, 2))
    if FILL:
        changed = False
        for t in examples + hidden:
            r = ref[t["id"]]
            if t["expected"] is None and "value" in r:
                t["expected"] = r["value"]; changed = True
            v = t["expected"]
            # A large test's answer is stored as its fingerprint, so a question stays a few KB in git.
            if "generator" in t and v is not None and not runner.is_fingerprint(v) and not runner.is_packed(v) \
                    and len(runner.canonical(v)) > LARGE_EXPECTED:
                t["expected"] = runner.fingerprint(v, mode) if runner.can_fingerprint(v, mode) else runner.pack(v); changed = True
        if changed:
            (Q / "tests/examples.json").write_text(jdump(examples)); (Q / "tests/hidden.json").write_text(jdump(hidden))
            print("  filled expected values from", four["id"])
    expected = {t["id"]: t["expected"] for t in examples + hidden}

    def right(tid, r):
        return "value" in r and runner.matches(expected[tid], r["value"], compare, by_id[tid]["args"], checker)

    print(" Schemas")
    for nm, doc in docs + [("tests.schema.json", examples), ("tests.schema.json", hidden)]:
        errs = list(jsonschema.Draft202012Validator(schemas[nm], registry=REG, format_checker=jsonschema.FormatChecker()).iter_errors(doc))
        check(not errs, nm + (f": {errs[0].json_path} {errs[0].message[:160]}" if errs else ""))
    for t in [q["topics"]["primary"], *q["topics"].get("also", [])]:
        g, s = t.split("/")
        check(s in (TOPICS.get(g, {}).get("subtopics") or {}), f"topic {t} exists")
    for r in q.get("related", []):
        check(r["id"] in ALL_IDS, f"related {r['id']} exists")
    huge = sorted(i for i, v in expected.items() if v is not None and len(json.dumps(v)) > (MAX_PACKED if runner.is_packed(v) else MAX_STORED))
    check(not huge, f"stored answers stay under {MAX_STORED:,} characters ({MAX_PACKED:,} compressed)" + (
        f"; too long: {huge[:3]} (a large test's answer is hashed or compressed by --fill; this one stays too long even compressed)" if huge else ""))
    # A null answer is real when the reference returns null too (no shared node, no cycle).
    nulls = sorted(i for i, v in expected.items() if v is None and not ("value" in ref[i] and ref[i]["value"] is None))
    check(not nulls, "every test has an expected value" + (f"; still null: {nulls[:5]} (run with --fill)" if nulls else ""))

    # Every test is a different input; 12 hidden ones, or every valid input when there are fewer.
    names = [t["id"] for t in tests]
    check(len(names) == len(set(names)), "test ids are unique" + (f"; twice: {sorted({n for n in names if names.count(n) > 1})}" if len(names) != len(set(names)) else ""))
    seen = {}
    for t in tests:
        seen.setdefault(json.dumps(t["args"], sort_keys=True), []).append(t["id"])
    repeats = [ids for ids in seen.values() if len(ids) > 1]
    check(not repeats, "no two tests have the same input" + (f"; same: {repeats[:3]}" if repeats else ""))
    space = q.get("inputSpace")
    if space:
        check(space < len(examples) + 12 and len(seen) == space,
              f"inputSpace {space}: the tests cover every valid input ({len(seen)} different)" +
              ("; with this many, write 12 hidden tests and drop inputSpace" if space >= len(examples) + 12 else ""))
    else:
        check(len(hidden) >= 12, f"{len(hidden)} hidden tests (at least 12, or set inputSpace when fewer inputs exist)")

    # yours is the learner's own code and given is the test of values said in a session (formats/figure.json steps.names):
    # a run is named by its solution and its test, so no approach or wrong idea may take either name.
    taken = sorted(x["id"] for x in sol["approaches"] + sol.get("wrongApproaches", []) if x["id"] in ("yours", "given"))
    check(not taken, "no approach or wrong idea is named yours or given" + (f"; named {taken}" if taken else ""))

    print(" Python approaches")
    for a in sol["approaches"]:
        declared = set(a.get("tooSlowFor", []))
        if a is four:
            got = ref
        else:
            # --fill measures every test. Otherwise the tests an approach is excused from are skipped:
            # they would only run out the clock.
            run_on = tests if FILL else [t for t in tests if t["id"] not in declared]
            got = runner.run("python", (Q / "solutions" / a["code"]["python"]).read_text(), sig, run_on, per_test_s=5 * limit / 1000 + 1)
            got.update({i: {"error": "slow", "ms": 0, "kind": "skipped"} for i in declared - set(got)})
        allowed = bound if a["optimal"] else limit
        late_ = lambda g: {i: ({"error": "slow", "ms": r["ms"]} if r.get("ms", 0) > allowed and "value" in r else r) for i, r in g.items()}
        got = late_(got)
        if a["optimal"] and not FILL:
            # With one worker per core, an optimal solution near its limit can run out of time only because it was starved.
            got = late_(rerun_slow("python", (Q / "solutions" / a["code"]["python"]).read_text(), sig,
                                   [t for t in tests if t["id"] not in declared], got, max(5 * limit / 1000, 2)))
        slow = sorted(i for i, r in got.items() if "error" in r)
        wrong = sorted(i for i, r in got.items() if "value" in r and expected[i] is not None and not right(i, r))
        worst = max((r.get("ms", 0) for r in got.values() if "value" in r), default=0)
        if FILL and a is not four and slow != sorted(declared):
            print(f"  note {a['id']}: tooSlowFor should be {slow}")
        check(not wrong, f"{a['id']} [python] right on every test it finishes" + (f"; WRONG on {wrong}" if wrong else ""))
        # Only an error fails here. How slow an approach is depends on the machine: tooSlowFor is measured
        # with --fill where questions are written, and CI's machines are slower.
        crashes = {i: got[i]["error"] for i in set(slow) - declared if got[i]["error"] != "slow"}
        late = sorted(i for i in set(slow) - declared if got[i]["error"] == "slow")
        if late and not FILL:
            print(f"  note {a['id']}: slower here than measured on {late}")
        check(not crashes, f"{a['id']} [python] fails only by being slow, or where excused ({len(declared)} excused: {sorted(declared)})" +
              (f"; errors on {sorted(crashes)}: {list(crashes.values())[:1]}" if crashes else ""))
        if a["optimal"]:
            check(not slow and worst <= allowed, f"{a['id']} [python] optimal passes all {len(tests)} tests, slowest {worst} ms" +
                  (f"; failed {slow[:3]}: {[got[i]['error'][:200] for i in slow[:1]]}" if slow else ""))

    print(" Other languages")
    # A question told on pictures (its editorial places them) shows every approach in every language the reader can pick.
    if "<figure data-figure=" in ((Q / "solutions" / "editorial.md").read_text() if (Q / "solutions" / "editorial.md").exists() else ""):
        short = sorted(f"{a['id']} ({', '.join(l for l in LANGS if l not in a['code'])})" for a in sol["approaches"] if set(LANGS) - set(a["code"]))
        check(not short, "every approach has code in all four languages" + (f"; missing: {short}" if short else ""))
    for lang in ("cpp", "java", "javascript"):
        t0 = time.perf_counter()
        got = runner.run(lang, (Q / "solutions" / four["code"][lang]).read_text(), sig, tests, per_test_s=max(10, 10 * limit / 1000))
        secs = time.perf_counter() - t0
        got = rerun_slow(lang, (Q / "solutions" / four["code"][lang]).read_text(), sig, tests, got, max(10, 10 * limit / 1000))
        errors = {i: r["error"] for i, r in got.items() if "error" in r}
        bad = sorted(i for i, r in got.items() if "value" in r and not right(i, r))
        detail = ""
        if errors:
            detail = f"; failed {sorted(errors)[:3]}: {next(iter(errors.values()))[:400]}"
        elif bad:
            detail = f"; WRONG on {bad[:5]}"
        check(not errors and not bad, f"{four['id']} [{lang}] passes all {len(tests)} tests in {secs:.2f} s total{detail}")
    # Every other approach in every other language it has: right on the tests it isn't excused from. tooSlowFor is measured
    # in Python; another language may finish those, but needn't. Only an optimal approach must also finish in time.
    for a in sol["approaches"]:
        if a is four:
            continue
        run_on = [t for t in tests if t["id"] not in set(a.get("tooSlowFor", []))]
        for lang in (l for l in ("cpp", "java", "javascript") if l in a["code"]):
            src = (Q / "solutions" / a["code"][lang]).read_text()
            got = runner.run(lang, src, sig, run_on, per_test_s=max(10, 10 * limit / 1000))
            got = rerun_slow(lang, src, sig, run_on, got, max(10, 10 * limit / 1000))
            errors = {i: r["error"] for i, r in got.items() if "error" in r and (a["optimal"] or r["error"] != "slow")}
            bad = sorted(i for i, r in got.items() if "value" in r and expected[i] is not None and not right(i, r))
            detail = (f"; failed {sorted(errors)[:3]}: {next(iter(errors.values()))[:400]}" if errors else
                      f"; WRONG on {bad[:5]}" if bad else "")
            check(not errors and not bad, f"{a['id']} [{lang}] right on the {len(run_on)} tests it isn't excused from{detail}")

    print(" Wrong approaches")
    ids = set(expected)
    for w in sol["wrongApproaches"]:
        if w["counterexample"] not in ids:
            check(False, f"{w['id']}: counterexample {w['counterexample']} missing"); continue
        ce = w["counterexample"]
        r = runner.run("python", (Q / "wrong" / w["code"]).read_text(), sig, [by_id[ce]], per_test_s=5 * limit / 1000 + 1)[ce]
        shown = r.get("value", r.get("error"))
        check(not right(ce, r), f"{w['id']} fails {ce} (gives {str(shown)[:40]}, expected {str(expected[ce])[:40]})")

    print(" Stored runs")
    if sig["kind"] in ("function", "class") and not FILL:
        # The runs a lesson walks: recorded as the build records them, and held to what the formats say.
        sheet = importlib.util.module_from_spec(sspec := importlib.util.spec_from_file_location("sheet", HERE.parents[1] / "mac/tools/board-bench/sheet.py"))
        sspec.loader.exec_module(sheet)
        checks, got = stored_runs.check_question(Q, sheet.facts(Q, sheet.load_library()), twice=True)
        for ok, msg in checks:
            check(ok, msg)
        print(f"  info runs: {len(got['runs'])} kept of {got['recorded']} recorded; refused {[(s, t, c) for s, t, c, _ in got['refused']][:4]}; "
              f"left out {[(s, t, w) for s, t, w in got['dropped']][:4]}")

    print(" Coverage and text")
    check(q["title"] == q["title"].strip() and "  " not in q["title"], "title has no stray spaces")
    prose = ["statement.md", "learn.md", "solutions/editorial.md", "interview.yaml", "solutions/solutions.yaml", "question.yaml"]
    markup = [rel for rel in prose if (Q / rel).exists() and has_math_markup((Q / rel).read_text())] + (
        ["tests/examples.json"] if any(has_math_markup(e["explain"]) for e in examples) else [])
    check(not markup, "text is plain (backticks, no $math$ or LaTeX)" + (f"; math markup in {markup}" if markup else ""))
    ragged = {rel: rows for rel in ("statement.md", "learn.md", "solutions/editorial.md") if (Q / rel).exists() and (rows := ragged_table_rows((Q / rel).read_text()))}
    check(not ragged, "every table row has its header's number of cells" + (f"; not on lines {ragged}" if ragged else ""))
    covered = {c for t in hidden for c in t["covers"]}
    missing = set(q["requiredCovers"]) - covered
    check(not missing, "hidden tests cover every required label" + (f"; missing {sorted(missing)}" if missing else ""))
    statement = (Q / "statement.md").read_text()
    leaks = [p for p in q["neverReveal"] if p.lower() in statement.lower()]
    check(not leaks, "statement reveals nothing from neverReveal" + (f"; contains {leaks}" if leaks else ""))
    check("## Constraints" in statement, "statement has ## Constraints")
    whole = wording.whole_numbers_below_zero(statement)
    check(not whole, 'statement says "integer", not "whole number", of values that go below zero' + (f"; says {sorted(set(whole))}" if whole else ""))
    if (Q / "learn.md").exists():
        learn = (Q / "learn.md").read_text()
        heads = ["## Pattern", "## Key insight", "## Questions that lead there", "## Traps", "## Prerequisites"]
        check(all(h in learn for h in heads), "learn.md has its headings")
        traps = set(re.findall(r"`([a-z0-9-]+)`", learn.split("## Traps")[1].split("##")[0])) if "## Traps" in learn else set()
        check(traps <= ids, "learn.md traps name tests that exist" + (f"; unknown {sorted(traps - ids)}" if traps - ids else ""))
    modes = ["practice"] + [m for m, f in (("learn", "learn.md"), ("interview", "interview.yaml")) if (Q / f).exists()]
    print(f"  info modes: {', '.join(modes)}" + (" (core question)" if modes == ["practice"] else ""))
    if written:
        refused = qf.problems(Q, fc.question_context(Q), track="dsa")
        check(not refused, "figures.yaml is in the figure format" + (f": {refused[0]}" if refused else ""))
        statement_text = (Q / "statement.md").read_text()
        editorial_text = (Q / "solutions/editorial.md").read_text() if (Q / "solutions/editorial.md").exists() else ""
        placed = re.findall(r'^[ \t]*<figure data-figure="([a-z][a-z0-9-]*)"></figure>[ \t]*$', statement_text + "\n" + editorial_text, re.M)
        known = {f["id"] for f in qf.figures(Q)}
        check(set(placed) <= known, "every figure the text places is in figures.yaml" + (f"; unknown {sorted(set(placed) - known)}" if set(placed) - known else ""))
        check("{{fig:" not in statement_text + editorial_text, "a DSA text says where its picture is in words, never {{fig:id}}")
    for f in figures:
        if f["kind"] == "svg":
            check((Q / f["file"]).exists(), f"figure {f['id']} file exists")
        else:
            check(f["test"] in {t["id"] for t in examples}, f"figure {f['id']} draws an example")
    total_fail += len(fails)
    print(f" -> {'all checks passed' if not fails else str(len(fails)) + ' failed'}")
    return not fails


def verify_lists():
    """Companies and lists: schemas, ids that exist, no question twice in a list, at most two levels."""
    global total_fail
    print("\n=== companies and lists")
    fails = []

    def check(ok, msg):
        print(("  ok   " if ok else "  FAIL ") + msg)
        if not ok:
            fails.append(msg)

    companies = yaml.safe_load((CAT / "companies.yaml").read_text()) or []
    errs = list(jsonschema.Draft202012Validator(schemas["companies.schema.json"]).iter_errors(companies))
    check(not errs, "companies.yaml matches its schema" + (f": {errs[0].message[:200]}" if errs else ""))
    ids = [c["id"] for c in companies]
    check(len(ids) == len(set(ids)), "company ids are unique")
    spelled = {}
    for c in companies:
        for name in [c["name"]] + list(c.get("aliases") or []):
            spelled.setdefault(re.sub(r"[^a-z0-9]+", "", name.lower()), set()).add(c["id"])
    twice = sorted(sorted(v) for v in spelled.values() if len(v) > 1)
    check(not twice, "no company is listed under two spellings (case, spaces and dots aside)" + (f"; {twice[:3]}" if twice else ""))
    for f in sorted((CAT / "lists").glob("*.yaml")):
        lst = yaml.safe_load(f.read_text())
        errs = list(jsonschema.Draft202012Validator(schemas["list.schema.json"], registry=REG).iter_errors(lst))
        check(not errs, f"{f.name} matches its schema" + (f": {errs[0].message[:200]}" if errs else ""))
        if errs:
            continue
        check(lst["id"] == f.stem, f"{f.name}: id matches the file name")
        items = lst.get("items", []) + [i for g in lst.get("groups", []) for i in g.get("items", []) + [i for s in g.get("groups", []) for i in s["items"]]]
        qids = [i["id"] for i in items]
        check(set(qids) <= ALL_IDS, f"{f.name}: every question exists" + (f"; unknown {sorted(set(qids) - ALL_IDS)}" if set(qids) - ALL_IDS else ""))
        check(len(qids) == len(set(qids)), f"{f.name}: no question twice")
        if "rule" in lst:
            check(lst["rule"]["company"] in ids, f"{f.name}: company {lst['rule']['company']} is in companies.yaml")
    total_fail += len(fails)


JOBS = int(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--jobs=")), "1"))
if "--lists-only" in sys.argv:
    QIDS = []
# CI splits a big run over several machines: shard I of N takes every Nth question; only shard 0 checks the lists.
SHARD = next((tuple(map(int, a.split("=", 1)[1].split("/"))) for a in sys.argv if a.startswith("--shard=")), (0, 1))
QIDS = QIDS[SHARD[0]::SHARD[1]]
if SHARD[0] > 0:
    sys.argv.append("--no-lists")
if JOBS > 1 and len(QIDS) > 1:
    # One process per question, several at once; each question's report is printed whole, in order.
    import subprocess
    from concurrent.futures import ThreadPoolExecutor
    passthrough = [a for a in sys.argv[1:] if a.startswith(("--fill", "--catalog="))]
    def one(qid):
        return subprocess.run([sys.executable, __file__, qid, "--no-lists", *passthrough], capture_output=True, text=True)
    with ThreadPoolExecutor(JOBS) as pool:
        for qid, p in zip(QIDS, pool.map(one, QIDS)):
            print(p.stdout.split("\nALL QUESTIONS PASS")[0].split("\n", 1)[-1] if p.stdout else p.stderr[-2000:], end="")
            if p.returncode:
                total_fail += 1
                print(f"\n -> {qid} failed")
else:
    for qid in QIDS:
        verify(qid)
if "--no-lists" not in sys.argv:
    verify_lists()
print("\nALL QUESTIONS PASS" if not total_fail else f"\n{total_fail} CHECKS FAILED")
sys.exit(1 if total_fail else 0)
