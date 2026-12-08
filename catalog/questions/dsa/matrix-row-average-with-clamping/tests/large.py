"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_matrix(rng):
    return {"oxygen": [[rng.int(-1000, 1000) for _ in range(3)] for _ in range(N)]}


def low_readings(rng):
    # Most readings are low or out of range, so most rows fall below the threshold.
    return {"oxygen": [[rng.int(-1000, 80) for _ in range(3)] for _ in range(N)]}


def all_hundred(rng):
    # Every row ties at the top, so the answer lists every row.
    return {"oxygen": [[100, 100, 100] for _ in range(N)]}
