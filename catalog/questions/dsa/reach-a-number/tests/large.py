"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000_000


def random_positive(rng):
    return {"target": rng.int(1, LIMIT)}


def random_negative(rng):
    return {"target": rng.int(-LIMIT, -1)}


def random_any(rng):
    target = rng.int(-LIMIT, LIMIT)
    return {"target": target if target != 0 else 1}
