"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 100


def random_grid(rng):
    return {"grid": [[1 if rng.int(0, 1) else -1 for _ in range(SIDE)] for _ in range(SIDE)]}


def mostly_right(rng):
    return {"grid": [[-1 if rng.int(0, 9) == 0 else 1 for _ in range(SIDE)] for _ in range(SIDE)]}
