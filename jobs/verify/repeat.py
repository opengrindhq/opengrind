"""Is a question a repeat? Settled by running code, not by reading.

    python repeat.py NEW-ID [--against=ID,ID] [--catalog=DIR] [--from=DIR] [--domain=dsa|sql]

--catalog is the catalog to compare against; --from is the catalog folder NEW-ID is in, when it isn't written there yet.
    python repeat.py --pair=A,B [--domain=dsa|sql]

Two questions are the same when each one's reference solution passes every test of the other. Only questions whose
inputs and output have the same shape can be compared, so those are the only ones run:

- DSA: the same parameter types (in any order) and the same return type. The new reference solution runs on the
  other question's tests with its arguments mapped by type, and the other way round.
- SQL: the same table shapes (column types, in order). The other question's datasets are copied into the new
  question's tables by position, the new reference query runs on them, and the other way round. Column names are
  ignored, since a reworded question renames them.
- System design has no code to run; the plain task and technique in question.yaml are what a person compares.

Pairs a maintainer has settled as two questions are in repeat_apart.yaml, each with its reason, and are not compared.

Exit status 1 when the new question is the same as an existing one. Needs the same packages as verify.py.
"""
import importlib.util, itertools, json, re, sqlite3, sys
from pathlib import Path

import yaml

if hasattr(yaml, "CSafeLoader"):   # each run reads every question's file, which the plain loader takes most of its time over
    yaml.safe_load = lambda stream: yaml.load(stream, Loader=yaml.CSafeLoader)

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import runner  # noqa: E402

ARG = lambda name, default=None: next((a.split("=", 1)[1] for a in sys.argv if a.startswith(f"--{name}=")), default)
CAT = Path(ARG("catalog", HERE.parents[1] / "catalog"))
PERMUTATIONS = 120     # most ways to line up two parameter lists of equal types (5 parameters of one type); more is "could not compare", never a silent cut
GLANCE_S = 1          # seconds a test gets in the first look, which only a wrong answer settles
EXAMPLES_FIRST = 4     # a wrong match nearly always fails here, so the full test files only run for a likely repeat


# ------------------------------------------------------------------------------------------------ DSA

def shape(q):
    """(sorted parameter types, return type) of a plain function; None for a class, which isn't compared."""
    s = q["signature"]
    if s["kind"] != "function":
        return None
    return tuple(sorted(p["type"] for p in s["params"])), s.get("returns", "void")


def load_dsa(qid, root=None):
    """Everything but the generated tests, which are made only when a repeat is likely (see full). `root` is the catalog
    folder the question sits in, when that isn't the catalog it is compared against."""
    d = (root or CAT) / "questions/dsa" / qid
    q = yaml.safe_load((d / "question.yaml").read_text())
    sol = yaml.safe_load((d / "solutions/solutions.yaml").read_text())
    ref = next(a for a in sol["approaches"] if a["optimal"] and "python" in a["code"])
    compare = q.get("compare") or {"mode": "exact"}
    checker = None
    if compare.get("mode") == "checker":
        ns = {"__name__": "checker"}
        exec(compile((d / compare["checker"]).read_text(), "checker", "exec"), ns)
        checker = ns["check"]
    raw = json.loads((d / "tests/examples.json").read_text()) + json.loads((d / "tests/hidden.json").read_text())
    return {"id": qid, "q": q, "sig": q["signature"], "dir": d, "raw": raw, "code": (d / "solutions" / ref["code"]["python"]).read_text(),
            "tests": [{"id": t["id"], "args": t["args"], "expected": t["expected"]} for t in raw if "args" in t],
            "compare": compare, "checker": checker, "limit": q["limits"]["timeMs"] / 1000}


def full(x):
    """Add the generated tests: the same inputs verify.py builds from the seeds."""
    d = x["dir"]
    spec = importlib.util.spec_from_file_location("large", d / "tests/large.py")
    gen = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(gen)
    rng = importlib.util.spec_from_file_location("rng", CAT / "schema/rng.py")
    rngmod = importlib.util.module_from_spec(rng)
    rng.loader.exec_module(rngmod)
    x["tests"] = [{"id": t["id"], "args": t["args"] if "args" in t else getattr(gen, t["generator"])(rngmod.Rng(t["seed"])), "expected": t["expected"]} for t in x["raw"]]


