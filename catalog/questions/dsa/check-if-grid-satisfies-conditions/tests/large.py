"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 10


def _valid_grid(rng):
    # Each column holds one value down its whole height, and neighbouring columns always differ.
    columns = []
    for _ in range(SIZE):
        v = rng.int(0, 9)
        while columns and v == columns[-1]:
            v = rng.int(0, 9)
        columns.append(v)
    return [[columns[j] for j in range(SIZE)] for _ in range(SIZE)]


def valid_columns(rng):
    return {"grid": _valid_grid(rng)}


def random_digits(rng):
    return {"grid": [[rng.int(0, 9) for _ in range(SIZE)] for _ in range(SIZE)]}


def one_cell_off(rng):
    # A valid grid with one cell at the bottom right changed, so the column above it no longer agrees.
    grid = _valid_grid(rng)
    grid[SIZE - 1][SIZE - 1] = (grid[SIZE - 1][SIZE - 1] + 1) % 10
    return {"grid": grid}
