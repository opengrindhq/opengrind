"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    m, n = rng.int(3, 7), rng.int(3, 7)
    return {"grid": [[rng.int(0, 1) for _ in range(n)] for _ in range(m)]}


def random_tall(rng):
    # 400 rows of 500 cells: 200,000 cells, the limit.
    return {"grid": [[rng.int(0, 1) for _ in range(500)] for _ in range(400)]}


def random_wide(rng):
    # One row of 200,000 cells, the limit.
    return {"grid": [[rng.int(0, 1) for _ in range(200000)]]}


def ones_heavy(rng):
    # 447 by 447 cells of ones, with three zeros dropped in at random.
    grid = [[1] * 447 for _ in range(447)]
    for _ in range(3):
        grid[rng.int(0, 446)][rng.int(0, 446)] = 0
    return {"grid": grid}
