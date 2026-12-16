#!/usr/bin/env python3
"""The Publisher: one job that builds everything people download, checks it, and puts it live.

    python jobs/publish/publish.py [--kind hourly|daily|weekly|manual] [--dry-run] [--accept counts|tags|missing ...]
    python jobs/publish/publish.py --setup                                  make the lease database, once
    OPENGRIND_KEY_ID=rescue-1 python jobs/publish/publish.py --rescue-seq N  publish seq N, signed by the rescue key: the only way to lower a floor
    python jobs/publish/publish.py --rollback                               put the version before the live one back, under a higher seq
    python jobs/publish/publish.py --models                                 deploy the live version again with the speech model files formats/models.json lists

It builds the shards and the signed pointer from catalog/ and the evidence input, passes the gates in gates.py, and uploads to
the files Worker. A dry run does everything up to the upload, takes no lease and writes nothing outside its work folder.
It does not know who runs it. Everything it needs comes from the environment:

    OPENGRIND_CF_ACCOUNT, OPENGRIND_CF_TOKEN   the Cloudflare account and a token for Workers scripts and D1 (not for a dry run)
    OPENGRIND_ENV_FILE                         a file of NAME=value lines to read OPENGRIND_CF_TOKEN from, as CLOUDFLARE_OPENGRIND_API_TOKEN
    OPENGRIND_LEASE_DB                         the D1 database holding the lease, default publisher-lease; it must exist (--setup makes it)
    OPENGRIND_SIGNING_KEY | OPENGRIND_SIGNING_KEYCHAIN   the pointer's private key, or the Keychain item that holds it; OPENGRIND_KEY_ID, default pub-1
    OPENGRIND_EVIDENCE_DIR, OPENGRIND_EVIDENCE_KEY       an optional evidence database (formats/evidence.sql; the file as publisher.json's
                                                         evidenceFile says) and its key. None: community data only, and a dry
                                                         run then reports the tag and count checks instead of stopping
    OPENGRIND_FEED_FILE                        a feed file of posts in the older format, used only with no community database; none: an empty feed
    OPENGRIND_CATALOG_DIR                      a built catalog; none: jobs/build/build.py builds one in the work folder
    OPENGRIND_BUILD_JOBS                       how many processes that build uses; default every core
    OPENGRIND_WORK                             the work folder, default .publish
    OPENGRIND_HOLDER                           the holder's name in the lease, for logs

The worker and the public addresses come from formats/publisher.json (hosts). These are read only when OPENGRIND_TESTING=1, so a real run
can't be pointed elsewhere by accident: OPENGRIND_SERVER_JSON, OPENGRIND_MODELS_JSON, OPENGRIND_NOW, OPENGRIND_COMMIT, OPENGRIND_FILES_BASE, OPENGRIND_API_BASE,
OPENGRIND_PLAN_BASE. The plan's address (hosts.plan) is optional: with none, the pointer has no planBase and the app offers no plan.
"""
import argparse, hashlib, json, os, re, shutil, sqlite3, subprocess, sys, tempfile, threading, time, types, uuid
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timedelta, timezone
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import clientcheck, cloud, community as people, evidence, gates, lease as leases, model, models, pointer, shards  # noqa: E402

ROOT = HERE.parents[1]
FORMATS = ROOT / "formats"
RESIGN_DAYS, EXPIRES_DAYS = 7, 14
# formats/latest.schema.json's pattern for an https address, which planBase must match.
PLAN_BASE = re.compile(r"https://[a-z0-9.-]+(/[A-Za-z0-9._~-]+)*")
SPREAD_SECONDS = 180  # how long new files get to reach every edge before a pointer names them
HEADERS = """/{pointer}
  Cache-Control: no-cache
  Content-Type: application/json
/s/*
  Cache-Control: public, max-age=31536000, immutable
  Content-Type: application/octet-stream
/t/*
  Cache-Control: public, max-age=31536000, immutable
  Content-Type: application/octet-stream
/m/*
  Cache-Control: public, max-age=31536000, immutable
  Content-Type: application/octet-stream
"""


def say(*words):
    print(*words, flush=True)


def stamp(when):
    return when.strftime("%Y-%m-%dT%H:%M:%SZ")


def env_file(path):
    out = {}
    for line in Path(path).read_text().splitlines():
        m = re.match(r"\s*(?:export\s+)?([A-Za-z0-9_]+)=(.*)", line)
        if m:
            out[m.group(1)] = m.group(2).strip().strip("'\"")
    return out


class Settings:
    def __init__(self, env, dry):
        self.env = dict(env)
        self.dry = dry
        token = env.get("OPENGRIND_CF_TOKEN") or (env_file(env["OPENGRIND_ENV_FILE"]).get("CLOUDFLARE_OPENGRIND_API_TOKEN") if env.get("OPENGRIND_ENV_FILE") else None)
        self.account, self.token = env.get("OPENGRIND_CF_ACCOUNT"), token
        self.testing = env.get("OPENGRIND_TESTING") == "1"
        hosts = json.loads((FORMATS / "publisher.json").read_text())["hosts"]
        self.worker = hosts["worker"]
        self.files_base, self.api_base = self.test_only("OPENGRIND_FILES_BASE") or hosts["files"], self.test_only("OPENGRIND_API_BASE") or hosts["api"]
        # Optional. None leaves planBase out of the pointer. A test run has only the address it asks for, never the real one.
        self.plan_base = (self.test_only("OPENGRIND_PLAN_BASE") if self.testing else hosts.get("plan")) or None
        if self.plan_base and not PLAN_BASE.fullmatch(self.plan_base):
            raise SystemExit(f"hosts.plan must match formats/latest.schema.json's https pattern, not {self.plan_base!r}: the pointer check refuses anything else")
        self.work = Path(env.get("OPENGRIND_WORK") or ROOT / ".publish")
        now = self.test_only("OPENGRIND_NOW")
        self.now = datetime.fromisoformat(now).astimezone(timezone.utc) if now else datetime.now(timezone.utc).replace(microsecond=0)
        if not dry and not (self.account and self.token):
            raise SystemExit("set OPENGRIND_CF_ACCOUNT and OPENGRIND_CF_TOKEN (or OPENGRIND_ENV_FILE): a real run needs Cloudflare")

    def test_only(self, name):
        """An override that only a test may use."""
        return self.env.get(name) if self.testing else None


