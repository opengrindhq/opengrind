"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10000


def random_max(rng):
    return {"nums": [rng.int(1, 100000) for _ in range(N)]}


def random_small(rng):
    return {"nums": [rng.int(1, 3) for _ in range(N)]}


def ramp(rng):
    # Values rise steadily from 1 to 99,991, so no shortcut skips the scan.
    return {"nums": [10 * i + 1 for i in range(N)]}


def all_top(rng):
    # Every value at the limit: the largest possible sums.
    return {"nums": [100000] * N}
