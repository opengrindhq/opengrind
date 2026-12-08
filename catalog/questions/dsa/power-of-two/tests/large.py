"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(-2147483648, 2147483647)}


def random_power(rng):
    return {"n": 2 ** rng.int(16, 28)}


def near_top(rng):
    # Just above two to the thirtieth: close to the top of the range, but not a power.
    return {"n": 2 ** 30 + rng.int(1, 1000)}
