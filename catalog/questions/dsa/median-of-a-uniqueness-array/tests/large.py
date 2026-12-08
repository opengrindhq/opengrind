"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def few_values(rng):
    # Only three distinct values, so almost every subarray has few kinds and the counts pile up.
    return {"nums": [rng.int(1, 3) * 1000 for _ in range(N)]}


def rising_big(rng):
    # Every value from 1 to 100,000 once, in order: the counts climb as the window grows.
    return {"nums": [i * 100_000 // N + 1 for i in range(N)]}
