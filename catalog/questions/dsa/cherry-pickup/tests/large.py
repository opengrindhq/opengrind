"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def sparse_grid(rng):
    grid = []
    for _ in range(N):
        row = []
        for _ in range(N):
            x = rng.int(0, 99)
            row.append(-1 if x < 4 else (1 if x < 40 else 0))
        grid.append(row)
    grid[0][0] = 0
    grid[N - 1][N - 1] = 0
    return {"grid": grid}


def full_grid(rng):
    # Every cell a cherry: the trips can cover at most one cell per diagonal twice.
    return {"grid": [[1] * N for _ in range(N)]}


def thorny_grid(rng):
    grid = []
    for _ in range(N):
        row = []
        for _ in range(N):
            x = rng.int(0, 99)
            row.append(-1 if x < 16 else (1 if x < 60 else 0))
        grid.append(row)
    grid[0][0] = 0
    grid[N - 1][N - 1] = 0
    return {"grid": grid}
