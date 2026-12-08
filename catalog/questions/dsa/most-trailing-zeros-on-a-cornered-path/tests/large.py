"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_row(rng):
    # One row of 100,000 cells, every value at the limit: 1000 is 2^3 x 5^3.
    return {"grid": [[1000] * 100000]}


def random_row(rng):
    # One row of 100,000 cells: the longest possible straight run.
    return {"grid": [[rng.int(1, 1000) for _ in range(100000)]]}


def square_random(rng):
    # A 316 by 316 grid, 99,856 cells: the largest square that fits the limit.
    return {"grid": [[rng.int(1, 1000) for _ in range(316)] for _ in range(316)]}
