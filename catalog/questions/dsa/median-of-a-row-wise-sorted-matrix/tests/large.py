"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_wide(rng):
    # One row of 99,999 cells.
    return {"matrix": [sorted(rng.int(1, 1000000000) for _ in range(99999))]}


def random_tall(rng):
    # 99,999 rows of one cell each.
    return {"matrix": [[rng.int(1, 1000000000)] for _ in range(99999)]}


def random_grid(rng):
    # 399 rows of 501 cells: 199,899 cells in all, an odd count.
    return {"matrix": [sorted(rng.int(1, 1000000000) for _ in range(501)) for _ in range(399)]}


def random_odd_shape(rng):
    rows = 2 * rng.int(50, 150) + 1
    cols = 2 * rng.int(1, 300) + 1
    return {"matrix": [sorted(rng.int(1, 1000000000) for _ in range(cols)) for _ in range(rows)]}