def commit_of(settings):
    if settings.test_only("OPENGRIND_COMMIT"):
        return settings.test_only("OPENGRIND_COMMIT")
    return subprocess.run(["git", "rev-parse", "HEAD"], cwd=ROOT, capture_output=True, text=True, env=gates.child_env()).stdout.strip()


# --- what is live -----------------------------------------------------------------------------------------------------------

class Live:
    """The pointer the files host serves now, checked against the keys server.json trusts, and what it names."""

    def __init__(self, base, schema, keys, folder):
        self.base, self.folder, self.pointer, self.payload = base, Path(folder), None, None
        self.folder.mkdir(parents=True, exist_ok=True)
        body = cloud.fetch(f"{base}/v{schema}/latest.json")
        if body is None:
            return
        try:
            self.pointer = json.loads(body)
            ok = pointer.verify(self.pointer, keys)
            self.payload = json.loads(self.pointer["payload"])
            ok = ok and isinstance(self.payload["seq"], int) and isinstance(self.payload["shards"], dict) and isinstance(self.payload["shardBase"], str)
        except (ValueError, KeyError, TypeError):
            ok = False
        if not ok:
            raise gates.Stop(f"the pointer live at {base} is malformed or doesn't verify against server.json's keys; not publishing over it")

    @classmethod
    def from_payload(cls, payload, folder):
        """An earlier version, known from its payload alone, read the way the live one is."""
        self = cls.__new__(cls)
        self.base, self.folder, self.pointer, self.payload = None, Path(folder), None, payload
        self.folder.mkdir(parents=True, exist_ok=True)
        return self

    def shard(self, name):
        """The shard's SQLite file, fetched once."""
        entry = self.payload["shards"][name]
        target = self.folder / f"{entry['h']}.db"
        if not target.exists():
            packed = cloud.fetch(f"{self.payload['shardBase']}/s/{entry['h']}")
            if packed is None or model.file_hash(packed) != entry["h"]:
                raise gates.Stop(f"live shard {name} is missing or doesn't match its hash")
            shards.unpack(packed, target)
        return target

    def files(self):
        """Every file the live pointer names: {path: (hash, bytes)}."""
        out = {f"/s/{e['h']}": (e["h"], e["bytes"]) for e in self.payload["shards"].values()}
        core = sqlite3.connect(self.shard("core"))
        for h, size in core.execute("SELECT tests_hash, tests_bytes FROM question WHERE tests_hash IS NOT NULL"):
            out[f"/t/{h}"] = (h, size)
        columns = {row[1] for row in core.execute("PRAGMA table_info(question)")}
        if "held_hash" in columns:   # a version published before held-back files had none
            for h, size in core.execute("SELECT held_hash, held_bytes FROM question WHERE held_hash IS NOT NULL"):
                out[f"/t/{h}"] = (h, size)
        return out

    def catalog(self, target):
        """The live data as a client has it."""
        return shards.apply_all({n: self.shard(n) for n in self.payload["shards"]}, target)


# --- the run ---------------------------------------------------------------------------------------------------------------

def community_backend(settings, cl):
    """Where the community's rows are read from: a database file under test, else the D1 database on the account. None: there is none, and the run
    publishes the catalog and the evidence file alone."""
    local = settings.test_only("OPENGRIND_COMMUNITY_SQLITE")
    if local:
        return people.SqliteBackend(local)
    if cl is None:
        return None
    name = json.loads((FORMATS / "publisher.json").read_text())["community"]["database"]
    d1 = cl.d1_find(name)
    if d1 is None:
        if settings.env.get("OPENGRIND_NO_COMMUNITY") == "1":
            return None
        raise gates.Stop(f"the community database {name} isn't on this account. Publishing without it would take every post and tap off the shards; "
                         "if that is meant (a fork with no database), run with --no-community")
    return people.RemoteBackend(d1)


def read_community(settings, work, cl=None):
    """The community's rows brought into the work folder's mirror: {mirror, tap_cap}, or None when there is no database."""
    env = settings.env
    backend = community_backend(settings, cl)
    if not backend:
        say("community: no database, so the catalog and the evidence file alone")
        return None
    started = time.monotonic()
    counts = people.sync(backend, work / "community.db")
    say(f"community: read {counts} in {time.monotonic() - started:.1f} s")
    if env.get("OPENGRIND_FEED_FILE"):
        say("community: the feed comes from the community database, so OPENGRIND_FEED_FILE is not used")
    return {"mirror": work / "community.db", "tap_cap": people.cap_per_month(FORMATS)}


# --- an hourly run with nothing new -----------------------------------------------------------------------------------------

INPUTS = "inputs.json"   # in the work folder: what the last run that ended with its files live was made from, and the version it left live


