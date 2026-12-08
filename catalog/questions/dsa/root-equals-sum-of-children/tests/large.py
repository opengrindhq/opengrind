"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair_match(rng):
    # The top node is built from its two children, so the answer is true.
    a = rng.int(-50, 50)
    b = rng.int(-50, 50)
    return {"root": [a + b, a, b]}


def random_free(rng):
    # Three independent values anywhere in the allowed range.
    return {"root": [rng.int(-100, 100), rng.int(-100, 100), rng.int(-100, 100)]}
