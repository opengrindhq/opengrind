"""Generators for the larger tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _grid_with_trailing_zeros(rng, n):
    # Row r ends with a random number of zeros, so the rows are a mix of easy and hard to place.
    grid = []
    for _ in range(n):
        zeros = rng.int(0, n)
        prefix = [rng.int(0, 1) for _ in range(n - zeros)]
        if prefix:
            prefix[-1] = 1
        grid.append(prefix + [0] * zeros)
    return grid


def random_seven(rng):
    return {"grid": _grid_with_trailing_zeros(rng, 7)}


def _solvable_grid(rng, n):
    # Position i gets a row with at least n - 1 - i trailing zeros, then the rows are shuffled,
    # so a valid order exists and the swaps needed vary.
    zeros = [rng.int(n - 1 - i, n) for i in range(n)]
    rng.shuffle(zeros)
    grid = []
    for z in zeros:
        prefix = [rng.int(0, 1) for _ in range(n - z)]
        if prefix:
            prefix[-1] = 1
        grid.append(prefix + [0] * z)
    return grid


def random_thirty(rng):
    return {"grid": _solvable_grid(rng, 30)}


def random_max(rng):
    return {"grid": _solvable_grid(rng, 200)}


def ascending_max(rng):
    # Row r ends with exactly r zeros, so the whole grid has to be turned over and the swaps add up.
    n = 200
    return {"grid": [[1] * (n - r) + [0] * r for r in range(n)]}


def all_ones_max(rng):
    # Every row ends in a 1, so no row can take the top spot: the answer is -1.
    n = 200
    return {"grid": [[1] * n for _ in range(n)]}
