"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

ROWS = 100
COLS = 99  # a 100 by 99 grid has 198 cells on every path, an even number, so parity alone does not rule it out


def random_grid(rng):
    return {"grid": [["(" if rng.int(0, 1) == 0 else ")" for _ in range(COLS)] for _ in range(ROWS)]}


def open_then_close(rng):
    grid = [["("] * COLS for _ in range(ROWS)]
    grid[ROWS - 1][COLS - 1] = ")"
    return {"grid": grid}


def diagonal_split(rng):
    # Every path visits one cell per diagonal, so reading by diagonal gives the same string for every path.
    return {"grid": [["(" if i + j < COLS else ")" for j in range(COLS)] for i in range(ROWS)]}
