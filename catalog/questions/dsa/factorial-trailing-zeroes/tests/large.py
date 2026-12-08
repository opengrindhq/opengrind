"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_n(rng):
    return {"n": 10_000}


def random_n(rng):
    return {"n": rng.int(1_000, 9_000)}


def near_max(rng):
    return {"n": 9_999}
