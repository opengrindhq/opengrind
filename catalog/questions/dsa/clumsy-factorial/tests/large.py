"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_limit(rng):
    # The largest allowed n.
    return {"n": 10000}


def just_below_top(rng):
    return {"n": 9999}


def mid_range(rng):
    # Somewhere in the upper half, away from the two fixed inputs above.
    return {"n": rng.int(5000, 9000)}
