"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_random(rng):
    grid = [[rng.int(1, 100) for _ in range(100)] for _ in range(100)]
    return {"mat": grid, "k": 50}


def large_full(rng):
    # Every value at the top of its range, on the largest grid: the biggest possible block sums.
    return {"mat": [[100] * 100 for _ in range(100)], "k": 1}


def large_strip(rng):
    # One row of 100 values, with k wide enough to reach the far end of the strip.
    return {"mat": [[rng.int(1, 100) for _ in range(100)]], "k": 37}
