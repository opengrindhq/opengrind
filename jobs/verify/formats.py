"""Checks the fixed formats in formats/, and that a built file matches them.

    python jobs/verify/formats.py                    the formats themselves: run by local.sh check
    python jobs/verify/formats.py --db catalog.db    a built catalog.db matches formats/catalog.sql
    python jobs/verify/formats.py --evidence e.db    an evidence file matches formats/evidence.sql
    python jobs/verify/formats.py --pointer l.json   a pointer is fit to publish, signed by a key in server.json
    python jobs/verify/formats.py --release          this version may ship

Each rule here comes with a broken case that must fail, so a check that stops working stops the check.
"""
import copy
import base64, collections, hashlib, json, re, shutil, sqlite3, subprocess, sys, tempfile
from copy import deepcopy
from datetime import datetime
from pathlib import Path

import jsonschema, yaml

sys.path.insert(0, str(Path(__file__).resolve().parent))  # jobs/publish's tests load this file by path
import figure_format  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
F = ROOT / "formats"
SCHEMAS = ROOT / "catalog/schema"
SERVER_COPY = ROOT / "mac/Sources/OpenGrindSession/Resources/server.json"  # Swift packages only bundle files inside the package
DATA_COPIES = ROOT / "mac/Sources/OpenGrindData/Resources/formats"  # the same reason: the Mac app's copies of the files it builds its databases from
DATA_FILES = ("user.sql", "catalog.sql", "shards.json")
CORE_COPIES = ROOT / "mac/Sources/OpenGrindCore/Resources/Formats"  # the same reason: the files the app's cue reader, sheet and TTS normaliser read
CORE_FILES = ("cues.json", "figure.json", "sheet.json", "client.json", "figure.schema.json", "drawer.json", "pronunciation.json")
LEDGER = "released"  # a copy of user.sql and catalog.sql per released version (rule 2)
API_OPERATIONS = {"health", "signIn", "signInGoogle", "signInGitHubWeb", "me", "createPost", "removePost", "vote", "unvote", "flagPost", "tap", "flagQuestion", "sendReport", "matchQuestion"}
NEVER_PARTS = {"origin", "source", "url", "link", "author", "username", "quote"}  # a part of a name, split on _, in any format
PLAN_OPERATIONS = {"plan", "checkout", "manage", "claude", "chat", "gemini"}
PLAN_ESTIMATES = {"interview", "lesson", "report", "summary"}  # the kinds of session the plan estimates, always sent
PLAN_OPTIONAL_ESTIMATES = {"help", "assisted", "assistedInterview"}  # estimates a reply may leave out: help's falls back to the lesson's; the With AI ones show none until measured
CATEGORY_OF_FOLDER = {"codebase": "debug-review"}  # a folder of catalog/questions named otherwise than its category
PLAN_OPTIONAL_ROLES ={"assistant"}  # roles a reply may leave out, so an older server's reply still parses
PLAN_NEVER = {"price", "cost", "costs", "allowance", "balance", "credit", "credits", "usd", "dollars", "cents", "tokens", "spend", "spent", "budget", "limit"}  # the app is never told an amount
NEVER_IN_CATALOG = {"report_key", "vague"}
NEVER_IN_EVIDENCE = {"text", "body", "location", "country", "date", "day", "precision", "variant", "title", "name", "post"}
JSON_SCHEMA_WORDS = {"type", "required", "properties", "additionalProperties", "items", "enum", "const", "pattern", "minimum", "maximum", "minLength",
                     "maxLength", "minItems", "maxItems", "format", "description", "example", "examples", "$ref", "oneOf", "allOf", "anyOf"}
# Every id column and what it points at. check_formats fails if a new id column isn't here or in REFS_NOT_NEEDED.
REFS = [
    ("track", "category_id", "category", "id"), ("topic", "track_id", "track", "id"), ("question", "category_id", "category", "id"),
    ("question", "track_id", "track", "id"), ("question", "topic_id", "topic", "id"), ("question", "rid", "question_page", "rid"),
    ("question_topic", "rid", "question", "rid"), ("question_former", "qid", "question", "id"), ("question_topic", "topic_id", "topic", "id"), ("ladder", "cid", "company", "cid"),
    ("ladder", "family", "role_family", "id"), ("ladder", "band", "level_band", "id"), ("round_kind", "category_id", "category", "id"),
    ("theme", "category_id", "category", "id"), ("question_page", "rid", "question", "rid"), ("q_stats", "rid", "question", "rid"),
    ("qc", "rid", "question", "rid"), ("qc", "cid", "company", "cid"), ("qc_level", "rid", "question", "rid"), ("qc_level", "cid", "company", "cid"),
    ("qc_level", "family", "role_family", "id"), ("qc_level", "band", "level_band", "id"), ("sighting", "rid", "question", "rid"),
    ("sighting", "cid", "company", "cid"), ("sighting", "stage", "stage", "id"), ("sighting", "family", "role_family", "id"), ("sighting", "band", "level_band", "id"),
    ("c_stats", "cid", "company", "cid"), ("list", "cid", "company", "cid"), ("list", "family", "role_family", "id"), ("list", "band", "level_band", "id"),
    ("list", "category_id", "category", "id"), ("list_group", "lid", "list", "lid"), ("list_group", "parent", "list_group", "gid"),
    ("list_item", "lid", "list", "lid"), ("list_item", "rid", "question", "rid"), ("list_item", "gid", "list_group", "gid"),
    ("list_change", "lid", "list", "lid"), ("list_change", "rid", "question", "rid"), ("loop", "cid", "company", "cid"),
    ("loop", "family", "role_family", "id"), ("loop", "band", "level_band", "id"), ("loop_stage", "loop_id", "loop", "loop_id"),
    ("loop_stage", "stage", "stage", "id"), ("loop_round", "loop_id", "loop", "loop_id"), ("loop_round", "stage", "stage", "id"),
    ("loop_round", "kind", "round_kind", "id"), ("loop_question", "loop_id", "loop", "loop_id"), ("loop_question", "stage", "stage", "id"),
    ("loop_question", "kind", "round_kind", "id"), ("loop_question", "rid", "question", "rid"), ("loop_theme", "loop_id", "loop", "loop_id"),
    ("loop_theme", "theme_id", "theme", "id"), ("post", "cid", "company", "cid"), ("post", "family", "role_family", "id"), ("post", "band", "level_band", "id"),
    ("post_round", "post_id", "post", "post_id"), ("post_round", "stage", "stage", "id"), ("post_round", "kind", "round_kind", "id"),
    ("post_question", "post_id", "post", "post_id"), ("post_question", "rid", "question", "rid"),
]
# The primary tables' own keys; sighting.post_id, since the feed holds only the newest posts; list.kind, a word list.
REFS_NOT_NEEDED = {("company", "cid"), ("list", "lid"), ("list_group", "gid"), ("loop", "loop_id"), ("post", "post_id"), ("sighting", "post_id"),
                   ("list", "kind"), ("question_former", "old_id")}
ID_COLUMN = re.compile(r"^(rid|cid|lid|gid|parent|loop_id|post_id|family|band|stage|kind|[a-z]+_id)$")
errors = []


def fail(message):
    errors.append(message)


def must_fail(label, check):
    """A broken case: `check` must report a problem. What it reports isn't kept."""
    before = len(errors)
    check()
    caught = len(errors) > before
    del errors[before:]
    if not caught:
        fail(f"a broken case passed: {label}")


def valid(instance, schema, where):
    for e in jsonschema.Draft202012Validator(schema).iter_errors(instance):
        fail(f"{where}: {e.message[:200]}")


def rid(text_id):
    return int.from_bytes(hashlib.sha256(text_id.encode()).digest()[:8], "big") & ((1 << 63) - 1)


def load(name, folder=None):
    db = sqlite3.connect(":memory:")
    db.executescript(((folder or F) / name).read_text())
    return db


def schema_of(path):
    return json.loads(Path(path).read_text())


def is_time(text):
    try:
        datetime.strptime(text, "%Y-%m-%dT%H:%M:%SZ")
        return True
    except (TypeError, ValueError):
        return False


def is_month(text):
    return bool(re.fullmatch(r"[0-9]{4}-(0[1-9]|1[0-2])", text or ""))