def shape_of(qid):
    return shape(yaml.safe_load((CAT / "questions/dsa" / qid / "question.yaml").read_text()))


NODE = re.compile(r"(\w+)\[(\d+)\]")
NODES = ("tree<", "linked<")   # the types whose values can be a node of another argument


def takes(x):
    """What each parameter takes: its type, and whether the tests always give it as a node of another argument ("root[3]")
    and never as a whole tree or list. Those two are different inputs, whatever the type says."""
    def is_node(p):
        given = [t["args"][p["name"]] for t in x["tests"] if t["args"].get(p["name"]) is not None]
        return p["type"].startswith(NODES) and bool(given) and all(isinstance(v, str) and NODE.fullmatch(v) for v in given)
    return [(p["type"], is_node(p)) for p in x["sig"]["params"]]


def lineups(a, b):
    """Ways to give b's parameters to a's solution: for each of a's parameters, the index of one of b's that takes the same."""
    ta, tb = takes(a), takes(b)
    slots = [[j for j, t in enumerate(tb) if t == x] for x in ta]
    out = [c for c in itertools.product(*slots) if len(set(c)) == len(c)]
    if len(out) > PERMUTATIONS:
        raise CouldNotRun(f"{a['id']} and {b['id']}: {len(out)} ways to line up the parameters, more than the {PERMUTATIONS} tried")
    return out


class CouldNotRun(Exception):
    """The harness or a solution would not start: that says nothing about the questions, so it is never read as "different"."""


def small(a):
    """The ids of a's first examples: small inputs its reference answers well inside the time limit when runs_own(a)."""
    return {t["id"] for t in a["tests"][:EXAMPLES_FIRST]}


def runs_own(a):
    """Does a's reference pass its own first examples? Kept on a, so it runs once a question."""
    if "runs_own" not in a:
        tests = a["tests"][:EXAMPLES_FIRST]
        got = runner.run("python", a["code"], a["sig"], [{"id": t["id"], "args": t["args"]} for t in tests], per_test_s=max(5 * a["limit"], 2))
        a["runs_own"] = bool(tests) and all("value" in got.get(t["id"], {}) and
                                            runner.matches(t["expected"], got[t["id"]]["value"], a["compare"], t["args"], a["checker"]) for t in tests)
    return a["runs_own"]


def renamed(value, names):
    """A test's value with each reference to a node of an argument ("root[3]") moved to that argument's new name."""
    if isinstance(value, str):
        m = NODE.fullmatch(value)
        return f"{names[m[1]]}[{m[2]}]" if m and m[1] in names else value
    if isinstance(value, dict):
        return {k: renamed(v, names) for k, v in value.items()}
    return value


