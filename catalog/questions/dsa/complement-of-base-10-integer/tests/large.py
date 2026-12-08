"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_wide(rng):
    return {"n": rng.int(0, 999_999_999)}


def random_top(rng):
    # Numbers near the top of the range, where the bit length is 30.
    return {"n": rng.int(900_000_000, 999_999_999)}
