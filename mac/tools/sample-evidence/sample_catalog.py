"""Fills a scratch data root's catalog.db with made-up reports, for looking at the screens before real evidence is in it.
Every number this writes is invented for the picture: counts, shares, rounds and themes match no real measurement.
Never point it at your real data folder: it refuses ~/Library/Application Support/OpenGrind.

    open -W mac/build/OpenGrind.app --args --data-root=/tmp/og-sample --shell-tour --snapshots=/tmp/shots   # once, to make catalog.db
    python3 mac/tools/sample-evidence/sample_catalog.py /tmp/og-sample
    open mac/build/OpenGrind.app --args --data-root=/tmp/og-sample

It writes q_stats, qc, sighting and c_stats for a share of the questions and a few dozen companies, a few lists and Loop pages
(one counted, one contributed and one widened for Amazon, an early one for Google), ten feed posts over the last two months
(sample tips, a sample name or none, a few new questions with "Sample" in their titles), and marks some questions solved or tried in
user.db. Questions and companies are the catalog's own; every count, month, tag and status is random but
seeded, so screenshots repeat. A sync that brings a new evidence shard replaces these rows.
"""
import hashlib, random, sqlite3, sys
from datetime import date
from pathlib import Path

root = Path(sys.argv[1]).expanduser().resolve()
if "Application Support" in str(root):
    sys.exit("refusing: that is a real data folder")
catalog, user = root / "catalog.db", root / "user.db"
if not catalog.exists():
    sys.exit(f"no catalog.db in {root}: launch the app once with --data-root={root}")


def refuse_real(db_path, tables, why):
    """A data root anyone has used, or a catalog with real evidence, is never written to."""
    con = sqlite3.connect(f"file:{db_path}?mode=ro", uri=True)
    have = {name for (name,) in con.execute("SELECT name FROM sqlite_master WHERE type = 'table'")}
    for table in tables:
        if table in have and con.execute(f"SELECT count(*) FROM {table}").fetchone()[0]:
            sys.exit(f"refusing: {db_path.name} has rows in {table} ({why})")
    con.close()


if user.exists():
    refuse_real(user, ["mark", "attempt", "my_list", "my_post", "follow", "goal", "my_tap", "my_flag"], "someone's own progress")
con = sqlite3.connect(f"file:{catalog}?mode=ro", uri=True)
sampled = con.execute("SELECT 1 FROM sqlite_master WHERE name = 'sample_evidence'").fetchone()
con.close()
if not sampled:
    refuse_real(catalog, ["q_stats", "qc", "sighting", "post"], "real evidence")

rnd = random.Random(7)
today = date.today()
COMPANIES = ["amazon", "google", "meta", "microsoft", "apple", "bloomberg", "uber", "adobe", "goldman-sachs", "flipkart", "oracle",
             "salesforce", "linkedin", "netflix", "airbnb", "stripe", "atlassian", "walmart", "nvidia", "tiktok", "paypal", "intuit",
             "visa", "cisco", "snowflake", "databricks", "doordash", "spotify", "zomato", "swiggy"]


def month(back):
    y, m = today.year, today.month - back
    while m <= 0:
        y, m = y - 1, m + 12
    return f"{y}-{m:02d}"


db = sqlite3.connect(catalog)
cid = {i: c for i, c in db.execute(f"SELECT id, cid FROM company WHERE id IN ({','.join('?' * len(COMPANIES))})", COMPANIES)}
names = {c: n for c, n in db.execute("SELECT cid, name FROM company")}
weights = [1 / (k + 1) for k in range(len(cid))]
companies = list(cid.values())
questions = [r for (r,) in db.execute("SELECT rid FROM question ORDER BY id")]
db.executescript("DELETE FROM q_stats; DELETE FROM qc; DELETE FROM sighting; DELETE FROM c_stats;")
stages = ["oa", "phone", "loop", "loop", "loop"]
pairs, per_question, sightings = {}, {}, []
for rid in questions:
    if rnd.random() > 0.45:
        continue
    for _ in range(int(rnd.expovariate(1 / 6)) + 1):
        c = rnd.choices(companies, weights)[0]
        back = min(40, int(rnd.expovariate(1 / 8)))
        m = month(back)
        p = pairs.setdefault((c, rid), [0, 0, 0, None])
        p[0] += 1; p[1] += back < 6; p[2] += back < 12; p[3] = max(p[3] or "", m)
        q = per_question.setdefault(rid, {"n": 0, "n90": 0, "n6": 0, "n12": 0, "last": None, "months": {}, "cos": set()})
        q["n"] += 1; q["n90"] += back < 3; q["n6"] += back < 6; q["n12"] += back < 12; q["last"] = max(q["last"] or "", m)
        q["months"][m] = q["months"].get(m, 0) + 1; q["cos"].add(c)
        sightings.append((rid, c, m, rnd.choice(stages), "swe", rnd.choice(["entry", "mid", "senior"]), None, None, None))
