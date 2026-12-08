"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_full(rng):
    return {"n": 1000, "k": rng.int(600, 900)}


def large_mid(rng):
    return {"n": rng.int(900, 999), "k": rng.int(300, 700)}


def large_wide(rng):
    return {"n": rng.int(990, 999), "k": rng.int(2, 50)}
