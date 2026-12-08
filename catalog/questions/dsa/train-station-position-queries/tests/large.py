"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_stations(rng):
    return {"dwell": [rng.int(1, 10_000) for _ in range(N)], "queries": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def uniform_stations(rng):
    # Every stop at the limit, so every answer is large and the loop is as long as it can be.
    return {"dwell": [10_000] * N, "queries": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def short_stations(rng):
    # Short stops: the loop is short, so many queries land on stop boundaries.
    return {"dwell": [rng.int(1, 3) for _ in range(N)], "queries": [rng.int(0, 1_000_000_000) for _ in range(N)]}
