"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_FLOORS = 1000


def at_limit(rng):
    # The tallest building allowed.
    return {"n": MAX_FLOORS}


def random_near_limit(rng):
    # Stays below the fixed hidden test at 999, so no two tests share an input.
    return {"n": rng.int(900, 998)}


def random_mid(rng):
    return {"n": rng.int(600, 899)}
