"""Fails when a change reaches only one of the apps (docs/two-apps.md).

    python3 jobs/check-parity/check_parity.py            the check: run by local.sh check
    python3 jobs/check-parity/check_parity.py --status   how far the port has got, per Mac source folder
    python3 jobs/check-parity/check_parity.py --sync     write every copy in parity.json from its source (local.sh sync)

What it holds is in parity.json. The message it prints is read by an agent, so it says what to do.
"""
import json, re, subprocess, sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TRAILER = re.compile(r"^Parity: (mac|windows|linux) only, \S.*$", re.M)

MAC_SRC = re.compile(r"^mac/Sources/OpenGrind(\w+)/(.+/)?([^/]+)\.swift$")
MAC_TEST = re.compile(r"^mac/Tests/OpenGrind(\w+)Tests/(.+/)?([^/]+)\.swift$")
WIN_SRC = re.compile(r"^windows/OpenGrind\.(\w+)/(.+/)?([^/]+?)(\.xaml\.cs|\.xaml|\.cs)$")
WIN_TEST = re.compile(r"^windows/OpenGrind\.(\w+)\.Tests/(.+/)?([^/]+?)(\.xaml\.cs|\.xaml|\.cs)$")
LIN_SRC = re.compile(r"^linux/OpenGrind\.(\w+)/(.+/)?([^/]+?)\.cs$")
LIN_TEST = re.compile(r"^linux/OpenGrind\.(\w+)\.Tests/(.+/)?([^/]+?)\.cs$")


def glob_regex(pattern):
    out, i = "", 0
    while i < len(pattern):
        if pattern.startswith("**/", i):
            out += "(?:.*/)?"
            i += 3
        elif pattern.startswith("**", i):
            out += ".*"
            i += 2
        elif pattern[i] == "*":
            out += "[^/]*"
            i += 1
        elif pattern[i] == "?":
            out += "[^/]"
            i += 1
        else:
            out += re.escape(pattern[i])
            i += 1
    return re.compile("^" + out + "$")


def matches(path, globs):
    return any(glob_regex(g).match(path) for g in globs)


def load_config(root):
    return json.loads((Path(root) / "parity.json").read_text())


def linux_linked_windows_files(root):
    """Pure Windows C# files linked directly into linux/OpenGrind.App/OpenGrind.App.csproj (parsed via XML so comments are ignored)."""
    csproj = Path(root) / "linux/OpenGrind.App/OpenGrind.App.csproj"
    if not csproj.is_file():
        return set()
    try:
        tree = ET.fromstring(csproj.read_text())
    except ET.ParseError:
        return set()
    linked = set()
    for elem in tree.iter():
        tag = elem.tag.split("}")[-1]
        if tag != "Compile":
            continue
        inc = elem.attrib.get("Include", "").replace("\\", "/")
        if inc.startswith("../../windows/OpenGrind.App/") and inc.endswith(".cs"):
            linked.add(inc[len("../../"):])
    return linked


def has_linux_app(root):
    return (Path(root) / "linux/OpenGrind.App").is_dir()


def twin_paths(path):
    """(side, [candidate twin paths]) for a path that has a twin by name, else None. side is the side `path` is on."""
    m = MAC_SRC.match(path)
    if m:
        mod, rel, name = m.groups()
        base = f"windows/OpenGrind.{mod}/{rel or ''}{name}"
        return "mac", [base + ".cs", base + ".xaml", base + ".xaml.cs"]
    m = MAC_TEST.match(path)
    if m:
        mod, rel, name = m.groups()
        return "mac", [f"windows/OpenGrind.{mod}.Tests/{rel or ''}{name}.cs"]
    m = WIN_TEST.match(path)
    if m:
        mod, rel, name, _ = m.groups()
        return "windows", [f"mac/Tests/OpenGrind{mod}Tests/{rel or ''}{name}.swift"]
    m = WIN_SRC.match(path)
    if m:
        mod, rel, name, _ = m.groups()
        return "windows", [f"mac/Sources/OpenGrind{mod}/{rel or ''}{name}.swift"]
    m = LIN_TEST.match(path)
    if m:
        mod, rel, name = m.groups()
        return "linux", [f"mac/Tests/OpenGrind{mod}Tests/{rel or ''}{name}.swift"]
    m = LIN_SRC.match(path)
    if m:
        mod, rel, name = m.groups()
        return "linux", [f"mac/Sources/OpenGrind{mod}/{rel or ''}{name}.swift"]
    return None


def side_of(path):
    found = twin_paths(path)
    return found[0] if found else None


