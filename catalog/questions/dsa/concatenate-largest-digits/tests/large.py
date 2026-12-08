"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_triple(rng):
    return {"a": rng.int(1, 1_000_000), "b": rng.int(1, 1_000_000), "c": rng.int(1, 1_000_000)}


def limit_triple(rng):
    # Two numbers fixed near the limit, one random: the answer is still three digits.
    return {"a": 1_000_000, "b": 999_998, "c": rng.int(1, 1_000_000)}
