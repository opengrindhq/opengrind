"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(-2147483648, 2147483647)}


def random_power(rng):
    # Exponents 9 to 14, so it never repeats a smaller hidden test.
    return {"n": 4 ** rng.int(9, 14)}


def near_top(rng):
    # One step either side of 2^30, which is a hidden test of its own.
    return {"n": 2 ** 30 + rng.int(0, 1) * 2 - 1}
