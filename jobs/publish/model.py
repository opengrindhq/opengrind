"""The catalog and the evidence, joined into one published.db: every table of formats/catalog.sql, filled.

Inputs are files: the built catalog (jobs/build/build.py's output), catalog/companies.yaml, the taxonomy, the optional evidence database and
the feed. The same inputs and the same `now` give the same rows. Nothing here reads a clock, a network or an environment variable.
The ranking weights only sort; no screen shows them (rank.py). The Loop pages and the lists are made by loops.py and lists.py.
"""
import collections, hashlib, json, lzma, os, re, sqlite3
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import yaml

import community as people
import rank

ROOT = Path(__file__).resolve().parents[2]
DIFFICULTY = {"easy": 1, "medium": 2, "hard": 3, "expert": 4}
MODES = {"practice": 1, "learn": 2, "interview": 4}
FORMATS = {"classic": 1, "machine-coding": 2, "implementation": 4}     # question.formats, the Build formats a question offers
CODEBASE_FORMATS = {"inherited-project": 1, "code-reading": 2, "assessment": 4, "on-your-own": 8}   # question.formats of a Codebase question
TAG_WINDOWS = {"30d": 0, "3mo": 1, "6mo": 2, "older": 3, "any": 4}   # fresher first, when two tags name one pair
TAG_BANDS = {"high": 0, "medium": 1, "low": 2}


def number_of(text_id):
    """rid and cid: formats/shards.json idHash."""
    return int.from_bytes(hashlib.sha256(text_id.encode()).digest()[:8], "big") & ((1 << 63) - 1)


def file_hash(data):
    return hashlib.sha256(data).hexdigest()[:32]


def xz(data):
    return lzma.compress(data, format=lzma.FORMAT_XZ, check=lzma.CHECK_CRC64, preset=6)


def month_back(month, n):
    """The month n-1 months before `month`, so that the last n months run from it to `month`."""
    year, number = int(month[:4]), int(month[5:])
    number -= n - 1
    while number <= 0:
        year, number = year - 1, number + 12
    return f"{year:04d}-{number:02d}"


def months_between(older, newer):
    return (int(newer[:4]) - int(older[:4])) * 12 + int(newer[5:]) - int(older[5:])


# --- taxonomy ------------------------------------------------------------------------------------------------------

def taxonomy_from_topics(dist):
    """Until catalog/taxonomy.yaml exists, the same shape built from today's topic files."""
    topics = json.loads((dist / "topics.json").read_text())
    design = json.loads((dist / "system-design.json").read_text())
    by_category = {"dsa": [], "build": [], "system-design": [], "sql": [], "behavioural": [], "fundamentals": [], "debug-review": []}
    for domain, category in (("dsa", "dsa"), ("sql", "sql")):
        for track, value in topics[domain].items():
            by_category[category].append({"id": track, "name": value["name"], "topics": value["subtopics"]})
    for track, value in design["tracks"].items():
        by_category["build" if track == "lld" else "system-design"].append({"id": track, "name": value["name"], "topics": value["categories"]})
    names = [("dsa", "DSA", "code"), ("build", "Build", "build"), ("system-design", "System Design", "design"), ("sql", "SQL", "query"),
             ("behavioural", "Behavioural", "story"), ("fundamentals", "Fundamentals", "card"), ("debug-review", "Codebase", "fix")]
    word = lambda i: {"id": i, "name": i.replace("-", " ").title()}
    return {
        "categories": [{"id": i, "name": n, "answer": a, "tracks": by_category[i]} for i, n, a in names],
        "role_families": [word(i) for i in ("swe", "frontend", "mobile", "ml", "data-eng", "data-analyst", "sre", "qa", "security", "embedded", "quant", "pm", "manager", "other")],
        "level_bands": [word(i) for i in ("intern", "entry", "mid", "senior", "staff", "principal")],
        "stages": [word(i) for i in ("oa", "phone", "take-home", "loop", "team-match")],
        "round_kinds": [{**word(i), "category": c} if c else word(i) for i, c in (("dsa", "dsa"), ("lld", "build"), ("machine-coding", "build"), ("implementation", "build"), ("system-design", "system-design"), ("sql", "sql"),
                                                                               ("behavioural", "behavioural"), ("fundamentals", "fundamentals"), ("resume", None), ("other", None))],
        "named_rounds": [word(i) for i in ("bar-raiser", "hiring-manager", "team-match", "recruiter-call", "machine-coding")],
        "themes": [],
    }


