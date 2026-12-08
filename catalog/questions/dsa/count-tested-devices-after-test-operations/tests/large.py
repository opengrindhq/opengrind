"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_short(rng):
    return {"battery_percentages": [rng.int(0, 100) for _ in range(rng.int(5, 12))]}


def random_max(rng):
    return {"battery_percentages": [rng.int(0, 100) for _ in range(N)]}


def full_max(rng):
    # Every device at the limit: nothing drains a device enough to stop its test.
    return {"battery_percentages": [100] * N}


def sparse_max(rng):
    # Only zeros and ones: each one-percent device is drained by any earlier test.
    return {"battery_percentages": [rng.int(0, 1) for _ in range(N)]}