def peer_groups(path, root, linked):
    """List of peer candidate-path groups that must stay in sync with `path`."""
    linux_active = has_linux_app(root)
    m = MAC_SRC.match(path)
    if m:
        mod, rel, name = m.groups()
        rel = rel or ""
        win_base = f"windows/OpenGrind.{mod}/{rel}{name}"
        groups = [[win_base + ".cs", win_base + ".xaml", win_base + ".xaml.cs"]]
        if mod == "App" and linux_active:
            lin_cs = f"linux/OpenGrind.App/{rel}{name}.cs"
            win_cs = win_base + ".cs"
            groups.append([win_cs, lin_cs] if win_cs in linked else [lin_cs])
        return groups
    m = MAC_TEST.match(path)
    if m:
        mod, rel, name = m.groups()
        return [[f"windows/OpenGrind.{mod}.Tests/{rel or ''}{name}.cs"]]
    m = WIN_TEST.match(path)
    if m:
        mod, rel, name, _ = m.groups()
        return [[f"mac/Tests/OpenGrind{mod}Tests/{rel or ''}{name}.swift"]]
    m = WIN_SRC.match(path)
    if m:
        mod, rel, name, _ = m.groups()
        rel = rel or ""
        groups = [[f"mac/Sources/OpenGrind{mod}/{rel}{name}.swift"]]
        if mod == "App" and linux_active and path not in linked:
            win_cs = f"windows/OpenGrind.App/{rel}{name}.cs"
            if win_cs not in linked:
                groups.append([f"linux/OpenGrind.App/{rel}{name}.cs"])
        return groups
    m = LIN_TEST.match(path)
    if m:
        mod, rel, name = m.groups()
        return [[f"mac/Tests/OpenGrind{mod}Tests/{rel or ''}{name}.swift"]]
    m = LIN_SRC.match(path)
    if m:
        mod, rel, name = m.groups()
        rel = rel or ""
        win_base = f"windows/OpenGrind.{mod}/{rel}{name}"
        return [
            [f"mac/Sources/OpenGrind{mod}/{rel}{name}.swift"],
            [win_base + ".cs", win_base + ".xaml", win_base + ".xaml.cs"],
        ]
    return []


def mac_side(path):
    """The Mac path a file belongs to, to ask whether its folder is twinned."""
    found = twin_paths(path)
    if not found:
        return None
    side, cands = found
    return path if side == "mac" else cands[0]


def git(root, *args):
    return subprocess.run(["git", *args], cwd=root, capture_output=True, text=True)


def merge_base(root):
    for ref in ("origin/main", "main"):
        r = git(root, "merge-base", "HEAD", ref)
        if r.returncode == 0 and r.stdout.strip():
            return r.stdout.strip()
    return None


def changed_files(root, base):
    r = git(root, "diff", "--name-only", "--no-renames", base)
    if r.returncode != 0:
        raise RuntimeError(f"git diff failed for base '{base}': {r.stderr.strip()}")
    names = set(r.stdout.split("\n"))
    untracked = git(root, "ls-files", "-o", "--exclude-standard")
    if untracked.returncode == 0:
        names |= set(untracked.stdout.split("\n"))
    return {n for n in names if n}


def excused(root, base, path, side=None):
    """True only if a commit touching `path` carries a `Parity: <side> only, <reason>` trailer matching `path`'s own side."""
    log = git(root, "log", f"{base}..HEAD", "--format=%B%x00", "--", path).stdout
    expected_side = side or side_of(path)
    for m in TRAILER.finditer(log):
        if expected_side is None or m.group(1) == expected_side:
            return True
    return False


def at_base(root, base, path):
    """Whether the file was already there at the base: one that wasn't is added in the range."""
    return git(root, "cat-file", "-e", f"{base}:{path}").returncode == 0


def exists(root, path):
    return (Path(root) / path).is_file()


def copy_pairs(root, c):
    """(source, copy) relative paths of one `copies` entry: the file itself, or every file under a folder."""
    src = Path(root) / c["source"]
    if not src.is_dir():
        return [(c["source"], c["copy"])]
    dst = Path(root) / c["copy"]
    # What Python and Finder leave behind (git ignores it) is neither a source nor a copy: check's py_compile writes a .pyc here.
    junk = lambda f: "__pycache__" in f.parts or f.name == ".DS_Store"
    names = {f.relative_to(src).as_posix() for f in src.rglob("*") if f.is_file() and not junk(f)}
    if dst.is_dir():
        names |= {f.relative_to(dst).as_posix() for f in dst.rglob("*") if f.is_file() and not junk(f)}
    return [(f"{c['source']}/{n}", f"{c['copy']}/{n}") for n in sorted(names)]


def check_copies(root, config):
    errors = []
    for c in config.get("copies", []):
        if not (Path(root) / c["source"]).exists():
            errors.append(f"{c['source']} is missing (it is the source of {c['copy']}).")
            continue
        for source, copy in copy_pairs(root, c):
            src, dst = Path(root) / source, Path(root) / copy
            if not src.is_file():
                errors.append(f"{copy} is not in {c['source']}: add it there or delete it, then run jobs/local/local.sh sync")
            elif not dst.is_file() or src.read_bytes() != dst.read_bytes():
                errors.append(f"{copy} differs from {source}: edit {source}, then run jobs/local/local.sh sync")
    return errors


