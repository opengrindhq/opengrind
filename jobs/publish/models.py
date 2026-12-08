#!/usr/bin/env python3
"""The speech model files OpenGrind hosts itself (the list is formats/models.json).

    python jobs/publish/models.py build [--dir DIR] [--only SET ...]   fetch each hosted file from its upstream, check size and SHA-256, cut it into
                                                                       parts of at most partBytes, and write the parts' hashes into the manifest
    python jobs/publish/models.py check [--dir DIR]                    the manifest is sound; with a folder, its parts are there and hash right

A part is served at /m/<hash> on the files Worker like any other file (the hash is formats/shards.json's fileHash), so the Publisher's deploy
names it and the next deploy keeps it. The parts are kept in DIR (default: OPENGRIND_MODELS_DIR, else <work folder>/models) so a deploy can upload
a part the edge doesn't hold; when it isn't there, the Publisher takes it from the live files host, and when that is gone too, builds it again from
the upstream file, which must still match its size and SHA-256.
"""
import argparse, hashlib, json, os, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
MANIFEST = ROOT / "formats" / "models.json"
MAX_PART = 26214400  # the hosting limit for one file (gates.MAX_FILE)


def say(*words):
    print(*words, flush=True)


def file_hash(data):
    return hashlib.sha256(data).hexdigest()[:32]


def load(path=MANIFEST):
    return json.loads(Path(path).read_text())


def hosted(manifest):
    return [f for f in manifest["files"] if f.get("parts")]


def cache_dir(work=None):
    env = os.environ.get("OPENGRIND_MODELS_DIR")
    return Path(env) if env else Path(work or os.environ.get("OPENGRIND_WORK") or ROOT / ".publish") / "models"


def problems(manifest):
    """What is wrong with the manifest itself (no network, no files)."""
    out, seen = [], set()
    part_bytes = manifest["partBytes"]
    if not 0 < part_bytes <= MAX_PART:
        out.append(f"partBytes {part_bytes} is not within the hosting limit {MAX_PART}")
    for f in manifest["files"]:
        key = (f["set"], f["name"])
        if key in seen:
            out.append(f"{key} is listed twice")
        seen.add(key)
        if "parts" in f:
            parts = f["parts"]
            if sum(p["bytes"] for p in parts) != f["size"]:
                out.append(f"{key}: the parts add up to {sum(p['bytes'] for p in parts)} bytes, the file is {f['size']}")
            if any(not 0 < p["bytes"] <= part_bytes for p in parts) or any(p["bytes"] != part_bytes for p in parts[:-1]):
                out.append(f"{key}: every part but the last must be exactly partBytes, and none may be larger")
        elif f.get("hosted", True):
            out.append(f"{key} has no parts and no 'why not' (set hosted false with a why)")
        elif not f.get("why"):
            out.append(f"{key} is not hosted and says no why")
    return out


