"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_classes(rng):
    classes = []
    for _ in range(N):
        total = rng.int(1, 100000)
        classes.append([rng.int(1, total), total])
    return {"classes": classes, "extra_students": rng.int(1, 100000)}


def identical_classes(rng):
    return {"classes": [[1, 2] for _ in range(N)], "extra_students": N}


def small_totals(rng):
    classes = []
    for _ in range(N):
        total = rng.int(1, 3)
        classes.append([rng.int(1, total), total])
    return {"classes": classes, "extra_students": rng.int(50000, 100000)}
