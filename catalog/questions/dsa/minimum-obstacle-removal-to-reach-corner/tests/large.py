"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_square(rng):
    # A 316 by 316 grid, about half walls. The two corners are open, as the statement requires.
    n = 316
    grid = [[rng.int(0, 1) for _ in range(n)] for _ in range(n)]
    grid[0][0] = 0
    grid[n - 1][n - 1] = 0
    return {"grid": grid}


def single_row(rng):
    # One row of 100,000 cells, about one cell in three a wall.
    cols = 100_000
    row = [1 if rng.int(0, 2) == 0 else 0 for _ in range(cols)]
    row[0] = 0
    row[-1] = 0
    return {"grid": [row]}


def serpentine(rng):
    # Every odd row is a wall with one gap, and the gap swaps between the two ends, so the way through snakes
    # down the whole grid. Every other row is open.
    rows, cols = 250, 400
    grid = []
    for r in range(rows):
        if r % 2 == 0:
            grid.append([0] * cols)
        else:
            gap = cols - 1 if (r // 2) % 2 == 0 else 0
            grid.append([0 if c == gap else 1 for c in range(cols)])
    return {"grid": grid}
