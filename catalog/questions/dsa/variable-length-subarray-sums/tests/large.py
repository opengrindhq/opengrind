"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def unit_values(rng):
    return {"nums": [1] * N}


def random_lengths(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def maximal_values(rng):
    # Every value at the limit: the largest possible total.
    return {"nums": [1000] * N}
