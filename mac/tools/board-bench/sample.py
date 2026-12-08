#!/usr/bin/env python3
"""Draw the board bench's test questions and test moments by rule, from the catalog's own data.

Needs Python 3.9+ and PyYAML (the repo's .venv has it). Nothing else.

  sample.py draw dev                 the dev set: 60 questions authors may read, with their moments
  sample.py draw sealed --out FILE   the sealed set for a run; without --out it prints the table only
  sample.py check                    both draws: disjoint, the same ids twice, and the preflight
  sample.py seal                     the sealed seed and the files it is the hash of

Strata, all read from data:
  category   the taxonomy category that holds the question's track
  subtopic   the taxonomy track inside that category (rules.json strata.subtopic_level can make it the topic)
  types      the outer name of every type in the question's signature (list<int> is list), plus the signature's
             kind when it is not a function; a query question has table and rows; a question with no signature, none.
             A question sits in one types stratum per name it has.
  answer     the answer type the taxonomy gives the track, or else its category

A draw ranks questions by sha256(seed, id). It gives n places to the subtopics in proportion to their catalog counts
(largest remainder) and fills each with its lowest-ranked questions. Then every stratum of more than five questions
that no pick covers gets its lowest-ranked question, so a draw is larger than n when there are such strata. Each pick
carries a weight, the number of catalog questions it stands for in its subtopic; a headline is the weighted mean.

Test moments come from each drawn question's own files: its task (the opening), its first example, a typed mutation
of that example, each wrong idea with its trap input, and one estimate said aloud. The preflight fails when a prompt
file holds a distinctive token of any moment: a name or value the moment holds that occurs in at most 1% of the
catalog's questions and is not a word of the format's own vocabulary.
"""
import argparse
import hashlib
import json
import re
import sqlite3
import subprocess
import sys
from collections import Counter
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
RULES = HERE / "rules.json"
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
DIMENSIONS = ("subtopic", "types", "category", "answer")  # floors are taken in this order: finest first
TOKEN = re.compile(r"[A-Za-z_][A-Za-z0-9_]*|\d+(?:\.\d+)?")
JOINED = re.compile(r"[A-Za-z0-9_]+(?:-[A-Za-z0-9_]+)+")
PROPER = re.compile(r"(?<=[a-z0-9,;:)] )([A-Z][a-z]+)\b")


def sha(*parts):
    return hashlib.sha256("\n".join(str(p) for p in parts).encode()).hexdigest()


def read_yaml(path):
    return yaml.load(path.read_text(encoding="utf-8"), Loader=LOADER)


# ---------------------------------------------------------------- the population and its strata

class Question:
    __slots__ = ("id", "dir", "category", "track", "topic", "types", "answer", "subtopic")

    def strata(self, dim):
        return self.types if dim == "types" else (getattr(self, dim),)


def taxonomy_index(tax):
    """track id -> list of (category id, track answer or category answer, topic keys)."""
    index = {}
    for cat in tax.get("categories") or []:
        for tr in cat.get("tracks") or []:
            index.setdefault(tr["id"], []).append((cat["id"], tr.get("answer") or cat.get("answer"), sorted(tr.get("topics") or {})))
    return index


def outer(type_name):
    return str(type_name).split("<", 1)[0].strip()


def signature_types(sig):
    names = set()
    if sig.get("kind") and sig["kind"] != "function":
        names.add(sig["kind"])
    for p in (sig.get("params") or []) + (sig.get("constructor") or []):
        names.add(outer(p["type"]))
    if sig.get("returns") is not None:
        names.add(outer(sig["returns"]))
    for m in sig.get("methods") or []:
        for p in m.get("params") or []:
            names.add(outer(p["type"]))
        if m.get("returns") is not None:
            names.add(outer(m["returns"]))
    return names


