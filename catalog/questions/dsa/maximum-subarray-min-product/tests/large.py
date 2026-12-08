"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 10_000_000) for _ in range(N)]}


def rising_row(rng):
    # Values climb by one from 1 to 100,000, so the best part is a long tail of the row.
    return {"nums": [i + 1 for i in range(N)]}


def full_row(rng):
    # Every value 9,000,000: the answer is 9,000,000 × 900,000,000,000, the largest that fits in 64 bits.
    return {"nums": [9_000_000] * N}
