"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_long(rng):
    return {"temperatures": [rng.int(30, 100) for _ in range(N)]}


def flat_long(rng):
    return {"temperatures": [65] * N}


def cold_fall_long(rng):
    # Readings only fall, from 100 towards 30, so no day ever has a warmer day after it.
    return {"temperatures": [100 - i * 70 // N for i in range(N)]}
