"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def rising_row(rng):
    # Entries climb by 10,000 each step, so the largest value of a piece is its last entry.
    return {"nums": [i * 10_000 for i in range(N)], "left": 0, "right": 400_000_000}


def random_row(rng):
    # Random entries; the upper bound is low enough that most pieces hold a value above it.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "left": 500_000, "right": 200_000_000}


def low_values(rng):
    # Small random entries inside a band; the answer stays well inside 32 bits.
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "left": 300, "right": 600}