def digest(data):
    return hashlib.sha256(data).hexdigest()


def fingerprint(settings, community):
    """Everything that decides the files a run builds, or None when one part can't be told (a checkout with changes, a catalog
    built elsewhere with no manifest). Two runs with the same fingerprint over the same live version build the same files."""
    env = settings.env
    commit = settings.test_only("OPENGRIND_COMMIT")
    if not commit:
        state = subprocess.run(["git", "status", "--porcelain"], cwd=ROOT, capture_output=True, text=True, env=gates.child_env())
        commit = commit_of(settings)
        if state.returncode or state.stdout.strip() or not re.fullmatch(r"[0-9a-f]{40}", commit or ""):
            return None
    catalog = None
    if env.get("OPENGRIND_CATALOG_DIR"):
        manifest = Path(env["OPENGRIND_CATALOG_DIR"]) / "manifest.json"
        if not manifest.is_file():
            return None
        catalog = digest(manifest.read_bytes())
    found = evidence.newest(env.get("OPENGRIND_EVIDENCE_DIR"))
    feed = env.get("OPENGRIND_FEED_FILE") if not community else None
    if feed and not Path(feed).is_file():
        return None
    rows = None
    if community:
        mirror = sqlite3.connect(f"file:{community['mirror']}?mode=ro", uri=True)
        h = hashlib.sha256()
        for table in ("users", "posts", "post_rounds", "post_questions", "taps"):
            for row in mirror.execute(f"SELECT * FROM {table} ORDER BY 1, 2, 3"):
                h.update(json.dumps(row, ensure_ascii=False).encode() + b"\n")
            h.update(b"--\n")
        mirror.close()
        rows = [h.hexdigest(), community["tap_cap"]]
    return {"commit": commit, "catalog": catalog, "python": sys.version,
            "evidence": [found.name, digest(found.read_bytes())] if found else None, "feed": digest(Path(feed).read_bytes()) if feed else None,
            "community": rows, "day": stamp(settings.now)[:10], "bases": [settings.api_base, settings.files_base, settings.plan_base]}


def remember_inputs(work, kind, inputs, seq, shards_live):
    """Records that `inputs` gave the version now live. Only an hourly or a daily run, the two that build alike, records."""
    path = Path(work) / INPUTS
    if kind not in ("hourly", "daily") or inputs is None:
        path.unlink(missing_ok=True)
        return
    path.write_text(json.dumps({"inputs": inputs, "seq": seq, "shards": shards_live}, sort_keys=True))


def nothing_new(settings, work, inputs, live):
    """True when the live version is the one the last run left and that run's inputs are this run's: building again would give the
    same files. A version due to be signed again, or a model part the host lost, needs the run."""
    try:
        last = json.loads((Path(work) / INPUTS).read_text())
    except (OSError, ValueError):
        return False
    if inputs is None or not live.payload or last.get("inputs") != inputs:
        return False
    if (last.get("seq"), last.get("shards")) != (live.payload["seq"], live.payload["shards"]):
        return False
    if settings.now - datetime.strptime(live.payload["data"], "%Y-%m-%dT%H:%M:%SZ").replace(tzinfo=timezone.utc) > timedelta(days=RESIGN_DAYS):
        return False
    return not models.missing_on_host(models_manifest(settings), settings.files_base, cloud.status)


def inputs(settings, work):
    env = settings.env
    dist = Path(env["OPENGRIND_CATALOG_DIR"]) if env.get("OPENGRIND_CATALOG_DIR") else work / "dist"
    if not env.get("OPENGRIND_CATALOG_DIR"):
        say("building the catalog")
        built = subprocess.run([sys.executable, str(ROOT / "jobs/build/build.py"), str(dist)], capture_output=True, text=True, env=gates.child_env())
        if built.returncode:
            raise gates.Stop("the catalog build failed:\n  " + "\n  ".join((built.stdout + built.stderr).strip().splitlines()[-6:]))
    found = evidence.newest(env.get("OPENGRIND_EVIDENCE_DIR"))
    opened = None
    if found:
        if not env.get("OPENGRIND_EVIDENCE_KEY"):
            raise gates.Stop(f"{found.name} is there but OPENGRIND_EVIDENCE_KEY isn't set")
        opened = evidence.unpack(found, env["OPENGRIND_EVIDENCE_KEY"], work / "evidence.db")
        run = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--evidence", str(opened)], capture_output=True, text=True, env=gates.child_env())
        if run.returncode:
            raise gates.Stop(f"{found.name} fails the format check:\n  " + "\n  ".join(run.stdout.strip().splitlines()[1:6]))
        say(f"evidence: {found.name}")
        age = (settings.now.date() - datetime.strptime(found.name[9:19], "%Y-%m-%d").date()).days
        if age > 2:
            say(f"warning: the newest evidence file is {age} days old")
    else:
        say("evidence: no file, so community data only")
    return dist, opened, env.get("OPENGRIND_FEED_FILE") or None


