"""What a clean client does with a catalog built from shards: open questions against the page schema, and fetch some tests files.
Shared by the smoke test (smoke.py) and by the rollback, which checks the version it is about to put back the same way."""
import json
import sqlite3
from pathlib import Path

import jsonschema

import model

ROOT = Path(__file__).resolve().parents[2]


class ClientBroken(Exception):
    """The catalog or a file a client needs is not usable."""


def read_questions(db):
    try:
        total = db.execute("SELECT count(*) FROM question").fetchone()[0]
        rows = db.execute("SELECT rid, id, tests_hash, tests_bytes FROM question").fetchall()
    except sqlite3.DatabaseError as e:
        raise ClientBroken(f"the catalog built from the shards can't be read: {e}") from None
    if not total:
        raise ClientBroken("the catalog built from the shards has no questions")
    return total, rows


def open_questions(db, rows, picked, shard_base, tests, get):
    """Opens the `picked` rows against the page schema and checks up to `tests` of their tests files by hash. Returns (opened, tests checked)."""
    page_schema = json.loads((ROOT / "formats/page.schema.json").read_text())
    for rid, text_id, _, _ in picked:
        try:
            row = db.execute("SELECT page FROM question_page WHERE rid = ?", (rid,)).fetchone()
            tree = json.loads(row[0])
            jsonschema.validate(tree, page_schema)
        except (TypeError, ValueError, sqlite3.DatabaseError, jsonschema.ValidationError) as e:
            raise ClientBroken(f"question {text_id} doesn't open: {str(e)[:100]}") from None
        if tree["id"] != text_id:
            raise ClientBroken(f"the page at question {text_id} is for {tree['id']}")
    with_tests = list({r[2]: r for r in picked if r[2]}.values())[:tests]  # one check per tests file, however many questions share it
    for _, text_id, h, size in with_tests:
        data = get(f"{shard_base}/t/{h}")
        if data is None or model.file_hash(data) != h or len(data) != size:
            raise ClientBroken(f"the tests of question {text_id} are missing or don't match their hash")
    return len(picked), len(with_tests)
