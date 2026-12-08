"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 16


def large_random_16(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def large_max_value(rng):
    # Every number at the top of the range: every non-empty subset reaches the same OR.
    return {"nums": [100_000] * N}


def large_small_values(rng):
    # Small values repeat a lot, so many different subsets tie.
    return {"nums": [rng.int(1, 7) for _ in range(N)]}


def large_powers(rng):
    # One bit per number: only the full list reaches the largest OR.
    return {"nums": [1 << i for i in range(N)]}
