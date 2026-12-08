"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def skewed_values(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}


def cyclic_values(rng):
    # Every value from 1 to 1000 appears exactly 100 times, so no position has a higher count to its right.
    return {"nums": [i % 1000 + 1 for i in range(N)]}
