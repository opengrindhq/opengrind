"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def few_values(rng):
    # Only three values, so almost every subarray is short of distinct values.
    return {"nums": [rng.int(1, 3) for _ in range(N)]}


def distinct_values(rng):
    # Every value is different, shuffled, so no earlier copy ever cuts a window short.
    return {"nums": rng.sample(range(1, 100_001), N)}


def all_equal(rng):
    return {"nums": [100_000] * N}
