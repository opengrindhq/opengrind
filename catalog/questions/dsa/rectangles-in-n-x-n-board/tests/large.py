"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_board(rng):
    return {"n": 50000}


def odd_board(rng):
    return {"n": 49999}


def random_board(rng):
    return {"n": rng.int(30001, 49998)}
