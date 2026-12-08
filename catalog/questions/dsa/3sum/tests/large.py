"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3000


def wide_random(rng):
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)]}


def clustered(rng):
    # Values close to zero, so many different sets sum to zero and the answer is long.
    return {"nums": [rng.int(-40, 40) for _ in range(N)]}


def few_values(rng):
    # Only five distinct values, so the list is full of repeats.
    return {"nums": [rng.int(-2, 2) for _ in range(N)]}
