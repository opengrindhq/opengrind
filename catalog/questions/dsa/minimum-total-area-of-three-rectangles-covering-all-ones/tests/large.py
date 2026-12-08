"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 30


def random_grid(rng):
    # About a third of the cells are 1.
    return {"grid": [[1 if rng.int(1, 3) == 1 else 0 for _ in range(SIDE)] for _ in range(SIDE)]}


def sparse_grid(rng):
    # Twelve 1s at random cells, enough to need three rectangles spread far apart.
    grid = [[0] * SIDE for _ in range(SIDE)]
    for cell in rng.sample(range(SIDE * SIDE), 12):
        grid[cell // SIDE][cell % SIDE] = 1
    return {"grid": grid}


def full_grid(rng):
    return {"grid": [[1] * SIDE for _ in range(SIDE)]}
