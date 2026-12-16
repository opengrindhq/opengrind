"""Checks SQL questions. DSA questions are checked by verify.py; this is a separate check.

    python sql.py [question-id ...] [--fill] [--catalog=DIR]

Needs PyYAML and jsonschema. Everything runs in Python's sqlite3, the engine the app's judge also uses, and the
reference solution is run a second time by the system `sqlite3` tool when there is one. For each question it checks:
the files and their schemas; that the datasets only insert rows into the tables schema.sql creates; that the reference
solution's tables are the expected ones, which --fill computes and nobody writes; that every other approach agrees on
every dataset; that every wrong approach gets its named dataset wrong; that an answer with a fixed order does not
depend on the order the rows were inserted; that the hidden datasets carry every required label; that learn.md and
interview.yaml, when a question has them, have their headings and schema and name only datasets that exist; and that the
text is plain and names no outside site.

The rules a candidate's query runs under are the ones every solution here runs under: one SELECT or WITH … SELECT,
nothing that writes, attaches or loads, a time limit and a row cap.
"""
import hashlib, json, os, re, shutil, sqlite3, subprocess, sys, time
from pathlib import Path

import jsonschema, yaml
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import system_design  # noqa: E402  (its OUTSIDE pattern: no text names an outside site)
import question_figures as qf  # noqa: E402  (an SQL question's figures.yaml)