def check_changes(root, config, base):
    twinned = config.get("twinned", [])
    skip = config.get("macOnly", []) + config.get("windowsOnly", []) + config.get("linuxOnly", [])
    linked = linux_linked_windows_files(root)
    try:
        changed = changed_files(root, base)
    except RuntimeError as exc:
        return [str(exc)]
    one_sided, no_twin = [], []
    seen_one, seen_missing = set(), set()
    for path in sorted(changed):
        if matches(path, skip):
            continue
        mac = mac_side(path)
        if not mac or not matches(mac, twinned):
            continue
        path_side = side_of(path)
        groups = peer_groups(path, root, linked)
        for cands in groups:
            if all(matches(c, skip) for c in cands):
                continue
            present = [c for c in cands if exists(root, c)]
            if not present:
                if exists(root, path):
                    key = (path, tuple(cands))
                    if key not in seen_missing:
                        seen_missing.add(key)
                        no_twin.append((path, cands))
                continue
            if any(c in changed for c in cands):
                continue
            # Added in the range while its twin is there and unchanged: a new port of that file, not a change to one side.
            if not at_base(root, base, path):
                continue
            if excused(root, base, path, path_side):
                continue
            key = (path, tuple(present))
            if key not in seen_one:
                seen_one.add(key)
                one_sided.append((path, present))
    errors = []
    if one_sided:
        lines = ["These files changed, but their twin in another app did not:"]
        lines += [f"  {p}  ->  {' or '.join(t)}" for p, t in one_sided]
        errors.append("\n".join(lines))
    if no_twin:
        lines = ["These files have no twin yet; create one at one of these paths, same name:"]
        lines += [f"  {p}  ->  {' or '.join(t)}" for p, t in no_twin]
        errors.append("\n".join(lines))
    if errors:
        errors.append("Port each change the same way (docs/two-apps.md). If one can't apply to another app, "
                      "end its commit with: Parity: mac only, <why>  (or: Parity: windows only, <why> / Parity: linux only, <why>)")
    return errors


def run_check(root, base=None):
    config = load_config(root)
    errors = check_copies(root, config)
    if config.get("twinned"):
        base = base or merge_base(root)
        if base is None:
            errors.append("No merge base with origin/main or main; run git fetch origin and try again.")
        else:
            errors += check_changes(root, config, base)
    return errors


def status(root):
    config = load_config(root)
    skip = config.get("macOnly", [])
    linked = linux_linked_windows_files(root)
    linux_active = has_linux_app(root)
    folders = {}
    top = Path(root) / "mac/Sources"
    for f in sorted(top.rglob("*.swift")) if top.is_dir() else []:
        rel = f.relative_to(root).as_posix()
        if matches(rel, skip):
            continue
        found = twin_paths(rel)
        if not found:
            continue
        parts = rel.split("/")  # mac, Sources, OpenGrindX, [folder], file
        key = "/".join(parts[2:4]) if len(parts) > 4 else parts[2]
        have, total = folders.get(key, (0, 0))
        ok = any(exists(root, c) for c in found[1])
        if ok and linux_active and parts[2] == "OpenGrindApp":
            m = MAC_SRC.match(rel)
            _, sub, name = m.groups()
            sub = sub or ""
            win_cs = f"windows/OpenGrind.App/{sub}{name}.cs"
            lin_cs = f"linux/OpenGrind.App/{sub}{name}.cs"
            ok = exists(root, lin_cs) or win_cs in linked
        folders[key] = (have + ok, total + 1)
    lines = []
    for key, (have, total) in sorted(folders.items()):
        enforced = matches(f"mac/Sources/{key}/x.swift", config.get("twinned", []))
        lines.append(f"{key}: {have}/{total} twinned" + (" (enforced)" if enforced else ""))
    lines.append(f"total: {sum(h for h, _ in folders.values())}/{sum(t for _, t in folders.values())} twinned")
    return lines


def sync(root):
    for c in load_config(root).get("copies", []):
        for source, copy in copy_pairs(root, c):
            src, dst = Path(root) / source, Path(root) / copy
            if not src.is_file():
                dst.unlink()
                print(f"removed {copy}")
                continue
            if dst.is_file() and dst.read_bytes() == src.read_bytes():
                continue
            dst.parent.mkdir(parents=True, exist_ok=True)
            dst.write_bytes(src.read_bytes())
            print(f"wrote {copy}")


def main(argv):
    if "--status" in argv:
        print("\n".join(status(ROOT)))
        return 0
    if "--sync" in argv:
        sync(ROOT)
        return 0
    base = argv[argv.index("--base") + 1] if "--base" in argv else None
    errors = run_check(ROOT, base)
    if errors:
        print("The apps are out of step:\n" + "\n\n".join(errors))
        return 1
    print(f"parity ok ({len(load_config(ROOT).get('twinned', []))} twinned folders enforced)")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
