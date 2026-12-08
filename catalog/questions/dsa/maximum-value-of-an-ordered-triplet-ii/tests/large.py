"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walls(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def descending_max(rng):
    return {"nums": [1_000_000 - i for i in range(N)]}