def build_files(settings, dist, evidence_db, feed, community, live, out, work, kind):
    """Builds published.db and every file. Returns (published path, files {name: info}, new shard entries, stats)."""
    out.mkdir(parents=True, exist_ok=True)
    published = work / "published.db"
    # Last week's Loop pages and lists: kept against (a weekly or manual run) or carried over whole (an hourly or daily one).
    last = {"carry": kind in ("hourly", "daily")}
    if live is not None and live.payload:
        last.update({name: str(live.shard(name)) for name in ("loops", "lists") if name in live.payload["shards"]})
    stats, test_hashes = model.build(dist, ROOT, published, out, work / "cache", stamp(settings.now)[:7], evidence_db, feed, community=community, today=stamp(settings.now)[:10], previous=last)
    built = shards.build_shards(published, work / "shards")
    entries, paths = {}, {}
    # lzma lets go of the GIL while it compresses, so threads pack the shards side by side; each one's bytes are what packing it alone gives.
    with ThreadPoolExecutor(os.cpu_count() or 1) as pool:
        packed_all = list(pool.map(shards.pack, built.values()))
    for (name, raw), packed in zip(built.items(), packed_all):
        h = model.file_hash(packed)
        (out / "s").mkdir(exist_ok=True)
        (out / "s" / h).write_bytes(packed)
        entries[name] = {"h": h, "bytes": len(packed)}
        paths[name] = out / "s" / h
    # Evidence: a delta over the live full shard unless this run starts a new week (or there is none).
    if live is not None and live.payload and kind in ("hourly", "daily") and "evidence" in live.payload["shards"]:
        base = live.shard("evidence")
        delta = work / "shards" / "evidence-delta.db"
        entries["evidence"] = dict(live.payload["shards"]["evidence"])
        if shards.build_delta(base, built["evidence"], delta):
            packed = shards.pack(delta)
            h = model.file_hash(packed)
            (out / "s" / h).write_bytes(packed)
            entries["evidence-delta"] = {"h": h, "bytes": len(packed), "base": entries["evidence"]["h"]}
        stats["evidence"] = "delta over the live full shard"
    return published, entries, test_hashes, stats, built


def check_pointer(path):
    """The strict format gate for a pointer: the schema, the keys formats/server.json trusts, the shard names, the signature."""
    check = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--pointer", str(path)], capture_output=True, text=True, env=gates.child_env())
    if check.returncode:
        raise gates.Stop("the pointer fails the format check:\n  " + "\n  ".join(check.stdout.strip().splitlines()[1:6]))


def same_build_twice(published, folder, first):
    """shards.json: the Publisher builds each shard twice and stops if the two differ."""
    again = shards.build_shards(published, Path(folder) / "again")
    for name, raw in first.items():
        if Path(raw).read_bytes() != Path(again[name]).read_bytes():
            raise gates.Stop(f"building shard {name} twice gave different bytes")


def payload_of(settings, schema, seq, entries, apps, bases, commit):
    payload = {"schema": schema, "seq": seq, "data": stamp(settings.now), "expires": stamp(settings.now + timedelta(days=EXPIRES_DAYS)), "commit": commit,
               "apps": apps, "apiBase": bases[0], "shardBase": bases[1], "shards": dict(sorted(entries.items()))}
    return with_plan_base(payload, settings.plan_base)


def with_plan_base(payload, plan_base):
    """The payload with today's plan address, or with none when hosts.plan is unset. The pointer's planBase always follows publisher.json,
    so a rollback to files from before the plan existed keeps the plan open, and taking hosts.plan out closes it at the next publish."""
    payload = dict(payload)
    if plan_base:
        payload["planBase"] = plan_base
    else:
        payload.pop("planBase", None)
    return payload


def run(args):
    env = dict(os.environ)
    settings = Settings(env, args.dry_run)
    work = settings.work
    work.mkdir(parents=True, exist_ok=True)
    server = json.loads(Path(settings.test_only("OPENGRIND_SERVER_JSON") or FORMATS / "server.json").read_text())
    schema = shards.schema_number()
    pointer_path = f"v{schema}/latest.json"
    cl = cloud.Cloud(settings.account, settings.token) if settings.token else None
    if args.setup:
        cl.d1_backend(env.get("OPENGRIND_LEASE_DB", "publisher-lease"), create=True)
        say("the lease database exists")
        return 0
    if args.models and (args.dry_run or args.rollback or args.rescue_seq is not None):
        raise gates.Stop("--models is a real run of its own: no --dry-run, no --rollback, no --rescue-seq")
    if args.rollback and (args.dry_run or args.rescue_seq is not None):
        raise gates.Stop("--rollback is a real run of its own: no --dry-run and no --rescue-seq")
    if args.rescue_seq is not None and (args.dry_run or env.get("OPENGRIND_KEY_ID") != server["rescueKey"]):
        raise gates.Stop(f"--rescue-seq needs a real run signed by the rescue key: set OPENGRIND_KEY_ID={server['rescueKey']}")
    key_id, seed = None, None
    if (not args.dry_run and not args.models) or env.get("OPENGRIND_SIGNING_KEY") or env.get("OPENGRIND_SIGNING_KEYCHAIN"):  # --models signs nothing
        key_id, seed = pointer.signing_key(env)
        if server["pointerKeys"].get(key_id) != pointer.public_of(seed):
            raise gates.Stop(f"the signing key isn't the one formats/server.json trusts as {key_id}")

    files_base, api_base = settings.files_base, settings.api_base
    run_id = f"{stamp(settings.now)}-{uuid.uuid4().hex[:8]}"

    held = None
    if not args.dry_run:
        held = leases.Lease(cl.d1_backend(env.get("OPENGRIND_LEASE_DB", "publisher-lease")), env.get("OPENGRIND_HOLDER", "publisher"), run_id, args.kind)
        if not held.acquire():
            say(f"Publisher {args.kind}: another run holds the lease; nothing to do (the next scheduled run catches up)")
            return 3 if args.rollback else 0   # a rollback asked for and not done is not a success: the smoke test retries on 3
        stop_renewing = threading.Event()
        lost = []

        def renew():
            while not stop_renewing.wait(leases.RENEW):
                try:
                    held.renew()
                except Exception as e:  # noqa: BLE001 — losing the lease for any reason ends the run
                    lost.append(str(e))
                    return

        threading.Thread(target=renew, daemon=True).start()
    try:
        if args.models:
            return models_only(settings, cl, files_base, pointer_path, schema, server, held)
        if args.rollback:
            return rollback(settings, schema, pointer_path, cl, key_id, seed, files_base, held, server)
        return publish(args, settings, server, schema, pointer_path, cl, key_id, seed, files_base, api_base, held, lambda: lost if not args.dry_run else [])
    finally:
        (work / "evidence.db").unlink(missing_ok=True)  # the unpacked evidence database is not kept
        if held:
            stop_renewing.set()
            held.release()


