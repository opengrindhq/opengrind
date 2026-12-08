"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_rows(rng):
    # The largest allowed n: the bottom row is 51 characters wide.
    return {"n": 26}