def load_taxonomy(root, dist):
    real = root / "catalog/taxonomy.yaml"
    return yaml.safe_load(real.read_text()) if real.exists() else taxonomy_from_topics(dist)


# --- one question's page and tests -----------------------------------------------------------------------------------

def served_file(obj, files, cache):
    """(hash, bytes) of a JSON value written as a served file, t/<hash>, xz-compressed."""
    raw = json.dumps(obj, separators=(",", ":"), ensure_ascii=False).encode()
    key = Path(cache) / hashlib.sha256(raw).hexdigest()[:32]  # xz is slow: the same file is compressed once
    packed = key.read_bytes() if key.exists() else xz(raw)
    if not key.exists():
        key.write_bytes(packed)
    h = file_hash(packed)
    target = Path(files) / "t" / h
    if not target.exists():
        target.write_bytes(packed)
    return h, len(packed)


def one_page(args):
    """In a worker process: the page without hidden tests or held-back material, and each of those as its own served file.
    The judge loads the hidden tests; only the code that needs it loads the held-back material (a Codebase question's)."""
    path, files, cache = args
    tree = json.loads(Path(path).read_text())
    tests = tree.get("tests")
    hidden = tests.pop("hidden", None) if isinstance(tests, dict) else None
    held = tree.pop("heldBack", None)
    page = json.dumps(tree, separators=(",", ":"), ensure_ascii=False).encode()
    h, size = served_file(hidden, files, cache) if hidden is not None else (None, 0)
    kh, ksize = served_file(held, files, cache) if held is not None else (None, 0)
    return tree["id"], page, h, size, kh, ksize


# --- the build -------------------------------------------------------------------------------------------------------

def former_rows(root):
    """[(old id, kept id)] from the `formerIds` in the catalog's question files. A merged question's old id resolves to the one that kept it."""
    out = {}
    loader = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
    for path in sorted((Path(root) / "catalog/questions").rglob("question.yaml")):
        text = path.read_text()
        if "formerIds" not in text:
            continue
        for old in yaml.load(text, Loader=loader).get("formerIds") or []:
            if old in out:
                raise SystemExit(f"former id {old} is on {out[old]} and on {path.parent.name}")
            out[old] = path.parent.name
    return sorted(out.items())


def company_former_rows(root):
    """[(old id, kept id)] from the `formerIds` in catalog/companies.yaml. A company that turned up under two spellings keeps one entry; evidence, posts and taps that
    name the other spelling's id count under the kept one."""
    out, listed = {}, set()
    for c in yaml.safe_load((Path(root) / "catalog/companies.yaml").read_text()):
        listed.add(c["id"])
        for old in c.get("formerIds") or []:
            if old in out:
                raise SystemExit(f"former company id {old} is on {out[old]} and on {c['id']}")
            out[old] = c["id"]
    still = sorted(set(out) & listed)
    if still:
        raise SystemExit(f"former company ids that are still companies: {still[:5]}")
    return sorted(out.items())


