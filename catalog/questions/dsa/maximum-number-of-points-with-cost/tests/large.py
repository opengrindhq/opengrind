"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def square_grid(rng):
    # About 10^5 cells in a square, values anywhere in the range.
    return {"points": [[rng.int(0, 100000) for _ in range(316)] for _ in range(316)]}


def wide_grid(rng):
    # Two rows of 50,000 cells: the sideways moves are what make this hard.
    return {"points": [[rng.int(0, 100000) for _ in range(50000)] for _ in range(2)]}


def tall_column(rng):
    # One column of 100,000 rows, every cell at the limit. The answer is 10^10, past 32 bits.
    return {"points": [[100000] for _ in range(100000)]}
