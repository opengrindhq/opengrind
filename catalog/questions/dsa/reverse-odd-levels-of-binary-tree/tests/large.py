"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""


def random_31(rng):
    return {"root": [rng.int(0, 100000) for _ in range(31)]}


def random_63(rng):
    return {"root": [rng.int(0, 100000) for _ in range(63)]}


def random_127(rng):
    return {"root": [rng.int(0, 100000) for _ in range(127)]}


def max_random(rng):
    return {"root": [rng.int(0, 100000) for _ in range(16383)]}


def max_alternating(rng):
    return {"root": [0 if i % 2 == 0 else 100000 for i in range(16383)]}


def max_increasing(rng):
    return {"root": list(range(16383))}
