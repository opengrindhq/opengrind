"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Each number is written as a linked list of its digits, most significant digit first."""


def long_nines(rng):
    return {"head": [9] * 100}


def long_random(rng):
    return {"head": [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(99)]}


def long_ends_nines(rng):
    return {"head": [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(39)] + [9] * 60}
