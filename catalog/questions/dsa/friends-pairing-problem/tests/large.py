"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_friends(rng):
    return {"n": rng.int(2000, 9000)}


def max_friends(rng):
    # At the limit: the largest allowed number of friends.
    return {"n": 10000}
