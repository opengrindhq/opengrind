"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_n(rng):
    return {"n": rng.int(1, 1_000_000_000)}


def random_high(rng):
    # Near the top of the range, where the digit count is longest.
    return {"n": rng.int(900_000_000, 1_000_000_000)}


def random_mid(rng):
    return {"n": rng.int(1, 1_000_000)}
