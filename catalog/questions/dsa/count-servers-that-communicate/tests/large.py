"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 250


def full_grid(rng):
    return {"grid": [[1] * N for _ in range(N)]}


def dense_random(rng):
    return {"grid": [[1 if rng.int(0, 2) == 0 else 0 for _ in range(N)] for _ in range(N)]}


def sparse_random(rng):
    return {"grid": [[1 if rng.int(0, 99) == 0 else 0 for _ in range(N)] for _ in range(N)]}
