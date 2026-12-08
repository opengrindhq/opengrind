"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000_000


def full_span(rng):
    return {"low": 0, "high": LIMIT}


def random_span(rng):
    low = rng.int(0, LIMIT)
    high = rng.int(low, LIMIT)
    return {"low": low, "high": high}
