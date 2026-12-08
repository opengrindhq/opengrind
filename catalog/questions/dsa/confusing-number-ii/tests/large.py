"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mid(rng):
    return {"n": rng.int(100_000_000, 500_000_000)}


def random_high(rng):
    return {"n": rng.int(500_000_000, 999_000_000)}


def random_top(rng):
    return {"n": rng.int(999_000_000, 1_000_000_000)}
