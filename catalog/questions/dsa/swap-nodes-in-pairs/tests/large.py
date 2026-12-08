"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def short_random(rng):
    return {"head": [rng.int(0, 100) for _ in range(rng.int(3, 15))]}


def long_chain(rng):
    # Every node in order, one hundred long: the recursive version goes fifty calls deep.
    return {"head": [i for i in range(100)]}


def full_random(rng):
    return {"head": [rng.int(0, 100) for _ in range(100)]}
