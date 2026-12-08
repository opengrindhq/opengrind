"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The answers stay within a 32-bit signed integer, as the statement promises."""


def forty_two(rng):
    return {"n": 40, "k": 2}


def fifty_one(rng):
    return {"n": 50, "k": 1}


def nineteen_three(rng):
    return {"n": 19, "k": 3}
