"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def long_random_m2(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": N // 2, "m": 2}


def long_random_m3(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": N // 3, "m": 3}


def long_all_minimum(rng):
    # Every value at the lower limit with m = 1: all 2,000 elements must be used as single-element subarrays.
    return {"nums": [-10_000] * N, "k": N, "m": 1}
