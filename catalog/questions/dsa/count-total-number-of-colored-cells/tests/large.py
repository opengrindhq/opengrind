"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_minutes(rng):
    return {"n": 100_000}


def random_late(rng):
    return {"n": rng.int(50_000, 99_999)}
