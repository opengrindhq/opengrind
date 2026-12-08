"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000
M = 100_000


def random_load(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)], "m": M}


def all_max_load(rng):
    return {"arr": [1_000_000_000] * N, "m": M}


def rising_load(rng):
    return {"arr": [i * 10_000 + 1 for i in range(N)], "m": M - 1}
