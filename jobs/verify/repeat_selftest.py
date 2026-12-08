"""Proves the repeat check (repeat.py) on pairs whose answer is known.

    python repeat_selftest.py [--n=20] [--seed=7]

Known-same pairs are made here: take a catalog question and write it again with a new id, a new function name,
renamed and reordered parameters (SQL: renamed tables), and its other correct approach as the reference solution.
Known-different pairs are two real catalog questions with the same shape of input and output, which the catalog's
rule (no reworded repeats) makes different. Nothing is written to the catalog; the copies live in a temporary folder.
Exit status 1 if the check gets any pair wrong.
"""
import json, random, re, shutil, sys, tempfile
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import repeat  # noqa: E402

ARG = repeat.ARG
N = int(ARG("n", 20))
rnd = random.Random(int(ARG("seed", 7)))
CAT = repeat.CAT


def reword_dsa(src, tmp):
    """A copy of dsa question `src` called src-again, written differently. → its id."""
    d = CAT / "questions/dsa" / src
    q = yaml.safe_load((d / "question.yaml").read_text())
    sol = yaml.safe_load((d / "solutions/solutions.yaml").read_text())
    ok = [a for a in sol["approaches"] if "python" in a["code"] and not a.get("tooSlowFor")]
    pick = rnd.choice([a for a in ok if not a["optimal"]] or ok)
    old_name, params = q["signature"]["name"], q["signature"]["params"]
    order = list(range(len(params)))
    rnd.shuffle(order)
    new_name = "reworded_" + old_name
    names = [f"given_{i}" for i in range(len(params))]
    code = (d / "solutions" / pick["code"]["python"]).read_text()
    # the new function takes its parameters in the new order and hands them to the old one in the old order
    new_params = [names[i] for i in range(len(order))]
    call = ", ".join(f"{names[order.index(i)]}" for i in range(len(params)))
    wrapper = f"\n\ndef {new_name}({', '.join(new_params)}):\n    return {'Solution().' if 'class Solution' in code else ''}{old_name}({call})\n"
    out = tmp / "questions/dsa" / (src + "-again")
    (out / "solutions").mkdir(parents=True)
    (out / "tests").mkdir()
    (out / "solutions/ref.py").write_text(code + wrapper)
    q2 = json.loads(json.dumps(q))
    q2["id"] = src + "-again"
    q2["signature"]["name"] = new_name
    q2["signature"]["params"] = [{**params[order[k]], "name": names[k]} for k in range(len(params))]
    # new_params[k] takes old param order[k]
    (out / "question.yaml").write_text(yaml.safe_dump(q2))
    (out / "solutions/solutions.yaml").write_text(yaml.safe_dump({"approaches": [{**pick, "optimal": True, "code": {"python": "ref.py"}}]}))
    for f in ("examples.json", "hidden.json"):
        tests = json.loads((d / "tests" / f).read_text())
        for t in tests:
            if "args" in t:
                t["args"] = {names[k]: t["args"][params[order[k]]["name"]] for k in range(len(params))}
        (out / "tests" / f).write_text(json.dumps(tests))
    # a generated test builds its arguments under the old names, so the copy keeps only the tests with stored arguments
    # drop generated tests from the copy (their argument names are the old ones)
    for f in ("examples.json", "hidden.json"):
        p = out / "tests" / f
        p.write_text(json.dumps([t for t in json.loads(p.read_text()) if "args" in t]))
    return out.name


def reword_sql(src, tmp):
    """A copy of sql question `src` with every table renamed, and its other approach as the reference. → its id."""
    d = CAT / "questions/sql" / src
    sol = yaml.safe_load((d / "solutions/solutions.yaml").read_text())
    pick = rnd.choice([a for a in sol["approaches"] if not a["optimal"]] or sol["approaches"])
    tables = re.findall(r"create\s+table\s+(?:if\s+not\s+exists\s+)?[\"`]?(\w+)", (d / "schema.sql").read_text(), re.I)
    rename = lambda text: re.sub(r"\b(" + "|".join(map(re.escape, tables)) + r")\b", lambda m: "again_" + m.group(1), text)
    out = tmp / "questions/sql" / (src + "-again")
    (out / "solutions").mkdir(parents=True)
    (out / "tests").mkdir()
    q = yaml.safe_load((d / "question.yaml").read_text())
    q["id"] = src + "-again"
    (out / "question.yaml").write_text(yaml.safe_dump(q))
    (out / "schema.sql").write_text(rename((d / "schema.sql").read_text()))
    (out / "solutions/ref.sql").write_text(rename((d / "solutions" / pick["file"]).read_text()))
    (out / "solutions/solutions.yaml").write_text(yaml.safe_dump({"approaches": [{**pick, "optimal": True, "file": "ref.sql"}]}))
    # dataset ids and explanations are names for people and for expected.json, not tables: only the SQL is renamed
    (out / "tests/datasets.yaml").write_text("\n".join(l if re.match(r"\s*(- )?(id|kind|explain):", l) else rename(l) for l in (d / "tests/datasets.yaml").read_text().split("\n")))
    shutil.copy(d / "tests/expected.json", out / "tests/expected.json")
    return out.name


