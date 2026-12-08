"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, LIMIT) for _ in range(N)], "limit": LIMIT}


def ramp_values(rng):
    # Every value different, rising from 1 to the limit, so no pair repeats a total.
    return {"nums": [i * LIMIT // N + 1 for i in range(N)], "limit": LIMIT}


def full_values(rng):
    # Every value at the limit: every pair already makes the same total.
    return {"nums": [LIMIT] * N, "limit": LIMIT}
