"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

The grids are 200 rows by 1000 columns, which keeps each input at 200,000 cells."""

ROWS = 200
COLS = 1000


def random_grid(rng):
    grid = [[rng.int(0, 1000) for _ in range(COLS)] for _ in range(ROWS)]
    return {"grid": grid, "k": rng.int(1, 1_000_000)}


def zero_grid(rng):
    # Every rectangle totals 0, so every one counts.
    return {"grid": [[0] * COLS for _ in range(ROWS)], "k": 1}


def full_grid(rng):
    # The biggest rectangle totals 200 × 1000 × 1000 = 200,000,000. The limit leaves out only that one.
    return {"grid": [[1000] * COLS for _ in range(ROWS)], "k": 199_999_999}
