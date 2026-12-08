"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 15


def all_fours(rng):
    return {"grid": [[4] * SIZE for _ in range(SIZE)]}


def all_minus_fours(rng):
    return {"grid": [[-4] * SIZE for _ in range(SIZE)]}


def random_grid(rng):
    return {"grid": [[rng.int(-4, 4) for _ in range(SIZE)] for _ in range(SIZE)]}
