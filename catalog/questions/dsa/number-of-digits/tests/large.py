"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_mid(rng):
    return {"x": str(rng.int(1, 10 ** 18))}


def random_big(rng):
    return {"x": str(rng.int(10 ** 17, 10 ** 18 - 1))}


def top_limit(rng):
    return {"x": str(10 ** 18)}
