"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 300


def large_small_values(rng):
    # Values from 0 to 3, so many squares fit the threshold and the answer is a large side.
    return {
        "mat": [[rng.int(0, 3) for _ in range(SIZE)] for _ in range(SIZE)],
        "threshold": 100_000,
    }


def large_max_values(rng):
    # Every cell at the limit: a 3 by 3 square sums to 90,000, and a 4 by 4 square is over the threshold.
    return {
        "mat": [[10_000] * SIZE for _ in range(SIZE)],
        "threshold": 100_000,
    }


def large_wide_random(rng):
    rows = rng.int(1, SIZE)
    cols = rng.int(1, SIZE)
    return {
        "mat": [[rng.int(0, 10_000) for _ in range(cols)] for _ in range(rows)],
        "threshold": rng.int(0, 100_000),
    }
