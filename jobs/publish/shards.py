"""Shards, formats/shards.json: split published.db into the files a client downloads, and apply them the way a client does.

A shard is a small SQLite file holding only its tables, with no indexes, then xz. The same rows give the same bytes: rows go in
ordered by primary key (or by every column), in one write transaction, then VACUUM.
"""
import json, lzma, os, re, sqlite3, tempfile
from pathlib import Path

from model import file_hash, xz

ROOT = Path(__file__).resolve().parents[2]
SPEC = json.loads((ROOT / "formats/shards.json").read_text())
SCHEMA = (ROOT / "formats/catalog.sql").read_text()
BUCKETS = SPEC["shards"]["content-NN"]["count"]
RID_TABLES = ("q_stats", "qc", "qc_level", "sighting")  # the evidence tables a delta replaces by rid
EVIDENCE = SPEC["shards"]["evidence"]["tables"]


def schema_number():
    return int(re.search(r"user_version = (\d+)", SCHEMA).group(1))


def shard_names():
    return ["core", *(f"content-{i:02d}" for i in range(BUCKETS)), "evidence", "lists", "loops", "feed"]


def spec_of(name):
    return SPEC["shards"]["content-NN" if name.startswith("content-") else name]


def _tables_sql():
    """table -> its CREATE statement as the schema wrote it, and its columns and key."""
    db = sqlite3.connect(":memory:")
    db.executescript(SCHEMA)
    out = {}
    for name, sql in db.execute("SELECT name, sql FROM sqlite_master WHERE type = 'table' AND name NOT LIKE '%fts%' AND name NOT LIKE 'sqlite_%'"):
        info = db.execute(f"PRAGMA table_info({name})").fetchall()
        keys = [c[1] for c in sorted(info, key=lambda c: c[5]) if c[5]]
        out[name] = {"sql": sql, "columns": [c[1] for c in info], "order": keys or [c[1] for c in info]}
    return out


TABLES = _tables_sql()


def _write(path, tables, rows_of, extra=()):
    """A shard file at `path`: the tables' schema, then rows_of(table) in order, in one transaction, then VACUUM."""
    if os.path.exists(path):
        os.remove(path)
    db = sqlite3.connect(path, isolation_level=None)
    db.execute("PRAGMA page_size = 4096")
    db.execute(f"PRAGMA user_version = {schema_number()}")
    db.execute("BEGIN")
    for sql in extra:
        db.execute(sql)
    for table in tables:
        db.execute(TABLES[table]["sql"])
        marks = ",".join("?" * len(TABLES[table]["columns"]))
        db.executemany(f"INSERT INTO {table} VALUES ({marks})", rows_of(table))
    db.execute("COMMIT")
    db.execute("VACUUM")
    db.close()


def _select(source, table, where=""):
    t = TABLES[table]
    return source.execute(f"SELECT {', '.join(t['columns'])} FROM {table} {where} ORDER BY {', '.join(t['order'])}")


def pack(path):
    return xz(Path(path).read_bytes())


def build_shards(published, folder):
    """{name: path of the xz file}, one per shard in shards.json except evidence-delta."""
    source = sqlite3.connect(f"file:{published}?mode=ro", uri=True)
    folder = Path(folder)
    folder.mkdir(parents=True, exist_ok=True)
    out = {}
    for name in shard_names():
        spec = spec_of(name)
        where = (lambda t, n=int(name[-2:]): f"WHERE rid % {BUCKETS} = {n}") if name.startswith("content-") else (lambda t: "")
        raw = folder / f"{name}.db"
        _write(raw, spec["tables"], lambda t: _select(source, t, where(t)))
        out[name] = raw
    return out


