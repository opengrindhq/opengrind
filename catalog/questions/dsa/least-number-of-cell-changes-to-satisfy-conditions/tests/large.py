"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 1000


def random_grid(rng):
    # Random digits everywhere, so some neighbouring columns clash and some do not.
    return {"grid": [[rng.int(0, 9) for _ in range(COLS)] for _ in range(ROWS)]}


def all_nines(rng):
    # Every cell is 9: each column is already constant, so only the clashes between neighbours cost anything.
    return {"grid": [[9] * COLS for _ in range(ROWS)]}
