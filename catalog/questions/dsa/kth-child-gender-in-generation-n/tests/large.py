"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def deep_random(rng):
    return {"n": 50, "k": rng.int(1, 2 ** 49)}


def mixed_random(rng):
    n = rng.int(30, 50)
    return {"n": n, "k": rng.int(1, 2 ** (n - 1))}


def last_child_random(rng):
    # Positions near the end of generation 50, where the largest values sit.
    return {"n": 50, "k": 2 ** 49 - rng.int(1, 1000)}