def question_types(q, qdir):
    sig = q.get("signature")
    if not sig and (qdir / "build.yaml").exists():
        sig = (read_yaml(qdir / "build.yaml") or {}).get("signature")
    names = signature_types(sig) if sig else set()
    if (qdir / "schema.sql").exists():
        names.add("table")
    if isinstance(q.get("output"), dict) and q["output"].get("columns"):
        names.add("rows")
    return tuple(sorted(names)) or ("none",)


def place(q, index):
    """(category, track, topic) from the question's own fields and the taxonomy."""
    primary = (q.get("topics") or {}).get("primary")
    if primary:
        track, _, topic = primary.partition("/")
        homes = [h for h in index.get(track, []) if h[0] == q.get("domain")] or index.get(track, [])
    else:
        track, topic = q.get("track"), q.get("category")
        homes = index.get(track, [])
    if len(homes) != 1:
        raise SystemExit(f"{q.get('id')}: track {track!r} is in {len(homes)} taxonomy categories")
    category, answer, _ = homes[0]
    return category, track, topic, answer


def load_population(root, rules):
    cat = root / "catalog"
    index = taxonomy_index(read_yaml(cat / "taxonomy.yaml"))
    level = rules["strata"]["subtopic_level"]
    out, seen = [], {}
    for path in sorted((cat / "questions").glob("**/question.yaml")):
        q = read_yaml(path) or {}
        qid = q.get("id")
        if not qid:
            raise SystemExit(f"{path}: no id")
        if qid in seen:
            raise SystemExit(f"id {qid} is in both {seen[qid]} and {path.parent}")
        seen[qid] = path.parent
        x = Question()
        x.id, x.dir = qid, path.parent
        x.category, x.track, x.topic, x.answer = place(q, index)
        x.subtopic = f"{x.track}/{x.topic}" if level == "topic" else x.track
        x.types = question_types(q, path.parent)
        out.append(x)
    return out, index


def taxonomy_strata(tax, level):
    """Every category, subtopic and answer type the taxonomy names, to report the ones no question uses."""
    found = {"category": set(), "subtopic": set(), "answer": set()}
    for cat in tax.get("categories") or []:
        found["category"].add(cat["id"])
        found["answer"].add(cat.get("answer"))
        for tr in cat.get("tracks") or []:
            found["answer"].add(tr.get("answer") or cat.get("answer"))
            if level == "topic":
                found["subtopic"].update(f"{tr['id']}/{t}" for t in tr.get("topics") or {})
            else:
                found["subtopic"].add(tr["id"])
    found["answer"].discard(None)
    return found


# ---------------------------------------------------------------- the draw

