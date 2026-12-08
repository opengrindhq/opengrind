"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_100(rng):
    return {"n": 100, "k": rng.int(1, 10**15)}


def random_99(rng):
    return {"n": 99, "k": rng.int(1, 10**15)}
