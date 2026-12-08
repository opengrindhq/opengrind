"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 200


def sparse_map(rng):
    grid = [[1 if rng.int(1, 500) == 1 else 0 for _ in range(COLS)] for _ in range(ROWS)]
    grid[0][0] = 1
    return {"is_water": grid}


def dense_map(rng):
    grid = [[rng.int(0, 1) for _ in range(COLS)] for _ in range(ROWS)]
    grid[0][0] = 1
    return {"is_water": grid}


def corner_water(rng):
    grid = [[0] * COLS for _ in range(ROWS)]
    grid[ROWS - 1][COLS - 1] = 1
    return {"is_water": grid}
