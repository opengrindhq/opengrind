"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_mid(rng):
    return {"n": rng.int(1000, 50000), "a": rng.int(1, 10000), "b": rng.int(1, 10000)}


def max_random(rng):
    return {"n": rng.int(90000, 100000), "a": rng.int(1, 10000), "b": rng.int(1, 10000)}


def max_cheap_double(rng):
    return {"n": rng.int(90000, 100000), "a": rng.int(1, 10000), "b": rng.int(1, 10)}


def max_costly(rng):
    return {"n": 100000 - rng.int(0, 999), "a": rng.int(1, 10), "b": rng.int(5000, 10000)}
