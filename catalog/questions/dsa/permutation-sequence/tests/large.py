"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def last_of_nine(rng):
    return {"n": 9, "k": 362880}


def random_nine(rng):
    return {"n": 9, "k": rng.int(1, 362879)}


def random_eight(rng):
    return {"n": 8, "k": rng.int(1, 40320)}
