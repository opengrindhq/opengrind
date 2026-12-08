"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100
LIMIT = 100_000


def x_shape(rng):
    # A 100 by 100 grid: random non-zero values on both diagonals, zeros everywhere else. The top left is at the limit.
    grid = [[0] * N for _ in range(N)]
    for i in range(N):
        grid[i][i] = rng.int(1, LIMIT)
        grid[i][N - 1 - i] = rng.int(1, LIMIT)
    grid[0][0] = LIMIT
    return {"grid": grid}


def x_with_stray(rng):
    # The same shape with one stray non-zero value just off both diagonals.
    grid = x_shape(rng)["grid"]
    i = rng.int(0, N - 1)
    j = (i + 1) % N
    if i + j == N - 1:
        j = (i + 2) % N
    grid[i][j] = rng.int(1, LIMIT)
    return {"grid": grid}
