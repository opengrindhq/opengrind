"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"balls": [rng.int(1, 50_000) for _ in range(N)]}


def few_values(rng):
    return {"balls": [rng.int(1, 3) for _ in range(N)]}


def all_same(rng):
    # One number on every ball: a single box is enough.
    return {"balls": [7] * N}
