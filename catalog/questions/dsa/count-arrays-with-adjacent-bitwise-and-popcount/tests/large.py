"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_random(rng):
    return {"n": rng.int(90000, 100000), "m": 30, "k": rng.int(1, 29)}


def big_zero(rng):
    return {"n": rng.int(99000, 100000), "m": 30, "k": 0}


def big_full(rng):
    return {"n": 100000, "m": 30, "k": 30}
