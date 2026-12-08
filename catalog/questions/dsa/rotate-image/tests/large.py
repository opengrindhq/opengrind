"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 20


def random_full(rng):
    return {"matrix": [[rng.int(-1000, 1000) for _ in range(SIZE)] for _ in range(SIZE)]}


def extremes_full(rng):
    # Every cell is one of the two limits, so the grid is as far from zero as it can be.
    return {"matrix": [[1000 if rng.int(0, 1) else -1000 for _ in range(SIZE)] for _ in range(SIZE)]}


def random_sized(rng):
    size = rng.int(1, SIZE)
    return {"matrix": [[rng.int(-1000, 1000) for _ in range(size)] for _ in range(size)]}
