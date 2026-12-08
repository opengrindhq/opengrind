"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def max_rows(rng):
    # The largest allowed n.
    return {"n": 50}


def random_rows(rng):
    # Stays clear of the other tests, which use n up to 20 and the fixed n of 50.
    return {"n": rng.int(41, 48)}
