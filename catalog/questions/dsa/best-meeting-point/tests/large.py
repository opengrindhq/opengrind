"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 200


def random_dense(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(SIZE)] for _ in range(SIZE)]}


def full_ones(rng):
    # Every cell is a home, so the brute force checks every cell against every home.
    return {"grid": [[1] * SIZE for _ in range(SIZE)]}


def sparse_corners(rng):
    grid = [[0] * SIZE for _ in range(SIZE)]
    for r, c in [(0, 0), (0, SIZE - 1), (SIZE - 1, 0), (SIZE - 1, SIZE - 1)]:
        grid[r][c] = 1
    return {"grid": grid}
