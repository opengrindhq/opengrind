"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def corner_max(rng):
    return {"n": 1000, "k": 1000}


def random_mid(rng):
    return {"n": rng.int(500, 1000), "k": rng.int(500, 1000)}


def random_tail(rng):
    return {"n": rng.int(1, 1000), "k": rng.int(900, 1000)}
