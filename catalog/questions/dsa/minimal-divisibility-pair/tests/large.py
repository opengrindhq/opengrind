"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def wide_random(rng):
    return {"a": rng.int(1, 1000000000), "b": rng.int(1, 1000000000)}


def large_a(rng):
    return {"a": rng.int(400000000, 500000000), "b": rng.int(900000000, 1000000000)}


def small_a(rng):
    return {"a": rng.int(2, 1000), "b": rng.int(900000000, 1000000000)}