def draw(population, seed, n, floor_above=5, exclude=frozenset()):
    """Return (picks, unsampled): picks is a list of (question, why) in pick order.

    n places go to subtopics in proportion to their catalog counts (largest remainder). Then every stratum of more
    than floor_above questions that no pick covers gets its lowest-ranked question, so the size can pass n."""
    pool = sorted((q for q in population if q.id not in exclude), key=lambda q: sha(seed, q.id))
    counts = {d: Counter(v for q in population for v in q.strata(d)) for d in DIMENSIONS}
    total = len(population)
    chosen, picks, unsampled = set(), [], []

    def take(q, why):
        chosen.add(q.id)
        picks.append((q, why))

    cells = counts["subtopic"]
    quota = {c: n * k // total for c, k in cells.items()}
    left = n - sum(quota.values())
    for c in sorted(cells, key=lambda c: (-(n * cells[c] % total), c))[:left]:
        quota[c] += 1
    for c in sorted(cells):
        for q in [q for q in pool if q.subtopic == c][:quota[c]]:
            take(q, "share")

    for dim in DIMENSIONS:
        for value in sorted(v for v, k in counts[dim].items() if k > floor_above):
            if any(value in q.strata(dim) for q, _ in picks):
                continue
            q = next((q for q in pool if q.id not in chosen and value in q.strata(dim)), None)
            if q is None:
                unsampled.append({"dimension": dim, "stratum": value, "catalog": counts[dim][value],
                                  "why": "every question in it is in the dev set"})
            else:
                take(q, f"floor {dim}={value}")

    drawn = {d: Counter(v for q, _ in picks for v in q.strata(d)) for d in DIMENSIONS}
    for dim in DIMENSIONS:
        for value, k in sorted(counts[dim].items()):
            if not drawn[dim][value] and not any(u["dimension"] == dim and u["stratum"] == value for u in unsampled):
                unsampled.append({"dimension": dim, "stratum": value, "catalog": k,
                                  "why": f"{k} questions, so no floor, and a share of {n * k / total:.2f} of one place"})
    return picks, unsampled


def weights(population, picks):
    """How many catalog questions each pick stands for, by its subtopic. A headline is the weighted mean."""
    catalog = Counter(q.subtopic for q in population)
    drawn = Counter(q.subtopic for q, _ in picks)
    return {q.id: round(catalog[q.subtopic] / drawn[q.subtopic], 3) for q, _ in picks}


def stratum_table(population, picks, n):
    total = len(population)
    rows = []
    for dim in DIMENSIONS:
        catalog = Counter(v for q in population for v in q.strata(dim))
        drawn = Counter(v for q, _ in picks for v in q.strata(dim))
        for value in sorted(catalog, key=lambda v: (-catalog[v], v)):
            rows.append({"dimension": dim, "stratum": value, "catalog": catalog[value], "drawn": drawn[value],
                         "share": round(n * catalog[value] / total, 2)})
    return rows


# ---------------------------------------------------------------- seeds

def files_matching(root, patterns):
    found = set()
    for pattern in patterns:
        for p in root.glob(pattern):
            rel = p.relative_to(root)
            if p.is_file() and not any(part.startswith(".") for part in rel.parts):
                found.add(rel.as_posix())
    return sorted(found)


def sealed_seed(root, rules):
    files = files_matching(root, rules["sealed"]["under_test"])
    h = hashlib.sha256()
    for rel in files:
        h.update(rel.encode() + b"\0" + hashlib.sha256((root / rel).read_bytes()).hexdigest().encode() + b"\n")
    return "sealed " + h.hexdigest(), files


def git_state(root, files):
    try:
        head = subprocess.run(["git", "-C", str(root), "rev-parse", "HEAD"], capture_output=True, text=True).stdout.strip()
        dirty = subprocess.run(["git", "-C", str(root), "status", "--porcelain", "--", *files],
                               capture_output=True, text=True).stdout.strip()
        return {"commit": head or None, "under_test_changed_since_commit": bool(dirty)}
    except OSError:
        return {"commit": None, "under_test_changed_since_commit": None}


def dev_ids(population, rules):
    picks, _ = draw(population, rules["dev"]["seed"], rules["dev"]["n"], rules["strata"]["floor_above"])
    return frozenset(q.id for q, _ in picks)


# ---------------------------------------------------------------- test moments, from each question's own data

def yaml_docs(qdir):
    for p in sorted(qdir.glob("**/*.yaml")):
        try:
            doc = read_yaml(p)
        except yaml.YAMLError:
            continue
        if isinstance(doc, dict):
            yield p, doc


def stage_order(qdir):
    if (qdir / "build.yaml").exists():
        return [s.get("id") for s in (read_yaml(qdir / "build.yaml") or {}).get("stages") or []]
    return []


def test_cases(qdir):
    """Every stored test case by id: JSON lists of cases, SQL datasets, and SQL expected results."""
    cases, expected = {}, {}
    for p in sorted(qdir.glob("tests/**/*.json")):
        data = json.loads(p.read_text(encoding="utf-8"))
        if isinstance(data, list):
            for c in data:
                if isinstance(c, dict) and "id" in c:
                    cases.setdefault(c["id"], c)
        elif isinstance(data, dict) and p.name == "expected.json":
            expected.update(data)
    for p in sorted(qdir.glob("tests/**/datasets.yaml")):
        for c in read_yaml(p) or []:
            if isinstance(c, dict) and "id" in c:
                cases.setdefault(c["id"], dict(c, expected=expected.get(c["id"])))
    return cases


def first_example(qdir):
    stages = stage_order(qdir)
    rank = {s: i for i, s in enumerate(stages)}
    files = sorted(qdir.glob("tests/**/examples.json"),
                   key=lambda p: (rank.get(p.parent.name, len(rank)), p.as_posix()))
    for p in files:
        data = json.loads(p.read_text(encoding="utf-8"))
        if data:
            return data[0]
    expected = {}
    for p in sorted(qdir.glob("tests/**/expected.json")):
        expected.update(json.loads(p.read_text(encoding="utf-8")))
    for p in sorted(qdir.glob("tests/**/datasets.yaml")):
        for c in read_yaml(p) or []:
            if c.get("kind") == "example":
                return dict(c, expected=expected.get(c["id"]))
    return None


def case_input(case):
    if case is None:
        return None
    if "args" in case:
        return case["args"]
    if "sql" in case:
        return {"sql": case["sql"]}
    if "generator" in case:
        return {"generator": case["generator"], "seed": case.get("seed")}
    return None


def leaves(value, path=()):
    if isinstance(value, list):
        for i, v in enumerate(value):
            yield from leaves(v, path + (i,))
    elif isinstance(value, dict):
        for k in sorted(value):
            yield from leaves(value[k], path + (k,))
    elif value is not None:
        yield path, value


def mutate_leaf(v):
    """A change of one value that keeps its JSON type."""
    if isinstance(v, bool):
        return not v
    if isinstance(v, (int, float)):
        return v + 1
    if isinstance(v, str):
        if len(v) == 1:
            return chr(ord(v) + 1)
        turned = v[1:] + v[:1]
        return turned if turned != v else v[:-1]
    return None


def set_path(value, path, new):
    value = json.loads(json.dumps(value))
    target = value
    for step in path[:-1]:
        target = target[step]
    target[path[-1]] = new
    return value


def sql_literal(v):
    if v is None:
        return "NULL"
    if isinstance(v, str):
        return "'" + v.replace("'", "''") + "'"
    return repr(v)


def mutate_sql(qdir, sql, seed, qid):
    """Load the schema and the example rows into SQLite, change one value that is not a primary key, and write the rows
    back out. A number goes up by one; a text takes another value its column already holds, so a date stays a date and
    a code stays a code. A change SQLite refuses (a unique or check rule) passes to the next cell."""
    schema = qdir / "schema.sql"
    if not schema.exists():
        return None
    db = sqlite3.connect(":memory:")
    try:
        db.executescript(schema.read_text(encoding="utf-8"))
        db.executescript(sql)
        tables = [r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type='table' ORDER BY name")]
        cells = []
        for t in tables:
            cols = [(r[1], r[5]) for r in db.execute(f'PRAGMA table_info("{t}")')]
            for rowid, *values in db.execute(f'SELECT rowid, * FROM "{t}" ORDER BY rowid'):
                for (col, pk), v in zip(cols, values):
                    if not pk and v is not None:
                        cells.append((t, col, rowid, v))
        cells.sort(key=lambda c: sha(seed, qid, "mutation", *c[:3]))
        for t, col, rowid, old in cells:
            if isinstance(old, str):
                others = sorted({v for tt, cc, _, v in cells if (tt, cc) == (t, col) and v != old}, key=str)
                new = others[0] if others else None
            else:
                new = mutate_leaf(old)
            if new in (None, old):
                continue
            try:
                db.execute(f'UPDATE "{t}" SET "{col}" = ? WHERE rowid = ?', (new, rowid))
            except sqlite3.DatabaseError:
                continue
            lines = []
            for table in tables:
                names = [r[1] for r in db.execute(f'PRAGMA table_info("{table}")')]
                rows = db.execute(f'SELECT * FROM "{table}" ORDER BY rowid').fetchall()
                if rows:
                    lines.append(f"INSERT INTO {table} ({', '.join(names)}) VALUES\n  "
                                 + ",\n  ".join("(" + ", ".join(sql_literal(v) for v in r) + ")" for r in rows) + ";")
            return {"input": {"sql": "\n".join(lines) + "\n"},
                    "changed": {"table": t, "column": col, "row": rowid, "from": old, "to": new}}
        return None
    except sqlite3.DatabaseError:
        return None
    finally:
        db.close()


def mutation(qdir, example, seed, qid):
    """Change one value of the first example. The value takes another value its own parameter already holds in the
    example (for a call sequence, the same argument of the same method), so it stays in the parameter's domain; when
    there is none, a number goes up by one, a flag flips and a text changes by mutate_leaf."""
    inp = case_input(example)
    if not inp or "generator" in inp:
        return None
    if "sql" in inp:
        return mutate_sql(qdir, inp["sql"], seed, qid)
    calls = inp.get("calls") if "inputs" in inp else None
    scope = {"inputs": inp["inputs"]} if calls is not None else inp  # call names are not values

    def slot(path):
        if calls is not None and len(path) >= 3 and isinstance(path[1], int) and path[1] < len(calls):
            return (calls[path[1]], path[2])
        return (path[0],)

    found = [(p, v) for p, v in leaves(scope)]
    for path, old in sorted(found, key=lambda f: sha(seed, qid, "mutation", *f[0])):
        same = sorted({json.dumps(v) for p, v in found if slot(p) == slot(path) and type(v) is type(old) and v != old})
        new = json.loads(same[0]) if same else mutate_leaf(old)
        if new in (None, old):
            continue
        changed = set_path(scope, path, new)
        if calls is not None:
            changed = dict(inp, inputs=changed["inputs"])
        return {"input": changed, "changed": {"at": list(path), "from": old, "to": new}}
    return None


SCALES = ((10 ** 12, "trillion"), (10 ** 9, "billion"), (10 ** 6, "million"), (10 ** 3, "thousand"))


def spoken(value):
    if isinstance(value, bool) or not isinstance(value, (int, float)):
        return str(value)
    for size, word in SCALES:
        if abs(value) >= size:
            n = value / size
            return f"{n:g} {word}"
    return f"{value:g}"


def moments(q, seed):
    """Every test moment the question's data gives. Nothing here names a question or a picture."""
    qdir = q.dir
    doc = read_yaml(qdir / "question.yaml") or {}
    out = []
    if doc.get("task"):
        out.append({"kind": "opening", "said": doc["task"]})
    example = first_example(qdir)
    if example:
        out.append({"kind": "example", "id": example.get("id"), "input": case_input(example),
                    "expected": example.get("expected")})
        m = mutation(qdir, example, seed, q.id)
        if m:
            out.append({"kind": "mutation", "from": example.get("id"), **m, "expected": None,
                        "expected_by": "run the reference solution on the input"})
    cases = test_cases(qdir)
    wrong, assumptions = {}, []
    for path, d in yaml_docs(qdir):
        for w in d.get("wrongApproaches") or []:
            if isinstance(w, dict) and w.get("id") and w["id"] not in wrong:
                wrong[w["id"]] = w
        est = d.get("estimation")
        if isinstance(est, dict):
            assumptions += [a for a in est.get("assumptions") or [] if isinstance(a, dict) and "value" in a]
    for wid in sorted(wrong):
        w = wrong[wid]
        trap = w.get("counterexample")
        case = cases.get(trap) if isinstance(trap, str) else None
        out.append({"kind": "wrong", "id": wid, "idea": w.get("idea"),
                    "trap": {"test": trap if case else None, "input": case_input(case),
                             "said": w.get("say") or (None if case else trap)}})
    if assumptions:
        a = min(assumptions, key=lambda a: sha(seed, q.id, "estimate", a.get("id")))
        said = " ".join(x for x in (f"{a.get('label') or a.get('id')}: about {spoken(a['value'])}", a.get("unit") or "") if x)
        out.append({"kind": "estimate", "id": a.get("id"), "value": a["value"], "said": said})
    return out


# ---------------------------------------------------------------- the preflight

def tokens(text, min_len, min_number_len):
    """Words, numbers and joined names (ratio-greedy, conns_per_gateway), lower-cased."""
    text = str(text)
    out = {t.lower() for t in TOKEN.findall(text) if len(t) >= (min_number_len if t[0].isdigit() else min_len)}
    return out | {t.lower() for t in JOINED.findall(text)}


def names_in_prose(text, vocabulary, min_len, min_num):
    """The tokens of a sentence that name something: joined names, numbers, words capitalised inside a sentence,
    and the question's own vocabulary. Plain words are left out: they are not the question's."""
    text = str(text)
    found = {t.lower() for t in JOINED.findall(text)}
    found |= {t for t in tokens(text, min_len, min_num) if t[0].isdigit() or "_" in t or t in vocabulary}
    found |= {m.group(1).lower() for m in PROPER.finditer(text) if len(m.group(1)) >= min_len}
    return found


def moment_names(m, vocabulary, min_len, min_num):
    """The distinctive candidates of one moment: every id and every value it holds, and the names in its prose."""
    found = set()

    def values(v, keys):
        if isinstance(v, dict):
            for k, x in v.items():
                if keys:
                    found.update(tokens(k, min_len, min_num) | {str(k).lower()})
                values(x, True)
        elif isinstance(v, list):
            for x in v:
                values(x, keys)
        elif isinstance(v, str):
            found.update(tokens(v, min_len, min_num))
        elif v is not None and not isinstance(v, bool):
            found.update(tokens(str(v), min_len, min_num))

    for key in ("id", "from"):
        if m.get(key):
            found.add(str(m[key]).lower())
    for key in ("input", "expected", "value", "changed"):
        if key in m:
            values(m[key], key == "input")
    trap = m.get("trap") or {}
    if trap.get("test"):
        found.add(str(trap["test"]).lower())
    values(trap.get("input"), True)
    for prose in (m.get("said"), m.get("idea"), trap.get("said")):
        if prose:
            found |= names_in_prose(prose, vocabulary, min_len, min_num)
    return found


def question_vocabulary(qdir):
    words = set()
    for _, d in yaml_docs(qdir):
        for w in d.get("vocabulary") or []:
            words |= {t.lower() for t in TOKEN.findall(str(w))}
    return words


def closed_words(schema, min_len, min_num):
    """The format's closed vocabulary from a JSON schema: property names, enum and const values. Its prose is not in
    it, so a question's word in a description stays a finding."""
    found = set()

    def walk(node):
        if isinstance(node, dict):
            for k in node.get("properties") or {}:
                found.update(tokens(k, min_len, min_num) | {k.lower()})
            for v in (node.get("enum") or []) + ([node["const"]] if "const" in node else []):
                if isinstance(v, str):
                    found.update(tokens(v, min_len, min_num) | {v.lower()})
            for k, v in node.items():
                if k not in ("description", "examples", "$comment", "title"):
                    walk(v)
        elif isinstance(node, list):
            for v in node:
                walk(v)

    walk(schema)
    return found


def document_frequency(population, min_len, min_num):
    """In how many questions each token occurs, over every prose file a question has (its .md and .yaml files)."""
    df = Counter()
    for q in population:
        seen = set()
        for p in q.dir.glob("**/*"):
            if p.suffix in (".md", ".yaml") and p.is_file():
                seen |= tokens(p.read_text(encoding="utf-8", errors="replace"), min_len, min_num)
        df.update(seen)
    return df


def preflight(root, rules, population, drawn):
    """drawn: list of (question, moments). Fails when a prompt file holds a distinctive token of a moment.

    Distinctive: a name or value the moment holds, found in at most distinctive_share of the catalog's questions,
    and not a word of the format's own vocabulary (the files under preflight.format_vocabulary)."""
    pf = rules["preflight"]
    min_len, min_num = pf["min_token_length"], pf["min_number_length"]
    limit = pf["distinctive_share"] * len(population)
    df = document_frequency(population, min_len, min_num)
    allowed = set()
    for rel in files_matching(root, pf["format_vocabulary"]):
        allowed |= closed_words(json.loads((root / rel).read_text(encoding="utf-8")), min_len, min_num)
    prompts = {rel: tokens((root / rel).read_text(encoding="utf-8", errors="replace"), min_len, min_num)
               for rel in files_matching(root, pf["prompt_files"])}
    hits = []
    for q, ms in drawn:
        vocabulary = question_vocabulary(q.dir)
        for m in ms:
            mine = {t for t in moment_names(m, vocabulary, min_len, min_num) if df[t] <= limit and t not in allowed}
            for rel, words in prompts.items():
                for t in sorted(mine & words):
                    hits.append({"question": q.id, "moment": m["kind"] + (f" {m['id']}" if m.get("id") else ""),
                                 "token": t, "in_questions": df[t], "prompt_file": rel})
    return {"ok": not hits, "prompt_files": len(prompts), "distinctive_at_most": int(limit), "overlaps": hits}


# ---------------------------------------------------------------- commands

def load_rules(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))


def digest(ids):
    return hashlib.sha256("\n".join(sorted(ids)).encode()).hexdigest()


def make(root, rules, which, n=None):
    population, _ = load_population(root, rules)
    floor = rules["strata"]["floor_above"]
    if which == "dev":
        if n not in (None, rules["dev"]["n"]):
            raise SystemExit("the dev set's size is fixed by rules.json, so the sealed set stays disjoint from it")
        seed, n, exclude, files = rules["dev"]["seed"], rules["dev"]["n"], frozenset(), []
    else:
        seed, files = sealed_seed(root, rules)
        n = n or rules["sealed"]["n"]
        exclude = dev_ids(population, rules)
    picks, unsampled = draw(population, seed, n, floor, exclude)
    level = rules["strata"]["subtopic_level"]
    named = taxonomy_strata(read_yaml(root / "catalog/taxonomy.yaml"), level)
    used = {d: {v for q in population for v in q.strata(d)} for d in ("category", "subtopic", "answer")}
    for dim in ("category", "subtopic", "answer"):
        for value in sorted(named[dim] - used[dim]):
            unsampled.append({"dimension": dim, "stratum": value, "catalog": 0,
                              "why": "named in the taxonomy, no question has it"})
    drawn = [(q, moments(q, seed)) for q, _ in picks]
    weight = weights(population, picks)
    result = {
        "set": which, "seed": seed, "n": n, "size": len(picks), "ids_sha256": digest(q.id for q, _ in picks),
        "excluded": len(exclude), "under_test": files, **(git_state(root, files) if files else {}),
        "strata": stratum_table(population, picks, n), "unsampled": unsampled,
        "preflight": preflight(root, rules, population, drawn),
        "questions": [{"id": q.id, "path": q.dir.relative_to(root).as_posix(), "why": why, "weight": weight[q.id], "category": q.category,
                       "subtopic": q.subtopic, "topic": q.topic, "types": list(q.types), "answer": q.answer,
                       "moments": ms} for (q, why), (_, ms) in zip(picks, drawn)],
    }
    return result, population


def print_summary(result, show_ids):
    print(f"{result['set']} draw: seed {result['seed']}, n {result['n']}, size {result['size']}, "
          f"ids sha256 {result['ids_sha256'][:16]}")
    if result.get("excluded"):
        print(f"drawn from the catalog without the {result['excluded']} dev questions")
    if "commit" in result:
        print(f"commit {result['commit']}, files under test changed since: {result['under_test_changed_since_commit']}")
    dim = None
    for r in result["strata"]:
        if r["dimension"] != dim:
            dim = r["dimension"]
            print(f"\n{dim:<12}{'catalog':>8}{'share':>8}{'drawn':>7}")
        print(f"  {r['stratum'][:28]:<28}{r['catalog']:>6}{r['share']:>8}{r['drawn']:>7}")
    print("\nnot sampled:")
    for u in result["unsampled"]:
        print(f"  {u['dimension']} {u['stratum']}: {u['why']}")
    pf = result["preflight"]
    print(f"\npreflight: {'ok' if pf['ok'] else 'FAILS'} ({pf['prompt_files']} prompt files, "
          f"distinctive = in at most {pf['distinctive_at_most']} questions, {len(pf['overlaps'])} overlaps)")
    for h in pf["overlaps"][:60]:
        who = f"{h['question']} {h['moment']}" if show_ids else h["moment"].split()[0]  # a sealed draw shows no ids
        print(f"  {who}: '{h['token']}' (in {h['in_questions']} questions) in {h['prompt_file']}")
    if show_ids:
        print("\nids:")
        for q in result["questions"]:
            print(f"  {q['id']}  ({q['why']}; {len(q['moments'])} moments)")


def main(argv=None):
    rules_text = "\n".join(f"  - {r}" for r in load_rules(RULES)["rules"])
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter,
                                 epilog="Run rules (rules.json):\n" + rules_text)
    ap.add_argument("--root", default=str(REPO), help="the repo root (tests point it at a small fake catalog)")
    ap.add_argument("--rules", default=str(RULES))
    sub = ap.add_subparsers(dest="cmd", required=True)
    d = sub.add_parser("draw", help="draw the dev or the sealed set")
    d.add_argument("which", choices=("dev", "sealed"))
    d.add_argument("--n", type=int)
    d.add_argument("--out", help="write the whole draw, with moments, as JSON")
    d.add_argument("--json", action="store_true", help="print the whole draw as JSON (dev only)")
    sub.add_parser("check", help="both draws: disjoint, repeatable, preflight")
    sub.add_parser("seal", help="print the sealed seed and the files it hashes")
    a = ap.parse_args(argv)
    root, rules = Path(a.root).resolve(), load_rules(a.rules)

    if a.cmd == "seal":
        seed, files = sealed_seed(root, rules)
        print(seed)
        print("\n".join(files))
        return 0
    if a.cmd == "draw":
        result, _ = make(root, rules, a.which, a.n)
        if a.out:
            Path(a.out).write_text(json.dumps(result, indent=1, ensure_ascii=False) + "\n", encoding="utf-8")
        if a.json and a.which == "dev":
            print(json.dumps(result, indent=1, ensure_ascii=False))
        else:
            print_summary(result, show_ids=a.which == "dev")
        return 0 if result["preflight"]["ok"] else 1
    if a.cmd == "check":
        dev, _ = make(root, rules, "dev")
        sealed, _ = make(root, rules, "sealed")
        again, _ = make(root, rules, "sealed")
        dev_set = {q["id"] for q in dev["questions"]}
        sealed_set = {q["id"] for q in sealed["questions"]}
        problems = []
        if dev_set & sealed_set:
            problems.append(f"dev and sealed share {sorted(dev_set & sealed_set)}")
        if [q["id"] for q in again["questions"]] != [q["id"] for q in sealed["questions"]]:
            problems.append("two sealed draws gave different ids")
        for r in (dev, sealed):
            if not r["preflight"]["ok"]:
                problems.append(f"{r['set']} preflight: {len(r['preflight']['overlaps'])} overlaps")
        print(f"dev {dev['size']} ids {dev['ids_sha256'][:16]}; sealed {sealed['size']} ids {sealed['ids_sha256'][:16]}; "
              f"shared {len(dev_set & sealed_set)}; repeat {'same' if again['ids_sha256'] == sealed['ids_sha256'] else 'DIFFERENT'}")
        for p in problems:
            print("FAIL", p)
        return 1 if problems else 0
    return 2


if __name__ == "__main__":
    sys.exit(main())