def ed25519_ok(public, message, signature):
    """RFC 8032 verification, so the check needs no new dependency. Clients and the Publisher use a real library."""
    p, order = 2**255 - 19, 2**252 + 27742317777372353535851937790883648493
    d, root = -121665 * pow(121666, p - 2, p) % p, pow(2, (p - 1) // 4, p)

    def x_for(y, sign):
        xx = (y * y - 1) * pow(d * y * y + 1, p - 2, p) % p
        x = pow(xx, (p + 3) // 8, p)
        if (x * x - xx) % p:
            x = x * root % p
        if (x * x - xx) % p or (x == 0 and sign):
            return None
        return p - x if x % 2 != sign else x

    def point(raw):
        y = int.from_bytes(raw, "little")
        sign, y = y >> 255, y & ((1 << 255) - 1)
        x = None if y >= p else x_for(y, sign)
        return None if x is None else (x, y, 1, x * y % p)

    def add(a, b):
        e, f = (a[1] - a[0]) * (b[1] - b[0]) % p, (a[1] + a[0]) * (b[1] + b[0]) % p
        g, h = 2 * a[3] * b[3] * d % p, 2 * a[2] * b[2] % p
        m, n, o, q = f - e, h - g, h + g, f + e
        return (m * n % p, o * q % p, n * o % p, m * q % p)

    def times(n, a):
        out = (0, 1, 1, 0)
        while n:
            if n & 1:
                out = add(out, a)
            a, n = add(a, a), n >> 1
        return out

    by = 4 * pow(5, p - 2, p) % p
    bx = x_for(by, 0)
    base, key, r, s = (bx, by, 1, bx * by % p), point(public), point(signature[:32]), int.from_bytes(signature[32:], "little")
    if key is None or r is None or s >= order:
        return False
    h = int.from_bytes(hashlib.sha512(signature[:32] + public + message).digest(), "little") % order
    left, right = times(s, base), add(r, times(h, key))
    return (left[0] * right[2] - right[0] * left[2]) % p == 0 and (left[1] * right[2] - right[1] * left[2]) % p == 0


def refused(db, sql, params=(), label=None):
    """A row a schema must refuse, by its own CHECK or key, not by a NOT NULL the case forgot to fill in."""
    db.execute("SAVEPOINT t")
    try:
        db.execute(sql, params)
        fail(f"schema accepted: {label or sql} {params}")
    except sqlite3.IntegrityError as e:
        if "NOT NULL constraint failed" in str(e):
            fail(f"a broken case stopped on a NOT NULL, not its rule: {label or sql}")
    db.execute("ROLLBACK TO t")


def fits(db, sql, params=()):
    db.execute("SAVEPOINT t")
    try:
        db.execute(sql, params)
    except sqlite3.IntegrityError as e:
        fail(f"schema refused a good row: {sql} {params}: {e}")
    db.execute("ROLLBACK TO t")


def cells(db, table, good, bad):
    """`good` must fit; `good` with each bad cell must not."""
    insert = f"INSERT INTO {table} ({','.join(good)}) VALUES ({','.join('?' * len(good))})"
    fits(db, insert, list(good.values()))
    for column, value in bad:
        row = good | {column: value}
        refused(db, insert, list(row.values()), f"{table}.{column} = {value!r}")


def tables_of(db):
    return [r[0] for r in db.execute("SELECT name FROM pragma_table_list WHERE type = 'table' AND name NOT LIKE 'sqlite_%' AND schema = 'main'")]


def columns(db):
    return {t: [c[1] for c in db.execute(f'PRAGMA table_info("{t}")')] for t in tables_of(db)}


def shape(db):
    objects = db.execute("SELECT type, name, sql FROM sqlite_master WHERE name NOT LIKE 'sqlite_%' ORDER BY type, name").fetchall()
    return objects, db.execute("PRAGMA application_id").fetchone()[0], db.execute("PRAGMA user_version").fetchone()[0]


def same_shape(path, schema, optional=()):
    """A built file has exactly the schema's objects, written the same way. A table in `optional` may be missing from a file made
    before it existed; if it is there, it must match."""
    built, want = shape(sqlite3.connect(f"file:{path}?mode=ro", uri=True)), shape(load(schema))
    if built[1:] != want[1:]:
        fail(f"{path}: application_id and user_version are {built[1:]}, want {want[1:]}")
    a, b = {(t, n): s for t, n, s in built[0]}, {(t, n): s for t, n, s in want[0]}
    for key in sorted(a.keys() | b.keys()):
        if key[1] in optional and key not in a:
            continue
        if a.get(key) != b.get(key):
            fail(f"{path}: {key[0]} {key[1]} differs from {schema}")


def strict_tables(db, name):
    for table, strict in db.execute("SELECT name, strict FROM pragma_table_list WHERE type = 'table' AND name NOT LIKE 'sqlite_%' AND schema = 'main'"):
        if not strict:
            fail(f"{name}: {table} isn't STRICT")


def bad_names(db, name, never_whole=frozenset(), never_parts=NEVER_PARTS):
    for table, cols in columns(db).items():
        for column in cols:
            if column in never_whole or set(column.split("_")) & never_parts:
                fail(f"{name}: {table}.{column} is a name kept out of this file")


# --- word lists ----------------------------------------------------------------------------------------------------

def check_taxonomy(tree):
    valid(tree, schema_of(SCHEMAS / "taxonomy.schema.json"), "taxonomy")
    if errors and errors[-1].startswith("taxonomy"):
        return
    for key in ("role_families", "stages", "round_kinds", "named_rounds", "themes"):
        ids = [w["id"] for w in tree[key]]
        if len(ids) != len(set(ids)):
            fail(f"taxonomy: {key} repeats a word")
    tracks = [t["id"] for c in tree["categories"] for t in c["tracks"]]
    if len(tracks) != len(set(tracks)):
        fail("taxonomy: a track id is used twice")
    if [c["id"] for c in tree["categories"]] != ["dsa", "build", "system-design", "sql", "behavioural", "fundamentals", "debug-review"]:
        fail("taxonomy: categories out of order")
    if [b["id"] for b in tree["level_bands"]] != ["intern", "entry", "mid", "senior", "staff", "principal"]:
        fail("taxonomy: level bands out of order")


def question_topic_problems(taxonomy):
    """Every topic a real question holds is in the taxonomy: <track>/<key>."""
    known = {f"{t['id']}/{k}" for c in taxonomy["categories"] for t in c["tracks"] for k in t["topics"]}
    out = []
    for path in (ROOT / "catalog/questions").rglob("question.yaml"):
        q = yaml.safe_load(path.read_text())
        held = [f"{q['track']}/{q.get('topic', q.get('category'))}"] if "track" in q else [q["topics"]["primary"], *(q["topics"].get("also") or [])]   # a Codebase question names its topic, a design question its category
        out += [f"{path.parent.name}: unknown topic {t}" for t in held if t not in known]
    return out


def topic_list_problems(taxonomy):
    """Until the cutover the topic lists in catalog/topics/ and the taxonomy must say the same, both ways: every track of a list is in its
    category with the same name and topics, and the category holds no track the list lacks. The system design list also holds
    the low-level design track, which sits under Build."""
    out = []
    home = lambda track, category: "build" if track == "lld" else category
    for category, name, key in (("dsa", "dsa", "subtopics"), ("sql", "sql", "subtopics"), ("system-design", "system-design", "categories")):
        lists = yaml.safe_load((ROOT / f"catalog/topics/{name}.yaml").read_text())
        groups = {category} | ({"build"} if name == "system-design" else set())
        have = {t["id"]: (c["id"], t["name"], t["topics"]) for c in taxonomy["categories"] if c["id"] in groups for t in c["tracks"]}
        for t, spec in lists.items():
            if t not in have:
                out.append(f"track {t} is in catalog/topics/{name}.yaml but not under category {home(t, category)}")
                continue
            where, tname, topics = have[t]
            if where != home(t, category):
                out.append(f"track {t} is under category {where}, not {home(t, category)}")
            if tname != spec["name"]:
                out.append(f"track {t} is called {tname!r} in the taxonomy and {spec['name']!r} in catalog/topics/{name}.yaml")
            if topics != spec[key]:
                out.append(f"track {t} differs from catalog/topics/{name}.yaml")
        out += [f"track {t} is under category {have[t][0]} but not in catalog/topics/{name}.yaml" for t in have if t not in lists]
    return out


def mac_round_words(swift):
    """The raw strings of the Mac app's RoundKind enum: every `case` line inside it, the quoted string when one is given and else the case's name as written."""
    body = re.search(r"enum RoundKind[^{]*\{(.*?)\n\}", swift, re.S)
    if not body:
        raise SystemExit("formats: no RoundKind enum in Evidence.swift")
    declared = re.split(r"\n\s*(?:public |static |private |internal )*(?:var|func|init|let)\b", body.group(1), maxsplit=1)[0]   # the cases, before any member
    words = []
    for line in re.findall(r"^\s*case (.*)$", declared, re.M):
        for item in line.split(","):
            name, _, raw = item.partition("=")
            words.append(raw.strip().strip('"') if raw else name.strip())
    return words


def round_word_problems(taxonomy, words=None, mac_words=None):
    """The round kinds agree everywhere: the taxonomy's are the truth, and the six older round words (older_words in round-words.yaml, the
    words older posts carry and the older screens show) are reached through its map. Every taxonomy kind has a target, every target is an
    older word, and that list and the Mac enum are the same list."""
    words = words or yaml.safe_load((ROOT / "catalog/round-words.yaml").read_text())
    if mac_words is None:
        mac_words = mac_round_words((ROOT / "mac/Sources/OpenGrindSession/Evidence.swift").read_text())
    out = []
    kinds = {k["id"] for k in taxonomy["round_kinds"]}
    older = words["older_words"]
    if sorted(older["words"]) != sorted(mac_words):
        out.append(f"round-words.yaml older_words.words {sorted(older['words'])} is not the Mac app's list {sorted(mac_words)}")
    out += [f"round kind {k} has no older_words target" for k in sorted(kinds - set(older["kinds"]))]
    out += [f"older_words names {k}, which is not a round kind" for k in sorted(set(older["kinds"]) - kinds)]
    out += [f"older_words target {t} is not one of the older words" for t in sorted(set(older["kinds"].values()) | set(older["stages"].values())) if t not in older["words"]]
    out += [f"older_words stage {s} is not a taxonomy stage" for s in sorted(set(older["stages"]) - {x["id"] for x in taxonomy["stages"]})]
    for d, v in words["domains"].items():
        if v["round_kind"] not in kinds | {None}:
            out.append(f"round-words.yaml: domain {d} has round kind {v['round_kind']}, which the taxonomy lacks")
    return out


def no_links(path):
    if re.search(r"https?:|www\.", path.read_text(), re.I):
        fail(f"{path.name}: links can't be in this file, comments included")


def duplicate_keys(text):
    """The keys an object in this JSON text holds twice. A JSON reader keeps one of them, so the other is lost without a word."""
    found = []

    def pairs(items):
        seen = set()
        for k, _ in items:
            if k in seen:
                found.append(k)
            seen.add(k)
        return dict(items)

    json.loads(text, object_pairs_hook=pairs)
    return found


def check_duplicate_keys():
    for path in sorted(F.rglob("*.json")):
        for key in duplicate_keys(path.read_text()):
            fail(f"{path.relative_to(F)}: the key {key!r} is used twice in one object")
    must_fail("a key used twice in one object", lambda: [fail(k) for k in duplicate_keys('{"a": 1, "b": {"c": 1, "c": 2}}')])


def check_ladder(path, families, companies):
    no_links(path)
    tree = yaml.safe_load(path.read_text())
    before = len(errors)
    valid(tree, schema_of(SCHEMAS / "ladder.schema.json"), path.name)
    if len(errors) > before:
        return
    if tree["company"] != path.stem:
        fail(f"{path.name}: names company {tree['company']}")
    if companies is not None and tree["company"] not in companies:
        fail(f"{path.name}: not in catalog/companies.yaml")
    for family, rungs in tree["families"].items():
        if families is not None and family not in families:
            fail(f"{path.name}: unknown role family {family}")
        seen = {}
        for band, rung in rungs.items():
            for spelling in [rung["label"], *rung.get("aliases", [])]:
                if seen.setdefault(spelling.casefold(), band) != band:
                    fail(f"{path.name}: {spelling!r} is on two rungs of {family}")


# --- contributed Loop pages ----------------------------------------------------------------------------------------

def question_ids():
    return {p.parent.name for p in (ROOT / "catalog/questions").rglob("question.yaml")}


def loop_problems(tree, stem, taxonomy, companies, questions):
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(schema_of(SCHEMAS / "loop.schema.json")).iter_errors(tree)]
    if errs:
        return errs
    words = {k: {w["id"] for w in taxonomy[k]} for k in ("role_families", "stages", "round_kinds", "named_rounds")}
    if tree["company"] != stem:
        errs.append(f"names company {tree['company']}")
    if companies is not None and tree["company"] not in companies:
        errs.append(f"unknown company {tree['company']}")
    pages = [(p.get("family"), p.get("band")) for p in tree["pages"]]
    if len(pages) != len(set(pages)):
        errs.append("the same page twice")
    for page in tree["pages"]:
        if "family" in page and page["family"] not in words["role_families"]:
            errs.append(f"unknown role family {page['family']}")
        stages, listed = [s["stage"] for s in page["stages"]], set()
        if len(stages) != len(set(stages)):
            errs.append("a stage twice on one page")
        for stage in page["stages"]:
            if stage["stage"] not in words["stages"]:
                errs.append(f"unknown stage {stage['stage']}")
            for round_ in stage.get("rounds", []):
                if round_["kind"] not in words["round_kinds"]:
                    errs.append(f"unknown round kind {round_['kind']}")
                if "named" in round_ and round_["named"] not in words["named_rounds"]:
                    errs.append(f"unknown named round {round_['named']}")
                for q in round_.get("questions", []):
                    if q not in questions:
                        errs.append(f"unknown question {q}")
                    if (stage["stage"], round_["kind"], q) in listed:
                        errs.append(f"{q} twice under one stage and round kind")
                    listed.add((stage["stage"], round_["kind"], q))
    return errs


def loop_into_tables(db, tree):
    """The rows a contributed file becomes. The Publisher does this; it is here to prove the tables can hold a file."""
    for page_id, page in enumerate(tree["pages"], 1):
        db.execute("INSERT INTO loop (loop_id, cid, family, band, basis, label, scope, changed_on) VALUES (?, ?, ?, ?, 'contributed', 'a', 'level', '2026-11-07')",
                   (page_id, rid(tree["company"]), page.get("family"), page.get("band")))
        for pos, stage in enumerate(page["stages"]):
            db.execute("INSERT INTO loop_stage (loop_id, pos, stage, minutes) VALUES (?, ?, ?, ?)", (page_id, pos, stage["stage"], stage.get("minutes")))
            for at, round_ in enumerate(stage.get("rounds", [])):
                named = [{"id": round_["named"]}] if "named" in round_ else []
                db.execute("INSERT INTO loop_round (loop_id, stage, pos, kind, minutes, named) VALUES (?, ?, ?, ?, ?, ?)",
                           (page_id, stage["stage"], at, round_["kind"], round_.get("minutes"), json.dumps(named)))
                for q in round_.get("questions", []):
                    db.execute("INSERT INTO loop_question (loop_id, stage, kind, rid) VALUES (?, ?, ?, ?)", (page_id, stage["stage"], round_["kind"], rid(q)))


def loop_read_back(db, tree):
    """Stages in order, each round's kind and minutes, and questions by stage and kind, come back as the file had them."""
    for page_id, page in enumerate(tree["pages"], 1):
        stages = [r[0] for r in db.execute("SELECT stage FROM loop_stage WHERE loop_id = ? ORDER BY pos", (page_id,))]
        if stages != [s["stage"] for s in page["stages"]]:
            fail("a contributed page's stages don't read back")
        for stage in page["stages"]:
            rounds = db.execute("SELECT kind, minutes FROM loop_round WHERE loop_id = ? AND stage = ? ORDER BY pos", (page_id, stage["stage"])).fetchall()
            if rounds != [(r["kind"], r.get("minutes")) for r in stage.get("rounds", [])]:
                fail(f"a contributed page's rounds in {stage['stage']} don't read back")
            held = set(db.execute("SELECT kind, rid FROM loop_question WHERE loop_id = ? AND stage = ?", (page_id, stage["stage"])))
            if held != {(r["kind"], rid(q)) for r in stage.get("rounds", []) for q in r.get("questions", [])}:
                fail(f"a contributed page's questions in {stage['stage']} don't read back")


def check_contributed_loops(taxonomy):
    path = F / "examples/loops/example-company.yaml"
    no_links(path)
    good = yaml.safe_load(path.read_text())
    questions = question_ids()
    for problem in loop_problems(good, "example-company", taxonomy, None, questions):
        fail(f"examples/loops: {problem}")
    db = load("catalog.sql")
    loop_into_tables(db, good)
    loop_read_back(db, good)
    db.execute("UPDATE loop_round SET stage = 'phone' WHERE stage = 'oa'")
    must_fail("a round moved to another stage", lambda: loop_read_back(db, good))

    round_ = {"kind": "dsa"}
    stage = {"stage": "oa", "rounds": [round_]}
    page = {"family": "swe", "stages": [stage]}
    in_round = lambda **extra: {**page, "stages": [{**stage, "rounds": [{**round_, **extra}]}]}
    twice = {**page, "stages": [{"stage": "oa", "rounds": [{"kind": "dsa", "questions": ["two-sum"]}, {"kind": "dsa", "questions": ["two-sum"]}]}]}
    bad = [{**page, "n_reports": 3}, {**page, "family": "no-such-family"}, {**page, "stages": [{**stage, "seen": 0.45}]}, {"stages": [stage], "band": "mid"},
           {**page, "stages": [{"stage": "no-such-stage"}]}, in_round(per_loop=1.5), in_round(kind="no-such-kind"), in_round(questions=["no-such-question"]),
           in_round(named="no-such-round"), in_round(note="see https://example.invalid"), {**page, "stages": [{**stage, "minutes": "about an hour"}]},
           {**page, "stages": [stage, stage]}, twice]
    for broken in bad:
        if not loop_problems({"company": "example-company", "pages": [broken]}, "example-company", taxonomy, None, questions):
            fail(f"the contributed loop check accepted {broken}")
    for tree, stem in (({"company": "example-company", "pages": [page, page]}, "example-company"), ({"company": "example-company", "pages": [page]}, "other")):
        if not loop_problems(tree, stem, taxonomy, None, questions):
            fail(f"the contributed loop check accepted {tree}")
    if loop_problems({"company": "unknown", "pages": [page]}, "unknown", taxonomy, {"known"}, questions) == []:
        fail("the contributed loop check accepted an unknown company")
    whole_company = {"company": "example-company", "pages": [{"stages": [stage]}]}
    if loop_problems(whole_company, "example-company", taxonomy, None, questions):
        fail("the contributed loop check refused a whole-company page")


# --- the schemas ---------------------------------------------------------------------------------------------------

def need_columns(db, table, names, why):
    """A rule that has gone missing from a schema should say so, not end in a database error."""
    have = {c[1] for c in db.execute(f'PRAGMA table_info("{table}")')}
    if not set(names) <= have:
        fail(f"{table} has no column {sorted(set(names) - have)}: {why}")
        return False
    return True


def check_catalog_rows(db):
    if not need_columns(db, "qc", {"tag", "tag_window", "tag_band"}, "the tag rules live on these columns"):
        return
    computed = "INSERT INTO loop VALUES (?, 1, ?, ?, 'reports', 'a', ?, ?, ?, ?, 'level', '2026-11-07', NULL)"
    contributed = "INSERT INTO loop VALUES (?, 1, ?, ?, 'contributed', 'a', ?, ?, ?, ?, 'level', '2026-11-07', NULL)"
    fits(db, computed, (1, "swe", "mid", 5, 5, 1, 2.0))
    fits(db, contributed, (1, "swe", "mid", None, None, None, None))
    fits(db, computed, (1, None, None, 9, 9, 1, None))  # the whole company
    for bad in ((3, "qa", "mid", 4, 4, 1, None), (3, "qa", "mid", None, 4, 1, None), (3, "qa", "mid", 5, None, 1, None), (3, "qa", "mid", 5, 5, None, None),
                (3, "qa", "mid", 5, 5, 3, None), (3, None, "mid", 5, 5, 1, None)):
        refused(db, computed, bad, "a computed loop")
    for bad in ((4, "qa", "mid", 4, None, None, None), (4, "qa", "mid", None, 4, None, None), (4, "qa", "mid", None, None, 1, None), (4, "qa", "mid", None, None, None, 2.0)):
        refused(db, contributed, bad, "a contributed loop")
    refused(db, "INSERT INTO loop VALUES (1, 1, 'qa', 'mid', 'a guess', 'a', 5, 5, 1, NULL, 'level', '2026-11-07', NULL)", label="a loop basis")
    refused(db, "INSERT INTO loop VALUES (5, 1, NULL, NULL, 'reports', 'a', 5, 5, 1, NULL, 'company', '2026-11-07', NULL), (6, 1, NULL, NULL, 'reports', 'a', 5, 5, 1, NULL, 'company', '2026-11-07', NULL)", label="the whole-company page twice")
    refused(db, "INSERT INTO loop VALUES (5, 1, 'qa', NULL, 'reports', 'a', 5, 5, 1, NULL, 'family', '2026-11-07', NULL), (6, 1, 'qa', NULL, 'reports', 'a', 5, 5, 1, NULL, 'family', '2026-11-07', NULL)", label="the all-levels page twice")

    good_tag = {"cid": 1, "rid": 1, "tag": 1, "tag_window": "30d", "tag_band": "high"}
    cells(db, "qc", good_tag, [("tag", 2), ("tag_window", "thirty days"), ("tag_band", "75")])
    report = {"cid": 1, "rid": 1, "n_all": 1, "last_on": "2026-01", "tag": 0}
    cells(db, "qc", report, [("last_on", "2026-01-02"), ("last_on", "2026-13"), ("n_all", 0), ("tag", 2)])
    for column, value in (("tag_window", "30d"), ("tag_band", "high")):
        refused(db, f"INSERT INTO qc (cid, rid, n_all, {column}) VALUES (1, 1, 1, ?)", (value,), f"qc.{column} with no tag")
    cells(db, "q_stats", {"rid": 1, "last_on": "2026-01"}, [("last_on", "2026-01-02"), ("last_on", "2026-00")])
    cells(db, "c_stats", {"cid": 1, "tier": 1, "last_on": "2026-01"}, [("last_on", "2026-01-02"), ("last_on", "2026-13")])
    no_post = {"rid": 1, "cid": 1, "on_date": "2026-11"}
    cells(db, "sighting", no_post, [("on_date", "2026-11-07"), ("on_date", "garbage"), ("on_date", "Nov 7th"), ("on_date", "2026-13")])
    refused(db, "INSERT INTO sighting (rid, cid, on_date, location) VALUES (1, 1, '2026-11', 'a town')", label="a place with no post behind it")
    refused(db, "INSERT INTO sighting (rid, cid, on_date, variant) VALUES (1, 1, '2026-11', 'a variant')", label="a variant with no post behind it")
    cells(db, "sighting", {"rid": 1, "cid": 1, "on_date": "2026-11-07", "post_id": 1, "location": "a town", "variant": "a variant"}, [("on_date", "yesterday")])
    question = {"rid": 1, "id": "a", "category_id": "a", "track_id": "a", "topic_id": "a", "title": "a", "summary": "a", "difficulty": 2, "answer": "code", "status": "a", "modes": 1}
    cells(db, "question", question, [("difficulty", 0), ("difficulty", 5), ("answer", "an essay")])
    a_list = {"lid": 1, "id": "a", "name": "a", "kind": "path", "n": 1, "built_on": "2026-11-07"}
    cells(db, "list", a_list, [("kind", "a guess")])
    cells(db, "list_item", {"lid": 1, "pos": 1, "rid": 1, "tier": 2, "over_since": "2026-11-07"}, [("tier", 3), ("over_since", "2026-11"), ("over_since", "last week")])
    cells(db, "list_change", {"lid": 1, "rid": 1, "change": "add", "on_date": "2026-11-07"}, [("change", "moved")])


def check_evidence_rows(db):
    if not need_columns(db, "e_tag", {"company_id", "question_id", "window", "band"}, "an evidence tag holds a pair, a window and a band, and nothing else"):
        return
    key = "0" * 32
    cells(db, "e_report", {"report_key": key, "company_id": "a", "family": "swe", "band": "mid", "campus": 1, "on_month": "2026-11", "outcome": "offer"},
          [("report_key", "short"), ("report_key", "z" * 32), ("company_id", "Amazon, says a post"), ("company_id", ""), ("company_id", "a" * 121), ("family", "Software Engineer"), ("family", ""),
           ("band", "L5"), ("campus", 2), ("on_month", "2026-11-07"), ("on_month", "2026-13"), ("on_month", "9999-99"), ("outcome", "got it")])
    cells(db, "e_round", {"report_key": key, "pos": 1, "stage": "loop", "minutes": 60, "named": "a"},
          [("report_key", "short"), ("stage", "the second round"), ("stage", ""), ("minutes", 0), ("minutes", 601), ("named", "Bar Raiser"), ("named", "")])
    cells(db, "e_round_kind", {"report_key": key, "pos": 1, "kind": "dsa"}, [("report_key", "short"), ("kind", "some coding"), ("kind", "")])
    cells(db, "e_round_codebase", {"report_key": key, "pos": 1, "format": "code-reading"}, [("report_key", "short"), ("format", "open-build"), ("format", "on-your-own"), ("format", "")])
    cells(db, "e_sighting", {"report_key": key, "pos": 1, "question_id": "a", "kind": "dsa", "on_month": "2026-11", "vague": 1},
          [("report_key", "short"), ("question_id", "two sum"), ("question_id", ""), ("question_id", "a" * 121), ("kind", "some coding"), ("kind", ""), ("on_month", "2026-11-07"), ("on_month", "2026-13"), ("vague", 2)])
    cells(db, "e_theme", {"report_key": key, "pos": 1, "theme_id": "a"}, [("report_key", "short"), ("theme_id", "they asked about conflict"), ("theme_id", "")])
    cells(db, "e_tag", {"company_id": "a", "question_id": "a", "window": "30d", "band": "high"},
          [("company_id", "two words"), ("company_id", ""), ("question_id", "two words"), ("question_id", ""), ("window", "thirty days"), ("band", "75")])
    for table, row in (("e_sighting", (key, 1, "a", "dsa", "2026-11", 0)), ("e_sighting", (key, None, "a", "dsa", "2026-11", 0)), ("e_theme", (key, 1, "a")), ("e_theme", (key, None, "a"))):
        marks = ",".join("?" * len(row))
        db.execute("SAVEPOINT twice")
        db.execute(f"INSERT INTO {table} VALUES ({marks})", row)
        refused(db, f"INSERT INTO {table} VALUES ({marks})", row, f"{table}: the same row twice")
        db.execute("ROLLBACK TO twice")


def check_user_rows(db):
    time = "2026-11-07T10:00:00Z"
    for bad in ("11/08/2026 09:00:00", "2026-11-07T23:30:00+05:30", "yesterday"):
        refused(db, "INSERT INTO mark VALUES ('a', 'solved', ?)", (bad,), "mark.at")
    refused(db, "INSERT INTO mark VALUES ('a', 'a guess', ?)", (time,), "mark.status")
    cells(db, "attempt", {"session_id": "a", "question_id": "a", "kind": "practice", "started_at": time, "ended_at": time, "path": "sessions/a"},
          [("kind", "Practice"), ("started_at", "yesterday"), ("ended_at", "yesterday"), ("path", "/Users/me/sessions/a"), ("path", "C:\\Users\\me"), ("path", "sessions\\a"), ("path", "../a")])
    cells(db, "question_status", {"question_id": "a", "status": 3, "last_solved": time}, [("status", 4), ("status", -1), ("last_solved", "yesterday")])
    refused(db, "INSERT INTO my_list VALUES ('a', 'a', NULL, 'yesterday')", label="my_list.created_at")
    refused(db, "INSERT INTO my_problem VALUES ('a', 'a', 'not json')", label="my_problem.dossier")
    refused(db, "INSERT INTO my_post VALUES ('a', NULL, 'unsent', NULL, 'not json')", label="my_post.body")
    cells(db, "my_tap", {"question_id": "a", "company_id": "a", "month": "2026-11", "band": "mid", "at": time}, [("month", "2026-11-07"), ("month", "2026-13"), ("at", "yesterday")])
    cells(db, "my_flag", {"client_id": "a", "question_id": "a", "kind": "test", "status": "unsent", "at": time}, [("at", "yesterday")])
    cells(db, "outbox", {"id": "a", "kind": "tap", "target": "a", "body": "{}", "next_at": time}, [("body", "not json"), ("next_at", "yesterday")])
    refused(db, "INSERT INTO draft VALUES (2, '{}')", label="a second draft")
    refused(db, "INSERT INTO draft VALUES (1, 'not json')", label="draft.body")
    refused(db, "INSERT INTO goal (id) VALUES (2)", label="a second goal")
    db.execute("INSERT INTO outbox (id, kind, body) VALUES ('first', 'vote', '{}')")
    db.execute("INSERT INTO outbox (id, kind, body) VALUES ('second', 'unvote', '{}')")
    if [r[0] for r in db.execute("SELECT kind FROM outbox ORDER BY seq")] != ["vote", "unvote"]:
        fail("user.sql: the outbox doesn't keep the order of writes")
    db.execute("DELETE FROM outbox")
    fresh = load("user.sql")
    fresh.execute("PRAGMA foreign_keys = ON")
    refused(fresh, "INSERT INTO my_list_item (list_id, pos, question_id) VALUES ('no such list', 1, 'a')", label="an item in no list")
    # The rooms: a story is written once and used on many questions; a card keeps its latest mark.
    cells(db, "story", {"id": "a", "title": "a", "created_at": time, "updated_at": time}, [("created_at", "yesterday"), ("updated_at", "yesterday")])
    cells(db, "card_mark", {"question_id": "a", "mark": "knew", "at": time}, [("at", "yesterday")])
    refused(fresh, "INSERT INTO story_use VALUES ('no such story', 'a', '2026-11-07T00:00:00Z')", label="a use of no story")
    fresh.execute("INSERT INTO story VALUES ('s', 'a', '', '', '', '2026-11-07T00:00:00Z', '2026-11-07T00:00:00Z')")
    for q in ("a", "b"):
        fresh.execute("INSERT INTO story_use VALUES ('s', ?, '2026-11-07T00:00:00Z')", (q,))
    refused(fresh, "INSERT INTO story_use VALUES ('s', 'a', '2026-11-07T00:00:00Z')", label="the same story used twice on one question")
    fresh.execute("INSERT INTO story_theme VALUES ('s', 'conflict')")
    fresh.execute("DELETE FROM story WHERE id = 's'")
    if fresh.execute("SELECT (SELECT count(*) FROM story_use) + (SELECT count(*) FROM story_theme)").fetchone()[0]:
        fail("user.sql: deleting a story leaves its uses or themes behind")


def table_parts(sql):
    """A CREATE TABLE split at its top-level commas, spaces evened out, comments gone."""
    sql = re.sub(r"--.*", "", sql)
    body, parts, depth, now = sql[sql.index("(") + 1: sql.rindex(")")], [], 0, ""
    for ch in body:
        depth += (ch == "(") - (ch == ")")
        if ch == "," and depth == 0:
            parts.append(" ".join(now.split()))
            now = ""
        else:
            now += ch
    return parts + [" ".join(now.split())]


def only_added(old, new):
    """What a released schema may become: new tables, and new columns that can be empty or have a default."""
    before, after = sqlite3.connect(":memory:"), sqlite3.connect(":memory:")
    before.executescript(old)
    after.executescript(new)
    problems = []
    now = dict(after.execute("SELECT name, sql FROM sqlite_master"))
    for kind, name, sql in before.execute("SELECT type, name, sql FROM sqlite_master WHERE name NOT LIKE 'sqlite_%'"):
        if name not in now:
            problems.append(f"{name} is gone")
        elif kind != "table":
            if " ".join(now[name].split()) != " ".join(sql.split()):
                problems.append(f"{name} changed")
        else:
            old_parts, new_parts = table_parts(sql), table_parts(now[name])
            problems += [f"{name}: {p[:60]} changed or went" for p in old_parts if p not in new_parts]
            for part in (p for p in new_parts if p not in old_parts):
                required = re.search(r"\bNOT NULL\b", part) and not re.search(r"\bDEFAULT\b", part)
                if required or part.split()[0] in ("CHECK", "PRIMARY", "UNIQUE", "FOREIGN"):
                    problems.append(f"{name}: {part[:60]} isn't a new column that can be empty")
    same = before.execute("SELECT type, name, sql FROM sqlite_master").fetchall() == after.execute("SELECT type, name, sql FROM sqlite_master").fetchall()
    version = lambda db: db.execute("PRAGMA user_version").fetchone()[0]
    if not same and version(after) <= version(before):
        problems.append("the schema changed and user_version didn't rise")
    return problems


def check_ledgers():
    """The add-only rule against every released user.db, and a catalog.db change without a new schema number."""
    new_user = (F / "user.sql").read_text()
    new_catalog = (F / "catalog.sql").read_text()
    version = load("catalog.sql").execute("PRAGMA user_version").fetchone()[0]
    for old in sorted((F / LEDGER).glob("user-*.sql")):
        for problem in only_added(old.read_text(), new_user):
            fail(f"user.sql breaks the add-only rule against {old.name}: {problem}")
    for old in sorted((F / LEDGER).glob("catalog-*.sql")):
        if sqlite3.connect(":memory:").executescript(old.read_text()).execute("PRAGMA user_version").fetchone()[0] == version:
            for problem in only_added(old.read_text(), new_catalog):
                if "user_version" not in problem:
                    fail(f"catalog.sql changes schema {version} without raising it, against {old.name}: {problem}")
    base = "PRAGMA user_version = 1;\nCREATE TABLE t (a TEXT NOT NULL, b TEXT CHECK (b <> 'x'));\n"
    def next_version(sql):
        return "PRAGMA user_version = 2;\n" + sql
    good = next_version("CREATE TABLE t (a TEXT NOT NULL, b TEXT CHECK (b <> 'x'), c TEXT, d TEXT NOT NULL DEFAULT '');\nCREATE TABLE u (a TEXT);\n")
    if only_added(base, good):
        fail(f"the add-only check refused an added column: {only_added(base, good)}")
    for bad in (next_version("CREATE TABLE t (z TEXT NOT NULL, b TEXT CHECK (b <> 'x'));\n"), next_version("CREATE TABLE t (a TEXT NOT NULL, b TEXT);\n"),
                next_version("CREATE TABLE t (a TEXT NOT NULL, b TEXT CHECK (b <> 'x'), c TEXT NOT NULL);\n"), next_version("CREATE TABLE t (a TEXT NOT NULL, b TEXT CHECK (b <> 'x'), CHECK (a <> ''));\n"),
                next_version("CREATE TABLE u (a TEXT);\n"), "PRAGMA user_version = 1;\nCREATE TABLE t (a TEXT NOT NULL, b TEXT CHECK (b <> 'x'), c TEXT);\n"):
        if not only_added(base, bad):
            fail(f"the add-only check missed: {bad}")


# --- pointer, server, lease ----------------------------------------------------------------------------------------

def pointer_problems(pointer, keys, shards, schema_number):
    """What the Publisher's gate refuses. Clients are laxer about unknown names, on purpose."""
    latest = schema_of(F / "latest.schema.json")
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(latest).iter_errors(pointer)]
    if errs:
        return errs
    try:
        payload = json.loads(pointer["payload"])
    except ValueError:
        return ["the payload isn't JSON"]
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator({**latest["$defs"]["payload"], "$defs": latest["$defs"]}).iter_errors(payload)]
    if errs:
        return errs
    if pointer["key"] not in keys:
        errs.append(f"unknown key {pointer['key']}")
    elif not ed25519_ok(base64.b64decode(keys[pointer["key"]]), f"opengrind-latest-v1\n{pointer['payload']}".encode(), base64.b64decode(pointer["sig"])):
        errs.append("bad signature")
    if payload["schema"] != schema_number:
        errs.append(f"schema {payload['schema']} isn't catalog.sql's {schema_number}")
    if not (is_time(payload["data"]) and is_time(payload["expires"])) or payload["expires"] <= payload["data"]:
        errs.append("data and expires must be real times, with expires later")
    count = shards["shards"]["content-NN"]["count"]
    want = {n for n in shards["shards"] if n not in ("content-NN", "evidence-delta")} | {f"content-{i:02d}" for i in range(count)}
    got = set(payload["shards"]) - {"evidence-delta"}
    if got != want:
        errs.append(f"shards differ from shards.json: {sorted(got ^ want)[:4]}")
    if "evidence-delta" in payload["shards"] and payload["shards"]["evidence-delta"]["base"] != payload["shards"]["evidence"]["h"]:
        errs.append("evidence-delta's base isn't the evidence shard")
    numbers = lambda version: tuple(map(int, version.split(".")))
    if any(numbers(app["min"]) > numbers(app["latest"]) for app in payload["apps"].values()):
        errs.append("an app's min is above its latest")
    return errs


def check_pointer_rules(shards):
    pointer = json.loads((F / "examples/latest.json").read_text())
    keys = {pointer["key"]: (F / "examples/latest-key.txt").read_text().strip()}
    version = load("catalog.sql").execute("PRAGMA user_version").fetchone()[0]
    for problem in pointer_problems(pointer, keys, shards, version):
        fail(f"examples/latest.json: {problem}")
    payload = json.loads(pointer["payload"])

    def broken(change):
        """A payload changed by `change`, with no new signature, so only the signature check should catch `tampered`."""
        changed = deepcopy(payload)
        change(changed)
        return {**pointer, "payload": json.dumps(changed)}

    if "bad signature" not in pointer_problems(broken(lambda p: p.update(seq=2)), keys, shards, version):
        fail("a changed payload passed the signature check")
    if "unknown key example" not in pointer_problems(pointer, {"other": keys["example"]}, shards, version):
        fail("an unknown key passed")
    for label, change, needle in (
        ("expires before data", lambda p: p.update(expires="2020-01-01T00:00:00Z"), "expires"),
        ("data not a time", lambda p: p.update(data="2026-13-99T00:00:00Z"), "expires"),
        ("no expires", lambda p: p.pop("expires"), "expires"),
        ("seq too big", lambda p: p.update(seq=2**70), "2"),
        ("no mac", lambda p: p["apps"].pop("mac"), "mac"),
        ("an update address that isn't https", lambda p: p["apps"]["mac"].update(update="ftp://example.invalid/x"), "does not match"),
        ("no version to stay above", lambda p: p["apps"]["mac"].pop("min"), "min"),
        ("min above latest", lambda p: p["apps"]["mac"].update(min="9.0.0"), "min"),
        ("a Windows update address that isn't an App Installer file", lambda p: p["apps"].update(windows={**p["apps"]["mac"], "update": "https://example.invalid/OpenGrind.msix"}), "appinstaller"),
        ("a Windows entry with no latest", lambda p: p["apps"].update(windows={"min": "0.1.0"}), "latest"),
        ("schema drift", lambda p: p.update(schema=version + 1), "schema"),
        ("a missing content shard", lambda p: p["shards"].pop("content-07"), "content-07"),
        ("a shard shards.json doesn't name", lambda p: p["shards"].update({"mystery": p["shards"]["core"]}), "mystery"),
        ("a delta with no base", lambda p: p["shards"]["evidence-delta"].pop("base"), "base"),
        ("a delta on the wrong base", lambda p: p["shards"]["evidence-delta"].update(base=p["shards"]["core"]["h"]), "base"),
        ("a trailing slash", lambda p: p.update(shardBase="https://example.invalid/"), "does not match"),
    ):
        if not any(needle in e for e in pointer_problems(broken(change), keys, shards, version)):
            fail(f"a broken pointer passed: {label}")
    # Clients ignore what they don't know, so the client-facing schema must let it through.
    latest = schema_of(F / "latest.schema.json")
    newer = deepcopy(payload)
    newer["somethingNew"] = 1
    newer["apps"]["mac"]["somethingNew"] = 1
    newer["apps"]["windows"] = {"min": "0.1.0", "latest": "0.1.0", "somethingNew": 2}
    newer["apps"]["linux"] = {**newer["apps"]["mac"], "somethingNew": 3}
    newer["shards"]["company-pages"] = newer["shards"]["core"]
    valid(newer, {**latest["$defs"]["payload"], "$defs": latest["$defs"]}, "a pointer with fields a client doesn't know")
    # The Windows entry: its update address is an App Installer file, and the Mac's entry stays what it was.
    windows = deepcopy(payload)
    windows["apps"]["windows"] = {"min": "0.1.0", "latest": "0.2.0", "update": "https://example.invalid/windows/OpenGrind.appinstaller", "notes": "n"}
    valid(windows, {**latest["$defs"]["payload"], "$defs": latest["$defs"]}, "a pointer with a Windows entry")


