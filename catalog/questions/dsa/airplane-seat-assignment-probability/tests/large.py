"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_plane(rng):
    return {"n": 100_000}


def large_plane(rng):
    return {"n": rng.int(60_000, 99_999)}
