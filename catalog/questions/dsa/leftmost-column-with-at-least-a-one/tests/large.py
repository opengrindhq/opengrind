"""Generators for the large matrices. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _rows_from_firsts(firsts, cols):
    # Row i is zeros up to column firsts[i], then ones. A first column equal to cols means the row has no one.
    return [[0 if c < first else 1 for c in range(cols)] for first in firsts]


def random_matrix(rng):
    return {"matrix": _rows_from_firsts([rng.int(0, 100) for _ in range(100)], 100)}


def random_small_matrix(rng):
    rows = rng.int(1, 8)
    cols = rng.int(1, 8)
    return {"matrix": _rows_from_firsts([rng.int(0, cols) for _ in range(rows)], cols)}


def all_zeros(rng):
    return {"matrix": [[0] * 100 for _ in range(100)]}


def last_cell(rng):
    matrix = [[0] * 100 for _ in range(100)]
    matrix[99][99] = 1
    return {"matrix": matrix}
