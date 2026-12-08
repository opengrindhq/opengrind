"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# 500 rows and 400 columns: at the row limit, with 200,000 cells in all.
ROWS = 500
COLS = 400


def random_board(rng):
    return {"board": [[rng.int(-10 ** 9, 10 ** 9) for _ in range(COLS)] for _ in range(ROWS)]}


def negative_board(rng):
    return {"board": [[rng.int(-10 ** 9, -1) for _ in range(COLS)] for _ in range(ROWS)]}


def maximum_board(rng):
    return {"board": [[10 ** 9] * COLS for _ in range(ROWS)]}
