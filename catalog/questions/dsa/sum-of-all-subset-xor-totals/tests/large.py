"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 12


def twelve_random(rng):
    return {"nums": [rng.int(1, 20) for _ in range(LIMIT)]}


def twelve_low(rng):
    # Only three distinct values, so many elements repeat.
    return {"nums": [rng.int(1, 3) for _ in range(LIMIT)]}


def twelve_top(rng):
    # Every element at the upper limit.
    return {"nums": [20] * LIMIT}
