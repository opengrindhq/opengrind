"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_row(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def full_row(rng):
    # Every value at the limit: the largest product possible, 999 × 999.
    return {"nums": [1000] * N}


def rising_row(rng):
    # Values climb from 1 to 500, so the two largest sit at the far end.
    return {"nums": [i + 1 for i in range(N)]}