def build(dist, root, db_path, files, cache, now_month, evidence=None, feed=None, jobs=None, community=None, today=None, previous=None):
    """Returns the statistics worth printing. `files` gets t/<hash> for every question with hidden tests.

    `today` (YYYY-MM-DD) dates the lists and Loop pages; `previous` is {'loops': path, 'lists': path, 'carry': bool}, last week's shards: pages and lists
    are kept against them (the stabilizers), or, with 'carry', copied whole, which is what an hourly or daily run does."""
    dist, root, files, cache = Path(dist), Path(root), Path(files), Path(cache)
    (files / "t").mkdir(parents=True, exist_ok=True)
    cache.mkdir(parents=True, exist_ok=True)
    if os.path.exists(db_path):
        os.remove(db_path)
    db = sqlite3.connect(db_path)
    db.executescript((root / "formats/catalog.sql").read_text())
    db.execute("PRAGMA synchronous = OFF")
    stats = collections.Counter()
    taxonomy = load_taxonomy(root, dist)

    # core: the taxonomy
    category_of_track = {t["id"]: c["id"] for c in taxonomy["categories"] for t in c["tracks"]}
    questions = []  # (id, category, track, topic, title, summary, known_as, difficulty, answer, status, modes, also, formats)
    index = json.loads((dist / "index.json").read_text())["questions"]
    sql_listing = json.loads((dist / "sql.json").read_text())["questions"]
    design = json.loads((dist / "system-design.json").read_text())["questions"]
    rooms = json.loads((dist / "rooms.json").read_text())["questions"] if (dist / "rooms.json").exists() else []
    codebase = json.loads((dist / "codebase.json").read_text())["questions"] if (dist / "codebase.json").exists() else []
    answer_of = {c["id"]: c["answer"] for c in taxonomy["categories"]}
    track_answer = {t["id"]: t["answer"] for c in taxonomy["categories"] for t in c["tracks"] if t.get("answer")}   # a track may differ from its category
    for domain, listing in (("dsa", index), ("sql", sql_listing), ("rooms", rooms)):
        for q in listing:
            topic = q["topics"]["primary"]
            track = topic.split("/")[0]
            questions.append((q["id"], category_of_track[track], track, topic, q["title"], q["summary"], "\n".join(q.get("knownAs") or []),
                              DIFFICULTY[q["difficulty"]], track_answer.get(track, answer_of[category_of_track[track]]), q["status"], sum(MODES[m] for m in q.get("modes") or []), q["topics"].get("also") or [], None))
    for q in design:
        category = category_of_track[q["track"]]
        formats = sum(FORMATS[f] for f in q.get("formats") or []) or None   # a question with a blueprint; every other one keeps its track's answer
        questions.append((q["id"], category, q["track"], f"{q['track']}/{q['category']}", q["title"], q.get("summary") or "", "\n".join(q.get("knownAs") or []),
                          DIFFICULTY[q["difficulty"]], "build" if formats else track_answer.get(q["track"], answer_of[category]), "verified", sum(MODES[m] for m in q.get("modes") or []), [], formats))
    for q in codebase:
        category = category_of_track[q["track"]]
        questions.append((q["id"], category, q["track"], f"{q['track']}/{q['topic']}", q["title"], q["summary"], "", DIFFICULTY[q["difficulty"]],
                          track_answer.get(q["track"], answer_of[category]), "verified", sum(MODES[m] for m in q["modes"]), [], sum(CODEBASE_FORMATS[f] for f in q["formats"])))
    questions.sort(key=lambda q: q[0])
    ids = [q[0] for q in questions]
    rid = {i: number_of(i) for i in ids}
    if len(set(rid.values())) != len(ids):
        raise SystemExit("two question ids got the same rid")
    n_category, n_track = collections.Counter(q[1] for q in questions), collections.Counter(q[2] for q in questions)
    for k, c in enumerate(taxonomy["categories"]):
        db.execute("INSERT INTO category VALUES (?, ?, ?, ?, ?)", (c["id"], c["name"], c["answer"], k, n_category[c["id"]]))
        for j, t in enumerate(c["tracks"]):
            db.execute("INSERT INTO track VALUES (?, ?, ?, ?, ?)", (t["id"], c["id"], t["name"], j, n_track[t["id"]]))
            db.executemany("INSERT INTO topic VALUES (?, ?, ?)", [(f"{t['id']}/{key}", t["id"], name) for key, name in t["topics"].items()])
    db.executemany("INSERT INTO role_family VALUES (?, ?, ?)", [(w["id"], w["name"], k) for k, w in enumerate(taxonomy["role_families"])])
    db.executemany("INSERT INTO level_band VALUES (?, ?, ?)", [(w["id"], w["name"], k) for k, w in enumerate(taxonomy["level_bands"])])
    db.executemany("INSERT INTO stage VALUES (?, ?, ?)", [(w["id"], w["name"], k) for k, w in enumerate(taxonomy["stages"])])
    db.executemany("INSERT INTO round_kind VALUES (?, ?, ?, ?)", [(w["id"], w["name"], w.get("category"), k) for k, w in enumerate(taxonomy["round_kinds"])])
    db.executemany("INSERT INTO named_round VALUES (?, ?)", [(w["id"], w["name"]) for w in taxonomy["named_rounds"]])
    db.executemany("INSERT INTO theme VALUES (?, ?, ?)", [(w["id"], w["category"], w["name"]) for w in taxonomy["themes"]])
    companies = sorted(yaml.safe_load((root / "catalog/companies.yaml").read_text()), key=lambda c: c["id"])
    cid = {c["id"]: number_of(c["id"]) for c in companies}
    if len(set(cid.values())) != len(companies):
        raise SystemExit("two company ids got the same cid")
    db.executemany("INSERT INTO company VALUES (?, ?, ?, ?)", [(cid[c["id"]], c["id"], c["name"], "\n".join(c.get("aliases") or [])) for c in companies])

    # pages and tests
    work = [(str(dist / "q" / f"{i}.json"), str(files), str(cache)) for i in ids]
    with ProcessPoolExecutor(jobs or min(4, os.cpu_count())) as pool:
        made = list(pool.map(one_page, work, chunksize=8))
    tests = {}
    for (i, page, h, size, kh, ksize) in made:
        db.execute("INSERT INTO question_page VALUES (?, ?)", (rid[i], page))
        tests[i] = (h, size, kh, ksize)
    for q in questions:
        h, size, kh, ksize = tests[q[0]]
        db.execute("INSERT INTO question VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", (rid[q[0]], *q[:11], h, size, q[12], kh, ksize))
        db.executemany("INSERT INTO question_topic VALUES (?, ?)", [(rid[q[0]], t) for t in sorted(q[11])])
    stats["tests"] = sum(1 for h, _, _, _ in tests.values() if h)
    former = former_rows(root)
    still = [old for old, kept in former if old in rid]
    if still:
        raise SystemExit(f"former ids that are still questions: {still[:5]}")
    kept_rows = [(old, kept) for old, kept in former if kept in rid]     # an id that names no question here is dropped and counted, as in evidence
    db.executemany("INSERT INTO question_former VALUES (?, ?)", kept_rows)
    stats["former ids"], stats["former ids dropped"] = len(kept_rows), len(former) - len(kept_rows)

    ladder_rows(db, root, cid, taxonomy, stats)
    company_former = dict(company_former_rows(root))
    if evidence or community:
        evidence_rows(db, evidence, rid, cid, companies, taxonomy, now_month, stats, community, dict(kept_rows), company_former)
    if evidence:
        weekly_rows(db, evidence, root, taxonomy, companies, cid, rid, now_month, today or now_month + "-01", previous or {}, stats, company_former)
    if community:
        community_feed(db, community["mirror"], rid, cid, taxonomy, stats, company_former)
    elif feed:
        feed_rows(db, feed, rid, cid, taxonomy, stats, root)
    db.execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')")
    db.execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')")
    db.commit()
    db.close()
    return stats, {x for h, _, kh, _ in tests.values() for x in (h, kh) if x}   # the served files: hidden tests and held-back material


