"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
TOP = 50_000


def random_row(rng):
    return {"nums": [rng.int(0, TOP) for _ in range(N)]}


def long_fall_then_peak(rng):
    # Every value falls from the top, then the last one matches the first: only the two ends make a ramp.
    return {"nums": [TOP - i for i in range(N - 1)] + [TOP]}


def shuffled_distinct(rng):
    # Every value different, in random order: no ties to lean on.
    return {"nums": rng.sample(list(range(TOP + 1)), N)}
