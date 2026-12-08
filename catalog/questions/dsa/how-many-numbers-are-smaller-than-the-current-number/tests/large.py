"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_row(rng):
    return {"nums": [rng.int(0, 100) for _ in range(N)]}


def all_hundred(rng):
    # Every number at the top of the range: no number is smaller than any other, so it's the same count everywhere.
    return {"nums": [100] * N}


def rising_row(rng):
    # Steady climb from 0 to 100 with repeats, so each value has several equal neighbours.
    return {"nums": [i * 100 // (N - 1) for i in range(N)]}