def freshest_tags(rows, former=None):
    """One tag per pair: the freshest window, then the best band. A merged question's tags join the question that kept it,
    and a pair tagged on both ends up as one. Returns {(company, question): (window, band)}."""
    best = {}
    for company, question, window, band in rows:
        question = (former or {}).get(question, question)
        rank = (TAG_WINDOWS.get(window, len(TAG_WINDOWS)), TAG_BANDS.get(band, len(TAG_BANDS)))
        if (company, question) not in best or rank < best[(company, question)][0]:
            best[(company, question)] = (rank, window, band)
    return {pair: (window, band) for pair, (_, window, band) in best.items()}


def evidence_rows(db, path, rid, cid, companies, taxonomy, now_month, stats, community=None, former=None, company_former=None):
    """Everything that is counted: the evidence file's reports and tags, and the community's live posts and taps. Either may be missing.
    A post is a report and its questions are sightings with a day; a tap is a sighting with a month and no report. A question id that was
    merged into another is the other (a report that names both counts once). A company id folded into another is the other, in the file, the posts and the taps."""
    import loops
    former = former or {}
    company_former = company_former or {}
    stages, families = {w["id"] for w in taxonomy["stages"]}, {w["id"] for w in taxonomy["role_families"]}
    bands = {w["id"] for w in taxonomy["level_bands"]}
    info, stage_of, found, tag_source = {}, {}, [], []   # info: key -> (company, family, band, counts as a report)
    rounds_of = collections.defaultdict(list)            # company -> [(month, kinds, named)]: the rounds behind its usual Build format
    codebase_of = collections.defaultdict(list)          # company -> [(month, kinds, format)]: the rounds behind its usual Codebase format
    if path:
        e = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
        month_of, kinds_of = {}, collections.defaultdict(set)
        for key, company, family, band, month in e.execute("SELECT report_key, company_id, family, band, on_month FROM e_report ORDER BY report_key"):
            info[key] = (company_former.get(company, company), family, band, True)
            month_of[key] = month
        for key, pos, kind in e.execute("SELECT report_key, pos, kind FROM e_round_kind"):
            kinds_of[(key, pos)].add(kind)
        formats_of = {}
        if e.execute("SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'e_round_codebase'").fetchone():   # a file made before the table has none
            formats_of = {(key, pos): fmt for key, pos, fmt in e.execute("SELECT report_key, pos, format FROM e_round_codebase")}
        for key, pos, stage, named in e.execute("SELECT report_key, pos, stage, named FROM e_round ORDER BY report_key, pos"):
            stage_of[(key, pos)] = stage
            if key in info:
                rounds_of[info[key][0]].append((month_of[key], kinds_of[(key, pos)], named))
                codebase_of[info[key][0]].append((month_of[key], kinds_of[(key, pos)], formats_of.get((key, pos))))
        for key, pos, question, kind, month, vague in e.execute("SELECT report_key, pos, question_id, kind, on_month, vague FROM e_sighting ORDER BY report_key, pos, question_id"):
            found.append((key, pos, former.get(question, question), month, vague, question in former, None, None, None))
        tag_source = [(company_former.get(c, c), q, w, b) for c, q, w, b in e.execute("SELECT company_id, question_id, window, band FROM e_tag ORDER BY company_id, question_id")]
        e.close()
    if community:
        held_back = []
        for p in people.live_posts(community["mirror"], held_back, company_former):
            key = f"post-{p['id']}"
            info[key] = (p["company_id"], p["family"] if p["family"] in families else None, p["band"] if p["band"] in bands else None, True)
            for r in p["rounds"]:
                stage_of[(key, r["pos"])] = r["stage"] if r["stage"] in stages else None
                rounds_of[p["company_id"]].append((p["interviewed_on"][:7], {r["kind"]}, None))
            seen = set()
            for q in p["questions"]:
                question = former.get(q["question_id"], q["question_id"]) if q["question_id"] else None
                if question and (q["pos"], question) not in seen and re.fullmatch(r"\d{4}-\d{2}(-\d{2})?", p["interviewed_on"]):
                    seen.add((q["pos"], question))
                    found.append((key, q["pos"], question, p["interviewed_on"], 0, q["question_id"] in former, p["id"], q["variant"], p["location"]))
        stats["posts held back for a look: a link, a site name or contact details"] = len(held_back)
        taps, over = people.live_taps(community["mirror"], community["tap_cap"], company_former)
        stats["taps over a person's cap for a month, not counted"] = over
        once = set()
        for t in taps:
            mapped = former.get(t["question_id"], t["question_id"])
            if (t["user_id"], t["month"], mapped, t["company_id"]) in once:   # a person who tapped a merged question and the one that kept it counts once
                stats["taps repeating a merged question, not counted"] += 1
                continue
            once.add((t["user_id"], t["month"], mapped, t["company_id"]))
            key = f"tap-{t['id']}"
            info[key] = (t["company_id"], t["family"] if t["family"] in families else None, t["band"] if t["band"] in bands else None, False)
            stage_of[(key, None)] = t["stage"] if t["stage"] in stages else None
            found.append((key, None, former.get(t["question_id"], t["question_id"]), t["month"], 0, t["question_id"] in former, None, None, None))
    # A report that names a merged question and the question that kept it counts once.
    groups = collections.defaultdict(list)
    for row in found:
        groups[(row[0], row[2])].append(row)
    found = sorted((r for rows in groups.values() for r in ([min(rows, key=lambda r: (r[1] is None, r[1] or 0))] if any(r[5] for r in rows) else rows)),
                   key=lambda r: (r[0], r[1] is None, r[1] or 0, r[2]))
    m3, m6, m12 = month_back(now_month, 3), month_back(now_month, 6), month_back(now_month, 12)
    weight = lambda month, vague: rank.report_weight(month, now_month, vague)
    per_pair = collections.defaultdict(lambda: [0, 0, 0, None, 0.0])  # n_all, n_6mo, n_12mo, last, weight
    per_question = collections.defaultdict(lambda: {"n": 0, "m3": 0, "m6": 0, "m12": 0, "last": None, "months": collections.Counter(), "companies": set()})
    per_level, level_weight, sightings = collections.Counter(), collections.Counter(), []
    for key, pos, question, date, vague, _, post_id, variant, location in found:
        company, family, band, _ = info[key]
        month = date[:7]
        if question not in rid or company not in cid:
            stats["sightings left out: an id is not in the catalog"] += 1
            continue
        family, band = (family if family in families else None), (band if band in bands else None)
        pair = per_pair[(cid[company], rid[question])]
        pair[0] += 1
        pair[1] += month >= m6
        pair[2] += month >= m12
        pair[3] = max(pair[3] or "", month)
        pair[4] += weight(month, vague)
        q = per_question[rid[question]]
        q["n"] += 1
        q["m3"] += month >= m3
        q["m6"] += month >= m6
        q["m12"] += month >= m12
        q["last"] = max(q["last"] or "", month)
        q["months"][month] += 1
        q["companies"].add(company)
        if family and band:
            per_level[(cid[company], family, band, rid[question])] += 1
            level_weight[(cid[company], family, band, rid[question])] += weight(month, vague)
        stage = stage_of.get((key, pos))
        sightings.append((rid[question], cid[company], date, stage if stage in stages else None, family, band, post_id, variant, location))
    present = lambda v: (v is not None, v if v is not None else 0)
    db.executemany("INSERT INTO sighting VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)", sorted(sightings, key=lambda s: tuple(present(v) for v in s)))
    tags = {}
    for (company, question), tag in sorted(freshest_tags(tag_source, former).items()):
        if question in rid and company in cid:
            tags[(cid[company], rid[question])] = tag
        else:
            stats["tags left out: an id is not in the catalog"] += 1
    rows = []
    for pair in sorted(set(per_pair) | set(tags)):
        a, tag = per_pair.get(pair, [0, 0, 0, None, 0.0]), tags.get(pair)
        points = rank.tag_points(*tag) if tag else 0
        rows.append((pair[0], pair[1], a[0], a[1], a[2], a[3], 1 if tag else 0, tag[0] if tag else None, tag[1] if tag else None, round(a[4] + points, 4)))
    db.executemany("INSERT INTO qc VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", rows)
    db.executemany("INSERT INTO qc_level VALUES (?, ?, ?, ?, ?, ?)", [(*k, n, round(level_weight[k], 4)) for k, n in sorted(per_level.items())])
    name_of = {cid[c["id"]]: c["name"].replace(", ", " ") for c in companies}
    by_question = collections.defaultdict(list)
    for row in rows:
        by_question[row[1]].append((row[9], row[6], name_of[row[0]]))
    q_rows = []
    for r in sorted(by_question):
        pairs = sorted(by_question[r], key=lambda x: (-x[0], x[2]))
        q = per_question.get(r) or {"n": 0, "m3": 0, "m6": 0, "m12": 0, "last": None, "months": {}, "companies": set()}
        q_rows.append((r, q["n"], q["m3"], q["m6"], q["m12"], len(q["companies"]), sum(p[1] for p in pairs), q["last"], pairs[0][0],
                       ",".join(f"{m}:{n}" for m, n in sorted(q["months"].items())), ", ".join(p[2] for p in pairs[:3])))
    db.executemany("INSERT INTO q_stats VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", q_rows)
    reports = collections.Counter(v[0] for v in info.values() if v[3])
    totals = {r[0]: r[1:] for r in db.execute("SELECT cid, count(*), sum(n_all), max(last_on) FROM qc GROUP BY cid")}
    c_rows = []
    for c in companies:
        n, (questions, times, last) = reports[c["id"]], totals.get(cid[c["id"]], (0, 0, None))
        if n or questions:
            c_rows.append((cid[c["id"]], 1 if n >= 50 else 2 if n >= 5 else 3, n, questions, times or 0, last, loops.usual_build_format(rounds_of[c["id"]], now_month), loops.usual_codebase_format(codebase_of[c["id"]], now_month)))
    db.executemany("INSERT INTO c_stats VALUES (?, ?, ?, ?, ?, ?, ?, ?)", sorted(c_rows, key=lambda row: row[0]))
    stats["tags"] = len(tags)
    stats["reports"] = sum(1 for v in info.values() if v[3])


