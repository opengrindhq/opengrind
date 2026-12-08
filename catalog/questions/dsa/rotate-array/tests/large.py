"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
INT_MIN = -2_147_483_648
INT_MAX = 2_147_483_647


def random_row(rng):
    return {"nums": [rng.int(INT_MIN, INT_MAX) for _ in range(N)], "k": rng.int(0, 100_000)}


def extremes_row(rng):
    # Every value sits at one of the two int limits, and k is one short of the length.
    return {"nums": [INT_MIN if rng.int(0, 1) == 0 else INT_MAX for _ in range(N)], "k": N - 1}


def rising_row(rng):
    # Values rise steadily and k is large, so shifting one place at a time repeats far too much work.
    return {"nums": list(range(N)), "k": rng.int(50_000, 100_000)}
