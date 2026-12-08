"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def descending_values(rng):
    return {"nums": [100_000 - i for i in range(N)]}


def all_max(rng):
    return {"nums": [100_000] * N}
