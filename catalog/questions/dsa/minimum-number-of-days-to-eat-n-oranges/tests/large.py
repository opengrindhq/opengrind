"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    return {"n": 2_000_000_000}


def random_large(rng):
    return {"n": rng.int(1_500_000_000, 2_000_000_000)}


def random_mid(rng):
    return {"n": rng.int(1_000_000, 900_000_000)}
