"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_long(rng):
    return {"arr": [rng.int(-10_000, 10_000) for _ in range(N)]}


def alternating_long(rng):
    # The two limits in turn: the best part has to delete one of the deep dips.
    return {"arr": [10_000 if i % 2 == 0 else -10_000 for i in range(N)]}


def all_negative_long(rng):
    return {"arr": [rng.int(-10_000, -1) for _ in range(N)]}
