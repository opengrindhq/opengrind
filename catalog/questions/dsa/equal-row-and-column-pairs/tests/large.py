"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def same_value(rng):
    # Every cell holds the same number, so every row matches every column.
    value = rng.int(1, 100000)
    return {"grid": [[value] * N for _ in range(N)]}


def symmetric_grid(rng):
    # Mirrored across the diagonal, so row i always matches column i, and small values give other matches too.
    grid = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(i, N):
            grid[i][j] = grid[j][i] = rng.int(1, 3)
    return {"grid": grid}


def wide_values(rng):
    # Values spread over the whole range: almost no row matches any column.
    return {"grid": [[rng.int(1, 100000) for _ in range(N)] for _ in range(N)]}
