"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_random_row(rng):
    # Fifty random values from 1 to 50.
    return {"nums": [rng.int(1, 50) for _ in range(50)]}


def large_descending_row(rng):
    # Fifty values from 50 down to 1.
    return {"nums": [50 - i for i in range(50)]}


def large_top_row(rng):
    # Every value at the limit.
    return {"nums": [50] * 50}
