"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_power(rng):
    # The largest base and exponent; k is picked from the middle digits so it is not an example input.
    return {"n": 15, "m": 15, "k": rng.int(2, 17)}


def near_max(rng):
    n = 14
    m = 15
    return {"n": n, "m": m, "k": rng.int(1, len(str(n ** m)))}


def mid_power(rng):
    n = rng.int(3, 13)
    m = 13
    return {"n": n, "m": m, "k": rng.int(1, len(str(n ** m)))}
