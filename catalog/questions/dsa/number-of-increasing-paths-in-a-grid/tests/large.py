"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 100


def random_grid(rng):
    return {"grid": [[rng.int(1, 100_000) for _ in range(COLS)] for _ in range(ROWS)]}


def rising_grid(rng):
    # Every step right or down climbs, so the number of increasing paths is enormous.
    return {"grid": [[i * COLS + j + 1 for j in range(COLS)] for i in range(ROWS)]}


def snake_grid(rng):
    # Values run along a boustrophedon snake, so one path can visit all 100,000 cells.
    rows = []
    for i in range(ROWS):
        order = range(COLS) if i % 2 == 0 else range(COLS - 1, -1, -1)
        rows.append([i * COLS + k + 1 for k in order])
    return {"grid": rows}
