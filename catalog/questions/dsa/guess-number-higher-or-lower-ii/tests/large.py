"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 200


def top_limit(rng):
    return {"n": LIMIT}


def high_random(rng):
    return {"n": rng.int(120, LIMIT - 1)}


def mid_random(rng):
    return {"n": rng.int(60, 99)}
