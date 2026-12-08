"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random_square(rng):
    # 316 x 316 is the largest square with at most 10^5 cells.
    return {"grid": [[rng.int(0, 1) for _ in range(316)] for _ in range(316)]}


def max_wide_row(rng):
    # One row of 10^5 cells: every column holds a single cell.
    return {"grid": [[rng.int(0, 1) for _ in range(100_000)]]}


def max_tall_ones(rng):
    # One column of 10^5 ones: every row holds a single one, and the column's total is the largest.
    return {"grid": [[1] for _ in range(100_000)]}
