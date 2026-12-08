"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_steps(rng):
    return {"n": 10000}


def near_max_steps(rng):
    return {"n": 9999}


def random_steps(rng):
    return {"n": rng.int(2000, 9000)}
