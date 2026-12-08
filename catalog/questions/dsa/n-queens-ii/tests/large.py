"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def largest(rng):
    # The biggest board the statement allows: the search has to try every row.
    return {"n": 9}
