"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_dense_small(rng):
    # Small values only, so many subarrays hit the target.
    return {"nums": [rng.int(0, 2) for _ in range(N)], "target": 3}


def max_random_wide(rng):
    # Values across the whole range, with the target at zero, so running totals wander up and down.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "target": 0}


def max_value_limits(rng):
    # Every value at the top of the range; the target needs exactly 100 values to reach.
    return {"nums": [10_000] * N, "target": 1_000_000}