def fetch(url, target):
    """One file by curl, resumable, into `target`; the file's SHA-256 is returned."""
    subprocess.run(["curl", "-sSL", "--fail", "--retry", "5", "--retry-delay", "3", "-C", "-", "-o", str(target), url], check=True)
    digest = hashlib.sha256()
    with open(target, "rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def cut(path, part_bytes, folder):
    """Writes the parts of `path` into `folder` (named by hash) and returns [{h, bytes}]."""
    parts = []
    with open(path, "rb") as handle:
        while chunk := handle.read(part_bytes):
            h = file_hash(chunk)
            (folder / h).write_bytes(chunk)
            parts.append({"h": h, "bytes": len(chunk)})
    return parts


def build_one(entry, part_bytes, folder):
    """Fetches `entry` from upstream and cuts it. Returns the parts. Raises when the file isn't the pinned one."""
    with tempfile.TemporaryDirectory(dir=folder) as scratch:
        target = Path(scratch) / "file"
        got = fetch(entry["upstream"], target)
        size = target.stat().st_size
        if size != entry["size"] or got != entry["sha256"]:
            raise SystemExit(f"{entry['set']}/{entry['name']}: upstream gave {size} bytes, SHA-256 {got}; the manifest pins {entry['size']}, {entry['sha256']}")
        return cut(target, part_bytes, folder)


def have_parts(entry, folder):
    return all((folder / p["h"]).exists() and (folder / p["h"]).stat().st_size == p["bytes"] for p in entry.get("parts", []))


def build(manifest, folder, only=()):
    folder.mkdir(parents=True, exist_ok=True)
    todo = [f for f in manifest["files"] if f.get("hosted", True) and (not only or f["set"] in only)]
    todo = [f for f in todo if not (f.get("parts") and have_parts(f, folder))]
    say(f"build: {len(todo)} of {len(manifest['files'])} files to fetch")

    def one(entry):
        parts = build_one(entry, manifest["partBytes"], folder)
        if entry.get("parts") and entry["parts"] != parts:
            raise SystemExit(f"{entry['set']}/{entry['name']}: cut into other parts than the manifest names")
        say(f"  {entry['set']}/{entry['name']}: {entry['size']} bytes, {len(parts)} parts")
        return entry, parts

    with ThreadPoolExecutor(4) as pool:
        for entry, parts in pool.map(one, todo):
            entry["parts"] = parts
    return manifest


def inventory(manifest, folder, base, fetch_live):
    """{"/m/<h>": (h, bytes, source)} for every hosted part, for the Publisher's deploy. `source` is called only for a part the edge doesn't hold."""
    out = {}
    for f in hosted(manifest):
        for p in f["parts"]:
            out[f"/m/{p['h']}"] = (p["h"], p["bytes"], part_source(manifest, f, p, folder, base, fetch_live))
    return out


def part_source(manifest, entry, part, folder, base, fetch_live):
    def read():
        path = folder / part["h"]
        if path.exists() and path.stat().st_size == part["bytes"]:
            return path.read_bytes()
        data = fetch_live(f"{base}/m/{part['h']}")
        if data is not None and len(data) == part["bytes"] and file_hash(data) == part["h"]:
            return data
        say(f"model part {part['h']} is on neither disk nor the host: fetching {entry['set']}/{entry['name']} again from its upstream")
        build_one(entry, manifest["partBytes"], folder)
        return path.read_bytes()
    return read


def missing_on_host(manifest, base, head):
    """The hosted parts the files host doesn't serve now (`head(url)` returns the status)."""
    urls = {f"{base}/m/{p['h']}": p for f in hosted(manifest) for p in f["parts"]}
    with ThreadPoolExecutor(8) as pool:
        codes = list(pool.map(head, urls))
    return [p["h"] for (url, p), code in zip(urls.items(), codes) if code != 200]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("command", choices=["build", "check"])
    parser.add_argument("--dir", type=Path)
    parser.add_argument("--only", action="append", default=[])
    args = parser.parse_args()
    manifest = load()
    folder = args.dir or cache_dir()
    if args.command == "build":
        build(manifest, folder, set(args.only))
        MANIFEST.write_text(json.dumps(manifest, indent=1, ensure_ascii=False) + "\n")
        say(f"wrote {MANIFEST}")
    bad = problems(manifest)
    if args.command == "check" and args.dir:
        bad += [f"{f['set']}/{f['name']}: parts missing or the wrong size in {folder}" for f in hosted(manifest) if not have_parts(f, folder)]
        bad += [f"{p['h']} doesn't hash to its name" for f in hosted(manifest) for p in f["parts"]
                if (folder / p["h"]).exists() and file_hash((folder / p["h"]).read_bytes()) != p["h"]]
    for line in bad:
        say("PROBLEM:", line)
    say(f"{len(hosted(manifest))} hosted files, {sum(len(f['parts']) for f in hosted(manifest))} parts, {sum(f['size'] for f in hosted(manifest)) / 1e6:.0f} MB")
    sys.exit(1 if bad else 0)


if __name__ == "__main__":
    main()
