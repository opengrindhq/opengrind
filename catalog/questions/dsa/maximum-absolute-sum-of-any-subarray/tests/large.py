"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_negative(rng):
    # Every number at the lower limit, so the whole list is the best run.
    return {"nums": [-10_000] * N}


def rising_values(rng):
    # Values climb steadily from the lower limit, so no shortcut skips the scan.
    return {"nums": [i * 20_000 // N - 10_000 for i in range(N)]}
