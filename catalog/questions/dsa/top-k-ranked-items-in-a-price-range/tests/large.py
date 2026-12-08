"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_grid(rng):
    # 316 by 316 is just under the 10^5 cell limit. About a fifth of the cells are walls, and about a
    # third are plain empty cells.
    m, n = 316, 316
    grid = []
    for _ in range(m):
        row = []
        for _ in range(n):
            roll = rng.int(0, 9)
            if roll < 2:
                row.append(0)
            elif roll < 5:
                row.append(1)
            else:
                row.append(rng.int(2, 100_000))
        grid.append(row)
    sr, sc = rng.int(0, m - 1), rng.int(0, n - 1)
    if grid[sr][sc] == 0:
        grid[sr][sc] = 1
    low = rng.int(2, 50_000)
    high = rng.int(low, 100_000)
    return {"grid": grid, "pricing": [low, high], "start": [sr, sc], "k": rng.int(1, 3_000)}


def corridor(rng):
    # One long row of 10^5 cells: distances run all the way along it, and prices reach the top limit.
    n = 100_000
    row = []
    for _ in range(n):
        if rng.int(0, 99) == 0:
            row.append(0)
        elif rng.int(0, 2) == 0:
            row.append(1)
        else:
            row.append(rng.int(2, 100_000))
    row[50_000] = 1
    return {"grid": [row], "pricing": [2, 100_000], "start": [0, 50_000], "k": rng.int(1, 100_000)}


def banded(rng):
    # Only three prices in range, so many items tie on distance and price and the row and column decide.
    m, n = 100, 1_000
    grid = []
    for _ in range(m):
        grid.append([0 if rng.int(0, 19) == 0 else rng.int(1, 5) for _ in range(n)])
    sr, sc = rng.int(0, m - 1), rng.int(0, n - 1)
    if grid[sr][sc] == 0:
        grid[sr][sc] = 1
    return {"grid": grid, "pricing": [2, 4], "start": [sr, sc], "k": rng.int(1, 5_000)}
