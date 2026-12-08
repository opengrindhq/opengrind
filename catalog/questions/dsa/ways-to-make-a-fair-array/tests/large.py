"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random_wide(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def large_random_narrow(rng):
    # Only three different values, so many removals end with equal sums.
    return {"nums": [rng.int(1, 3) for _ in range(N)]}


def large_all_equal_odd(rng):
    # One fewer than the limit, every value at the limit: each removal leaves an even-length, fair list.
    return {"nums": [10_000] * (N - 1)}
