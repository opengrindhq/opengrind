"""Generators for the large and mid-size tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_random(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def large_even(rng):
    # Every element even, so no subset has an odd sum.
    return {"arr": [rng.int(1, 500_000_000) * 2 for _ in range(N)]}


def large_odd(rng):
    # Every element odd, random up to the largest odd value allowed.
    return {"arr": [rng.int(0, 499_999_999) * 2 + 1 for _ in range(N)]}


def mid_random(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(61)]}


def wide_mid(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(120)]}
