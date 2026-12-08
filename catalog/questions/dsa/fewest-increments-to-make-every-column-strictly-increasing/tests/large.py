"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 50
COLS = 50


def random_full(rng):
    return {"grid": [[rng.int(0, 2499) for _ in range(COLS)] for _ in range(ROWS)]}


def falling_full(rng):
    # Each row is 49 lower than the one above, so every column needs a long climb back up.
    return {"grid": [[2499 - 49 * r - c for c in range(COLS)] for r in range(ROWS)]}


def all_top(rng):
    return {"grid": [[2499] * COLS for _ in range(ROWS)]}
