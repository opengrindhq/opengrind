"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 99_999


def large_random(rng):
    return {"values": [rng.int(-10_000, 10_000) for _ in range(N)]}


def large_full(rng):
    # Every value at the top limit: the largest possible answer.
    return {"values": [10_000] * N}


def large_negative(rng):
    # Every value at the bottom limit: only the two ends count.
    return {"values": [-10_000] * N}
