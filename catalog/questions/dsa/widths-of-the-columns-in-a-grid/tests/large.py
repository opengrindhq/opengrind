"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 100
COLS = 100


def random_grid(rng):
    return {"grid": [[rng.int(-10**9, 10**9) for _ in range(COLS)] for _ in range(ROWS)]}


def limit_grid(rng):
    # Every entry at the lower limit: each column is eleven characters wide.
    return {"grid": [[-10**9] * COLS for _ in range(ROWS)]}


def wide_last_column(rng):
    # Small values everywhere, except the last column, which holds ten-digit values.
    return {"grid": [[(rng.int(10**9, 10**9) if c == COLS - 1 else rng.int(-9, 9)) for c in range(COLS)]
                     for _ in range(ROWS)]}
