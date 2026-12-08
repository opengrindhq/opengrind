"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def all_ones(rng):
    # Four hundred 1s: the longest allowed total, so X is a product of 400 distinct primes.
    return {"nums": [1] * 400}


def random_row(rng):
    n = rng.int(2, 200)
    top = min(99, 400 // n)
    return {"nums": [rng.int(1, top) for _ in range(n)]}


def heavy_mix(rng):
    # Four random exponents from the full range; their sum is at most 396.
    return {"nums": [rng.int(1, 99) for _ in range(4)]}
