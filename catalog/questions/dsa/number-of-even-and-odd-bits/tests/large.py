"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_low(rng):
    return {"n": rng.int(101, 300)}


def random_high(rng):
    return {"n": rng.int(960, 998)}