def community_feed(db, mirror, rid, cid, taxonomy, stats, company_former=None):
    """The newest live posts of accounts that aren't banned. A word that isn't the taxonomy's is left empty rather than guessed, and a question id
    the catalog doesn't know is left out, with the title a person gave for a question the catalog lacks."""
    stages, kinds = {w["id"] for w in taxonomy["stages"]}, {w["id"] for w in taxonomy["round_kinds"]}
    families, bands = {w["id"] for w in taxonomy["role_families"]}, {w["id"] for w in taxonomy["level_bands"]}
    former = dict(db.execute("SELECT old_id, qid FROM question_former"))
    posts = [p for p in people.live_posts(mirror, None, company_former) if p["company_id"] in cid and re.fullmatch(r"\d{4}-\d{2}(-\d{2})?", p["interviewed_on"])]
    posts = sorted(posts, key=lambda p: (p["created_at"], p["id"]), reverse=True)[:people.FEED]
    for p in sorted(posts, key=lambda p: p["id"]):
        db.execute("INSERT INTO post VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                   (p["id"], cid[p["company_id"]], p["family"] if p["family"] in families else None, p["band"] if p["band"] in bands else None, p["role_text"], p["level_text"],
                    p["location"], p["interviewed_on"], p["outcome"], p["notes"], p["shown_name"], p["helpful"], p["created_at"].replace(" ", "T") + "Z"))
        for r in p["rounds"]:
            db.execute("INSERT INTO post_round VALUES (?, ?, ?, ?, ?, ?)", (p["id"], r["pos"], r["stage"] if r["stage"] in stages else None, r["kind"] if r["kind"] in kinds else None, r["minutes"], r["notes"]))
        for q in p["questions"]:
            question = former.get(q["question_id"], q["question_id"]) if q["question_id"] else None
            if q["question_id"] and question not in rid:
                stats["post questions left out: an id is not in the catalog"] += 1
                continue
            db.execute("INSERT INTO post_question VALUES (?, ?, ?, ?, ?, ?)", (p["id"], q["pos"], q["seq"], rid.get(question), q["title"] if not question else None, q["variant"]))
    stats["posts"] = len(posts)


