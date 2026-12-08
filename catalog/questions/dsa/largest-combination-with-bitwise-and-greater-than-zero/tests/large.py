"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 10_000_000


def random_big(rng):
    return {"candidates": [rng.int(1, LIMIT) for _ in range(N)]}


def all_equal_big(rng):
    # Every candidate is the largest allowed value, so the whole list shares every bit it has.
    return {"candidates": [LIMIT] * N}


def sparse_bits(rng):
    # Each candidate is a power of two up to 2^23, so every combination shares at most one bit.
    return {"candidates": [1 << rng.int(0, 23) for _ in range(N)]}
