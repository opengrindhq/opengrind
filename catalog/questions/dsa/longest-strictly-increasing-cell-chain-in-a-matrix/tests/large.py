"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CELLS = 100_000


def random_row(rng):
    # One row of 100,000 random values: the chain is a longest increasing run in a single line.
    return {"mat": [[rng.int(-100_000, 100_000) for _ in range(CELLS)]]}


def random_square(rng):
    # A 316 by 316 grid, the most cells that a near-square grid can hold under the limit.
    return {"mat": [[rng.int(-100_000, 100_000) for _ in range(316)] for _ in range(316)]}


def rising_column(rng):
    # One column of 100,000 strictly rising values: every cell can jump to every cell below it.
    return {"mat": [[2 * i - 100_000] for i in range(CELLS)]}
