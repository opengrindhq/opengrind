"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def max_size(rng):
    # The largest allowed n: 50 rows of 50 copies of 50.
    return {"n": 50}
