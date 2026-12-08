"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"values": [rng.int(-10**9, 10**9) for _ in range(N)]}


def alternating_extremes(rng):
    # Only the two limit values, so every value sits at the top or bottom of the range.
    return {"values": [10**9 if i % 2 else -10**9 for i in range(N)]}


def sorted_run(rng):
    # Distinct and rising: each value is 7 more than the one before.
    return {"values": [i * 7 - 300000 for i in range(N)]}