def publish(args, settings, server, schema, pointer_path, cl, key_id, seed, files_base, api_base, held, lost):
    work, kind = settings.work, args.kind
    live = Live(files_base, schema, server["pointerKeys"], work / "live")
    known = int(held.recall("last_seq") or 0) if held else 0
    if live.payload:
        say(f"live: seq {live.payload['seq']}, built {live.payload['data']}")
    elif known and "missing" not in args.accept and args.rescue_seq is None:
        raise gates.Stop(f"no pointer is live at {files_base}, but seq {known} was published before. A host that lost a file would restart at seq 1, below every app's floor. "
                         "Look at the host; if it was emptied on purpose, run once with --accept missing")
    else:
        say("live: nothing yet, so this is a first publish")
    community = read_community(settings, work, cl)
    made_from = fingerprint(settings, community)
    if kind == "hourly" and args.rescue_seq is None and not getattr(args, "bundle", None) and nothing_new(settings, work, made_from, live):
        say(f"Publisher {kind}: the inputs are the ones live seq {live.payload['seq']} was built from, so nothing is built or published")
        return 0
    dist, evidence_db, feed = inputs(settings, work)
    out = work / "out"
    shutil.rmtree(out, ignore_errors=True)
    published, entries, test_hashes, stats, built = build_files(settings, dist, evidence_db, feed, community, live, out, work, kind)
    same_build_twice(published, work / "shards", built)

    new = sqlite3.connect(f"file:{published}?mode=ro", uri=True)
    previous = sqlite3.connect(live.catalog(work / "live.db")) if live.payload else None
    # A dry run with no evidence file (anyone without it) has only the catalog's and the community's tags and counts, so against the live
    # version they fall. It says what it didn't enforce and goes on; a real run keeps both gates.
    unchecked = {"tags", "counts"} - set(args.accept) if args.dry_run and evidence_db is None and previous is not None else set()
    let_through = gates.validate(new, previous, set(args.accept) | unchecked)
    if unchecked and let_through:
        say(f"dry run with no evidence file, so these checks against the live version were not enforced: {'; '.join(let_through)}")
    for what in [] if unchecked else let_through:
        say(f"ACCEPTED by --accept: {what}")
    if let_through and held:
        held.remember("last_accept", json.dumps({"run": held.body["run"], "at": stamp(settings.now), "what": let_through}))
    gates.leak_scan(new)
    if community:
        gates.community(new, community["mirror"])
    say("gates 1 and 2 passed: formats, counts, tags, leak scan" + (", community" if community else ""))

    # Shards that a rollback went back from are not published again until they change. New evidence alone does not lift this: the hold is on the
    # shards that differed between the broken build and the earlier one, so a rebuilt core that is still broken is refused however the evidence moved.
    barred = set(json.loads(held.recall("rolled_back") or "[]")) if held else set()
    again = sorted(name for name, e in entries.items() if e["h"] in barred)
    if again:
        if "rollback" not in args.accept:
            raise gates.Stop(f"shard(s) {', '.join(again)} are exactly what was rolled back (the live files were broken); fix the cause so they change, or look and run once with --accept rollback")
        let_through.append(f"rollback hold on {', '.join(again)}")
        if held:
            held.remember("last_accept", json.dumps({"run": held.body["run"], "at": stamp(settings.now), "what": let_through}))
            say(f"ACCEPTED by --accept: rollback hold on {', '.join(again)}")

    # Gate 3: nothing changed, and the pointer is recent enough: stop.
    apps = json.loads((HERE / "apps.json").read_text())
    unchanged = live.payload and all(live.payload["shards"].get(n) == e for n, e in entries.items()) and set(live.payload["shards"]) == set(entries)
    unchanged = unchanged and live.payload["apps"] == apps and (live.payload["apiBase"], live.payload["shardBase"]) == (api_base, files_base)
    unchanged = unchanged and live.payload.get("planBase") == settings.plan_base
    if unchanged and (gone := models.missing_on_host(models_manifest(settings), files_base, cloud.status)):
        unchanged = False
        say(f"{len(gone)} speech model parts are not served by the files host: publishing to put them back")
    aged = live.payload and settings.now - datetime.strptime(live.payload["data"], "%Y-%m-%dT%H:%M:%SZ").replace(tzinfo=timezone.utc) > timedelta(days=RESIGN_DAYS)
    if unchanged and not aged and args.rescue_seq is None and not getattr(args, "bundle", None):
        remember_inputs(work, kind, made_from, live.payload["seq"], live.payload["shards"])
        say(f"Publisher {kind}: no shard changed, so nothing is published")
        return 0

    # Gate 4: a client builds a catalog from exactly these shards.
    unpacked, todo = {}, []
    for name, entry in entries.items():
        file = out / "s" / entry["h"]
        if name == "evidence" and not file.exists():  # the live full shard, which a delta applies over
            unpacked[name] = live.shard(name)
            continue
        unpacked[name] = work / "unpacked" / f"{name}.db"
        unpacked[name].parent.mkdir(exist_ok=True)
        todo.append((file, unpacked[name]))
    with ThreadPoolExecutor(os.cpu_count() or 1) as pool:
        list(pool.map(lambda job: shards.unpack(job[0].read_bytes(), job[1]), todo))
    shards.apply_all(unpacked, work / "client.db")
    gates.canary(published, work / "client.db")
    say("gate 4 passed: a client built from these shards gets the published rows")

    seq = args.rescue_seq if args.rescue_seq is not None else max(live.payload["seq"] if live.payload else 0, known) + 1
    if args.rescue_seq is not None:
        say(f"RESCUE: publishing seq {seq} signed by {key_id}; every app that accepts it takes {seq} as its floor")
    payload = payload_of(settings, schema, seq, entries, apps, (api_base, files_base), commit_of(settings))
    inventory = {f"/s/{e['h']}": (e["h"], e["bytes"], out / "s" / e["h"]) for e in entries.values() if (out / "s" / e["h"]).exists()}
    for h in test_hashes:
        inventory[f"/t/{h}"] = (h, (out / "t" / h).stat().st_size, out / "t" / h)
    kept = 0
    if live.payload:
        for path, (h, size) in live.files().items():
            if path not in inventory:
                inventory[path] = (h, size, f"{live.payload['shardBase']}{path}")
                kept += 1
    inventory.update(model_files(settings, files_base))
    gates.sizes({p: s for p, (_, s, _) in inventory.items()}, len(inventory) + 1)
    say(f"files: {len(inventory)} ({kept} kept from the live version), {sum(s for _, s, _ in inventory.values()) / 1e6:.0f} MB; shards {sum(e['bytes'] for e in entries.values()) / 1e6:.1f} MB")

    signed = pointer.sign(payload, key_id, seed) if seed else None
    if signed:
        body = pointer.pointer_bytes(signed)
        target = out / pointer_path
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(body)
        check_pointer(target)
    if getattr(args, "bundle", None) and args.dry_run:
        # The app's bundle: the signed pointer and every shard, written whether or not anything changed, into a folder that is
        # made beside the target and moved in only when it is complete.
        if not signed:
            raise gates.Stop("--bundle needs a signed pointer: set OPENGRIND_SIGNING_KEY or OPENGRIND_SIGNING_KEYCHAIN")
        target = Path(args.bundle)
        building = target.with_name(target.name + ".building")
        shutil.rmtree(building, ignore_errors=True)
        building.mkdir(parents=True)
        shutil.copy(out / pointer_path, building / "latest.json")
        for name, entry in entries.items():
            source = out / "s" / entry["h"]
            if not source.exists():
                shutil.rmtree(building, ignore_errors=True)
                raise gates.Stop(f"--bundle needs every shard built here; {name} was left to the live copy. Use --kind manual or weekly")
            shutil.copy(source, building / entry["h"])
        shutil.rmtree(target, ignore_errors=True)
        building.rename(target)
        say(f"bundle: seq {seq} signed by {key_id}, {len(entries)} shards -> {target}")
        return 0
    if args.dry_run:
        say(f"dry run: would publish seq {seq} with {len(entries)} shards" + (f", signed by {key_id}" if signed else ", unsigned (no key set)"))
        return 0

    # Lease again, then the live pointer once more: if it moved since this run began, someone else published.
    held.renew()
    if lost():
        raise gates.Stop(f"the lease was lost during the run: {lost()[0]}")
    again = Live(files_base, schema, server["pointerKeys"], work / "live")
    if (again.payload or {}).get("seq") != (live.payload or {}).get("seq"):
        raise gates.Stop("the live pointer changed while this run was building; stopping so the next run starts clean")
    files = {path: {"hash": h, "size": size, "source": source, "type": "application/octet-stream"} for path, (h, size, source) in inventory.items()}
    files["/" + pointer_path] = {"hash": model.file_hash(body), "size": len(body), "source": body, "type": "application/json"}
    headers = HEADERS.format(pointer=pointer_path)
    if files_first(settings, cl, live, files, pointer_path, headers):
        held.renew()
        if lost():
            raise gates.Stop(f"the lease was lost during the run: {lost()[0]}")
    try:
        cl.deploy(settings.worker, files, headers, say)
    except cloud.AfterLive as e:  # the version is live: read it back all the same
        say(f"warning: {e}")
    say(f"deployed seq {seq}")
    held.remember("last_seq", seq)
    # What --rollback goes back to: the version this one replaced, or nothing after a first publish (an older one would be too old to trust).
    held.remember("previous_payload", json.dumps(live.payload, sort_keys=True) if live.payload else "")
    held.remember("rolled_back", "[]")
    (work / INPUTS).unlink(missing_ok=True)
    result = smoke(settings, cl, files_base, pointer_path, body, entries["core"], live, server, key_id, seed, files, headers, held)
    if result == 0:
        remember_inputs(work, kind, made_from, seq, payload["shards"])
    return result


