"""Generators for large tests."""

N = 400


def large_dense_thieves(rng):
    grid = [[0] * N for _ in range(N)]
    for _ in range(5000):
        r = rng.int(0, N - 1)
        c = rng.int(0, N - 1)
        if (r, c) != (0, 0) and (r, c) != (N - 1, N - 1):
            grid[r][c] = 1
    # ensure at least one thief
    grid[0][N - 1] = 1
    return {"grid": grid}


def large_sparse_thieves(rng):
    grid = [[0] * N for _ in range(N)]
    grid[0][N - 1] = 1
    grid[N - 1][0] = 1
    return {"grid": grid}


def large_thief_at_start(rng):
    grid = [[0] * N for _ in range(N)]
    grid[0][0] = 1
    for _ in range(100):
        r = rng.int(0, N - 1)
        c = rng.int(0, N - 1)
        grid[r][c] = 1
    return {"grid": grid}
