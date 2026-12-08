"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

NAMES = ["a", "b", "c"]


def big_forest(rng):
    # Three one-letter names and depth at most 9 give many repeated shapes, so many folders match.
    paths = []
    seen = set()
    made = []
    while len(paths) < 20000:
        if not made or rng.int(0, 4) == 0:
            parent = ()
        else:
            parent = made[rng.int(0, len(made) - 1)]
        if len(parent) >= 9:
            parent = ()
        path = parent + (NAMES[rng.int(0, 2)],)
        if path in seen:
            continue
        seen.add(path)
        made.append(path)
        paths.append(list(path))
    return {"paths": paths}


def deep_twin(rng):
    # Two chains of 400 folders. Each chain is a copy of the other, so both top folders are deleted.
    paths = []
    for root in ("left", "right"):
        path = [root]
        paths.append(list(path))
        for _ in range(399):
            path = path + ["k"]
            paths.append(list(path))
    return {"paths": paths}


def copies_of_one(rng):
    # 500 copies of the same small tree under different two-letter names.
    letters = "abcdefghijklmnopqrstuvwxyz"
    names = [a + b for a in letters for b in letters]
    paths = []
    for root in rng.sample(names, 500):
        paths += [[root], [root, "p"], [root, "p", "q"], [root, "r"]]
    return {"paths": paths}
