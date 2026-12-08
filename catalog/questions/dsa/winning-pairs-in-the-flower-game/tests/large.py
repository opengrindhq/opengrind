"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"n": rng.int(1, 300), "m": rng.int(1, 300)}


def big_random(rng):
    return {"n": rng.int(90000, 100000), "m": rng.int(1, 100000)}


def corner(rng):
    return {"n": 100000, "m": 100000}


def big_skew(rng):
    return {"n": rng.int(1, 100000), "m": 99999}