def lease_problems(lease):
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(schema_of(F / "lease.schema.json")).iter_errors(lease)]
    if not errs and not (is_time(lease["acquired"]) and is_time(lease["expires"]) and lease["acquired"] < lease["expires"]):
        errs.append("acquired and expires must be real times, in order")
    return errs


def server_problems(setting):
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(schema_of(F / "server.schema.json")).iter_errors(setting)]
    if errs:
        return errs
    keys = setting["pointerKeys"]
    if any(len(base64.b64decode(k)) != 32 for k in keys.values()):
        errs.append("a key isn't 32 bytes")
    if len(keys) == 1:
        errs.append("one key can't be retired: use none or at least two")
    if setting["rescueKey"] is not None and setting["rescueKey"] not in keys:
        errs.append("rescueKey isn't one of pointerKeys")
    fallback = setting["fallback"]
    if fallback is not None:
        name = fallback.split("/")[2]
        suffix = lambda host: ".".join(host.split(".")[-2:])
        if name == setting["host"] or suffix(name) == suffix(setting["host"]):
            errs.append("fallback must not be on the host's provider")
    return errs


def release_problems(setting, folder=None):
    folder = folder or F
    errs = server_problems(setting)
    if len(setting["pointerKeys"]) < 2 or not setting["rescueKey"]:
        errs.append("a release needs two signing keys and rescueKey")
    if not setting["githubClientId"]:
        errs.append("a release needs githubClientId")
    for name, sql in (("user", "user.sql"), ("catalog", "catalog.sql")):
        version = load(sql, folder).execute("PRAGMA user_version").fetchone()[0]
        copy = folder / LEDGER / f"{name}-{version}.sql"
        if not copy.exists():
            errs.append(f"no {LEDGER}/{name}-{version}.sql")
        elif copy.read_text() != (folder / sql).read_text():
            errs.append(f"{LEDGER}/{name}-{version}.sql differs from {sql}: raise its version")
    return errs


def check_data_copies():
    for name in DATA_FILES:
        copy = DATA_COPIES / name
        if not copy.exists() or copy.read_bytes() != (F / name).read_bytes():
            fail(f"{copy.relative_to(ROOT)} differs from formats/{name}: copy it")


def check_core_copies():
    for name in CORE_FILES:
        copy = CORE_COPIES / name
        if not copy.exists() or copy.read_bytes() != (F / name).read_bytes():
            fail(f"{copy.relative_to(ROOT)} differs from formats/{name}: copy it")
    extra = {p.name for p in CORE_COPIES.iterdir()} - set(CORE_FILES) if CORE_COPIES.exists() else set()
    if extra:
        fail(f"{CORE_COPIES.relative_to(ROOT)} holds files that are no copy of a format: {sorted(extra)}")


def board_def(board, name):
    return jsonschema.Draft202012Validator({"$ref": f"#/$defs/{name}", "$defs": board["$defs"]})


def check_board():
    """The board engine's contracts: board.schema.json, client.json and sheet.json agree with cues.json, the
    figure schema and page.schema.json wherever two of them say the same thing."""
    board, client, cues = schema_of(F / "board.schema.json"), schema_of(F / "client.json"), figure_format.CUES
    jsonschema.Draft202012Validator.check_schema(board)
    for e in board_def(board, "client").iter_errors(client):
        fail(f"client.json: {e.message[:200]}")
    verbs = [v for v in cues["verbs"]]
    if set(client["verbs"]) - set(verbs):
        fail(f"client.json names verbs cues.json does not have: {sorted(set(client['verbs']) - set(verbs))}")
    if set(client["forms"]) - set(figure_format.FORMS):
        fail(f"client.json names forms the figure schema does not have: {sorted(set(client['forms']) - set(figure_format.FORMS))}")
    if client["figure"] != figure_format.FORMAT or client["cues"] != cues["cues"]:
        fail("client.json reads a figure or cue format other than the one formats/ describes")
    if board["$defs"]["verb"]["enum"] != verbs:
        fail("board.schema.json's verbs differ from cues.json's, or are in another order")
    if board["$defs"]["drop"]["properties"]["code"]["enum"] != cues["tag"]["checks"]["order"] + cues["tag"]["checks"]["host"]:
        fail("board.schema.json's drop codes differ from cues.json tag.checks.order and host")
    if set(cues["tag"]["checks"]["order"]) - set(cues["tag"]["checks"]["own"]) - set(figure_format.RULES["refusal"]["codes"]):
        fail("cues.json tag.checks names a code that is no refusal code of figure.json")
    own = set(cues["tag"]["checks"]["own"])
    if own - set(cues["tag"]["checks"]["order"]) or own & set(figure_format.RULES["refusal"]["codes"]):
        fail("cues.json tag.checks own names a code outside its order, or one figure.json refuses figures with")
    if set(cues["tag"]["typed"]) - set(verbs):
        fail("cues.json tag.typed names a verb it does not have")
    if set(board["$defs"]["room"]["enum"]) != set(cues["rights"]["rooms"]):
        fail("board.schema.json's rooms differ from cues.json's rights")
    if set(board["$defs"]["has"]["required"]) != set(cues["rights"]["has"]):
        fail("board.schema.json's has differs from cues.json's rights")
    if figure_format.WRAPPER.pattern != cues["tag"]["wrapper"] or not figure_format.WRAPPER.fullmatch("[BOARD show f]"):
        fail("cues.json tag.wrapper does not read a tag")
    # The page carries board data in the shape the board schema gives it.
    page_board, data = schema_of(F / "page.schema.json")["properties"]["board"], board["$defs"]["boardData"]
    if set(page_board["properties"]) != set(data["properties"]) or page_board["required"] != data["required"]:
        fail("page.schema.json's board differs from board.schema.json's boardData")
    facts = {"kind": "function", "params": [{"name": "a", "type": "list", "passed": True, "drawn": "drawn as a row", "draw": {"form": "row"}, "figure": "a",
                                             "values": "1 2", "one": "a:0", "pair": ["a:0", "a:1"], "views": ["row"]}],
             "class": None, "tables": [], "example": {"id": "t", "args": {"a": [1, 2]}, "out": 3}, "tests": ["t"], "solutions": ["s"], "wrong": [["w", None]],
             "assumptions": [], "formulas": [], "stages": [], "figures": [{"id": "f", "parts": ["p"], "groups": ["g"]}], "pictures": [],
             "views": {"run": [], "norun": ["row"]}, "see": "a", "put": ["a", "1 2"], "data": ["a", "a", "a:0", ["a:0", "a:1"]],
             "has": {"tests": True, "estimates": False, "figures": True, "stages": False}}
    good = {"format": 1, "facts": facts, "figures": [{"format": 1, "id": "f"}], "values": {"estimates": {"e": 2}}}
    for e in board_def(board, "boardData").iter_errors(good):
        fail(f"board.schema.json refused good board data: {e.message[:200]}")
    page = {"id": "a", "schema": 2, "domain": "system-design", "title": "a", "difficulty": "easy", "statement": "a", "track": "a", "category": "a", "solution": {}}
    valid(page | {"board": good}, schema_of(F / "page.schema.json"), "a page with board data")
    for bad in ({"format": 2}, {"facts": None}, {"other": 1}):
        if not list(board_def(board, "boardData").iter_errors(good | bad)) or not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors(page | {"board": good | bad})):
            fail(f"board data was accepted with {bad}")
    # What the reader leaves for a good tag fits the schema, and so does each drop.
    for tag in cues["good"]:
        kept, drops = figure_format.cue_verdicts(tag, can=client["verbs"])
        for drop in drops:
            for e in board_def(board, "drop").iter_errors({"cue": drop[1], "code": drop[0], "hint": drop[2]}):
                fail(f"board.schema.json refused a drop of {tag}: {e.message[:200]}")
    sheet = schema_of(F / "sheet.json")
    if not isinstance(sheet["report"]["most"], int) or sheet["report"]["most"] < 1:
        fail("sheet.json report.most is not a whole number of characters")


def check_server():
    setting = schema_of(F / "server.json")
    for problem in server_problems(setting):
        fail(f"server.json: {problem}")
    if (F / "server.json").read_bytes() != SERVER_COPY.read_bytes():
        fail(f"{SERVER_COPY.relative_to(ROOT)} differs from formats/server.json: copy it")
    hits = subprocess.run(["git", "grep", "-lF", setting["host"]], cwd=ROOT, capture_output=True, text=True).stdout.split()
    # The Publisher uploads to the host the app reads from: publisher.json names it too, and the two must agree.
    publisher = json.loads((F / "publisher.json").read_text())["hosts"]["files"]
    if publisher != f"https://{setting['host']}":
        fail(f"formats/publisher.json uploads to {publisher}, but server.json says the app reads {setting['host']}")
    extra = set(hits) - {"formats/server.json", "formats/publisher.json", str(SERVER_COPY.relative_to(ROOT))}
    if extra:
        fail(f"the server host is written outside server.json: {sorted(extra)}")
    key = (F / "examples/latest-key.txt").read_text().strip()
    good = {"host": "a.workers.dev", "fallback": "https://other.example/files", "pointerKeys": {"k1": key, "k2": key}, "rescueKey": "k2", "githubClientId": "a", "googleClientId": "a"}
    if server_problems(good):
        fail(f"server.json's rules refused a good setting: {server_problems(good)}")
    for bad in ({"pointerKeys": {"Main_Key!": key, "k2": key}}, {"pointerKeys": {"k1": "not a key", "k2": key}}, {"pointerKeys": {"k1": "AAAA", "k2": key}}, {"pointerKeys": {"k1": key}, "rescueKey": None},
                {"rescueKey": "nobody"}, {"githubClientId": ""}, {"googleClientId": ""}, {"fallback": "https://a.workers.dev/backup"}, {"fallback": "https://other.workers.dev"},
                {"fallback": "https://example.org/"}, {"fallback": "http://example.org"}, {"host": "https://a.workers.dev"}):
        if not server_problems(good | bad):
            fail(f"server.json's rules accepted {bad}")
    if server_problems({k: v for k, v in good.items() if k != "githubClientId"}) == []:
        fail("server.json's rules accepted no client id")


def check_models():
    """formats/models.json: the speech model files we host. Its rules live in jobs/publish/models.py, which the Publisher uses."""
    sys.path.insert(0, str(ROOT / "jobs" / "publish"))
    import models
    manifest = schema_of(F / "models.json")
    valid(manifest, schema_of(F / "models.schema.json"), "models.json")
    for problem in models.problems(manifest):
        fail(f"models.json: {problem}")
    if any("hosted" in f and (f["hosted"] is not False or "parts" in f or "why" not in f) for f in manifest["files"]):
        fail("models.json: hosted may only say false, with a why, and no parts")
    one = {"set": "t", "name": "a.bin", "size": 100, "sha256": "0" * 64, "upstream": "https://x/a", "licence": "l", "parts": [{"h": "1" * 32, "bytes": 64}, {"h": "2" * 32, "bytes": 36}]}
    good = {"note": "n", "partBytes": 64, "files": [one]}
    if models.problems(good):
        fail(f"models.json's rules refused a good manifest: {models.problems(good)}")
    for label, bad in (("parts that don't add up", {"files": [one | {"parts": [{"h": "1" * 32, "bytes": 64}]}]}),
                       ("a part larger than partBytes", {"files": [one | {"parts": [{"h": "1" * 32, "bytes": 100}]}]}),
                       ("a short part before the last", {"files": [one | {"parts": [{"h": "1" * 32, "bytes": 30}, {"h": "2" * 32, "bytes": 70}]}]}),
                       ("a part limit above the hosting limit", {"partBytes": 26214401}),
                       ("a file with no parts and no reason", {"files": [{k: v for k, v in one.items() if k != "parts"}]}),
                       ("a file listed twice", {"files": [one, one]})):
        must_fail(label, lambda bad=bad: [fail(p) for p in models.problems(good | bad)])
    for label, bad in (("a size that isn't a whole number", {"size": 1.5}), ("a hash that isn't hex", {"sha256": "z" * 64}), ("an upstream that isn't https", {"upstream": "http://x"}),
                       ("a field it doesn't know", {"extra": 1})):
        must_fail(label, lambda bad=bad: valid(good | {"files": [one | bad]}, schema_of(F / "models.schema.json"), "a broken manifest"))


STACK_FILES = {"java": ".jar", "python": ".whl", "javascript": ".tgz"}


def stack_problems(manifest):
    """formats/stacks.json's rules beyond its schema: what the package store needs to unpack a stack the one way."""
    problems = []
    ids = [s["id"] for s in manifest["stacks"]]
    if len(ids) != len(set(ids)):
        problems.append("a stack id is listed twice")
    for stack in manifest["stacks"]:
        ending = STACK_FILES.get(stack["language"])
        files = [p["file"] for p in stack["packages"]]
        if len(files) != len(set(files)) and stack["language"] != "javascript":
            problems.append(f"{stack['id']}: a file is listed twice")
        if stack["language"] == "javascript":
            paths = [p.get("path") for p in stack["packages"]]
            if None in paths:
                problems.append(f"{stack['id']}: an npm package needs the path it is unpacked into")
            elif len(paths) != len(set(paths)):
                problems.append(f"{stack['id']}: two packages unpack into one folder")
        for package in stack["packages"]:
            if ending and not package["file"].endswith(ending):
                problems.append(f"{stack['id']}: {package['file']} isn't a {ending} file")
            if not package["upstream"].endswith("/" + package["file"]):
                problems.append(f"{stack['id']}: {package['name']}'s upstream doesn't name its file")
            if stack["language"] != "javascript" and "path" in package:
                problems.append(f"{stack['id']}: only an npm package has a path")
    return problems


def check_stacks():
    """formats/stacks.json: the frameworks an Apps question runs in, and the packages each downloads. jobs/apps/lock.py writes the packages."""
    manifest = schema_of(F / "stacks.json")
    schema = schema_of(F / "stacks.schema.json")
    valid(manifest, schema, "stacks.json")
    for problem in stack_problems(manifest):
        fail(f"stacks.json: {problem}")
    jar = {"name": "g:a", "version": "1", "file": "a-1.jar", "size": 1, "sha256": "0" * 64, "upstream": "https://repo1.maven.org/maven2/g/a/1/a-1.jar"}
    tgz = {"name": "a", "version": "1", "file": "a-1.tgz", "size": 1, "sha256": "1" * 64, "upstream": "https://registry.npmjs.org/a/-/a-1.tgz", "path": "node_modules/a"}
    java = {"id": "j", "name": "J", "language": "java", "version": "1", "runtime": "17", "limits": {"compileMs": 1, "runMs": 1000, "memoryMB": 512}, "packages": [jar]}
    node = java | {"id": "n", "language": "javascript", "packages": [tgz]}
    good = {"note": "n", "stacks": [java, node]}
    valid(good, schema, "a good stacks manifest")
    if stack_problems(good):
        fail(f"stacks.json's rules refused a good manifest: {stack_problems(good)}")
    for label, bad in (("a stack listed twice", {"stacks": [java, java]}),
                       ("a jar listed twice", {"stacks": [java | {"packages": [jar, jar]}]}),
                       ("an npm package with no path", {"stacks": [node | {"packages": [{k: v for k, v in tgz.items() if k != "path"}]}]}),
                       ("two npm packages in one folder", {"stacks": [node | {"packages": [tgz, tgz | {"version": "2"}]}]}),
                       ("a wheel in a Java stack", {"stacks": [java | {"packages": [jar | {"file": "a-1.whl", "upstream": "https://repo1.maven.org/maven2/a-1.whl"}]}]}),
                       ("an upstream naming another file", {"stacks": [java | {"packages": [jar | {"upstream": "https://repo1.maven.org/maven2/g/a/1/b.jar"}]}]}),
                       ("a path on a jar", {"stacks": [java | {"packages": [jar | {"path": "node_modules/a"}]}]})):
        must_fail(label, lambda bad=bad: [fail(p) for p in stack_problems(good | bad)])
    for label, bad in (("a hash that isn't hex", {"sha256": "z" * 64}), ("an upstream off the registries", {"upstream": "https://elsewhere.invalid/a-1.jar"}),
                       ("a field it doesn't know", {"extra": 1}), ("a size of nothing", {"size": 0})):
        must_fail(label, lambda bad=bad: valid(good | {"stacks": [java | {"packages": [jar | bad]}]}, schema, "a broken stacks manifest"))
    must_fail("a runtime that isn't a version", lambda: valid(good | {"stacks": [java | {"runtime": "latest"}]}, schema, "a broken stacks manifest"))


def check_lease():
    good = json.loads((F / "examples/lease.json").read_text())
    for problem in lease_problems(good):
        fail(f"examples/lease.json: {problem}")
    for bad in ({"acquired": "soon"}, {"expires": "2020-01-01T00:00:00Z"}, {"expires": "2026-13-99T00:00:00Z"}, {"kind": "someday"}, {"holder": ""}, {"extra": 1}):
        if not lease_problems(good | bad):
            fail(f"the lease rules accepted {bad}")


# --- the API -------------------------------------------------------------------------------------------------------

def stray_words(node, where):
    """A slip in YAML (an unquoted comma in a description) makes a stray key that JSON Schema would ignore."""
    out = []
    if isinstance(node, dict):
        for key, value in node.items():
            if key not in JSON_SCHEMA_WORDS:
                out.append(f"{where}.{key}")
            if key == "properties":
                for field, sub in value.items():
                    out += stray_words(sub, f"{where}.{field}")
            elif key in ("items", "additionalProperties"):
                out += stray_words(value, f"{where}.{key}")
            elif key in ("oneOf", "allOf", "anyOf"):
                for sub in value:
                    out += stray_words(sub, where)
    return out


def api_problems(api):
    errs, operations = [], set()
    for path, item in api["paths"].items():
        if not path.startswith("/v1/"):
            errs.append(f"{path} has no /v1/ prefix")
        for method, op in item.items():
            operations.add(op["operationId"])
            if {"$ref": "#/components/parameters/client"} not in op["parameters"]:
                errs.append(f"{method} {path} doesn't send OpenGrind-Client")
            if op["responses"].get("default") != {"$ref": "#/components/responses/error"}:
                errs.append(f"{method} {path} doesn't use the error shape")
    if operations != API_OPERATIONS:
        errs.append(f"operations differ: {sorted(operations ^ API_OPERATIONS)}")
    # The Worker in server/ answers exactly the calls the contract lists.
    served = {(m, p.replace("\\/", "/").replace(r"(\d+)", "{id}").replace(r"(\d{1,12})", "{id}")) for m, p in re.findall(r'\["(GET|POST|DELETE)", /\^(.*?)\$/,', (ROOT / "server/src/index.js").read_text())}
    wanted = {(method.upper(), path) for path, item in api["paths"].items() for method in item}
    if served != wanted:
        errs.append(f"server/src/index.js and the contract differ: {sorted(served ^ wanted)}")
    for name, schema in api["components"]["schemas"].items():
        jsonschema.Draft202012Validator.check_schema(schema)
        errs += [f"a stray key: {s}" for s in stray_words(schema, name)]
        for field in schema.get("properties", {}):
            if set(field.split("_")) & NEVER_PARTS:
                errs.append(f"{name}.{field} is a name kept out of public files")
        if "example" in schema:
            errs += [f"{name}'s example: {e.message[:120]}" for e in jsonschema.Draft202012Validator({"$ref": f"#/components/schemas/{name}", "components": api["components"]}).iter_errors(schema["example"])]
    return errs


def check_api():
    api = yaml.safe_load((F / "api.yaml").read_text())
    for problem in api_problems(api):
        fail(f"api.yaml: {problem}")
    if api["components"]["schemas"]["QuestionFlag"]["properties"]["kind"]["enum"] != ["statement", "test", "solution", "other"]:
        fail("api.yaml: a question flag has four kinds")

    def broken(change):
        tree = deepcopy(api)
        change(tree)
        return tree
    schemas = lambda t: t["components"]["schemas"]
    for label, change in (
        ("no prefix", lambda t: t["paths"].update({"/me": t["paths"].pop("/v1/me")})),
        ("no client header", lambda t: t["paths"]["/v1/me"]["get"].update(parameters=[])),
        ("no error shape", lambda t: t["paths"]["/v1/me"]["get"]["responses"].pop("default")),
        ("a call gone", lambda t: t["paths"].pop("/v1/taps")),
        ("a banned field", lambda t: schemas(t)["Tap"]["properties"].update(source_url={"type": "string"})),
        ("a stray key", lambda t: schemas(t)["Account"]["properties"]["reason"].update({"written for a person.": None})),
        ("a bad example", lambda t: schemas(t)["Tap"]["example"].pop("month")),
    ):
        if not api_problems(broken(change)):
            fail(f"a broken API contract passed: {label}")


def plan_problems(plan):
    """The paid plan's server is not part of this repo, so formats/plan.yaml is all of it the app may rely on."""
    errs, operations = [], set()
    for path, item in plan["paths"].items():
        if not path.startswith("/v1/"):
            errs.append(f"{path} has no /v1/ prefix")
        for method, op in item.items():
            operations.add(op["operationId"])
            if {"$ref": "#/components/parameters/client"} not in op["parameters"]:
                errs.append(f"{method} {path} doesn't send OpenGrind-Client")
            if op["responses"].get("default") != {"$ref": "#/components/responses/error"}:
                errs.append(f"{method} {path} doesn't use the error shape")
            if path.startswith("/v1/ai/") and {"$ref": "#/components/parameters/role"} not in op["parameters"]:
                errs.append(f"{method} {path} doesn't say which role calls")
    if operations != PLAN_OPERATIONS:
        errs.append(f"operations differ: {sorted(operations ^ PLAN_OPERATIONS)}")
    schemas = plan["components"]["schemas"]
    for name, schema in schemas.items():
        jsonschema.Draft202012Validator.check_schema(schema)
        errs += [f"a stray key: {s}" for s in stray_words(schema, name)]
        for field in schema.get("properties", {}):
            parts = {part.lower() for part in re.findall(r"[A-Za-z][a-z0-9]*", field)}
            if parts & NEVER_PARTS:
                errs.append(f"{name}.{field} is a name kept out of public files")
            if parts & PLAN_NEVER:
                errs.append(f"{name}.{field} would tell the app an amount")
        if "example" in schema:
            errs += [f"{name}'s example: {e.message[:120]}" for e in jsonschema.Draft202012Validator({"$ref": f"#/components/schemas/{name}", "components": plan["components"]}).iter_errors(schema["example"])]
    roles = schemas["Roles"]
    if set(roles["properties"]) != set(schemas["Role"]["enum"]) or set(roles["required"]) != set(schemas["Role"]["enum"]) - PLAN_OPTIONAL_ROLES:
        errs.append(f"every role the header names has a model, and no other; only {sorted(PLAN_OPTIONAL_ROLES)} may be left out")
    estimates = schemas["Estimates"]
    if set(estimates["required"]) != PLAN_ESTIMATES or set(estimates["properties"]) != PLAN_ESTIMATES | PLAN_OPTIONAL_ESTIMATES or estimates.get("additionalProperties") is not False:
        errs.append(f"estimates require exactly {sorted(PLAN_ESTIMATES)} and may add only {sorted(PLAN_OPTIONAL_ESTIMATES)}")
    for name, sub in {**estimates["properties"], "pack.left": schemas["Pack"]["properties"]["left"], "used": schemas["Plan"]["properties"]["used"]}.items():
        if (sub.get("type"), sub.get("minimum"), sub.get("maximum")) != ("integer", 0, 100):
            errs.append(f"{name} is a whole percent, 0 to 100")
    return errs


