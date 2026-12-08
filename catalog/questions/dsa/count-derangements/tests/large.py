"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mid(rng):
    return {"n": rng.int(100, 500)}


def random_large(rng):
    return {"n": rng.int(2000, 2999)}


def max_items(rng):
    return {"n": 3000}
