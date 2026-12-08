"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 2000


def random_row(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def all_ones_row(rng):
    return {"nums": [1] * N}


def small_values_row(rng):
    return {"nums": [rng.int(0, 3) for _ in range(N)]}
