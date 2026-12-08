"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2 * 10**9


def top_of_range(rng):
    return {"n": LIMIT}


def random_big(rng):
    return {"n": rng.int(10**9, LIMIT)}


def just_below_top(rng):
    return {"n": LIMIT - 1}
