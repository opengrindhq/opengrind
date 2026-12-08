"""Generators for the random and large hidden grids. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _master(grid, start, target):
    return {"master": {"grid": grid, "start": start, "target": target}}


def _random_grid(rng, rows, cols, wall_percent):
    grid = [[0 if rng.int(1, 100) <= wall_percent else 1 for _ in range(cols)] for _ in range(rows)]
    open_cells = [(r, c) for r in range(rows) for c in range(cols) if grid[r][c] == 1]
    start, target = rng.sample(open_cells, 2)
    return _master(grid, list(start), list(target))


def random_small(rng):
    return _random_grid(rng, 6, 6, 30)


def random_large(rng):
    return _random_grid(rng, 500, 500, 35)


def open_large(rng):
    grid = [[1] * 500 for _ in range(500)]
    return _master(grid, [0, 0], [499, 499])


def snake_large(rng):
    # Even rows are open all the way across; odd rows open only one end cell, alternating ends.
    size = 500
    grid = [[0] * size for _ in range(size)]
    for r in range(size):
        if r % 2 == 0:
            for c in range(size):
                grid[r][c] = 1
        else:
            grid[r][size - 1 if (r // 2) % 2 == 0 else 0] = 1
    return _master(grid, [0, 0], [size - 2, 0])


def split_large(rng):
    grid = [[1] * 500 for _ in range(500)]
    for r in range(500):
        grid[r][250] = 0
    return _master(grid, [0, 0], [0, 499])
