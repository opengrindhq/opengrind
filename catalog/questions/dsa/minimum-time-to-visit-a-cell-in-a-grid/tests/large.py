"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    # Random opening seconds up to 2000, with the start's neighbours open at once.
    grid = [[rng.int(0, 2000) for _ in range(1000)] for _ in range(100)]
    grid[0][0] = 0
    grid[0][1] = 0
    grid[1][0] = 0
    return {"grid": grid}


def ramp_grid(rng):
    # Cells open later the farther they are from the start; the start's neighbours open at once.
    grid = [[(r + c) * 100 for c in range(316)] for r in range(316)]
    grid[0][1] = 1
    grid[1][0] = 1
    return {"grid": grid}


def corridor_grid(rng):
    # Walls at the largest value, with one open corridor along the top and right edges.
    grid = [[100_000] * 1000 for _ in range(100)]
    for c in range(1000):
        grid[0][c] = 0
    for r in range(100):
        grid[r][999] = 0
    return {"grid": grid}
