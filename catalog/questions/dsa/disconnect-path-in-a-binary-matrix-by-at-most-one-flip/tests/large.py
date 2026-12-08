"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 100


def open_field(rng):
    return {"grid": [[1] * COLS for _ in range(ROWS)]}


def snake_route(rng):
    # One random route going down or right, and every other cell 0: the route is the only way across.
    grid = [[0] * COLS for _ in range(ROWS)]
    r, c = 0, 0
    grid[0][0] = 1
    while (r, c) != (ROWS - 1, COLS - 1):
        if r == ROWS - 1:
            c += 1
        elif c == COLS - 1:
            r += 1
        elif rng.int(0, 1) == 0:
            r += 1
        else:
            c += 1
        grid[r][c] = 1
    return {"grid": grid}


def scattered(rng):
    # About nine cells in ten are 1. The first five rows are all 1, so no early cell is a cut.
    grid = [[1] * COLS if i < 5 else [1 if rng.int(1, 10) <= 9 else 0 for _ in range(COLS)] for i in range(ROWS)]
    grid[0][0] = 1
    grid[ROWS - 1][COLS - 1] = 1
    return {"grid": grid}
