"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_start(rng):
    return {"n": 1000, "start": rng.int(0, 999)}


def max_start(rng):
    return {"n": 1000, "start": 1000}


def odd_size(rng):
    return {"n": 999, "start": rng.int(0, 1000)}
