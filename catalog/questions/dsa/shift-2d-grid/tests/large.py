"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_square(rng):
    # 50 by 50 with random values in the full range, shifted the maximum 100 times.
    grid = [[rng.int(-1000, 1000) for _ in range(50)] for _ in range(50)]
    return {"grid": grid, "k": 100}


def big_wide(rng):
    # 2 by 50, every value either -1000 or 1000, shifted 99 times.
    grid = [[rng.int(0, 1) * 2000 - 1000 for _ in range(50)] for _ in range(2)]
    return {"grid": grid, "k": 99}


def big_tall(rng):
    # 50 rows of one value each, random values, shifted 77 times.
    grid = [[rng.int(-1000, 1000)] for _ in range(50)]
    return {"grid": grid, "k": 77}
