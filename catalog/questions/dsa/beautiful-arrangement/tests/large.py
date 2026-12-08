"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_n(rng):
    # The largest allowed n: the most arrangements to check, and the most numbers to place.
    return {"n": 15}


def near_max_n(rng):
    # One below the largest n, still too many arrangements to try one by one.
    return {"n": 14}
