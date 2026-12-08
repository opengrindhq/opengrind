"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_even(rng):
    # The largest list with an even number of nodes.
    return {"head": [rng.int(1, 100) for _ in range(100)]}


def random_odd(rng):
    return {"head": [rng.int(1, 100) for _ in range(99)]}


def all_limit(rng):
    # Every node holds the largest value, in a list of the largest size.
    return {"head": [100] * 100}
