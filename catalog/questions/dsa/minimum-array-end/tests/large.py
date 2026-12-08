"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""


def random_pair(rng):
    return {"n": rng.int(1, 10**8), "x": rng.int(1, 10**8)}


def random_large_n(rng):
    return {"n": rng.int(9 * 10**7, 10**8), "x": rng.int(1, 1000)}


def random_small(rng):
    return {"n": rng.int(1, 50), "x": rng.int(1, 100)}
