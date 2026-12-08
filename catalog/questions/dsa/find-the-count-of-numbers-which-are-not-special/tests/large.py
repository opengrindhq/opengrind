"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def whole_range(rng):
    return {"l": 1, "r": 10**9}


def random_range(rng):
    # A range of up to a million numbers, placed anywhere below the limit.
    low = rng.int(1, 10**9 - 10**6)
    return {"l": low, "r": low + rng.int(0, 10**6)}


def top_range(rng):
    return {"l": 10**9 - 99999, "r": 10**9}
