"""The Publisher's lease, formats/publisher.json: one row that only one run can hold.

The conditional write is a SQL statement that changes the row only if its condition holds, so the database decides atomically.
`backend.run(sql, params)` returns (rows, changes). The lease is never deleted: a release sets expires to now minus the skew, which only the
holder's own etag can do, so a delete can't remove a lease someone else took over.
"""
import json, secrets, threading
from datetime import datetime, timedelta, timezone

TTL, RENEW, SKEW = 900, 300, 60  # seconds, as in formats/publisher.json
TABLE = "CREATE TABLE IF NOT EXISTS lease (id INTEGER PRIMARY KEY CHECK (id = 1), body TEXT NOT NULL, etag TEXT NOT NULL)"
# What the Publisher must remember between runs because the files host can't be trusted to say it: the highest seq it ever published,
# and the last time an override let a run past a gate.
STATE = "CREATE TABLE IF NOT EXISTS state (name TEXT PRIMARY KEY, value TEXT NOT NULL)"


def stamp(when):
    return when.strftime("%Y-%m-%dT%H:%M:%SZ")


class Held(Exception):
    """Another run holds the lease, or this run lost it."""


def locked(method):
    def wrapper(self, *args):
        with self.lock:
            return method(self, *args)
    return wrapper


class Lease:
    def __init__(self, backend, holder, run, kind, clock=lambda: datetime.now(timezone.utc)):
        self.backend, self.clock, self.etag, self.lock = backend, clock, None, threading.RLock()  # a run renews from a thread and before the deploy
        self.body = {"holder": holder[:40], "run": run[:80], "kind": kind}
        backend.run(TABLE)
        backend.run(STATE)

    def _write(self, now):
        self.body = {**self.body, "acquired": self.body.get("acquired") or stamp(now), "expires": stamp(now + timedelta(seconds=TTL))}
        return json.dumps(self.body, sort_keys=True)

    @locked
    def acquire(self):
        """True if this run now holds the lease; False if a live one holds it."""
        now, etag = self.clock(), secrets.token_hex(16)
        self.body.pop("acquired", None)
        body = self._write(now)
        # Absent: insert. Present and expired past the skew: take over. Present and live: the conflict clause matches nothing.
        _, changes = self.backend.run(
            "INSERT INTO lease (id, body, etag) VALUES (1, ?, ?) ON CONFLICT (id) DO UPDATE SET body = excluded.body, etag = excluded.etag "
            "WHERE json_extract(lease.body, '$.expires') < ?", [body, etag, stamp(now - timedelta(seconds=SKEW))])
        self.etag = etag if changes else None
        return bool(changes)

    @locked
    def renew(self):
        """Pushes expires on. A run that can't renew has lost the lease and must stop."""
        if not self.etag:
            raise Held("this run holds no lease")
        now, etag = self.clock(), secrets.token_hex(16)
        body = self._write(now)
        _, changes = self.backend.run("UPDATE lease SET body = ?, etag = ? WHERE id = 1 AND etag = ?", [body, etag, self.etag])
        if not changes:
            self.etag = None
            raise Held("the lease was taken over")
        self.etag = etag

    @locked
    def release(self):
        if not self.etag:
            return
        # Expired past the skew already, so the next run takes it at once. The row stays.
        body = json.dumps({**self.body, "expires": stamp(self.clock() - timedelta(seconds=SKEW + 1))}, sort_keys=True)
        self.backend.run("UPDATE lease SET body = ?, etag = ? WHERE id = 1 AND etag = ?", [body, secrets.token_hex(16), self.etag])
        self.etag = None

    def remember(self, name, value):
        self.backend.run("INSERT INTO state (name, value) VALUES (?, ?) ON CONFLICT (name) DO UPDATE SET value = excluded.value", [name, str(value)])

    def recall(self, name):
        rows, _ = self.backend.run("SELECT value FROM state WHERE name = ?", [name])
        return rows[0][0] if rows else None

    def current(self):
        rows, _ = self.backend.run("SELECT body FROM lease WHERE id = 1")
        return json.loads(rows[0][0]) if rows else None


class SqliteBackend:
    """The lease in a local SQLite file: tests, and a single machine with nothing else to share it with."""

    def __init__(self, path):
        import sqlite3
        self.db = sqlite3.connect(path, isolation_level=None, timeout=30, check_same_thread=False)

    def run(self, sql, params=()):
        cursor = self.db.execute(sql, list(params))
        return cursor.fetchall(), cursor.rowcount