def passes(a, b, lineup, tests, glance=False):
    """Does a's solution give b's expected answer on each of these tests of b (a's parameters filled from b's by lineup)?
    At a glance, a test that runs long or raises is passed over: only a wrong answer counts, and what comes back is the first test it ran long on."""
    names_a, names_b = [p["name"] for p in a["sig"]["params"]], [p["name"] for p in b["sig"]["params"]]
    names = {names_b[j]: names_a[i] for i, j in enumerate(lineup)}
    nodes = {p["name"] for p in b["sig"]["params"] if p["type"].startswith(NODES)}
    mapped = [{"id": t["id"], "args": {names[n]: renamed(t["args"][n], names) if n in nodes else t["args"][n] for n in names}} for t in tests]
    got = runner.run("python", a["code"], a["sig"], mapped, per_test_s=GLANCE_S if glance else max(5 * b["limit"], 2))
    if glance:
        hung = [t for t in tests if (got.get(t["id"]) or {}).get("kind") == "timeout"]
        a["loops"] = a.get("loops", 0) + len(hung)
        tests = [t for t in tests if "value" in (got.get(t["id"]) or {})]
        got = {t["id"]: got[t["id"]] for t in tests}
    # A reference that raises or times out on every input is broken or cannot be run here: that says nothing about the questions.
    # Unless it only raised, and passes its own examples: then it runs, and the other question's inputs are not ones it takes.
    for t in tests:   # never finishes on a small example the other question answers, while it answers its own: it loops there, a different answer
        r = got.get(t["id"]) or {}
        if r.get("kind") == "timeout" and t["id"] in small(b) and runs_own(a) and runs_own(b):
            return False, t["id"], "never finishes on it"
    if got and all("value" not in r and r.get("kind") in ("exception", "timeout", "crash") for r in got.values()) and len(got) >= 2:
        if all(r.get("kind") == "exception" for r in got.values()) and runs_own(a):
            return False, tests[0]["id"], "raises on every input"
        raise CouldNotRun(f"{a['id']}: its reference fails on every input of {b['id']} ({next(iter(got.values())).get('error', '')[:80]})")
    for t in tests:
        r = got[t["id"]]
        if r.get("kind") in ("internal", "compile", "load", "timeout", "crash"):   # the run itself failed: that is not a wrong answer
            raise CouldNotRun(f"{a['id']}: {r.get('kind')} on {t['id']}: {str(r.get('error'))[:100]}")
        expected = renamed(t["expected"], names) if b["sig"].get("returnsNode") else t["expected"]
        if "value" not in r or not accepts(b, t, expected, r["value"]):
            return False, t["id"], r.get("error", "a different answer")
    return True, None, hung[:1] if glance else None


def accepts(b, t, expected, value):
    """Whether b's test takes another question's answer. b's checker is written for answers of b's own kind: one it can't even
    read (None, where it walks a list) is no answer to b, not a question that can't be compared."""
    try:
        return runner.matches(expected, value, b["compare"], t["args"], b["checker"])
    except Exception:  # noqa: BLE001 - a checker is any code
        if b["checker"] is None or not runs_own(b):   # it fails on b's own answers too: broken, which says nothing
            raise
        return False


def both_pass(new, old, lineup, back, old_tests, new_tests):
    """(True, None) when each solution passes the other's tests, else (False, a failing test). Sameness needs both, so a
    definite failure either way settles it, even when the other way could not run; CouldNotRun only when nothing settles it."""
    stuck, stopped = None, []
    ways = ((new, old, lineup, old_tests), (old, new, back, new_tests))
    # A solution can loop for ever on inputs that aren't its own, and waiting out each one takes minutes a pair. The other way
    # round nearly always gives a wrong answer at once, so look for one before waiting, first from the one that has looped less.
    for a, b, order, tests in sorted(ways, key=lambda way: way[0].get("loops", 0)):
        ok, tid, hung = passes(a, b, order, tests[:EXAMPLES_FIRST], glance=True)
        if not ok:
            return False, tid
        stopped.append((a, b, order, hung))
    for a, b, order, hung in stopped:   # one small test it never finishes on is enough, so don't wait for all of them
        try:
            if hung and not passes(a, b, order, hung)[0]:
                return False, hung[0]["id"]
        except CouldNotRun:
            pass
    for a, b, order, tests in ways:
        try:
            ok, tid, _ = passes(a, b, order, tests)
        except CouldNotRun as e:
            stuck = stuck or e
            continue
        if not ok:
            return False, tid
    if stuck:
        raise stuck
    return True, None


def same_dsa(new, old):
    """('same', None) or ('different', why) or ('not comparable', why)."""
    if shape(new["q"]) is None or shape(old["q"]) is None:
        return "not comparable", "a class design"
    if shape(new["q"]) != shape(old["q"]):
        return "not comparable", "different parameter or return types"
    why = "no way of lining up the parameters worked"
    stuck = None     # a lineup that could not run is not the end: another lineup may be the real one and settle it
    for lineup in lineups(new, old):
        back = [lineup.index(i) for i in range(len(lineup))]    # old's parameters given to the new question's solution, inverted
        try:
            ok, tid = both_pass(new, old, lineup, back, old["tests"][:EXAMPLES_FIRST], new["tests"][:EXAMPLES_FIRST])
            if not ok:
                why = f"fails {tid}"
                continue
            if (new["dir"] / "tests/large.py").exists() and len(new["tests"]) < len(new["raw"]):
                full(new)
            if (old["dir"] / "tests/large.py").exists() and len(old["tests"]) < len(old["raw"]):
                full(old)
            ok, tid = both_pass(new, old, lineup, back, old["tests"], new["tests"])
        except CouldNotRun as e:
            stuck = stuck or e
            continue
        if ok:
            return "same", None
        why = f"fails {tid}"
    if stuck:
        raise stuck
    return "different", why


