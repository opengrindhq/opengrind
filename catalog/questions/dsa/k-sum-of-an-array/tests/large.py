"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
K = 2000


def mixed_large(rng):
    return {"nums": [rng.int(-1000000000, 1000000000) for _ in range(N)], "k": K}


def small_positive(rng):
    return {"nums": [rng.int(1, 10) for _ in range(N)], "k": K}


def negative_large(rng):
    return {"nums": [rng.int(-1000000000, -1) for _ in range(N)], "k": K}
