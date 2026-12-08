"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def square_ones(rng):
    # 316 by 316 is the largest square that fits within 10^5 cells, and every cell is fertile.
    return {"grid": [[1] * 316 for _ in range(316)]}


def wide_random(rng):
    # 1000 rows of 100 cells, about nine in ten of them fertile.
    return {"grid": [[1 if rng.int(1, 10) <= 9 else 0 for _ in range(100)] for _ in range(1000)]}


def tall_holes(rng):
    # 100 rows of 1000 cells, all fertile except a few barren holes.
    grid = [[1] * 1000 for _ in range(100)]
    for _ in range(300):
        grid[rng.int(0, 99)][rng.int(0, 999)] = 0
    return {"grid": grid}
