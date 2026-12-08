"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

SIZE = 300


def random_grid(rng):
    grid = [['C' if rng.int(0, 2) == 0 else '.' for _ in range(SIZE)] for _ in range(SIZE)]
    grid[0][0] = 'S'
    grid[SIZE - 1][SIZE - 1] = 'T'
    return {'grid': grid}


def open_grid(rng):
    grid = [['.' for _ in range(SIZE)] for _ in range(SIZE)]
    grid[0][0] = 'S'
    grid[SIZE - 1][SIZE - 1] = 'T'
    return {'grid': grid}


def charged_grid(rng):
    grid = [['C' for _ in range(SIZE)] for _ in range(SIZE)]
    grid[0][0] = 'S'
    grid[SIZE - 1][0] = 'T'
    return {'grid': grid}
