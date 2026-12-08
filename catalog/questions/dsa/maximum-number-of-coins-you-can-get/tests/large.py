"""Generators for large tests."""

N = 90_000


def large_random(rng):
    return {"piles": [rng.int(1, 10_000) for _ in range(N)]}


def large_increasing(rng):
    return {"piles": [1 + (i * 9999) // N for i in range(N)]}


def large_max_values(rng):
    return {"piles": [10_000] * N}
