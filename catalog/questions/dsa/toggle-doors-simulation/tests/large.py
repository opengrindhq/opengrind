"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_doors(rng):
    return {"n": 10000}


def random_doors(rng):
    return {"n": rng.int(5000, 9000)}