def files_first(settings, cl, live, files, pointer_path, headers):
    """Serves the new files under the pointer that is live now, and waits for them to reach every edge. True if it had to.

    A deploy is all or none, but not everywhere at once: for a minute or two one edge server has the new version and the next still
    has the old one. An app that read the new pointer from the first and asked the second for a new shard got a 404, and said it
    couldn't update. The speech model parts don't count: no pointer names them."""
    if not live.pointer:
        return False
    had = live.files()
    new = [path for path in files if path != "/" + pointer_path and not path.startswith("/m/") and path not in had]
    if not new:
        return False
    body = pointer.pointer_bytes(live.pointer)
    ahead = {**files, "/" + pointer_path: {"hash": model.file_hash(body), "size": len(body), "source": body, "type": "application/json"}}
    try:
        cl.deploy(settings.worker, ahead, headers, say)
    except cloud.AfterLive as e:
        say(f"warning: {e}")
    say(f"{len(new)} new files are up under the live pointer; the new pointer follows in {SPREAD_SECONDS} s")
    time.sleep(SPREAD_SECONDS)
    return True


def model_files(settings, files_base):
    """The speech model parts every deploy keeps: formats/models.json names them, so a deploy that left them out would drop them."""
    return models.inventory(models_manifest(settings), models.cache_dir(settings.work), files_base, cloud.fetch)


