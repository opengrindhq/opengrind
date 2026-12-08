"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"num1": rng.int(1, 99), "num2": rng.int(1, 99), "num3": rng.int(1, 99)}


def random_full(rng):
    return {"num1": rng.int(1, 9999), "num2": rng.int(1, 9999), "num3": rng.int(1, 9999)}


def random_four_digit(rng):
    # Every number has exactly four digits, so no padding is needed.
    return {"num1": rng.int(1000, 9999), "num2": rng.int(1000, 9999), "num3": rng.int(1000, 9999)}
