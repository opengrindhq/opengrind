"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(-2147483648, 2147483647)}


def random_ugly(rng):
    return {"n": 2 ** rng.int(0, 10) * 3 ** rng.int(0, 6) * 5 ** rng.int(0, 4)}


def near_top(rng):
    return {"n": 3 ** 19}