def check_plan():
    plan = yaml.safe_load((F / "plan.yaml").read_text())
    for problem in plan_problems(plan):
        fail(f"plan.yaml: {problem}")

    def broken(change):
        tree = deepcopy(plan)
        change(tree)
        return tree
    schemas = lambda t: t["components"]["schemas"]
    for label, change in (
        ("no prefix", lambda t: t["paths"].update({"/plan": t["paths"].pop("/v1/plan")})),
        ("no client header", lambda t: t["paths"]["/v1/plan"]["get"].update(parameters=[])),
        ("no role header", lambda t: t["paths"]["/v1/ai/claude/v1/messages"]["post"]["parameters"].pop()),
        ("no error shape", lambda t: t["paths"]["/v1/plan/manage"]["post"]["responses"].pop("default")),
        ("a call gone", lambda t: t["paths"].pop("/v1/plan/checkout")),
        ("an amount", lambda t: schemas(t)["Plan"]["properties"].update(allowanceLeft={"type": "number"})),
        ("a price", lambda t: schemas(t)["Plan"]["properties"].update(monthly_price={"type": "number"})),
        ("a role with no model", lambda t: schemas(t)["Role"]["enum"].append("dossier")),
        ("an optional role made required", lambda t: schemas(t)["Roles"]["required"].append("assistant")),
        ("a required role made optional", lambda t: schemas(t)["Roles"]["required"].remove("teacher")),
        ("a bad example", lambda t: schemas(t)["Plan"]["example"].update(used=140)),
        ("an estimate gone", lambda t: schemas(t)["Estimates"]["properties"].pop("summary")),
        ("an open estimates", lambda t: schemas(t)["Estimates"].pop("additionalProperties")),
        ("an estimate in money", lambda t: schemas(t)["Estimates"]["properties"]["lesson"].update(type="number", maximum=1e6)),
        ("a pack's amount", lambda t: schemas(t)["Pack"]["properties"].update(credits={"type": "integer"})),
    ):
        if not plan_problems(broken(change)):
            fail(f"a broken plan contract passed: {label}")


def worklog_problems(lines):
    """A Codebase work log, as a list of its lines' objects: each line fits worklog.schema.json, ids run 1, 2, 3, times
    never go back, and a reply, copy, paste, lookup or attach names a line of the right kind that came before it."""
    validator = jsonschema.Draft202012Validator(schema_of(F / "worklog.schema.json"))
    errs, kinds = [], {}
    for n, line in enumerate(lines, 1):
        errs += [f"line {n}: {e.message[:120]}" for e in validator.iter_errors(line)]
        if not isinstance(line, dict) or errs:
            continue
        if line["id"] != n:
            errs.append(f"line {n}: its id is {line['id']}; ids run 1, 2, 3 with no gap")
        if n > 1 and line["at"] < lines[n - 2]["at"]:
            errs.append(f"line {n}: its time goes back")
        for field, kind in (("prompt", "prompt"), ("reply", "reply")):
            ref = line.get(field) if line["kind"] in ("reply", "copy", "paste", "lookup", "attach") else None
            if ref is not None and kinds.get(ref) != kind:
                errs.append(f"line {n}: {field} {ref} is no earlier {kind} line")
        kinds[line["id"]] = line["kind"]
    return errs


def check_worklog():
    text = (F / "examples/worklog.jsonl").read_text()
    lines = [json.loads(x) for x in text.splitlines() if x.strip()]
    for problem in worklog_problems(lines):
        fail(f"examples/worklog.jsonl: {problem}")
    if {x["kind"] for x in lines} != set(schema_of(F / "worklog.schema.json")["properties"]["kind"]["enum"]):
        fail("examples/worklog.jsonl: the example holds every kind of line")
    for label, change in (
        ("a gap in the ids", lambda t: t[3].update(id=9)),
        ("time going back", lambda t: t[4].update(at=1)),
        ("a paste naming no reply", lambda t: t[8].update(reply=3)),
        ("a reply to no prompt", lambda t: t[6].update(prompt=2)),
        ("an unknown kind", lambda t: t[1].update(kind="scroll")),
        ("a field another kind has", lambda t: t[1].update(passed=3)),
        ("a prompt's own text", lambda t: t[5].update(text="fix my code")),
        ("a model by its id", lambda t: t[11].update(to="some-model-1")),
        ("a run without its count", lambda t: t[2].pop("of")),
        ("a failure cause nobody named", lambda t: t[2]["failed"].update(clumsy=1)),
        ("a failure count of none", lambda t: t[2]["failed"].update(wrong=0)),
        ("a failure on a line that isn't a run", lambda t: t[1].update(failed={"wrong": 1})),
        ("an attachment for no prompt", lambda t: t[15].update(prompt=3)),
        ("an attachment of a kind nobody named", lambda t: t[15].update(what="screenshot")),
        ("an attachment's text", lambda t: t[15].update(text="def total(self):")),
        ("a lookup for no prompt", lambda t: t[16].update(prompt=3)),
        ("a lookup by a tool nobody named", lambda t: t[16].update(tool="grep")),
        ("a lookup's result text", lambda t: t[17].update(text="def total(self):")),
    ):
        broken = deepcopy(lines)
        change(broken)
        if not worklog_problems(broken):
            fail(f"a broken work log passed: {label}")


# --- the formats themselves ----------------------------------------------------------------------------------------

def named_parts(schema, where=""):
    """Every field name a JSON Schema defines, with where."""
    for key in ("properties", "$defs"):
        for name, sub in schema.get(key, {}).items():
            if key == "properties":
                yield name, f"{where}.{name}"
            if isinstance(sub, dict):
                yield from named_parts(sub, f"{where}.{name}")
    for key in ("items", "additionalProperties"):
        if isinstance(schema.get(key), dict):
            yield from named_parts(schema[key], where)


def never_named(schema, name):
    for field, where in named_parts(schema):
        if {part.lower() for part in re.findall(r"[A-Za-z][a-z0-9]*", field)} & NEVER_PARTS:
            fail(f"{name}: {where} is named with a word no format may use")


def signature_types():
    """Every type a question's signature names, read from the catalog's question files."""
    found = set()
    for path in (ROOT / "catalog/questions").rglob("question.yaml"):
        block = re.search(r"^signature:\n((?:[ \t].*\n|\n)*)", path.read_text(), re.M)
        if block:
            found.update(re.findall(r"\b(?:type|returns):\s*\"?([a-z][a-z0-9]*(?:<[a-z0-9<>]+>)?)\"?", block.group(1)))
    return found


def type_table_problems(found):
    """formats/types.json against the types the catalog uses: a row for each, and no row for a type no question has."""
    out, used = [], set()
    for name in sorted(found):
        while name:
            row, inner = figure_format.type_row(name)
            if row is figure_format.TYPES["reading"]["unknown"]:
                out.append(f"types.json has no row for {name}, which a question's signature names")
            used.add(next(k for k, v in figure_format.TYPES["types"].items() if v is row) if row is not figure_format.TYPES["reading"]["unknown"] else name)
            name = inner
    rows, queue = figure_format.TYPES["types"], sorted(used & set(figure_format.TYPES["types"]))
    while queue:   # a row a used row is made of is used too: the type of its items, or of one of its places
        what = rows[queue.pop()]["is"]
        for inner in ([what.get("list")] + list(what.get("places", {}).values())) if isinstance(what, dict) else []:
            row = figure_format.type_row(inner)[0] if inner else None
            name = next((k for k, v in rows.items() if v is row), None)
            if name and name not in used:
                used.add(name)
                queue.append(name)
    for name in rows:
        if name not in used:
            out.append(f"types.json has a row for {name}, which no question's signature names")
    return out


CLOSED_AT = {  # where a figure writes a word of each closed list, as the end of its path with the positions left out
    "form": ["form"], "made": ["made"], "mark": ["marks.kind"], "steps": ["data.run.steps"], "rowStyle": ["row.style"], "gridStyle": ["grid.style"], "treeStyle": ["tree.style"],
    "networkStyle": ["network.style"], "series": ["chart.series.kind"], "axis": ["chart.x.kind"], "scale": ["chart.y.scale"], "fill": ["from.fill"], "compare": ["marks.when.is", "tones.by"],
    "ends": ["chart.bands.ends"], "opens": ["data.run.opens"], "align": ["grid.align"], "direction": ["tree.direction", "network.direction"], "side": ["tree.nodes.side"],
    "lane": ["network.nodes.lane"], "role": ["reveal.role"],
}


def closed_words_unused(docs):
    """The closed words of figure.json that no worked example uses. A word nobody can show in use is not in the format (figure.json, admission)."""
    used = collections.defaultdict(set)

    def walk(node, where):
        if isinstance(node, dict):
            for key, value in node.items():
                walk(value, f"{where}.{key}")
        elif isinstance(node, list):
            for value in node:
                walk(value, where)
        elif isinstance(node, str):
            for name, ends in CLOSED_AT.items():
                if any(where.endswith("." + end) for end in ends):
                    used[name].add(node)
            if where.endswith(".shapes"):
                used["shape"].add(node.split(" ", 1)[0])
            for ref in figure_format.refs(node):
                scoped = re.match(r"(in|out|run|was|given)\b(?:\.(\$[a-z]+))?", ref)
                if scoped:
                    used["scope"].add(scoped.group(1))
                    used["recorder"].add(scoped.group(2))

    for name, doc in docs.items():
        walk(doc, "")
        if "made" not in doc:
            used["made"].add("drawer")   # a drawer's output: the engine stamps it
    return sorted(f"{name}: {word}" for name, words in figure_format.RULES["closed"].items() for word in words if word not in used[name])


def builder_fields_unused(docs):
    """The fields of the schema's from that no worked example uses."""
    schema = figure_format.SCHEMA["$defs"]["from"]["properties"]
    want = set(schema) | {f"links.{field}" for field in schema["links"]["items"]["properties"]}
    used = set()
    for doc in docs.values():
        for _, spec in figure_format.builders(doc):
            used |= set(spec) | {f"links.{field}" for link in spec.get("links", []) for field in link}
    return sorted(want - used)


def figure_refused(doc, context=None, room="page", drawer=False):
    """Reports why a figure is refused, and returns the codes."""
    found = figure_format.drawn_problems(doc, context, room) if drawer else figure_format.problems(doc, context, room)
    for code, at, message in found:
        fail(f"figure {doc.get('id')}: {code} at {at or 'the figure'}: {message}")
    return {code for code, _, _ in found}


