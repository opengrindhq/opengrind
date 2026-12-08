"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def top_values(rng):
    return {"nums": [rng.int(99_000, 100_000) for _ in range(N)]}


def small_pool(rng):
    pool = [1, 2, 4, 6, 8, 9, 10, 27, 35, 143]
    return {"nums": [pool[rng.int(0, len(pool) - 1)] for _ in range(N)]}
