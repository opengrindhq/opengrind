"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_basic_b(rng):
    return {"basic": 10000, "grade": "B"}


def random_basic_q(rng):
    return {"basic": rng.int(0, 10000), "grade": "Q"}


def random_basic_r(rng):
    return {"basic": rng.int(0, 10000), "grade": "R"}
