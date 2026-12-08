"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def all_ones(rng):
    return {"nums": [1] * N}


def all_hundreds(rng):
    return {"nums": [100] * N}


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def climbing(rng):
    # Each value from 1 to 100 appears five times, in increasing order.
    return {"nums": [i // 5 + 1 for i in range(N)]}


def falling(rng):
    # The same values as climbing, in decreasing order.
    return {"nums": [100 - i // 5 for i in range(N)]}
