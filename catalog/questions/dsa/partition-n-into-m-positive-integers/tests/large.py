"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_forty_few_parts(rng):
    return {"n": 40, "m": rng.int(4, 8)}


def large_forty_many_parts(rng):
    return {"n": 40, "m": rng.int(12, 20)}
