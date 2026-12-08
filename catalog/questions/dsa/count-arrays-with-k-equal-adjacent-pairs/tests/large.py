"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"n": N, "m": rng.int(1, 100_000), "k": rng.int(0, N - 1)}


def binary_large(rng):
    return {"n": N, "m": 2, "k": rng.int(0, N - 1)}


def mid_large(rng):
    return {"n": N, "m": 100_000, "k": rng.int(40_000, 60_000)}
