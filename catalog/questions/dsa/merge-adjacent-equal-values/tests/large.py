"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_random(rng):
    return {"values": [rng.int(1, 1000) for _ in range(150)]}


def large_equal(rng):
    return {"values": [1000] * 150}


def large_pattern(rng):
    return {"values": [(i * 37) % 1000 + 1 for i in range(150)]}