# ------------------------------------------------------------------------------------------------ SQL

def load_sql(qid, root=None):
    d = (root or CAT) / "questions/sql" / qid
    q = yaml.safe_load((d / "question.yaml").read_text())
    sol = yaml.safe_load((d / "solutions/solutions.yaml").read_text())
    ref = next(a for a in sol["approaches"] if a["optimal"])
    return {"id": qid, "q": q, "schema": (d / "schema.sql").read_text(), "query": (d / "solutions" / ref["file"]).read_text(),
            "datasets": yaml.safe_load((d / "tests/datasets.yaml").read_text()), "expected": json.loads((d / "tests/expected.json").read_text()),
            "ordered": q["output"]["ordered"], "tol": q["compare"].get("tolerance", 1e-9)}


def table_shapes(schema):
    """{table: [column types in order]}"""
    conn = sqlite3.connect(":memory:")
    conn.executescript(schema)
    out = {}
    for (t,) in conn.execute("select name from sqlite_master where type='table' and name not like 'sqlite_%'").fetchall():
        out[t] = [(c[2] or "").upper() for c in conn.execute(f'pragma table_info("{t}")')]
    return out


def table_maps(a, b):
    """Ways to send each of a's tables to a table of b with the same column types."""
    sa, sb = table_shapes(a["schema"]), table_shapes(b["schema"])
    if sorted(map(tuple, sa.values())) != sorted(map(tuple, sb.values())):
        return []
    names = list(sa)
    slots = [[t for t in sb if sb[t] == sa[n]] for n in names]
    return [dict(zip(names, c)) for c in itertools.product(*slots) if len(set(c)) == len(c)][:PERMUTATIONS]


def moved(src, dataset, mapping, dst):
    """The src question's dataset, loaded into the src tables, copied into the dst tables by position."""
    import sql  # the SQL verifier: the same connection and the same judge rules
    s = sql.connect(src["schema"], dataset["sql"])
    d = sql.connect(dst["schema"], "")
    for t_src, t_dst in mapping.items():
        rows = s.execute(f'select * from "{t_src}" order by rowid').fetchall()
        if rows:
            d.executemany(f'insert into "{t_dst}" values ({",".join("?" * len(rows[0]))})', rows)
    return d


def runs_on(a, b, mapping):
    """Does a's query give b's expected table on every one of b's datasets? (b's datasets are copied into a's tables.)"""
    import sql
    inverse = {v: k for k, v in mapping.items()}    # b's table -> a's table
    for ds in b["datasets"]:
        try:
            conn = moved(b, ds, inverse, a)
        except sqlite3.Error as e:      # the other question's rows break this schema's own rules: not the same question
            return False, ds["id"], f"rows do not fit: {e}"[:80]
        try:
            got = sql.run_select(conn, a["query"], 5)
        except sql.QueryError as e:       # a timeout, a syntax error or a row limit says nothing about the questions
            raise CouldNotRun(f"{a['id']} on {ds['id']}: {str(e)[:80]}")
        want = b["expected"][ds["id"]]
        ok, why = sql.compare({"columns": want["columns"], "rows": want["rows"]}, {"columns": want["columns"], "rows": got["rows"]}, b["ordered"], b["tol"]) \
            if len(got["columns"]) == len(want["columns"]) else (False, "a different number of columns")
        if not ok:
            return False, ds["id"], why
    return True, None, None


def same_sql(new, old):
    maps = table_maps(new, old)
    if not maps:
        return "not comparable", "different table shapes"
    why = "no way of matching the tables worked"
    for mapping in maps:        # new's table -> old's table
        back = {v: k for k, v in mapping.items()}
        ok, ds, err = runs_on(new, old, mapping)
        if ok:
            ok, ds, err = runs_on(old, new, back)
        if ok:
            return "same", None
        why = f"fails {ds}: {err}"
    return "different", why


