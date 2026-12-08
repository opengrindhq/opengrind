"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_small(rng):
    return {"n": rng.int(1001, 2000)}


def random_large(rng):
    return {"n": rng.int(200000, 398765)}


def near_max(rng):
    # Just under the limit, so the last few values still matter.
    return {"n": rng.int(499000, 499999)}


def max_n(rng):
    return {"n": 500000}
