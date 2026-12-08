"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_limit(rng):
    return {"n": 250}


def near_limit(rng):
    return {"n": rng.int(201, 239)}
