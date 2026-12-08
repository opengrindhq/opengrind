"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_max(rng):
    return {"head": [rng.int(-5000, 5000) for _ in range(N)]}


def increasing_max(rng):
    return {"head": [-5000 + i for i in range(N)]}


def extremes_max(rng):
    return {"head": [5000 if i % 2 else -5000 for i in range(N)]}
