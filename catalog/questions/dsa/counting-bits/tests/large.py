"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_n(rng):
    return {"n": N}


def just_below(rng):
    return {"n": N - 1}


def random_n(rng):
    return {"n": rng.int(0, N)}
