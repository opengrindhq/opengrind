"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # 1000 rows of 100 random values: the most cells the grid allows.
    return {"grid": [[rng.int(1, 100_000) for _ in range(100)] for _ in range(1000)]}


def rising_grid(rng):
    # 100 rows of 1000 values, numbered in reading order from 1 up to 100,000.
    return {"grid": [[i * 1000 + j + 1 for j in range(1000)] for i in range(100)]}


def falling_grid(rng):
    # 1000 rows of 100 values, numbered in reading order from 100,000 down to 1.
    return {"grid": [[100_000 - (i * 100 + j) for j in range(100)] for i in range(1000)]}
