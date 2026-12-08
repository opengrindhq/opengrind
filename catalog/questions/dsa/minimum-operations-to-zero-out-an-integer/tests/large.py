"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    return {"num1": rng.int(1, 1_000_000_000), "num2": rng.int(-1_000_000_000, 1_000_000_000)}


def negative_pair(rng):
    # A large negative second number makes the remainder grow with every move, so large sums of powers appear.
    return {"num1": rng.int(900_000_000, 1_000_000_000), "num2": rng.int(-1_000_000_000, -100_000_000)}


def far_target(rng):
    # The first number at the limit and a positive second number: the remainder shrinks with every move.
    return {"num1": 1_000_000_000, "num2": rng.int(100_000_000, 1_000_000_000)}
