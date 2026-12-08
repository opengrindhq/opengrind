"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Values climb steadily from low to high.
    return {"nums": [i * 20_000 // N - 10_000 for i in range(N)]}


def full_row(rng):
    # Every value at the top limit.
    return {"nums": [10_000] * N}


def negative_row(rng):
    # Every value at the bottom limit.
    return {"nums": [-10_000] * N}