def models_manifest(settings):
    return models.load(settings.test_only("OPENGRIND_MODELS_JSON") or models.MANIFEST)


def models_only(settings, cl, files_base, pointer_path, schema, server, held):
    """Deploys the live version again with the speech model files added and nothing else changed: the same signed pointer, the same shards."""
    work = settings.work
    live = Live(files_base, schema, server["pointerKeys"], work / "live")
    if not live.payload:
        raise gates.Stop("no pointer is live, so there is no version to add the model files to")
    body = cloud.fetch(f"{files_base}/{pointer_path}")
    if body is None or json.loads(body) != live.pointer:
        raise gates.Stop("the live pointer changed while it was being read; run again")
    inventory = {path: (h, size, f"{live.payload['shardBase']}{path}") for path, (h, size) in live.files().items()}
    inventory.update(model_files(settings, files_base))
    gates.sizes({p: s for p, (_, s, _) in inventory.items()}, len(inventory) + 2)
    files = {path: {"hash": h, "size": size, "source": source, "type": "application/octet-stream"} for path, (h, size, source) in inventory.items()}
    files["/" + pointer_path] = {"hash": model.file_hash(body), "size": len(body), "source": body, "type": "application/json"}
    say(f"files: {len(files)}, {sum(f['size'] for f in files.values()) / 1e6:.0f} MB, the live pointer seq {live.payload['seq']} unchanged")
    held.renew()
    try:
        cl.deploy(settings.worker, files, HEADERS.format(pointer=pointer_path), say)
    except cloud.AfterLive as e:
        say(f"warning: {e}")
    served = cloud.fetch(f"{files_base}/{pointer_path}")
    if served != body:
        say("Publisher stopped: the edge doesn't serve the same pointer after the deploy")
        return 2
    gone = models.missing_on_host(models_manifest(settings), files_base, cloud.status)
    if gone:
        say(f"Publisher stopped: {len(gone)} model parts are not served after the deploy")
        return 2
    say("models deployed: the pointer is the same and every model part is served")
    return 0


def version_key(text):
    return tuple(int(x) for x in str(text).split("."))


def merged_apps(live, current):
    """Per platform, the higher min and latest of two app tables; everything else (update address, notes) from `current`."""
    out = {}
    for platform, entry in current.items():
        entry = dict(entry)
        for field in ("min", "latest"):
            other = (live.get(platform) or {}).get(field)
            if other and field in entry:
                try:
                    entry[field] = max(entry[field], other, key=version_key)
                except ValueError:
                    pass
        out[platform] = entry
    return out


