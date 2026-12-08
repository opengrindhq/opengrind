"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    # Counts and values drawn at random from the whole range, so the output is long and irregular.
    return {"nums": [rng.int(1, 100) for _ in range(100)]}


def max_copies(rng):
    # Fifty pairs, each with the largest count: the longest output the limits allow.
    return {"nums": [100 if i % 2 == 0 else rng.int(1, 100) for i in range(100)]}


def all_ones(rng):
    # Every number is 1, so each pair is a single copy of 1.
    return {"nums": [1] * 100}