# ------------------------------------------------------------------------------------------------ driver

def apart(domain):
    """The pairs repeat_apart.yaml settles as two questions: {a pair of ids}. One that names a question that isn't there is an error."""
    out = set()
    for x in yaml.safe_load((HERE / "repeat_apart.yaml").read_text()):
        if x.get("domain", "dsa") != domain:
            continue
        gone = [i for i in x["pair"] if not (CAT / f"questions/{domain}" / i).is_dir()]
        if len(set(x["pair"])) != 2 or not x.get("why") or gone:
            raise SystemExit(f"repeat_apart.yaml: {x['pair']} needs two questions of the catalog and a why" + (f"; not in it: {', '.join(gone)}" if gone else ""))
        out.add(frozenset(x["pair"]))
    return out


COULD_NOT = []


SKIPPED = []


def check(domain, new_id, others):
    load, same = (load_dsa, same_dsa) if domain == "dsa" else (load_sql, same_sql)
    new = load(new_id, Path(ARG("from")) if ARG("from") else None)
    found, compared, settled = [], 0, apart(domain)
    for oid in others:
        if oid == new_id:
            continue
        if frozenset((new_id, oid)) in settled:
            print(f"  apart {oid}: settled in repeat_apart.yaml")
            continue
        try:
            if domain == "dsa" and shape_of(oid) != shape(new["q"]):
                continue
            old = load(oid)
        except Exception as e:  # noqa: BLE001 - one question that won't load (a bad file) is counted, never fatal
            print(f"  skipped {oid}: {type(e).__name__}: {str(e)[:80]}")
            SKIPPED.append(oid)
            continue
        if domain == "sql" and not table_maps(new, old):
            continue
        try:
            verdict, why = same(new, old)
        except CouldNotRun as e:
            print(f"  could not run against {oid}: {e}")
            COULD_NOT.append(oid)
            continue
        except Exception as e:  # noqa: BLE001
            print(f"  skipped {oid}: {type(e).__name__}: {str(e)[:80]}")
            SKIPPED.append(oid)
            continue
        compared += 1
        if verdict == "same":
            found.append(oid)
            print(f"  SAME  {new_id} = {oid}")
        elif "--verbose" in sys.argv:
            print(f"  {verdict:9} {oid}: {why}")
    return found, compared


def main():
    domain = ARG("domain", "dsa")
    pair = ARG("pair")
    if pair:
        a, b = pair.split(",")
        load, same = (load_dsa, same_dsa) if domain == "dsa" else (load_sql, same_sql)
        try:
            verdict, why = same(load(a), load(b))
        except CouldNotRun as e:
            print(f"could not run ({e})")
            return 2
        except Exception as e:  # noqa: BLE001 - never a traceback, which reads as a repeat
            print(f"could not compare ({type(e).__name__}: {str(e)[:100]})")
            return 2
        print(f"{verdict}" + (f" ({why})" if why else ""))
        return 0 if verdict != "same" else 1
    ids = [a for a in sys.argv[1:] if not a.startswith("--")]
    if len(ids) != 1:
        raise SystemExit(__doc__)
    others = ARG("against").split(",") if ARG("against") else sorted(p.name for p in (CAT / f"questions/{domain}").iterdir())
    found, compared = check(domain, ids[0], others)
    if not found and (COULD_NOT or SKIPPED) and compared == 0:
        print(f"{ids[0]}: every comparison was skipped ({len(COULD_NOT)} could not run, {len(SKIPPED)} did not load); no result")
        return 2
    if not found and (COULD_NOT or SKIPPED):
        print(f"{ids[0]}: {len(COULD_NOT)} could not run and {len(SKIPPED)} did not load (see above); no repeat among the {compared} compared")
        return 2
    print(f"{ids[0]}: " + (f"the same as {', '.join(found)}" if found else "no repeat found among questions that can be compared"))
    if found:
        print("  the same task in other words: one of the two goes. Two real questions with one answer: a maintainer adds the pair to jobs/verify/repeat_apart.yaml")
    return 1 if found else 0


if __name__ == "__main__":
    sys.exit(main())
