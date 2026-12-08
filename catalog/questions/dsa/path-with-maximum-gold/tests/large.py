"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def corner_tree(rng):
    # 15 gold cells along the top, 9 more down the right edge, and one more beside the bottom: 25 in all.
    # The gold forms a tree, so the whole strip can be walked as one path.
    grid = [[0] * 15 for _ in range(10)]
    for c in range(15):
        grid[0][c] = rng.int(1, 100)
    for r in range(1, 10):
        grid[r][14] = rng.int(1, 100)
    grid[9][13] = rng.int(1, 100)
    return {"grid": grid}


def sparse_random(rng):
    grid = [[0] * 15 for _ in range(15)]
    for cell in rng.sample(range(225), 25):
        grid[cell // 15][cell % 15] = rng.int(1, 100)
    return {"grid": grid}


def lone_gold(rng):
    grid = [[0] * 15 for _ in range(15)]
    cell = rng.int(0, 224)
    grid[cell // 15][cell % 15] = 100
    return {"grid": grid}


def small_random(rng):
    # At most 5 by 5, so there are never more than 25 gold cells.
    m = rng.int(1, 5)
    n = rng.int(1, 5)
    grid = [[rng.int(0, 100) if rng.int(0, 2) > 0 else 0 for _ in range(n)] for _ in range(m)]
    return {"grid": grid}
