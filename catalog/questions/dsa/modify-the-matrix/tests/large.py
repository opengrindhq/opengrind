"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_random(rng):
    m = n = 50
    grid = [[rng.int(-1, 100) for _ in range(n)] for _ in range(m)]
    # Every column must keep at least one value of 0 or more.
    for j in range(n):
        if all(grid[i][j] == -1 for i in range(m)):
            grid[rng.int(0, m - 1)][j] = rng.int(0, 100)
    return {"matrix": grid}


def big_first_row(rng):
    # Only the first row has values; every other cell is -1, so each column takes its first-row value.
    n = 50
    grid = [[-1] * n for _ in range(50)]
    grid[0] = [rng.int(0, 100) for _ in range(n)]
    return {"matrix": grid}


def big_diagonal(rng):
    # Each column's only non-negative value sits on the diagonal, at the value limit or near it.
    n = 50
    grid = [[-1] * n for _ in range(n)]
    for i in range(n):
        grid[i][i] = rng.int(90, 100)
    return {"matrix": grid}