def ladder_rows(db, root, cid, taxonomy, stats):
    """The company ladders in catalog/ladders/, one row for each rung. A company with no file uses the generic bands."""
    rows = []
    for path in sorted((Path(root) / "catalog/ladders").glob("*.yaml")):
        ladder = yaml.safe_load(path.read_text())
        if ladder["company"] not in cid:
            continue
        for family, rungs in ladder["families"].items():
            rows += [(cid[ladder["company"]], family, band, rung["label"], "\n".join(rung.get("aliases") or [])) for band, rung in rungs.items()]
    db.executemany("INSERT INTO ladder VALUES (?, ?, ?, ?, ?)", sorted(rows))
    stats["ladder rungs"] = len(rows)


def weekly_rows(db, evidence, root, taxonomy, companies, cid, rid, now_month, today, previous, stats, company_former=None):
    """Loop pages and lists (loops.py, lists.py). A week's run computes them against last week's; an hourly or daily run carries last week's over."""
    import facts as facts_module, lists, loops
    tiers = yaml.safe_load((Path(root) / "catalog/round-words.yaml").read_text())["tiers"]
    facts = facts_module.Facts(evidence, set(rid), set(cid), {w["id"] for w in taxonomy["role_families"]}, {w["id"] for w in taxonomy["level_bands"]}, {w["id"] for w in taxonomy["stages"]},
                               dict(db.execute("SELECT old_id, qid FROM question_former")), company_former)
    ids = {c["id"]: (cid[c["id"]], c["name"]) for c in companies}
    pages = loops.build(db, facts, root, taxonomy, tiers, ids, rid, now_month, today, previous.get("loops"), carry=previous.get("carry"))
    made = lists.build(db, facts, root, taxonomy, pages, ids, now_month, today, previous.get("lists"), carry=previous.get("carry"))
    stats["loop pages"], stats["lists"] = len(pages), len(made)


