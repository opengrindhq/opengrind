"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def max_side(rng):
    return {"n": 20}


def near_max_side(rng):
    return {"n": 19}


def random_side(rng):
    return {"n": rng.int(16, 18)}
