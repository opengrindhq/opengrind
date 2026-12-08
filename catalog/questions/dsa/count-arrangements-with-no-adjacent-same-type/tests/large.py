"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def all_fifteen(rng):
    return {"a": 15, "b": 15, "c": 15}


def mixed_fifteen(rng):
    return {"a": 15, "b": 14, "c": 13}


def random_counts(rng):
    # Kept away from the two fixed cases above so no test repeats an input.
    return {"a": rng.int(10, 15), "b": rng.int(10, 14), "c": rng.int(0, 12)}
