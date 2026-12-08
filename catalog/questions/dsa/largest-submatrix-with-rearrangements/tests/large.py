"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # A square grid just under the cell limit: 316 times 316 is 99,856 cells.
    return {"matrix": [[rng.int(0, 1) for _ in range(316)] for _ in range(316)]}


def wide_row(rng):
    # One row with the most columns the limit allows.
    return {"matrix": [[rng.int(0, 1) for _ in range(100_000)]]}


def full_block(rng):
    # Every cell is 1, so the answer is the whole grid: 100,000.
    return {"matrix": [[1] * 100 for _ in range(1_000)]}
