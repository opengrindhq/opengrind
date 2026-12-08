"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

SIZE = 100


def random_big(rng):
    # Values from -100 to 100. The top-left cell is -100, so a rectangle under any limit k >= -100 exists.
    matrix = [[rng.int(-100, 100) for _ in range(SIZE)] for _ in range(SIZE)]
    matrix[0][0] = -100
    return {"matrix": matrix, "k": rng.int(-100, 100000)}


def all_minus_big(rng):
    # Every cell is -100. A block of 1,000 cells totals exactly -100,000, the limit.
    return {"matrix": [[-100] * SIZE for _ in range(SIZE)], "k": -100000}


def all_hundreds_big(rng):
    # Every cell is 100. The most a block can total without going above the limit is 1,000 cells.
    return {"matrix": [[100] * SIZE for _ in range(SIZE)], "k": 100000}
