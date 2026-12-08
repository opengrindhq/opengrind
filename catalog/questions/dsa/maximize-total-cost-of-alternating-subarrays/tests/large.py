"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

# Lengths and values sit at the limits: 10^5 elements, each from -10^9 to 10^9.


def all_top(rng):
    return {"nums": [10 ** 9] * 100000}


def all_bottom(rng):
    return {"nums": [-(10 ** 9)] * 99999}


def random_top(rng):
    return {"nums": [rng.int(-(10 ** 9), 10 ** 9) for _ in range(100000)]}


def random_medium(rng):
    return {"nums": [rng.int(-50, 50) for _ in range(rng.int(200, 2000))]}
