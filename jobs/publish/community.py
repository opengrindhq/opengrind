"""The community database, read into a mirror the Publisher keeps in its work folder (formats/publisher.json, community).

The Worker in server/ writes posts, rounds, questions, taps and votes, and sets updated_at on everything it changes: a removal or a ban is
a status, never a delete. This reads only the rows changed since the last run, so D1's free read allowance (5,000,000 a day) is spent in
proportion to what people did, not to how much there is. The mirror is only a cache: delete it and the next run reads everything once and
gets the same rows. A run that fails part way changes nothing in the mirror. The Publisher never writes to the database.

The mirror holds what the shards can show and no more: no GitHub hash, no flag, no note on a question and no request text beyond a title.
"""
import json, re, sqlite3
from collections import defaultdict
from pathlib import Path

import gates

PAGE = 500            # rows a query asks for; a D1 answer has a size limit, and a page is cheap
OVERLAP_SECONDS = 300  # rows are stamped when their statement runs, not when it commits; read this far back to miss none
IDS = 50              # a D1 query takes 100 bound values
FEED = 300            # the newest live posts the feed shard holds (formats/catalog.sql)

MIRROR = """
CREATE TABLE users (id INTEGER PRIMARY KEY, banned INTEGER NOT NULL, updated_at TEXT NOT NULL) STRICT;
CREATE TABLE posts (id INTEGER PRIMARY KEY, user_id INTEGER NOT NULL, company_id TEXT NOT NULL, family TEXT, band TEXT, role_text TEXT, level_text TEXT, location TEXT,
  interviewed_on TEXT NOT NULL, outcome TEXT, notes TEXT, shown_name TEXT, status TEXT NOT NULL, helpful INTEGER NOT NULL, created_at TEXT NOT NULL, updated_at TEXT NOT NULL) STRICT;
CREATE TABLE post_rounds (post_id INTEGER NOT NULL, pos INTEGER NOT NULL, stage TEXT NOT NULL, kind TEXT NOT NULL, minutes INTEGER, notes TEXT, PRIMARY KEY (post_id, pos)) STRICT, WITHOUT ROWID;
CREATE TABLE post_questions (post_id INTEGER NOT NULL, pos INTEGER NOT NULL, seq INTEGER NOT NULL, question_id TEXT, title TEXT, variant TEXT, PRIMARY KEY (post_id, pos, seq)) STRICT, WITHOUT ROWID;
CREATE TABLE taps (id INTEGER PRIMARY KEY, user_id INTEGER NOT NULL, month TEXT NOT NULL, question_id TEXT NOT NULL, company_id TEXT NOT NULL, stage TEXT, family TEXT, band TEXT,
  status TEXT NOT NULL, updated_at TEXT NOT NULL) STRICT;
CREATE TABLE meta (name TEXT PRIMARY KEY, value TEXT NOT NULL) STRICT, WITHOUT ROWID;
"""
TABLES = {  # name: (columns read, where the keyset goes)
    "users": "id, banned, updated_at",
    "posts": "id, user_id, company_id, family, band, role_text, level_text, location, interviewed_on, outcome, notes, shown_name, status, helpful, created_at, updated_at",
    "taps": "id, user_id, month, question_id, company_id, stage, family, band, status, updated_at",
}


class SqliteBackend:
    """A database file read directly: a local D1 under test, or a copy of one."""
    def __init__(self, path):
        self.db = sqlite3.connect(f"file:{path}?mode=ro", uri=True)

    def rows(self, sql, params=()):
        return [list(r) for r in self.db.execute(sql, tuple(params))]


class RemoteBackend:
    """D1 over Cloudflare's HTTP API (cloud.D1Backend)."""
    def __init__(self, d1):
        self.d1 = d1

    def rows(self, sql, params=()):
        return self.d1.run(sql, params)[0]


def _since(mirror, table):
    """Where the next read of `table` starts: its own newest row, less the overlap. Each table has its own, so a quiet one can't hold the others back."""
    row = mirror.execute("SELECT value FROM meta WHERE name = ?", ("watermark:" + table,)).fetchone()
    if not row:
        return ""
    from datetime import datetime, timedelta
    return (datetime.strptime(row[0], "%Y-%m-%d %H:%M:%S") - timedelta(seconds=OVERLAP_SECONDS)).strftime("%Y-%m-%d %H:%M:%S")


def _read(backend, table, since):
    """Every row of `table` changed at or after `since`, a page at a time, keyed by (updated_at, id) so a page never repeats or skips a row."""
    cols = TABLES[table]
    last = ("", 0)
    while True:
        page = backend.rows(f"SELECT {cols} FROM {table} WHERE updated_at >= ? AND (updated_at, id) > (?, ?) ORDER BY updated_at, id LIMIT {PAGE}", (since, *last))
        yield from page
        if len(page) < PAGE:
            return
        names = [c.strip() for c in cols.split(",")]
        last = (page[-1][names.index("updated_at")], page[-1][0])


