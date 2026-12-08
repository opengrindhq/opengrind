"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_levels_big_modulus(rng):
    return {"levels": 10, "modulus": 47}


def max_levels_small_modulus(rng):
    return {"levels": 10, "modulus": 3}


def random_levels(rng):
    return {"levels": rng.int(8, 10), "modulus": rng.int(20, 50)}
