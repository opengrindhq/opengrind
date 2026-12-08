"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 300
COLS = 500


def large_full_random(rng):
    return {"nums": [[rng.int(0, 1_000) for _ in range(COLS)] for _ in range(ROWS)]}


def large_full_uniform(rng):
    # Every number at the limit, so every round keeps 1,000: the answer is 500 * 1,000.
    return {"nums": [[1_000] * COLS for _ in range(ROWS)]}


def large_ragged(rng):
    # Rows of different lengths, each from 1 to 500 numbers.
    return {"nums": [[rng.int(0, 1_000) for _ in range(rng.int(1, COLS))] for _ in range(ROWS)]}
