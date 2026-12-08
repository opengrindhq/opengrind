"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. The ranges do not overlap, so no two random tests can repeat an input."""


def random_a(rng):
    return {"n": rng.int(600, 699)}


def random_b(rng):
    return {"n": rng.int(700, 799)}


def random_c(rng):
    return {"n": rng.int(800, 899)}