def check_figures():
    """The figure format: its five files agree, the type table covers the catalog, the worked examples
    pass, every closed word has one, a trace replays to the steps the examples list, and every rule that needs no drawing refuses
    its broken case with the code figure.json names. A rule that needs the trace has its broken case replayed."""
    for problem in figure_format.format_agrees():
        fail(problem)
    for name in ("figure.schema.json", "trace.schema.json"):
        never_named(schema_of(F / name), name)
    must_fail("a figure field named with a forbidden word", lambda: never_named({"properties": {"quoteText": {}}}, "x"))
    for name in ("figure.json", "cues.json", "types.json", "examples/figures.yaml"):
        no_links(F / name)
    types = signature_types()
    for problem in type_table_problems(types):
        fail(problem)
    must_fail("a signature type with no row in the type table", lambda: [fail(p) for p in type_table_problems(types | {"list<heap>"})])
    must_fail("a row of the type table for a type no question has", lambda: [fail(p) for p in type_table_problems(types - {"quadtree"})])
    if figure_format.shape_of("list<heap>")["of"] != "heap" or figure_format.shape_of("heap") != {"k": "any"} or figure_format.type_row("heap")[0]["draw"] != {"form": "card"}:
        fail("a type with no row is not read as any value and drawn as a plain card")
    trace_schema = schema_of(F / "trace.schema.json")
    index = yaml.safe_load((F / "examples/figures.yaml").read_text())["figures"]
    if sorted(e["file"] for e in index) != sorted(p.name for p in (F / "examples/figures").glob("*.json")):
        fail("examples/figures.yaml and the files in examples/figures differ")
    docs, contexts = {}, {}
    for entry in index:
        doc = docs[entry["file"]] = json.loads((F / "examples/figures" / entry["file"]).read_text())
        contexts[entry["file"]] = context = entry.get("question")
        figure_refused(doc, context, entry.get("room", "page"), entry.get("drawer", False))
        if "trace" not in entry:
            continue
        trace = json.loads((F / "examples/traces" / entry["trace"]).read_text())
        valid(trace, trace_schema, entry["trace"])
        run = doc["data"]["run"]
        if (trace["solution"], trace["test"]) != (run["solution"], run.get("test", doc["data"].get("test"))):
            fail(f"{entry['trace']} is not the run {entry['file']} names")
        for code, at, message in figure_format.run_problems(doc, trace, context):
            fail(f"{entry['file']} on {entry['trace']}: {code} at {at}: {message}")
        steps = figure_format.replay(trace, run)
        test = context["tests"][trace["test"]]
        for want in entry["steps"]:
            state = steps[want["step"]]
            for ref, value in want.get("history", {}).items():
                got = figure_format.history(steps, want["step"], ref, test)
                if got != value:
                    fail(f"{entry['file']} at step {want['step']}: the history of {ref} is {got}, and the example says {value}")
            marks = [m for fig in doc.get("figures", [doc]) for m in fig.get("marks", [])] + (doc.get("marks", []) if "figures" in doc else [])
            if "holds" in want and {figure_format.holds(state, m["when"], test) for m in marks if "when" in m} != {want["holds"]}:
                fail(f"{entry['file']} at step {want['step']}: its marks with a when should {'be drawn' if want['holds'] else 'be hidden'}")
            if "when" in want and [figure_format.holds(state, m["when"], test) for m in marks if "when" in m] != want["when"]:
                fail(f"{entry['file']} at step {want['step']}: its marks with a when are not drawn as the example says, mark by mark")
            if "kept" in want:
                got = sorted(a for fig in doc.get("figures", [doc]) for a in figure_format.kept(fig, steps, want["step"], "wrote"))
                if got != want["kept"]:
                    fail(f"{entry['file']} at step {want['step']}: a kept mark is on {got}, and the example says {want['kept']}")
            for ref, value in want.get("reads", {}).items():
                got = figure_format.plain(state, figure_format.value_at(state, ref, test))
                if got != value:
                    fail(f"{entry['file']} at step {want['step']}: {ref} reads {got}, and the example says {value}")
            for word in ("wrote", "read"):
                got = sorted(a for fig in doc.get("figures", [doc]) for a in figure_format.parts_touched(fig, state, state[word]))
                if word in want and got != want[word]:
                    fail(f"{entry['file']} at step {want['step']}: {word} is {got}, and the example says {want[word]}")
    if {e["trace"] for e in index if "trace" in e} != {p.name for p in (F / "examples/traces").glob("*.json")}:
        fail("a trace in examples/traces belongs to no example")
    # Every closed word, every field of the builder and every admission has a worked example.
    for missing in closed_words_unused(docs):
        fail(f"a closed word of figure.json has no example: {missing}")
    if not {"side: left", "side: right"} <= set(closed_words_unused({k: v for k, v in docs.items() if k != "drawer-tree.json"})):
        fail("a closed word passed with no example: side, without the one figure that uses it")
    for missing in builder_fields_unused(docs):
        fail(f"a field of the builder has no example: {missing}")
    if "digits" not in builder_fields_unused({k: v for k, v in docs.items() if k != "digits.json"}):
        fail("a field of the builder passed with no example: digits, without the one figure that uses it")
    for admitted in figure_format.RULES["admission"]["admitted"]:
        if admitted["example"] not in docs:
            fail(f"figure.json admits something with no example: {admitted['how']}")
    for label, bad in (("a frame with no line", {"frames": [{"set": {"a": 1}}]}), ("a place that is no place", {"frames": [{"line": 1, "set": {"a b": 1}}]}),
                       ("a list written as a value", {"frames": [{"line": 1, "set": {"a": [1, 2]}}]}), ("a language that is no word", {"language": "Not A Word"}),
                       ("a call with no name", {"frames": [{"line": 1, "enter": {"text": "f()"}}]}), ("a map key that is a map", {"frames": [{"line": 1, "new": {"o1": {"kind": "map", "entries": [[{"a": 1}, 2]]}}}]}),
                       ("a kind of value that is one language's word", {"frames": [{"line": 1, "new": {"o1": {"kind": "dict", "entries": [["a", 2]]}}}]})):
        base = json.loads((F / "examples/traces/stock-one-pass.json").read_text())
        must_fail(label, lambda b=bad: valid(base | b, trace_schema, "a trace"))
    base = json.loads((F / "examples/traces/stock-one-pass.json").read_text())
    valid(base | {"language": "kotlin"}, trace_schema, "a trace in a language nobody listed")
    valid(base | {"frames": [{"line": 1, "new": {"o1": {"kind": "map", "entries": [[[0, 1], 2]]}}}]}, trace_schema, "a trace with a map whose key is made of two values")
    # A write goes to the cell that owns the variable: an inner call that shares a name writes the outer call's variable.
    cells = {"format": 1, "solution": "s", "test": "t", "language": "python", "entry": "outer", "frames": [
        {"line": 1, "enter": {"fn": "outer", "text": "outer()"}, "set": {"count": 0}},
        {"line": 3, "enter": {"fn": "inner", "text": "inner()", "shares": ["count"]}, "set": {"count": 1, "mine": 5}},
        {"line": 4, "exit": None},
        {"line": 6, "set": {"seen": 2}, "read": ["count"]}]}
    valid(cells, trace_schema, "a trace with a shared name")
    after = figure_format.replay(cells, {"solution": "s", "steps": "line"})
    if figure_format.value_at(after[4], "run.count") != 1 or figure_format.value_at(after[2], "run.count") != 1:
        fail("a write to a shared name did not go to the cell that owns the variable")
    cells["frames"][1]["enter"].pop("shares")
    if figure_format.value_at(figure_format.replay(cells, {"solution": "s", "steps": "line"})[4], "run.count") != 0:
        fail("a write to a name a call does not share reached the call under it")
    try:
        figure_format.value_at(after[4], "run.mine")
        fail("a finished call's own variable outlived it")
    except KeyError:
        pass

    # A walk by change opens at its first watched write: the start shows the arguments and what was set before it.
    watched = {"format": 1, "solution": "s", "test": "t", "language": "python", "entry": "f", "frames": [
        {"line": 1, "enter": {"fn": "f", "text": "f(4)", "args": [["n", 4]]}, "set": {"lo": 0}},
        {"line": 2, "set": {"mid": 2}}, {"line": 3, "set": {"lo": 3}}, {"line": 2, "set": {"mid": 3}}, {"line": 4, "exit": 3}]}
    by_change = figure_format.replay(watched, {"solution": "s", "steps": "change", "watch": ["mid"]})
    if len(by_change) != 3 or figure_format.ever_at(by_change[0], "run.n", None) != [4] or figure_format.ever_at(by_change[0], "run.lo", None) != [0] \
            or figure_format.ever_at(by_change[0], "run.mid", None) or figure_format.ever_at(by_change[1], "run.mid", None) != [2]:
        fail("a walk by change should open on the state before its first watched write, the arguments shown")
    # A loop whose first pass starts on the frame that enters the call: the start shows the arguments, and no pass yet.
    entering = {"format": 1, "solution": "s", "test": "t", "language": "python", "entry": "f", "frames": [
        {"line": 2, "enter": {"fn": "f", "text": "f([7, 9])", "args": [["xs", {"$": "o1"}]]}, "new": {"o1": {"kind": "list", "items": [7, 9]}}, "loop": 0, "set": {"i": 0}},
        {"line": 2, "loop": 1, "set": {"i": 1}}, {"line": 3, "exit": None}]}
    by_loop = figure_format.replay(entering, {"solution": "s", "steps": "loop", "loop": 0})
    if len(by_loop) != 3 or not figure_format.ever_at(by_loop[0], "run.xs", None) or figure_format.ever_at(by_loop[0], "run.i", None) \
            or figure_format.ever_at(by_loop[1], "run.i", None) != [0] or by_loop[1]["frames"] != 1:
        fail("a loop that starts on the frame entering the call should open on the call's arguments")
    # A loop inside a loop: each loop counts its own passes, and a pass of the outer one ends the inner one's count.
    nested = {"format": 1, "solution": "try-every-pair", "test": "example-1", "language": "python", "entry": "pairs", "frames": [
        {"line": 1, "enter": {"fn": "pairs", "text": "pairs([6, 4], [2, 3, 5])", "args": [["first", {"$": "o1"}], ["second", {"$": "o2"}]]},
         "new": {"o1": {"kind": "list", "items": [6, 4]}, "o2": {"kind": "list", "items": [2, 3, 5]}}, "set": {"count": 0}}]
        + [frame for i, a in enumerate([6, 4]) for frame in [{"line": 2, "loop": i, "set": {"a": a}}]
           + [{"line": 3, "loop": j, "of": 1, "set": {"b": b} | ({"count": 1} if a % b == 0 else {})} for j, b in enumerate([2, 3, 5])]]
        + [{"line": 5, "exit": 3}]}
    valid(nested, trace_schema, "a trace with a loop inside a loop")
    passes = docs["nested-passes.json"]
    for code, at_, message in figure_format.run_problems(passes, nested, contexts["nested-passes.json"]):
        fail(f"nested-passes.json on a loop inside a loop: {code} at {at_}: {message}")
    inner = figure_format.replay(nested, passes["data"]["run"])
    read = lambda step, ref: figure_format.ever_at(inner[step], ref, None)
    if len(inner) != 7 or [read(5, r) for r in ("run.$loop[0]", "run.$loop[1]", "run.$loop", "run.b")] != [[1], [1], [1], [3]] or read(1, "run.$loop[0]") != [0]:
        fail("a step by the inner loop does not read the pass of each loop")
    if read(3, "run.a") != [6] or read(3, "run.$loop[0]") != [0]:
        fail("the last inner pass of an outer pass ended on the outer loop's next pass: the outer loop moving on belongs to the next step")
    outer = figure_format.replay(nested, passes["data"]["run"] | {"loop": 0})
    every = figure_format.replay(nested, {k: v for k, v in passes["data"]["run"].items() if k != "loop"})
    if len(outer) != 3 or len(every) != 9 or figure_format.ever_at(every[5], "run.$loop[1]", None) or figure_format.ever_at(every[5], "run.$loop[0]", None) != [1]:
        fail("a pass of the outer loop should be a step of its own, and should end the inner loop's count until it starts again")
    # The calls a call made sit under a recorder's name, so an argument of the same name stays an argument.
    family = {"format": 1, "solution": "s", "test": "t", "language": "python", "entry": "walk", "frames": [
        {"line": 1, "enter": {"fn": "walk", "text": "walk(2)", "args": [["kids", 2]]}}, {"line": 2, "enter": {"fn": "walk", "text": "walk(0)", "args": [["kids", 0]]}, "exit": 0}, {"line": 3, "exit": 1}]}
    top = figure_format.value_at(figure_format.replay(family, {"solution": "s", "steps": "call", "fn": "walk"})[-1], "run.$calls")[0]
    if top["kids"] != 2 or [kid["$call"] for kid in top["$kids"]] != ["walk(0)"]:
        fail("the calls a call made hid its argument of the same name")
    # A from of the run that makes more parts than any list holds is refused, not cut short.
    long = {"format": 1, "solution": "one-pass-lowest", "test": "example-1", "language": "python", "entry": "f", "frames": [
        {"line": 1, "enter": {"fn": "f", "text": "f()"}, "new": {"o1": {"kind": "list", "items": list(range(figure_format.MOST_PARTS + 6))}}, "set": {"seen": {"$": "o1"}}}, {"line": 2, "loop": 0, "exit": None}]}
    wide_run = copy.deepcopy(docs["stock-history.json"])
    wide_run["row"]["strips"] = [{"id": "price", "from": {"each": "{{run.seen}}"}}]
    wide_run["marks"] = []
    if {c for c, _, _ in figure_format.run_problems(wide_run, long, contexts["stock-history.json"])} != {"too-many"}:
        fail("a from that makes more parts than a list of a figure holds was not refused on the replay")
    # A whole number is that many items, and in holds for a member of a list, a set, a map or a text.
    if figure_format.held({"heap": {}}, 3) != [(0, 1), (1, 2), (2, 3)] or figure_format.held({"heap": {}}, 2.5) != [(None, 2.5)] or figure_format.held({"heap": {}}, True) != [(None, True)]:
        fail("a whole number is not read as that many items, counted from 1, or another value is")
    for left, right, want in ((2, [1, 2], True), (3, [1, 2], False), ("b", "abc", True), ("bc", "abc", False), ("k", {"k": 1}, True), (5, {"5": 1}, True), (1, 1, False), (None, [None], True)):
        if figure_format.compares(left, "in", right) != want:
            fail(f"in reads {left!r} in {right!r} as {not want}")
    # What an answer is follows from the question: a function's answer has its declared type, whatever keys it happens to hold.
    keyed = {"returns": "int", "params": {"prices": "list<int>"}, "solutions": ["one-pass-lowest"], "tests": {"example-1": {"args": {"prices": [1]}, "expected": {"columns": ["a"], "rows": [[1]]}}}}
    rows = copy.deepcopy(docs["stock-prices.json"])
    rows["marks"][2]["text"] = "rows {{out.rows}}"
    if {c for c, _, _ in figure_format.problems(rows, keyed, "lesson")} != {"unbound-name"}:
        fail("a function's answer was read as a table because of the keys it holds")

    # A broken copy of an example, the rule it breaks, and the code the refusal must carry.
    def at(doc, path):
        for step in path:
            doc = doc[step]
        return doc

    def put(path, value):
        return lambda doc: at(doc, path[:-1]).__setitem__(path[-1], value)

    def drop(path):
        return lambda doc: at(doc, path[:-1]).pop(path[-1])

    def grow(path, n):
        return lambda doc: at(doc, path[:-1]).__setitem__(path[-1], [copy.deepcopy(at(doc, path)[0]) for _ in range(n)])

    nodes, marks, spans = ("network", "nodes"), ("marks",), ("chart", "bands", 0, "spans")
    chain = ("figures", 1, "row", "strips", 0, "from")
    cases = [
        # The shape: bad-format.
        ("a node with a position", "bad-format", "funnel.json", put(nodes + (0, "x"), 120)),
        ("a part id with a capital", "bad-format", "funnel.json", put(nodes + (0, "id"), "Library")),
        ("a part id that starts with a number", "bad-format", "funnel.json", put(nodes + (0, "id"), "1st")),
        ("a form that isn't one", "bad-format", "funnel.json", put(("form",), "pie")),
        ("a laser stored in a figure", "bad-format", "funnel.json", put(marks + (0, "kind"), "laser")),
        ("a chart value typed by hand", "bad-format", "shortener-load.json", put(("chart", "series", 0, "points", 0, "value"), "1200")),
        ("a figure with no format number", "bad-format", "funnel.json", drop(("format",))),
        ("a figure that doesn't say who made it", "bad-format", "funnel.json", drop(("made",))),
        ("a scene's figure that says who made it", "bad-format", "lru-cache.json", put(("figures", 0, "made"), "code")),
        ("a colour", "bad-format", "funnel.json", put(nodes + (0, "tone"), "#ff2b2b")),
        ("a from with a word for its shape of data", "bad-format", "merge-intervals.json", put(("chart", "bands", 0, "from", "as"), "pairs")),
        ("a grid in a style for one kind of question", "bad-format", "team-sizes.json", put(("figures", 0, "grid", "style"), "sql")),
        ("a node with a field named for one kind of diagram", "bad-format", "funnel.json", put(nodes + (0, "methods"), [{"text": "a()"}])),
        ("a path with a function in it", "bad-format", "column-pick.json", put(("grid", "from", "pick"), ["upper(buyer)"])),
        ("a newer format", "newer-format", "funnel.json", put(("format",), 2)),
        # The body.
        ("a second body", "bad-body", "funnel.json", put(("card",), {"lines": [{"text": "a"}]})),
        ("a body for another form", "bad-body", "funnel.json", put(("form",), "tree")),
        ("cells both written and bound", "bad-body", "interviewer-input.json", put(("row", "strips", 0, "cells"), [{"text": "a"}])),
        ("a strip with no cells", "bad-body", "interviewer-input.json", drop(("row", "strips", 0, "from"))),
        ("a from field its holder doesn't take", "bad-body", "edit-distance.json", put(("grid", "from", "links"), [{"at": "[0]"}])),
        ("nodes both written and bound", "bad-body", "funnel.json", put(("network", "from"), {"each": "{{corpus}}"})),
        ("a root with no links to follow", "bad-body", "lru-cache.json", drop(chain + ("links",))),
        ("a from with both each and root", "bad-body", "lru-cache.json", put(chain + ("each",), "{{run.self.nodes}}")),
        ("a from with neither each nor root", "bad-body", "interviewer-input.json", put(("row", "strips", 0, "from"), {"label": "{{.}}"})),
        ("a span that picks three places", "bad-body", "merge-intervals.json", put(("chart", "bands", 0, "from", "pick"), ["[0]", "[1]", "[2]"])),
        ("a point's value that is words", "bad-body", "stock-prices.json", put(("chart", "series", 0, "from", "value"), "about {{.}}")),
        ("a start on a node that is no state", "bad-body", "funnel.json", put(nodes + (0, "start"), True)),
        ("an example row short of a heading", "bad-body", "shortener-tables.json", lambda doc: doc["network"]["nodes"][0]["compartments"][1]["lines"][0]["cells"].pop()),
        ("a line with both text and cells", "bad-body", "shortener-tables.json", put(nodes + (0, "compartments", 0, "lines", 0, "cells"), ["code"])),
        ("a sequence with no actors", "bad-format", "parking-lot-arrival.json", drop(("sequence", "actors"))),
        ("fill on a list that is not the run's", "bad-body", "stock-history.json", put(("row", "strips", 0, "from", "fill"), "dim")),
        ("a states figure with two starts", "bad-body", "traffic-signal.json", put(nodes + (1, "start"), True)),
        ("a loop picked for steps that are not passes", "bad-body", "trie.json", put(("data", "run", "loop"), 0)),
        ("a sketch text with no size", "bad-body", "sketch.json", put(("picture", "sketch", "parts", 2, "shapes", 1), "text 215 30 requests pour in")),
        ("a condition against a typed number", "bad-format", "stock-history.json", put(marks + (1, "when", "right"), "6")),
        ("a shape the sketch grammar can't read", "bad-body", "sketch.json", put(("picture", "sketch", "parts", 0, "shapes", 0), "rect 10 10")),
        ("a picture that is both a sketch and a file", "bad-body", "sketch.json", put(("picture", "items"), [{"name": "phone"}])),
        ("watch without steps by change", "bad-body", "stock-prices.json", put(("data", "run", "watch"), ["best"])),
        ("links back on a row that is not linked", "bad-body", "drawer-list.json", put(("row", "style"), "cells")),
        ("a text longer than a text of a figure", "bad-format", "drawer-compare.json", put(("grid", "cells", 0, 0), "a sentence that runs on " * 12)),
        ("a binary tree node with three children", "bad-body", "drawer-tree.json", put(("tree", "nodes", 4, "parent"), "ask")),
        ("a sketch's words over their limit", "too-long", "sketch.json", put(("picture", "sketch", "parts", 2, "shapes", 1), "text 215 30 14 requests pour in from every side at the same moment")),
        # Ids and what they point at.
        ("two parts with one id", "bad-id", "funnel.json", put(("network", "edges", 0, "id"), "library")),
        ("two lines of one node with one id", "bad-id", "parking-lot-classes.json", lambda doc: [line.update(id="same") for line in doc["network"]["nodes"][0]["compartments"][0]["lines"][:2]]),
        ("a part named with a word cues use", "bad-id", "interviewer-input.json", put(("row", "strips", 0, "id"), "all")),
        ("a reveal group named with a word cues use", "bad-id", "funnel.json", lambda doc: (put(("reveal", 1, "id"), "all")(doc), put(nodes + (1, "reveal"), "all")(doc))),
        ("an edge to a node that isn't there", "bad-id", "funnel.json", put(("network", "edges", 0, "to"), "ranker")),
        ("a part in a reveal group that isn't there", "bad-id", "funnel.json", put(nodes + (1, "reveal"), "later")),
        ("a line in a reveal group that isn't there", "bad-id", "parking-lot-classes.json", put(nodes + (0, "compartments", 0, "lines", 0, "reveal"), "later")),
        ("a message from an actor that isn't there", "bad-id", "parking-lot-arrival.json", put(("sequence", "messages", 0, "from"), "driver")),
        ("a message in a frame that isn't there", "bad-id", "shortener-open.json", put(("sequence", "messages", 0, "frame"), "never")),
        ("a reveal group for a stage the question lacks", "bad-id", "parking-lot-classes.json", put(("reveal", 1, "stage"), "valet")),
        ("an actor taken from a figure the question lacks", "bad-id", "shortener-open.json", put(("sequence", "actors", 0, "of"), "overview")),
        ("a node taken from a figure the question lacks", "bad-id", "shortener-count-path.json", put(nodes + (0, "of"), "overview")),
        ("a scene that places a figure it lacks", "bad-id", "lru-cache.json", put(("place", 0, "beside"), "heap")),
        ("a reveal group no part names", "empty-group", "funnel.json", drop(nodes + (4, "reveal"))),
        # Text and names.
        ("an address on the web in a label", "bad-text", "funnel.json", put(nodes + (0, "label"), "see www.example.com")),
        ("a control character", "bad-text", "funnel.json", put(nodes + (0, "label"), "a\tb".encode().decode("unicode_escape"))),
        ("braces that are no placeholder", "bad-text", "funnel.json", put(nodes + (0, "label"), "The library: {{corpus")),
        ("a sum in a placeholder", "bad-text", "stock-prices.json", put(marks + (2, "text"), "day {{run.$loop + 1}}")),
        ("an estimate written with a hyphen", "bad-text", "funnel.json", put(nodes + (0, "label"), "The library: {{library-size}}")),
        ("an estimate the question lacks", "unbound-name", "funnel.json", put(nodes + (0, "label"), "The library: {{library_size}}")),
        ("an argument the test lacks", "unbound-name", "stock-prices.json", put(("chart", "series", 0, "from", "each"), "{{in.costs}}")),
        ("a test the question lacks", "unbound-name", "stock-prices.json", put(("data", "test"), "example-9")),
        ("a run value with no run", "unbound-name", "stock-prices.json", drop(("data", "run"))),
        ("a run of a solution the question lacks", "unbound-name", "stock-prices.json", put(("data", "run", "solution"), "guess")),
        ("a given value nobody gave", "unbound-name", "interviewer-input.json", put(("row", "strips", 0, "from", "each"), "{{given.target}}")),
        ("an item outside a from", "unbound-name", "funnel.json", put(nodes + (0, "label"), "{{.key}}")),
        ("a place looked up by the item, outside a from", "unbound-name", "stock-prices.json", put(marks + (2, "text"), "{{run.best[.]}}")),
        ("a place looked up by a variable, with no run", "unbound-name", "gas-ring.json", put(("network", "from", "value"), "{{in.cost[i]}}")),
        ("a recorder name that is not one", "unbound-name", "stock-prices.json", put(marks + (2, "text"), "pass {{run.$pass}}")),
        # Paths followed into the type of the value.
        ("a place a tree's node does not have", "unbound-name", "level-order.json", put(("tree", "from", "label"), "{{.value}}")),
        ("a link through a place the type lacks", "unbound-name", "shared-node.json", put(("network", "from", "links"), [{"at": "edges"}])),
        ("a column the table lacks, picked", "unbound-name", "column-pick.json", put(("grid", "from", "pick"), ["buyer", "price"])),
        ("a column the table lacks, as a tone", "unbound-name", "team-sizes.json", put(("figures", 0, "grid", "from", "tone"), "{{.crew}}")),
        ("a column the table lacks, as a key", "unbound-name", "org-chart.json", put(("tree", "from", "key"), "id")),
        ("a key no map of the given value has", "unbound-name", "trie-counts.json", put(("tree", "from", "value"), "{{.[\"n\"]}}")),
        ("a mark at a key no map of the given value has", "unbound-name", "trie-counts.json", put(("tree", "from", "mark"), "ends")),
        ("a place of a list of numbers", "unbound-name", "stock-prices.json", put(marks + (2, "text"), "best so far {{in.prices.best}}")),
        ("a place of an answer that is a number", "unbound-name", "gas-ring.json", put(("network", "from", "value"), "{{out.total}}")),
        ("a place of a character", "unbound-name", "islands.json", put(marks + (2, "text"), "islands so far: {{in.grid[0][0].size}}")),
        ("a place of a number that is counted out", "unbound-name", "count-and-members.json", put(("row", "strips", 0, "from", "label"), "{{.name}}")),
        # Marks and addresses.
        ("a mark on a part that isn't there", "bad-target", "funnel.json", put(marks + (0, "to"), "ranker")),
        ("an address nobody can read", "bad-target", "funnel.json", put(marks + (0, "at"), ["library, retrieve"])),
        ("a sketch part with no id, named by a bare name", "bad-target", "sketch.json", put(marks + (0, "at"), ["bucket"])),
        ("words nothing in the figure says", "bad-target", "funnel.json", put(marks + (0, "at"), ['"feature store"'])),
        ("a place on an axis in a figure with no axis", "bad-target", "edit-distance.json", put(marks + (0, "at"), ["y={{run.i}}"])),
        ("a mark on what a step wrote, with no run", "bad-target", "interviewer-input.json", put(marks, [{"kind": "highlight", "at": ["$wrote"]}])),
        ("a mark that reaches into another figure", "bad-target", "funnel.json", put(marks + (0, "to"), "towers:rank")),
        ("a join to a figure outside the scene", "bad-target", "lru-cache.json", put(("joins", 0, "to"), "heap")),
        ("a join on columns between figures that are no grids", "bad-target", "lru-cache.json", put(("joins", 0, "on"), {"from": "key", "to": "key"})),
        ("a join with no run and no columns", "bad-target", "team-sizes.json", drop(("joins", 0, "on"))),
        ("a bare position on a grid", "bad-target", "edit-distance.json", put(marks + (0, "at"), ["3"])),
        ("a product in an address", "bad-target", "stock-history.json", put(marks + (1, "at"), ["best.{{run.$step}}*2"])),
        ("a place in a list no strip is named, in a figure made from data", "bad-target", "stock-history.json", put(marks + (0, "at"), ["cost.{{run.$loop}}"])),
        ("a mark that stays, with no run", "bad-mark", "funnel.json", put(marks + (0, "keep"), True)),
        ("a bracket from a level to a part", "bad-mark", "stock-prices.json", put(marks, [{"kind": "bracket", "at": ["y={{run.lowest}}"], "to": "price.{{run.$loop}}"}])),
        ("a cross on a stretch of an axis", "bad-mark", "room-bookings.json", put(marks + (0,), {"kind": "cross", "at": ["x={{given.ben[0]}}..{{given.ana[1]}}"]})),
        ("a stretch that runs backwards", "bad-mark", "room-bookings.json", put(marks + (0, "at"), ["x={{given.ana[1]}}..{{given.ben[0]}}"])),
        ("a stretch two spans are said to share, and don't", "bad-mark", "room-bookings.json", put(("data", "given", "ben"), [10, 10.5])),
        ("a stretch a drawer says two spans share, and they don't", "bad-mark", "drawer-bookings.json", put(("given", 2, "numbers"), [11, 11.25])),
        ("words two parts say", "ambiguous", "traffic-signal.json", put(marks, [{"kind": "callout", "at": ['"time up"'], "text": "which one?"}])),
        ("a pointer at two parts", "bad-mark", "stock-prices.json", put(marks + (0, "at"), ["price.0", "price.1"])),
        ("a pointer with no words", "bad-mark", "stock-prices.json", drop(marks + (0, "text"))),
        ("a bracket with no end", "bad-mark", "funnel.json", drop(marks + (0, "to"))),
        ("a pointer with a sentence", "too-long", "stock-prices.json", put(marks + (0, "text"), "the day we are looking at")),
        # Numbers.
        ("a number typed into a figure made by code", "typed-number", "stock-prices.json", put(marks + (2, "text"), "best so far 6")),
        ("a number with a unit joined", "typed-number", "stock-prices.json", put(marks + (2, "text"), "best within 250msecs")),
        ("a number in another script's digits", "typed-number", "stock-prices.json", put(marks + (2, "text"), "best so far ６")),
        ("a number typed by the writer, with no flag", "typed-number", "funnel.json", put(nodes + (1, "label"), "Retrieval keeps 500")),
        ("how many, typed on a line by the writer, with no flag", "typed-number", "funnel.json", put(("network", "edges", 0, "many"), "1..4")),
        ("the flag on a figure that types no number", "typed-number", "funnel.json", put(("numbers",), "typed")),
        ("a number the drawer made up", "typed-number", "sketch.json", put(("picture", "sketch", "parts", 2, "shapes", 1), "text 215 30 14 100 requests pour in")),
        ("a number typed beside the drawer's examples", "typed-number", "drawer-bookings.json", put(("chart", "bands", 0, "spans", 0, "label"), "Standup at 9")),
        ("a number typed in a cell by the drawer", "typed-number", "drawer-list.json", put(("row", "strips", 0, "cells", 0, "text"), "cart 2")),
        ("a number typed in a cell of a line by the writer, with no flag", "typed-number", "shortener-diagram.json", put(nodes + (0, "compartments"), [{"lines": [{"cells": ["port 80"]}]}])),
        ("a number typed on a link of a from", "typed-number", "random-pointers.json", put(("row", "strips", 0, "from", "links", 1, "label"), "pointer 2")),
        ("a name that holds a digit, typed by the drawer", "typed-number", "drawer-output.json", put(("title",), "Traffic light v2")),
        ("a raised digit typed by the drawer", "typed-number", "drawer-output.json", put(("title",), "Traffic light²")),
        ("a fraction sign typed by the drawer", "typed-number", "drawer-compare.json", put(("grid", "cells", 0, 0), "Gone ½ the time")),
        # The drawer's example values and formulas.
        ("an example value of two kinds", "bad-format", "drawer-bookings.json", put(("given", 0, "number"), 9)),
        ("a date that is no date", "bad-format", "drawer-derive.json", put(("given", 3, "date"), "nine")),
        ("two example values with one name", "bad-id", "drawer-bookings.json", put(("given", 1, "name"), "standup")),
        ("more example values than a drawer gives", "too-many", "drawer-bookings.json", lambda doc: (doc["given"][0].update(numbers=[9] * 13), at(doc, spans)[0].update(label="{{given.standup}}"))),
        ("a drawer's figure bound to a test's answer", "no-right", "drawer-bookings.json", put(marks + (1, "text"), "the answer is {{out}}")),
        ("a sum on an example value in an address", "no-right", "drawer-bookings.json", put(marks + (0, "at"), ["x={{given.demo[0]}}..{{given.review[1]}}+1"])),
        ("an example value nothing shows", "unbound-name", "drawer-bookings.json", lambda doc: doc["given"].append({"name": "spare", "number": 5})),
        ("a place of an example list nothing shows", "unbound-name", "drawer-bookings.json", put(("given", 0, "numbers"), [9, 9.5, 10])),
        ("an example value only a formula uses", "unbound-name", "drawer-derive.json", put(("card", "items", 0, "value"), "many tokens")),
        ("a place past the end of an example list", "unbound-name", "drawer-bookings.json", put(spans + (0, "label"), "{{given.standup[2]}}")),
        ("two placeholders joined into one number", "bad-text", "room-bookings.json", put(marks + (1, "text"), "both hold the room from {{given.ben[0]}}.{{given.ana[1]}}")),
        ("a formula that names no given number", "unbound-name", "drawer-derive.json", put(("derive", 0, "formula"), "holds / speed")),
        ("a formula over a given text", "unbound-name", "drawer-derive.json", put(("derive", 0, "formula"), "holds / seat")),
        ("a formula with a number of its own", "typed-number", "drawer-derive.json", put(("derive", 0, "formula"), "holds * 60")),
        ("a formula that is none", "bad-text", "drawer-derive.json", put(("derive", 0, "formula"), "holds /")),
        ("a formula that calls what the language lacks", "bad-text", "drawer-derive.json", put(("derive", 0, "formula"), "eval(holds)")),
        ("two formulas with one name", "bad-id", "drawer-derive.json", lambda doc: doc["derive"].append({"name": "wait", "formula": "holds * refill"})),
        ("a part that follows from other parts, handed to code", "needs-run", "drawer-bookings.json", lambda doc: (doc.clear(), doc.update(id="filled-table", form="grid", refuse="needs-run"))),
        ("an answer of needs-run that draws anyway", "bad-format", "drawer-bookings.json", put(("refuse",), "needs-run")),
        # Who may write what.
        ("the flag on a figure made by code", "no-right", "stock-prices.json", put(("numbers",), "typed")),
        ("a drawer's figure with a test", "no-right", "sketch.json", put(("data",), {"test": "example-1"})),
        ("a writer's figure with a number the learner said", "no-right", "funnel.json", put(("data",), {"given": {"count": 3}, "said": ["count"]})),
        ("the illustration stamp on a writer's figure", "no-right", "funnel.json", put(("illustration",), True)),
        ("a kept file on a figure made in a session", "no-right", "sketch.json", lambda doc: (put(("picture",), {"file": "figures/example-1-prices.svg"})(doc), doc.pop("marks"))),
        # Sizes.
        ("a sketch with too many shapes", "too-many", "sketch.json", lambda doc: (grow(("picture", "sketch", "parts", 0, "shapes"), 50)(doc), grow(("picture", "sketch", "parts", 2, "shapes"), 50)(doc))),
        ("more figures than a scene holds", "bad-format", "lru-cache.json", grow(("figures",), 5)),
    ]
    for label, code, name, change in cases:
        broken = copy.deepcopy(docs[name])
        change(broken)
        before = len(errors)
        entry = next(e for e in index if e["file"] == name)
        codes = figure_refused(broken, contexts[name], entry.get("room", "page"), entry.get("drawer", False))
        del errors[before:]
        if codes != {code}:
            fail(f"a broken figure was {'refused as ' + ', '.join(sorted(codes)) if codes else 'accepted'}, not only as {code}: {label}")
    for code in figure_format.RULES["refusal"]["codes"]:
        # held answers a tag, not a figure (engine.atomic): the conformance set's board sequences hold its cases. bad-number answers a
        # note's numbers (engine.note), which only the page checks, against the run it holds: mac/board/test/engine/notecheck.test.mjs.
        if code not in {c for _, c, _, _ in cases} | {"too-big", "overlap", "clipped", "held", "bad-number"}:
            fail(f"figure.json's refusal {code} has no broken case")
    # What only a replay can tell: a broken copy of a figure or of its trace, and the code the build's replay must give.
    traces = {e["file"]: json.loads((F / "examples/traces" / e["trace"]).read_text()) for e in index if "trace" in e}
    first_set = lambda trace: next(f for f in trace["frames"] if "new" in f).setdefault("set", {})
    replayed = [
        ("a run name nothing in the trace has", "unbound-name", "stock-prices.json", put(marks + (2, "text"), "best so far {{run.profit}}"), None),
        ("a watched name nothing in the trace has", "unbound-name", "trie.json", put(("data", "run", "watch"), ["cursor"]), None),
        ("a function the run never calls", "unbound-name", "parentheses.json", put(("data", "run", "fn"), "grow"), None),
        ("a place no item of the run has", "unbound-name", "trie.json", put(("tree", "from", "value"), "{{.count}}"), None),
        ("a key no item of the run has", "unbound-name", "trie.json", put(("tree", "from", "mark"), "[\"#\"]"), None),
        ("a link no object of the run has", "unbound-name", "lru-cache.json", put(chain + ("links",), [{"at": "after"}]), None),
        ("a place no call of the run has", "unbound-name", "parentheses.json", put(("tree", "from", "label"), "{{.depth}}"), None),
        ("a variable no step of the run has, over its steps", "unbound-name", "stock-history.json", put(("row", "strips", 1, "from", "label"), "{{.cheapest}}"), None),
        ("a number alone as an address", "bad-target", "stock-prices.json", put(marks + (0, "at"), ["{{run.$loop}}"]), None),
        ("a trace with a list position below 0", "bad-format", "stock-prices.json", None, lambda trace: first_set(trace).__setitem__("o1[-1]", 5)),
        ("a trace that writes into an object it never made", "bad-format", "stock-prices.json", None, lambda trace: first_set(trace).__setitem__("o9[0]", 5)),
        ("a trace whose first frame enters no call", "bad-format", "stock-prices.json", None, lambda trace: trace["frames"][0].pop("enter")),
    ]
    for label, code, name, change, change_trace in replayed:
        broken, trace = copy.deepcopy(docs[name]), copy.deepcopy(traces[name])
        (change or (lambda doc: None))(broken)
        (change_trace or (lambda trace: None))(trace)
        if figure_format.problems(broken, contexts[name], "lesson"):
            fail(f"a figure broken only for the replay was refused before it: {label}")
        codes = {c for c, _, _ in figure_format.run_problems(broken, trace, contexts[name])}
        if codes != {code}:
            fail(f"a replayed figure was {'refused as ' + ', '.join(sorted(codes)) if codes else 'accepted'}, not only as {code}: {label}")
    # A writer's own small input: the run is on the values under data.given, and without them it has nothing to run on.
    own = copy.deepcopy(docs["stock-history.json"]) | {"made": "writer", "data": {"given": {"prices": [3, 1, 4]}, "run": {"solution": "one-pass-lowest", "test": "given", "steps": "loop"}}}
    own["row"]["strips"][0]["from"]["each"] = "{{given.prices}}"
    for code, _, message in figure_format.problems(own, contexts["stock-history.json"], "lesson"):
        fail(f"a writer's figure with a run on its own input was refused: {message}")
    own["data"].pop("given")
    own["row"]["strips"][0]["from"]["each"] = "{{run.prices}}"
    if {c for c, _, _ in figure_format.problems(own, contexts["stock-history.json"], "lesson")} != {"unbound-name"}:
        fail("a run on given values passed with no values given")
    for value, text in ((None, ""), (True, "true"), (4.0, "4"), (0.5, "0.5"), (-3, "-3"), ([5, 50], "[5, 50]"), ({"$": "inf"}, "∞"), ([None, True, 4.0], "[, true, 4]"), ("a b", "a b"),
                        (1e16, "10000000000000000"), (1e-7, "0.0000001"), (-0.0, "0"), (0.1 + 0.2, "0.30000000000000004"), (float("nan"), "")):
        if figure_format.shown({"heap": {}}, value) != text:
            fail(f"a value is shown as {figure_format.shown({'heap': {}}, value)!r}, and types.json says {text!r}: {value!r}")
    if figure_format.shown({"heap": {}}, 1000000000, infinity=1000000000) != "∞":
        fail("a number equal to the run's infinity is not shown as the infinity sign")
    tree = {"format": 1, "id": "t", "form": "tree", "made": "code", "tree": {"nodes": [{"id": "a"}] + [{"id": f"n{i}", "parent": "a" if i == 0 else f"n{i - 1}"} for i in range(8)]}}
    if figure_format.problems(tree):
        fail("a tree nine levels deep was refused from its data: how deep a tree may be is the engine's to say, once it is drawn")
    for label, code, change in (("a tree with two roots", "bad-id", drop(("tree", "nodes", 3, "parent"))), ("a tree node under itself", "bad-id", put(("tree", "nodes", 1, "parent"), "n4"))):
        broken = copy.deepcopy(tree)
        change(broken)
        if code not in {c for c, _, _ in figure_format.problems(broken)}:
            fail(f"a broken figure passed: {label}")
    # A provided object: its state is hidden, so nothing is made from it.
    hidden = copy.deepcopy(docs["level-order.json"])
    if {c for c, _, _ in figure_format.problems(hidden, contexts["level-order.json"] | {"params": {"root": "mountain"}}, "lesson")} != {"no-right"}:
        fail("a figure made from the hidden state of a provided object was let through")
    # What a room may show is rights, not a limit: an interview shows an input, which code makes.
    for label, name in (("a writer's figure in an interview", "funnel.json"), ("a sequence in an interview", "parking-lot-arrival.json"), ("a drawer's sketch in an interview", "sketch.json")):
        if {c for c, _, _ in figure_format.problems(docs[name], contexts[name], "interview")} != {"no-right"}:
            fail(f"an interview was shown what only a lesson may show: {label}")
    if figure_format.problems(docs["funnel.json"], contexts["funnel.json"], "debrief"):
        fail("a debrief was refused what a lesson may show")
    wide = {"format": 1, "id": "g", "form": "grid", "made": "code", "data": {"given": {"g": 0}}, "grid": {"cells": [["a"] * 16 for _ in range(11)]}}
    if figure_format.problems(wide) or "too-many" not in {c for c, _, _ in figure_format.problems(wide, room="lesson")}:
        fail("a grid of 176 cells should fit a page and be refused in a lesson")
    must_fail("a drawer's output that says who made it", lambda: figure_refused(docs["drawer-output.json"] | {"made": "writer"}, drawer=True))
    must_fail("a drawer's output with a caption", lambda: figure_refused(docs["drawer-output.json"] | {"caption": "A light"}, drawer=True))
    must_fail("a drawer's output that stamps itself an illustration", lambda: figure_refused(docs["drawer-output.json"] | {"illustration": True}, drawer=True))
    # A number in the learner's own words: the engine names it, and the drawer binds the name.
    said = copy.deepcopy(docs["drawer-output.json"])
    said["network"]["edges"][0]["label"] = "after {{given.said1}} s"
    must_fail("a drawer's bound number that nobody said", lambda: figure_refused(said, drawer=True))
    for with_tests in (None, {"tests": {"t": {"args": {}}}}, {"estimates": ["e"]}):
        for code, _, message in figure_format.drawn_problems(said, with_tests, said={"said1": 30}):
            fail(f"a drawer's figure that binds a number the learner said was refused: {message}")
    # The value channels: what the question has decides whether the drawer may state values (figure.json, numbers.channels).
    has = lambda **which: {name: name in which for name in figure_format.CUES["rights"]["has"]}
    bookings = docs["drawer-bookings.json"]
    stamped = figure_format.stamp(bookings, has=has())
    if "given" in stamped or stamped["data"]["given"].get("demo") != [11, 12] or stamped.get("illustration") is not True:
        fail("the engine's stamp does not move a drawer's example values under data.given and mark the figure an illustration")
    if "illustration" in figure_format.stamp(docs["drawer-output.json"], has=has(tests=True)) or "illustration" in figure_format.stamp(docs["drawer-output.json"]):
        fail("the engine stamped an illustration on a question that has tests, or on one it knows nothing about")
    for label, context, room in (("a question that has tests", {"tests": {"t": {"args": {"a": [1, 2]}}}}, "lesson"), ("a question that has estimates", {"estimates": ["e"]}, "lesson"),
                                 ("no question at hand", None, "lesson"), ("an interview", {}, "interview")):
        for name in ("drawer-bookings.json", "drawer-derive.json"):
            if {c for c, _, _ in figure_format.drawn_problems(docs[name], context, room)} != {"no-right"}:
                fail(f"a drawer's example values were let through for {label}")
    if figure_format.drawn_problems(bookings, {}, "debrief"):
        fail("a debrief was refused an illustration a lesson may show")
    unstamped = figure_format.stamp(bookings, has=has())
    unstamped.pop("illustration")
    if {c for c, _, _ in figure_format.problems(unstamped, {}, "lesson")} != {"no-right"}:
        fail("a drawer's figure with example values and no illustration stamp was let through")
    if figure_format.drawn_problems(docs["drawer-output.json"], {}, "lesson") or figure_format.stamp(docs["drawer-output.json"], has=has()).get("illustration") is not True:
        fail("a drawer's figure with no values, on a question with no tests and no estimates, is not an illustration that a lesson may show")
    if figure_format.derived(figure_format.stamp(docs["drawer-derive.json"])["data"]) != {"wait": 5.0}:
        fail("a formula over given numbers was not worked out by code")
    # A few values bound many times fill a table of results: the texts show them at most as often as the budget.
    table = {"id": "dp", "form": "grid", "given": [{"name": "d", "numbers": list(range(9))}], "grid": {"cells": [["{{given.d[%d]}}" % (i % 9) for i in range(r, r + 6)] for r in (0, 6, 12)]}}
    if {c for c, _, _ in figure_format.drawn_problems(table, {})} != {"too-many"}:
        fail("a drawer's table that shows its example values more often than the budget was let through")

    # Cues: every good tag is read, every bad one is dropped, and what a session may do follows the room and what the question has.
    cues = figure_format.CUES
    for tag in cues["good"]:
        for _, _, message in figure_format.cue_problems(tag):
            fail(f"cues.json: a good tag was dropped: {tag}: {message}")
    for bad in cues["bad"]:
        if not figure_format.cue_problems(bad["tag"]):
            fail(f"cues.json: a bad tag was read: {bad['tag']}")
    if {tag.split(" ")[1].rstrip("];") for tag in cues["good"]} != set(cues["verbs"]):
        fail("cues.json: a verb has no good example")
    code, design, bare = has(tests=True), has(estimates=True), has()
    request = "[BOARD draw \"a request in words, long enough to draw from\"]"
    for tag, room, which in (("[BOARD show f]", "interview", code), (request, "interview", code), ("[BOARD see a]", "interview", design), ("[BOARD run s]", "interview", code),
                             ("[BOARD put a = 3 2 4 as chart]", "interview", code), ("[BOARD see a as chart]", "interview", code), ("[BOARD see a as chart named t]", "interview", code),
                             ("[BOARD put a = x y, b = 3 as chart]", "interview", code),
                             ("[BOARD try a = 3]", "interview", bare), ("[BOARD put a = 3 2 4]", "interview", bare), ("[BOARD see a]", "lesson", bare), ("[BOARD run s]", "lesson", design),
                             ("[BOARD step]", "debrief", bare), ("[BOARD pointer f:4 \"here\"]", "interview", code),
                             # try is a lesson's and a debrief's on a question with tests, for now
                             ("[BOARD try a = 3 3]", "interview", code), ("[BOARD try a = 3 3]", "interview", design), ("[BOARD try t]", "lesson", design)):
        if {c for c, _, _ in figure_format.cue_problems(tag, room, which)} != {"no-right"}:
            fail(f"cues.json: a {room} was allowed {tag} on a question that has {[k for k, v in which.items() if v]}")
    for tag, room, which in (("[BOARD see a]", "interview", code), ("[BOARD try a = 3 3, b = 7]", "lesson", code), ("[BOARD try t]", "debrief", code), (request, "debrief", bare), ("[BOARD put a = 4 0 6 2, b = 3 2 5 1]", "interview", code), ("[BOARD put a = \"good as gold\"]", "interview", code), ("[BOARD see a named t]", "interview", code),
                             ("[BOARD put a = 3 1 2 as list]", "lesson", bare), ("[BOARD note \"a line of words\"]", "lesson", bare), ("[BOARD show f; add]", "lesson", bare),
                             ("[BOARD run s; step]", "debrief", code), ("[BOARD point f:2; clear]", "interview", code),
                             ("[BOARD note \"a line of words\"]", "interview", bare), ("[BOARD clear]", "interview", design)):
        if figure_format.cue_problems(tag, room, which):
            fail(f"cues.json: a {room} was refused {tag} on a question that has {[k for k, v in which.items() if v]}")
    if figure_format.rights("interview", bare)["verbs"] != {"note", "clear"}:
        fail("cues.json: an interview on a question with no tests and no estimates may show a one-line note and clear it, and nothing else")
    for room in cues["rights"]["rooms"]:
        for which in (code, design, bare, has(tests=True, estimates=True, figures=True, stages=True)):
            may = figure_format.rights(room, which)
            # the drawer serves a lesson and a debrief; a help room is a lesson once the solution is shown
            if ("draw" in may["verbs"]) != (room in ("lesson", "debrief")) or may["illustration"] != (room != "interview" and which == bare) or (may["values"] == "neither") != (which == bare):
                fail(f"cues.json: the rights of a {room} do not follow from the room and from what the question has")
    for word, numbers in (("S-1 is free", ["1"]), ("MD5, then base62", []), ("10 s up", ["10"]), ("25 × 1", ["25", "1"]), ("O(1) a lookup", ["1"]), ("keeps {{an_estimate}}", []), ("0-3", ["0", "3"]),
                          ("154d02f3adb0…", ["154"]), ("about 1,200 a second", ["1,200"]), ("9h", ["9"]), ("10ms", ["10"]), ("3x faster", ["3"]), ("the 2nd try", ["2"]), ("v2", []), ("7DzytLm", ["7"]),
                          ("p99", []), ("W-2 takes it", ["2"]), ("two of them", []), ("250msecs", ["250"]), ("1e3 tokens", ["1"]), ("cost-5", ["5"]), ("UTF-8", ["8"]), ("seat 2A", ["2"]),
                          ("O(n^2) pairs", ["2"]), ("３ edits", ["３"]), ("½ full", []), ("v2.5", []), ("x800", []), ("0.5 of it", ["0.5"])):
        if figure_format.typed_numbers(word) != numbers:
            fail(f"the number rule reads {figure_format.typed_numbers(word)} in '{word}', not {numbers}")
    for word, digits in (("p99", "99"), ("raised²", "²"), ("½ full", "½"), ("{{given.a[0]}} tokens", ""), ("part Ⅳ", "Ⅳ"), ("no digit here", "")):
        if "".join(figure_format.digits_in(word)) != digits:
            fail(f"a drawer's text '{word}' is read as holding the digits {figure_format.digits_in(word)}, not {digits!r}")


