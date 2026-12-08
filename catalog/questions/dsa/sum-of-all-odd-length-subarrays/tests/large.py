"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 100


def random_values(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(LENGTH)]}


def max_filled(rng):
    # Every value at the limit: the largest possible answer for this length.
    return {"arr": [1000] * LENGTH}


def ramp(rng):
    return {"arr": [i * 10 + 1 for i in range(LENGTH)]}
