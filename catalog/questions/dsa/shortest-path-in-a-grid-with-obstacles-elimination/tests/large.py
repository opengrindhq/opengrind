"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 40


def _maze(rng, obstacle_percent):
    # Each cell is an obstacle with the given chance; the two corners are always empty.
    grid = [[1 if rng.int(1, 100) <= obstacle_percent else 0 for _ in range(SIZE)] for _ in range(SIZE)]
    grid[0][0] = 0
    grid[SIZE - 1][SIZE - 1] = 0
    return grid


def open_grid(rng):
    # No obstacles at all: the answer is the straight distance across.
    return {"grid": [[0] * SIZE for _ in range(SIZE)], "k": 1}


def random_maze(rng):
    # Dense enough and a small enough budget that the route has to detour around obstacles.
    return {"grid": _maze(rng, 46), "k": 8}


def dense_maze(rng):
    # Most cells are obstacles, and k is the largest it can be: m * n.
    return {"grid": _maze(rng, 60), "k": SIZE * SIZE}


def cap_edge(rng):
    # A dense grid with a tight budget: only a route that spends its removals well gets through.
    return {"grid": _maze(rng, 46), "k": 6}


def serpentine(rng):
    # Open rows joined by gaps at alternating ends: one long winding route with no obstacles on it.
    grid = [[1] * SIZE for _ in range(SIZE)]
    for r in range(0, SIZE, 2):
        grid[r] = [0] * SIZE
    for r in range(1, SIZE, 2):
        gap = SIZE - 1 if (r // 2) % 2 == 0 else 0
        grid[r][gap] = 0
    grid[SIZE - 1][SIZE - 1] = 0
    return {"grid": grid, "k": 1}
