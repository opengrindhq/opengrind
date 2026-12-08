"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_size(rng):
    return {"n": 50}


def near_max(rng):
    return {"n": rng.int(45, 49)}


def random_mid(rng):
    return {"n": rng.int(32, 43)}
