"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LIMIT = 10**15


def random_positive(rng):
    return {"num": rng.int(10**14, LIMIT)}


def random_negative(rng):
    return {"num": -rng.int(10**14, LIMIT)}
