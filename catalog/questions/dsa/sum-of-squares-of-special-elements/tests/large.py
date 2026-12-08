"""Generators for the large and random tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def all_fifty(rng):
    # A 50-element list where every value is 50: the largest values the statement allows.
    return {"nums": [50] * 50}


def random_long(rng):
    return {"nums": [rng.int(1, 50) for _ in range(50)]}


def random_short(rng):
    n = rng.int(1, 20)
    return {"nums": [rng.int(1, 50) for _ in range(n)]}
