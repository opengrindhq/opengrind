"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 20


def _banded(rng):
    # One random value per diagonal; index d + 19 holds the diagonal where column minus row is d.
    values = [rng.int(0, 99) for _ in range(2 * SIZE - 1)]
    return [[values[j - i + SIZE - 1] for j in range(SIZE)] for i in range(SIZE)]


def banded_grid(rng):
    return {"matrix": _banded(rng)}


def banded_grid_one_off(rng):
    grid = _banded(rng)
    i = rng.int(1, SIZE - 1)
    j = rng.int(1, SIZE - 1)
    grid[i][j] = (grid[i][j] + 1) % 100
    return {"matrix": grid}


def random_grid(rng):
    return {"matrix": [[rng.int(0, 99) for _ in range(SIZE)] for _ in range(SIZE)]}
