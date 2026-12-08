"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 10


def random_grid(rng):
    return {"matrix": [[rng.int(-100, 100) for _ in range(SIZE)] for _ in range(SIZE)]}


def gradient_grid(rng):
    # Values climb along each row and down each column, all inside the limits.
    return {"matrix": [[r * 10 + c for c in range(SIZE)] for r in range(SIZE)]}


def extremes_grid(rng):
    # Every cell is one of the two limits.
    return {"matrix": [[rng.int(0, 1) * 200 - 100 for _ in range(SIZE)] for _ in range(SIZE)]}
