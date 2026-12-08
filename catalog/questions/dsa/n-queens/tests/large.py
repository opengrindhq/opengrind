"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def nine(rng):
    # The largest board the statement allows. Every square of the search matters here.
    return {"n": 9}