tags = {}
for (c, rid) in list(pairs)[: len(pairs) // 3]:
    tags[(c, rid)] = (rnd.choice(["30d", "3mo", "6mo", "older"]), rnd.choice(["high", "medium", "low", None]))
rows = []
for key in set(pairs) | set(tags):
    n_all, n6, n12, last = pairs.get(key, [0, 0, 0, None])
    tag = tags.get(key)
    score = n6 * 4 + n_all + (2 if tag else 0) + rnd.random()
    rows.append((key[0], key[1], n_all, n6, n12, last, 1 if tag else 0, tag[0] if tag else None, tag[1] if tag else None, round(score, 3)))
db.executemany("INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, tag, tag_window, tag_band, score) VALUES (?,?,?,?,?,?,?,?,?,?)", rows)
db.executemany("INSERT INTO sighting VALUES (?,?,?,?,?,?,?,?,?)", sightings)
by_question = {}
for r in rows:
    by_question.setdefault(r[1], []).append((r[9], r[6], names[r[0]]))
for rid, entries in by_question.items():
    entries.sort(key=lambda e: (-e[0], e[2]))
    q = per_question.get(rid) or {"n": 0, "n90": 0, "n6": 0, "n12": 0, "last": None, "months": {}, "cos": set()}
    db.execute("INSERT INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, companies, tagged, last_on, score, months, top_companies) VALUES (?,?,?,?,?,?,?,?,?,?,?)",
               (rid, q["n"], q["n90"], q["n6"], q["n12"], len(q["cos"]), sum(e[1] for e in entries), q["last"], entries[0][0],
                ",".join(f"{m}:{n}" for m, n in sorted(q["months"].items())), ", ".join(e[2] for e in entries[:3])))
for c in companies:
    n = sum(1 for s in sightings if s[1] == c)
    qs = sum(1 for k in set(pairs) | set(tags) if k[0] == c)
    last = max((p[3] for k, p in pairs.items() if k[0] == c and p[3]), default=None)
    db.execute("INSERT INTO c_stats (cid, tier, reports, questions, times, last_on) VALUES (?,?,?,?,?,?)", (c, 1 if n >= 50 else 2 if n >= 5 else 3, n, qs, n, last))
# Lists and Loop pages, the shapes the Publisher writes, on the made-up counts above.
db.executescript("DELETE FROM list; DELETE FROM list_group; DELETE FROM list_item; DELETE FROM list_change; DELETE FROM loop; "
                 "DELETE FROM loop_stage; DELETE FROM loop_round; DELETE FROM loop_question; DELETE FROM loop_theme;")
built = today.isoformat()
by_cat = {}
for rid, cat in db.execute("SELECT q.rid, q.category_id FROM question q JOIN q_stats s ON s.rid = q.rid ORDER BY s.score DESC"):
    by_cat.setdefault(cat, []).append(rid)
for cat in ("behavioural", "build"):
    by_cat.setdefault(cat, [r for (r,) in db.execute("SELECT rid FROM question WHERE category_id = ? ORDER BY id", (cat,))])


def add_list(lid, list_id, name, kind, description, groups, cid=None, family=None, band=None, category=None):
    """groups: [(name or None, [rid, ...])]; the last third of each group is Stretch."""
    rows = sum(len(r) for _, r in groups)
    db.execute("INSERT INTO list VALUES (?,?,?,?,?,?,?,?,?,?,?)", (lid, list_id, name, description, kind, cid, family, band, category, rows, built))
    pos = 0
    for g, (gname, rids) in enumerate(groups):
        gid = None
        if gname:
            gid = lid * 100 + g
            db.execute("INSERT INTO list_group VALUES (?,?,?,?,?)", (gid, lid, None, g, gname))
        for k, rid in enumerate(rids):
            db.execute("INSERT INTO list_item (lid, pos, rid, gid, tier) VALUES (?,?,?,?,?)", (lid, pos, rid, gid, 2 if k >= len(rids) * 2 // 3 else 1))
            pos += 1


amazon, google = cid.get("amazon"), cid.get("google")
add_list(1, "blind-75", "Blind 75", "path", "The questions most worth knowing, in order.", [(None, by_cat["dsa"][:75])])
add_list(2, "dsa-essential-150", "DSA Essential 150", "path", "A longer path through DSA.", [(None, by_cat["dsa"][75:225])])
add_list(3, "sql-essential-50", "SQL Essential 50", "category", "The SQL questions worth doing first.", [(None, by_cat.get("sql", [])[:30])], category="sql")
if amazon:
    amazon_q = [r for (r,) in db.execute("SELECT qc.rid FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = ? AND q.category_id = 'dsa' ORDER BY qc.score DESC LIMIT 50", (amazon,))]
    add_list(4, "company-amazon", "Amazon", "company", "Most reported and tagged at this company.", [(None, amazon_q)], cid=amazon)
    plan = [("DSA", amazon_q[:14]), ("System Design", by_cat.get("system-design", [])[:6]), ("Build", by_cat["build"][:5]), ("Behavioural", by_cat["behavioural"][:6])]
    add_list(5, "amazon--swe--mid", "Amazon SDE II plan", "loop-plan", "One plan for the whole loop, across categories.", plan, cid=amazon, family="swe", band="mid")
    for rid in amazon_q[:3]:
        db.execute("INSERT INTO list_change VALUES (?,?,?,?)", (4, rid, "add", built))
    db.execute("INSERT INTO list_change VALUES (?,?,?,?)", (4, by_cat["dsa"][300], "drop", built))


def add_loop(loop_id, c, family, band, basis, label, stages, n=None, recent=None, early=False, rounds=None, scope="level", n_level=None, themes=()):
    counted = basis == "reports"
    db.execute("INSERT INTO loop VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)", (loop_id, c, family, band, basis, label, n if counted else None,
               recent if counted else None, (1 if early else 2) if counted else None, rounds if counted else None, scope, built, n_level if counted else None))
    for pos, (stage, seen, minutes, round_rows) in enumerate(stages):
        db.execute("INSERT INTO loop_stage VALUES (?,?,?,?,?)", (loop_id, pos, stage, seen if counted else None, minutes))
        for rpos, (kind, per, rmin, named, qs) in enumerate(round_rows):
            names = [{"id": i, "n": k} if counted else {"id": i} for i, k in named]
            db.execute("INSERT INTO loop_round VALUES (?,?,?,?,?,?,?,?)", (loop_id, stage, rpos, kind, per if counted else None, rmin, "[]", __import__("json").dumps(names)))
            for k, rid in enumerate(qs):
                db.execute("INSERT OR IGNORE INTO loop_question VALUES (?,?,?,?,?)", (loop_id, stage, kind, rid, (len(qs) - k) * 2 if counted else None))
    for theme, n_theme in themes:
        db.execute("INSERT INTO loop_theme VALUES (?,?,?)", (loop_id, theme, n_theme))


if amazon:
    sd, bld, beh = by_cat.get("system-design", []), by_cat["build"], by_cat["behavioural"]
    add_loop(1, amazon, "swe", "mid", "reports", "SDE II", [
        ("oa", 0.55, 90, [("dsa", 1.0, 90, [], amazon_q[:4])]),
        ("phone", 0.35, 60, [("dsa", 1.0, 60, [], amazon_q[4:7])]),
        ("loop", 0.8, None, [("dsa", 1.4, 60, [], amazon_q[7:12]), ("system-design", 0.8, 60, [("bar-raiser", 7)], sd[:4]),
                              ("lld", 0.5, 60, [], bld[:3]), ("behavioural", 1.1, 45, [("bar-raiser", 11), ("hiring-manager", 5)], beh[:3])]),
    ], n=120, recent=70, rounds=4.5, themes=[("ownership", 30), ("conflict", 17), ("deadline", 12), ("failure", 8)])
    add_loop(2, amazon, "swe", "senior", "contributed", "SDE III", [
        ("phone", None, 60, [("dsa", None, 60, [], amazon_q[12:14])]),
        ("loop", None, None, [("system-design", None, 60, [("bar-raiser", None)], sd[4:7]), ("dsa", None, 60, [], amazon_q[14:16]), ("behavioural", None, 45, [], beh[3:5])]),
    ], scope="level")
    add_loop(3, amazon, "swe", None, "reports", "Software engineer", [
        ("oa", 0.5, 90, [("dsa", 1.0, 90, [], amazon_q[:3])]),
        ("loop", 0.75, None, [("dsa", 1.5, 60, [], amazon_q[3:8]), ("system-design", 0.6, 60, [], sd[:3]), ("behavioural", 1.0, 45, [], beh[:2])]),
    ], n=300, recent=200, rounds=4.0, scope="family", n_level=4)
if google:
    google_q = [r for (r,) in db.execute("SELECT qc.rid FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = ? AND q.category_id = 'dsa' ORDER BY qc.score DESC LIMIT 20", (google,))]
    add_loop(4, google, "swe", "mid", "reports", "Software Engineer III", [
        ("phone", 0.6, 45, [("dsa", 1.0, 45, [], google_q[:3])]),
        ("loop", 0.8, None, [("dsa", 2.5, 45, [], google_q[3:9]), ("system-design", 0.3, 45, [], by_cat.get("system-design", [])[8:10]),
                              ("behavioural", 1.0, 45, [("team-match", 3)], by_cat["behavioural"][6:8])]),
        ("team-match", 0.3, 30, []),
    ], n=15, recent=10, early=True, rounds=5.0)

# Feed posts, shaped like the API's: the catalog's own questions, a few new ones by title, every name a sample one or none.
db.executescript("DELETE FROM post; DELETE FROM post_round; DELETE FROM post_question;")
dsa, sd, beh = by_cat["dsa"], by_cat.get("system-design", []), by_cat["behavioural"]
TIPS = ["Sample tip: they wanted the trade-offs said out loud before any code.", "Sample tip: the follow-up was the real question, leave time for it.",
        None, "Sample tip: practise sketching the data model first.", None, "Sample tip: every behavioural answer needed a number in it."]
OUTCOMES = ["offer", "rejected", "waiting", None]
SHAPES = [[("phone", "dsa", 2)], [("phone", "dsa", 1), ("loop", "dsa", 2), ("loop", "system-design", 1), ("loop", "behavioural", 1)],
          [("oa", "dsa", 2), ("loop", "dsa", 1), ("loop", "behavioural", 1)], [("loop", "system-design", 1), ("loop", "behavioural", 2)],
          [("phone", "dsa", 1), ("loop", "dsa", 2)]]
NEW_TITLES = ["Sample new question: rotate a ring buffer in place", "Sample new question: rate-limit a shared printer queue"]
pools = {"dsa": iter(dsa[:200]), "system-design": iter(sd[:40]), "behavioural": iter(beh[:40])}
levels = {"google": ("L4", "mid"), "amazon": ("SDE II", "mid"), "meta": ("E5", "senior"), "microsoft": ("SDE", "entry"), "uber": ("L4", "mid"), "stripe": ("L2", "mid")}
for pid, (days, company) in enumerate([(1, "google"), (2, "amazon"), (3, "meta"), (5, "google"), (8, "microsoft"), (10, "amazon"),
                                       (13, "uber"), (24, "stripe"), (40, "google"), (55, "meta")], start=1):
    c = cid.get(company)
    if c is None:
        continue
    level, band = levels[company]
    posted = date.fromordinal(today.toordinal() - days)
    on = date.fromordinal(posted.toordinal() - rnd.randint(2, 20))
    db.execute("INSERT INTO post VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)",
               (pid, c, "swe", band, "Software Engineer", level, None, on.isoformat()[:7], rnd.choice(OUTCOMES), TIPS[pid % len(TIPS)],
                "sample-user" if pid % 4 == 0 else None, rnd.choice([0, 0, 2, 5, 11]), posted.isoformat() + "T09:00:00Z"))
    for pos, (stage, kind, n) in enumerate(SHAPES[pid % len(SHAPES)]):
        db.execute("INSERT INTO post_round VALUES (?,?,?,?,?,?)", (pid, pos, stage, kind, None, None))
        for seq in range(n):
            rid = next(pools[kind], None)
            if pid % 3 == 0 and pos == 0 and seq == n - 1:
                db.execute("INSERT INTO post_question VALUES (?,?,?,?,?,?)", (pid, pos, seq, None, NEW_TITLES[pid % 2], None))
            elif rid is not None:
                db.execute("INSERT INTO post_question VALUES (?,?,?,?,?,?)", (pid, pos, seq, rid, None, None))

db.execute("CREATE TABLE IF NOT EXISTS sample_evidence (made TEXT NOT NULL)")  # marks this file as made up, so a rerun may write it again
db.execute("INSERT INTO sample_evidence VALUES (?)", (today.isoformat(),))
db.commit()

if user.exists():
    u = sqlite3.connect(user)
    ids = [i for (i,) in db.execute("SELECT id FROM question ORDER BY id")]
    picked = rnd.sample(ids, 160)
    u.executemany("INSERT OR REPLACE INTO question_status (question_id, status, last_solved) VALUES (?, ?, NULL)",
                  [(i, rnd.choice([1, 3, 3, 2])) for i in picked])
    u.commit()
print(f"sample evidence: {len(per_question)} questions, {len(rows)} pairs, {len(sightings)} sightings, {len(tags)} tags -> {catalog}")
