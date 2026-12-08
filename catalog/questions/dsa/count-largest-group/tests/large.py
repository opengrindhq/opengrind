"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def limit_top(rng):
    return {"n": 10_000}


def limit_below(rng):
    return {"n": 9_999}


def random_n(rng):
    return {"n": rng.int(5_000, 9_998)}
