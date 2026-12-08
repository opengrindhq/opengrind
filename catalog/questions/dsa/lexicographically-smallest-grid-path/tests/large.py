# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 400
M = 400


def random_grid(rng):
    # About 15 percent of cells are blocked, so a path usually exists.
    grid = [[1 if rng.int(1, 100) <= 15 else 0 for _ in range(M)] for _ in range(N)]
    grid[0][0] = 0
    grid[N - 1][M - 1] = 0
    return {'grid': grid}


def open_grid(rng):
    # No blocks at all, so every cell is free.
    return {'grid': [[0] * M for _ in range(N)]}


def pattern_grid(rng):
    # A fixed pattern of blocks, with the two corners left free.
    grid = [[1 if (r * 7 + c * 3) % 11 == 0 else 0 for c in range(M)] for r in range(N)]
    grid[0][0] = 0
    grid[N - 1][M - 1] = 0
    return {'grid': grid}
