"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"n": rng.int(1, 1000)}


def random_large(rng):
    # Values from 10^8 up to the limit, so every test uses the high bits.
    return {"n": rng.int(100_000_000, 1_000_000_000)}
