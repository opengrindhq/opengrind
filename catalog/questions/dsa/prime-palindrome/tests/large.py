"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 100_000_000


def at_limit(rng):
    return {"n": LIMIT}


def random_any(rng):
    return {"n": rng.int(1, LIMIT)}


def random_top(rng):
    return {"n": rng.int(90_000_000, LIMIT)}
