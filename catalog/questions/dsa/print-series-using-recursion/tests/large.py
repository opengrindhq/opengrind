"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def longest_k1(rng):
    # The longest series at the limits: 6,001 values, with the smallest step.
    return {"n": 3000, "k": 1}


def long_k2(rng):
    # Still deep: 3,001 values.
    return {"n": 3000, "k": 2}


def random_pair(rng):
    n = rng.int(2000, 3000)
    k = rng.int(1, n)
    return {"n": n, "k": k}
