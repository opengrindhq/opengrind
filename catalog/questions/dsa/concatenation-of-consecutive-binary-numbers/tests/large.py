"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The largest n allowed: the string is about 1.5 million digits long.
    return {"n": 100_000}


def random_large(rng):
    # A large n that is not the limit, so no shortcut tuned to 100,000 passes by accident.
    return {"n": rng.int(50_000, 99_998)}
