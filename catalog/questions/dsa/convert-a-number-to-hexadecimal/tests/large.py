"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_any(rng):
    return {"num": rng.int(-2147483648, 2147483647)}


def random_negative(rng):
    return {"num": rng.int(-2147483648, -1000000)}


def random_high(rng):
    return {"num": rng.int(1000000000, 2147483647)}
