"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_range(rng):
    # The largest values allowed, from 99,000 to 100,000.
    return {"n": rng.int(99000, 100000)}


def random_value(rng):
    return {"n": rng.int(1, 100000)}
