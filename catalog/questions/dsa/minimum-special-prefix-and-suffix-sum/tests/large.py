"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 5000


def random_row(rng):
    return {"arr": [rng.int(-500, 499) for _ in range(N)]}


def rising_row(rng):
    # Values never decrease: they climb from -500 to 498 in steps of 0 or 1.
    return {"arr": [-500 + i * 999 // N for i in range(N)]}


def floor_row(rng):
    # Every element at the lowest allowed value.
    return {"arr": [-500] * N}
