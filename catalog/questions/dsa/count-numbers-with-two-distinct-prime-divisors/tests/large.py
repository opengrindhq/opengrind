"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def top_limit(rng):
    return {"n": 500}


def mid_random(rng):
    return {"n": rng.int(401, 499)}
