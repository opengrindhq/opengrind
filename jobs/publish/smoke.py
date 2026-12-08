#!/usr/bin/env python3
"""The smoke test: act as a clean client against what is live, and roll back if it is broken.

    python jobs/publish/smoke.py [--rollback] [--questions 50] [--tests 10]

A clean client has no cache and trusts only the keys in formats/server.json. It reads the pointer, verifies the signature, fetches
every shard and checks its hash and size, builds a catalog from them, and opens random questions (a fresh pick each day, not the
Publisher's fixed 50) against the page schema, fetching a few questions' test files and checking their hashes too.

Exit code: 0 all good. 1 it was broken and the Publisher's rollback put the earlier version back (the new state is checked again).
2 it is broken and could not be put right (no rollback asked for, none possible, or the earlier version is damaged too).
3 the files are fine but the pointer is going stale or has expired (the Publisher has not published for days): a rollback would only hide that. With --resign
the smoke test asks the Publisher for a fresh publish instead, and looks again.
4 the files host could not be reached, so nothing was judged. 5 the test itself crashed (a bug in it, not in the files): nothing is rolled back. 6 broken, but the rollback was not tried because another run holds the lease: retry.
A single failed look is not believed: it looks again after a pause, and only a second failure rolls anything back.
Everything it needs comes from the environment, like publish.py. Only --rollback needs the Cloudflare account, token and signing key.
"""
import argparse, json, os, random, sqlite3, subprocess, sys, tempfile, time
from datetime import datetime, timedelta, timezone
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
try:
    import clientcheck, cloud, model, pointer, publish, shards  # noqa: E402
    IMPORT_ERROR = None
except Exception as e:  # noqa: BLE001 — a missing library is a crash of the test (exit 5), not a broken catalog
    IMPORT_ERROR = e

ROOT = HERE.parents[1]
STALE_DAYS = 3  # a pointer that expires in less than this has not been re-signed for too long
RECHECK_SECONDS = 30  # a failed look is repeated after this, so one bad moment at the edge rolls nothing back
LEASE_HELD, LEASE_TRIES, LEASE_WAIT = 3, 4, 120  # publish.py --rollback exits 3 when another run holds the lease
REFETCH = 3  # a 404 is asked again this many times, 5 seconds apart, before a file counts as missing


class Broken(Exception):
    """The live files are not what a clean client needs."""


class Stale(Exception):
    """Nothing is wrong with the files, but nobody is renewing them."""


def say(*words):
    print(*words, flush=True)


def get(url):
    """cloud.fetch, asking again when the answer is a 404: an edge can answer one wrongly for a moment."""
    for attempt in range(REFETCH):
        body = cloud.fetch(url)
        if body is not None:
            return body
        if attempt < REFETCH - 1:
            time.sleep(5)
    return None


def check(files_base, schema, keys, folder, questions, tests, rng, now):
    """Raises Broken, Stale or cloud.CloudError. Returns a one-line summary."""
    body = get(f"{files_base}/v{schema}/latest.json")
    if body is None:
        raise Broken("no pointer is served")
    try:
        ptr = json.loads(body)
        verified = pointer.verify(ptr, keys)
        payload = json.loads(ptr["payload"])
        seq, listed, shard_base = payload["seq"], payload["shards"], payload["shardBase"]
        expires = datetime.strptime(payload["expires"], "%Y-%m-%dT%H:%M:%SZ").replace(tzinfo=timezone.utc)
    except (ValueError, KeyError, TypeError):
        raise Broken("the pointer is not readable") from None
    if not verified:
        raise Broken("the pointer's signature doesn't verify against the trusted keys")
    folder = Path(folder)
    unpacked = {}
    for name, entry in sorted(listed.items()):
        if not isinstance(entry, dict) or "h" not in entry or "bytes" not in entry:
            raise Broken(f"the pointer's entry for shard {name} is malformed")
        packed = get(f"{shard_base}/s/{entry['h']}")
        if packed is None:
            raise Broken(f"shard {name} is not served")
        if model.file_hash(packed) != entry["h"] or len(packed) != entry["bytes"]:
            raise Broken(f"shard {name} doesn't match its hash or size")
        unpacked[name] = folder / f"{name}.db"
        try:
            shards.unpack(packed, unpacked[name])
        except Exception as e:  # noqa: BLE001 — any failure to open a shard is the same finding
            raise Broken(f"shard {name} doesn't unpack: {type(e).__name__}") from None
    try:
        client = shards.apply_all(unpacked, folder / "client.db")
    except Exception as e:  # noqa: BLE001
        raise Broken(f"a catalog can't be built from the shards: {str(e)[:100]}") from None
    db = sqlite3.connect(f"file:{folder / 'client.db'}?mode=ro", uri=True)
    try:
        total, rows = clientcheck.read_questions(db)
        opened, with_tests = clientcheck.open_questions(db, rows, rng.sample(rows, min(questions, len(rows))), shard_base, tests, get)
    except clientcheck.ClientBroken as e:
        raise Broken(str(e)) from None
    summary = f"seq {seq}: {len(listed)} shards match their hashes, {total} questions, {opened} opened, {with_tests} test files checked"
    if expires <= now:   # the files are fine; they only need signing again, which a rollback to older files would not do
        raise Stale(f"{summary}; but the pointer expired at {payload['expires']}, and nothing has renewed it")
    if expires - now < timedelta(days=STALE_DAYS):
        raise Stale(f"{summary}; but the pointer expires {payload['expires']}, and nothing has renewed it")
    return summary


