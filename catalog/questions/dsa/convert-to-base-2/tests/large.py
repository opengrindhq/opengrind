"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"n": rng.int(0, 1_000_000)}


def random_top(rng):
    # Numbers near the limit, where the answer has the most digits.
    return {"n": rng.int(999_000_000, 1_000_000_000)}
