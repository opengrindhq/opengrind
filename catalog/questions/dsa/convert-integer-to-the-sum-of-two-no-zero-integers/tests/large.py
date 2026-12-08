"""Generators for the random tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_a(rng):
    return {"n": rng.int(2, 10000)}


def random_b(rng):
    # Close to the limit, where the answer has the most digits to avoid.
    return {"n": rng.int(9000, 10000)}
