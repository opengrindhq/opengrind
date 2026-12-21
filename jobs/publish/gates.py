"""The gates a run passes before anything goes live. Each raises Stop with a sentence that says what to look at.

1 validate   the file is the shape of catalog.sql, every id resolves (jobs/verify/formats.py --db), counts did not fall,
             tag rows did not drop, no category lost its questions, sizes are in range
2 leak scan  no link or site name where only words belong, and in a post's own words; evidence cells name only companies and words
3 diff       (publish.py) no shard changed: stop here, nothing to publish
4 canary     a client applies the shards to an empty database and gets the published file back: every table by a hash of its rows,
             every question page by a hash of its bytes, and 50 questions opened
then lease, upload, flip and smoke test (publish.py).

Question pages are not leak-scanned. They are catalog content, checked by the catalog's own rules, and at least one holds a made-up
address as a puzzle's data, so a scan would stop every publish. The judges that run code on a client's copy wait for a later phase.
"""
import hashlib, json, os, re, sqlite3, subprocess, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DROP_LIMIT = 0.10          # no table may lose more than a tenth of its rows
SMALL = 20                 # a table with fewer rows loses at most SMALL_LOSS rows
SMALL_LOSS = 2
MAX_FILE = 26214400        # 25 MiB, the hosting limit for one file
MAX_FILES = 20000          # the hosting limit for files in one version
OPENED = 50                # questions the canary opens
LOCAL = {"shard_state", "question_fts", "company_fts"}
LINK = re.compile(r"https?://|www\.", re.I)
MONTHS = re.compile(r"(\d{4}-\d{2}:\d+(,\d{4}-\d{2}:\d+)*)?")
SITE = re.compile(r"\b[a-z0-9-]{2,}\.(com|net|org|io|dev|ai|co|app|xyz|me|info|edu|gov)\b", re.I)
# Where only words belong: a link or a site name there is a leak.
WORDS_ONLY = ("category", "track", "topic", "question", "question_topic", "question_former", "role_family", "level_band", "ladder", "stage", "round_kind", "named_round", "theme",
              "q_stats", "qc", "qc_level", "sighting", "c_stats", "list", "list_group", "list_item", "list_change", "loop", "loop_stage", "loop_round", "loop_question", "loop_theme")
# A company may be named like a site, so only a link is a leak. A post is someone's own words: a link or a site name in it stops the run for a person to look.
LINKS_ONLY = ("company",)
NOT_TEXT_SCANNED = ("question_page",)   # a page is catalog content with its own checks (see the module's note)
POSTS = ("post", "post_round", "post_question")
EVIDENCE_TABLES = ("q_stats", "qc", "qc_level", "sighting", "c_stats")


SECRETS = ("OPENGRIND_EVIDENCE_KEY", "OPENGRIND_SIGNING_KEY", "OPENGRIND_CF_TOKEN")


def child_env():
    """The environment for a program the Publisher starts: without the keys, which only the steps that use them hold."""
    return {k: v for k, v in os.environ.items() if k not in SECRETS}


class Stop(Exception):
    pass


