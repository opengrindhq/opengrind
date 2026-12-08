"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def dense_row(rng):
    return {"nums": [rng.int(-10, 10) for _ in range(N)]}


def zeros_row(rng):
    return {"nums": [0] * N}
