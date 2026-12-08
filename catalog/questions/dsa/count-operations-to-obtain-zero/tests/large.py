"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 100000


def random_pair(rng):
    return {"num1": rng.int(0, LIMIT), "num2": rng.int(0, LIMIT)}


def skewed_pair(rng):
    return {"num1": rng.int(99000, LIMIT), "num2": rng.int(1, 999)}


def near_limit_pair(rng):
    return {"num1": rng.int(90000, LIMIT), "num2": rng.int(90000, LIMIT)}