def sync(backend, path):
    """Brings the mirror at `path` up to date. Returns {rows read, ...} for the log. All or nothing."""
    path = Path(path)
    fresh = not path.exists()
    mirror = sqlite3.connect(path)
    if fresh:
        mirror.executescript(MIRROR)
    stats = defaultdict(int)
    newest = {}   # table -> its newest updated_at read now
    mirror.execute("BEGIN")
    try:
        for row in _read(backend, "users", _since(mirror, "users")):
            mirror.execute("INSERT OR REPLACE INTO users VALUES (?, ?, ?)", row)
            newest["users"], stats["users"] = max(newest.get("users", ""), row[-1]), stats["users"] + 1
        new_posts = []
        for row in _read(backend, "posts", _since(mirror, "posts")):
            if not mirror.execute("SELECT 1 FROM posts WHERE id = ?", (row[0],)).fetchone():
                new_posts.append(row[0])
            mirror.execute(f"INSERT OR REPLACE INTO posts VALUES ({','.join('?' * len(row))})", row)
            newest["posts"], stats["posts"] = max(newest.get("posts", ""), row[-1]), stats["posts"] + 1
        for at in range(0, len(new_posts), IDS):   # a post's rounds and questions never change once it is stored: read them with the post
            ids = new_posts[at:at + IDS]
            marks = ",".join("?" * len(ids))
            for row in backend.rows(f"SELECT post_id, pos, stage, kind, minutes, notes FROM post_rounds WHERE post_id IN ({marks})", ids):
                mirror.execute("INSERT OR REPLACE INTO post_rounds VALUES (?, ?, ?, ?, ?, ?)", row)
                stats["rounds"] += 1
            for row in backend.rows(
                    f"SELECT q.post_id, q.pos, q.seq, q.question_id, r.title, q.variant FROM post_questions q LEFT JOIN question_requests r ON r.id = q.request_id WHERE q.post_id IN ({marks})", ids):
                mirror.execute("INSERT OR REPLACE INTO post_questions VALUES (?, ?, ?, ?, ?, ?)", row)
                stats["questions"] += 1
        for row in _read(backend, "taps", _since(mirror, "taps")):
            mirror.execute("INSERT OR REPLACE INTO taps VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", row)
            newest["taps"], stats["taps"] = max(newest.get("taps", ""), row[-1]), stats["taps"] + 1
        for table, stamp in newest.items():
            old = mirror.execute("SELECT value FROM meta WHERE name = ?", ("watermark:" + table,)).fetchone()
            mirror.execute("INSERT OR REPLACE INTO meta VALUES (?, ?)", ("watermark:" + table, max(stamp, old[0]) if old else stamp))
        mirror.execute("COMMIT")
    except BaseException:
        mirror.execute("ROLLBACK")
        raise
    finally:
        mirror.close()
    return dict(stats)


# --- what the Publisher uses ---------------------------------------------------------------------------------------

SPOILS = re.compile(gates.LINK.pattern + "|" + gates.SITE.pattern + "|" + gates.CONTACT.pattern, re.I)


def words_of(post):
    return [post["notes"], post["shown_name"], post["role_text"], post["level_text"], post["location"]] + [r["notes"] for r in post["rounds"]] + [
        x for q in post["questions"] for x in (q["title"], q["variant"])]


def live_posts(path, held_back=None, company_former=None):
    """[{post fields, rounds: [...], questions: [...]}] for every live post of an account that isn't banned, oldest id first.
    A post carrying a link, a site name, an email address or a phone number is left out and its id goes to `held_back`: the Worker refuses these,
    but not every form of them, and one stranger's post must not be able to stop a publish.
    `company_former` is {old company id: the id that kept it}: a post made under an old id is the kept company's."""
    m = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    m.row_factory = sqlite3.Row
    out = []
    for p in m.execute("SELECT p.* FROM posts p JOIN users u ON u.id = p.user_id WHERE p.status = 'live' AND u.banned = 0 ORDER BY p.id"):
        post = dict(p)
        post["company_id"] = (company_former or {}).get(post["company_id"], post["company_id"])
        post["rounds"] = [dict(r) for r in m.execute("SELECT * FROM post_rounds WHERE post_id = ? ORDER BY pos", (p["id"],))]
        post["questions"] = [dict(q) for q in m.execute("SELECT * FROM post_questions WHERE post_id = ? ORDER BY pos, seq", (p["id"],))]
        if any(w and SPOILS.search(w) for w in words_of(post)):
            if held_back is not None:
                held_back.append(p["id"])
            continue
        out.append(post)
    m.close()
    return out


def live_taps(path, cap, company_former=None):
    """Taps of accounts that aren't banned. A person counts for at most `cap` taps in one month, the first ones: flooding moves nothing."""
    m = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    m.row_factory = sqlite3.Row
    seen, out, over = defaultdict(int), [], 0
    for t in m.execute("SELECT t.* FROM taps t JOIN users u ON u.id = t.user_id WHERE t.status = 'live' AND u.banned = 0 ORDER BY t.id"):
        seen[(t["user_id"], t["month"])] += 1
        if seen[(t["user_id"], t["month"])] > cap:
            over += 1
            continue
        out.append({**t, "company_id": (company_former or {}).get(t["company_id"], t["company_id"])})
    m.close()
    return out, over


def cap_per_month(formats):
    return json.loads((Path(formats) / "publisher.json").read_text())["community"]["tapsPerPersonPerMonth"]


if __name__ == "__main__":
    # python jobs/publish/community.py DATABASE.sqlite [MIRROR]: read a copy of the database into a mirror and say what the Publisher would count.
    import sys, tempfile
    source = sys.argv[1]
    mirror = Path(sys.argv[2]) if len(sys.argv) > 2 else Path(tempfile.mkdtemp()) / "community.db"
    read = sync(SqliteBackend(source), mirror)
    posts = live_posts(mirror)
    taps, over = live_taps(mirror, 60)
    print(json.dumps({"read": read, "livePosts": [{"id": p["id"], "company": p["company_id"], "rounds": len(p["rounds"]), "questions": [q["question_id"] or q["title"] for q in p["questions"]]} for p in posts],
                      "taps": len(taps), "tapsOverTheCap": over}, sort_keys=True))
