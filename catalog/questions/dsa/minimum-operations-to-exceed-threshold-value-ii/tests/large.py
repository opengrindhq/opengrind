"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
K = 1_000_000_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": K}


def small_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "k": K}


def all_ones(rng):
    return {"nums": [1] * N, "k": 10_000_000}
