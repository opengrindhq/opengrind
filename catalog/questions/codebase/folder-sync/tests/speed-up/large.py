"""Generators for the speed-up phase's large tests. Each takes the seeded `rng` (catalog/schema/rng.py)
and returns the calls and inputs of one test. Expected outputs come from running the reference, never
from here.

A tree looks like a shared drive: top folders, folders inside them, and many small files whose sizes
often repeat. Between the backup's snapshot and the working folder's, people delete, rename, move,
edit and touch files, and add new ones, some of them copies of files already there.
"""

T0 = 1730000000
EMPTY = "e3b0c442"


def print_of(rng):
    return f"{rng.int(0, 0xFFFFFFFF):08x}"


def text(files, spell=lambda path: path):
    """A snapshot's text from {path: (size, time, fingerprint)}, in a fixed order."""
    return "".join(f"{spell(p)} {s} {t} {f}\n" for p, (s, t, f) in sorted(files.items()))


def calls(*steps):
    out = {"calls": ["FolderSync"], "inputs": [[]]}
    for name, args in steps:
        out["calls"].append(name)
        out["inputs"].append(args)
    return out


def a_tree(rng, count):
    files = {}
    for i in range(count):
        size = 0 if rng.int(1, 60) == 1 else rng.int(1, 2500)
        files[f"p{rng.int(0, 59)}/q{rng.int(0, 19)}/f{i}.bin"] = (size, T0 - rng.int(0, 10**7), EMPTY if size == 0 else print_of(rng))
    return files


def a_day(rng, before, start):
    """The working folder after a day of changes to `before`; new files are numbered from `start`."""
    after = {}
    kept = sorted(before)
    for path in kept:
        size, time, fp = before[path]
        folder, _, name = path.rpartition("/")
        roll = rng.int(1, 100)
        if roll <= 6:
            continue                                                    # deleted
        elif roll <= 12:
            after[f"{folder}/g{name[1:]}"] = (size, time, fp)           # renamed in its folder
        elif roll <= 16:
            after[f"p{rng.int(0, 59)}/q{rng.int(0, 19)}/{name}"] = (size, time, fp)   # moved
        elif roll <= 21 and size:
            after[path] = (size, time, print_of(rng))                  # edited, same size and time
        elif roll <= 25 and size:
            after[path] = (size, time + 60, print_of(rng))             # edited, same size
        elif roll <= 30:
            after[path] = (rng.int(1, 2500), time + 60, print_of(rng)) # edited, new size
        elif roll <= 38:
            after[path] = (size, time + rng.int(1, 5000), fp)          # touched
        else:
            after[path] = (size, time, fp)
    for i in range(len(before) // 12):
        size, time, fp = before[kept[rng.int(0, len(kept) - 1)]] if rng.int(1, 3) == 1 else (rng.int(1, 2500), T0, print_of(rng))
        after.setdefault(f"p{rng.int(0, 59)}/n{rng.int(0, 9)}/h{start + i}.bin", (size, time, fp))
    return after


def big_tree(rng):
    """A drive of 18,000 files, a day of changes, then the next day's, then a backup that caught up."""
    target = a_tree(rng, 18000)
    first = a_day(rng, target, 0)
    second = a_day(rng, first, 10**6)
    upper = lambda path: "P3" + path[2:] if path.startswith("p3/") else path   # the working folder spells p3 as P3
    return calls(("load_target", [text(target)]), ("load_source", [text(first, upper)]), ("plan", []), ("fingerprints_read", []),
                 ("load_source", [text(second, upper)]), ("plan", []), ("fingerprints_read", []),
                 ("load_target", [text(first)]), ("plan", []), ("fingerprints_read", []))


def many_copies(rng):
    """4,500 projects that each hold the same licence file, all moved from projects/ to work/ at once."""
    licence = (1065, T0 - 10**6, "4c1ce0a5")
    target, source = {}, {}
    for i in range(4500):
        code = (rng.int(100, 90000), T0 - rng.int(0, 10**6), print_of(rng))
        target[f"projects/p{i}/LICENSE"] = licence
        target[f"projects/p{i}/main.c"] = code
        source[f"work/p{i}/main.c"] = code
        if i % 10 == 3:
            source[f"projects/p{i}/COPYING"] = licence
        elif i % 10 != 7:
            source[f"work/p{i}/LICENSE"] = licence
    return calls(("load_target", [text(target)]), ("load_source", [text(source)]), ("plan", []), ("fingerprints_read", []))
