"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A list of three sides has no large size, so these are random triples of lengths."""


def random_a(rng):
    return {"nums": [rng.int(1, 100) for _ in range(3)]}


def random_b(rng):
    return {"nums": [rng.int(1, 100) for _ in range(3)]}


def random_c(rng):
    return {"nums": [rng.int(1, 100) for _ in range(3)]}
