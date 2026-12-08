"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_plots(rng):
    return {"n": 10_000}


def random_long_street(rng):
    return {"n": rng.int(9000, 9998)}
