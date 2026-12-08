"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_row(rng):
    # One row of 10,000 cells, with the only zero at the far end: distances count up to the limit.
    return {"mat": [[1] * 9999 + [0]]}


def center_zero(rng):
    # A 100 by 100 grid of ones with a single zero in the middle.
    mat = [[1] * 100 for _ in range(100)]
    mat[50][50] = 0
    return {"mat": mat}


def sparse_random(rng):
    # About one cell in a hundred is zero, and one more is placed so the grid always has a zero.
    mat = [[0 if rng.int(0, 99) == 0 else 1 for _ in range(100)] for _ in range(100)]
    mat[rng.int(0, 99)][rng.int(0, 99)] = 0
    return {"mat": mat}
