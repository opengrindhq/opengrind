"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_big(rng):
    return {"n": rng.int(10 ** 14, 10 ** 15 - 1)}


def max_limit(rng):
    return {"n": 10 ** 15}


def all_nines(rng):
    return {"n": 10 ** 15 - 1}
