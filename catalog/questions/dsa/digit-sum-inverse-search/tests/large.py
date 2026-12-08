"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_big(rng):
    return {"n": rng.int(1, 10 ** 12)}


def random_small(rng):
    return {"n": rng.int(1, 10 ** 5)}
