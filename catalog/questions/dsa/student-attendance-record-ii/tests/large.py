"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_span(rng):
    return {"n": rng.int(5_000, 60_000)}


def near_max(rng):
    return {"n": rng.int(99_000, 99_999)}


def max_days(rng):
    return {"n": 100_000}
