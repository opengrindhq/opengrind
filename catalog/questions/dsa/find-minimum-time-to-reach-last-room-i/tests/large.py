"""Generators for the large and random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _grid(rows, cols, cell):
    return [[cell(i, j) for j in range(cols)] for i in range(rows)]


def small_grid(rng):
    rows = rng.int(2, 6)
    cols = rng.int(2, 6)
    return {"move_time": _grid(rows, cols, lambda i, j: rng.int(0, 20))}


def random_grid(rng):
    return {"move_time": _grid(50, 50, lambda i, j: rng.int(0, 10**9))}


def staircase_grid(rng):
    # Each room opens later than the one before it in reading order, so waiting is needed almost everywhere.
    return {"move_time": _grid(50, 50, lambda i, j: (i * 50 + j) * 400_000)}


def full_grid(rng):
    # Every room but the start opens at the limit.
    return {"move_time": _grid(50, 50, lambda i, j: 0 if i == 0 and j == 0 else 10**9)}
