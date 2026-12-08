"""Generators for large tests."""

N = 100_000


def large_random(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def large_increasing(rng):
    return {"nums": [1 + (i * 999_999_999) // N for i in range(N)]}


def large_max_values(rng):
    return {"nums": [1_000_000_000] * N}