def main():
    try:
        return _main()
    except SystemExit:
        raise
    except BaseException as e:  # noqa: BLE001 — anything outside the looks below is a crash of the test, never "the rollback put it back"
        say(f"smoke: the test itself crashed: {type(e).__name__}: {str(e)[:160]}")
        return 5


def _main():
    if IMPORT_ERROR:
        say(f"smoke: the test itself crashed: {type(IMPORT_ERROR).__name__}: {str(IMPORT_ERROR)[:160]}")
        return 5
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--rollback", action="store_true", help="if the files are broken, put the earlier version back")
    parser.add_argument("--resign", action="store_true", help="if the pointer has expired or is about to, ask the Publisher for a fresh publish")
    parser.add_argument("--questions", type=int, default=50)
    parser.add_argument("--tests", type=int, default=10)
    args = parser.parse_args()
    settings = publish.Settings(dict(os.environ), True)
    server = json.loads(Path(settings.test_only("OPENGRIND_SERVER_JSON") or publish.FORMATS / "server.json").read_text())
    schema = shards.schema_number()
    rng = random.Random(os.urandom(8))

    def look():
        with tempfile.TemporaryDirectory(prefix="og-smoke-") as tmp:
            return check(settings.files_base, schema, server["pointerKeys"], tmp, args.questions, args.tests, rng, settings.now)

    def attempt():
        """(code, problem): code None when the files are fine."""
        try:
            say("smoke: " + look())
            return None, None
        except Stale as e:
            say(f"smoke: STALE: {e}")
            return 3, None
        except cloud.CloudError as e:
            say(f"smoke: could not reach the files host: {e}")
            return 4, None
        except Broken as e:
            say(f"smoke: BROKEN: {e}")
            return 2, str(e)
        except Exception as e:  # noqa: BLE001 — a bug in this test is not evidence about the files
            say(f"smoke: the test itself crashed: {type(e).__name__}: {str(e)[:160]}")
            return 5, None

    code, problem = attempt()
    if code == 2:
        say(f"smoke: looking again in {RECHECK_SECONDS} seconds")
        time.sleep(RECHECK_SECONDS)
        code, problem = attempt()
    if code == 3 and args.resign:
        say("smoke: asking the Publisher to sign the pointer again")
        done = subprocess.run([sys.executable, str(HERE / "publish.py"), "--kind", "daily"], env=os.environ)
        if done.returncode == 0:
            code, problem = attempt()
        else:
            say(f"smoke: the publish did not complete (exit {done.returncode})")
    if code != 2:
        return code or 0
    if not args.rollback:
        return 2
    say("smoke: rolling back")
    for attempt_no in range(LEASE_TRIES):
        done = subprocess.run([sys.executable, str(HERE / "publish.py"), "--rollback", "--kind", "daily"], env=os.environ)
        if done.returncode != LEASE_HELD:
            break
        say(f"smoke: another run holds the lease; trying again in {LEASE_WAIT} seconds")
        time.sleep(LEASE_WAIT)
    if done.returncode == LEASE_HELD:
        say("smoke: the files are broken and the rollback was not tried: another run holds the lease")
        return 6
    if done.returncode:
        say(f"smoke: the rollback did not complete (exit {done.returncode}); {problem}")
        return 2
    try:
        say("smoke after rollback: " + look())
    except (Broken, Stale, cloud.CloudError) as e:
        say(f"smoke: still not right after the rollback: {e}")
        return 2
    return 1


if __name__ == "__main__":
    sys.exit(main())
