"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def limit_max(rng):
    return {"n": 1_000_000}


def near_limit(rng):
    return {"n": 999_999}


def random_big(rng):
    return {"n": rng.int(500_000, 999_000)}
