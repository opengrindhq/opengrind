"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The largest n allowed: every square up to 1000 squared has to be checked.
    return {"n": 1000}


def random_large(rng):
    return {"n": rng.int(900, 998)}
