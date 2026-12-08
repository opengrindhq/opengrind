"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_k(rng):
    # The largest k allowed.
    return {"k": 100_000}


def random_k(rng):
    return {"k": rng.int(50_000, 100_000)}


def square_k(rng):
    # A perfect square near the top: one copy count gives the exact answer.
    return {"k": 316 * 316}
