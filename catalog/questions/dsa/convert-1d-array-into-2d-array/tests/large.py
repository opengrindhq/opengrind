"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

COUNT = 50000


def random_values(rng):
    # 50,000 values fill a 5,000 by 10 grid exactly.
    values = []
    for _ in range(COUNT):
        values.append(rng.int(1, 100000))
    return {"original": values, "m": 5000, "n": 10}


def wide_row(rng):
    # Every value at the limit, filling a 2 by 25,000 grid.
    values = []
    for _ in range(COUNT):
        values.append(100000)
    return {"original": values, "m": 2, "n": 25000}


def too_big(rng):
    # The grid asked for is far larger than the list, so the answer is empty.
    values = []
    for _ in range(COUNT):
        values.append(rng.int(1, 100000))
    return {"original": values, "m": 40000, "n": 40000}