def role_problems(trace):
    """A trace's roles (trace.schema.json) name functions the trace enters and variables those calls have."""
    out, names = [], collections.defaultdict(set)
    calls = []
    for frame in trace["frames"]:
        if "enter" in frame:
            fn = frame["enter"]["fn"]
            calls.append(fn)
            names[fn] |= {a for a, _ in frame["enter"].get("args", [])} | set(frame["enter"].get("shares", []))
        if calls:
            names[calls[-1]] |= {p for p in frame.get("set", {}) if not p.startswith("o")}
    every = set().union(*names.values()) if names else set()
    for fn, roles in trace.get("roles", {}).items():
        if fn not in names:
            out.append(f"roles name {fn}, a function the trace never enters")
            continue
        used = set(roles.get("index", {})) | {n for lists in roles.get("index", {}).values() for n in lists}
        used |= {n for cell in roles.get("cell", []) for n in cell}
        used |= set(roles.get("positions", {})) | {n for lists in roles.get("positions", {}).values() for n in lists}
        for name in sorted(used - every):
            out.append(f"roles of {fn} name {name}, which no call of the trace has")
    return out


def check_runs():
    """Running a solution on the board: roles in the example traces, the run view examples, the limits a
    run is chosen by, the stored runs and calls the board schema carries, and the run line's words."""
    rules = figure_format.RULES
    limits = {limit["id"]: limit for limit in rules["limits"]["list"]}
    if any(limits["teach"][room] > limits["steps"][room] or limits["teach"][room] < 2 for room in ("page", "lesson", "interview")):
        fail("figure.json's teach is no number of steps between 2 and the steps budget")
    for key in ("choose", "view", "words"):
        if key not in rules["steps"]:
            fail(f"figure.json's steps has no {key}: the run rules are missing")
    for key in ("run", "step"):
        if key not in rules["engine"]:
            fail(f"figure.json's engine has no {key} ruling")
    traces = {p.name: json.loads(p.read_text()) for p in (F / "examples/traces").glob("*.json")}
    for name, trace in traces.items():
        for problem in role_problems(trace):
            fail(f"examples/traces/{name}: {problem}")
    daily = traces["daily-temperatures.json"]
    if not role_problems(daily | {"roles": {"grow": {}}}) or not role_problems(daily | {"roles": {daily["entry"]: {"index": {"k": ["answer"]}}}}):
        fail("roles that name a function or a variable the trace lacks were accepted")
    # Every run view example is what steps.view writes: made by code, no title, every mark's id step-, a walk of 2 to teach.
    index = yaml.safe_load((F / "examples/figures.yaml").read_text())["figures"]
    views = [e for e in index if e["file"].startswith("run-view-")]
    if len(views) < 4:
        fail("examples/figures.yaml has fewer run views than the four branches of steps.view")
    for entry in views:
        doc = json.loads((F / "examples/figures" / entry["file"]).read_text())
        members = doc.get("figures", [doc])
        if doc.get("made") != "code" or "title" in doc or len(members) > limits["scene-figures"]["lesson"]:
            fail(f"{entry['file']}: a run view is made by code, has no title and at most scene-figures figures")
        marks = [m for fig in members for m in fig.get("marks", [])] + doc.get("marks", [])
        if any(not m.get("id", "").startswith("step-") for m in marks):
            fail(f"{entry['file']}: a run view's mark has an id that does not start with step-")
        run = doc["data"]["run"]
        if run["steps"] not in ("loop", "call") or not 2 <= len(figure_format.replay(traces[entry["trace"]], run)) - 1 <= limits["teach"]["lesson"]:
            fail(f"{entry['file']}: a run view walks by loop or call, 2 to teach steps")
    # The board schema carries stored runs, the calls that bring one, and the run line.
    board = schema_of(F / "board.schema.json")
    trace = traces["daily-temperatures.json"]
    run = {"solution": trace["solution"], "test": trace["test"], "args": {"temperatures": [50, 52, 49, 55, 51]}, "expected": [1, 2, 1, 0, 0],
           "walk": {"steps": "loop", "loop": 0}, "trace": trace}
    for e in board_def(board, "run").iter_errors(run):
        fail(f"board.schema.json refused a good stored run: {e.message[:200]}")
    for bad in ({"walk": {"steps": "change"}}, {"expected": None, "args": None}, {"other": 1}):
        if not list(board_def(board, "run").iter_errors(run | bad)):
            fail(f"board.schema.json accepted a stored run with {bad}")
    fact = {"solution": trace["solution"], "test": trace["test"], "steps": 5, "by": "loop", "shows": ["temperatures", "stack", "answer", "variables"]}
    facts_schema = {"$defs": board["$defs"], **board["$defs"]["facts"]["properties"]["runs"]}
    for good in ([fact], [fact | {"wrong": True}], [fact | {"by": "call", "fn": "walk"}]):
        if list(jsonschema.Draft202012Validator(facts_schema).iter_errors(good)):
            fail(f"board.schema.json refused facts.runs {good}")
    for bad in ([fact | {"steps": 1}], [fact | {"by": "line"}], [fact | {"shows": []}]):
        if not list(jsonschema.Draft202012Validator(facts_schema).iter_errors(bad)):
            fail(f"board.schema.json accepted facts.runs {bad}")
    request = board_def(board, "request")
    for good in ({"v": 1, "id": "a", "op": "trace", "run": run}, {"v": 1, "id": "a", "op": "args", "cue": "try a = 3 3"}):
        for e in request.iter_errors(good):
            fail(f"board.schema.json refused the call {good['op']}: {e.message[:200]}")
    for bad in ({"v": 1, "id": "a", "op": "trace"}, {"v": 1, "id": "a", "op": "args"}, {"v": 1, "id": "a", "op": "trace", "run": run | {"walk": {}}}):
        if not list(request.iter_errors(bad)):
            fail(f"board.schema.json accepted the call {bad}")
    report = {"through": 1, "focus": "monotonic-stack", "text": "a", "figures": [{"id": "monotonic-stack", "form": "row", "title": "", "made": "code", "groups": [], "marks": [], "members": ["stack"]}],
              "run": {"solution": "monotonic-stack", "test": "example-1", "step": 2, "last": 5, "text": "a"}}
    for e in board_def(board, "report").iter_errors(report):
        fail(f"board.schema.json refused a report with a run: {e.message[:200]}")
    if not list(board_def(board, "report").iter_errors(report | {"run": {"step": 2}})):
        fail("board.schema.json accepted a report's run with nothing but its step")
    # Live try: a run the trace call brings may come with no walk, a stored one may not; forget lets go of yours.
    learner = run | {"solution": "yours", "test": "example-2", "trace": trace | {"solution": "yours", "test": "example-2"}}
    learner.pop("walk")
    for good in ({"v": 1, "id": "a", "op": "trace", "run": learner}, {"v": 1, "id": "a", "op": "trace", "forget": "yours"},
                 {"v": 1, "id": "a", "op": "args", "cue": "try a = 3 3, b = 7"}):
        for e in request.iter_errors(good):
            fail(f"board.schema.json refused the call {good}: {e.message[:200]}")
    for bad in ({"v": 1, "id": "a", "op": "trace", "forget": "monotonic-stack"}, {"v": 1, "id": "a", "op": "trace", "run": learner, "forget": "yours"},
                {"v": 1, "id": "a", "op": "open", "room": "lesson", "facts": {}, "figures": [], "values": {}, "runs": [learner]}):
        if not list(request.iter_errors(bad)):
            fail(f"board.schema.json accepted the call {bad}")
    page_runs = {"$defs": board["$defs"], **board["$defs"]["boardData"]["properties"]["runs"]}
    if not list(jsonschema.Draft202012Validator(page_runs).iter_errors([learner])):
        fail("board.schema.json accepted a page's stored run with no walk")
    response = board_def(board, "response")
    answers = ({"args": {"cue": "try a = 3 3", "ok": True, "solution": "yours", "test": "given", "held": False, "args": {"a": [3, 3], "b": 7}}},
               {"args": {"cue": "try example-2", "ok": True, "solution": "monotonic-stack", "test": "example-2", "held": True}},
               {"args": {"cue": "try q = 3", "ok": False, "code": "bad-target", "hint": "q is no parameter"}},
               {"held": {"solution": "yours", "test": "example-2", "walk": {"steps": "loop", "loop": 0}, "steps": 0, "shows": ["temperatures"]}},
               {"held": {"ok": False, "code": "unbound-name", "at": "data.run.steps", "hint": "nothing to step"}})
    for answer in answers:
        for e in response.iter_errors({"v": 1, "id": "a", "ok": True} | answer):
            fail(f"board.schema.json refused the answer {answer}: {e.message[:200]}")
    for bad in ({"args": {"cue": "try a = 3 3", "ok": True, "name": "a", "value": [3, 3]}}, {"held": {"solution": "yours", "test": "t", "steps": 3, "shows": ["a"]}}):
        if not list(response.iter_errors({"v": 1, "id": "a", "ok": True} | bad)):
            fail(f"board.schema.json accepted the answer {bad}")
    if not list(board_def(board, "report").iter_errors(report | {"run": report["run"] | {"earlier": True}})):
        fail("board.schema.json's run still takes earlier: forget takes a run of earlier code off the board")
    if "turn" not in board["$defs"]["now"]["properties"]:
        fail("board.schema.json's now has no turn, for try's values")
    # The sheet's words for runs and the run line.
    sheet = schema_of(F / "sheet.json")
    words, line = sheet["session"], sheet["report"]
    if not all(isinstance(words.get(k), str) for k in ("runs", "run", "runWrong", "byLoop", "byCall", "runsLeft")) or not isinstance(words.get("runsBudget"), int):
        fail("sheet.json's session lacks the words of the runs line")
    # The grammar the sheet writes from cues.json's patterns (session.grammar): every verb teaches, every token has a meta-name
    # the sheet explains, and every slot the grammar's words fill is there.
    forms = words.get("forms") or {}
    cues = figure_format.CUES
    tokens = {t for v in cues["verbs"].values() for t in re.findall(r"<([a-z]+)>", v["pattern"])}
    # A teach text is a text or parts, each {text, needs}, whose needs are verbs, things a question has, rights.takes or grid.
    needs_ok = set(cues["verbs"]) | set(cues["rights"]["has"]) | (set(cues["rights"].get("takes") or {}) - {"about"}) | {"grid"}

    def teach_ok(value):
        if isinstance(value, str):
            return True
        return isinstance(value, list) and value and all(isinstance(p, dict) and set(p) <= {"text", "needs"} and isinstance(p.get("text"), str)
                                                       and set(p.get("needs") or []) <= needs_ok for p in value)
    for verb, v in cues["verbs"].items():
        if not teach_ok(v.get("teach")):
            fail(f"cues.json verb {verb} has no teach words for the sheet's grammar, or a part needs what no session can have")
    for key in ("addresses", "replaceMade"):
        if not teach_ok(words.get(key)):
            fail(f"sheet.json session.{key} is no text or parts the sheet can write")
    for o in forms.get("options") or []:
        if not set(o.get("needs") or []) <= needs_ok:
            fail("sheet.json session.forms.options needs what no session can have")
    for t in sorted(tokens - set(forms.get("tokens") or {})):
        fail(f"sheet.json session.forms.tokens has no meta-name for <{t}>")
    metas = set((forms.get("tokens") or {}).values()) | {m for lists in ("ids", "slugs") for ms in (forms.get(lists) or {}).values() for m in ms} | set((forms.get("named") or {}).values())
    for m in sorted(metas - set(words.get("means") or {})):
        fail(f"sheet.json session.means does not explain the meta-name {m}")
    for key, want in (("grammar", {"metas"}), ("form", {"form", "teach"}), ("values", {"kept"}), ("numbers", {"verbs"}), ("ageing", {"replies"}),
                      ("replacing", {"made", "notes", "marks"}), ("own", {"what"}), ("ownViews", {"views"}), ("worked", {"views", "own"})):
        if set(re.findall(r"\{([a-z]+)\}", words.get(key) or "")) != want:
            fail(f"sheet.json session.{key} should fill {sorted(want)}")
    if not isinstance(line.get("runMost"), int) or line["runMost"] < 1 or not isinstance(line["run"].get("longest"), int):
        fail("sheet.json report.runMost or report.run.longest is not a whole number of characters")
    slots = re.compile(r"\{([a-z]+)\}")
    for key, want in (("head", {"solution", "test", "step", "last", "by"}), ("now", {"items"}), ("did", {"items"}), ("next", {"items"}),
                      ("end", {"value"}), ("expects", {"value"}), ("value", {"name", "value"}), ("place", {"place", "value"}),
                      ("removed", {"place"}), ("adds", {"place", "value"}), ("drops", {"place", "value"}), ("call", {"call"}),
                      ("returns", {"fn", "value"}), ("more", {"count"}),
                      ("stops", {"error"}), ("right", {"value"})):
        if set(slots.findall(line["run"].get(key, ""))) != want:
            fail(f"sheet.json report.run.{key} does not hold exactly the slots {sorted(want)}")
    if not isinstance(line["run"].get("given"), str) or slots.findall(line["run"]["given"]):
        fail("sheet.json report.run.given is not words with no slot")
    yours = sheet.get("yours", {})
    for key, want in (("ready", {"test", "steps", "by", "shows", "value", "expected"}), ("stopped", {"test", "steps", "by", "shows", "error", "expected"}),
                      ("none", {"test", "why"})):
        if set(slots.findall(yours.get(key, ""))) != want:
            fail(f"sheet.json yours.{key} does not hold exactly the slots {sorted(want)}")
    if not isinstance(yours.get("reasons"), dict) or not yours["reasons"] or any(slots.findall(w) for w in yours["reasons"].values()):
        fail("sheet.json yours.reasons is not a table of plain reasons")