def rollback(settings, schema, pointer_path, cl, key_id, seed, files_base, held, server):
    """Puts the version before the live one back, under a higher seq (an app never accepts a lower one).
    It takes the lease like any publish, checks that every shard of the earlier version is still on the host and still matches its
    hash, and that a client can build a catalog from them. If any of that fails it changes nothing."""
    work = settings.work
    earlier_text = held.recall("previous_payload")
    if not earlier_text:
        raise gates.Stop("no earlier version is recorded, so there is nothing to go back to")
    earlier_payload = json.loads(earlier_text)
    live_seq, live_shards, live_apps = 0, None, {}
    body = cloud.fetch(f"{files_base}/{pointer_path}")  # read loosely: the live pointer may be the thing that is broken
    if body:
        try:
            live_payload = json.loads(json.loads(body)["payload"])
            live_seq, live_shards, live_apps = int(live_payload["seq"]), live_payload["shards"], live_payload.get("apps") or {}
        except (ValueError, KeyError, TypeError):
            pass
    if live_shards == earlier_payload["shards"]:
        say("rollback: the live version already has the earlier version's files; nothing to do")
        return 0
    earlier = Live.from_payload(earlier_payload, work / "earlier")
    inventory = {path: (h, size, f"{earlier_payload['shardBase']}{path}") for path, (h, size) in earlier.files().items()}  # fetches and checks every shard
    earlier.catalog(work / "earlier.db")
    # The version is judged the way the smoke test judges what is live: pages against the schema, tests files there and matching their hash.
    # Two publishes between smokes make "the version before" a broken one too; putting that back would swap one broken version for another.
    import random
    db = sqlite3.connect(f"file:{work / 'earlier.db'}?mode=ro", uri=True)
    try:
        _, rows = clientcheck.read_questions(db)
        clientcheck.open_questions(db, rows, random.Random(os.urandom(8)).sample(rows, min(50, len(rows))), earlier_payload["shardBase"], 10, cloud.fetch)
    except clientcheck.ClientBroken as e:
        raise gates.Stop(f"the earlier version is not sound either, so it is not put back: {e}") from None
    inventory.update(model_files(settings, files_base))
    gates.sizes({p: s for p, (_, s, _) in inventory.items()}, len(inventory) + 1)
    seq = max(live_seq, int(held.recall("last_seq") or 0)) + 1
    payload = dict(earlier_payload)
    # `data` stays the earlier build's date on purpose: it says how old the data is. `apps` is the current minimum and latest app versions (a
    # rollback of files must never lower a raised minimum): per platform, the higher of the live pointer's and apps.json's.
    payload["apps"] = merged_apps(live_apps, json.loads((HERE / "apps.json").read_text()))
    payload["seq"] = seq
    payload["expires"] = stamp(settings.now + timedelta(days=EXPIRES_DAYS))
    payload = with_plan_base(payload, settings.plan_base)
    back = pointer.pointer_bytes(pointer.sign(payload, key_id, seed))
    target = work / "out" / pointer_path
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(back)
    check_pointer(target)
    held.renew()
    files = {path: {"hash": h, "size": size, "source": source, "type": "application/octet-stream"} for path, (h, size, source) in inventory.items()}
    files["/" + pointer_path] = {"hash": model.file_hash(back), "size": len(back), "source": back, "type": "application/json"}
    headers = HEADERS.format(pointer=pointer_path)
    try:
        cl.deploy(settings.worker, files, headers, say)
    except cloud.AfterLive as e:
        say(f"warning: {e}")
    held.remember("last_seq", seq)
    if live_shards:
        held.remember("rolled_back", json.dumps(sorted(e["h"] for n, e in live_shards.items() if earlier_payload["shards"].get(n) != e)))
    say(f"rolled back: the files of seq {earlier_payload['seq']} are live again under seq {seq}")
    nothing = types.SimpleNamespace(payload=None, pointer=None)
    return smoke(settings, cl, files_base, pointer_path, back, earlier_payload["shards"]["core"], nothing, server, key_id, seed, files, headers, held)


def smoke(settings, cl, base, pointer_path, body, core, live, server, key_id, seed, files, headers, held):
    """Gate 7: read the pointer and a file back from the edge. If they are wrong, publish the last good files under a higher seq."""
    import time
    problem = None
    for _ in range(12):
        got = cloud.fetch(f"{base}/{pointer_path}")
        if got == body:
            break
        time.sleep(5)
    else:
        problem = "the edge doesn't serve the pointer that was just deployed"
    if not problem:
        # A file just uploaded can take a moment to reach every edge, as the pointer can: ask again before calling it broken.
        for _ in range(12):
            shard = cloud.fetch(f"{base}/s/{core['h']}")
            if shard is not None and model.file_hash(shard) == core["h"]:
                break
            time.sleep(5)
        else:
            problem = "the core shard read back from the edge doesn't match its hash"
    if not problem:
        say("smoke test passed: the edge serves the new pointer and its core shard")
        return 0
    if not (live.payload and live.pointer):
        say(f"Publisher stopped: {problem}, and there is no earlier version to go back to")
        return 2
    # The files go back; the plan's address stays what publisher.json says today, so a plan taken out isn't opened again.
    payload = with_plan_base(dict(live.payload), settings.plan_base)
    payload["seq"] = json.loads(json.loads(body)["payload"])["seq"] + 1
    payload["expires"] = stamp(settings.now + timedelta(days=EXPIRES_DAYS))
    back = pointer.pointer_bytes(pointer.sign(payload, key_id, seed))
    files["/" + pointer_path] = {"hash": model.file_hash(back), "size": len(back), "source": back, "type": "application/json"}
    cl.deploy(settings.worker, files, headers, say)
    held.remember("last_seq", payload["seq"])
    held.remember("rolled_back", json.dumps(sorted(e["h"] for n, e in json.loads(json.loads(body)["payload"])["shards"].items() if live.payload["shards"].get(n) != e)))
    say(f"Publisher stopped: {problem}. Went back to the last good files under seq {payload['seq']}.")
    return 2


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--kind", choices=["hourly", "daily", "weekly", "manual"], default="manual")
    parser.add_argument("--dry-run", action="store_true")
    parser.add_argument("--accept", action="append", default=[], choices=["counts", "tags", "missing", "rollback"], help="let one run past a gate that stopped it, after looking at why; it is logged and kept in the lease database")
    parser.add_argument("--no-community", action="store_true", help="publish without a community database, when there is none")
    parser.add_argument("--bundle", metavar="DIR", help="with --dry-run: write the signed pointer and every shard into DIR (even when nothing changed) for the app to carry; a dry run's seq is one past the live one, so a release bundle is the live set instead")
    parser.add_argument("--setup", action="store_true", help="make the lease database, once")
    parser.add_argument("--models", action="store_true", help="deploy the live version again with the speech model files (formats/models.json) added; nothing else changes")
    parser.add_argument("--rollback", action="store_true", help="put the version before the live one back under a higher seq; the smoke test does this when the live files are broken")
    parser.add_argument("--rescue-seq", type=int, help="publish this seq, signed by the rescue key: the only way to lower the floor")
    args = parser.parse_args()
    if args.no_community:
        os.environ["OPENGRIND_NO_COMMUNITY"] = "1"
    try:
        sys.exit(run(args))
    except (gates.Stop, cloud.CloudError, leases.Held) as e:
        say(f"Publisher {args.kind} stopped: {e}")
        sys.exit(1)


if __name__ == "__main__":
    main()
