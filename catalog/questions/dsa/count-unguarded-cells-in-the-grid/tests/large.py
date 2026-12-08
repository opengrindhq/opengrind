"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_grid(rng):
    # The largest square grid, filled with 40,000 guards and 50,000 walls at random.
    m = n = 316
    picks = rng.sample(list(range(m * n)), 90_000)
    guards = [[p // n, p % n] for p in picks[:40_000]]
    walls = [[p // n, p % n] for p in picks[40_000:]]
    return {"m": m, "n": n, "guards": guards, "walls": walls}


def long_rows(rng):
    # Two long rows, one guard at each end and two walls far in. Any approach that scans from each empty
    # cell until it meets a blocker does tens of thousands of steps per cell.
    m, n = 2, 50_000
    walls = [[0, rng.int(20_000, 40_000)], [1, rng.int(20_000, 40_000)]]
    return {"m": m, "n": n, "guards": [[0, 0], [1, n - 1]], "walls": walls}


def max_line(rng):
    # One row of 100,000 cells, with 25,000 guards and 25,000 walls in random places.
    picks = rng.sample(list(range(100_000)), 50_000)
    return {"m": 1, "n": 100_000, "guards": [[0, p] for p in picks[:25_000]], "walls": [[0, p] for p in picks[25_000:]]}
