"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_grid(rng):
    # A small grid with values anywhere below the cell count, and a finish that never jumps.
    m, n = rng.int(1, 5), rng.int(1, 5)
    grid = [[rng.int(0, m * n - 1) for _ in range(n)] for _ in range(m)]
    grid[m - 1][n - 1] = 0
    return {"grid": grid}


def long_chain(rng):
    # One row of 100,000 cells with short jumps, so the path is about 50,000 cells long.
    n = 100_000
    row = [rng.int(1, 3) for _ in range(n - 1)] + [0]
    return {"grid": [row]}


def square_small(rng):
    # A 316 by 316 grid with short jumps: the path winds through most rows and columns.
    m = n = 316
    grid = [[rng.int(1, 4) for _ in range(n)] for _ in range(m)]
    grid[m - 1][n - 1] = 0
    return {"grid": grid}


def tall_random(rng):
    # A tall grid of 1,000 rows by 100 columns with values up to the cell count, so jumps are wide and uneven.
    m, n = 1_000, 100
    grid = [[rng.int(0, m * n - 1) for _ in range(n)] for _ in range(m)]
    grid[m - 1][n - 1] = 0
    return {"grid": grid}
