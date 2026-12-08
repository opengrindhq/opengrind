"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def small_random(rng):
    grid = [[rng.int(1, 5000) for _ in range(6)] for _ in range(8)]
    return {"grid": grid, "k": rng.int(1, 1000)}


def max_random(rng):
    grid = [[rng.int(1, 5000) for _ in range(50)] for _ in range(50)]
    return {"grid": grid, "k": rng.int(1, 10**9)}


def max_limits(rng):
    # The corners hold the smallest and largest values, and k is as large as allowed.
    grid = [[rng.int(1, 5000) for _ in range(50)] for _ in range(50)]
    grid[0][0] = 1
    grid[49][49] = 5000
    return {"grid": grid, "k": 10**9}


def max_thin(rng):
    grid = [[rng.int(1, 5000) for _ in range(50)] for _ in range(2)]
    grid[0][0] = 5000
    grid[1][49] = 1
    return {"grid": grid, "k": rng.int(1, 10**9)}
