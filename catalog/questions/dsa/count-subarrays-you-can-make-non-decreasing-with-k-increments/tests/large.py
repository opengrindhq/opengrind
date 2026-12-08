"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def near_equal_large(rng):
    # Every value is close to the top of the range, so almost every subarray fits the budget.
    return {"nums": [rng.int(10**9 - 1000, 10**9) for _ in range(N)], "k": 10**9}


def random_large(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)], "k": rng.int(1, 10**9)}


def sawtooth_large(rng):
    # Small values with many repeats; the budget is large, so most subarrays count.
    return {"nums": [rng.int(1, 10) for _ in range(N)], "k": 10**9}
