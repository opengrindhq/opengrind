"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_open(rng):
    # A square grid with no occupied cells, and a big stamp: every placement is valid.
    n = 447
    grid = [[0] * n for _ in range(n)]
    return {"grid": grid, "stamp_height": rng.int(100, 150), "stamp_width": rng.int(100, 150)}


def sparse_tall(rng):
    # A very tall grid two cells wide, with about one occupied cell in a thousand.
    grid = [[1 if rng.int(0, 999) == 0 else 0 for _ in range(2)] for _ in range(100000)]
    return {"grid": grid, "stamp_height": rng.int(1, 3), "stamp_width": rng.int(1, 2)}


def lattice(rng):
    # Occupied cells sit on a regular lattice, nine apart, so small stamps fit between them.
    n = 447
    grid = [[1 if i % 9 == 4 and j % 9 == 4 else 0 for j in range(n)] for i in range(n)]
    return {"grid": grid, "stamp_height": rng.int(2, 3), "stamp_width": rng.int(2, 3)}
