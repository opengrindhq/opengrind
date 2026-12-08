"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"stations": [rng.int(0, 100_000) for _ in range(N)], "r": rng.int(100, 1_000), "k": rng.int(900_000_000, 1_000_000_000)}


def rising_row(rng):
    # Power climbs steadily to the right, so the weakest city is always the first one.
    return {"stations": [i * 100_000 // N for i in range(N)], "r": 1_000, "k": 999_999_999}


def full_row(rng):
    # Every city holds the maximum and reaches the whole row: the total passes 2^31.
    return {"stations": [100_000] * N, "r": N - 1, "k": 1_000_000_000}
