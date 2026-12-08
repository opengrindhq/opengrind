"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_n(rng):
    return {"n": 200000}


def random_n(rng):
    return {"n": rng.int(100001, 199999)}


def mid_n(rng):
    return {"n": rng.int(50000, 99999)}