def counts(db):
    tables = [r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' AND name NOT LIKE '%fts%'") if r[0] not in LOCAL]
    return {t: db.execute(f"SELECT count(*) FROM {t}").fetchone()[0] for t in sorted(tables)}


# What people remove or get banned for makes these shrink without anything being wrong, so they are not held to the drop limit: a post leaves with
# its rounds and questions, and a sighting behind a post with it. Sightings with no post are counted on their own. gates.community checks the rest.
# list_change holds only the week's moves, so it is 674 rows one week and none the next, by design.
STATUS_DRIVEN = ("post", "post_round", "post_question", "sighting", "list_change")


def guarded_counts(db):
    out = {t: n for t, n in counts(db).items() if t not in STATUS_DRIVEN}
    out["sighting (no post)"] = db.execute("SELECT count(*) FROM sighting WHERE post_id IS NULL").fetchone()[0]
    return out


def tag_pairs(db):
    return {(c, r) for c, r in db.execute("SELECT cid, rid FROM qc WHERE tag = 1")}


def lost_tags(new, live):
    """The tag rows live has and new does not. A tag on a question that was merged into another (its id is now one of the
    kept question's formerIds) has not disappeared when the kept question carries it: it moved with the question."""
    lost = tag_pairs(live) - tag_pairs(new)
    if not lost:
        return lost
    old_ids = dict(live.execute("SELECT rid, id FROM question"))
    rid_of = {q: r for r, q in new.execute("SELECT rid, id FROM question")}
    kept = dict(new.execute("SELECT old_id, qid FROM question_former"))
    now = tag_pairs(new)
    return {(c, r) for c, r in lost if (c, rid_of.get(kept.get(old_ids.get(r)))) not in now}


def validate(new, live, accept=()):
    """new, live: sqlite connections to the published file and to the live state (None on a first publish).
    Returns what `accept` let through, as sentences, so the run can record it."""
    run = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--db", new.execute("PRAGMA database_list").fetchone()[2]], capture_output=True, text=True, env=child_env())
    if run.returncode:
        raise Stop("published.db fails the format check:\n  " + "\n  ".join(run.stdout.strip().splitlines()[1:6]))
    if new.execute("SELECT count(*) FROM question").fetchone()[0] == 0:
        raise Stop("the catalog has no questions")
    let_through = []
    if live is None:
        return let_through
    before, after = guarded_counts(live), guarded_counts(new)
    lost = lost_tags(new, live)
    if lost:
        message = f"{len(lost)} tag rows would disappear (qc tags {len(tag_pairs(live))} to {len(tag_pairs(new))}): a tag is never removed"
        if "tags" not in accept:
            raise Stop(message + ". If its question really left the catalog, run once with --accept tags")
        let_through.append(message)
    for table, n in before.items():
        now = after.get(table, 0)
        if n >= SMALL and now < n * (1 - DROP_LIMIT):
            message = f"{table} rows down {round(100 * (1 - now / n))}% ({n} to {now}): past the {round(100 * DROP_LIMIT)}% limit"
        elif n < SMALL and now < n - SMALL_LOSS:
            message = f"{table} rows down from {n} to {now}: a small table may lose {SMALL_LOSS}"
        else:
            continue
        if "counts" not in accept:
            raise Stop(message + ". If it is real, run once with --accept counts")
        let_through.append(message)
    gone = [c for (c,) in live.execute("SELECT id FROM category WHERE n > 0") if new.execute("SELECT n FROM category WHERE id = ?", (c,)).fetchone() in (None, (0,))]
    if gone:
        raise Stop(f"categories with no questions now: {gone}")
    return let_through


def leak_scan(new):
    # A company's own name may look like a site (Media.net), and a list or a Loop page is named for its company, so a name from the directory is taken out first.
    sitey = sorted({n for (name,) in new.execute("SELECT name FROM company") for n in (name, name.replace(", ", " ")) if SITE.search(n)}, key=len, reverse=True)

    def scan(table, pattern, what, skip=()):
        for column in [r[1] for r in new.execute(f"PRAGMA table_info({table})") if r[2].upper() == "TEXT" and r[1] not in skip]:
            for (value,) in new.execute(f"SELECT DISTINCT {column} FROM {table} WHERE {column} IS NOT NULL AND typeof({column}) = 'text'"):
                for name in sitey:
                    value = value.replace(name, "")
                if pattern.search(value):
                    raise Stop(f"{table}.{column} holds {what}: {value[:60]!r}")
    for table in WORDS_ONLY:
        # q_stats.top_companies is company names, and a company may be named like a site: only a link is a leak there (the check below knows every name).
        scan(table, re.compile(LINK.pattern + "|" + SITE.pattern, re.I), "a link or a site name", skip=("top_companies",) if table == "q_stats" else ())
    scan("q_stats", LINK, "a link")
    for table in LINKS_ONLY:
        scan(table, LINK, "a link")
    for table in POSTS:
        scan(table, re.compile(LINK.pattern + "|" + SITE.pattern, re.I), "a link or a site name in a post")
    # Evidence cells are words and numbers. Nothing in them is longer than a word list allows, and the only names are companies.
    MONTHS = re.compile(r"^[0-9]{4}-[0-9]{2}:[0-9]+(,[0-9]{4}-[0-9]{2}:[0-9]+)*$")
    for (value,) in new.execute("SELECT DISTINCT months FROM q_stats WHERE months <> ''"):   # a question asked for years has a long list of months, and nothing else
        if not MONTHS.match(value):
            raise Stop(f"q_stats.months holds more than months and counts: {value[:60]!r}")
    for table in EVIDENCE_TABLES:
        for column in [r[1] for r in new.execute(f"PRAGMA table_info({table})") if r[2].upper() == "TEXT" and (table, r[1]) != ("q_stats", "months")]:
            n = new.execute(f"SELECT count(*) FROM {table} WHERE length({column}) > 200").fetchone()[0]
            if n:
                raise Stop(f"{table}.{column}: {n} cells are longer than a word list allows")
    names = {n.replace(", ", " ") for (n,) in new.execute("SELECT name FROM company")}
    for (listed,) in new.execute("SELECT DISTINCT top_companies FROM q_stats WHERE top_companies <> ''"):
        for name in listed.split(", "):
            if name not in names:
                raise Stop(f"q_stats.top_companies names {name!r}, which is not a company")
    _contact_scan(new)


CONTACT = re.compile(r"[\w.+-]+@[\w-]+\.[a-z]{2,}|\+\d{1,3}[\s-]?\d[\d\s-]{7,}\d|\b\d{3}[\s.-]\d{3}[\s.-]\d{4}\b")
PEOPLE_WORDS = {"user", "github", "email", "token", "session", "salt", "ip", "client", "secret", "banned"}   # a part of a column name, split on _


def community(new, mirror):
    """The community's rows reach the shards as posts and counts, and as nothing about a person.
    No column names an account; a post or a sighting behind a post is a live post of an account that isn't banned; no post carries contact details."""
    for table in counts(new):
        for column in [r[1] for r in new.execute(f"PRAGMA table_info({table})")]:
            if PEOPLE_WORDS & set(column.split("_")):
                raise Stop(f"{table}.{column} looks like it names a person")
    m = sqlite3.connect(f"file:{mirror}?mode=ro", uri=True)
    allowed = {r[0] for r in m.execute("SELECT p.id FROM posts p JOIN users u ON u.id = p.user_id WHERE p.status = 'live' AND u.banned = 0")}
    m.close()
    shown = {r[0] for r in new.execute("SELECT post_id FROM post")} | {r[0] for r in new.execute("SELECT DISTINCT post_id FROM sighting WHERE post_id IS NOT NULL")}
    if shown - allowed:
        raise Stop(f"posts {sorted(shown - allowed)[:5]} are published but are not live posts of an account in good standing")
    _contact_scan(new)
    _same_as_the_mirror(new, mirror)


def _same_as_the_mirror(new, mirror):
    """The drop limit leaves posts alone, so this is what stops a truncated mirror or a bad read: the posts, rounds and questions of the feed and the sightings
    behind posts must be exactly what the mirror's live posts of accounts in good standing say they are, worked out here on its own."""
    import community as people
    held = []
    known = {r[0] for r in new.execute("SELECT id FROM question")}
    former = dict(new.execute("SELECT old_id, qid FROM question_former"))
    companies = {r[0] for r in new.execute("SELECT id FROM company")}
    import model
    company_former = dict(model.company_former_rows(ROOT))
    posts = [p for p in people.live_posts(mirror, held, company_former) if p["company_id"] in companies and re.fullmatch(r"\d{4}-\d{2}(-\d{2})?", p["interviewed_on"])]
    feed = sorted(posts, key=lambda p: (p["created_at"], p["id"]), reverse=True)[:people.FEED]
    want = {
        "post": len(feed),
        "post_round": sum(len(p["rounds"]) for p in feed),
        "post_question": sum(1 for p in feed for q in p["questions"] if not q["question_id"] or former.get(q["question_id"], q["question_id"]) in known),
        "sightings behind posts": sum(len({(q["pos"], former.get(q["question_id"], q["question_id"])) for q in p["questions"]
                                           if q["question_id"] and former.get(q["question_id"], q["question_id"]) in known}) for p in posts),
    }
    have = {
        "post": new.execute("SELECT count(*) FROM post").fetchone()[0],
        "post_round": new.execute("SELECT count(*) FROM post_round").fetchone()[0],
        "post_question": new.execute("SELECT count(*) FROM post_question").fetchone()[0],
        "sightings behind posts": new.execute("SELECT count(*) FROM sighting WHERE post_id IS NOT NULL").fetchone()[0],
    }
    for name in want:
        if want[name] != have[name]:
            raise Stop(f"{name}: {have[name]} are published but the community database says {want[name]}. A read that was cut short, or a build that dropped rows, must not go live")


def _contact_scan(new):
    """No email address or phone number in anything a person wrote: a post's cells, and the variant and place of a sighting behind a post."""
    for table, only in [(t, None) for t in POSTS] + [("sighting", ("variant", "location"))]:
        for column in [r[1] for r in new.execute(f"PRAGMA table_info({table})") if r[2].upper() == "TEXT" and (only is None or r[1] in only)]:
            for (value,) in new.execute(f"SELECT DISTINCT {column} FROM {table} WHERE {column} IS NOT NULL AND typeof({column}) = 'text'"):
                if CONTACT.search(value):
                    raise Stop(f"{table}.{column} holds an email address or a phone number: {value[:40]!r}")


def sizes(files, count):
    """files: {path: byte size} for the version that would go live."""
    if count > MAX_FILES:
        raise Stop(f"{count} files in one version; the limit is {MAX_FILES}")
    for path, size in files.items():
        if not 1 <= size <= MAX_FILE:
            raise Stop(f"{path} is {size} bytes; one file may be 1 to {MAX_FILE}")


def table_hashes(db):
    """A hash of every table's rows, in a fixed order, so two files hold the same values or they don't."""
    out = {}
    for table in counts(db):
        width = len(db.execute(f"PRAGMA table_info({table})").fetchall())
        digest = hashlib.sha256()
        for row in db.execute(f"SELECT * FROM {table} ORDER BY {', '.join(str(i + 1) for i in range(width))}"):
            digest.update(repr(row).encode())
        out[table] = digest.hexdigest()
    return out


def canary(published, rebuilt):
    """The client's copy, built from the shards, must hold exactly the published values, and its pages must open."""
    a, b = sqlite3.connect(f"file:{published}?mode=ro", uri=True), sqlite3.connect(f"file:{rebuilt}?mode=ro", uri=True)
    want, got = table_hashes(a), table_hashes(b)
    for table in want:
        if want[table] != got.get(table):
            raise Stop(f"a client built from these shards gets different rows in {table} ({counts(b).get(table)} against {counts(a)[table]})")
    # The queries a screen runs.
    for sql in ("SELECT count(*) FROM question q JOIN q_stats s USING (rid)", "SELECT rowid FROM question_fts WHERE question_fts MATCH 'array' LIMIT 1",
                "SELECT count(*) FROM qc JOIN company c USING (cid) JOIN question q USING (rid) WHERE qc.tag = 1"):
        try:
            b.execute(sql).fetchall()
        except sqlite3.DatabaseError as e:
            raise Stop(f"a page query fails on a client's copy: {e}") from None
    # Open questions, as a person would: the same 50 every time, chosen by a hash of the id.
    import jsonschema
    schema = json.loads((ROOT / "formats/page.schema.json").read_text())
    chosen = sorted(b.execute("SELECT rid, id FROM question"), key=lambda r: hashlib.sha256(r[1].encode()).hexdigest())[:OPENED]
    for rid, text_id in chosen:
        row = b.execute("SELECT page FROM question_page WHERE rid = ?", (rid,)).fetchone()
        try:
            tree = json.loads(row[0])
            jsonschema.validate(tree, schema)
        except (TypeError, ValueError, jsonschema.ValidationError) as e:
            raise Stop(f"question {text_id} doesn't open on a client's copy: {str(e)[:120]}") from None
        if tree["id"] != text_id:
            raise Stop(f"the page at question {text_id} is for {tree['id']}")
