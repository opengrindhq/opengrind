"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_ones(rng):
    # The largest grid, every cell holding 1.
    return {"grid": [[1] * 1000 for _ in range(1000)]}


def random_grid(rng):
    # The largest grid, each cell 0 or 1 at random.
    return {"grid": [[rng.int(0, 1) for _ in range(1000)] for _ in range(1000)]}


def sparse_grid(rng):
    # The largest grid with about one cell in sixty holding 1, so many rows and columns hold few ones.
    return {"grid": [[1 if rng.int(1, 60) == 1 else 0 for _ in range(1000)] for _ in range(1000)]}