def feed_rows(db, path, rid, cid, taxonomy, stats, root=None):
    """The live feed file's posts. A post states its role and level in words; the same rules as the share form (jobs/verify/levels.py) give the
    family and band, or nothing, so the feed can be filtered by level and a post is never given a level by guess. The older round words
    (coding, phone, online-assessment...) become the taxonomy's stage and kind, through older_words in round-words.yaml; a word that is no kind
    is left empty."""
    import importlib.util
    spec = importlib.util.spec_from_file_location("levels", Path(root or ROOT) / "jobs/verify/levels.py")
    levels = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(levels)
    rules = levels.Rules(Path(root or ROOT) / "catalog")
    words = yaml.safe_load((Path(root or ROOT) / "catalog/round-words.yaml").read_text())["older_words"]
    stage_of_word = {word: stage for stage, word in words["stages"].items()}
    kind_of_word = {}
    for kind, word in words["kinds"].items():
        if word != "other":
            kind_of_word.setdefault(word, kind)       # coding -> dsa, behavioral -> behavioural; 'other' names several kinds, so it names none
    kinds = {w["id"] for w in taxonomy["round_kinds"]}
    stages = {w["id"] for w in taxonomy["stages"]}
    posts = json.loads(Path(path).read_text())["experiences"]
    for p in sorted(posts, key=lambda p: p["id"]):
        company = p["company"] if p["company"] in cid else None
        family = rules.family(p.get("role")) if p.get("role") else None
        band, _ = rules.band(p.get("level"), p.get("role"), company, family) if (p.get("level") or p.get("role")) else (None, None)
        db.execute("INSERT INTO post VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                   (p["id"], cid.get(p["company"]), family, band, p.get("role"), p.get("level"), p.get("location"), p.get("date"), p.get("outcome"), p.get("notes"), p.get("name"),
                    p.get("helpful") or 0, p["postedAt"]))
        for r in p.get("rounds") or []:
            word = r.get("kind")
            stage = stage_of_word.get(word, "loop" if word else None)
            kind = word if word in kinds else kind_of_word.get(word)
            db.execute("INSERT INTO post_round VALUES (?, ?, ?, ?, ?, ?)", (p["id"], r["position"], stage if stage in stages else None, kind if kind in kinds else None, r.get("minutes"), r.get("notes")))
            for seq, q in enumerate(r.get("questions") or []):
                db.execute("INSERT INTO post_question VALUES (?, ?, ?, ?, ?, ?)", (p["id"], r["position"], seq, rid.get(q.get("id")), q.get("title"), q.get("variant")))
    stats["posts"] = len(posts)
