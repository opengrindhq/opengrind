"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def full_house(rng):
    # Every house holds the most food and the target is the largest possible.
    return {"r": 100_000, "unit": 10_000, "arr": [10_000] * N}


def random_house(rng):
    return {"r": 40_000, "unit": 10_000, "arr": [rng.int(0, 10_000) for _ in range(N)]}


def tail_house(rng):
    # Empty houses first, then all the food sits in the last house.
    return {"r": 1, "unit": 10_000, "arr": [0] * (N - 1) + [10_000]}


def short_house(rng):
    # One house too few for the target, so the answer is 0.
    return {"r": 100_000, "unit": 10_000, "arr": [9_999] * (N - 1)}
