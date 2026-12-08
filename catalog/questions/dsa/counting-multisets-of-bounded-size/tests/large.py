"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_both(rng):
    return {"n": 1000, "k": 1000}


def random_large(rng):
    return {"n": rng.int(700, 999), "k": rng.int(700, 999)}


def random_wide(rng):
    return {"n": 1000, "k": rng.int(900, 999)}
