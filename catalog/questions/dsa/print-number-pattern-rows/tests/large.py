"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_rows(rng):
    return {"n": 1000}


def random_rows(rng):
    return {"n": rng.int(300, 700)}


def near_max(rng):
    return {"n": rng.int(850, 990)}
