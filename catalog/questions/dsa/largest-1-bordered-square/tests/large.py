"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # A 100 by 100 grid of coin flips: runs of 1s are short, so most squares fail quickly.
    return {"grid": [[rng.int(0, 1) for _ in range(100)] for _ in range(100)]}


def striped_grid(rng):
    # Every even row and every even column is all 1s, so long runs exist in both directions.
    return {"grid": [[1 if r % 2 == 0 or c % 2 == 0 else 0 for c in range(100)] for r in range(100)]}


def nearly_full(rng):
    # All 1s except one cell, which is placed at random.
    grid = [[1] * 100 for _ in range(100)]
    grid[rng.int(0, 99)][rng.int(0, 99)] = 0
    return {"grid": grid}
