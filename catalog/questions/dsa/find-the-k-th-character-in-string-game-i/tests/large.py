"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_k(rng):
    # The largest k the statement allows.
    return {"k": 500}


def random_k(rng):
    # Positions past the middle of the word, where the higher doublings all matter.
    return {"k": rng.int(300, 499)}
