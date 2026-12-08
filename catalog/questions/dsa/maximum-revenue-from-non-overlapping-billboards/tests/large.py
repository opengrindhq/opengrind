"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    m = 1_000_000
    return {
        "m": m,
        "billboards": [rng.int(1, m) for _ in range(N)],
        "revenue": [rng.int(0, 1_000_000_000) for _ in range(N)],
        "x": rng.int(1, 50),
    }


def dense_row(rng):
    # Many sites share a position, and revenues are near the limit.
    m = 200_000
    return {
        "m": m,
        "billboards": [rng.int(1, m) for _ in range(N)],
        "revenue": [rng.int(100_000_000, 1_000_000_000) for _ in range(N)],
        "x": rng.int(1, 3),
    }


def wide_row(rng):
    m = 1_000_000_000
    return {
        "m": m,
        "billboards": [rng.int(1, m) for _ in range(N)],
        "revenue": [rng.int(0, 1_000_000_000) for _ in range(N)],
        "x": rng.int(1_000_000, 10_000_000),
    }
