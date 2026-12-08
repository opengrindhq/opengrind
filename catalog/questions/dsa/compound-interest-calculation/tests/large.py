"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_case(rng):
    return {"principal": float(rng.int(0, 1000000)), "rate": rng.int(0, 1000) / 100, "periods": rng.int(0, 1000)}


def long_run(rng):
    # Many periods, so the amount grows large; the rate stays below its limit so inputs never repeat.
    return {"principal": float(rng.int(1, 999999)), "rate": rng.int(0, 999) / 100, "periods": 1000}


def max_corner(rng):
    # Every input at its limit: the largest answer the constraints allow.
    return {"principal": 1000000.0, "rate": 10.0, "periods": 1000}
