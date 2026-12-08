"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_high(rng):
    return {"n": rng.int(2 ** 29, 2 ** 30 - 1)}


def random_any(rng):
    return {"n": rng.int(2, 2 ** 30 - 1)}


def near_top(rng):
    # Close to the 30-bit limit, away from the values already used by hand.
    return {"n": rng.int(2 ** 30 - 1000, 2 ** 30 - 3)}
