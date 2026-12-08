"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def near_max(rng):
    return {"n": 1_000_000_000}


def random_big(rng):
    return {"n": rng.int(500_000_000, 1_000_000_000)}


def power_two_big(rng):
    return {"n": 2 ** 29}
