"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def five_by_thousand(rng):
    # The largest grid allowed.
    return {"m": 5, "n": 1000}


def tall_random_thousand(rng):
    # Three or four rows, picked by the seed, over the full width.
    return {"m": rng.int(3, 4), "n": 1000}


def one_row_thousand(rng):
    # One row of the full length.
    return {"m": 1, "n": 1000}