def check_formats():
    catalog, evidence, user = load("catalog.sql"), load("evidence.sql"), load("user.sql")
    shards = schema_of(F / "shards.json")
    if sqlite3.sqlite_version_info < (3, 37):
        fail(f"SQLite {sqlite3.sqlite_version} is older than shards.json's engine requirement")

    # Every catalog table has one home, and every id column has a parent.
    homes = [t for s in shards["shards"] if s != "evidence-delta" for t in shards["shards"][s]["tables"]] + shards["localOnly"]
    fts_shadow = re.compile(r"_fts_")
    tables = {t for t in columns(catalog) if not fts_shadow.search(t)} | {"question_fts", "company_fts"}
    if sorted(homes) != sorted(tables):
        fail(f"shards.json and catalog.sql disagree: {sorted(set(homes) ^ tables)}")
    if set(shards["shards"]["evidence-delta"]["tables"]) != set(shards["shards"]["evidence"]["tables"]):
        fail("evidence-delta must cover the evidence tables")
    known = {(t, c) for t, c, _, _ in REFS} | REFS_NOT_NEEDED
    vocabulary = {"category", "track", "topic", "role_family", "level_band", "stage", "round_kind", "named_round", "theme", "shard_state"}
    for table, cols in columns(catalog).items():
        if not fts_shadow.search(table) and table not in vocabulary and table != "question_fts" and table != "company_fts":
            for column in cols:
                if ID_COLUMN.match(column) and (table, column) not in known and not (table == "question" and column == "rid"):
                    fail(f"catalog.sql: {table}.{column} looks like an id and has no check in REFS")

    # Names that must not exist, cells that must not fit, and tables that must stay strict.
    strict_tables(catalog, "catalog.sql")
    strict_tables(evidence, "evidence.sql")
    strict_tables(user, "user.sql")
    bad_names(catalog, "catalog.sql", NEVER_IN_CATALOG)
    bad_names(evidence, "evidence.sql", set(), NEVER_PARTS | NEVER_IN_EVIDENCE)
    check_catalog_rows(catalog)
    check_evidence_rows(evidence)
    check_user_rows(user)
    check_ledgers()
    check_built_file_rules()

    # JSON and YAML formats.
    check_duplicate_keys()
    check_pointer_rules(shards)
    check_lease()
    check_server()
    check_models()
    check_stacks()
    check_data_copies()
    check_core_copies()
    check_board()
    check_api()
    check_plan()
    check_worklog()
    check_figures()
    check_runs()
    page = {"id": "a", "schema": 2, "domain": "system-design", "title": "a", "difficulty": "easy", "statement": "a", "track": "a", "category": "a", "solution": {}}
    valid(page, schema_of(F / "page.schema.json"), "a good page")
    for bad in ({"tests": {"examples": [], "hidden": []}}, {"domain": "other"}, {"id": "Two Sum"}):
        if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors(page | bad)):
            fail(f"page.schema.json accepted {bad}")
    if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors({k: v for k, v in page.items() if k != "track"})):
        fail("page.schema.json accepted a design page with no track")
    if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors(page | {"domain": "dsa"})):
        fail("page.schema.json accepted a coding page with no tests")
    build = page | {"domain": "build", "formats": ["classic"], "build": {}, "signature": {}, "tests": {"examples": []}, "solutions": {}}
    valid(build, schema_of(F / "page.schema.json"), "a good Build page")
    if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors({k: v for k, v in build.items() if k != "build"})):
        fail("page.schema.json accepted a Build page with no blueprint")
    part = {"part": "clarify", "title": "Ask before you design", "html": "<p>a</p>"}
    checks = {"part": "checks", "title": "What a classic round checks", "html": "<ul></ul>"}
    valid(build | {"chapter": {"classic": {"parts": [checks, part]}}}, schema_of(F / "page.schema.json"), "a Build page with a chapter")
    for bad, why in (({"chat": {"parts": [checks, part]}}, "a format that isn't one"), ({"classic": {"parts": [part, checks]}}, "parts that don't start with checks"),
                     ({"classic": {"parts": [checks, {"part": "clarify", "title": "a"}]}}, "a part with no html")):
        if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors(build | {"chapter": bad})):
            fail(f"page.schema.json accepted a Build chapter with {why}")

    codebase = page | {"domain": "codebase", "track": "projects", "topic": "engines", "topics": {"primary": "projects/engines"}, "summary": "a", "formats": ["on-your-own"],
                       "signature": {}, "compare": {}, "limits": {}, "tests": {"examples": []},
                       "codebase": {"phases": [{"id": "fix", "title": "a", "kind": "fix", "brief": "a"}, {"id": "build", "title": "a", "kind": "build", "brief": "a"}],
                                    "start": {"python": {"entry": "solution.py", "files": {}}}, "explain": [],
                                    "names": {"folder": "a", "files": {"a": "A.java"}, "calls": {"add": ["x"]}}}}
    valid(codebase, schema_of(F / "page.schema.json"), "a good Codebase page")
    # A page published before names existed has none and still opens (the live catalog's ten, until it is published again).
    valid(codebase | {"codebase": {k: v for k, v in codebase["codebase"].items() if k != "names"}}, schema_of(F / "page.schema.json"), "a Codebase page without names")
    for bad, why in (({"formats": ["open-build"]}, "a Build format"), ({"codebase": {**codebase["codebase"], "start": {}}}, "no starting project"),
                     ({"topic": None, **{k: v for k, v in codebase.items() if k != "topic"}}, "no topic"),
                     ({"heldBack": {"bugs": []}}, "its held-back material"), ({"codebase": {**codebase["codebase"], "bugs": []}}, "its bugs"),
                     ({"solutions": {}}, "its reference"), ({"codebase": {**codebase["codebase"], "explain": [{"id": "a", "phase": "a", "question": "a", "key": "a"}]}}, "an explain key"),):
        if not list(jsonschema.Draft202012Validator(schema_of(F / "page.schema.json")).iter_errors({k: v for k, v in (codebase | bad).items() if v is not None})):
            fail(f"page.schema.json accepted a Codebase page with {why}")

    example = yaml.safe_load((F / "examples/taxonomy.yaml").read_text())
    check_taxonomy(example)
    twice = deepcopy(example)
    twice["stages"].append(twice["stages"][0])
    must_fail("a word listed twice", lambda: check_taxonomy(twice))
    track_twice = deepcopy(example)
    track_twice["categories"][1]["tracks"].append(track_twice["categories"][0]["tracks"][0])
    must_fail("a track in two categories", lambda: check_taxonomy(track_twice))
    swapped = deepcopy(example)
    swapped["categories"].reverse()
    must_fail("categories out of order", lambda: check_taxonomy(swapped))
    bands = deepcopy(example)
    bands["level_bands"].reverse()
    must_fail("bands out of order", lambda: check_taxonomy(bands))
    ladder = F / "examples/ladders/example-company.yaml"
    check_ladder(ladder, {w["id"] for w in example["role_families"]}, None)
    must_fail("a ladder's unknown family", lambda: check_ladder(ladder, {"qa"}, None))
    must_fail("a ladder's unknown company", lambda: check_ladder(ladder, None, {"other"}))
    check_contributed_loops(example)

    # The real files, once they exist.
    real = ROOT / "catalog/taxonomy.yaml"
    taxonomy = yaml.safe_load(real.read_text()) if real.exists() else None
    if taxonomy:
        check_taxonomy(taxonomy)
        for problem in question_topic_problems(taxonomy):
            fail(f"catalog/taxonomy.yaml: {problem}")
        for problem in topic_list_problems(taxonomy):
            fail(f"catalog/taxonomy.yaml: {problem}")
        drifted = copy.deepcopy(taxonomy)
        drifted["categories"][0]["tracks"][0]["topics"]["made-up"] = "Made up"
        must_fail("a topic list that drifted from catalog/topics", lambda: [fail(p) for p in topic_list_problems(drifted)])
        for problem in round_word_problems(taxonomy):
            fail(f"round words: {problem}")
        narrow = yaml.safe_load((ROOT / "catalog/round-words.yaml").read_text())
        narrow["older_words"]["words"] = ["phone", "other"]
        must_fail("a round kind no older word can reach", lambda: [fail(p) for p in round_word_problems(taxonomy, words=narrow, mac_words=["phone", "other"])])
        two_lines = "enum RoundKind: String {\n    case phone, coding\n    case other\n}\n"
        must_fail("a second case line in the Mac enum", lambda: [fail(p) for p in round_word_problems(taxonomy, mac_words=mac_round_words(two_lines.replace("case other", "case extra")))])
        if mac_round_words(two_lines) != ["phone", "coding", "other"]:
            fail("the Mac enum parse missed a case line")
        must_fail("the Mac list differing from older_words", lambda: [fail(p) for p in round_word_problems(taxonomy, mac_words=["phone", "coding"])])
        moved = copy.deepcopy(taxonomy)
        moved["categories"][0]["tracks"].append(moved["categories"][3]["tracks"].pop())   # a sql track under dsa
        must_fail("a track under the wrong category", lambda: [fail(p) for p in topic_list_problems(moved)])
        missing = copy.deepcopy(taxonomy)
        missing["categories"][0]["tracks"].pop()
        must_fail("a track missing from the taxonomy", lambda: [fail(p) for p in topic_list_problems(missing)])
    companies = {c["id"] for c in yaml.safe_load((ROOT / "catalog/companies.yaml").read_text())}
    families = {w["id"] for w in taxonomy["role_families"]} if taxonomy else None
    for path in sorted((ROOT / "catalog/ladders").glob("*.yaml")):
        check_ladder(path, families, companies)
    check_list_rules(taxonomy, companies)
    check_home(taxonomy)
    check_study_orders(taxonomy)
    loops = sorted((ROOT / "catalog/loops").glob("*.yaml"))
    if loops and not taxonomy:
        fail("catalog/loops needs catalog/taxonomy.yaml to check its ids")
    elif loops:
        questions = question_ids()
        for path in loops:
            no_links(path)
            for problem in loop_problems(yaml.safe_load(path.read_text()), path.stem, taxonomy, companies, questions):
                fail(f"{path.name}: {problem}")


# --- list rules ------------------------------------------------------------------------------------------------------

def fixed_list_problems(tree, category_of):
    """A fixed list's questions exist, are in its category, appear once, and a name that ends in a number is that long."""
    errs, questions = [], [q["id"] for q in tree.get("questions", [])] + [q["id"] for g in tree.get("groups", []) for h in g.get("groups", [g]) for q in h["questions"]]
    categories = tree["scope"].get("category", [])
    if len(categories) != 1:
        errs.append("a fixed list names one category")
    errs += [f"no question {q}" for q in sorted(set(questions)) if q not in category_of]
    errs += [f"{q} is not in {categories}" for q in sorted(set(questions)) if q in category_of and category_of[q] not in categories]
    errs += [f"{q} is listed twice" for q, n in sorted(collections.Counter(questions).items()) if n > 1]
    size = re.search(r"(\d+)$", tree["name"])
    if size and int(size[1]) != len(questions):
        errs.append(f"is named {tree['name']} and holds {len(questions)} questions")
    return errs


def list_rule_problems(tree, stem, taxonomy, companies):
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(schema_of(SCHEMAS / "list-rule.schema.json")).iter_errors(tree)]
    if errs:
        return errs
    categories = {c["id"]: {t["id"] for t in c["tracks"]} for c in taxonomy["categories"]}
    scope = tree.get("scope") or {}
    if tree["id"] != stem and "each" not in tree:
        errs.append(f"names list {tree['id']}")
    for c in scope.get("category", []):
        if c not in categories:
            errs.append(f"unknown category {c}")
    for t in scope.get("track", []):
        if t not in {x for tracks in categories.values() for x in tracks}:
            errs.append(f"unknown track {t}")
    if companies is not None and scope.get("company") and scope["company"] not in companies:
        errs.append(f"unknown company {scope['company']}")
    each = tree.get("each")
    holes = {"company": "{company}", "loop": "{key}", "track": "{track}"}
    if each and holes[each] not in tree["id"]:
        errs.append(f"each: {each} needs {holes[each]} in the id, or every list would be the same one")
    if not each and ("{" in tree["id"] or "{" in tree["name"]):
        errs.append("a list that is not a template has no {} in its id or name")
    if each == "track" and not scope.get("category"):
        errs.append("each: track needs the category whose tracks to use")
    if (tree["kind"] == "loop-plan") != (each == "loop"):
        errs.append("kind loop-plan and each: loop go together")
    if tree["kind"] == "company" and not each and not scope.get("company"):
        errs.append("a company list names its company in scope")
    if "when" in tree and each not in ("company", "track"):
        errs.append("when belongs to each: company or each: track")
    if "except" in tree and each != "track":
        errs.append("except belongs to each: track")
    for t in tree.get("except", []):
        if t not in {x for tracks in categories.values() for x in tracks}:
            errs.append(f"unknown track {t}")
    if "tree" in tree:
        wanted = [f"{t['id']}/{k}" for c in taxonomy["categories"] if c["id"] in scope.get("category", []) for t in c["tracks"] if not scope.get("track") or t["id"] in scope["track"] for k in t["topics"]]
        placed = [t for g in tree["tree"] for t in g["topics"]]
        errs += [f"the tree has no place for {t}" for t in wanted if t not in placed]
        errs += [f"the tree names {t}, which the list's scope doesn't hold" for t in placed if t not in wanted]
        errs += [f"the tree has {t} twice" for t, n in collections.Counter(placed).items() if n > 1]
    return errs


def home_problems(home, taxonomy, questions, list_ids):
    """What shared/home.json says that isn't so: every id in it is a category, track, role family, question, list or round that exists."""
    errs = []
    tracks = {(c["id"], t["id"]) for c in taxonomy["categories"] for t in c["tracks"]}
    categories = [c["id"] for c in taxonomy["categories"]]
    rounds = {r["id"]: r for r in home["rounds"]}
    choices = {c["id"] for c in home["choices"]}

    def known(what, used, there):
        errs.extend(f"no {what} {x}" for x in sorted(set(used) - set(there)))

    if sorted(n["category"] for n in home["names"]) != sorted(categories):
        errs.append("names has every category once")
    known("role family", (c["family"] for c in home["choices"]), {f["id"] for f in taxonomy["role_families"]})
    known("choice", [x for step in home["plan"] for x in step["choices"]] + home["undecided"], choices)
    known("round", home["everyone"] + home["alsoHere"] + [t for step in home["plan"] for t in step["tabs"]]
          + [r for y in home["years"] for r in y.get("without", [])] + [r for g in home["groups"] + home["folded"] for r in g["rounds"]], rounds)
    known("list", [x for r in home["rounds"] for x in r["lists"]] + [x for g in home["groups"] + home["folded"] for x in g["lists"]] + list(home["lists"]), list_ids)
    for r in home["rounds"]:
        if r["category"] not in categories or r.get("track") and (r["category"], r["track"]) not in tracks:
            errs.append(f"round {r['id']} has no such category or track")
        picks = r.get("picks", [])
        known("question", picks, questions)
        if (r["shows"] == "picks") != (len(picks) == 10) or len(set(picks)) != len(picks):
            errs.append(f"round {r['id']} has ten different picks when it shows picks, and none otherwise")
    return errs


def check_home(taxonomy):
    path = ROOT / "shared/home.json"
    no_links(path)
    home = json.loads(path.read_text())
    lists = {p.stem for p in (ROOT / "catalog/list-rules").glob("*.yaml")}
    lists |= {f"{c['id']}-{t['id']}" for c in taxonomy["categories"] for t in c["tracks"]}  # the rules with one list per track
    questions = question_ids()
    for problem in home_problems(home, taxonomy, questions, lists):
        fail(f"shared/home.json: {problem}")
    for label, change in (("a pick that isn't a question", lambda h: next(r for r in h["rounds"] if r.get("picks"))["picks"].__setitem__(0, "nope")),
                          ("a list that doesn't exist", lambda h: h["rounds"][0]["lists"].append("nope")),
                          ("a tab with no round", lambda h: h["plan"][0]["tabs"].append("nope")),
                          ("a category with no name", lambda h: h["names"].pop())):
        broken = deepcopy(home)
        change(broken)
        must_fail(f"a Home with {label}", lambda: [fail(p) for p in home_problems(broken, taxonomy, questions, lists)])


def check_list_rules(taxonomy, companies):
    rules = sorted((ROOT / "catalog/list-rules").glob("*.yaml"))
    ids = []
    category_of_track = {t["id"]: c["id"] for c in taxonomy["categories"] for t in c["tracks"]} if taxonomy else {}
    category_of = {}
    for p in (ROOT / "catalog/questions").rglob("question.yaml"):                  # questions sit in <folder>/<id> or <folder>/<track>/<id>
        parts = p.relative_to(ROOT / "catalog/questions").parts
        category_of[p.parent.name] = category_of_track.get(parts[1], parts[0]) if len(parts) == 4 else CATEGORY_OF_FOLDER.get(parts[0], parts[0])
    for path in rules:
        tree = yaml.safe_load(path.read_text())
        no_links(path)
        for problem in list_rule_problems(tree, path.stem, taxonomy, companies):
            fail(f"list-rules/{path.name}: {problem}")
        if ("groups" in tree or "questions" in tree) and isinstance(tree.get("scope"), dict):
            for problem in fixed_list_problems(tree, category_of):
                fail(f"list-rules/{path.name}: {problem}")
        ids.append(tree.get("id"))
    if len(ids) != len(set(ids)):
        fail("two list rules share an id")
    if taxonomy is None:
        return
    good = {"id": "x", "name": "Xx", "kind": "path", "description": "a description here", "size": 50, "scope": {"category": ["dsa"]}}
    if list_rule_problems(good, "x", taxonomy, None):
        fail("the list-rule check refused a good rule")
    if list_rule_problems({k: v for k, v in good.items() if k != "description"}, "x", taxonomy, None):
        fail("the list-rule check refused a rule with no line under its name")
    fixed = {k: v for k, v in good.items() if k != "size"} | {"groups": [{"name": "Xx", "groups": [{"name": "Yy", "questions": [{"id": "a"}]}]}]}
    if list_rule_problems(fixed, "x", taxonomy, None) or fixed_list_problems(fixed, {"a": "dsa"}):
        fail("the list-rule check refused a good fixed list")
    flat = {k: v for k, v in good.items() if k != "size"} | {"questions": [{"id": "a"}]}
    if list_rule_problems(flat, "x", taxonomy, None) or fixed_list_problems(flat, {"a": "dsa"}):
        fail("the list-rule check refused a good flat list")
    if list_rule_problems({**good, "order": "easiest", "group": "none"}, "x", taxonomy, None):
        fail("the list-rule check refused a rule that goes easiest first")
    twice = {**fixed, "groups": [{"name": "Xx", "questions": [{"id": "a"}, {"id": "a"}]}]}
    wrong = {**fixed, "name": "Xx 9"}
    for label, problems in (("a question twice", fixed_list_problems(twice, {"a": "dsa"})), ("a question that doesn't exist", fixed_list_problems(fixed, {})),
                            ("a question from another category", fixed_list_problems(fixed, {"a": "sql"})), ("a name that says the wrong length", fixed_list_problems(wrong, {"a": "dsa"})),
                            ("both a size and questions", list_rule_problems({**fixed, "size": 50}, "x", taxonomy, None)),
                            ("a flat list with a question twice", fixed_list_problems({**flat, "questions": [{"id": "a"}, {"id": "a"}]}, {"a": "dsa"})),
                            ("a flat list with a question that doesn't exist", fixed_list_problems(flat, {})),
                            ("a flat list with a question from another category", fixed_list_problems(flat, {"a": "sql"})),
                            ("a flat list that also has groups", list_rule_problems({**flat, "groups": fixed["groups"]}, "x", taxonomy, None)),
                            ("a flat list with a size", list_rule_problems({**flat, "size": 50}, "x", taxonomy, None)),
                            ("easiest first with groups", list_rule_problems({**good, "order": "easiest", "group": "topic"}, "x", taxonomy, None)),
                            ("easiest first with a tree", list_rule_problems({**good, "order": "easiest", "tree": [{"name": "Xx", "topics": ["a/b"]}]}, "x", taxonomy, None))):
        if not problems:
            fail(f"the list-rule check let through {label}")
    for label, broken in (("a size under 5", {**good, "size": 2}), ("an unknown category", {**good, "scope": {"category": ["nope"]}}), ("a made-up key", {**good, "pick": "by hand"}),
                          ("a name that isn't the file", {**good, "id": "y"}), ("a window that doesn't exist", {**good, "window": "week"}), ("a share over 1", {**good, "core": 1.5}),
                          ("a company list with no company", {**good, "kind": "company"}), ("a template that fills nothing in", {**good, "each": "company"}),
                          ("a loop plan that isn't per loop", {**good, "kind": "loop-plan"}), ("three levels of groups", {**good, "group": "subtopic"})):
        must_fail(label, lambda b=broken: [fail(p) for p in list_rule_problems(b, "x", taxonomy, None)])


