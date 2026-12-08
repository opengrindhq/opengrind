"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_grid(rng):
    grid = [[rng.int(0, 8) for _ in range(60)] for _ in range(60)]
    return {"grid": grid, "k": 500}


def ones_grid(rng):
    # Every path has 119 cells with one coin each, and there are far more paths than 32 bits can hold.
    return {"grid": [[1] * 60 for _ in range(60)], "k": 119}


def sparse_grid(rng):
    grid = [[50 if rng.int(0, 9) == 0 else 0 for _ in range(60)] for _ in range(60)]
    return {"grid": grid, "k": 250}
