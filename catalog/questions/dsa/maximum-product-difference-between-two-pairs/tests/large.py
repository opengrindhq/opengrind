"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # Values drawn across the whole range, in no particular order.
    return {"nums": [rng.int(1, 10000) for _ in range(10000)]}


def full_permutation(rng):
    # Every value from 1 to 10000 once, shuffled: no repeats, the extremes sit anywhere in the list.
    return {"nums": rng.sample(range(1, 10001), 10000)}


def few_values(rng):
    # Only the values 1, 2 and 3, so the extremes are repeated many times.
    return {"nums": [rng.int(1, 3) for _ in range(10000)]}


def all_at_limit(rng):
    # Every value at the upper limit: the product difference is zero.
    return {"nums": [10000] * 10000}
