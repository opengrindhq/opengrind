"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def full_span(rng):
    # The whole range at once, with every number a candidate: the slowest walk.
    return {"a": 1, "b": 1_000_000_000, "k": 1}


def wide_random(rng):
    a = rng.int(1, 100_000_000)
    b = rng.int(900_000_000, 1_000_000_000)
    return {"a": a, "b": b, "k": rng.int(1, 100)}


def high_k_random(rng):
    a = rng.int(1, 1_000_000_000)
    b = rng.int(a, 1_000_000_000)
    return {"a": a, "b": b, "k": rng.int(90, 100)}
