"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"num": rng.int(1, 3999)}


def random_high(rng):
    return {"num": rng.int(3900, 3999)}
