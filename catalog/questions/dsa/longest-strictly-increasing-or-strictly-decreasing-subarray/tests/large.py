"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def long_rise(rng):
    return {"nums": list(range(1, 51))}


def long_fall(rng):
    return {"nums": list(range(50, 0, -1))}


def random_fifty(rng):
    return {"nums": [rng.int(1, 50) for _ in range(50)]}


def mixed_fifty(rng):
    # A climb from 1 to 25, then a drop from 25 back to 1: both halves are 25 long.
    return {"nums": [i + 1 for i in range(25)] + [25 - j for j in range(25)]}
