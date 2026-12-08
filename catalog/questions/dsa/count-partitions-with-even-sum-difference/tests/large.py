"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def near_limit(rng):
    return {"nums": [100] * (N - 1) + [99]}


def all_ones(rng):
    return {"nums": [1] * N}
