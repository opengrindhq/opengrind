"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_row(rng):
    return {"nums": [rng.int(-50_000, 50_000) for _ in range(N)]}


def descending_row(rng):
    # Values 50,000 down to 1 in reverse order: the worst case for insertion sort.
    return {"nums": [50_000 - i for i in range(N)]}


def extremes_row(rng):
    # Every value is one of the two limits, in a random order.
    return {"nums": [-50_000 if rng.int(0, 1) == 0 else 50_000 for _ in range(N)]}
