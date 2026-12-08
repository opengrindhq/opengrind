"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_limit(rng):
    return {"n": rng.int(9000, 9998)}


def random_value(rng):
    return {"n": rng.int(1, 10000)}
