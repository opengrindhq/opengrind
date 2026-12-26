"""Finds every pair of questions in the catalog that are the same question, by running code.

    python repeat_scan.py [--jobs=N] [--out=FILE]

Every DSA pair with the same shape of input and output, and every SQL pair with the same table shapes, both ways. Comparing
all pairs at full cost would take hours, so it works in two steps: first each question's reference solution runs on the first
examples of every other question of its shape (one process per question and way of lining up the parameters), and only the pairs
where each solution passes the other's examples go through the full check in repeat.py. Prints the pairs and writes them as JSON.
"""
import collections, functools, itertools, json, multiprocessing, sys, time
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import repeat  # noqa: E402
import runner  # noqa: E402

ARG = repeat.ARG
CAT = repeat.CAT
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
FIRST = 2   # examples of each question the pre-step runs


@functools.lru_cache(maxsize=None)
def dsa(qid):
    return repeat.load_dsa(qid)


def groups():
    g = collections.defaultdict(list)
    for p in sorted((CAT / "questions/dsa").iterdir()):
        try:
            sh = repeat.shape(yaml.load((p / "question.yaml").read_text(), Loader=LOADER))
        except Exception as e:  # noqa: BLE001 - one bad file leaves out one question and is said so
            print(f"  not scanned: {p.name} ({type(e).__name__})", flush=True)
            continue
        if sh:
            g[sh].append(p.name)
    return [v for v in g.values() if len(v) > 1]


def passing(a_id, others):
    """The questions in `others` whose first examples this question's solution gets right."""
    a = dsa(a_id)
    tally_pre = collections.Counter()
    by_lineup = collections.defaultdict(list)
    for b_id in others:
        if b_id == a_id:
            continue
        try:
            b = dsa(b_id)
            for lineup in repeat.lineups(a, b):
                by_lineup[lineup].append(b)
        except Exception:  # noqa: BLE001 - one question that won't load or line up leaves the rest of its group alone
            tally_pre["a question did not load or line up"] += 1
    ok = set()
    tally = tally_pre
    for lineup, bs in by_lineup.items():
        names_a = [p["name"] for p in a["sig"]["params"]]
        tests, owner = [], {}
        for b in bs:
            names_b = [p["name"] for p in b["sig"]["params"]]
            for t in b["tests"][:FIRST]:
                tid = f"{b['id']}:{t['id']}"
                tests.append({"id": tid, "args": {names_a[i]: t["args"][names_b[j]] for i, j in enumerate(lineup)}})
                owner[tid] = (b, t)
        if not tests:
            continue
        try:
            got = runner.run("python", a["code"], a["sig"], tests, per_test_s=3, total_s=300)
        except Exception:  # noqa: BLE001 - one question's failure must not stop the scan
            tally["run crashed"] += 1
            continue
        bad = set()
        for tid, (b, t) in owner.items():
            r = got[tid]
            if r.get("kind") in ("timeout", "crash", "internal", "compile", "load", "exception"):
                tally[r["kind"]] += 1
            if "value" not in r or not runner.matches(t["expected"], r["value"], b["compare"], t["args"], b["checker"]):
                bad.add(b["id"])
        ok |= {b["id"] for b in bs} - bad
    return a_id, sorted(ok), dict(tally)


def work(args):
    a_id, others = args
    try:
        return passing(a_id, others)
    except Exception as e:  # noqa: BLE001 - counted, and it takes only this question out
        return a_id, [], {"question failed to load or run": 1}


def confirm(pair):
    a_id, b_id = pair
    try:
        verdict, _ = repeat.same_dsa(dsa(a_id), dsa(b_id))
    except Exception as e:  # noqa: BLE001
        return pair, f"could not run: {str(e)[:80]}"
    return pair, verdict


def title(domain, qid):
    return yaml.load((CAT / f"questions/{domain}" / qid / "question.yaml").read_text(), Loader=LOADER)["title"]


def main():
    jobs = int(ARG("jobs", max(2, (multiprocessing.cpu_count() or 4) - 3)))
    started = time.time()
    gs = groups()
    tasks = [(a, g) for g in gs for a in g]
    print(f"DSA: {sum(len(g) * (len(g) - 1) // 2 for g in gs)} pairs share a shape, in {len(gs)} groups; {jobs} processes", flush=True)
    edges = {}
    with multiprocessing.Pool(jobs) as pool:
        failures = collections.Counter()
        for i, (a, ok, tally) in enumerate(pool.imap_unordered(work, tasks, chunksize=4), 1):
            edges[a] = set(ok)
            failures.update(tally)
            if i % 500 == 0:
                print(f"  {i}/{len(tasks)} questions run, {time.time() - started:.0f}s", flush=True)
        settled = repeat.apart("dsa")
        cands = sorted({tuple(sorted((a, b))) for a, bs in edges.items() for b in bs if a in edges.get(b, ()) and frozenset((a, b)) not in settled})
        print(f"  runs that did not give an answer: {dict(failures) or 'none'}", flush=True)
        print(f"  {len(cands)} pairs where each passes the other's first examples; checking in full", flush=True)
        verdicts = list(pool.imap_unordered(confirm, cands))
        found = [p for p, v in verdicts if v == "same"]
        unsure = [(p, v) for p, v in verdicts if v not in ("same", "different")]
        print(f"  full check: {len(found)} the same, {len(verdicts) - len(found) - len(unsure)} different, {len(unsure)} could not be run {[v for _, v in unsure][:3]}", flush=True)
    found.sort()
    dsa_time = time.time() - started
    print(f"DSA scan: {dsa_time:.0f}s, {len(found)} pairs the same")
    # SQL: few enough pairs to check each in full
    sqlids = sorted(p.name for p in (CAT / "questions/sql").iterdir())
    loaded = {i: repeat.load_sql(i) for i in sqlids}
    s_started = time.time()
    settled = repeat.apart("sql")
    sql_pairs = [(a, b) for a, b in itertools.combinations(sqlids, 2) if frozenset((a, b)) not in settled and repeat.table_maps(loaded[a], loaded[b])]
    sql_found = [(a, b) for a, b in sql_pairs if repeat.same_sql(loaded[a], loaded[b])[0] == "same"]
    print(f"SQL scan: {time.time() - s_started:.0f}s, {len(sql_pairs)} pairs share table shapes, {len(sql_found)} the same")
    out = {"seconds": round(time.time() - started), "dsa_shape_pairs": sum(len(g) * (len(g) - 1) // 2 for g in gs), "dsa": [{"a": a, "b": b, "a_title": title("dsa", a), "b_title": title("dsa", b)} for a, b in found],
           "sql_shape_pairs": len(sql_pairs), "sql": [{"a": a, "b": b, "a_title": title("sql", a), "b_title": title("sql", b)} for a, b in sql_found]}
    if ARG("out"):
        Path(ARG("out")).write_text(json.dumps(out, indent=1))
    for x in out["dsa"] + out["sql"]:
        print(f"  {x['a']}  ({x['a_title']})  =  {x['b']}  ({x['b_title']})")
    print(f"total {out['seconds']}s")


if __name__ == "__main__":
    main()