def changed_rids(base_path, new_path):
    """The rids whose evidence rows differ between two evidence SQLite files."""
    base, new = sqlite3.connect(f"file:{base_path}?mode=ro", uri=True), sqlite3.connect(f"file:{new_path}?mode=ro", uri=True)
    changed = set()
    for table in RID_TABLES:
        cols = TABLES[table]["columns"]
        at = cols.index("rid")
        old, fresh = {}, {}
        for rows, into in ((base.execute(f"SELECT {', '.join(cols)} FROM {table}"), old), (new.execute(f"SELECT {', '.join(cols)} FROM {table}"), fresh)):
            for row in rows:
                into.setdefault(row[at], set()).add(row)
        changed |= {r for r in set(old) | set(fresh) if old.get(r) != fresh.get(r)}
    return sorted(changed)


def build_delta(base_path, new_path, out_path):
    """evidence-delta: every change since the full shard `base_path`. Returns False if there is nothing to send."""
    changed = changed_rids(base_path, new_path)
    new = sqlite3.connect(f"file:{new_path}?mode=ro", uri=True)

    def rows(table):
        if table == "c_stats":
            return _select(new, table)
        t = TABLES[table]
        out = []
        for rid in changed:
            out += new.execute(f"SELECT {', '.join(t['columns'])} FROM {table} WHERE rid = ? ORDER BY {', '.join(t['order'])}", (rid,)).fetchall()
        return out

    _write(out_path, EVIDENCE, rows, extra=["CREATE TABLE _changed (rid INTEGER PRIMARY KEY) STRICT"])
    db = sqlite3.connect(out_path, isolation_level=None)
    db.executemany("INSERT INTO _changed VALUES (?)", [(r,) for r in changed])
    db.execute("VACUUM")
    db.close()
    whole = lambda path: sorted(sqlite3.connect(f"file:{path}?mode=ro", uri=True).execute("SELECT * FROM c_stats").fetchall())
    return bool(changed) or whole(base_path) != whole(new_path)


# --- what a client does with them ----------------------------------------------------------------------------------------

def unpack(packed, out):
    Path(out).write_bytes(lzma.decompress(packed))
    return out


def apply_all(files, target, hashes=None):
    """Builds a catalog.db at `target` from shard files {name: sqlite path}. `evidence-delta` applies after `evidence`."""
    if os.path.exists(target):
        os.remove(target)
    db = sqlite3.connect(target, isolation_level=None)
    db.executescript(SCHEMA)
    for name in [n for n in shard_names() if n in files] + (["evidence-delta"] if "evidence-delta" in files else []):
        version = sqlite3.connect(files[name]).execute("PRAGMA user_version").fetchone()[0]
        if version != schema_number():
            raise ValueError(f"{name} is for schema {version}")
        db.execute("ATTACH ? AS shard", (str(files[name]),))
        db.execute("BEGIN")
        have = lambda t: db.execute("SELECT 1 FROM shard.sqlite_master WHERE name = ?", (t,)).fetchone()
        shared = lambda t: [c for c in TABLES[t]["columns"] if c in [r[1] for r in db.execute(f"PRAGMA shard.table_info({t})")]]
        if name == "evidence-delta":
            for rid in [r[0] for r in db.execute("SELECT rid FROM shard._changed")]:
                for t in RID_TABLES:
                    db.execute(f"DELETE FROM main.{t} WHERE rid = ?", (rid,))
            db.execute("DELETE FROM main.c_stats")
            tables = EVIDENCE
        else:
            tables = spec_of(name)["tables"]
            where = f"WHERE rid % {BUCKETS} = {int(name[-2:])}" if name.startswith("content-") else ""
            if where:
                db.execute(f"DELETE FROM main.question_page {where}")
            else:
                for t in tables:
                    db.execute(f"DELETE FROM main.{t}")
        for t in tables:
            if have(t):
                cols = ", ".join(shared(t))
                db.execute(f"INSERT INTO main.{t} ({cols}) SELECT {cols} FROM shard.{t}")
        if hashes:
            db.execute("INSERT OR REPLACE INTO shard_state VALUES (?, ?, '')", (name, hashes[name]))
        db.execute("COMMIT")
        db.execute("DETACH shard")
    db.execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')")
    db.execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')")
    db.close()
    return target
