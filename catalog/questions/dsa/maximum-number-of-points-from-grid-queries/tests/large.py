"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 250
COLS = 400  # ROWS * COLS = 10^5, the cell limit


def random_field(rng):
    grid = [[rng.int(1, 10**6) for _ in range(COLS)] for _ in range(ROWS)]
    queries = [rng.int(1, 10**6) for _ in range(10**4)]
    return {"grid": grid, "queries": queries}


def ramp_field(rng):
    # Values rise steadily away from the top-left corner, so each higher query reaches a wider region.
    grid = [[1 + (i + j) * 1000 for j in range(COLS)] for i in range(ROWS)]
    queries = [rng.int(1, 10**6) for _ in range(10**4)]
    return {"grid": grid, "queries": queries}


def corner_field(rng):
    # Every cell sits at the largest value except the top-left corner, so most queries earn one point.
    grid = [[10**6] * COLS for _ in range(ROWS)]
    grid[0][0] = 1
    queries = [rng.int(2, 10**6) for _ in range(10**4)]
    return {"grid": grid, "queries": queries}