CAT = Path(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--catalog=")), HERE.parents[1] / "catalog"))
SQLQ = CAT / "questions/sql"
FILL = "--fill" in sys.argv
schemas = {p.name: json.loads(p.read_text()) for p in (CAT / "schema").glob("*.schema.json")}
REG = Registry().with_resources([(s["$id"].split("/")[-1], Resource.from_contents(s)) for s in schemas.values()])
TOPICS = yaml.safe_load((CAT / "topics/sql.yaml").read_text())
MAX_ROWS_READ = 10_000   # the judge stops reading a result here
MAX_ROWS_STORED = 200    # an expected table longer than this would bloat the repo and the downloads
HIDDEN_AT_LEAST = 6
CLI = shutil.which("sqlite3")
total_fail = 0

# The judge lets a candidate's query read and compute, and nothing else.
SELECT, READ, FUNCTION, RECURSIVE = 21, 20, 31, 33
INSERT, UPDATE, TRANSACTION, SAVEPOINT = 18, 23, 22, 32
QUERY_ACTIONS = {SELECT, READ, FUNCTION, RECURSIVE}
LOAD_ACTIONS = QUERY_ACTIONS | {INSERT, TRANSACTION, SAVEPOINT}

MATH = re.compile(r"\$\$|\\(?:text|le|leq|ge|geq|times|cdot|frac|sum|log|mathrm)\b|\\[()\[\]]|\$[A-Za-z0-9_^{}]+\$")


class QueryError(Exception):
    pass


def schema_columns(schema):
    """{table: [column, ...]} from schema.sql's CREATE TABLE statements, read by sqlite itself."""
    conn = sqlite3.connect(":memory:")
    try:
        conn.executescript(schema)
        names = [r[0] for r in conn.execute("SELECT name FROM sqlite_master WHERE type = 'table'")]
        return {n: [r[1] for r in conn.execute(f'PRAGMA table_info("{n}")')] for n in names}
    finally:
        conn.close()


def statements(sql):
    """Split a script into statements, keeping each one whole."""
    out, cur = [], ""
    for line in sql.splitlines(keepends=True):
        cur += line
        if sqlite3.complete_statement(cur):
            out.append(cur)
            cur = ""
    if cur.strip() and not all(l.strip().startswith("--") or not l.strip() for l in cur.splitlines()):
        out.append(cur)
    return [s for s in out if re.sub(r"--[^\n]*", "", s).strip()]


def words(text):
    """Text as the app's output filter reads it: lower case, punctuation and underscores as spaces, so
    ROW_NUMBER and "row number" are the same phrase."""
    return " " + re.sub(r"[^a-z0-9]+", " ", text.lower()).strip() + " "


def says(text, phrases):
    """The phrases that `text` contains as whole words, the way the filter finds them."""
    w = words(text)
    return [p for p in phrases if words(p) in w]


def bare(stmt):
    return re.sub(r"--[^\n]*", "", stmt).strip().lower()


def connect(schema, dataset, perturb=None):
    """A fresh in-memory database with the tables created and the rows inserted. `perturb` re-inserts every table's
    rows reversed or rotated, to expose answers that depend on the order rows happened to go in."""
    conn = sqlite3.connect(":memory:")
    conn.executescript(schema)
    conn.set_authorizer(lambda act, a1, a2, db, src: sqlite3.SQLITE_OK if act in LOAD_ACTIONS or (act == UPDATE and a1 == "sqlite_sequence") else sqlite3.SQLITE_DENY)
    conn.executescript(dataset)
    conn.set_authorizer(None)
    if perturb:
        # An INTEGER PRIMARY KEY is the row's position, so such a table always scans in key order however the rows go
        # in. The copy being reordered loses that key, so that the scan order really follows the insertion order.
        for t, ddl in conn.execute("select name, sql from sqlite_master where type = 'table' and name not like 'sqlite_%'").fetchall():
            rows = conn.execute(f'select * from "{t}" order by rowid').fetchall()
            conn.execute(f'drop table "{t}"')
            conn.execute(re.sub(r"\bINTEGER\s+PRIMARY\s+KEY(\s+AUTOINCREMENT)?", "INTEGER", ddl, flags=re.I))
            rows = rows[::-1] if perturb == "reverse" else rows[1:] + rows[:1]
            if rows:
                conn.executemany(f'insert into "{t}" values ({",".join("?" * len(rows[0]))})', rows)
        conn.commit()
    return conn


def run_select(conn, query, seconds):
    """What the app's judge does: one read-only statement, a clock, a row cap."""
    conn.set_authorizer(lambda act, a1, a2, db, src: sqlite3.SQLITE_OK if act in QUERY_ACTIONS else sqlite3.SQLITE_DENY)
    deadline = time.monotonic() + seconds
    conn.set_progress_handler(lambda: time.monotonic() > deadline, 5000)
    started = time.perf_counter()
    try:
        cur = conn.execute(query.strip().rstrip(";"))
        columns = [d[0] for d in cur.description] if cur.description else []
        rows = cur.fetchmany(MAX_ROWS_READ + 1)
    except sqlite3.Error as e:
        raise QueryError("took too long" if "interrupted" in str(e) else str(e))
    finally:
        conn.set_progress_handler(None, 0)
        conn.set_authorizer(None)
    if len(rows) > MAX_ROWS_READ:
        raise QueryError(f"more than {MAX_ROWS_READ} rows")
    return {"columns": columns, "rows": [[v.hex() if isinstance(v, bytes) else v for v in r] for r in rows], "ms": (time.perf_counter() - started) * 1000}


def _key(v):
    if v is None:
        return "n"
    if isinstance(v, (int, float)):
        f = float(v)
        return "d" + (str(int(f)) if f == int(f) and abs(f) < 2**53 else format(f, ".12g"))
    return "s" + v


def _eq(a, b, tol):
    if a is None or b is None:
        return a is None and b is None
    if isinstance(a, (int, float)) and isinstance(b, (int, float)):
        return a == b or abs(a - b) <= tol * max(1, abs(a), abs(b))
    return a == b


def compare(expected, got, ordered, tol=1e-9):
    """(True, "") when the table matches, else (False, why). Names: case aside, in order. Rows: a bag, unless ordered."""
    if [c.lower() for c in expected["columns"]] != [c.lower() for c in got["columns"]]:
        return False, f"columns {got['columns']} instead of {expected['columns']}"
    e, g = expected["rows"], got["rows"]
    if len(e) != len(g):
        return False, f"{len(g)} rows instead of {len(e)}"
    if not ordered:
        e = sorted(e, key=lambda r: [_key(v) for v in r])
        g = sorted(g, key=lambda r: [_key(v) for v in r])
    for i, (x, y) in enumerate(zip(e, g)):
        if len(x) != len(y) or not all(_eq(a, b, tol) for a, b in zip(x, y)):
            return False, f"row {i + 1} is {y} instead of {x}"
    return True, ""


def cli_select(schema, dataset, query):
    """The same query in the system sqlite3 tool, as a table of the same shape."""
    script = f"{schema}\n{dataset}\n{query.strip().rstrip(';')};\n"
    p = subprocess.run([CLI, "-json", ":memory:"], input=script, capture_output=True, text=True, timeout=30)
    if p.returncode:
        raise QueryError(p.stderr.strip()[:200])
    objs = json.loads(p.stdout) if p.stdout.strip() else []
    return {"columns": list(objs[0].keys()) if objs else None, "rows": [list(o.values()) for o in objs]}


def jdump(table):
    return "{\n" + ",\n".join(f"  {json.dumps(k)}: {json.dumps(v, separators=(', ', ': '))}" for k, v in table.items()) + "\n}\n"


def verify(qid):
    global total_fail
    Q = SQLQ / qid
    fails = []

    def check(ok, msg):
        print(("  ok   " if ok else "  FAIL ") + msg)
        if not ok:
            fails.append(msg)

    def note(msg):
        print("  note " + msg)

    print(f"\n=== {qid}")
    try:
        q = yaml.safe_load((Q / "question.yaml").read_text())
        sol = yaml.safe_load((Q / "solutions/solutions.yaml").read_text())
        datasets = yaml.safe_load((Q / "tests/datasets.yaml").read_text())
        schema_sql = (Q / "schema.sql").read_text()
        statement = (Q / "statement.md").read_text()
    except (OSError, yaml.YAMLError) as e:
        check(False, f"files load: {e}")
        total_fail += 1
        return False
    expected_path = Q / "tests/expected.json"
    expected = json.loads(expected_path.read_text()) if expected_path.exists() else {}

    print(" Schemas")
    docs = [("sql-question.schema.json", q), ("sql-solutions.schema.json", sol), ("sql-datasets.schema.json", datasets), ("sql-expected.schema.json", expected)]
    for nm, doc in docs:
        errs = list(jsonschema.Draft202012Validator(schemas[nm], registry=REG, format_checker=jsonschema.FormatChecker()).iter_errors(doc))
        check(not errs, nm + (f": {errs[0].json_path} {errs[0].message[:160]}" if errs else ""))
    if fails:
        total_fail += len(fails)
        print(f" -> {len(fails)} failed")
        return False
    check(q["id"] == qid, "id matches the folder name")
    for t in [q["topics"]["primary"], *q["topics"].get("also", [])]:
        g, s = t.split("/")
        check(s in (TOPICS.get(g, {}).get("subtopics") or {}), f"topic {t} exists")

    print(" Tables and datasets")
    bad = [bare(s)[:40] for s in statements(schema_sql) if not re.match(r"create\s+table\b", bare(s))]
    check(statements(schema_sql) and not bad, "schema.sql holds CREATE TABLE statements only" + (f"; found {bad[:2]}" if bad else ""))
    ids = [d["id"] for d in datasets]
    check(len(ids) == len(set(ids)), "dataset ids are unique")
    examples = [d for d in datasets if d["kind"] == "example"]
    hidden = [d for d in datasets if d["kind"] == "hidden"]
    check(1 <= len(examples) <= 3, f"{len(examples)} examples (1 to 3)")
    check(len(hidden) >= HIDDEN_AT_LEAST, f"{len(hidden)} hidden datasets (at least {HIDDEN_AT_LEAST})")
    digests = {}
    for d in datasets:
        digests.setdefault(hashlib.sha1(re.sub(r"\s+", "", d["sql"]).encode()).hexdigest(), []).append(d["id"])
    dup = [v for v in digests.values() if len(v) > 1]
    check(not dup, "no two datasets are the same" + (f"; same: {dup[:2]}" if dup else ""))
    loadable = True
    for d in datasets:
        try:
            odd = [bare(s)[:30] for s in statements(d["sql"]) if not re.match(r"(insert|with)\b", bare(s))]
            check(not odd, f"{d['id']}: only INSERT statements" + (f"; found {odd[:2]}" if odd else ""))
            conn = connect(schema_sql, d["sql"])
            if d["kind"] == "example":
                big = [t for (t,) in conn.execute("select name from sqlite_master where type = 'table'").fetchall()
                       if conn.execute(f'select count(*) from "{t}"').fetchone()[0] > 15]
                check(not big, f"{d['id']}: example tables stay short (15 rows)" + (f"; long: {big}" if big else ""))
        except sqlite3.Error as e:
            check(False, f"{d['id']} loads: {e}")
            loadable = False
    if not loadable:
        total_fail += len(fails)
        print(f" -> {len(fails)} failed")
        return False

    def read(rel):
        return (Q / rel).read_text()

    by_id = {d["id"]: d for d in datasets}
    limit_s = q["limits"]["timeMs"] / 1000 * (3 if os.environ.get("CI") else 1)
    tol = q["compare"].get("tolerance", 1e-9)
    ordered = q["output"]["ordered"]
    refs = [a for a in sol["approaches"] if a["optimal"]]
    check(len(refs) == 1, "exactly one approach is optimal (the reference)")
    ref = refs[0]
    ref_sql = read("solutions/" + ref["file"])

    print(" Reference solution")
    got, errors, worst = {}, {}, 0
    for d in datasets:
        try:
            r = run_select(connect(schema_sql, d["sql"]), ref_sql, limit_s)
            got[d["id"]] = r
            worst = max(worst, r["ms"])
        except QueryError as e:
            errors[d["id"]] = str(e)
    check(not errors, f"{ref['id']} runs on every dataset, slowest {worst:.0f} ms" + (f"; failed {dict(list(errors.items())[:1])}" if errors else ""))
    check(not errors and all(r["columns"] == q["output"]["columns"] for r in got.values()), f"it returns exactly the columns {q['output']['columns']}")
    if errors:
        total_fail += len(fails)
        print(f" -> {len(fails)} failed")
        return False
    if FILL:
        filled = {i: {"columns": got[i]["columns"], "rows": got[i]["rows"]} for i in by_id if i not in expected}
        if filled:
            expected.update(filled)
            expected = {i: expected[i] for i in by_id if i in expected}
            expected_path.write_text(jdump(expected))
            print("  filled expected tables for", ", ".join(filled))
    check(set(expected) == set(by_id), "every dataset has an expected table, and no other does" + (
        f"; missing {sorted(set(by_id) - set(expected))[:4]} (run with --fill)" if set(by_id) - set(expected) else ""))
    long_ = [i for i, t in expected.items() if len(t["rows"]) > MAX_ROWS_STORED]
    check(not long_, f"stored tables stay under {MAX_ROWS_STORED} rows" + (f"; long: {long_}" if long_ else ""))
    wrong_ref = [i for i in by_id if i in expected and not compare(expected[i], got[i], ordered, tol)[0]]
    check(not wrong_ref, "the reference gives the expected table on every dataset" + (f"; differs on {wrong_ref[:3]} (the expected file is stale)" if wrong_ref else ""))
    nonempty = sum(1 for i in by_id if i in expected and expected[i]["rows"])
    check(expected.get(examples[0]["id"], {}).get("rows") and nonempty >= max(4, len(datasets) // 2),
          f"results are not mostly empty ({nonempty} of {len(datasets)} datasets return rows, and Example 1 does)")

    print(" Other approaches")
    for a in sol["approaches"]:
        if a is ref:
            continue
        try:
            sql = read("solutions/" + a["file"])
            bad = [i for i, d in by_id.items() if not compare(expected[i], run_select(connect(schema_sql, d["sql"]), sql, limit_s * 5), ordered, tol)[0]]
            check(not bad, f"{a['id']} agrees on every dataset" + (f"; differs on {bad[:3]}" if bad else ""))
        except QueryError as e:
            check(False, f"{a['id']} runs: {e}")

    print(" Wrong approaches")
    for w in sol["wrongApproaches"]:
        ce = w["counterexample"]
        if ce not in by_id or by_id[ce]["kind"] != "hidden":
            check(False, f"{w['id']}: counterexample {ce} is not a hidden dataset")
            continue
        sql = read("wrong/" + w["file"])
        try:
            r = run_select(connect(schema_sql, by_id[ce]["sql"]), sql, limit_s * 5)
            ok, why = compare(expected[ce], r, ordered, tol)
            check(not ok, f"{w['id']} gets {ce} wrong" + ("" if not ok else "; it gives the expected table"))
            passes = all(compare(expected[d["id"]], run_select(connect(schema_sql, d["sql"]), sql, limit_s * 5), ordered, tol)[0] for d in examples)
            if not passes:
                note(f"{w['id']} also fails an example: the candidate would see it before submitting")
        except QueryError as e:
            check(False, f"{w['id']} runs (it must give a wrong table, not an error): {e}")

    print(" Order and second engine")
    if ordered:
        bad = []
        for mode in ("reverse", "rotate"):
            for d in datasets:
                r = run_select(connect(schema_sql, d["sql"], perturb=mode), ref_sql, limit_s)
                if not compare(expected[d["id"]], r, True, tol)[0]:
                    bad.append(f"{d['id']}/{mode}")
        check(not bad, "the fixed order survives re-inserting every table's rows reversed and rotated" + (f"; changes on {bad[:3]}" if bad else ""))
    else:
        bad = []
        for d in datasets:
            r = run_select(connect(schema_sql, d["sql"], perturb="reverse"), ref_sql, limit_s)
            if not compare(expected[d["id"]], r, False, tol)[0]:
                bad.append(d["id"])
        check(not bad, "the rows survive re-inserting every table's rows reversed" + (f"; changes on {bad[:3]}" if bad else ""))
    if CLI:
        bad = []
        for d in datasets:
            try:
                r = cli_select(schema_sql, d["sql"], ref_sql)
                r["columns"] = r["columns"] or expected[d["id"]]["columns"]
                if not compare(expected[d["id"]], r, ordered, tol)[0]:
                    bad.append(d["id"])
            except QueryError as e:
                # Some sqlite3 builds leave out the math functions (macOS runners' does): that is the engine, not the question.
                if "no such function" in str(e):
                    note(f"the system sqlite3 lacks a function the reference uses: second engine not checked ({str(e).splitlines()[0][:80]})")
                    bad = None
                    break
                bad.append(f"{d['id']}: {e}")
        if bad is not None:
            check(not bad, "the system sqlite3 gives the same tables" + (f"; differs on {bad[:2]}" if bad else ""))
    else:
        note("no system sqlite3 on this machine: second engine not checked")

    print(" Coverage and text")
    covered = {c for d in hidden for c in d["covers"]}
    missing = set(q["requiredCovers"]) - covered
    check(not missing, "hidden datasets carry every required label" + (f"; missing {sorted(missing)}" if missing else ""))
    check(q["title"] == q["title"].strip() and "  " not in q["title"], "title has no stray spaces")
    check("## Output" in statement, "statement has ## Output")
    leaks = says(statement, q["neverReveal"])
    check(not leaks, "statement reveals nothing from neverReveal" + (f"; contains {leaks}" if leaks else ""))
    modes = ["practice"]
    if (Q / "interview.yaml").exists():
        modes.append("interview")
        iv = yaml.safe_load((Q / "interview.yaml").read_text())
        errs = list(jsonschema.Draft202012Validator(schemas["interview.schema.json"], registry=REG).iter_errors(iv))
        check(not errs, "interview.schema.json" + (f": {errs[0].json_path} {errs[0].message[:160]}" if errs else ""))
        if not errs:
            minutes = sum(iv["timePlan"].values())
            check(20 <= minutes <= 60, f"the time plan adds up to {minutes} minutes (20 to 60)")
            # Everything the interviewer may say before a hint: answers, follow-ups, and each wrong approach's probe and spoken counterexample.
            spoken = " . ".join([c["answer"] for c in iv["clarifications"]] + [f["question"] for f in iv["followUps"]]
                                + [w[k] for w in sol["wrongApproaches"] for k in ("probe", "say")])
            said = says(spoken, q["neverReveal"])
            check(not said, "what the interviewer may say before a hint gives away nothing from neverReveal" + (f"; contains {said}" if said else ""))
    if (Q / "learn.md").exists():
        modes.append("learn")
        learn = (Q / "learn.md").read_text()
        heads = ["## Pattern", "## Key insight", "## Questions that lead there", "## Traps", "## Prerequisites"]
        check(all(h in learn for h in heads), "learn.md has its headings")
        traps = set(re.findall(r"`([a-z0-9-]+)`", learn.split("## Traps")[1].split("##")[0])) if "## Traps" in learn else set()
        unknown = traps - {d["id"] for d in hidden}
        check(bool(traps) and not unknown, "learn.md traps name hidden datasets that exist" + (f"; unknown {sorted(unknown)}" if unknown else "" if traps else "; none named"))
    if qf.written(Q):
        # The pictures: rows from queries, every figure through the format's rules (formats/question-figures.json tables).
        problems = qf.problems(Q, track="sql")
        check(not problems, "figures.yaml passes" + (f"; {problems[0]}" + (f" (and {len(problems) - 1} more)" if len(problems) > 1 else "") if problems else ""))
        # A table drawn under one of the schema's table names shows that table's own column names, as the reader will write them.
        real = {name.lower(): {c.lower() for c in cols} for name, cols in schema_columns(schema_sql).items()}
        wrong = [f"{f['id']}: {g.get('title')} shows {sorted(set(map(str.lower, g['grid']['columns'])) - real[g['title'].lower()])}"
                 for f in qf.figures(Q) for g in (f.get("figures") or [f])
                 if g.get("form") == "grid" and isinstance(g.get("title"), str) and g["title"].lower() in real
                 and set(map(str.lower, (g.get("grid") or {}).get("columns") or [])) - real[g["title"].lower()]]
        check(not wrong, "a picture titled with a table's name uses that table's column names" + (f"; {wrong[0]}" if wrong else ""))
    if (Q / "solutions/editorial.md").exists():
        editorial = (Q / "solutions/editorial.md").read_text()
        heads = [h[3:].strip() for h in re.findall(r"^## .+$", re.sub(r"```.*?```", "", editorial, flags=re.S), re.M)]
        names = [a["name"] for a in sol["approaches"]]
        check(heads == names, "editorial.md has one ## part per approach, named and ordered as solutions.yaml, so the app reads each with its approach"
              + (f"; headings {heads}, approaches {names}" if heads != names else ""))
        placed_ids = set(re.findall(r'<figure data-figure="([a-z][a-z0-9-]*)"></figure>', editorial + statement))
        known = {f["id"] for f in qf.figures(Q)} if qf.written(Q) else set()
        check(placed_ids <= known, "every figure editorial.md and statement.md place is in figures.yaml" + (f"; unknown {sorted(placed_ids - known)}" if placed_ids - known else ""))
        check(known <= placed_ids, "every figure of figures.yaml is placed" + (f"; not placed {sorted(known - placed_ids)}" if known - placed_ids else ""))
    prose = {"statement.md": statement, "question.yaml": yaml.safe_dump({k: q[k] for k in ("title", "summary", "hints")}),
             "solutions.yaml": yaml.safe_dump(sol), "datasets.yaml (explain, note)": " ".join(d.get("explain", "") + " " + d.get("note", "") for d in datasets)}
    for rel in ("learn.md", "interview.yaml", "solutions/editorial.md"):
        if (Q / rel).exists():
            prose[rel] = (Q / rel).read_text()
    check(not [k for k, v in prose.items() if MATH.search(v)], "text is plain (backticks, no $math$ or LaTeX)")
    outside = [k for k, v in prose.items() if system_design.OUTSIDE.search(v)]
    check(not outside, "no text links to or names an outside site" + (f"; in {outside}" if outside else ""))
    print(f"  info modes: {', '.join(modes)}" + (" (core question)" if modes == ["practice"] else ""))
    total_fail += len(fails)
    print(f" -> {'all checks passed' if not fails else str(len(fails)) + ' failed'}")
    return not fails


if __name__ == "__main__":
    QIDS = [a for a in sys.argv[1:] if not a.startswith("--")] or sorted(p.name for p in SQLQ.iterdir() if p.is_dir()) if SQLQ.exists() else []
    for qid in QIDS:
        verify(qid)
    print("\nALL SQL QUESTIONS PASS" if not total_fail else f"\n{total_fail} CHECKS FAILED")
    sys.exit(1 if total_fail else 0)
