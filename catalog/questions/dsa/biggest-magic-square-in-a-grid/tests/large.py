"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 50


def _siamese(n):
    # The standard odd-size construction: numbers 1 to n*n, every line and both diagonals add up to the same total.
    square = [[0] * n for _ in range(n)]
    i, j = 0, n // 2
    for value in range(1, n * n + 1):
        square[i][j] = value
        ni, nj = (i - 1) % n, (j + 1) % n
        if square[ni][nj]:
            ni, nj = (i + 1) % n, j
        i, j = ni, nj
    return square


def siamese_block(rng):
    # A 49 by 49 magic square, placed at one of four offsets inside a 50 by 50 grid of random values.
    grid = [[rng.int(1, 10**6) for _ in range(SIZE)] for _ in range(SIZE)]
    block = _siamese(SIZE - 1)
    r0, c0 = rng.int(0, 1), rng.int(0, 1)
    for i in range(SIZE - 1):
        for j in range(SIZE - 1):
            grid[r0 + i][c0 + j] = block[i][j]
    return {"grid": grid}


def all_equal_fifty(rng):
    # Every cell holds the largest value, so the whole grid is magic.
    return {"grid": [[10**6] * SIZE for _ in range(SIZE)]}


def noise_fifty(rng):
    # Random values across the whole grid: almost surely only single cells are magic.
    return {"grid": [[rng.int(1, 10**6) for _ in range(SIZE)] for _ in range(SIZE)]}
