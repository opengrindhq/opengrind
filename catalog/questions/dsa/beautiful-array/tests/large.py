"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_n(rng):
    # The largest size the statement allows.
    return {"n": 1000}


def random_n(rng):
    # A large size, away from the limit, so the answer's length is not always the same.
    return {"n": rng.int(500, 999)}
