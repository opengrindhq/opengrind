"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"heights": [rng.int(0, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Heights rise steadily, so the best pair is in the middle and no shortcut skips the scan.
    return {"heights": [i * 10_000 // N for i in range(N)]}


def full_row(rng):
    # Every wall at the limit: the largest possible answer, 99,999 × 10,000.
    return {"heights": [10_000] * N}
