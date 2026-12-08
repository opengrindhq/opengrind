"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 200


def random_scatter(rng):
    grid = [[0] * COLS for _ in range(ROWS)]
    for _ in range(40):
        grid[rng.int(0, ROWS - 1)][rng.int(0, COLS - 1)] = 1
    return {"grid": grid}


def corners_only(rng):
    # Only the two far corners are set, so the rectangle must be the whole grid.
    grid = [[0] * COLS for _ in range(ROWS)]
    grid[0][0] = 1
    grid[ROWS - 1][COLS - 1] = 1
    return {"grid": grid}


def inner_block(rng):
    grid = [[0] * COLS for _ in range(ROWS)]
    top, bottom = rng.int(0, 400), rng.int(600, ROWS - 1)
    left, right = rng.int(0, 60), rng.int(140, COLS - 1)
    for _ in range(300):
        grid[rng.int(top, bottom)][rng.int(left, right)] = 1
    # Pin the four edges so the box is exactly the block's corners.
    grid[top][left] = 1
    grid[bottom][right] = 1
    return {"grid": grid}
