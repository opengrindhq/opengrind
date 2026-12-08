"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def random_up_to(rng):
    return {"n": rng.int(0, LIMIT)}


def random_large(rng):
    return {"n": rng.int(5 * 10**8, LIMIT)}
