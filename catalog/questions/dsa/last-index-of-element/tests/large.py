"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000


def random_row(rng):
    arr = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"arr": arr, "x": arr[rng.int(0, N - 1)]}


def repeated_row(rng):
    # Only three distinct values, so x = 2 repeats many times across the row.
    arr = [rng.int(1, 3) for _ in range(N)]
    return {"arr": arr, "x": 2}


def absent_row(rng):
    # Every value is odd, so x = 2 is never present.
    arr = [2 * rng.int(0, 499_999_999) + 1 for _ in range(N)]
    return {"arr": arr, "x": 2}
