"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def max_n(rng):
    return {"n": 10_000_000}


def random_n(rng):
    return {"n": rng.int(1, 10_000_000)}


def random_high(rng):
    return {"n": rng.int(9_000_000, 9_999_999)}