def study_order_problems(tree, stem, categories):
    """The file's shape, its name, and no id twice. An id the catalog doesn't have is fine: questions come and go, and the list engine ignores it."""
    errs = [e.message[:200] for e in jsonschema.Draft202012Validator(schema_of(SCHEMAS / "study-order.schema.json")).iter_errors(tree)]
    if errs:
        return errs
    if categories is not None and stem not in categories:
        errs.append(f"{stem} is not a category")
    return errs + [f"{q} is listed twice" for q, n in sorted(collections.Counter(tree).items()) if n > 1]


def check_study_orders(taxonomy):
    categories = {c["id"] for c in taxonomy["categories"]} if taxonomy else None
    for path in sorted((ROOT / "catalog/study-order").glob("*.yaml")):
        no_links(path)
        try:
            tree = yaml.safe_load(path.read_text())
        except yaml.YAMLError as e:
            fail(f"study-order/{path.name}: not YAML: {str(e)[:120]}")
            continue
        for problem in study_order_problems(tree, path.stem, categories):
            fail(f"study-order/{path.name}: {problem}")
    if study_order_problems(["a", "b-c"], "dsa", {"dsa"}):
        fail("the study-order check refused a good file")
    for label, tree, stem in (("an id twice", ["a", "b", "a"], "dsa"), ("a file that isn't a list", {"a": 1}, "dsa"), ("an entry that isn't an id", ["a", "Not An Id"], "dsa"),
                              ("an empty file", None, "dsa"), ("a file named for no category", ["a"], "nope")):
        if not study_order_problems(tree, stem, {"dsa"}):
            fail(f"the study-order check let through {label}")


# --- built files ---------------------------------------------------------------------------------------------------

def check_built_catalog(path):
    same_shape(path, "catalog.sql")
    disk = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    db = sqlite3.connect(":memory:")
    disk.backup(db)  # FTS's integrity check is a write
    if db.execute("PRAGMA integrity_check").fetchone()[0] != "ok":
        fail(f"{path}: integrity check failed")
    for table, key in (("question", "rid"), ("company", "cid")):
        for number, text_id in db.execute(f"SELECT {key}, id FROM {table}"):
            if number != rid(text_id):
                fail(f"{table} {text_id}: {key} is not the hash of its id")
    for table, column, parent, key in REFS:
        n = db.execute(f"SELECT count(*) FROM {table} WHERE {column} IS NOT NULL AND {column} NOT IN (SELECT {key} FROM {parent})").fetchone()[0]
        if n:
            fail(f"{path}: {n} rows in {table}.{column} point at nothing in {parent}")
    for sql, name in (("SELECT count(*) FROM q_stats WHERE length(top_companies) - length(replace(top_companies, ', ', ',')) > 2", "more than three names"),
                      ("SELECT count(*) FROM question WHERE tests_hash IS NOT NULL AND (length(tests_hash) <> 32 OR tests_hash GLOB '*[^0-9a-f]*')", "a test hash"),
                      ("SELECT count(*) FROM question WHERE held_hash IS NOT NULL AND (length(held_hash) <> 32 OR held_hash GLOB '*[^0-9a-f]*' OR answer <> 'fix')", "a held-back file's hash"),
                      ("SELECT count(*) FROM question WHERE formats IS NOT NULL AND NOT ((answer = 'build' AND formats BETWEEN 1 AND 7) OR (answer = 'fix' AND formats BETWEEN 1 AND 15))", "question.formats"),
                      ("SELECT count(*) FROM c_stats WHERE build_format NOT IN ('classic', 'machine-coding', 'implementation')", "c_stats.build_format"),
                      ("SELECT count(*) FROM c_stats WHERE codebase_format NOT IN ('inherited-project', 'code-reading', 'assessment')", "c_stats.codebase_format"),
                      ("SELECT count(*) FROM category c WHERE n <> (SELECT count(*) FROM question WHERE category_id = c.id)", "category.n"),
                      ("SELECT count(*) FROM track t WHERE n <> (SELECT count(*) FROM question WHERE track_id = t.id)", "track.n"),
                      ("SELECT count(*) FROM list l WHERE n <> (SELECT count(*) FROM list_item WHERE lid = l.lid)", "list.n"),
                      ("SELECT count(*) FROM loop_stage s JOIN loop l USING (loop_id) WHERE basis = 'contributed' AND seen IS NOT NULL", "a percentage on a contributed page"),
                      ("SELECT count(*) FROM loop_round r JOIN loop l USING (loop_id) WHERE basis = 'contributed' AND per_loop IS NOT NULL", "a count on a contributed page"),
                      ("SELECT count(*) FROM loop_question q JOIN loop l USING (loop_id) WHERE basis = 'contributed' AND n IS NOT NULL", "a count on a contributed page"),
                      ("SELECT count(*) FROM loop_theme t JOIN loop l USING (loop_id) WHERE basis = 'contributed'", "themes on a contributed page"),
                      ("SELECT count(*) FROM loop_question q WHERE NOT EXISTS (SELECT 1 FROM loop_stage s WHERE s.loop_id = q.loop_id AND s.stage = q.stage)", "a question in a stage the page doesn't have"),
                      ("SELECT count(*) FROM loop_round r WHERE NOT EXISTS (SELECT 1 FROM loop_stage s WHERE s.loop_id = r.loop_id AND s.stage = r.stage)", "a round in a stage the page doesn't have")):
        n = db.execute(sql).fetchone()[0]
        if n:
            fail(f"{path}: {n} rows wrong: {name}")
    kinds, named = {r[0] for r in db.execute("SELECT id FROM round_kind")}, {r[0] for r in db.execute("SELECT id FROM named_round")}
    for also_, named_, basis in db.execute("SELECT also, named, basis FROM loop_round JOIN loop USING (loop_id)"):
        try:
            also_list, named_list = json.loads(also_), json.loads(named_)
        except ValueError:
            fail(f"{path}: loop_round holds cells that aren't JSON")
            continue
        if not isinstance(also_list, list) or set(also_list) - kinds:
            fail(f"{path}: loop_round.also holds {also_list}")
        for item in named_list if isinstance(named_list, list) else [None]:
            if not isinstance(item, dict) or item.get("id") not in named or set(item) - {"id", "n"} or ("n" in item and basis == "contributed"):
                fail(f"{path}: loop_round.named holds {item}")
    for (months,) in db.execute("SELECT months FROM q_stats WHERE months <> ''"):
        if not all(re.fullmatch(r"[0-9]+", p.partition(":")[2]) and is_month(p.partition(":")[0]) for p in months.split(",")):
            fail(f"{path}: q_stats.months holds {months[:40]}")
    for fts in ("question_fts", "company_fts"):
        try:
            db.execute(f"INSERT INTO {fts}({fts}, rank) VALUES ('integrity-check', 1)")
        except sqlite3.DatabaseError as e:
            fail(f"{path}: {fts} doesn't match its table: {e}")
    page_schema = schema_of(F / "page.schema.json")
    for (page,) in db.execute("SELECT page FROM question_page"):
        try:
            tree = json.loads(page)
        except ValueError:
            fail(f"{path}: a question page isn't JSON")
            continue
        for e in jsonschema.Draft202012Validator(page_schema).iter_errors(tree):
            fail(f"{path}: page {tree.get('id')}: {e.message[:120]}")


# Tables an evidence file made before them doesn't have; the Publisher reads such a file as having none of their rows.
EVIDENCE_LATER_TABLES = ("e_round_codebase",)


def check_evidence(path, tree=None):
    same_shape(path, "evidence.sql", optional=EVIDENCE_LATER_TABLES)
    db = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    present = {r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type = 'table'")}
    missing = [t for t in EVIDENCE_LATER_TABLES if t not in present]
    if missing:
        print(f"note: made before {', '.join(missing)}; read as having none of its rows")
    entries = yaml.safe_load((ROOT / "catalog/companies.yaml").read_text())
    companies = {c["id"] for c in entries} | {old for c in entries for old in c.get("formerIds") or []}    # an old id still resolves: the Publisher counts it under the kept company
    unknown = {r[0] for t in ("e_report", "e_tag") for r in db.execute(f"SELECT DISTINCT company_id FROM {t}")} - companies
    if unknown and tree is None:  # the two sides move at their own pace: the Publisher leaves these rows out, and nothing stops
        print(f"note: {len(unknown)} company ids aren't in catalog/companies.yaml yet; their rows won't publish")
    for sql, name in (("SELECT count(*) FROM e_round WHERE report_key NOT IN (SELECT report_key FROM e_report)", "e_round with no report"),
                      ("SELECT count(*) FROM e_sighting WHERE report_key NOT IN (SELECT report_key FROM e_report)", "e_sighting with no report"),
                      ("SELECT count(*) FROM e_theme WHERE report_key NOT IN (SELECT report_key FROM e_report)", "e_theme with no report"),
                      ("SELECT count(*) FROM e_round_kind k WHERE NOT EXISTS (SELECT 1 FROM e_round r WHERE r.report_key = k.report_key AND r.pos = k.pos)", "e_round_kind with no round"),
                      ("SELECT count(*) FROM e_round_codebase k WHERE NOT EXISTS (SELECT 1 FROM e_round r WHERE r.report_key = k.report_key AND r.pos = k.pos)", "e_round_codebase with no round"),
                      ("SELECT count(*) FROM e_round_codebase k WHERE NOT EXISTS (SELECT 1 FROM e_round_kind r WHERE r.report_key = k.report_key AND r.pos = k.pos AND r.kind = 'ai-assisted')", "e_round_codebase on a round that isn't AI-assisted"),
                      ("SELECT count(*) FROM e_sighting s WHERE pos IS NOT NULL AND NOT EXISTS (SELECT 1 FROM e_round r WHERE r.report_key = s.report_key AND r.pos = s.pos)", "e_sighting in no round"),
                      ("SELECT count(*) FROM e_theme s WHERE pos IS NOT NULL AND NOT EXISTS (SELECT 1 FROM e_round r WHERE r.report_key = s.report_key AND r.pos = s.pos)", "e_theme in no round"),
                      ("SELECT count(*) FROM e_sighting s JOIN e_report r USING (report_key) WHERE s.on_month <> r.on_month", "e_sighting in another month than its report")):
        if any(t in sql for t in missing):
            continue
        n = db.execute(sql).fetchone()[0]
        if n:
            fail(f"{path}: {n} rows: {name}")
    real = ROOT / "catalog/taxonomy.yaml"
    if tree is None and not real.exists():
        print("note: no catalog/taxonomy.yaml yet, so words aren't checked")
        return
    tree = tree or yaml.safe_load(real.read_text())
    for sql, words in (("SELECT DISTINCT family FROM e_report WHERE family IS NOT NULL", "role_families"), ("SELECT DISTINCT stage FROM e_round", "stages"),
                       ("SELECT DISTINCT kind FROM e_round_kind", "round_kinds"), ("SELECT DISTINCT kind FROM e_sighting", "round_kinds"),
                       ("SELECT DISTINCT named FROM e_round WHERE named IS NOT NULL", "named_rounds"), ("SELECT DISTINCT theme_id FROM e_theme", "themes")):
        extra = {r[0] for r in db.execute(sql)} - {w["id"] for w in tree[words]}
        if extra:
            fail(f"{path}: not in taxonomy {words}: {sorted(extra)[:5]}")


def broken_copies(good_sql, schema, cases, check):
    """A small good file passes `check`; each change to a copy of it must not."""
    with tempfile.TemporaryDirectory() as folder:
        good = Path(folder) / "good.db"
        db = sqlite3.connect(good)
        db.executescript((F / schema).read_text())
        db.executescript(good_sql)
        db.close()
        check(good)
        for label, change in cases:
            copy = Path(folder) / "copy.db"
            shutil.copy(good, copy)
            db = sqlite3.connect(copy)
            db.executescript(change)
            db.close()
            must_fail(label, lambda: check(copy))
            copy.unlink()


def check_built_file_rules():
    q, c = rid("q"), rid("c")
    page = json.dumps({"id": "q", "schema": 2, "domain": "system-design", "title": "a", "difficulty": "easy", "statement": "a", "track": "a", "category": "a", "solution": {}})
    good = f"""
    INSERT INTO category VALUES ('dsa', 'DSA', 'code', 0, 1);
    INSERT INTO track VALUES ('arrays', 'dsa', 'Arrays', 0, 1);
    INSERT INTO topic VALUES ('arrays/a', 'arrays', 'a');
    INSERT INTO question VALUES ({q}, 'q', 'dsa', 'arrays', 'arrays/a', 'a', 'a', '', 2, 'code', 'a', 1, '{"0" * 32}', 1, NULL, NULL, 0);
    INSERT INTO question_topic VALUES ({q}, 'arrays/a');
    INSERT INTO question_former VALUES ('old-q', 'q');
    INSERT INTO question_page VALUES ({q}, CAST('{page}' AS BLOB));
    INSERT INTO company VALUES ({c}, 'c', 'C', '');
    INSERT INTO role_family VALUES ('swe', 'a', 0), ('qa', 'a', 1);
    INSERT INTO level_band VALUES ('mid', 'a', 0);
    INSERT INTO ladder VALUES ({c}, 'swe', 'mid', 'a', '');
    INSERT INTO stage VALUES ('loop', 'a', 0), ('phone', 'a', 1);
    INSERT INTO round_kind VALUES ('dsa', 'a', 'dsa', 0);
    INSERT INTO named_round VALUES ('hm', 'a');
    INSERT INTO theme VALUES ('t', 'dsa', 'a');
    INSERT INTO q_stats (rid, n_all, last_on, months, top_companies) VALUES ({q}, 1, '2026-11', '2026-11:1', 'C');
    INSERT INTO qc (cid, rid, n_all, last_on) VALUES ({c}, {q}, 1, '2026-11');
    INSERT INTO qc_level VALUES ({c}, 'swe', 'mid', {q}, 1, 1.0);
    INSERT INTO sighting (rid, cid, on_date, stage, family, band) VALUES ({q}, {c}, '2026-11', 'loop', 'swe', 'mid');
    INSERT INTO c_stats (cid, tier, last_on) VALUES ({c}, 1, '2026-11');
    INSERT INTO list (lid, id, name, kind, cid, family, band, category_id, n, built_on) VALUES (1, 'l', 'a', 'company', {c}, 'swe', 'mid', 'dsa', 1, '2026-11-07');
    INSERT INTO list_group VALUES (1, 1, NULL, 0, 'a');
    INSERT INTO list_item VALUES (1, 0, {q}, 1, 1, NULL);
    INSERT INTO list_change VALUES (1, {q}, 'add', '2026-11-07');
    INSERT INTO loop VALUES (1, {c}, 'swe', 'mid', 'reports', 'a', 5, 5, 1, 4.0, 'level', '2026-11-07', 5), (2, {c}, 'qa', NULL, 'contributed', 'a', NULL, NULL, NULL, NULL, 'family', '2026-11-07', NULL);
    INSERT INTO loop_stage VALUES (1, 0, 'loop', 0.5, 60), (2, 0, 'loop', NULL, NULL);
    INSERT INTO loop_round VALUES (1, 'loop', 0, 'dsa', 1.5, 60, '["dsa"]', '[{{"id": "hm", "n": 2}}]'), (2, 'loop', 0, 'dsa', NULL, NULL, '[]', '[{{"id": "hm"}}]');
    INSERT INTO loop_question VALUES (1, 'loop', 'dsa', {q}, 2), (2, 'loop', 'dsa', {q}, NULL);
    INSERT INTO loop_theme VALUES (1, 't', 1);
    INSERT INTO post (post_id, cid, family, band, posted_at) VALUES (1, {c}, 'swe', 'mid', '2026-11-07');
    INSERT INTO post_round VALUES (1, 0, 'loop', 'dsa', NULL, NULL);
    INSERT INTO post_question VALUES (1, 0, 0, {q}, NULL, NULL);
    INSERT INTO question_fts(question_fts) VALUES ('rebuild');
    INSERT INTO company_fts(company_fts) VALUES ('rebuild');
    """
    wrong = lambda column: "999" if column in ("rid", "cid", "lid", "gid", "parent", "loop_id", "post_id") else "'nope'"
    cases = [(f"{table}.{column} points at nothing", f"UPDATE {table} SET {column} = {wrong(column)} WHERE {column} IS (SELECT {column} FROM {table} LIMIT 1);") for table, column, _, _ in REFS]
    cases += [
        ("an extra column", "ALTER TABLE question ADD COLUMN extra TEXT;"),
        ("a date on a tag", "ALTER TABLE qc ADD COLUMN tag_since TEXT;"),
        ("an index gone", "DROP INDEX qc_by_question;"),
        ("the wrong schema number", "PRAGMA user_version = 2;"),
        ("a damaged rid", f"UPDATE question SET rid = rid + 1; UPDATE question_page SET rid = rid + 1;"),
        ("a damaged cid", f"UPDATE company SET cid = cid + 1;"),
        ("four names", "UPDATE q_stats SET top_companies = 'a, b, c, d';"),
        ("a day in months", "UPDATE q_stats SET months = '2026-11-07:1';"),
        ("month 13 in months", "UPDATE q_stats SET months = '2026-13:1';"),
        ("no count in months", "UPDATE q_stats SET months = '2026-11:x';"),
        ("a bad test hash", "UPDATE question SET tests_hash = 'zz';"),
        ("a bad held-back hash", "UPDATE question SET answer = 'fix', held_hash = 'zz';"),
        ("formats on a question with no blueprint", "UPDATE question SET formats = 3;"),
        ("a format no question can offer", "UPDATE question SET answer = 'build', formats = 8;"),
        ("a company format that isn't one", "UPDATE c_stats SET build_format = 'lld';"),
        ("a Codebase format that isn't one", "UPDATE c_stats SET codebase_format = 'open-build';"),
        ("a Codebase format past the four", "UPDATE question SET answer = 'fix', formats = 16;"),
        ("a wrong category count", "UPDATE category SET n = 9;"),
        ("a wrong track count", "UPDATE track SET n = 9;"),
        ("a wrong list count", "UPDATE list SET n = 9;"),
        ("a percentage on a contributed page", "UPDATE loop_stage SET seen = 0.4 WHERE loop_id = 2;"),
        ("a count on a contributed round", "UPDATE loop_round SET per_loop = 1.5 WHERE loop_id = 2;"),
        ("a count on a contributed question", "UPDATE loop_question SET n = 3 WHERE loop_id = 2;"),
        ("a theme on a contributed page", "INSERT INTO loop_theme VALUES (2, 't', 1);"),
        ("a named count on a contributed page", """UPDATE loop_round SET named = '[{"id": "hm", "n": 3}]' WHERE loop_id = 2;"""),
        ("a sentence in also", "UPDATE loop_round SET also = 'coding, then design' WHERE loop_id = 1;"),
        ("an unknown word in also", """UPDATE loop_round SET also = '["nope"]' WHERE loop_id = 1;"""),
        ("the wrong shape in named", """UPDATE loop_round SET named = '{"a": 1}' WHERE loop_id = 1;"""),
        ("an unknown word in named", """UPDATE loop_round SET named = '[{"id": "nope"}]' WHERE loop_id = 1;"""),
        ("a round in a stage the page doesn't have", "UPDATE loop_round SET stage = 'phone' WHERE loop_id = 1;"),
        ("a question in a stage the page doesn't have", "UPDATE loop_question SET stage = 'phone' WHERE loop_id = 1;"),
        ("search emptied", "INSERT INTO question_fts(question_fts) VALUES ('delete-all');"),
        ("company search emptied", "INSERT INTO company_fts(company_fts) VALUES ('delete-all');"),
        ("a page that isn't JSON", "UPDATE question_page SET page = CAST('not json' AS BLOB);"),
        ("a page with held-back material", f"""UPDATE question_page SET page = CAST('{json.dumps({**json.loads(page), "heldBack": {}})}' AS BLOB);"""),
        ("a page with hidden tests", f"""UPDATE question_page SET page = CAST('{json.dumps({**json.loads(page), "tests": {"examples": [], "hidden": []}})}' AS BLOB);"""),
    ]
    broken_copies(good, "catalog.sql", cases, check_built_catalog)

    key, other = "0" * 32, "1" * 32
    taxonomy = yaml.safe_load((F / "examples/taxonomy.yaml").read_text())
    word_rows = f"""
    INSERT INTO e_report VALUES ('{key}', 'a', 'swe', 'mid', 0, '2026-11', 'offer');
    INSERT INTO e_round VALUES ('{key}', 1, 'loop', 60, 'hiring-manager');
    INSERT INTO e_round_kind VALUES ('{key}', 1, 'dsa');
    INSERT INTO e_round VALUES ('{key}', 2, 'loop', 60, NULL);
    INSERT INTO e_round_kind VALUES ('{key}', 2, 'ai-assisted');
    INSERT INTO e_round_codebase VALUES ('{key}', 2, 'code-reading');
    INSERT INTO e_sighting VALUES ('{key}', 1, 'q', 'dsa', '2026-11', 0);
    INSERT INTO e_theme VALUES ('{key}', 1, 'conflict');
    INSERT INTO e_tag VALUES ('a', 'q', '30d', 'high');
    """
    evidence_cases = [(f"{table} with no report", f"UPDATE {table} SET report_key = '{other}';") for table in ("e_round", "e_sighting", "e_theme")]
    evidence_cases += [
        ("a round's kind with no round", f"UPDATE e_round_kind SET report_key = '{other}';"),
        ("a Codebase format with no round", "UPDATE e_round_codebase SET pos = 9;"),
        ("a Codebase format on a round that isn't AI-assisted", "UPDATE e_round_kind SET kind = 'dsa' WHERE pos = 2;"),
        ("a sighting in no round", "UPDATE e_sighting SET pos = 9;"),
        ("a theme in no round", "UPDATE e_theme SET pos = 9;"),
        ("a sighting in another month", "UPDATE e_sighting SET on_month = '2026-10';"),
        ("an extra column", "ALTER TABLE e_tag ADD COLUMN source_id INTEGER;"),
        ("a date on a tag", "ALTER TABLE e_tag ADD COLUMN first_month TEXT;"),
        ("the wrong schema number", "PRAGMA user_version = 2;"),
        ("an unknown family", "UPDATE e_report SET family = 'nope';"),
        ("an unknown stage", "UPDATE e_round SET stage = 'nope';"),
        ("an unknown round kind", "UPDATE e_round_kind SET kind = 'nope';"),
        ("an unknown sighting kind", "UPDATE e_sighting SET kind = 'nope';"),
        ("an unknown named round", "UPDATE e_round SET named = 'nope';"),
        ("an unknown theme", "UPDATE e_theme SET theme_id = 'nope';"),
    ]
    broken_copies(word_rows, "evidence.sql", evidence_cases, lambda path: check_evidence(path, taxonomy))


def main():
    args = sys.argv[1:]
    if args[:1] == ["--db"]:
        check_built_catalog(args[1])
    elif args[:1] == ["--evidence"]:
        check_evidence(args[1])
    elif args[:1] == ["--pointer"]:
        version = load("catalog.sql").execute("PRAGMA user_version").fetchone()[0]
        for problem in pointer_problems(json.loads(Path(args[1]).read_text()), schema_of(F / "server.json")["pointerKeys"], schema_of(F / "shards.json"), version):
            fail(problem)
    elif args[:1] == ["--release"]:
        for problem in release_problems(schema_of(F / "server.json")):
            fail(problem)
    elif args:
        sys.exit(__doc__)
    else:
        check_formats()
    if errors:
        print("formats check failed:\n  " + "\n  ".join(errors))
        sys.exit(1)
    print("formats ok")


if __name__ == "__main__":
    main()
