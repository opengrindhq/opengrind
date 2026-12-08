"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def big_random(rng):
    return {"nums": sorted(rng.int(-10_000, 10_000) for _ in range(N))}


def every_value(rng):
    # Every value from -10,000 to 10,000 once, then copies of random values to fill up to the limit.
    nums = list(range(-10_000, 10_001)) + [rng.int(-10_000, 10_000) for _ in range(N - 20_001)]
    return {"nums": sorted(nums)}


def same_value(rng):
    return {"nums": [10_000] * N}


def few_values(rng):
    return {"nums": sorted(rng.int(-1, 1) for _ in range(N))}
