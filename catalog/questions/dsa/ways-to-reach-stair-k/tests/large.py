"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    # Anywhere in the range, so most answers are 0 and the state space must still stay small.
    return {"k": rng.int(2, 1_000_000_000)}


def random_small(rng):
    return {"k": rng.int(2, 300)}
