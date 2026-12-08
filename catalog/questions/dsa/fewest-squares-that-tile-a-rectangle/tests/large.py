"""Generators for the largest boards. Each takes the harness's seeded `rng` and returns the arguments by name.

The sizes are capped at 13, so these are the biggest boards allowed; they are fixed rather than random
so that each one is a board no other test uses."""


def tall_board(rng):
    return {"n": 13, "m": 12}


def square_ish(rng):
    return {"n": 12, "m": 12}


def long_board(rng):
    return {"n": 13, "m": 10}