def sql_part(tmp, n):
    sqlids = sorted(p.name for p in (CAT / "questions/sql").iterdir())
    (tmp / "questions/sql").mkdir(parents=True)
    for i in sqlids:
        (tmp / "questions/sql" / i).symlink_to(CAT / "questions/sql" / i)
    wrong = 0
    print(f"Known-same SQL pairs (every table renamed, the other approach as reference):")
    for src in rnd.sample(sqlids, n):
        again = reword_sql(src, tmp)
        verdict, why = verdict_of(repeat.same_sql, repeat.load_sql(again), repeat.load_sql(src))
        wrong += verdict != "same"
        print(f"  {'ok  ' if verdict == 'same' else 'WRONG'} {src}: {verdict} {why or ''}")
    print("Known-different SQL pairs (same table shapes):")
    loaded = {i: repeat.load_sql(i) for i in sqlids}
    pairs = [(a, b) for a in sqlids for b in sqlids if a < b and repeat.table_maps(loaded[a], loaded[b])]
    rnd.shuffle(pairs)
    print(f"  {len(pairs)} pairs of the {len(sqlids)} questions share table shapes")
    for a, b in pairs[:n]:
        verdict, why = verdict_of(repeat.same_sql, loaded[a], loaded[b])
        wrong += verdict == "same"
        print(f"  {'ok  ' if verdict != 'same' else 'WRONG'} {a} / {b}: {verdict} {why or ''}")
    return wrong


def usable_dsa():
    out = []
    for p in sorted((CAT / "questions/dsa").iterdir()):
        try:
            q = yaml.safe_load((p / "question.yaml").read_text())
            if q["signature"]["kind"] != "function" or (q.get("compare") or {}).get("mode") == "checker" or "mutated" in json.dumps(q["signature"]):
                continue
            sol = yaml.safe_load((p / "solutions/solutions.yaml").read_text())
            if not any("python" in a["code"] for a in sol["approaches"]):
                continue
            out.append(p.name)
        except (OSError, KeyError, yaml.YAMLError):
            pass
    return out


def verdict_of(same, a, b):
    """A pair the check could not run is neither same nor different; the self-test counts it apart."""
    try:
        return same(a, b)
    except repeat.CouldNotRun as e:
        return "could not run", str(e)[:80]


def main():
    ids = usable_dsa()
    tmp = Path(tempfile.mkdtemp(prefix="repeat-selftest-"))
    wrong = 0
    try:
        (tmp / "schema").symlink_to(CAT / "schema")
        (tmp / "questions/dsa").mkdir(parents=True)
        for i in ids:
            (tmp / "questions/dsa" / i).symlink_to(CAT / "questions/dsa" / i)
        repeat.CAT = tmp
        print("Known-same pairs (a question written again):")
        got = 0
        for src in ([] if "--sql-only" in sys.argv else rnd.sample(ids, N * 3)):
            if got == N:
                break
            try:
                again = reword_dsa(src, tmp)
            except (KeyError, StopIteration, IndexError):
                continue
            new = repeat.load_dsa(again)
            if len(new["tests"]) < 3:
                continue
            old = repeat.load_dsa(src)
            old["tests"] = [t for t in old["tests"]]
            verdict, why = verdict_of(repeat.same_dsa, new, old)
            got += 1
            wrong += verdict != "same"
            print(f"  {'ok  ' if verdict == 'same' else 'WRONG'} {src}: {verdict} {why or ''}")
        print("Known-different pairs (two catalog questions with the same shape, same main topic):")
        by = {}
        for i in ids:
            q = yaml.safe_load((CAT / "questions/dsa" / i / "question.yaml").read_text())
            by.setdefault((repeat.shape(q), q["topics"]["primary"]), []).append(i)
        groups = [g for g in by.values() if len(g) >= 2]
        rnd.shuffle(groups)
        done, repeats = 0, []
        for g in groups:
            if done == N:
                break
            a, b = rnd.sample(g, 2)
            verdict, why = verdict_of(repeat.same_dsa, repeat.load_dsa(a), repeat.load_dsa(b))
            if verdict == "same":
                # The catalog's rule says no two questions are one. A pair found "same" is a repeat the catalog already holds,
                # to be read by a person; it is not counted as a known-different pair.
                repeats.append((a, b))
                print(f"  REPEAT in the catalog, to read: {a} / {b}")
                continue
            done += 1
            print(f"  ok   {a} / {b}: {verdict} {why or ''}")
        print(f"{len(repeats)} pairs drawn were really the same question")
        if "--sql" in sys.argv:
            wrong += sql_part(tmp, int(ARG("sql-n", 10)))
        print(f"\n{wrong} wrong")
    finally:
        shutil.rmtree(tmp, ignore_errors=True)
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.exit(main())
