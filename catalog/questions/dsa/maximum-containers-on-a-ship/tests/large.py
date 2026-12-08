"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def deck_bound(rng):
    return {"n": 1000, "w": 1, "max_weight": 10**9}


def full_limit(rng):
    return {"n": 1000, "w": 1000, "max_weight": 10**9}


def random_ship(rng):
    return {"n": rng.int(1, 1000), "w": rng.int(1, 1000), "max_weight": rng.int(1, 10**9)}
